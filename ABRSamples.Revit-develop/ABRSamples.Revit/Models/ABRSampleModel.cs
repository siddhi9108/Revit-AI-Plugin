using System;

namespace ABRSamples.Revit.Models;

/// <summary>
/// Represents a sample data model used to demonstrate the plugin's data binding capabilities.
/// This model contains basic properties that can be displayed in the UI and used for CRUD operations.
/// </summary>
/// <remarks>
/// In a real-world scenario, this model could represent Revit elements, project data,
/// or any domain-specific entities relevant to your plugin's functionality.
/// </remarks>
public class ABRSampleModel
{
    /// <summary>
    /// Gets or sets the unique identifier for the sample model instance.
    /// </summary>
    /// <value>A <see cref="Guid"/> that uniquely identifies this model instance.</value>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the display name for the sample model.
    /// </summary>
    /// <value>A string representing the human-readable name of this model instance.</value>
    public string Name { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ABRSampleModel"/> class with a new unique identifier and default name.
    /// </summary>
    public ABRSampleModel()
    {
        Id = Guid.NewGuid();
        Name = $"Sample Model {Id.ToString().Substring(0, 8)}";
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ABRSampleModel"/> class with the specified name.
    /// </summary>
    /// <param name="name">The display name for the model.</param>
    public ABRSampleModel(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ABRSampleModel"/> class with the specified identifier and name.
    /// </summary>
    /// <param name="id">The unique identifier for the model.</param>
    /// <param name="name">The display name for the model.</param>
    public ABRSampleModel(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}
