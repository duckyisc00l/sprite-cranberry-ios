// Touch controls for the iPhone port (skill step C6 style: simple, see-through, round).
// The game reads keys and the mouse through UnityEngine.Input. ci/touch/patch.py points
// those calls in the game's own scripts at TInput, which passes the real input through
// unchanged and adds the on-screen controls on top, so the game logic stays 1:1:
//   joystick         -> "Horizontal" / "Vertical"
//   drag right side  -> "Mouse X" / "Mouse Y"
//   SPACE            -> Space and the left mouse button (the game's "use", as its hints say)
//   E                -> E (interact)           RMB   -> right mouse button (shake the soda)
//   SHIFT (held)     -> LeftShift (run)        ITEM  -> scroll wheel up (next item)
//   ESC              -> Escape (pause)
// The controls show only while the game has the cursor locked (gameplay). In menus a tap is
// a mouse click, as Unity already does with touches. Using a controller hides them; a touch
// brings them back.
// Lab: launch argument -labAutoKeys "sec:Key:hold,sec:move:x:y:dur,sec:look:dx:dy:dur,sec:tap:fx:fy".
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class TInput
{
    internal static readonly HashSet<KeyCode> held = new HashSet<KeyCode>(), down = new HashSet<KeyCode>(), up = new HashSet<KeyCode>();
    internal static Vector2 move, look;
    internal static float scroll;
    internal static bool active;   // controls on screen (gameplay)

    static bool Locked => Cursor.lockState == CursorLockMode.Locked;

    public static float GetAxis(string name) => Axis(name, UnityEngine.Input.GetAxis(name));
    public static float GetAxisRaw(string name) => Axis(name, UnityEngine.Input.GetAxisRaw(name));

    static float Axis(string name, float real)
    {
        switch (name)
        {
            case "Horizontal": return Mathf.Clamp(real + move.x, -1f, 1f);
            case "Vertical": return Mathf.Clamp(real + move.y, -1f, 1f);
            // while playing, touches must not turn into mouse movement; only the look area does
            case "Mouse X": return (Locked && Input.touchCount > 0 ? 0f : real) + look.x;
            case "Mouse Y": return (Locked && Input.touchCount > 0 ? 0f : real) + look.y;
            default: return real;
        }
    }

    public static bool GetKey(KeyCode k) => UnityEngine.Input.GetKey(k) || held.Contains(k);
    public static bool GetKeyDown(KeyCode k) => UnityEngine.Input.GetKeyDown(k) || down.Contains(k);
    public static bool GetKeyUp(KeyCode k) => UnityEngine.Input.GetKeyUp(k) || up.Contains(k);

    // A touch is also a left click (Unity's mouse emulation). While playing, that would fire the
    // "use" action whenever the joystick is touched, so then only the SPACE button clicks.
    static bool RealMouse => !(Locked && Input.touchCount > 0);
    public static bool GetMouseButton(int b) => (RealMouse && UnityEngine.Input.GetMouseButton(b)) || held.Contains(KeyCode.Mouse0 + b);
    public static bool GetMouseButtonDown(int b) => (RealMouse && UnityEngine.Input.GetMouseButtonDown(b)) || down.Contains(KeyCode.Mouse0 + b);
    public static bool GetMouseButtonUp(int b) => (RealMouse && UnityEngine.Input.GetMouseButtonUp(b)) || up.Contains(KeyCode.Mouse0 + b);
    public static bool anyKeyDown => UnityEngine.Input.anyKeyDown || down.Count > 0;
    public static Vector3 mousePosition => UnityEngine.Input.mousePosition;
    public static Vector2 mouseScrollDelta => UnityEngine.Input.mouseScrollDelta + new Vector2(0f, scroll);
    public static int touchCount => UnityEngine.Input.touchCount;
    public static Touch[] touches => UnityEngine.Input.touches;
}

[DefaultExecutionOrder(-10000)]
public class TouchControls : MonoBehaviour
{
    class Btn { public string label; public KeyCode[] keys; public Vector2 pos; public float r; public bool hold; public RectTransform rt; public Image img; public int finger = -1; public bool scroll; }

    readonly List<Btn> btns = new List<Btn>();
    RectTransform root, stickBase, stickKnob;
    Canvas canvas;
    int stickFinger = -1, lookFinger = -1;
    Vector2 stickCenter, lastLook;
    float stickRadius;
    bool hiddenByPad;
    readonly List<(float t, string a)> lab = new List<(float, string)>();
    readonly List<(float end, KeyCode k)> labHeld = new List<(float, KeyCode)>();
    Vector2 labMove, labLook; float labMoveEnd, labLookEnd;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!Application.isMobilePlatform && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-labTouch") < 0) return;
        var go = new GameObject("TouchControls");
        DontDestroyOnLoad(go);
        go.AddComponent<TouchControls>();
    }

    static Sprite circle;
    static Sprite Circle()
    {
        if (circle) return circle;
        const int n = 128;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                float a = Mathf.Clamp01((1f - d) * n / 2f);           // soft edge
                float ring = d > 0.9f ? 1f : 0.55f;                    // brighter rim
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * ring));
            }
        tex.Apply();
        return circle = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
    }

    void Start()
    {
        canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;
        root = (RectTransform)transform;

        stickRadius = 150f;
        stickBase = MakeCircle("Stick", stickRadius * 2f, 0.22f);
        stickKnob = MakeCircle("Knob", stickRadius * 0.9f, 0.45f);
        stickKnob.SetParent(stickBase, false);

        // right-hand cluster, positions in reference pixels from the bottom-right corner
        AddButton("SPACE", new Vector2(-230, 230), 115, false, KeyCode.Space, KeyCode.Mouse0);
        AddButton("E", new Vector2(-440, 170), 80, false, KeyCode.E);
        AddButton("RMB", new Vector2(-170, 450), 80, false, KeyCode.Mouse1);
        AddButton("SHIFT", new Vector2(-400, 380), 80, true, KeyCode.LeftShift);
        var item = AddButton("ITEM", new Vector2(-620, 140), 70, false);
        item.scroll = true;
        AddButton("ESC", new Vector2(0, 0), 55, false, KeyCode.Escape);   // top-left, placed in Layout

        ParseLab();
        Layout();
    }

    RectTransform MakeCircle(string name, float size, float alpha)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(root, false);
        rt.sizeDelta = new Vector2(size, size);
        var img = go.GetComponent<Image>();
        img.sprite = Circle();
        img.color = new Color(1f, 1f, 1f, alpha);
        img.raycastTarget = false;
        return rt;
    }

    Btn AddButton(string label, Vector2 pos, float r, bool hold, params KeyCode[] keys)
    {
        var b = new Btn { label = label, keys = keys, pos = pos, r = r, hold = hold };
        b.rt = MakeCircle("Btn " + label, r * 2f, 0.28f);
        b.img = b.rt.GetComponent<Image>();
        var t = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        t.rectTransform.SetParent(b.rt, false);
        t.rectTransform.sizeDelta = b.rt.sizeDelta;
        t.text = label;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = Mathf.RoundToInt(r * (label.Length > 3 ? 0.42f : 0.6f));
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = new Color(1f, 1f, 1f, 0.85f);
        t.raycastTarget = false;
        btns.Add(b);
        return b;
    }

    // Keep everything clear of the notch and the home bar (Screen.safeArea), in canvas units.
    void Layout()
    {
        float k = 1080f / Screen.height;
        Rect safe = Screen.safeArea;
        float left = safe.xMin * k + 40f, right = (Screen.width - safe.xMax) * k + 40f, bottom = safe.yMin * k + 30f, top = (Screen.height - safe.yMax) * k + 30f;
        Vector2 size = new Vector2(Screen.width * k, 1080f);
        stickCenter = new Vector2(left + stickRadius + 60f, bottom + stickRadius + 40f);
        Place(stickBase, stickCenter, size);
        stickKnob.anchoredPosition = Vector2.zero;
        foreach (var b in btns)
        {
            if (b.label == "ESC") Place(b.rt, new Vector2(left + b.r, size.y - top - b.r), size);
            else Place(b.rt, new Vector2(size.x - right + b.pos.x, bottom + b.pos.y), size);
        }
    }

    static void Place(RectTransform rt, Vector2 p, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = Vector2.zero;
        rt.anchoredPosition = p;
    }

    Vector2 ToCanvas(Vector2 screen) => screen * (1080f / Screen.height);

    void Update()
    {
        TInput.down.Clear();
        TInput.up.Clear();
        TInput.scroll = 0f;
        TInput.look = Vector2.zero;

        bool playing = Cursor.lockState == CursorLockMode.Locked;
        var g = UnityEngine.InputSystem.Gamepad.current;   // a controller in use hides the touch controls (G3)
        if (g != null && (g.leftStick.ReadValue().sqrMagnitude > 0.1f || g.rightStick.ReadValue().sqrMagnitude > 0.1f
            || g.buttonSouth.isPressed || g.buttonEast.isPressed || g.buttonWest.isPressed || g.buttonNorth.isPressed
            || g.startButton.isPressed || g.leftTrigger.isPressed || g.rightTrigger.isPressed)) hiddenByPad = true;
        if (Input.touchCount > 0) hiddenByPad = false;
        bool show = playing && !hiddenByPad;
        if (canvas.enabled != show) { canvas.enabled = show; if (!show) ReleaseAll(); }
        TInput.active = show;

        if (show)
        {
            Layout();
            foreach (var t in Input.touches) OnTouch(t);
        }
        RunLab();
    }

    void OnTouch(UnityEngine.Touch t)
    {
        Vector2 p = ToCanvas(t.position);
        if (t.phase == TouchPhase.Began)
        {
            foreach (var b in btns)
                if (b.finger < 0 && Vector2.Distance(p, b.rt.anchoredPosition) <= b.r * 1.15f)
                {
                    b.finger = t.fingerId;
                    Press(b, true);
                    return;
                }
            if (stickFinger < 0 && p.x < Screen.width * (1080f / Screen.height) * 0.4f) { stickFinger = t.fingerId; Stick(p); return; }
            if (lookFinger < 0 && p.x >= Screen.width * (1080f / Screen.height) * 0.4f) { lookFinger = t.fingerId; lastLook = t.position; return; }
        }
        bool end = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
        if (t.fingerId == stickFinger)
        {
            if (end) { stickFinger = -1; TInput.move = Vector2.zero; stickKnob.anchoredPosition = Vector2.zero; }
            else Stick(p);
        }
        else if (t.fingerId == lookFinger)
        {
            if (end) lookFinger = -1;
            else
            {
                // pixels of drag -> the same scale as a PC mouse ("Mouse X" is about 0.1 per pixel)
                Vector2 d = (t.position - lastLook) * (1080f / Screen.height) * 0.12f;
                TInput.look += d;
                lastLook = t.position;
            }
        }
        else
            foreach (var b in btns)
                if (b.finger == t.fingerId && end) { b.finger = -1; Press(b, false); }
    }

    void Stick(Vector2 p)
    {
        Vector2 d = Vector2.ClampMagnitude(p - stickCenter, stickRadius);
        stickKnob.anchoredPosition = d;
        Vector2 v = d / stickRadius;
        TInput.move = v.magnitude < 0.15f ? Vector2.zero : v;
    }

    void Press(Btn b, bool on)
    {
        b.img.color = new Color(1f, 1f, 1f, on ? 0.5f : 0.28f);
        if (b.scroll) { if (on) TInput.scroll += 1f; return; }
        foreach (var k in b.keys)
        {
            if (on) { if (TInput.held.Add(k)) TInput.down.Add(k); }
            else if (TInput.held.Remove(k)) TInput.up.Add(k);
        }
    }

    void ReleaseAll()
    {
        foreach (var b in btns) if (b.finger >= 0) { b.finger = -1; Press(b, false); }
        stickFinger = lookFinger = -1;
        TInput.move = Vector2.zero;
    }

    // ---- lab hooks (Simulator tests): -labAutoKeys "sec:Key:hold,sec:move:x:y:dur,sec:look:dx:dy:dur"
    void ParseLab()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-labAutoKeys");
        if (i < 0 || i + 1 >= args.Length) return;
        foreach (var part in args[i + 1].Split(','))
        {
            int c = part.IndexOf(':');
            if (c > 0 && float.TryParse(part.Substring(0, c), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var t))
                lab.Add((t, part.Substring(c + 1)));
        }
        Debug.Log("lab: " + lab.Count + " scripted inputs");
    }

    static float F(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);

    void RunLab()
    {
        float now = Time.realtimeSinceStartup;
        for (int i = lab.Count - 1; i >= 0; i--)
        {
            if (lab[i].t > now) continue;
            var a = lab[i].a.Split(':');
            lab.RemoveAt(i);
            Debug.Log("lab: " + string.Join(":", a));
            if (a[0] == "move") { labMove = new Vector2(F(a[1]), F(a[2])); labMoveEnd = now + F(a[3]); }
            else if (a[0] == "look") { labLook = new Vector2(F(a[1]), F(a[2])); labLookEnd = now + F(a[3]); }
            else if (System.Enum.TryParse<KeyCode>(a[0], out var k))
            {
                if (TInput.held.Add(k)) TInput.down.Add(k);
                labHeld.Add((now + (a.Length > 1 ? F(a[1]) : 0.15f), k));
            }
        }
        for (int i = labHeld.Count - 1; i >= 0; i--)
            if (labHeld[i].end <= now) { if (TInput.held.Remove(labHeld[i].k)) TInput.up.Add(labHeld[i].k); labHeld.RemoveAt(i); }
        if (now < labMoveEnd) TInput.move = labMove; else if (labMoveEnd > 0) { TInput.move = Vector2.zero; labMoveEnd = 0; }
        if (now < labLookEnd) TInput.look += labLook * Time.deltaTime;
    }
}
