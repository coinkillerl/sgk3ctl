using sgk3ctl_api;
using System.Drawing;

namespace sgk3ctl_api;

public class PacketMaker
{
    struct Packet
    {
        public Packet()
        {
            
        }
        public byte magic = KbSettings.magic0;
        public byte[] checksum = new byte[2];
        public byte cmd;
        public byte len = 56;
        public ushort setProp;
        public byte magic2 = KbSettings.magic1;
        public byte[] payload = new byte[56];
    }
    
    protected internal static byte[] MakeEnableLedsPkt()
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.EnableLed;
        pkt.len = 0;
        
        List<Byte> data = new List<byte>();
        data.Add(pkt.magic);
        data.AddRange(pkt.checksum);
        data.Add(pkt.cmd);
        data.Add(pkt.len);
        data.AddRange(BitConverter.GetBytes(pkt.setProp));
        data.Add(pkt.magic2);
        data.AddRange(pkt.payload);
        return data.ToArray();
    }
    
    //This also disable KB input
    protected internal static byte[] MakeDisableLedsPkt()
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.DisableLed;
        pkt.len = 0;
        
        List<Byte> data = new List<byte>();
        data.Add(pkt.magic);
        data.AddRange(pkt.checksum);
        data.Add(pkt.cmd);
        data.Add(pkt.len);
        data.AddRange(BitConverter.GetBytes(pkt.setProp));
        data.Add(pkt.magic2);
        data.AddRange(pkt.payload);
        return data.ToArray();
    }

    /*IMPORTANT : This does not change the default color in CUSTOM mode. Base color isn't actually
     used in custom code, instead the official config tool tracks which keys should use a custom color in a
     .ini file, all keys not present will use a default color (specified in some config file.)
     When setting a new default color, all keys in the keyboard will be updated, split in several PKTs
     using the correct keymap offset in Address. The payload then contains the RGB value for as many
     keys as it can fit in 56 bytes.*/
    protected internal static byte[] MakeChangeBaseColorPkt(Color baseColor)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.setProp = (ushort)KbSettings.Prop.BaseColor;
        pkt.len = 3;

        pkt.payload[0] = baseColor.R;
        pkt.payload[1] = baseColor.G;
        pkt.payload[2] = baseColor.B;
        
        List<Byte> data = new List<byte>();
        data.Add(pkt.magic);
        data.AddRange(pkt.checksum);
        data.Add(pkt.cmd);
        data.Add(pkt.len);
        data.AddRange(BitConverter.GetBytes(pkt.setProp));
        data.Add(pkt.magic2);
        data.AddRange(pkt.payload);
        return data.ToArray();
    }
    protected internal static byte[] MakeChangeAnimPkt(KbSettings.AnimationType anim)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.setProp = (ushort)KbSettings.Prop.AnimationType;
        pkt.len = 1;

        pkt.payload[0] = (byte)anim;
        
        List<Byte> data = new List<byte>();
        data.Add(pkt.magic);
        data.AddRange(pkt.checksum);
        data.Add(pkt.cmd);
        data.Add(pkt.len);
        data.AddRange(BitConverter.GetBytes(pkt.setProp));
        data.Add(pkt.magic2);
        data.AddRange(pkt.payload);
        return data.ToArray();
    }

    protected internal static byte[] MakeChangeBrightnessPkt(KbSettings.BrightnessLv brigthness)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.setProp = (ushort)KbSettings.Prop.Brightness;
        pkt.len = 1;

        pkt.payload[0] = (byte)brigthness;
        
        List<Byte> data = new List<byte>();
        data.Add(pkt.magic);
        data.AddRange(pkt.checksum);
        data.Add(pkt.cmd);
        data.Add(pkt.len);
        data.AddRange(BitConverter.GetBytes(pkt.setProp));
        data.Add(pkt.magic2);
        data.AddRange(pkt.payload);
        return data.ToArray();
    }

    protected internal static byte[] MakeSetPollingRatePkt(KbSettings.PollingRate rate)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.setProp = (ushort)KbSettings.Prop.PollingRate;
        pkt.len = 1;

        pkt.payload[0] = (byte)rate;
        
        List<Byte> data = new List<byte>();
        data.Add(pkt.magic);
        data.AddRange(pkt.checksum);
        data.Add(pkt.cmd);
        data.Add(pkt.len);
        data.AddRange(BitConverter.GetBytes(pkt.setProp));
        data.Add(pkt.magic2);
        data.AddRange(pkt.payload);
        return data.ToArray();
    }
    
    protected internal static byte[] MakeSetRainbowEnabledPkt(bool enable)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.len = 1;
        pkt.setProp = (ushort)KbSettings.Prop.RainbowEnabled;
        if(enable) pkt.payload[0] = 1;
        else pkt.payload[0] = 0;
        
        List<Byte> data = new List<byte>();
        data.Add(pkt.magic);
        data.AddRange(pkt.checksum);
        data.Add(pkt.cmd);
        data.Add(pkt.len);
        data.AddRange(BitConverter.GetBytes(pkt.setProp));
        data.Add(pkt.magic2);
        data.AddRange(pkt.payload);
        return data.ToArray();
    }

    protected internal static byte[] MakeSetAnimationDirectionPkt(KbSettings.AnimationDirection direction)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.len = 1;
        pkt.setProp = (ushort)KbSettings.Prop.AnimationDirection;
        pkt.payload[0] = (byte)direction;
        
        List<Byte> data = new List<byte>();
        data.Add(pkt.magic);
        data.AddRange(pkt.checksum);
        data.Add(pkt.cmd);
        data.Add(pkt.len);
        data.AddRange(BitConverter.GetBytes(pkt.setProp));
        data.Add(pkt.magic2);
        data.AddRange(pkt.payload);
        return data.ToArray();
    }
    
    protected internal static byte[] MakeSetAnimationSpeedPkt(KbSettings.AnimationSpeed spd)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.len = 1;
        pkt.setProp = (ushort)KbSettings.Prop.AnimationSpeed;
        pkt.payload[0] = (byte)spd;
        
        List<Byte> data = new List<byte>();
        data.Add(pkt.magic);
        data.AddRange(pkt.checksum);
        data.Add(pkt.cmd);
        data.Add(pkt.len);
        data.AddRange(BitConverter.GetBytes(pkt.setProp));
        data.Add(pkt.magic2);
        data.AddRange(pkt.payload);
        return data.ToArray();
    }
    
    
    //TODO : Add packet for custom mode
}