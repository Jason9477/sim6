using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// Listens to the Agent Office server on this computer and raises MessageReceived
// on the main thread. Reconnects by itself, so the server can start before or
// after the game. It only listens: nothing is ever sent to the agents.
public class AgentFeed : MonoBehaviour
{
    [SerializeField] OfficeServer server;
    [SerializeField] float retrySeconds = 2f;

    readonly ConcurrentQueue<AgentMessage> inbox = new ConcurrentQueue<AgentMessage>();
    CancellationTokenSource stop;
    volatile bool connected;

    public bool Connected => connected;
    public event Action<AgentMessage> MessageReceived;

    void OnEnable()
    {
        stop = new CancellationTokenSource();
        var token = stop.Token;
        var address = new Uri(server.FeedAddress);
        Task.Run(() => ListenAsync(address, token), token);
    }

    void OnDisable()
    {
        stop.Cancel();
        stop.Dispose();
        connected = false;
    }

    void Update()
    {
        while (inbox.TryDequeue(out var message))
        {
            MessageReceived?.Invoke(message);
        }
    }

    async Task ListenAsync(Uri address, CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                using var socket = new ClientWebSocket();
                await socket.ConnectAsync(address, token);
                connected = true;
                await ReceiveAsync(socket, token);
            }
            catch (Exception e) when (e is WebSocketException || e is IOException || e is OperationCanceledException)
            {
                // The server is closed or restarting. Try again below.
            }

            connected = false;
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(retrySeconds), token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    async Task ReceiveAsync(ClientWebSocket socket, CancellationToken token)
    {
        var buffer = new byte[16 * 1024];
        using var text = new MemoryStream();
        while (socket.State == WebSocketState.Open)
        {
            var part = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), token);
            if (part.MessageType == WebSocketMessageType.Close)
            {
                return;
            }

            text.Write(buffer, 0, part.Count);
            if (!part.EndOfMessage)
            {
                continue;
            }

            var json = Encoding.UTF8.GetString(text.GetBuffer(), 0, (int)text.Length);
            text.SetLength(0);
            try
            {
                var message = JsonUtility.FromJson<AgentMessage>(json);
                if (message?.agents != null)
                {
                    inbox.Enqueue(message);
                }
            }
            catch (ArgumentException)
            {
                // Not a message this game understands. Skip it.
            }
        }
    }
}
