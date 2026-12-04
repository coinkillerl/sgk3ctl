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
    readonly UsbSetupPacket _setupPacket = new UsbSetupPacket
    {
        RequestType = 0x21,   // Class, Host-to-Device, Interface
        Request     = 0x09,   // SET_REPORT
        Value       = 0x0200, // Feature report 
        Index       = 1,      // Interface number
        Length      = 64      // Fixed packet size for SGK3
    };
    
    /// <summary>
    /// Initializes a new instance of the Sgk3DeviceManager class and automatically finds the Sharkoon SGK3 device, opens it,
    /// detaches the kernel driver and claims the required interfaces.
    /// </summary>
    /// <exception cref="Sgk3NotFoundException">Thrown when no SGK3 keyboard is found.</exception>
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
        int interfaceNumber = _dev.Configs[0].Interfaces[1].Number;
        _dev.ReleaseInterface(interfaceNumber);
        _dev.AttachKernelDriver(interfaceNumber);
        _dev.Close();
    }
    
    /// <summary>
    /// Resets the USB connection to the keyboard. Should be used when sending a command breaks KB input,
    /// for example, after changing lighting animation. Don't ask me why it happens, I don't know.
    /// </summary>
    /// <exception cref="Sgk3NotFoundException">Thrown when no SGK3 keyboard is found.</exception>
    public void Reset()
    {
        _dev.ResetDevice();
        AutoConnect(false);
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
}

[Serializable]
public class Sgk3NotFoundException : Exception
{
    
    public Sgk3NotFoundException() : base(){}
    public Sgk3NotFoundException(string message) : base("Could not find the SGK3 Mech device."){}
    public Sgk3NotFoundException(string message, Exception inner) : base("Could not find the SGK3 Mech device.", inner){}
}