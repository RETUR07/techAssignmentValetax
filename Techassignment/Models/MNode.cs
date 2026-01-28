using System.ComponentModel.DataAnnotations;

namespace Techassignment.Models;

/// <summary>
/// Represents a node in the tree API response (with children)
/// </summary>
public class MNode
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    [Key]
    public long Id { get; set; }

    public long? ParentId { get; set; }

    /// <summary>
    /// Name of the node
    /// </summary>
    [Required]
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Child nodes
    /// </summary>
    public List<MNode>? Children { get; set; }
}