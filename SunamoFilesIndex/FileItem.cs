namespace SunamoFilesIndex;

/// <summary>
/// Represents the file item type.
/// </summary>
public class FileItem
{
    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public string? Name { get; set; } = null;

    // Starts counting from 1
    // Identifies the relative directory inside the FileIndex that holds this item
    /// <summary>
    /// Gets or sets the ID relative directory.
    /// </summary>
    public int IDRelativeDirectory { get; set; }
}
