# VirusTrackerUI

## Introduction

VirusTrackerUI is a basic prototype built using .NET to simulate how a virus detection system might work. It is **not a full-featured antivirus** but rather an educational model that scans the **plain text contents** of files to detect simulated virus patterns.

## Initializing a .NET Project

To create a new .NET project similar to VirusTrackerUI with Avalonia UI, follow these steps:

### Install .NET SDK 8.0

- **Windows**: Download from [Microsoft's .NET download page](https://dotnet.microsoft.com/download).
- **Linux**: Install using your package manager, e.g., for Ubuntu:
  ```bash
  sudo apt-get update
  sudo apt-get install -y dotnet-sdk-8.0
  ```

### Create a New Avalonia Project

Initialize a new Avalonia MVVM project:
```bash
dotnet new avalonia.mvvm -o VirusTrackerUI
cd VirusTrackerUI
```

This creates a basic Avalonia project structure with MVVM support.

### Add Required NuGet Packages

Install necessary packages for database access and UI components:
```bash
dotnet add package System.Data.OleDb
dotnet add package MsBox.Avalonia
dotnet add package DialogHost.Avalonia
dotnet add package Newtonsoft.Json
```

These packages support MS Access connectivity, message boxes, dialog hosting, and JSON handling, as used in VirusTrackerUI.

### Set Up Project Structure

- Create directories for `Assets`, `bin`, and `obj`.
- Add Avalonia XAML files (e.g., `MainWindow.axaml`, `AboutPopup.axaml`) and their code-behind files.
- Include a `Program.cs` for application entry and a database file (`viruscodes.mdb`).

### Add MS Access Database

- Place `viruscodes.mdb` in the root drive's `VDS` directory (e.g., `C:\VDS\viruscodes.mdb` on Windows or `/VDS/viruscodes.mdb` on Linux).
- Update connection strings in your code (e.g., in `ScanManager.cs`) to point to this location.

## Installation

### Clone the Repository

```bash
git clone https://github.com/ackerman-sh/VirusTrackerUI
cd VirusTrackerUI
```

### Verify .NET SDK Installation

Check the installed version:
```bash
dotnet --version
```

Ensure it reports 8.0 or higher.

### Set Up MS Access Database

- Ensure `viruscodes.mdb` is in the `VDS` directory of the root drive.
- If not present, copy the database file as per the code in `ScanManager.cs`.

### Verify Dependencies

Ensure required native libraries are available:

- **Linux**: `libHarfBuzzSharp.so`, `libSkiaSharp.so` (in `bin/Debug/net8.0/runtimes/linux-x64/native`).
- **Windows**: `av_libglesv2.dll`, `libHarfBuzzSharp.dll`, `libSkiaSharp.dll` (in `bin/Debug/net8.0/runtimes/win-x64/native`).

## Building the Project

The project can be built for Linux and Windows using the `dotnet publish` command with the `--self-contained true` flag to include all dependencies.

### Linux Build

```bash
dotnet publish VirusTrackerUI.csproj -c Release -r linux-x64 --self-contained true -o ./bin/Release/net8.0/linux-x64/publish
```

### Windows Build

```bash
dotnet publish VirusTrackerUI.csproj -c Release -r win-x64 --self-contained true -o ./bin/Release/net8.0/win-x64/publish
```

**Output**: The executable (`VirusTrackerUI` on Linux, `VirusTrackerUI.exe` on Windows) and dependencies will be in `bin/Release/net8.0/[platform]/publish`.

## Usage

### Run the Application

Navigate to the publish directory:
```bash
cd bin/Release/net8.0/[platform]/publish
```

Run the executable:

- **Linux**: `./VirusTrackerUI`
- **Windows**: `VirusTrackerUI.exe`

### Scanning Files/Folders

- Select "Scan File," "Scan Folder," or "Scan Drives" from the main interface.
- View the generated report listing infected files and their status.
- Choose to delete infected files immediately or move them to the virus vault.

### Updating the Virus Database

- Use "Add Code" to manually input new virus signatures via the UI.
- Use "Delete Code" to remove outdated virus signatures from the database.

### Managing the Virus Vault

- View infected file locations stored in the vault using `VaultPopup`.
- Select files for permanent deletion when ready.

### Exiting the Application

- Use the "Exit" option from the menu to close the application safely.

## Project Structure

```
VirusTrackerUI/
├── AboutPopup.axaml(.cs)        # About dialog UI and logic
├── AddCodePopup.axaml(.cs)      # UI for adding virus codes
├── DeleteCodePopup.axaml(.cs)   # UI for deleting virus codes
├── ScanFilePopup.axaml(.cs)     # UI for scanning individual files
├── ScanFolderPopup.axaml(.cs)   # UI for scanning folders
├── MainWindow.axaml(.cs)        # Main application window
├── ScanManager.cs               # Core scanning logic
├── SimpleMessageBox.axaml(.cs)  # Custom message box UI
├── VaultPopup.axaml(.cs)        # Virus vault management UI
├── Assets/                      # Images (alien.png, scan_spinner.gif)
├── bin/                         # Build outputs (Debug/Release)
├── obj/                         # Intermediate build files
├── KeyCode.json                 # Configuration for virus codes
├── VirusTrackerUI.csproj        # Project file
├── VirusTrackerUI.sln           # Solution file
├── Program.cs                   # Application entry point
```
