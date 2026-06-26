using System.Windows;
using ABRSamples.Revit.ViewModels;

namespace ABRSamples.Revit.Views;

/// <summary>
/// Interaction logic for ABRSampleWindow.xaml.
/// This is the code-behind file for the main sample window.
/// </summary>
/// <remarks>
/// Following the MVVM pattern, this code-behind contains minimal logic.
/// All business logic and data binding is handled by the <see cref="ABRSampleViewModel"/>.
/// The code-behind is only responsible for:
/// - Window initialization
/// - Setting the DataContext to the ViewModel
/// </remarks>
public partial class ABRSampleWindow : Window
{
    /// <summary>
    /// Gets the ViewModel instance associated with this window.
    /// </summary>
    /// <value>The <see cref="ABRSampleViewModel"/> instance used as the DataContext.</value>
    public ABRSampleViewModel ViewModel { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ABRSampleWindow"/> class.
    /// Creates a new ViewModel instance and sets it as the DataContext.
    /// </summary>
    public ABRSampleWindow()
    {
        InitializeComponent();
        ViewModel = new ABRSampleViewModel();
        DataContext = ViewModel;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ABRSampleWindow"/> class with a provided ViewModel.
    /// </summary>
    /// <param name="viewModel">The ViewModel instance to use as the DataContext.</param>
    /// <remarks>
    /// Use this constructor when you need to inject a pre-configured ViewModel,
    /// such as for testing or when sharing state between windows.
    /// </remarks>
    public ABRSampleWindow(ABRSampleViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = ViewModel;
    }
}
