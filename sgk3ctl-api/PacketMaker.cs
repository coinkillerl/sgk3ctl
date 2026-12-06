using sgk3ctl_api;
using System.Drawing;

namespace sgk3ctl_api;

public class PacketMaker
{
    public struct Packet
    {
        public Packet()
        {
            
        }
        public byte magic = KbSettings.magic0;
        public byte[] checksum = new byte[2]; //The keyboard doesn't even seem to validate it, so who fucking cares?
        public byte cmd;
        public byte len = 56;
        public ushort addr;
        public byte isPktForHost = KbSettings.pktIsForKeyboard;
        public byte[] payload = new byte[56];
    }
    
    protected internal static byte[] MakeEnableLedsPkt()
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.EndConfiguration;
        pkt.len = 0;
        
        return pktStructToByteArr(pkt);
    }
    
    //This also disable KB input
    protected internal static byte[] MakeDisableLedsPkt()
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.BeginConfiguration;
        pkt.len = 0;
        
        return pktStructToByteArr(pkt);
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
        pkt.addr = (ushort)KbSettings.Prop.BaseColor;
        pkt.len = 3;
        pkt.payload[0] = baseColor.R;
        pkt.payload[1] = baseColor.G;
        pkt.payload[2] = baseColor.B;
        
        
        return pktStructToByteArr(pkt);
    }
    protected internal static byte[] MakeChangeAnimPkt(KbSettings.AnimationType anim)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.addr = (ushort)KbSettings.Prop.AnimationType;
        pkt.len = 1;
        pkt.payload[0] = (byte)anim;
        
        
        return pktStructToByteArr(pkt);
    }

    protected internal static byte[] MakeSetBrightnessPkt(KbSettings.BrightnessLv brigthness)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.addr = (ushort)KbSettings.Prop.Brightness;
        pkt.len = 1;
        pkt.payload[0] = (byte)brigthness;
        
        return pktStructToByteArr(pkt);
    }

    protected internal static byte[] MakeSetPollingRatePkt(KbSettings.PollingRate rate)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.addr = (ushort)KbSettings.Prop.PollingRate;
        pkt.len = 1;
        pkt.payload[0] = (byte)rate;
        
        return pktStructToByteArr(pkt);
    }
    
    protected internal static byte[] MakeSetRainbowEnabledPkt(bool enable)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.len = 1;
        pkt.addr = (ushort)KbSettings.Prop.RainbowEnabled;
        if(enable) pkt.payload[0] = 1;
        else pkt.payload[0] = 0;
        
        return pktStructToByteArr(pkt);
    }

    protected internal static byte[] MakeSetAnimationDirectionPkt(KbSettings.AnimationDirection direction)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.len = 1;
        pkt.addr = (ushort)KbSettings.Prop.AnimationDirection;
        pkt.payload[0] = (byte)direction;
        
        return pktStructToByteArr(pkt);
    }
    
    protected internal static byte[] MakeSetAnimationSpeedPkt(KbSettings.AnimationSpeed spd)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SetProp;
        pkt.len = 1;
        pkt.addr = (ushort)KbSettings.Prop.AnimationSpeed;
        pkt.payload[0] = (byte)spd;
        
        return pktStructToByteArr(pkt);
    }

    protected internal static byte[] MakeSetActiveProfilePkt(KbSettings.Profiles profile)
    {
        //FIXME : Don't brick my keyboard
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.SwitchProfile;
        pkt.addr = KbSettings.profileSwitchPayloadIndex;
        pkt.len = 1;
        pkt.payload[0] = (byte)profile;
        
        return pktStructToByteArr(pkt);
    }

    protected internal static byte[] MakeGetPropPkt(KbSettings.Prop prop, byte len)
    {
        Packet pkt = new Packet();
        pkt.cmd = (byte)KbSettings.Command.GetProp;
        pkt.addr = (ushort)prop;
        pkt.len = len;
        return pktStructToByteArr(pkt);
    }

    public static byte[] pktStructToByteArr(Packet pkt)
    {
        List<Byte> data = new List<byte>();
        data.Add(pkt.magic);
        data.AddRange(pkt.checksum);
        data.Add(pkt.cmd);
        data.Add(pkt.len);
        data.AddRange(BitConverter.GetBytes(pkt.addr));
        data.Add(pkt.isPktForHost);
        data.AddRange(pkt.payload);
        return data.ToArray();
    }
    
    
    
    
    //TODO : Add packet for custom mode
}