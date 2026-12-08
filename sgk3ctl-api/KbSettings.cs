namespace sgk3ctl_api;

public class KbSettings
{
    public const byte Magic0 = 0x04;
    public const byte PktIsForKeyboard = 0x00;
    public const int ProfileSwitchPayloadIndex = 10;
    public const byte PktHeaderSize = 8;
    public enum Command : byte
    {
        BeginConfiguration = 0x01, // Seems to also disable keyboard input
        EndConfiguration = 0x02,
        GetActiveProfile = 0x03,
        SwitchProfile = 0x04, //And other random crap that i have no clue what it actually is
        GetProp = 0x05,
        SetProp = 0x06,
        MapKeys = 0x08,
        WriteMacro = 0x0A,
        SetColor = 0x11
    }

    public enum Prop : ushort
    {
        AnimationType = 0x0000,
        Brightness = 0x0001,
        AnimationSpeed = 0x0002,
        AnimationDirection = 0x0003,
        RainbowEnabled = 0x0004,
        BaseColor = 0x0005,
        PollingRate = 0x000F
    }

    public enum AnimationType : byte
    {
        Wave = 0x01,
        Drift = 0x02,
        Swirl = 0x03,
        Change = 0x04,
        Pulsating = 0x05,
        Permanent = 0x06,
        Explosion = 0x07,
        Trigger = 0x08,
        Burst = 0x09,
        Chaos = 0x0A,
        CosmicRay = 0x0B,
        Gradient = 0x0C,
        Tide = 0x0D,
        Ball = 0x0E,
        Matrix = 0x0F,
        Ricochet = 0x10,
        Ripple = 0x12,
        Custom = 0x14
    }

    public enum BrightnessLv : byte
    {
        Off = 0x00,
        VeryLow = 0x01,
        Low = 0x02,
        Medium = 0x03,
        High = 0x04,
        Max = 0x05
    }

    public enum PollingRate : byte
    {
        Hz125 = 0x00,
        Hz250 = 0x01,
        Hz500 = 0x02,
        Hz1000 = 0x03,
        BuggyHz1000 = 0xff //Official software bug : When settings are reset using the reset button, the polling rate gets set to 0xff. This is read by the official software as 1000Hz.
    }

    public enum AnimationSpeed : byte
    {
        Snail = 0x05, //Why the fuck are they reversed?
        VerySlow = 0x04,
        Slow = 0x03,
        Medium = 0x02,
        Fast = 0x01,
        Max = 0x00
    }

    public enum AnimationDirection : byte
    {
        LeftToRightOrTopToBottom = 0x00,
        RightToLeftOrBottomToTop = 0xFF,
    }

    public enum Profiles : byte
    {
        Profile1 = 0x00,
        Profile2 = 0x01,
        Profile3 = 0x02
    }
}