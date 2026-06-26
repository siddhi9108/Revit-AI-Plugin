# ABRSamples.Revit

<p align="center">
  <strong>🎓 A Training Resource for AutoBimRoute (ABR) Students 🎓</strong>
</p>

---

This is a sample Revit plugin created as an educational resource for **AutoBimRoute (ABR)** company students. It demonstrates best practices for building Revit add-ins using the **MVVM (Model-View-ViewModel)** architectural pattern with **WPF** and the **CommunityToolkit.Mvvm** library.

> **Note:** This project is designed as a learning template for students enrolled in ABR's Revit API development courses. Feel free to use it as a starting point for your own projects!

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Building the Application](#building-the-application)
- [Customization Guide](#customization-guide)
- [API Reference](#api-reference)
- [License](#license)

## 🎯 Overview

This project serves as a **starter template** for Revit plugin development. It demonstrates:

- Clean MVVM architecture for separation of concerns
- WPF data binding with the CommunityToolkit.Mvvm library
- Revit ribbon UI creation (tabs, panels, buttons)
- External command implementation
- Best practices for Revit add-in development

## ✨ Features

- **MVVM Pattern**: Clean separation between UI, business logic, and data
- **CommunityToolkit.Mvvm**: Modern MVVM library with source generators for reduced boilerplate
- **Revit UI Helpers**: Reusable utilities for creating ribbon elements
- **Sample DataGrid**: Demonstrates data binding with add/remove functionality
- **Multi-Version Support**: Build configurations for Revit 2021-2026
- **Comprehensive Documentation**: XML documentation on all public members

## 🏗️ Architecture

The plugin follows the **MVVM (Model-View-ViewModel)** pattern:

```
┌─────────────────────────────────────────────────────────────────┐
│                           View Layer                             │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │  ABRSampleWindow.xaml         (XAML UI Definition)          ││
│  │  ABRSampleWindow.xaml.cs      (Minimal Code-Behind)         ││
│  └─────────────────────────────────────────────────────────────┘│
│                              ▲                                   │
│                              │ Data Binding                      │
│                              ▼                                   │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │                    ViewModel Layer                           ││
│  │  ViewModelBase.cs             (Base class with INPC)         ││
│  │  ABRSampleViewModel.cs        (Commands & Properties)        ││
│  └─────────────────────────────────────────────────────────────┘│
│                              ▲                                   │
│                              │ References                        │
│                              ▼                                   │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │                      Model Layer                             ││
│  │  ABRSampleModel.cs            (Data Entity)                  ││
│  └─────────────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                        Core Layer                                │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │  App.cs                       (Plugin Entry Point)           ││
│  │  ABRSampleCommand.cs          (Revit IExternalCommand)       ││
│  └─────────────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                       Helpers Layer                              │
│  ┌─────────────────────────────────────────────────────────────┐│
│  │  RevitUIHelpers.cs            (Ribbon UI Utilities)          ││
│  └─────────────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────────┘
```

### Key Components

| Component | Purpose |
|-----------|---------|
| **App.cs** | Entry point implementing `IExternalApplication`. Creates ribbon UI on startup. |
| **ABRSampleCommand.cs** | External command implementing `IExternalCommand`. Launches the sample window. |
| **RevitUIHelpers.cs** | Static helper class for creating ribbon tabs, panels, and buttons. |
| **ViewModelBase.cs** | Base ViewModel class inheriting from `ObservableObject`. |
| **ABRSampleViewModel.cs** | Main ViewModel with observable properties and relay commands. |
| **ABRSampleModel.cs** | Data model representing items displayed in the UI. |
| **ABRSampleWindow.xaml** | WPF window with DataGrid and action buttons. |

## 📁 Project Structure

```
ABRSamples.Revit/
├── ABRSamples.Revit.sln           # Solution file
├── Directory.Build.props          # Shared build configuration
├── README.md                      # This file
├── SharedAssemblyInfo.cs          # Shared assembly attributes
│
└── ABRSamples.Revit/              # Main project
    ├── ABRSamples.Revit.csproj    # Project file with NuGet references
    ├── App.cs                     # Plugin entry point (IExternalApplication)
    │
    ├── addin/                     # Add-in manifest files
    │   ├── ABRSamples.Revit.addin
    │   └── ABRSamples.Revit.addin.template
    │
    ├── Core/                      # Core Revit integration
    │   ├── ABRSampleCommand.cs    # Main external command
    │   └── Commands/              # Additional commands (expandable)
    │
    ├── Helpers/                   # Utility classes
    │   └── RevitUIHelpers.cs      # Ribbon UI creation helpers
    │
    ├── Models/                    # Data models
    │   └── ABRSampleModel.cs      # Sample data entity
    │
    ├── ViewModels/                # ViewModel classes
    │   ├── ViewModelBase.cs       # Base ViewModel class
    │   └── ABRSampleViewModel.cs  # Main window ViewModel
    │
    └── Views/                     # WPF views
        ├── ABRSampleWindow.xaml   # Main window UI
        └── ABRSampleWindow.xaml.cs# Window code-behind
```

## 📦 Prerequisites

- **Visual Studio 2022** (or later)
- **.NET Framework 4.8** (for Revit 2021-2024)
- **.NET 8.0** (for Revit 2025 - 2026)
- **Autodesk Revit** (2021, 2022, 2023, 2024, 2025, or 2026)
- **Revit SDK** (optional, for additional documentation)

> ⚠️ **Important: Custom Revit Installation Path**
> 
> This project expects Revit to be installed in the **default location**:
> ```
> C:\Program Files\Autodesk\Revit {Version}\
> ```
> 
> If you have installed Revit in a different directory, you will need to update the DLL reference paths in [Directory.Build.props](Directory.Build.props). Look for the `<HintPath>` elements under `<!-- Revit API References -->` and adjust them to match your Revit installation path:
> 
> ```xml
> <Reference Include="RevitAPI">
>     <HintPath>YOUR_REVIT_PATH\RevitAPI.dll</HintPath>
>     <Private>False</Private>
> </Reference>
> ```

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/your-org/ABRSamples.Revit.git
cd ABRSamples.Revit
```

### 2. Open in Visual Studio

Open `ABRSamples.Revit.sln` in Visual Studio.

### 3. Select Build Configuration

Choose the appropriate configuration for your Revit version:

| Configuration | Revit Version | .NET Framework |
|---------------|---------------|----------------|
| Debug2021 | Revit 2021 | .NET 4.8 |
| Debug2022 | Revit 2022 | .NET 4.8 |
| Debug2023 | Revit 2023 | .NET 4.8 |
| Debug2024 | Revit 2024 | .NET 4.8 |
| Debug2025 | Revit 2025 | .NET 8.0 |
| Debug2026 | Revit 2026 | .NET 8.0 |

### 4. Build and Deploy

Press `F5` or click **Build > Build Solution**. The post-build event automatically:

1. Copies the `.addin` manifest to `%ProgramData%\Autodesk\Revit\Addins\{Version}\`
2. Copies the DLL files to the plugin folder

### 5. Launch Revit

Start Revit and look for the **"ABR Samples"** tab in the ribbon.

## 🔨 Building the Application

### Build from Visual Studio

1. **Open the solution** in Visual Studio 2022 or later
2. **Select the build configuration** from the dropdown (e.g., `Debug2024` for Revit 2024)
3. **Build the solution** using one of these methods:
   - Press `Ctrl + Shift + B`
   - Go to **Build > Build Solution**
   - Press `F6`

### Build from Command Line

You can also build from the command line using MSBuild or `dotnet build`:

```bash
# Build for Revit 2024 in Debug mode
dotnet build ABRSamples.Revit.sln -c Debug2024

# Build for Revit 2025 in Release mode
dotnet build ABRSamples.Revit.sln -c Release2025
```

### Available Build Configurations

| Configuration | Revit Version | Framework | Description |
|---------------|---------------|-----------|-------------|
| Debug2021 | 2021 | .NET 4.8 | Development build for Revit 2021 |
| Debug2022 | 2022 | .NET 4.8 | Development build for Revit 2022 |
| Debug2023 | 2023 | .NET 4.8 | Development build for Revit 2023 |
| Debug2024 | 2024 | .NET 4.8 | Development build for Revit 2024 |
| Debug2025 | 2025 | .NET 8.0 | Development build for Revit 2025 |
| Debug2026 | 2026 | .NET 8.0 | Development build for Revit 2026 |
| Release2021 | 2021 | .NET 4.8 | Production build for Revit 2021 |
| Release2022 | 2022 | .NET 4.8 | Production build for Revit 2022 |
| Release2023 | 2023 | .NET 4.8 | Production build for Revit 2023 |
| Release2024 | 2024 | .NET 4.8 | Production build for Revit 2024 |
| Release2025 | 2025 | .NET 8.0 | Production build for Revit 2025 |
| Release2026 | 2026 | .NET 8.0 | Production build for Revit 2026 |

### Automatic Deployment

After a successful build, the post-build event automatically:

1. Cleans up old plugin files from the Revit Addins folder
2. Copies the `.addin` manifest to `%ProgramData%\Autodesk\Revit\Addins\{Version}\`
3. Copies all required DLL files to the plugin folder

> 💡 **Tip:** If you want to skip the automatic deployment (e.g., for CI/CD), set the `SKIP_POST_BUILD` environment variable.

## 🎨 Customization Guide

### Creating a New Plugin from This Template

Follow these steps to create your own plugin based on this sample:

#### Step 1: Rename the Project

1. Rename the solution and project files
2. Update namespaces in all `.cs` files
3. Update the `.addin` manifest with your plugin details and update the ClientId GUID.
4. Update `Directory.Build.props` with your plugin name and author

#### Step 2: Add Your Models

Create your domain models in the `Models/` folder:

```csharp
namespace YourPlugin.Models;

public class YourModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    // Add your properties
}
```

#### Step 3: Create ViewModels

Add ViewModels in the `ViewModels/` folder:

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YourPlugin.ViewModels;

public partial class YourViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _myProperty;

    [RelayCommand]
    private void MyAction()
    {
        // Your command logic
    }
}
```

#### Step 4: Design Your Views

Create WPF windows/controls in the `Views/` folder:

```xml
<Window x:Class="YourPlugin.Views.YourWindow"
        xmlns:vm="clr-namespace:YourPlugin.ViewModels"
        d:DataContext="{d:DesignInstance Type=vm:YourViewModel}">
    <!-- Your UI -->
</Window>
```

#### Step 5: Add Commands

Create external commands in the `Core/Commands/` folder:

```csharp
[Transaction(TransactionMode.Manual)]
public class YourCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, 
                         ref string message, 
                         ElementSet elements)
    {
        // Your command logic
        return Result.Succeeded;
    }
}
```

#### Step 6: Register Commands

Update `App.cs` to register your commands in the ribbon:

```csharp
RevitUIHelpers.CreatePushButton(
    panel: panel,
    buttonName: "btnYourCommand",
    buttonText: "Your\nCommand",
    commandType: typeof(YourCommand),
    toolTip: "Description of your command"
);
```

### Adding Images to Buttons

Use the `RevitUIHelpers` to add images:

```csharp
// From embedded resource
var largeImage = RevitUIHelpers.GetBitmapFromResource(
    Assembly.GetExecutingAssembly(),
    "YourPlugin.Resources.icon32.png");

// From file
var smallImage = RevitUIHelpers.GetBitmapFromFile(
    @"C:\Icons\icon16.png");

RevitUIHelpers.CreatePushButton(
    panel, "btnCommand", "Text",
    typeof(MyCommand),
    largeImage: largeImage,
    smallImage: smallImage);
```

### Creating Pulldown Menus

```csharp
var pulldown = RevitUIHelpers.CreatePulldownButton(
    panel, "pulldownTools", "Tools");

RevitUIHelpers.AddPushButtonToPulldown(
    pulldown, "btnOption1", "Option 1", typeof(Option1Command));

RevitUIHelpers.AddPushButtonToPulldown(
    pulldown, "btnOption2", "Option 2", typeof(Option2Command));
```

## 📚 API Reference

### RevitUIHelpers

| Method | Description |
|--------|-------------|
| `GetBitmapFromResource()` | Load image from embedded resource |
| `GetBitmapFromFile()` | Load image from file path |
| `GetBitmapFromUri()` | Load image from URI |
| `CreateRibbonTab()` | Create a new ribbon tab |
| `CreateRibbonPanel()` | Create a panel in a tab |
| `CreatePushButton()` | Create a push button |
| `CreatePulldownButton()` | Create a dropdown button |
| `CreateSplitButton()` | Create a split button |
| `CreateStackedItems()` | Create stacked button layout |

### CommunityToolkit.Mvvm Attributes

| Attribute | Purpose |
|-----------|---------|
| `[ObservableProperty]` | Generates property with change notification |
| `[RelayCommand]` | Generates ICommand implementation |
| `[NotifyPropertyChangedFor]` | Notify dependent properties |
| `[NotifyCanExecuteChangedFor]` | Update command CanExecute |

## 📄 License

This project is provided as a sample for educational purposes. Feel free to use and modify it for your own Revit plugin development.

---

**Happy Coding!** 🚀

For questions or issues, please open an issue on GitHub.