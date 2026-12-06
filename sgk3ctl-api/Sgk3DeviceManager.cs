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
    /// <returns>the LibUsb result code.</returns>
    public int SendControlPacket(byte[] msg, bool waitForStatusUpdate = true)
    {
        int result = _dev.ControlTransfer(_setupPacket, msg, 0, msg.Length);
        Thread.Sleep(50); //This is used to avoid stalling and libusb failing the next transfer with -32 or other weird shit
        if (waitForStatusUpdate == true)
        {
            byte[] received = new byte[64];
            _configReaderEp.Read(received, 1000, out _);
        }
        
        return result;
    }
    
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
        SendControlPacket(msg, false);
        return (KbSettings.BrightnessLv)GetConfigPacket()[KbSettings.pktHeaderSize];
    }
    
    /// <summary>
    /// Gets the current base color.
    /// </summary>
    /// <returns>Current base color</returns>
    public Color GetBaseColor()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.BaseColor, 3);
        SendControlPacket(msg, false);
        msg = GetConfigPacket();
        return Color.FromArgb(255, msg[KbSettings.pktHeaderSize], msg[KbSettings.pktHeaderSize+1], msg[KbSettings.pktHeaderSize+2]);
    }
    
    /// <summary>
    /// Gets the current state of the Rainbow mode.
    /// </summary>
    /// <returns>If rainbow mode is enabled or not</returns>
    public bool GetRainbowEnabled()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.RainbowEnabled, 1);
        SendControlPacket(msg, false);
        return Convert.ToBoolean(GetConfigPacket()[KbSettings.pktHeaderSize]);
    }

    /// <summary>
    /// Gets the current polling rate.
    /// </summary>
    /// <returns>Current polling rate</returns>
    public KbSettings.PollingRate GetPollingRate()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.PollingRate, 1);
        SendControlPacket(msg, false);
        return (KbSettings.PollingRate)GetConfigPacket()[KbSettings.pktHeaderSize];
    }
    
    /// <summary>
    /// Gets the current animation type.
    /// </summary>
    /// <returns>Current animation type</returns>
    public KbSettings.AnimationType GetAnimationType()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.AnimationType, 1);
        SendControlPacket(msg, false);
        return (KbSettings.AnimationType)GetConfigPacket()[KbSettings.pktHeaderSize];
    }
    
    /// <summary>
    /// Gets the current animation speed.
    /// </summary>
    /// <returns>Current animation speed</returns>
    public KbSettings.AnimationSpeed GetAnimationSpeed()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.AnimationSpeed, 1);
        SendControlPacket(msg, false);
        byte[] result = GetConfigPacket();
        return (KbSettings.AnimationSpeed)result[KbSettings.pktHeaderSize];
    }
    
    /// <summary>
    /// Gets the current animation direction.
    /// </summary>
    /// <returns>Current animation direction</returns>
    public KbSettings.AnimationDirection GetAnimationDirection()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.AnimationDirection, 1);
        SendControlPacket(msg, false);
        return (KbSettings.AnimationDirection)GetConfigPacket()[KbSettings.pktHeaderSize];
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
    public void SetBrightness(KbSettings.BrightnessLv brightness)
    {
        byte[] msg = PacketMaker.MakeSetBrightnessPkt(brightness);
        SendControlPacket(msg);
    }
    
    /// <summary>
    /// Sets the polling rate of the keyboard.
    /// </summary>
    /// <param name="rate"></param>
    public void SetPollingRate(KbSettings.PollingRate rate)
    {
        byte[] msg = PacketMaker.MakeSetPollingRatePkt(rate);
        SendControlPacket(msg);
    }

    /// <summary>
    /// Sets the animation type of the Keyboard.
    /// </summary>
    /// <param name="anim"></param>
    public void SetAnimationType(KbSettings.AnimationType anim)
    {
        byte[] msg = PacketMaker.MakeChangeAnimPkt(anim);
        SendControlPacket(msg);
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
    public void SetAnimationSpeed(KbSettings.AnimationSpeed spd)
    {
        byte[] msg = PacketMaker.MakeSetAnimationSpeedPkt(spd);
        SendControlPacket(msg);
    }

    /// <summary>
    /// Sets the direction of the animation. If a vertical or horizontal animation is used is determined by the currently active animation.  
    /// </summary>
    /// <param name="direction"></param>
    public void SetAnimationDirection(KbSettings.AnimationDirection direction)
    {
        byte[] msg = PacketMaker.MakeSetAnimationDirectionPkt(direction);
        SendControlPacket(msg);
    }
    
    #endregion
    
    /// <summary>
    /// Switches the currently active KB profile.
    /// </summary>
    /// <param name="profile"></param>
    public void SwitchProfile(KbSettings.Profiles profile)
    {
        //if (iHaveABackupOfAnOriginalProfileSwitchPkt == false) return;
        byte[] msg = PacketMaker.MakeSetActiveProfilePkt(profile);
        SendControlPacket(msg);
    }
    
    public void SetLibUsbDebugLevel(LogLevel lv)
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

