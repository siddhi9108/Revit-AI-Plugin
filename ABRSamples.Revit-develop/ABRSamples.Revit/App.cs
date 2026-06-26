using Autodesk.Revit.UI;
using ABRSamples.Revit.Core;
using ABRSamples.Revit.Helpers;
using ABRSamples.Revit.Properties;

namespace ABRSamples.Revit;

/// <summary>
/// Main application class for the ABR Sample Revit Plugin.
/// Implements <see cref="IExternalApplication"/> to integrate with Revit's add-in system.
/// </summary>
/// <remarks>
/// This class is the entry point for the Revit add-in. It is responsible for:
/// - Creating ribbon tabs and panels during Revit startup
/// - Registering commands and buttons
/// - Performing cleanup during Revit shutdown
/// 
/// The class is instantiated by Revit when loading the add-in based on the .addin manifest file.
/// </remarks>
/// <example>
/// The add-in is registered via the .addin manifest file:
/// <code>
/// &lt;AddIn Type="Application"&gt;
///   &lt;Assembly&gt;ABRSamples.Revit.dll&lt;/Assembly&gt;
///   &lt;FullClassName&gt;ABRSamples.Revit.App&lt;/FullClassName&gt;
/// &lt;/AddIn&gt;
/// </code>
/// </example>
public class App : IExternalApplication
{
    #region Constants

    /// <summary>
    /// The name of the custom ribbon tab created by this add-in.
    /// </summary>
    private const string TabName = "ABR Samples";

    /// <summary>
    /// The name of the ribbon panel within the custom tab.
    /// </summary>
    private const string PanelName = "Sample Tools";

    #endregion

    #region IExternalApplication Implementation

    /// <summary>
    /// Called when Revit starts up and loads this add-in.
    /// Initializes the ribbon UI with tabs, panels, and buttons.
    /// </summary>
    /// <param name="application">
    /// The Revit UI controlled application instance.
    /// Provides access to Revit's UI customization API.
    /// </param>
    /// <returns>
    /// <see cref="Result.Succeeded"/> if initialization completed successfully;
    /// <see cref="Result.Failed"/> if an error occurred during initialization.
    /// </returns>
    /// <remarks>
    /// This method is called once when Revit loads the add-in.
    /// All ribbon UI elements should be created here.
    /// </remarks>
    public Result OnStartup(UIControlledApplication application)
    {
        try
        {
            // Create custom ribbon tab
            RevitUIHelpers.CreateRibbonTab(application, TabName);

            // Create ribbon panel within the tab
            var panel = RevitUIHelpers.CreateRibbonPanel(application, TabName, PanelName);

            if (panel != null)
            {
                // Create the main command button
                RevitUIHelpers.CreatePushButton(
                    panel: panel,
                    buttonName: "btnABRSample",
                    buttonText: "Sample\nWindow",
                    commandType: typeof(ABRSampleCommand),
                    toolTip: "Opens the ABR Sample Window",
                    longDescription: "This command opens a sample window demonstrating the MVVM pattern " +
                                   "with a DataGrid, data binding, and command binding using the " +
                                   "CommunityToolkit.Mvvm library.",
                    largeImage: RevitUIHelpers.GetBitmapFromResource(Resources.Logo),
                    smallImage: RevitUIHelpers.GetBitmapFromResource(Resources.Logo));
            }

            return Result.Succeeded;
        }
        catch (System.Exception)
        {
            return Result.Failed;
        }
    }

    /// <summary>
    /// Called when Revit is shutting down.
    /// Performs cleanup operations for the add-in.
    /// </summary>
    /// <param name="application">
    /// The Revit UI controlled application instance.
    /// </param>
    /// <returns>
    /// <see cref="Result.Succeeded"/> if cleanup completed successfully.
    /// </returns>
    /// <remarks>
    /// Use this method to:
    /// - Dispose of any unmanaged resources
    /// - Save user settings or state
    /// - Unsubscribe from any events
    /// </remarks>
    public Result OnShutdown(UIControlledApplication application)
    {
        // Perform any cleanup operations here
        // For example: save settings, dispose resources, etc.
        
        return Result.Succeeded;
    }

    #endregion
}
