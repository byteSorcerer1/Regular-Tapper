# Regular Tapper 🐱

**Regular Tapper** is a delightful, interactive desktop companion that visualizes your keyboard and mouse input with an animated avatar. Designed to be lightweight and unobtrusive, it sits on your desktop, reacting to your taps and clicks in real-time.

![Regular Tapper Demo](RegularTapper/regular_tapper.gif)

## ✨ Features

- **Real-Time Visualization**: Watch Regular Tapper animate synchronously with your keystrokes and mouse clicks.
- **Transparent Overlay**: The application runs with a completely transparent background, blending seamlessly into your desktop environment.
- **Click-Through Mode**: By default, the window is "ghosted" (click-through), allowing you to interact with windows behind it without obstruction.
- **Edit Mode**: Easily reposition and resize the avatar to fit your setup.
- **System Tray Integration**: Minimizes quietly to the system tray, keeping your taskbar clutter-free.
- **Dual Paw Animation**: Simulates left and right hand typing for a more dynamic look.
- **Always On Top**: The avatar stays on top of other windows so you never lose sight of it.

## 🚀 Installation

### For Users

1.  Go to the **[Releases](https://github.com/byteSorcerer1/Regular-Tapper/releases)** page.
2.  Download the latest `RegularTapperSetup.exe`.
3.  Run the installer.
4.  Launch **Regular Tapper** from your Desktop or Start Menu.

### For Developers

1.  Clone the repository:
    ```bash
    git clone https://github.com/byteSorcerer1/Regular-Tapper.git
    ```
2.  Open the solution in **Visual Studio 2022**.
3.  Build and run the `RegularTapper` project.

## 🎮 Usage

Once launched, Regular Tapper will sit on your screen and react to your input.

### Keyboard Shortcuts

| Shortcut                   | Action                   | Description                                                                                                                           |
| :------------------------- | :----------------------- | :------------------------------------------------------------------------------------------------------------------------------------ |
| **`Ctrl` + `Shift` + `E`** | **Toggle Edit Mode**     | Enables/Disables the red border. In Edit Mode, you can **drag** the window to move it and use the **bottom-right grip** to resize it. |
| **`Ctrl` + `Shift` + `L`** | **Toggle Click-Through** | Manually toggles the click-through state. Useful if you need to interact with the window itself.                                      |

### Configuration

The application automatically saves your window position and size to `config.json` upon exit, so your setup is preserved for the next session.

## 🛠️ Technologies

- **Language**: C# (.NET 6.0)
- **Framework**: WPF (Windows Presentation Foundation)
- **Input Handling**: Low-level Windows API Hooks (`SetWindowsHookEx`) for global input detection.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## ❤️ Credits

- Developed by **Vernafy Studio**.
