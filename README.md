<img src=".github/images/logo.svg" alt="UndimOLED logo" width="96" height="96">

# UndimOLED

A small Windows tray app for OLED monitors that dim themselves while you work. It shows a faint white flash every 2 minutes, so the monitor sees that the picture changes.

## Why I made it

My OLED monitor (a Philips Evnia 42M2N8900) gets darker by itself when I work in small windows for a while, and no setting in its menu stops that. I think the monitor protects itself against a picture that stands still, but that's a guess. Opening a bright website brought the brightness back, so I made something that does that for me, only much less visible.

On my monitor a white flash of 3% didn't bring the brightness back, and one of 10% without a fade did. The white steps therefore run from 4% to 10%, in steps of 1%. Whether repeating that flash with the app's fade prevents the next dim isn't proven yet. I made it for my own monitor, so on yours another step may be needed, or none may work.

## Setup

There's no installer, just one file:

1. Download `UndimOLED.exe` from the [releases page](https://github.com/RMWMStevens/UndimOLED/releases) and put it in a folder of your choice.
2. Run it. Its icon appears in the tray, next to the clock, although Windows may hide it behind the arrow there.

The app isn't signed, so Windows may show a warning the first time.

If you want it to start with Windows, press Win + R, type `shell:startup` and press Enter. Then put a shortcut to `UndimOLED.exe` in the folder that opens.

To get rid of it, exit the app and delete the file and the folder `%LOCALAPPDATA%\UndimOLED`.

## Usage

Start it before the screen dims, because starting a program can already bring the brightness back. Then wait for a dim:

1. **The screen is dim:** press Ctrl + Alt + F9. Each press tries the next of 9 steps: a small grey block, a dark window, and then a full screen white of 4%, 5%, 6%, 7%, 8%, 9% and 10%. A white flash also fades in and out, 1 second each. Wait until a step is gone before you press either hotkey, because a press during a step is ignored.
2. **The brightness is back:** press Ctrl + Alt + F10. The app remembers that step and repeats it every 2 minutes from now on.

If the screen still dims after that, press Ctrl + Alt + F9 again: it starts just above the step you saved. Both are in the menu of the tray icon too, and so is **Exit**.

⚠️ Steps 3 to 9 fill the whole screen with white. Don't use them if you're sensitive to flashes.

## When it does nothing

- A game, a video or another app is full screen, borderless windows included. When one starts during a flash, the flash stops.
- The desktop is in front, or the PC is locked.
- You haven't touched the mouse or keyboard for 5 minutes. The monitor may dim then, because that's what it's for.

A game in a normal window looks like any other program to Windows, so there it does keep flashing.

## Good to know

- Your monitor dims to protect itself against burn-in. This app works against that while you use the PC, so that risk is yours.
- It only uses the main screen, and you can't change the hotkeys or the 2 minutes.
- It asks Windows which window is in front and when the last input was. It doesn't open other programs, fake input or use a driver, and it never goes online.
- `%LOCALAPPDATA%\UndimOLED` holds the saved step and a log with the times you used one of the two hotkeys and the kind of window (never its title) a flash came in front of.

## How the fade stays smooth

White at 4% is only 10 of the 255 brightness levels a screen has, so a plain fade shows about 10 jumps, and on a black background you see each one. So every pixel gets a slightly different opacity, and they reach the next level at different moments. Measured at 3%, the softest step at the time, in December 2026: on my screen the pattern turned one fade into 103 small steps instead of 14 large ones (7 up and 7 down).

## Build it yourself

You need the .NET SDK version that `global.json` names, and Visual Studio or its Build Tools with the **Desktop development with C++** workload for the native exe.

```powershell
dotnet test --solution UndimOLED.slnx
dotnet publish src/UndimOLED -c Release -r win-x64
```

The exe is then in `src/UndimOLED/bin/Release/net10.0-windows/win-x64/publish`, and needs no .NET on the PC that runs it.

## Licence

You may view and fork this repository on GitHub. All other rights are reserved, see [LICENSE](LICENSE). The exe contains parts of .NET, which have their own licence: see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
