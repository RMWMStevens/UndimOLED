<img src=".github/images/logo.svg" alt="UndimOLED logo" width="96" height="96">

# UndimOLED

A small Windows tray app for OLED monitors that dim themselves while you work. It shows a faint white flash now and then, so the monitor sees that the picture changes. The tray menu sets the brightness, the frequency and the flash length. The defaults are 4%, every 2 minutes, normal flash.

## Why I made it

My OLED monitor (a Philips Evnia 42M2N8900) gets darker by itself when I work in small windows for a while, and no setting in its menu stops that. I think the monitor protects itself against a picture that stands still, but that's a guess. Opening a bright website brought the brightness back, so I made something that does that for me, only much less visible.

On my monitor a white flash of 3% didn't bring the brightness back, and one of 10% without a fade did. The app therefore offers 3% to 10% and starts at 4%, the lowest that worked for me. Whether repeating that flash with the app's fade prevents the next dim isn't proven yet. I made it for my own monitor, so on yours another brightness may be needed, or none may work.

## Setup

⚠️ The flash fills the whole screen with white, short and faint. Don't use the app if you're sensitive to flashes.

There's no installer, just one file:

1. Download `UndimOLED.exe` from the [releases page](https://github.com/RMWMStevens/UndimOLED/releases) and put it in a folder of your choice.
2. Run it. Its icon appears in the tray, next to the clock, although Windows may hide it behind the arrow there. It flashes by itself from this first start.

The app isn't signed, so Windows may show a warning the first time.

To start it with Windows by hand, press Win+R, enter `shell:startup`, and make a shortcut there to `UndimOLED.exe` in a folder that stays. The app does not copy itself or make this shortcut. If you ticked **Start with Windows** in an older version, switch `UndimOLED` off under Task Manager, Startup apps first, so the app does not start twice.

To get rid of it, exit the app, delete any shortcut you made in the Startup folder, and delete the file and the folder `%LOCALAPPDATA%\UndimOLED`. If you ticked **Start with Windows** in an older version, also switch `UndimOLED` off under Task Manager, Startup apps.

## Usage

Click the tray icon for the menu:

- **Brightness: 4%** opens a list from 3% to 10%. The screen flashes right away to show you how intense the flash will be. Not while a game or video is full screen.
- **Frequency: 2 min** opens a list of 1, 2, 3, 4 and 5 minutes. The new frequency counts from the last flash, so a shorter one can flash at the next check.
- **Flash: Normal** opens a list of five lengths: Shortest (0.7 s), Short (1.2 s), Normal (2.2 s), Long (4.2 s) and Longest (6.2 s), each the time of the whole flash. The screen flashes right away at the picked length. Not while a game or video is full screen.
- **Exit** stops the app.

The tooltip next to the clock shows your picks, such as `4%, every 2 min, normal flash`. They are saved in `%LOCALAPPDATA%\UndimOLED\settings.txt` and survive a restart.

## When it does nothing

- A game, a video or another app is full screen, borderless windows included. When one starts during a flash, the flash stops, and the wait starts over.
- The desktop is in front, or the PC is locked.
- You haven't touched the mouse or keyboard for 5 minutes. The monitor may dim then, because that's what it's for.

A game in a normal window looks like any other program to Windows, so there it does keep flashing.

## Good to know

- Your monitor dims to protect itself against burn-in. This app works against that while you use the PC, so that risk is yours.
- It only uses the main screen.
- It asks Windows which window is in front and when the last input was. It doesn't open other programs, fake input or use a driver, and it never goes online.
- `%LOCALAPPDATA%\UndimOLED` holds `settings.txt` with your picks and a `log.txt` with the start, each change of a setting and the kind of window (never its title) a flash came in front of.

## How the fade stays smooth

White at 4% is only 10 of the 255 brightness levels a screen has, so a plain fade shows about 10 jumps, and on a black background you see each one. So every pixel gets a slightly different opacity, and they reach the next level at different moments. Measured at 3%, the softest brightness, with the normal flash, in December 2026: on my screen the pattern turned one fade into 103 small jumps instead of 14 large ones (7 up and 7 down).

## Build it yourself

You need the .NET SDK version that `global.json` names, and Visual Studio or its Build Tools with the **Desktop development with C++** workload for the native exe.

```powershell
dotnet test --solution UndimOLED.slnx
dotnet publish src/UndimOLED -c Release -r win-x64
```

The exe is then in `src/UndimOLED/bin/Release/net10.0-windows/win-x64/publish`, and needs no .NET on the PC that runs it.

## Licence

You may view and fork this repository on GitHub. All other rights are reserved, see [LICENSE](LICENSE). The exe contains parts of .NET, which have their own licence: see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
