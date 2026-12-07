<p align="center"><image src="SGK3ctl_logo.png" height="300px" s/></p>

# SGK3CTL
Tool to configure the Sharkoon SGK3 Mech keyboard on Linux, written in C#.

## WARNING
This is pre-alpha software and the API is not ready in any way, shape or form. Sending bad commands and/or bad args may cause issues and maybe in the worst brick the keyboard.
Keep in mind that there is no known way to fully reset the keyboard's onboard memory, so exercise extreme caution when using the API and don't send packets that contain random crap that you don't know what it does.
Neither me nor any contributor is responsible for bricked keyboards, house fires or thermonuclear wars caused by the use of this software, improper or not.

## Features
The API library includes the following features :
- Automatic KB Device discovery and connection
- Change KB polling rate
- Change lighting animations
- Change the base color of the animation
- Change animation speed
- Change animation direction
- Toggle Rainbow Mode ON or OFF
- Change LED brightness
- Get current keyboard settings
- Profile Switching (experimental)
- Get currently active profile

A GUI or a TUI for users to configure the keyboard is planned. For now, configure the keyboard using the API
in a new C# project.

## Unsupported features

- Configuring profiles other than Profile 1 (Coming Soon, maybe)
- Per-key custom colors (coming soon)
- Getting per-key custom color configuration (The official software does not read it at all, and i can't just send random crap to the keyboard
to find out if a command to do this even exists, because i'd risk bricking it)
- Macros and keymappings
- Official support for non Linux-OSes will not be provided. It may work, but it will not be tested. However, feel free to send PRs for compatibility with other OSes.

## Usage/Examples

```csharp
Sgk3DeviceManager mgr = new Sgk3DeviceManager(); //Automatically find and connect to the SGK3 mech keyboard

mgr.BeginConfiguration();  //Turn off LEDs and disables KB input
mgr.SetBrightness(KbSettings.BrightnessLv.Max); //Set profile 1 brightness to 0x05 (Max value)    
mgr.EndConfiguration(); //Turn on LEDs and re-enables KB input
        
Console.WriteLine("Brightness = "+mgr.GetBrightness()); //Gets Profile 1's current brightness level from the KB's onboard memory
        
mgr.Close(); //Closes the connection to the KB.
```

## Contributing

AI-assisted contributions will not be rejected as long as the submitter proves that he knows what the AI has shat out, and commit messages must not be written by AI. Obvious AI slop submissions will be rejected.


## Thanks to
 - Kacper Donat for his reverse engineering work. His documentation can be found [here](https://git.kadet.net/PG/OS/raw/branch/master/build/skiller-sgk3.pdf)
 - LibUsbDotNet

