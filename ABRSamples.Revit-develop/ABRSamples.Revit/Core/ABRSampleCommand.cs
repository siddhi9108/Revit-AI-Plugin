using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using ABRSamples.Revit.Views;

namespace ABRSamples.Revit.Core;

/// <summary>
/// External command that launches the main ABR Sample Window.
/// This command is registered with Revit and appears as a button in the ribbon.
/// </summary>
/// <remarks>
/// This command follows the Revit API pattern for external commands:
/// - Implements <see cref="IExternalCommand"/> interface
/// - Uses the <see cref="TransactionAttribute"/> to specify transaction handling
/// - Returns <see cref="Result"/> to indicate success or failure
/// 
/// The command is invoked when the user clicks the associated ribbon button.
/// It creates and displays the sample window as a modal dialog.
/// </remarks>
/// <example>
/// This command is typically registered in the App.cs OnStartup method:
/// <code>
/// RevitUIHelpers.CreatePushButton(panel, "btnSample", "Sample", typeof(ABRSampleCommand));
/// </code>
/// </example>
[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class ABRSampleCommand : IExternalCommand
{
    /// <summary>
    /// Executes the external command to display the sample window.
    /// </summary>
    /// <param name="commandData">
    /// Contains reference to Application and View needed by external command.
    /// Provides access to the Revit application and active document.
    /// </param>
    /// <param name="message">
    /// A message that can be set by the external command and displayed in case of failure.
    /// </param>
    /// <param name="elements">
    /// A set of elements that can be displayed as highlighted in case of failure.
    /// </param>
    /// <returns>
    /// <see cref="Result.Succeeded"/> if the command completed successfully;
    /// <see cref="Result.Failed"/> if an error occurred;
    /// <see cref="Result.Cancelled"/> if the user cancelled the operation.
    /// </returns>
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            // Get the Revit application and document for potential use
            UIApplication uiApp = commandData.Application;
            UIDocument uiDoc = uiApp.ActiveUIDocument;

            // Create and show the sample window
            var window = new ABRSampleWindow();
            
            // Show as modal dialog (blocks Revit until closed)
            // Use ShowDialog() for modal, Show() for modeless
            window.ShowDialog();

            return Result.Succeeded;
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException)
        {
            // User cancelled the operation
            return Result.Cancelled;
        }
        catch (System.Exception ex)
        {
            // Set the error message to be displayed to the user
            message = $"An error occurred: {ex.Message}";
            return Result.Failed;
        }
    }
}
