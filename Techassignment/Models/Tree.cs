using System.ComponentModel.DataAnnotations;

namespace Techassignment.Models;

/// <summary>
/// Represents a tree that contains nodes
/// </summary>
public class Tree
{
    /// <summary>
    /// Unique identifier for the tree
    /// </summary>
    [Key]
    public long Id { get; set; }
    
    /// <summary>
    /// Name of the tree (unique identifier for the user)
    /// </summary>
    [Required]
    [MaxLength(256)]
    public string TreeName { get; set; } = string.Empty;
    
    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}