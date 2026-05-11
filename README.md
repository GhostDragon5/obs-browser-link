# BrowserLink

OBS Browser Source Bundler - A WPF application for managing and displaying widget links in OBS.

## Screenshots

![App Locked](images/Screenshot_1.jpg)

![App Unlocked](images/Screenshot_2.jpg)

## Features

- **Lock Mode**: Enable stream mode, editing disabled
- **Widget Management**: Add, edit, and remove links
- **Auto-Generate**: Automatic HTML generation on changes
- **Alert Integration**: Widgets can display alerts via postMessage
- **System Tray**: Runs in background, minimizes to tray
- **Import/Export**: JSON files for backup and import
- **Modern UI**: Dark design with rounded corners

## Installation

1. Add widget URLs in the app (Label + URL)
2. Copy the generated URL into OBS as a Browser Source
3. Done!

## Alert Messages

Widgets can send alerts via postMessage:

```javascript
// Show alert (Widget Index 0)
parent.postMessage({ widgetIndex: 0 }, "*");
```

## Files

- `%APPDATA%\BrowserLink\links.json` - Saved links
- `%APPDATA%\BrowserLink\settings.json` - App settings
- `%USERPROFILE%\Documents\obs-browserlink\output.html` - Generated HTML file

## Tech Stack

- .NET 8.0 WPF
- Windows Forms (for System Tray)
- Newtonsoft.Json

## Credits

Created for OBS streamers.
