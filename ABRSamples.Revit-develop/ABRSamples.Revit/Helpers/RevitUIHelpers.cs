using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;

namespace ABRSamples.Revit.Helpers;

/// <summary>
/// Provides helper methods for creating and managing Revit UI elements such as ribbon tabs, panels, and buttons.
/// This static class simplifies the process of building custom Revit ribbon interfaces.
/// </summary>
public static class RevitUIHelpers
{
    #region Bitmap Helpers

    /// <summary>
    /// Creates a <see cref="BitmapSource"/> from a <see cref="System.Drawing.Bitmap"/> object.
    /// This is useful for converting images from .resx resource files to WPF-compatible images.
    /// </summary>
    /// <param name="bitmap">The <see cref="System.Drawing.Bitmap"/> to convert.</param>
    /// <returns>A <see cref="BitmapSource"/> created from the bitmap, or null if the bitmap is null.</returns>
    /// <example>
    /// <code>
    /// var image = RevitUIHelpers.GetBitmapFromResource(Properties.Resources.MyIcon);
    /// </code>
    /// </example>
    public static BitmapSource GetBitmapFromResource(Bitmap bitmap)
    {
        if (bitmap == null)
            return null;

        using (var memoryStream = new MemoryStream())
        {
            bitmap.Save(memoryStream, ImageFormat.Png);
            memoryStream.Position = 0;

            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.StreamSource = memoryStream;
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapImage.EndInit();
            bitmapImage.Freeze();
            return bitmapImage;
        }
    }

    /// <summary>
    /// Creates a <see cref="BitmapImage"/> from an embedded resource in the assembly.
    /// </summary>
    /// <param name="assembly">The assembly containing the embedded resource.</param>
    /// <param name="resourcePath">The full namespace path to the embedded resource (e.g., "Namespace.Folder.ImageName.png").</param>
    /// <returns>A <see cref="BitmapImage"/> created from the embedded resource, or null if the resource is not found.</returns>
    /// <example>
    /// <code>
    /// var image = RevitUIHelpers.GetBitmapFromResource(Assembly.GetExecutingAssembly(), "MyPlugin.Resources.icon.png");
    /// </code>
    /// </example>
    public static BitmapImage GetBitmapFromResource(Assembly assembly, string resourcePath)
    {
        if (assembly == null)
            throw new ArgumentNullException(nameof(assembly), "Assembly cannot be null.");

        if (string.IsNullOrWhiteSpace(resourcePath))
            throw new ArgumentException("Resource path cannot be null or empty.", nameof(resourcePath));

        using (var stream = assembly.GetManifestResourceStream(resourcePath))
        {
            if (stream == null)
                return null;

            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.StreamSource = stream;
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapImage.EndInit();
            bitmapImage.Freeze();
            return bitmapImage;
        }
    }

    /// <summary>
    /// Creates a <see cref="BitmapImage"/> from a file path on disk.
    /// </summary>
    /// <param name="filePath">The absolute or relative path to the image file.</param>
    /// <returns>A <see cref="BitmapImage"/> created from the file, or null if the file does not exist.</returns>
    /// <example>
    /// <code>
    /// var image = RevitUIHelpers.GetBitmapFromFile(@"C:\Icons\myicon.png");
    /// </code>
    /// </example>
    public static BitmapImage GetBitmapFromFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

        if (!File.Exists(filePath))
            return null;

        var bitmapImage = new BitmapImage();
        bitmapImage.BeginInit();
        bitmapImage.UriSource = new Uri(filePath, UriKind.Absolute);
        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
        bitmapImage.EndInit();
        bitmapImage.Freeze();
        return bitmapImage;
    }

    /// <summary>
    /// Creates a <see cref="BitmapSource"/> from a URI string.
    /// </summary>
    /// <param name="uriString">The URI string pointing to the image resource.</param>
    /// <returns>A <see cref="BitmapSource"/> created from the URI.</returns>
    /// <example>
    /// <code>
    /// var image = RevitUIHelpers.GetBitmapFromUri("pack://application:,,,/MyPlugin;component/Resources/icon.png");
    /// </code>
    /// </example>
    public static BitmapSource GetBitmapFromUri(string uriString)
    {
        if (string.IsNullOrWhiteSpace(uriString))
            throw new ArgumentException("URI string cannot be null or empty.", nameof(uriString));

        var uri = new Uri(uriString, UriKind.RelativeOrAbsolute);
        var bitmapImage = new BitmapImage(uri);
        bitmapImage.Freeze();
        return bitmapImage;
    }

    #endregion

    #region Ribbon Tab Helpers

    /// <summary>
    /// Creates a new ribbon tab in the Revit UI if it doesn't already exist.
    /// </summary>
    /// <param name="application">The Revit <see cref="UIControlledApplication"/> instance.</param>
    /// <param name="tabName">The name/identifier for the ribbon tab.</param>
    /// <returns>True if the tab was created successfully or already exists; false if creation failed.</returns>
    /// <example>
    /// <code>
    /// RevitUIHelpers.CreateRibbonTab(application, "My Custom Tab");
    /// </code>
    /// </example>
    public static bool CreateRibbonTab(UIControlledApplication application, string tabName)
    {
        if (application == null)
            throw new ArgumentNullException(nameof(application), "UIControlledApplication cannot be null.");

        if (string.IsNullOrWhiteSpace(tabName))
            throw new ArgumentException("Tab name cannot be null or empty.", nameof(tabName));

        try
        {
            application.CreateRibbonTab(tabName);
            return true;
        }
        catch (Autodesk.Revit.Exceptions.ArgumentException)
        {
            // Tab already exists, which is acceptable
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    #endregion

    #region Ribbon Panel Helpers

    /// <summary>
    /// Creates a new ribbon panel on the specified tab, or returns the existing panel if it already exists.
    /// </summary>
    /// <param name="application">The Revit <see cref="UIControlledApplication"/> instance.</param>
    /// <param name="tabName">The name of the tab where the panel should be created.</param>
    /// <param name="panelName">The name/identifier for the ribbon panel.</param>
    /// <returns>The created or existing <see cref="RibbonPanel"/>, or null if creation failed.</returns>
    /// <example>
    /// <code>
    /// var panel = RevitUIHelpers.CreateRibbonPanel(application, "My Custom Tab", "My Panel");
    /// </code>
    /// </example>
    public static RibbonPanel CreateRibbonPanel(UIControlledApplication application, string tabName, string panelName)
    {
        if (application == null)
            throw new ArgumentNullException(nameof(application), "UIControlledApplication cannot be null.");

        if (string.IsNullOrWhiteSpace(tabName))
            throw new ArgumentException("Tab name cannot be null or empty.", nameof(tabName));

        if (string.IsNullOrWhiteSpace(panelName))
            throw new ArgumentException("Panel name cannot be null or empty.", nameof(panelName));

        // Check if panel already exists
        var existingPanels = application.GetRibbonPanels(tabName);
        foreach (var existingPanel in existingPanels)
        {
            if (existingPanel.Name == panelName)
                return existingPanel;
        }

        try
        {
            return application.CreateRibbonPanel(tabName, panelName);
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Creates a new ribbon panel on the "Add-Ins" tab, or returns the existing panel if it already exists.
    /// </summary>
    /// <param name="application">The Revit <see cref="UIControlledApplication"/> instance.</param>
    /// <param name="panelName">The name/identifier for the ribbon panel.</param>
    /// <returns>The created or existing <see cref="RibbonPanel"/>, or null if creation failed.</returns>
    /// <example>
    /// <code>
    /// var panel = RevitUIHelpers.CreateRibbonPanel(application, "My Panel");
    /// </code>
    /// </example>
    public static RibbonPanel CreateRibbonPanel(UIControlledApplication application, string panelName)
    {
        if (application == null)
            throw new ArgumentNullException(nameof(application), "UIControlledApplication cannot be null.");

        if (string.IsNullOrWhiteSpace(panelName))
            throw new ArgumentException("Panel name cannot be null or empty.", nameof(panelName));

        // Check if panel already exists on Add-Ins tab
        var existingPanels = application.GetRibbonPanels();
        foreach (var existingPanel in existingPanels)
        {
            if (existingPanel.Name == panelName)
                return existingPanel;
        }

        try
        {
            return application.CreateRibbonPanel(panelName);
        }
        catch (Exception)
        {
            return null;
        }
    }

    #endregion

    #region Push Button Helpers

    /// <summary>
    /// Creates and adds a push button to the specified ribbon panel.
    /// </summary>
    /// <param name="panel">The <see cref="RibbonPanel"/> to add the button to.</param>
    /// <param name="buttonName">The internal name/identifier for the button (must be unique).</param>
    /// <param name="buttonText">The text displayed on the button.</param>
    /// <param name="commandType">The <see cref="Type"/> of the <see cref="IExternalCommand"/> to execute when clicked.</param>
    /// <param name="largeImage">Optional large image (32x32) for the button.</param>
    /// <param name="smallImage">Optional small image (16x16) for the button.</param>
    /// <param name="toolTip">Optional tooltip text for the button.</param>
    /// <param name="longDescription">Optional long description shown in extended tooltip.</param>
    /// <returns>The created <see cref="PushButton"/>, or null if creation failed.</returns>
    /// <example>
    /// <code>
    /// var button = RevitUIHelpers.CreatePushButton(
    ///     panel,
    ///     "btnMyCommand",
    ///     "My Command",
    ///     typeof(MyCommand),
    ///     largeImage: myLargeImage,
    ///     toolTip: "Executes my custom command"
    /// );
    /// </code>
    /// </example>
    public static PushButton CreatePushButton(
        RibbonPanel panel,
        string buttonName,
        string buttonText,
        Type commandType,
        BitmapSource largeImage = null,
        BitmapSource smallImage = null,
        string toolTip = null,
        string longDescription = null)
    {
        if (panel == null)
            throw new ArgumentNullException(nameof(panel), "RibbonPanel cannot be null.");

        if (string.IsNullOrWhiteSpace(buttonName))
            throw new ArgumentException("Button name cannot be null or empty.", nameof(buttonName));

        if (string.IsNullOrWhiteSpace(buttonText))
            throw new ArgumentException("Button text cannot be null or empty.", nameof(buttonText));

        if (commandType == null)
            throw new ArgumentNullException(nameof(commandType), "Command type cannot be null.");

        try
        {
            var buttonData = new PushButtonData(
                buttonName,
                buttonText,
                commandType.Assembly.Location,
                commandType.FullName);

            var pushButton = panel.AddItem(buttonData) as PushButton;

            if (pushButton != null)
            {
                if (largeImage != null)
                    pushButton.LargeImage = largeImage;

                if (smallImage != null)
                    pushButton.Image = smallImage;

                if (!string.IsNullOrWhiteSpace(toolTip))
                    pushButton.ToolTip = toolTip;

                if (!string.IsNullOrWhiteSpace(longDescription))
                    pushButton.LongDescription = longDescription;
            }

            return pushButton;
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Creates and adds a push button to the specified ribbon panel using an assembly and class name.
    /// </summary>
    /// <param name="panel">The <see cref="RibbonPanel"/> to add the button to.</param>
    /// <param name="buttonName">The internal name/identifier for the button (must be unique).</param>
    /// <param name="buttonText">The text displayed on the button.</param>
    /// <param name="assemblyPath">The full path to the assembly containing the command.</param>
    /// <param name="className">The full class name (including namespace) of the command.</param>
    /// <param name="largeImage">Optional large image (32x32) for the button.</param>
    /// <param name="smallImage">Optional small image (16x16) for the button.</param>
    /// <param name="toolTip">Optional tooltip text for the button.</param>
    /// <param name="longDescription">Optional long description shown in extended tooltip.</param>
    /// <returns>The created <see cref="PushButton"/>, or null if creation failed.</returns>
    /// <example>
    /// <code>
    /// var button = RevitUIHelpers.CreatePushButton(
    ///     panel,
    ///     "btnMyCommand",
    ///     "My Command",
    ///     @"C:\Path\To\MyPlugin.dll",
    ///     "MyPlugin.Commands.MyCommand"
    /// );
    /// </code>
    /// </example>
    public static PushButton CreatePushButton(
        RibbonPanel panel,
        string buttonName,
        string buttonText,
        string assemblyPath,
        string className,
        BitmapSource largeImage = null,
        BitmapSource smallImage = null,
        string toolTip = null,
        string longDescription = null)
    {
        if (panel == null)
            throw new ArgumentNullException(nameof(panel), "RibbonPanel cannot be null.");

        if (string.IsNullOrWhiteSpace(buttonName))
            throw new ArgumentException("Button name cannot be null or empty.", nameof(buttonName));

        if (string.IsNullOrWhiteSpace(buttonText))
            throw new ArgumentException("Button text cannot be null or empty.", nameof(buttonText));

        if (string.IsNullOrWhiteSpace(assemblyPath))
            throw new ArgumentException("Assembly path cannot be null or empty.", nameof(assemblyPath));

        if (string.IsNullOrWhiteSpace(className))
            throw new ArgumentException("Class name cannot be null or empty.", nameof(className));

        try
        {
            var buttonData = new PushButtonData(
                buttonName,
                buttonText,
                assemblyPath,
                className);

            var pushButton = panel.AddItem(buttonData) as PushButton;

            if (pushButton != null)
            {
                if (largeImage != null)
                    pushButton.LargeImage = largeImage;

                if (smallImage != null)
                    pushButton.Image = smallImage;

                if (!string.IsNullOrWhiteSpace(toolTip))
                    pushButton.ToolTip = toolTip;

                if (!string.IsNullOrWhiteSpace(longDescription))
                    pushButton.LongDescription = longDescription;
            }

            return pushButton;
        }
        catch (Exception)
        {
            return null;
        }
    }

    #endregion

    #region Pulldown Button Helpers

    /// <summary>
    /// Creates a pulldown button (dropdown menu) on the specified ribbon panel.
    /// </summary>
    /// <param name="panel">The <see cref="RibbonPanel"/> to add the pulldown button to.</param>
    /// <param name="buttonName">The internal name/identifier for the pulldown button (must be unique).</param>
    /// <param name="buttonText">The text displayed on the pulldown button.</param>
    /// <param name="largeImage">Optional large image (32x32) for the button.</param>
    /// <param name="smallImage">Optional small image (16x16) for the button.</param>
    /// <param name="toolTip">Optional tooltip text for the button.</param>
    /// <returns>The created <see cref="PulldownButton"/>, or null if creation failed.</returns>
    /// <example>
    /// <code>
    /// var pulldown = RevitUIHelpers.CreatePulldownButton(panel, "pulldownTools", "Tools");
    /// </code>
    /// </example>
    public static PulldownButton CreatePulldownButton(
        RibbonPanel panel,
        string buttonName,
        string buttonText,
        BitmapSource largeImage = null,
        BitmapSource smallImage = null,
        string toolTip = null)
    {
        if (panel == null)
            throw new ArgumentNullException(nameof(panel), "RibbonPanel cannot be null.");

        if (string.IsNullOrWhiteSpace(buttonName))
            throw new ArgumentException("Button name cannot be null or empty.", nameof(buttonName));

        if (string.IsNullOrWhiteSpace(buttonText))
            throw new ArgumentException("Button text cannot be null or empty.", nameof(buttonText));

        try
        {
            var pulldownData = new PulldownButtonData(buttonName, buttonText);
            var pulldownButton = panel.AddItem(pulldownData) as PulldownButton;

            if (pulldownButton != null)
            {
                if (largeImage != null)
                    pulldownButton.LargeImage = largeImage;

                if (smallImage != null)
                    pulldownButton.Image = smallImage;

                if (!string.IsNullOrWhiteSpace(toolTip))
                    pulldownButton.ToolTip = toolTip;
            }

            return pulldownButton;
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Adds a push button to an existing pulldown button.
    /// </summary>
    /// <param name="pulldownButton">The <see cref="PulldownButton"/> to add the item to.</param>
    /// <param name="buttonName">The internal name/identifier for the button (must be unique).</param>
    /// <param name="buttonText">The text displayed on the button.</param>
    /// <param name="commandType">The <see cref="Type"/> of the <see cref="IExternalCommand"/> to execute when clicked.</param>
    /// <param name="image">Optional image for the button.</param>
    /// <param name="toolTip">Optional tooltip text for the button.</param>
    /// <returns>The created <see cref="PushButton"/>, or null if creation failed.</returns>
    /// <example>
    /// <code>
    /// RevitUIHelpers.AddPushButtonToPulldown(pulldown, "btnItem1", "Item 1", typeof(Item1Command));
    /// </code>
    /// </example>
    public static PushButton AddPushButtonToPulldown(
        PulldownButton pulldownButton,
        string buttonName,
        string buttonText,
        Type commandType,
        BitmapSource image = null,
        string toolTip = null)
    {
        if (pulldownButton == null)
            throw new ArgumentNullException(nameof(pulldownButton), "PulldownButton cannot be null.");

        if (string.IsNullOrWhiteSpace(buttonName))
            throw new ArgumentException("Button name cannot be null or empty.", nameof(buttonName));

        if (string.IsNullOrWhiteSpace(buttonText))
            throw new ArgumentException("Button text cannot be null or empty.", nameof(buttonText));

        if (commandType == null)
            throw new ArgumentNullException(nameof(commandType), "Command type cannot be null.");

        try
        {
            var buttonData = new PushButtonData(
                buttonName,
                buttonText,
                commandType.Assembly.Location,
                commandType.FullName);

            var pushButton = pulldownButton.AddPushButton(buttonData);

            if (pushButton != null)
            {
                if (image != null)
                    pushButton.LargeImage = image;

                if (!string.IsNullOrWhiteSpace(toolTip))
                    pushButton.ToolTip = toolTip;
            }

            return pushButton;
        }
        catch (Exception)
        {
            return null;
        }
    }

    #endregion

    #region Split Button Helpers

    /// <summary>
    /// Creates a split button on the specified ribbon panel.
    /// A split button combines a push button with a dropdown menu.
    /// </summary>
    /// <param name="panel">The <see cref="RibbonPanel"/> to add the split button to.</param>
    /// <param name="buttonName">The internal name/identifier for the split button (must be unique).</param>
    /// <param name="buttonText">The text displayed on the split button.</param>
    /// <param name="largeImage">Optional large image (32x32) for the button.</param>
    /// <param name="smallImage">Optional small image (16x16) for the button.</param>
    /// <param name="toolTip">Optional tooltip text for the button.</param>
    /// <returns>The created <see cref="SplitButton"/>, or null if creation failed.</returns>
    /// <example>
    /// <code>
    /// var splitButton = RevitUIHelpers.CreateSplitButton(panel, "splitTools", "Tools");
    /// </code>
    /// </example>
    public static SplitButton CreateSplitButton(
        RibbonPanel panel,
        string buttonName,
        string buttonText,
        BitmapSource largeImage = null,
        BitmapSource smallImage = null,
        string toolTip = null)
    {
        if (panel == null)
            throw new ArgumentNullException(nameof(panel), "RibbonPanel cannot be null.");

        if (string.IsNullOrWhiteSpace(buttonName))
            throw new ArgumentException("Button name cannot be null or empty.", nameof(buttonName));

        if (string.IsNullOrWhiteSpace(buttonText))
            throw new ArgumentException("Button text cannot be null or empty.", nameof(buttonText));

        try
        {
            var splitButtonData = new SplitButtonData(buttonName, buttonText);
            var splitButton = panel.AddItem(splitButtonData) as SplitButton;

            if (splitButton != null)
            {
                if (largeImage != null)
                    splitButton.LargeImage = largeImage;

                if (smallImage != null)
                    splitButton.Image = smallImage;

                if (!string.IsNullOrWhiteSpace(toolTip))
                    splitButton.ToolTip = toolTip;
            }

            return splitButton;
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Adds a push button to an existing split button.
    /// </summary>
    /// <param name="splitButton">The <see cref="SplitButton"/> to add the item to.</param>
    /// <param name="buttonName">The internal name/identifier for the button (must be unique).</param>
    /// <param name="buttonText">The text displayed on the button.</param>
    /// <param name="commandType">The <see cref="Type"/> of the <see cref="IExternalCommand"/> to execute when clicked.</param>
    /// <param name="image">Optional image for the button.</param>
    /// <param name="toolTip">Optional tooltip text for the button.</param>
    /// <returns>The created <see cref="PushButton"/>, or null if creation failed.</returns>
    /// <example>
    /// <code>
    /// RevitUIHelpers.AddPushButtonToSplitButton(splitButton, "btnOption1", "Option 1", typeof(Option1Command));
    /// </code>
    /// </example>
    public static PushButton AddPushButtonToSplitButton(
        SplitButton splitButton,
        string buttonName,
        string buttonText,
        Type commandType,
        BitmapSource image = null,
        string toolTip = null)
    {
        if (splitButton == null)
            throw new ArgumentNullException(nameof(splitButton), "SplitButton cannot be null.");

        if (string.IsNullOrWhiteSpace(buttonName))
            throw new ArgumentException("Button name cannot be null or empty.", nameof(buttonName));

        if (string.IsNullOrWhiteSpace(buttonText))
            throw new ArgumentException("Button text cannot be null or empty.", nameof(buttonText));

        if (commandType == null)
            throw new ArgumentNullException(nameof(commandType), "Command type cannot be null.");

        try
        {
            var buttonData = new PushButtonData(
                buttonName,
                buttonText,
                commandType.Assembly.Location,
                commandType.FullName);

            var pushButton = splitButton.AddPushButton(buttonData);

            if (pushButton != null)
            {
                if (image != null)
                    pushButton.LargeImage = image;

                if (!string.IsNullOrWhiteSpace(toolTip))
                    pushButton.ToolTip = toolTip;
            }

            return pushButton;
        }
        catch (Exception)
        {
            return null;
        }
    }

    #endregion

    #region Stacked Items Helpers

    /// <summary>
    /// Creates a stack of two buttons arranged vertically on the ribbon panel.
    /// </summary>
    /// <param name="panel">The <see cref="RibbonPanel"/> to add the stacked buttons to.</param>
    /// <param name="buttonData1">The <see cref="RibbonItemData"/> for the first button.</param>
    /// <param name="buttonData2">The <see cref="RibbonItemData"/> for the second button.</param>
    /// <returns>An array of <see cref="RibbonItem"/> containing the created items, or null if creation failed.</returns>
    /// <example>
    /// <code>
    /// var items = RevitUIHelpers.CreateStackedItems(panel, buttonData1, buttonData2);
    /// </code>
    /// </example>
    public static RibbonItem[] CreateStackedItems(
        RibbonPanel panel,
        RibbonItemData buttonData1,
        RibbonItemData buttonData2)
    {
        if (panel == null)
            throw new ArgumentNullException(nameof(panel), "RibbonPanel cannot be null.");

        if (buttonData1 == null)
            throw new ArgumentNullException(nameof(buttonData1), "First button data cannot be null.");

        if (buttonData2 == null)
            throw new ArgumentNullException(nameof(buttonData2), "Second button data cannot be null.");

        try
        {
            var items = panel.AddStackedItems(buttonData1, buttonData2);
            return items.ToArray();
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Creates a stack of three buttons arranged vertically on the ribbon panel.
    /// </summary>
    /// <param name="panel">The <see cref="RibbonPanel"/> to add the stacked buttons to.</param>
    /// <param name="buttonData1">The <see cref="RibbonItemData"/> for the first button.</param>
    /// <param name="buttonData2">The <see cref="RibbonItemData"/> for the second button.</param>
    /// <param name="buttonData3">The <see cref="RibbonItemData"/> for the third button.</param>
    /// <returns>An array of <see cref="RibbonItem"/> containing the created items, or null if creation failed.</returns>
    /// <example>
    /// <code>
    /// var items = RevitUIHelpers.CreateStackedItems(panel, buttonData1, buttonData2, buttonData3);
    /// </code>
    /// </example>
    public static RibbonItem[] CreateStackedItems(
        RibbonPanel panel,
        RibbonItemData buttonData1,
        RibbonItemData buttonData2,
        RibbonItemData buttonData3)
    {
        if (panel == null)
            throw new ArgumentNullException(nameof(panel), "RibbonPanel cannot be null.");

        if (buttonData1 == null)
            throw new ArgumentNullException(nameof(buttonData1), "First button data cannot be null.");

        if (buttonData2 == null)
            throw new ArgumentNullException(nameof(buttonData2), "Second button data cannot be null.");

        if (buttonData3 == null)
            throw new ArgumentNullException(nameof(buttonData3), "Third button data cannot be null.");

        try
        {
            var items = panel.AddStackedItems(buttonData1, buttonData2, buttonData3);
            return items.ToArray();
        }
        catch (Exception)
        {
            return null;
        }
    }

    #endregion

    #region Push Button Data Factory

    /// <summary>
    /// Creates a <see cref="PushButtonData"/> object for use in stacked items or other composite button arrangements.
    /// </summary>
    /// <param name="buttonName">The internal name/identifier for the button (must be unique).</param>
    /// <param name="buttonText">The text displayed on the button.</param>
    /// <param name="commandType">The <see cref="Type"/> of the <see cref="IExternalCommand"/> to execute when clicked.</param>
    /// <param name="image">Optional image for the button (16x16 recommended for stacked items).</param>
    /// <param name="toolTip">Optional tooltip text for the button.</param>
    /// <returns>The created <see cref="PushButtonData"/> object.</returns>
    /// <example>
    /// <code>
    /// var buttonData = RevitUIHelpers.CreatePushButtonData("btnCommand", "My Command", typeof(MyCommand));
    /// </code>
    /// </example>
    public static PushButtonData CreatePushButtonData(
        string buttonName,
        string buttonText,
        Type commandType,
        BitmapSource image = null,
        string toolTip = null)
    {
        if (string.IsNullOrWhiteSpace(buttonName))
            throw new ArgumentException("Button name cannot be null or empty.", nameof(buttonName));

        if (string.IsNullOrWhiteSpace(buttonText))
            throw new ArgumentException("Button text cannot be null or empty.", nameof(buttonText));

        if (commandType == null)
            throw new ArgumentNullException(nameof(commandType), "Command type cannot be null.");

        var buttonData = new PushButtonData(
            buttonName,
            buttonText,
            commandType.Assembly.Location,
            commandType.FullName);

        if (image != null)
            buttonData.Image = image;

        if (!string.IsNullOrWhiteSpace(toolTip))
            buttonData.ToolTip = toolTip;

        return buttonData;
    }

    #endregion
}
