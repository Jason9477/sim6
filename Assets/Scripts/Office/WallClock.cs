using System;
using UnityEngine;

// A round clock on the wall. The hour and minute hands follow the office time, the second hand the real seconds.
public class WallClock : MonoBehaviour
{
    [SerializeField] Transform hour;
    [SerializeField] Transform minute;
    [SerializeField] Transform second;

    void Update()
    {
        var minutes = OfficeTime.Minutes;
        var now = DateTime.Now;
        var seconds = now.Second + now.Millisecond / 1000.0;
        hour.localRotation = Quaternion.Euler(0f, 0f, (float)(minutes % 720.0 / 720.0 * 360.0));
        minute.localRotation = Quaternion.Euler(0f, 0f, (float)(minutes % 60.0 / 60.0 * 360.0));
        second.localRotation = Quaternion.Euler(0f, 0f, (float)(seconds / 60.0 * 360.0));
    }
}
