using CommunityToolkit.Mvvm.ComponentModel;

namespace ABRSamples.Revit.ViewModels;

/// <summary>
/// Provides a base class for all ViewModels in the application.
/// Inherits from <see cref="ObservableObject"/> from the CommunityToolkit.Mvvm library
/// to provide property change notification support.
/// </summary>
/// <remarks>
/// This base class leverages the CommunityToolkit.Mvvm library to reduce boilerplate code
/// for implementing the INotifyPropertyChanged interface. ViewModels should inherit from this
/// class to gain automatic property change notification capabilities.
/// </remarks>
/// <example>
/// <code>
/// public partial class MyViewModel : ViewModelBase
/// {
///     [ObservableProperty]
///     private string _myProperty;
/// }
/// </code>
/// </example>
public partial class ViewModelBase : ObservableObject
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ViewModelBase"/> class.
    /// </summary>
    public ViewModelBase()
    {
    }
}

/// <summary>
/// Provides a generic base class for ViewModels that are associated with a specific model type.
/// Inherits from <see cref="ViewModelBase"/> to provide property change notification support.
/// </summary>
/// <typeparam name="TModel">The type of the model associated with this ViewModel.</typeparam>
/// <remarks>
/// Use this base class when your ViewModel wraps a specific model object.
/// The model is accessible through the <see cref="Model"/> property.
/// </remarks>
/// <example>
/// <code>
/// public partial class CustomerViewModel : ViewModelBase&lt;CustomerModel&gt;
/// {
///     public CustomerViewModel(CustomerModel model) : base(model) { }
///     
///     [ObservableProperty]
///     private bool _isSelected;
/// }
/// </code>
/// </example>
public partial class ViewModelBase<TModel> : ViewModelBase
    where TModel : class
{
    /// <summary>
    /// Gets the underlying model instance associated with this ViewModel.
    /// </summary>
    /// <value>The model instance of type <typeparamref name="TModel"/>.</value>
    public TModel Model { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ViewModelBase{TModel}"/> class with the specified model.
    /// </summary>
    /// <param name="model">The model instance to associate with this ViewModel.</param>
    /// <exception cref="System.ArgumentNullException">Thrown when <paramref name="model"/> is null.</exception>
    public ViewModelBase(TModel model)
    {
        Model = model ?? throw new System.ArgumentNullException(nameof(model), "Model cannot be null.");
    }
}
