using System.Drawing;
using System.Runtime.CompilerServices;
using LibUsbDotNet.LibUsb;
using LibUsbDotNet.Main;

namespace sgk3ctl_api;
using LibUsbDotNet;

public class Sgk3DeviceManager
{
    private const ushort Vendor = 0x0c45;
    private const ushort Product = 0x8513;
    private UsbDevice _dev = null;
    private UsbContext _usbCtx = null;
    private UsbEndpointReader _configReaderEp = null;
    
    readonly UsbSetupPacket _setupPacket = new UsbSetupPacket
    {
        RequestType = 0x21,   // Class, Host-to-Device, Interface
        Request     = 0x09,   // SET_REPORT
        Value       = 0x0204, // Feature report 
        Index       = 1,      // Interface number
        Length      = 64      // Fixed packet size for SGK3
    };
    
    /// <summary>
    /// Initializes a new instance of the Sgk3DeviceManager class and automatically finds the Sharkoon SGK3 device, opens it,
    /// detaches the kernel driver and claims the required interfaces if usePermanentConnection is set to true.
    /// </summary>
    /// <exception cref="Sgk3NotFoundException">Thrown when no SGK3 keyboard is found.</exception>
    /// 
    public Sgk3DeviceManager()
    {
        _usbCtx = new UsbContext();
        AutoConnect(true);
    }
    
    /// <summary>
    /// Releases the claimed SGK3 interfaces, Re-attaches the kernel driver and closes the USB connection.
    /// </summary>
    public void Close()
    {
        try
        {
            _dev.ResetDevice(); //Let's reset first for good measure, this should make KB freezing less likely
            int interfaceNumber = _dev.Configs[0].Interfaces[1].Number;
            _dev.ReleaseInterface(interfaceNumber);
            _dev.AttachKernelDriver(interfaceNumber);
            _dev.Close();
        }
        catch (Exception e) //Don't crash the program when we try to close a connection that is already closed
        {
            
        }
    }
    
    /// <summary>
    /// Resets the USB connection to the keyboard. Should be used when sending a command breaks KB input,
    /// for example, after changing lighting animation. Don't ask me why it happens, I don't know.
    /// </summary>
    /// <exception cref="Sgk3NotFoundException">Thrown when no SGK3 keyboard is found.</exception>
    public void Reset()
    {
       Close();
       AutoConnect(true);
    }

    private void AutoConnect(bool detachKernelDriver)
    {
        try
        {
            _dev = (UsbDevice)_usbCtx.List().First(x => x.VendorId == Vendor && x.ProductId == Product);
        }
        catch (InvalidOperationException)
        {
            throw new Sgk3NotFoundException();
        }
        
        _dev.Open();
        int interfaceNumber = _dev.Configs[0].Interfaces[1].Number;
        if(detachKernelDriver) _dev.DetachKernelDriver(interfaceNumber);
        _dev.ClaimInterface(interfaceNumber);
        _configReaderEp = _dev.OpenEndpointReader(ReadEndpointID.Ep02, 64, EndpointType.Interrupt);
    }
    
    /// <summary>
    /// Sends a control packet to the SGK3 Keyboard.
    /// </summary>
    /// <param name="msg">Data to send</param>
    /// <returns>the response/status update sent by the keyboard.</returns>
    public Sgk3Packet SendControlPacket(byte[] msg)
    {
        int result = _dev.ControlTransfer(_setupPacket, msg, 0, msg.Length);
        Thread.Sleep(50); //This is used to avoid stalling and libusb failing the next transfer with -32 or other weird shit
        
        //Get status update
        byte[] received = new byte[64];
        _configReaderEp.Read(received, 0, received.Length, 1000,out _);
        
        return new Sgk3Packet(received);
    }
    
    /*
    /// <summary>
    /// Reads a packet from the endpoint where KB config data is sent to the host.
    /// </summary>
    /// <returns>Packet that has been read</returns>
    public byte[] GetConfigPacket()
    {
        byte[] buf = new byte[64];
        _configReaderEp.Read(buf, 0, buf.Length, 1000, out _);
        return buf;
    }
    */
    
    /// <summary>
    /// Turn off LEDs and KB input. Used as a "Begin configuration state". It's reccomended that you call this before
    /// sending several configuration commands, or KB input may break and LEDs will flash too many times.
    /// </summary>
    public void BeginConfiguration()
    {
        byte[] msg = PacketMaker.MakeDisableLedsPkt();
        SendControlPacket(msg);
        
    }
    
    /// <summary>
    /// Turn on LEDs and KB input, and resets the connection. Used as "End configurations state". 
    /// </summary>
    public void EndConfiguration()
    {
        byte[] msg = PacketMaker.MakeEnableLedsPkt();
        SendControlPacket(msg);
        Reset();
    }
    
    /// <summary>
    /// Turn on LEDs and KB input, without resetting the connection. Used as "End configurations state". Not reccomended, use <see cref="EndConfiguration"/> instead.
    /// </summary>
    public void EndConfigurationWithoutReset()
    {
        byte[] msg = PacketMaker.MakeEnableLedsPkt();
        SendControlPacket(msg);
    }
    
    
    
    /*FIXME : All methods that set or get a prop only work on profile 1 for now*/

    #region GetProps
    /// <summary>
    /// Gets the current brightness level.
    /// </summary>
    /// <returns>Current brightness level</returns>
    public KbSettings.BrightnessLv GetBrightness()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.Brightness, 1);
        Sgk3Packet received = SendControlPacket(msg);
        return (KbSettings.BrightnessLv)received.payload[0];;
    }
    
    /// <summary>
    /// Gets the current base color.
    /// </summary>
    /// <returns>Current base color</returns>
    public Color GetBaseColor()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.BaseColor, 3);
        Sgk3Packet received = SendControlPacket(msg);
        return Color.FromArgb(255, received.payload[0], received.payload[1], received.payload[2]);
    }
    
    /// <summary>
    /// Gets the current state of the Rainbow mode.
    /// </summary>
    /// <returns>If rainbow mode is enabled or not</returns>
    public bool GetRainbowEnabled()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.RainbowEnabled, 1);
        Sgk3Packet received = SendControlPacket(msg);
        return Convert.ToBoolean(received.payload[0]);
    }

    /// <summary>
    /// Gets the current polling rate.
    /// </summary>
    /// <returns>Current polling rate</returns>
    public KbSettings.PollingRate GetPollingRate()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.PollingRate, 1);
        Sgk3Packet received = SendControlPacket(msg);
        return (KbSettings.PollingRate)received.payload[0];;
    }
    
    /// <summary>
    /// Gets the current animation type.
    /// </summary>
    /// <returns>Current animation type</returns>
    public KbSettings.AnimationType GetAnimationType()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.AnimationType, 1);
        Sgk3Packet received = SendControlPacket(msg);
        return (KbSettings.AnimationType)received.payload[0];;
    }
    
    /// <summary>
    /// Gets the current animation speed.
    /// </summary>
    /// <returns>Current animation speed</returns>
    public KbSettings.AnimationSpeed GetAnimationSpeed()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.AnimationSpeed, 1);
        Sgk3Packet received = SendControlPacket(msg);
        return (KbSettings.AnimationSpeed)received.payload[0];
    }
    
    /// <summary>
    /// Gets the current animation direction.
    /// </summary>
    /// <returns>Current animation direction</returns>
    public KbSettings.AnimationDirection GetAnimationDirection()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.AnimationDirection, 1);
        Sgk3Packet received = SendControlPacket(msg);
        return (KbSettings.AnimationDirection)received.payload[0];;
    }
    

    #endregion
    
    #region SetProps
    /// <summary>
    /// Sets the base color of the keyboard. RGB values will be used.
    /// </summary>
    /// <param name="color"></param>
    public void SetBaseColor(Color color)
    {
        byte[] msg = PacketMaker.MakeChangeBaseColorPkt(color);
        SendControlPacket(msg);
    }

    /// <summary>
    /// Sets the brightness of the keyboard
    /// </summary>
    /// <param name="brightness"></param>
    /// <returns>Returns whether the supplied parameter is valid.</returns>
    public bool SetBrightness(KbSettings.BrightnessLv brightness)
    {
        if (!Enum.IsDefined(brightness)) return false;
        byte[] msg = PacketMaker.MakeSetBrightnessPkt(brightness);
        SendControlPacket(msg);
        return true;
    }
    
    /// <summary>
    /// Sets the polling rate of the keyboard.
    /// </summary>
    /// <param name="rate"></param>
    /// <returns>Returns whether the supplied parameter is valid.</returns>
    public bool SetPollingRate(KbSettings.PollingRate rate)
    {
        if(!Enum.IsDefined<KbSettings.PollingRate>(rate)) return false;
        byte[] msg = PacketMaker.MakeSetPollingRatePkt(rate);
        SendControlPacket(msg);
        return true;
    }

    /// <summary>
    /// Sets the animation type of the Keyboard.
    /// </summary>
    /// <param name="anim"></param>
    /// <returns>Returns whether the supplied parameter is valid.</returns>
    public bool SetAnimationType(KbSettings.AnimationType anim)
    {
        if(!Enum.IsDefined(anim)) return false;
        byte[] msg = PacketMaker.MakeChangeAnimPkt(anim);
        SendControlPacket(msg);
        return true;
    }

    /// <summary>
    /// Enables Rainbow / "RGB" mode. Has no effect in custom mode.
    /// </summary>
    /// <param name="enabled"></param>
    public void SetRainbowEnabled(bool enabled)
    {
        byte[] msg = PacketMaker.MakeSetRainbowEnabledPkt(enabled);
        SendControlPacket(msg);
    }

    /// <summary>
    /// Sets the speed of the animation.
    /// </summary>
    /// <param name="spd"></param>
    /// <returns>Returns whether the supplied parameter is valid.</returns>
    public bool SetAnimationSpeed(KbSettings.AnimationSpeed spd)
    {
        if(!Enum.IsDefined(spd)) return false;
        byte[] msg = PacketMaker.MakeSetAnimationSpeedPkt(spd);
        SendControlPacket(msg);
        return true;
    }

    /// <summary>
    /// Sets the direction of the animation. If a vertical or horizontal animation is used is determined by the currently active animation.  
    /// </summary>
    /// <param name="direction"></param>
    /// <returns>Returns whether the supplied parameter is valid.</returns>
    public bool SetAnimationDirection(KbSettings.AnimationDirection direction)
    {
        if(!Enum.IsDefined(direction)) return false;
        byte[] msg = PacketMaker.MakeSetAnimationDirectionPkt(direction);
        SendControlPacket(msg);
        return true;
    }
    
    #endregion
    
    /// <summary>
    /// Switches the currently active KB profile. Experimental.
    /// </summary>
    /// <param name="profile"></param>
    /// <returns>Returns whether the supplied parameter is valid.</returns>
    public bool SwitchProfile(KbSettings.Profiles profile)
    {
        if(!Enum.IsDefined(profile)) return false;
        byte[] msg = PacketMaker.MakeSetActiveProfilePkt(profile);
        SendControlPacket(msg);
        return true;
    }
    
    /// <summary>
    /// Gets the currently active profile
    /// </summary>
    /// <returns>Currently active profile</returns>
    public KbSettings.Profiles GetActiveProfile()
    {
        byte[] msg = PacketMaker.MakeGetActiveProfilePkt();
        return (KbSettings.Profiles)SendControlPacket(msg).payload[0];
    }
    
    /// <summary>
    /// Sets the color of a single key's custom mode.
    /// </summary>
    /// <param name="key"></param>
    /// <param name="color"></param>
    /// <returns>Returns whether the supplied keycode is valid.</returns>
    public bool SetCustomKeyColor(RgbKeymapISO key, Color color)
    {
        if (!Enum.IsDefined(key)) return false;
        byte[] msg = PacketMaker.MakeSingleCustomKeyPkt(key, color);
        SendControlPacket(msg);
        return true;
    }
    
    /// <summary>
    /// Sets libusb's log level.
    /// </summary>
    /// <param name="lv"></param>
    public void SetLibUsbLogLevel(LogLevel lv)
    {
        _usbCtx.SetDebugLevel(lv);
    }
}

[Serializable]
public class Sgk3NotFoundException : Exception
{
    public Sgk3NotFoundException() : base("Could not find the SGK3 Mech device."){}
    public Sgk3NotFoundException(string message) : base("Could not find the SGK3 Mech device."){}
    public Sgk3NotFoundException(string message, Exception inner) : base("Could not find the SGK3 Mech device.", inner){}
}

