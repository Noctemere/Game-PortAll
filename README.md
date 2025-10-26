# Game Port-All 🎮

A beautiful, modern game launcher application for Windows that lets you organize and launch all your games from one central platform.

## Features

✨ **Add Games Manually** - Browse and add any game executable to your library  
🚀 **Quick Launch** - Launch games with a single click  
💾 **Persistent Storage** - Your game library is automatically saved  
🗑️ **Easy Management** - Remove games from your library anytime  
🎨 **Modern UI** - Beautiful dark theme with smooth interactions  

## Requirements

- Windows 10 or later
- .NET 8.0 SDK

## How to Run

1. Make sure you have .NET 8.0 SDK installed
2. Open a terminal in the project directory
3. Run the following command:

```bash
dotnet run
```

## How to Build

To create an executable:

```bash
dotnet publish -c Release -r win-x64 --self-contained false
```

The executable will be in: `bin\Release\net8.0-windows\win-x64\publish\`

## How to Use

1. **Launch the app** - Run `dotnet run` or the built executable
2. **Add a game** - Click the "Add New Game" button
3. **Browse for the game** - Select the game's .exe file
4. **Name your game** - The name will auto-fill, but you can customize it
5. **Launch games** - Click the "Launch" button next to any game
6. **Remove games** - Click the trash icon to remove a game from your library

## Data Storage

Your game library is saved at:
```
%APPDATA%\GamePortAll\games.txt
```

Note: Removing a game from the library does NOT delete the actual game files.

## Future Enhancement Ideas

- Auto-detect games from common launchers (Steam, Epic, etc.)
- Add custom game icons/images
- Track playtime statistics
- Add categories and tags
- Search and filter functionality
- Favorite games
- Grid view option
- Import/Export game library

## License

Free to use and modify for personal use.
