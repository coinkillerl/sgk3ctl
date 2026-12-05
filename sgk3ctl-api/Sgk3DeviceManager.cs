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
        _configReaderEp = _dev.OpenEndpointReader(ReadEndpointID.Ep02, 64, EndpointType.Interrupt);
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
        _dev.ResetDevice();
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
    
    /// <summary>
    /// Sends a control packet to the SGK3 Keyboard.
    /// </summary>
    /// <param name="msg">Data to send</param>
    /// <returns>the LibUsb result code.</returns>
    public int SendControlPacket(byte[] msg)
    {
        int result = _dev.ControlTransfer(_setupPacket, msg, 0, msg.Length);
        Thread.Sleep(50); //This is used to avoid stalling and libusb failing the next transfer with -32 or other weird shit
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
    
    /*FIXME : All methods that set or get a prop only work on profile 1 for now*/

    /// <summary>
    /// Gets the current brightness level.
    /// </summary>
    /// <returns>Current brightness level</returns>
    public byte GetBrightness()
    {
        byte[] msg = PacketMaker.MakeGetPropPkt(KbSettings.Prop.Brightness, 1);
        SendControlPacket(msg);
        return GetConfigPacket()[KbSettings.pktHeaderSize];
    }
    
    
    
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
    
    /// <summary>
    /// !!!!!!!!!!!!!!!!! DO NOT USE !!!!!!!!!!!!!!!!!!!!
    /// This is supposed to change the active profile, but it writes stuff it shouldn't write and breaks the official config software
    /// with some macro onboard mem full error thingy. Before you use this, ensure you have a backup of a profile switch packet
    /// sent from the original software, then set <paramref name="iHaveABackupOfAnOriginalProfileSwitchPkt"/> to TRUE.
    /// </summary>
    /// <param name="profile"></param>
    public void SwitchProfile(KbSettings.Profiles profile, bool iHaveABackupOfAnOriginalProfileSwitchPkt = false)
    {
        if (iHaveABackupOfAnOriginalProfileSwitchPkt == false) return;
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

