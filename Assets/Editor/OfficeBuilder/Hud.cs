using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// The on-screen interface. Sizes are for a 1920 x 1080 view and scale from there.
public static class Hud
{
    static readonly Color Panel = new Color(0.975f, 0.98f, 0.985f, 0.95f);
    static readonly Color Ink = new Color(0.11f, 0.12f, 0.13f);
    static readonly Color Muted = new Color(0.38f, 0.41f, 0.45f);
    static readonly Color Control = new Color(0.895f, 0.905f, 0.92f, 1f);
    static readonly Color Accent = new Color(0f, 0.4f, 0.84f, 1f);
    static readonly Color Chosen = new Color(0.83f, 0.91f, 1f, 1f);
    static readonly Color Well = new Color(0f, 0f, 0f, 0.03f);

    public static void Build(Transform parent, BossController boss, OfficeFloor floor, OfficeServer server, OfficeComputer computer, BossTouch touch, LayerMask walls)
    {
        var rounded = OfficeArt.Rounded();
        var canvas = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.transform.SetParent(parent, false);
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        var root = (RectTransform)canvas.transform;

        Bubbles(root, rounded, boss, floor, walls);

        var view = Group(root, "View");
        Stretch(view);
        Dot(view, "Crosshair", OfficeArt.Circle(), new Vector2(0.5f, 0.5f), Vector2.zero, 7f, new Color(1f, 1f, 1f, 0.85f));

        var status = Box(view, "Status", rounded, Panel, new Vector2(0, 1), new Vector2(32, -28), new Vector2(0, 54));
        Row(status, 22, 12);
        var dot = Dot(status, "Dot", OfficeArt.Circle(), new Vector2(0, 0.5f), Vector2.zero, 14f, Color.white);
        var statusText = Text(status, "Text", 24, Ink);

        var card = Box(view, "Person Card", rounded, Panel, new Vector2(0.5f, 0), new Vector2(0, 92), new Vector2(0, 0));
        Column(card, 30, 20, 6);
        card.gameObject.AddComponent<CanvasGroup>();
        var cardName = Text(card, "Name", 34, Ink);
        var cardState = Text(card, "State", 25, Ink);
        var cardPrompt = Text(card, "Prompt", 23, Muted);

        var hint = Box(view, "Hint", rounded, Panel, new Vector2(0, 0), new Vector2(32, 28), new Vector2(0, 54));
        Row(hint, 22, 0);
        hint.gameObject.AddComponent<CanvasGroup>();
        Label(hint, "WASD  Walk     Shift  Run     Space  Jump     F  Talk, open, use     E  Greet somebody     1 2 3  Hands, bat, handgun     4  Throw paper     P  Phone     Esc  Menu", 22, Muted);

        var toast = Box(root, "Notice", rounded, new Color(0.36f, 0.2f, 0.03f, 0.95f), new Vector2(0.5f, 1), new Vector2(0, -28), new Vector2(0, 60));
        Row(toast, 28, 0);
        toast.gameObject.AddComponent<CanvasGroup>();
        var toastText = Text(toast, "Text", 26, Color.white);

        Touching(view, rounded, boss, touch);
        Meeting(root, rounded, boss, floor, server);
        Talk(root, rounded, boss, floor, server);
        var company = Wire.Set(canvas.gameObject.AddComponent<CompanyChat>(), ("floor", floor), ("server", server));
        Computer(root, rounded, boss, floor, server, computer, company);
        Phone(root, rounded, boss, floor, server, company);

        var menu = Group(root, "Menu");
        Stretch(menu);
        var shade = menu.gameObject.AddComponent<Image>();
        shade.color = new Color(0.02f, 0.03f, 0.04f, 0.4f);
        var column = Sheet(menu, "Panel", rounded);
        column.sizeDelta = new Vector2(560, 0);
        Column(column, 44, 40, 16, true);
        Label(column, "Agent Office", 44, Ink);
        var menuAnswer = Text(column, "Answer", 23, Muted);
        menuAnswer.textWrappingMode = TextWrappingModes.Normal;
        Height(menuAnswer, 64);
        var resume = Button(column, rounded, "Back to the Office", Accent, 64);
        var meeting = Button(column, rounded, "Call a Meeting", Control, 58);
        var callAll = Button(column, rounded, "Call Everyone to Work", Control, 58);
        var home = Button(column, rounded, "Send Everyone Home", Control, 58);
        var skip = Button(column, rounded, "Skip to the Evening", Control, 58);
        var look = Slider(column, "Mouse Speed", 0.1f, 4f);
        var volume = Slider(column, "Volume", 0f, 1f);
        var quit = Button(column, rounded, "Quit", Control, 58);
        var homeLabel = Changing(home);
        var meetingLabel = Changing(meeting);

        var chime = canvas.AddComponent<AudioSource>();
        chime.clip = Sounds.Load("Message");
        chime.playOnAwake = false;
        chime.volume = 0.4f;
        Wire.Set(canvas.AddComponent<BossHud>(), ("chime", chime), ("boss", boss), ("floor", floor), ("server", server),
            ("view", view.GetComponent<CanvasGroup>()), ("status", statusText), ("statusDot", dot),
            ("card", card.GetComponent<CanvasGroup>()), ("cardName", cardName), ("cardState", cardState), ("cardPrompt", cardPrompt),
            ("hint", hint.GetComponent<CanvasGroup>()), ("toast", toast.GetComponent<CanvasGroup>()), ("toastText", toastText),
            ("menu", menu.GetComponent<CanvasGroup>()), ("menuAnswer", menuAnswer), ("resume", resume), ("callAll", callAll), ("skip", skip), ("skipLabel", Changing(skip)),
            ("meeting", meeting), ("meetingLabel", meetingLabel), ("everyoneHome", home), ("everyoneHomeLabel", homeLabel), ("quit", quit), ("lookSpeed", look), ("volume", volume));

        var events = new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
        events.transform.SetParent(parent, false);
        events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    static void Bubbles(RectTransform root, Sprite rounded, BossController boss, OfficeFloor floor, LayerMask walls)
    {
        var area = Group(root, "Speech");
        Stretch(area);
        area.GetComponent<CanvasGroup>().blocksRaycasts = false;
        var bubble = Box(area, "Bubble", rounded, Panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300, 80));
        bubble.pivot = new Vector2(0.5f, 0f);
        bubble.gameObject.AddComponent<CanvasGroup>();
        var words = Text(bubble, "Words", 25, Ink);
        words.textWrappingMode = TextWrappingModes.Normal;
        words.alignment = TextAlignmentOptions.Center;
        Stretch(words.rectTransform, 18, 10);
        var trail = Group(bubble, "Trail");
        trail.anchorMin = trail.anchorMax = new Vector2(0.5f, 0f);
        var pale = new Color(0.93f, 0.95f, 0.98f, 0.9f);
        Dot(trail, "Large", OfficeArt.Circle(), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), 14f, pale);
        Dot(trail, "Small", OfficeArt.Circle(), new Vector2(0.5f, 0.5f), new Vector2(-6f, -25f), 8f, pale);
        trail.gameObject.SetActive(false);
        var part = Wire.Set(bubble.gameObject.AddComponent<SpeechBubble>(), ("trail", trail.gameObject), ("group", bubble.GetComponent<CanvasGroup>()), ("back", bubble.GetComponent<Image>()), ("words", words));
        Wire.Set(area.gameObject.AddComponent<SpeechBubbles>(), ("floor", floor), ("boss", boss), ("template", part), ("walls", walls));
    }

    // What E offers, beside the person.
    static void Touching(RectTransform view, Sprite rounded, BossController boss, BossTouch touch)
    {
        var list = Box(view, "Greet", rounded, Panel, new Vector2(0.5f, 0.5f), new Vector2(330, 0), new Vector2(0, 0));
        Column(list, 26, 20, 0);
        var words = Text(list, "Choices", 25, Ink);
        words.lineSpacing = 22f;
        var group = list.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        Wire.Set(view.gameObject.AddComponent<TouchList>(), ("touch", touch), ("boss", boss), ("group", group), ("words", words));
    }

    static void Meeting(RectTransform root, Sprite rounded, BossController boss, OfficeFloor floor, OfficeServer server)
    {
        var panel = Sheet(root, "Meeting", rounded);
        Place(panel, Vector2.zero, Vector2.zero, new Vector2(36, 36), new Vector2(556, 436));
        panel.GetComponent<CanvasGroup>().alpha = 0f;
        var stack = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        stack.padding = new RectOffset(26, 26, 22, 22);
        stack.spacing = 12;
        stack.childControlWidth = true;
        stack.childControlHeight = true;
        stack.childForceExpandHeight = false;
        var top = Line(panel, "Top", 46);
        var heading = Text(top, "Speaker", 30, Ink);
        heading.fontStyle = FontStyles.Bold;
        var progress = Text(top, "Progress", 21, Muted);
        progress.alignment = TextAlignmentOptions.MidlineRight;
        Grow(progress);
        var log = Log(panel, "Said", rounded, 380f);
        var tall = log.gameObject.AddComponent<LayoutElement>();
        tall.flexibleHeight = 1;
        tall.minHeight = 180;
        var hint = Label(panel, "<b>T</b>  Say something", 22, Muted);
        var write = Line(panel, "Say", 62);
        var words = Field(write, rounded, "Say something to everyone");
        var send = Button(write, rounded, "Say", Accent, 62, 90);
        var end = Button(write, rounded, "End", Control, 62, 90);
        Wire.Set(panel.gameObject.AddComponent<MeetingPanel>(), ("boss", boss), ("floor", floor), ("server", server), ("group", panel.GetComponent<CanvasGroup>()),
            ("heading", heading), ("progress", progress), ("log", log), ("hint", hint), ("writing", write.gameObject.TryGetComponent<CanvasGroup>(out var shown) ? shown : write.gameObject.AddComponent<CanvasGroup>()),
            ("words", words), ("send", send), ("end", end));
        Subtitle(root, rounded, boss, floor);
    }

    static void Subtitle(RectTransform root, Sprite rounded, BossController boss, OfficeFloor floor)
    {
        var panel = Sheet(root, "Meeting Subtitle", rounded);
        panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0f);
        panel.pivot = new Vector2(0.5f, 0f);
        panel.anchoredPosition = new Vector2(180, 36);
        panel.sizeDelta = new Vector2(1060, 160);
        var stack = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        stack.padding = new RectOffset(40, 40, 20, 26);
        stack.spacing = 4;
        stack.childControlWidth = true;
        stack.childControlHeight = true;
        stack.childForceExpandHeight = false;
        panel.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var person = Text(panel, "Person", 30, Accent);
        person.fontStyle = FontStyles.Bold;
        var words = Text(panel, "Words", 42, Ink);
        words.textWrappingMode = TextWrappingModes.Normal;
        var group = panel.GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        Wire.Set(panel.gameObject.AddComponent<MeetingSubtitle>(), ("floor", floor), ("boss", boss), ("group", group), ("person", person), ("words", words));
    }

    static void Talk(RectTransform root, Sprite rounded, BossController boss, OfficeFloor floor, OfficeServer server)
    {
        var panel = Sheet(root, "Conversation", rounded);
        Place(panel, new Vector2(1, 0), Vector2.one, new Vector2(-656, 36), new Vector2(-36, -36));
        var stack = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        stack.padding = new RectOffset(28, 28, 28, 28);
        stack.spacing = 14;
        stack.childControlWidth = true;
        stack.childControlHeight = true;
        stack.childForceExpandHeight = false;

        var top = Line(panel, "Top", 72);
        top.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = false;
        top.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;
        top.GetComponent<HorizontalLayoutGroup>().spacing = 18;
        var face = Dot(top, "Face", OfficeArt.Circle(), new Vector2(0, 0.5f), Vector2.zero, 72f, Accent);
        var initial = Text(face.rectTransform, "Initial", 34, Color.white);
        initial.alignment = TextAlignmentOptions.Center;
        Stretch(initial.rectTransform);
        var names = Group(top, "Names");
        Grow(names);
        var two = names.gameObject.AddComponent<VerticalLayoutGroup>();
        two.childControlWidth = true;
        two.childControlHeight = true;
        two.childForceExpandHeight = false;
        two.spacing = 2;
        var heading = Text(names, "Name", 34, Ink);
        heading.fontStyle = FontStyles.Bold;
        var role = Text(names, "Role", 21, Muted);
        var close = Button(top, rounded, "End", Control, 48, 92);
        var state = Text(panel, "State", 22, Ink);
        state.overflowMode = TextOverflowModes.Ellipsis;

        var thought = Text(panel, "Thought", 21, Muted);
        thought.textWrappingMode = TextWrappingModes.Normal;

        var log = Log(panel, "Conversation Log", rounded, 430f);
        var tall = log.gameObject.AddComponent<LayoutElement>();
        tall.flexibleHeight = 1;
        tall.minHeight = 200;

        var questions = Line(panel, "Questions", 50);
        var doing = Button(questions, rounded, "What's up?", Chosen, 50, 0);
        var progress = Button(questions, rounded, "How far along?", Chosen, 50, 0);
        var stuck = Button(questions, rounded, "Stuck?", Chosen, 50, 0);
        var orders = Line(panel, "Orders", 50);
        var coffee = Button(orders, rounded, "Coffee?", Control, 50, 0);
        var office = Button(orders, rounded, "My office", Control, 50, 0);
        var stop = Button(orders, rounded, "Stop", Control, 50, 0);
        var home = Button(orders, rounded, "Go home", Control, 50, 0);

        var work = Line(panel, "Say", 92);
        var job = Field(work, rounded, "Say something");
        var assign = Button(work, rounded, "Send", Accent, 92, 104);

        // Their computer, live, on the other side of the person.
        const float wide = 800f;
        var side = Sheet(root, "Their Screen", rounded);
        Place(side, Vector2.zero, Vector2.zero, new Vector2(36, 36), new Vector2(36 + wide, 36 + 62 + (wide - 32) * 0.625f));
        side.GetComponent<CanvasGroup>().blocksRaycasts = false;
        side.GetComponent<CanvasGroup>().alpha = 0f;
        var title = Text(side, "Title", 22, Ink);
        Place(title.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(20, -46), new Vector2(-20, -8));
        title.alignment = TextAlignmentOptions.Left;
        var frame = new GameObject("Picture", typeof(RectTransform), typeof(RawImage));
        frame.transform.SetParent(side, false);
        Place((RectTransform)frame.transform, Vector2.zero, Vector2.one, new Vector2(16, 16), new Vector2(-16, -46));
        var note = Text(side, "No Picture", 22, Muted);
        note.alignment = TextAlignmentOptions.Center;
        Stretch(note.rectTransform);
        var live = Wire.Set(side.gameObject.AddComponent<LiveScreen>(), ("server", server), ("group", side.GetComponent<CanvasGroup>()),
            ("image", frame.GetComponent<RawImage>()), ("title", title), ("note", note));

        Wire.Set(panel.gameObject.AddComponent<TalkPanel>(), ("boss", boss), ("floor", floor), ("server", server), ("group", panel.GetComponent<CanvasGroup>()), ("screen", live),
            ("initial", initial), ("heading", heading), ("role", role), ("state", state), ("thought", thought), ("log", log), ("words", job), ("send", assign), ("doing", doing),
            ("progress", progress), ("stuck", stuck), ("stop", stop), ("goHome", home), ("office", office), ("coffee", coffee), ("close", close),
            ("doingLabel", Changing(doing)), ("progressLabel", Changing(progress)), ("stuckLabel", Changing(stuck)), ("officeLabel", Changing(office)), ("stopLabel", Changing(stop)));
    }

    // What is on the boss's own computer.
    static void Computer(RectTransform root, Sprite rounded, BossController boss, OfficeFloor floor, OfficeServer server, OfficeComputer computer, CompanyChat company)
    {
        var panel = Sheet(root, "Boss Computer", rounded);
        panel.sizeDelta = new Vector2(1640, 940);
        var top = Line(panel, "Top", 58);
        Place(top, new Vector2(0, 1), new Vector2(1, 1), new Vector2(32, -90), new Vector2(-32, -32));
        var peopleTab = Button(top, rounded, "People", Control, 58, 220);
        var chatTab = Button(top, rounded, "Company Chat", Control, 58, 220);
        foreach (var tab in new[] { peopleTab, chatTab })
        {
            // The open page's own button is not clickable, and shows which page it is.
            var colors = tab.colors;
            colors.disabledColor = Chosen;
            tab.colors = colors;
        }
        Grow(Text(top, "Space", 20, Muted));
        var close = Button(top, rounded, "Close", Control, 58, 150);

        var people = Group(panel, "Everyone");
        Stretch(people);
        people.offsetMin = new Vector2(32, 32);
        people.offsetMax = new Vector2(-32, -110);
        var personRow = List(people, rounded, "People", 600, 58);
        var side = Group(people, "Chosen Person");
        Place(side, Vector2.zero, Vector2.one, new Vector2(632, 0), Vector2.zero);
        var stack = side.gameObject.AddComponent<VerticalLayoutGroup>();
        stack.spacing = 14;
        stack.childControlWidth = true;
        stack.childControlHeight = true;
        stack.childForceExpandHeight = false;
        var personName = Text(side, "Name", 38, Ink);
        var personState = Text(side, "State", 24, Ink);
        var personMind = Text(side, "Mind", 21, Muted);
        personMind.textWrappingMode = TextWrappingModes.Normal;
        Height(personMind, 84);
        var frame = new GameObject("Screen", typeof(RectTransform), typeof(Image));
        frame.transform.SetParent(side, false);
        frame.GetComponent<Image>().color = new Color(0.02f, 0.025f, 0.03f);
        Height(frame.transform, 457);
        var picture = new GameObject("Picture", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));
        picture.transform.SetParent(frame.transform, false);
        var fit = picture.GetComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fit.aspectRatio = 1.6f;
        picture.GetComponent<RawImage>().enabled = false;
        var noScreen = Text((RectTransform)frame.transform, "No Picture", 24, Muted);
        noScreen.alignment = TextAlignmentOptions.Center;
        Stretch(noScreen.rectTransform);
        var actions = Line(side, "Actions", 56);
        var message = Button(actions, rounded, "Message", Accent, 56, 0);
        var callIn = Button(actions, rounded, "Call in", Control, 56, 0);
        var stop = Button(actions, rounded, "Stop", Control, 56, 0);
        var home = Button(actions, rounded, "Send home", Control, 56, 0);
        var office = Line(side, "Office", 56);
        var meeting = Button(office, rounded, "Call a Meeting", Control, 56, 210);
        var answer = Text(office, "Answer", 22, Muted);
        answer.overflowMode = TextOverflowModes.Ellipsis;
        Grow(answer);

        var chat = Group(panel, "Company Chat");
        Stretch(chat);
        chat.offsetMin = new Vector2(32, 32);
        chat.offsetMax = new Vector2(-32, -110);
        var roomRow = List(chat, rounded, "Chats", 440, 74);
        var talk = Group(chat, "Open Chat");
        Place(talk, Vector2.zero, Vector2.one, new Vector2(472, 0), Vector2.zero);
        var roomName = Text(talk, "Chat Name", 34, Ink);
        Place(roomName.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(0, -48), Vector2.zero);
        var members = Text(talk, "Members", 21, Muted);
        members.overflowMode = TextOverflowModes.Ellipsis;
        Place(members.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(0, -84), new Vector2(0, -50));
        var log = Log(talk, "Messages", rounded, 640f);
        Place((RectTransform)log.transform, Vector2.zero, Vector2.one, new Vector2(0, 108), new Vector2(0, -98));
        var write = Line(talk, "Write", 92);
        Place(write, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 92));
        var words = Field(write, rounded, "Write a message. In a group, use a name to ask that person.");
        var send = Button(write, rounded, "Send", Accent, 92, 150);

        Wire.Set(panel.gameObject.AddComponent<ComputerPanel>(), ("boss", boss), ("floor", floor), ("server", server), ("computer", computer), ("company", company),
            ("group", panel.GetComponent<CanvasGroup>()), ("peopleTab", peopleTab), ("chatTab", chatTab), ("chatTabLabel", Changing(chatTab)), ("close", close),
            ("peoplePage", people.GetComponent<CanvasGroup>()), ("personRow", personRow), ("personName", personName), ("personState", personState), ("personMind", personMind),
            ("screen", picture.GetComponent<RawImage>()), ("noScreen", noScreen), ("message", message), ("callIn", callIn), ("callInLabel", Changing(callIn)),
            ("stop", stop), ("stopLabel", Changing(stop)), ("goHome", home), ("goHomeLabel", Changing(home)), ("meeting", meeting), ("meetingLabel", Changing(meeting)), ("answer", answer),
            ("chatPage", chat.GetComponent<CanvasGroup>()), ("roomRow", roomRow), ("roomName", roomName), ("roomMembers", members),
            ("log", log), ("words", words), ("send", send));
    }

    // A phone that slides up from the lower right corner.
    static void Phone(RectTransform root, Sprite rounded, BossController boss, OfficeFloor floor, OfficeServer server, CompanyChat company)
    {
        var glass = new Color(0.985f, 0.987f, 0.99f);
        var all = Group(root, "Boss Phone");
        Stretch(all);
        var phone = Box(all, "Phone", rounded, new Color(0.05f, 0.052f, 0.06f), new Vector2(1, 0), new Vector2(-64, 40), new Vector2(470, 920), 58);
        var frame = Box(phone, "Frame", rounded, new Color(0.62f, 0.63f, 0.65f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, 60);
        Place(frame, Vector2.zero, Vector2.one, new Vector2(-3, -3), new Vector2(3, 3));
        var edge = Box(phone, "Edge", rounded, new Color(0.03f, 0.03f, 0.035f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, 58);
        Stretch(edge);
        var screen = Box(phone, "Screen", rounded, glass, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, 46);
        Stretch(screen, 13, 13);

        var time = Text(screen, "Time", 21, Ink);
        time.fontStyle = FontStyles.Bold;
        Place(time.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(34, -48), new Vector2(-200, -16));
        var island = Box(screen, "Camera", rounded, Color.black, new Vector2(0.5f, 1), new Vector2(0, -15), new Vector2(112, 32), 16);
        island.GetComponent<Image>().raycastTarget = false;
        var away = Button(screen, rounded, "Done", glass, 40, 96);
        Place((RectTransform)away.transform, Vector2.one, Vector2.one, new Vector2(-116, -56), new Vector2(-20, -14));

        var back = Button(screen, rounded, "Chats", Control, 40, 90);
        Place((RectTransform)back.transform, new Vector2(1, 1), Vector2.one, new Vector2(-116, -112), new Vector2(-24, -72));
        var title = Text(screen, "Title", 34, Ink);
        title.fontStyle = FontStyles.Bold;
        title.overflowMode = TextOverflowModes.Ellipsis;
        Place(title.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(26, -112), new Vector2(-124, -66));
        var about = Text(screen, "About", 19, Muted);
        about.overflowMode = TextOverflowModes.Ellipsis;
        Place(about.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(26, -140), new Vector2(-24, -112));

        RectTransform PhonePage(string name)
        {
            var page = Group(screen, name);
            Place(page, Vector2.zero, Vector2.one, new Vector2(14, 92), new Vector2(-14, -150));
            return page;
        }

        var list = PhonePage("Chats Page");
        var row = List(list, rounded, "Chats", 410, 78);
        Stretch((RectTransform)row.transform.parent.parent);

        var talk = PhonePage("Chat Page");
        var log = Log(talk, "Messages", rounded, 275f);
        Place((RectTransform)log.transform, Vector2.zero, Vector2.one, new Vector2(4, 74), new Vector2(-4, 0));
        var write = Line(talk, "Write", 64);
        Place(write, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 64));
        var words = Field(write, rounded, "Message");
        var send = Button(write, rounded, "Send", Accent, 64, 96);

        var going = PhonePage("Life Page");
        var area = going.gameObject.AddComponent<RectMask2D>();
        area.padding = Vector4.zero;
        var life = Text(going, "Words", 24, Ink);
        life.textWrappingMode = TextWrappingModes.Normal;
        life.alignment = TextAlignmentOptions.TopLeft;
        life.lineSpacing = 4;
        life.rectTransform.anchorMin = new Vector2(0, 1);
        life.rectTransform.anchorMax = Vector2.one;
        life.rectTransform.pivot = new Vector2(0.5f, 1f);
        life.rectTransform.sizeDelta = new Vector2(-24, 0);
        life.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        going.gameObject.AddComponent<Image>().color = Color.clear;
        var scroll = going.gameObject.AddComponent<ScrollRect>();
        scroll.content = life.rectTransform;
        scroll.viewport = going;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30f;

        var camera = PhonePage("Camera Page");
        var held = Box(camera, "Last Photo", rounded, Control, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(410, 236), 14);
        held.gameObject.AddComponent<Mask>();
        var photo = new GameObject("Picture", typeof(RectTransform)).AddComponent<RawImage>();
        photo.transform.SetParent(held, false);
        var fit = photo.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        var shutter = Button(camera, rounded, "Take a Photo", Accent, 64, 240);
        Place((RectTransform)shutter.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-120, -330), new Vector2(120, -266));
        var flash = Group(root, "Camera Flash");
        Stretch(flash);
        flash.gameObject.AddComponent<Image>().color = Color.white;
        flash.SetAsLastSibling();
        var flashGroup = flash.GetComponent<CanvasGroup>();
        flashGroup.alpha = 0f;
        flashGroup.interactable = flashGroup.blocksRaycasts = false;
        var lens = Wire.Set(all.gameObject.AddComponent<PhonePhoto>(), ("boss", boss), ("interfaces", root.gameObject.AddComponent<CanvasGroup>()), ("flash", flashGroup));

        var tabs = Line(screen, "Tabs", 60);
        Place(tabs, Vector2.zero, new Vector2(1, 0), new Vector2(18, 22), new Vector2(-18, 82));
        var chatsTab = Button(tabs, rounded, "Chats", Control, 58, 0);
        var lifeTab = Button(tabs, rounded, "Office Life", Control, 58, 0);
        var cameraTab = Button(tabs, rounded, "Camera", Control, 58, 0);
        foreach (var tab in new[] { chatsTab, lifeTab, cameraTab })
        {
            var colors = tab.colors;
            colors.disabledColor = Chosen;
            tab.colors = colors;
        }
        var bar = Box(screen, "Home Bar", rounded, Ink, new Vector2(0.5f, 0), new Vector2(0, 9), new Vector2(140, 5), 3);
        bar.GetComponent<Image>().raycastTarget = false;

        var pocket = Box(root, "Phone in the Pocket", rounded, Panel, new Vector2(1, 0), new Vector2(-32, 28), new Vector2(0, 54));
        Row(pocket, 22, 0);
        var pocketGroup = pocket.gameObject.AddComponent<CanvasGroup>();
        pocketGroup.blocksRaycasts = pocketGroup.interactable = false;
        var pocketLabel = Text(pocket, "Text", 22, Ink);

        var sound = all.gameObject.AddComponent<AudioSource>();
        sound.playOnAwake = false;
        sound.volume = 0.6f;
        Wire.Set(all.gameObject.AddComponent<PhonePanel>(), ("boss", boss), ("floor", floor), ("server", server), ("company", company),
            ("group", all.GetComponent<CanvasGroup>()), ("phone", phone), ("sound", sound), ("buzz", Sounds.Load("PhoneBuzz")), ("time", time), ("title", title), ("about", about),
            ("back", back), ("chatsTab", chatsTab), ("lifeTab", lifeTab), ("chatsLabel", Changing(chatsTab)), ("away", away),
            ("listPage", list.GetComponent<CanvasGroup>()), ("row", row), ("talkPage", talk.GetComponent<CanvasGroup>()), ("log", log), ("words", words), ("send", send),
            ("lifePage", going.GetComponent<CanvasGroup>()), ("life", life), ("cameraTab", cameraTab), ("photoPage", camera.GetComponent<CanvasGroup>()), ("photo", photo), ("shutter", shutter), ("lens", lens), ("pocket", pocketGroup), ("pocketLabel", pocketLabel));
    }

    // A scrolling list down the left side, with one hidden row to copy.
    static ListRow List(RectTransform page, Sprite rounded, string name, float width, float rowHeight)
    {
        var area = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
        area.transform.SetParent(page, false);
        area.GetComponent<Image>().color = Well;
        var rect = (RectTransform)area.transform;
        Place(rect, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(width, 0));
        var content = (RectTransform)new GameObject("Rows", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter)).transform;
        content.SetParent(rect, false);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = Vector2.one;
        content.pivot = new Vector2(0.5f, 1f);
        content.sizeDelta = Vector2.zero;
        var stack = content.GetComponent<VerticalLayoutGroup>();
        stack.spacing = 4;
        stack.childControlWidth = true;
        stack.childControlHeight = true;
        stack.childForceExpandHeight = false;
        content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var scroll = area.GetComponent<ScrollRect>();
        scroll.content = content;
        scroll.viewport = rect;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30f;

        var row = Box(content, "Row", rounded, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, rowHeight));
        Height(row, rowHeight);
        row.gameObject.AddComponent<Button>();
        var tall = rowHeight > 64;
        var title = Text(row, "Name", 25, Ink);
        title.fontStyle = FontStyles.Bold;
        var detail = Text(row, "About", 20, Muted);
        var side = Text(row, "State", 21, Ink);
        detail.overflowMode = TextOverflowModes.Ellipsis;
        side.overflowMode = TextOverflowModes.Ellipsis;
        side.alignment = TextAlignmentOptions.MidlineRight;
        if (tall)
        {
            Place(title.rectTransform, new Vector2(0, 0.45f), Vector2.one, new Vector2(18, 0), new Vector2(-40, -6));
            Place(detail.rectTransform, Vector2.zero, new Vector2(1, 0.48f), new Vector2(18, 6), new Vector2(-18, 0));
            Place(side.rectTransform, new Vector2(1, 0.45f), Vector2.one, new Vector2(-60, 0), new Vector2(-18, -6));
        }
        else
        {
            Place(title.rectTransform, Vector2.zero, new Vector2(0, 1), new Vector2(18, 0), new Vector2(118, 0));
            Place(detail.rectTransform, Vector2.zero, new Vector2(0, 1), new Vector2(122, 0), new Vector2(310, 0));
            Place(side.rectTransform, new Vector2(0, 0), Vector2.one, new Vector2(312, 0), new Vector2(-18, 0));
        }
        return Wire.Set(row.gameObject.AddComponent<ListRow>(), ("back", row.GetComponent<Image>()), ("title", title), ("detail", detail), ("side", side));
    }

    // A scrolling conversation of message bubbles.
    static ChatLog Log(RectTransform parent, string name, Sprite rounded, float widest)
    {
        var area = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
        area.transform.SetParent(parent, false);
        area.GetComponent<Image>().color = Color.clear;
        var rect = (RectTransform)area.transform;
        var content = (RectTransform)new GameObject("Bubbles", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter)).transform;
        content.SetParent(rect, false);
        content.anchorMin = Vector2.zero;
        content.anchorMax = new Vector2(1, 0);
        content.pivot = new Vector2(0.5f, 0f);
        content.sizeDelta = Vector2.zero;
        var stack = content.GetComponent<VerticalLayoutGroup>();
        stack.padding = new RectOffset(0, 0, 8, 8);
        stack.spacing = 10;
        stack.childControlWidth = true;
        stack.childControlHeight = true;
        stack.childForceExpandHeight = false;
        content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var scroll = area.GetComponent<ScrollRect>();
        scroll.content = content;
        scroll.viewport = rect;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30f;

        var row = new GameObject("Message", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        row.transform.SetParent(content, false);
        var side = row.GetComponent<HorizontalLayoutGroup>();
        side.childControlWidth = true;
        side.childControlHeight = true;
        side.childForceExpandWidth = false;
        side.childForceExpandHeight = false;
        var bubble = Box((RectTransform)row.transform, "Bubble", rounded, Control, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, 40), 22);
        bubble.GetComponent<Image>().raycastTarget = false;
        var inside = bubble.gameObject.AddComponent<VerticalLayoutGroup>();
        inside.padding = new RectOffset(20, 20, 12, 13);
        inside.spacing = 2;
        inside.childControlWidth = true;
        inside.childControlHeight = true;
        inside.childForceExpandWidth = false;
        inside.childForceExpandHeight = false;
        var sender = Text(bubble, "Sender", 18, Muted);
        var words = Text(bubble, "Words", 25, Ink);
        words.textWrappingMode = TextWrappingModes.Normal;
        words.alignment = TextAlignmentOptions.TopLeft;
        words.lineSpacing = 6;
        var part = Wire.Set(row.AddComponent<ChatBubble>(), ("row", side), ("back", bubble.GetComponent<Image>()), ("sender", sender), ("words", words),
            ("width", words.gameObject.AddComponent<LayoutElement>()));
        return Wire.Set(area.AddComponent<ChatLog>(), ("scroll", scroll), ("template", part), ("widest", widest));
    }

    // A panel with a soft shadow. The first two children are only its background.
    static RectTransform Sheet(RectTransform parent, string name, Sprite rounded)
    {
        var sheet = Group(parent, name);
        sheet.anchorMin = sheet.anchorMax = sheet.pivot = new Vector2(0.5f, 0.5f);
        var shadow = Box(sheet, "Shadow", OfficeArt.Shadow(), new Color(0.02f, 0.04f, 0.08f, 0.4f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, OfficeArt.Corner);
        Place(shadow, Vector2.zero, Vector2.one, new Vector2(-46, -58), new Vector2(46, 34));
        shadow.GetComponent<Image>().raycastTarget = false;
        shadow.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        var back = Box(sheet, "Back", rounded, Panel, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, 32);
        Stretch(back);
        back.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        return sheet;
    }

    static TMP_InputField Field(RectTransform parent, Sprite rounded, string hint)
    {
        var field = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources { inputField = rounded });
        field.name = "Words";
        field.transform.SetParent(parent, false);
        var input = field.GetComponent<TMP_InputField>();
        var back = field.GetComponent<Image>();
        back.sprite = rounded;
        back.type = Image.Type.Sliced;
        back.pixelsPerUnitMultiplier = OfficeArt.Corner / 20f;
        back.color = Control;
        input.lineType = TMP_InputField.LineType.MultiLineSubmit;
        input.characterLimit = 2000;
        input.customCaretColor = true;
        input.caretColor = Ink;
        input.selectionColor = new Color(0.45f, 0.7f, 1f, 0.6f);
        input.textComponent.fontSize = 25;
        input.pointSize = 25;
        input.textComponent.color = Ink;
        var placeholder = (TMP_Text)input.placeholder;
        placeholder.text = "";
        placeholder.fontSize = 25;
        placeholder.fontStyle = FontStyles.Normal;
        placeholder.color = Muted;
        Wire.Set(placeholder.gameObject.AddComponent<Caption>(), ("words", hint));
        Stretch(input.textViewport, 20, 14);
        Grow(back);
        return input;
    }

    // A button whose words change while the game runs, so no fixed Caption writes them.
    static TMP_Text Changing(Button button)
    {
        var label = button.GetComponentInChildren<TMP_Text>();
        if (label.TryGetComponent<Caption>(out var caption))
        {
            Object.DestroyImmediate(caption);
        }
        return label;
    }

    static void Place(RectTransform item, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        item.anchorMin = anchorMin;
        item.anchorMax = anchorMax;
        item.offsetMin = offsetMin;
        item.offsetMax = offsetMax;
    }

    static RectTransform Group(RectTransform parent, string name)
    {
        var item = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup));
        item.transform.SetParent(parent, false);
        return (RectTransform)item.transform;
    }

    static void Stretch(RectTransform item, float x = 0, float y = 0)
    {
        item.anchorMin = Vector2.zero;
        item.anchorMax = Vector2.one;
        item.offsetMin = new Vector2(x, y);
        item.offsetMax = new Vector2(-x, -y);
    }

    static RectTransform Box(RectTransform parent, string name, Sprite sprite, Color color, Vector2 corner, Vector2 at, Vector2 size, float radius = 16f)
    {
        var item = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)item.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = corner;
        rect.anchorMax = corner;
        rect.pivot = corner;
        rect.anchoredPosition = at;
        rect.sizeDelta = size;
        var image = item.GetComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = OfficeArt.Corner / radius;
        image.color = color;
        return rect;
    }

    static Image Dot(RectTransform parent, string name, Sprite circle, Vector2 anchor, Vector2 at, float size, Color color)
    {
        var rect = Box(parent, name, circle, color, anchor, at, Vector2.one * size);
        rect.pivot = new Vector2(0.5f, 0.5f);
        var image = rect.GetComponent<Image>();
        image.type = Image.Type.Simple;
        image.raycastTarget = false;
        var layout = rect.gameObject.AddComponent<LayoutElement>();
        layout.preferredWidth = size;
        layout.preferredHeight = size;
        return image;
    }

    static void Row(RectTransform box, int pad, int gap)
    {
        var row = box.gameObject.AddComponent<HorizontalLayoutGroup>();
        row.padding = new RectOffset(pad, pad, 0, 0);
        row.spacing = gap;
        row.childAlignment = TextAnchor.MiddleLeft;
        row.childControlWidth = true;
        row.childControlHeight = true;
        row.childForceExpandWidth = false;
        row.childForceExpandHeight = false;
        box.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    static void Column(RectTransform box, int padX, int padY, int gap, bool fixedWidth = false)
    {
        var column = box.gameObject.AddComponent<VerticalLayoutGroup>();
        column.padding = new RectOffset(padX, padX, padY, padY);
        column.spacing = gap;
        column.childControlWidth = true;
        column.childControlHeight = true;
        column.childForceExpandHeight = false;
        column.childForceExpandWidth = fixedWidth;
        var fit = box.gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        fit.horizontalFit = fixedWidth ? ContentSizeFitter.FitMode.Unconstrained : ContentSizeFitter.FitMode.PreferredSize;
    }

    static RectTransform Line(RectTransform parent, string name, float height)
    {
        var item = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        item.transform.SetParent(parent, false);
        var row = item.GetComponent<HorizontalLayoutGroup>();
        row.spacing = 12;
        row.childControlWidth = true;
        row.childControlHeight = true;
        row.childForceExpandWidth = false;
        row.childForceExpandHeight = true;
        item.GetComponent<LayoutElement>().preferredHeight = height;
        item.GetComponent<LayoutElement>().flexibleHeight = 0;
        return (RectTransform)item.transform;
    }

    static TMP_Text Text(RectTransform parent, string name, float size, Color color)
    {
        var item = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        item.transform.SetParent(parent, false);
        var text = item.GetComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.color = color;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.text = "";
        return text;
    }

    static TMP_Text Label(RectTransform parent, string words, float size, Color color)
    {
        var text = Text(parent, words, size, color);
        Wire.Set(text.gameObject.AddComponent<Caption>(), ("words", words));
        return text;
    }

    static Button Button(RectTransform parent, Sprite rounded, string words, Color color, float height, float width = -1)
    {
        var rect = Box(parent, words, rounded, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200, height));
        var layout = rect.gameObject.AddComponent<LayoutElement>();
        layout.preferredHeight = height;
        layout.minHeight = height;
        if (width > 0)
        {
            layout.preferredWidth = width;
        }
        else if (width == 0)
        {
            layout.preferredWidth = 10;
            layout.flexibleWidth = 1;
        }
        var button = rect.gameObject.AddComponent<Button>();
        var colors = button.colors;
        colors.normalColor = color;
        var strong = color == Accent;
        colors.highlightedColor = strong ? Color.Lerp(color, Color.white, 0.14f) : Color.Lerp(color, Color.black, 0.06f);
        colors.selectedColor = color;
        colors.pressedColor = Color.Lerp(color, Color.black, 0.16f);
        colors.disabledColor = new Color(color.r, color.g, color.b, 0.35f);
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        var label = Label(rect, words, height < 54 ? 22 : 25, strong ? Color.white : Ink);
        label.alignment = TextAlignmentOptions.Center;
        Stretch(label.rectTransform);
        return button;
    }

    static Slider Slider(RectTransform parent, string words, float low, float high)
    {
        var line = Line(parent, words, 44);
        var label = Label(line, words, 24, Muted);
        label.gameObject.AddComponent<LayoutElement>().minWidth = 170;
        var circle = OfficeArt.Circle();
        var item = DefaultControls.CreateSlider(new DefaultControls.Resources { background = circle, standard = circle, knob = circle });
        item.name = "Slider";
        item.transform.SetParent(line, false);
        var slider = item.GetComponent<Slider>();
        slider.minValue = low;
        slider.maxValue = high;
        slider.value = 1f;
        foreach (var image in item.GetComponentsInChildren<Image>())
        {
            image.type = Image.Type.Simple;
            image.sprite = image.name == "Handle" ? circle : null;
            image.color = image.name == "Background" ? Control : Accent;
        }
        var track = (RectTransform)item.transform.Find("Background");
        track.anchorMin = new Vector2(0, 0.44f);
        track.anchorMax = new Vector2(1, 0.56f);
        var area = (RectTransform)item.transform.Find("Fill Area");
        area.anchorMin = new Vector2(0, 0.44f);
        area.anchorMax = new Vector2(1, 0.56f);
        ((RectTransform)slider.handleRect).sizeDelta = new Vector2(24, -20);
        Grow(item.GetComponentInChildren<Image>(), item);
        return slider;
    }

    static void Grow(Component part, GameObject on = null)
    {
        var target = on != null ? on : part.gameObject;
        var layout = target.TryGetComponent<LayoutElement>(out var found) ? found : target.AddComponent<LayoutElement>();
        layout.flexibleWidth = 1;
    }

    static void Height(Component part, float height)
    {
        part.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
    }
}
