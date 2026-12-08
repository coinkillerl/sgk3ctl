namespace sgk3ctl_api;

public enum RgbKeymapISO : ushort
{
    //Rows : From top to bottom, left to right (numpad is excluded), Layout is ISO UK
    //Row 1 : Total keys = 16
    Esc = 0x0000,
    F1 = 0x0003,
    F2 = 0x0006,
    F3 = 0x0009,
    F4 = 0x000c,
    F5 = 0x000f,
    F6 = 0x0012,
    F7 = 0x0015,
    F8 = 0x0018,
    F9 = 0x001b,
    F10 = 0x001e,
    F11 = 0x0021,
    F12 = 0x0024,
    PrintScreen = 0x002a,
    ScrollLock = 0x002d,
    Pause = 0x0030,

    //Row 2 : Total keys = 17
    Tilde = 0x003f,
    A1 = 0x0042,
    A2 = 0x0045,
    A3 = 0x0048,
    A4 = 0x004b,
    A5 = 0x004e,
    A6 = 0x0051,
    A7 = 0x0054,
    A8 = 0x0057,
    A9 = 0x005A,
    A0 = 0x005d,
    Dash = 0x0060,
    Equals = 0x0063,
    Backspace = 0x0066,
    Insert = 0x0069,
    Home = 0x006c,
    PageUp = 0x006f,

    //Row 3 : Total keys = 17
    Tab = 0x007e,
    Q = 0x0081,
    W = 0x0084,
    E = 0x0087,
    R = 0x008a,
    T = 0x008d,
    Y = 0x0090,
    U = 0x0093,
    I = 0x0096,
    O = 0x0099,
    P = 0x009c,
    LeftBracket = 0x009f,
    RightBracket = 0x00a2,
    Enter = 0x00e4, //LAYOUT QUIRK : May be 0x00a5 (ISO Hash) in ANSI layout
    Delete = 0x00a8,
    End = 0x00ab,
    PageDown = 0x00ae,

    //Row 4 : Total keys = 13 +1 Unknown
    CapsLock = 0x00bd,
    A = 0x00c0,
    S = 0x00c3,
    D = 0x00c6,
    F = 0x00c9,
    G = 0x00cc,
    H = 0x00cf,
    J = 0x00d2,
    K = 0x00d5,
    L = 0x00d8,
    Semicolon = 0x00db,
    Quote = 0x00de,
    Unk0R4 = 0x00e1,
    Hash = 0x00a5, //LAYOUT QUIRK : May be 0x00e4 (ISO Enter) in ANSI layout

    //Row 5 : Total keys = 14 +2 Unknown
    LeftShift = 0x00fc,
    Backslash = 0x00ff,
    Z = 0x0102,
    X = 0x0105,
    C = 0x0108,
    V = 0x010b,
    B = 0x010e,
    N = 0x0111,
    M = 0x0114,
    Comma = 0x0117,
    Period = 0x011a,
    Slash = 0x011d,
    Unk0R5 = 0x0120,
    RightShift = 0x0123,
    Unk1R5 = 0x0126,
    ArrowUp = 0x0129,

    //Row 6 : Total keys = 11 +6 Unknown
    LeftControl = 0x013b,
    Windows = 0x013e,
    Alt = 0x0141,
    Space = 0x0144,
    AltGr = 0x0147,
    Fn = 0x014a,
    Menu = 0x014d,
    Unk0R6 = 0x0150,
    RightControl = 0x0153,
    Unk1R6 = 0x0156,
    Unk2R6 = 0x0159,
    Unk3R6 = 0x015c,
    Unk4R6 = 0x015f,
    Unk5R6 = 0x0162,
    ArrowLeft = 0x0165,
    ArrowDown = 0x0168,
    ArrowRight = 0x016b,

    //Numpad Row 1 : Total keys = 4
    NumLock = 0x0072,
    NumSlash = 0x0075,
    NumAsterisk = 0x0078,
    NumMinus = 0x007b, //Kadet's docs (They refer to the ANSI layout) say this is 0x007a, but he most likely made a mistake.

    //Numpad Row 2 : Total keys = 4
    Num7 = 0x00b1,
    Num8 = 0x00b4,
    Num9 = 0x00b7,
    NumPlus = 0x00ba,

    //Numpad Row 3 : Total keys = 3
    Num4 = 0x00f0,
    Num5 = 0x00f3,
    Num6 = 0x00f6,

    //Numpad Row 4 : Total keys = 4
    Num1 = 0x012f,
    Num2 = 0x0132,
    Num3 = 0x0135,
    NumEnter = 0x0138,

    //Numpad row 5 : Total keys = 2
    Num0 = 0x0171,
    NumDelete = 0x0174

}