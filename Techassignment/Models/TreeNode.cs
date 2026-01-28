using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Techassignment.Models;

/// <summary>
/// Represents a node in a tree
/// </summary>
public class TreeNode
{
    /// <summary>
    /// Unique identifier for the node
    /// </summary>
    [Key]
    public long Id { get; set; }
    
    /// <summary>
    /// Name of the node (mandatory)
    /// </summary>
    [Required]
    [MaxLength(256)]
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Reference to the tree this node belongs to
    /// </summary>
    public long TreeId { get; set; }
    
    /// <summary>
    /// Parent node ID (null for root nodes)
    /// </summary>
    public long? ParentNodeId { get; set; }
    
    /// <summary>
    /// Navigation property to parent node
    /// </summary>
    [ForeignKey(nameof(ParentNodeId))]
    public virtual TreeNode? Parent { get; set; }
    
    /// <summary>
    /// Navigation property to child nodes
    /// </summary>
    public virtual ICollection<TreeNode> Children { get; set; } = new List<TreeNode>();
    
    /// <summary>
    /// Navigation property to the tree
    /// </summary>
    [ForeignKey(nameof(TreeId))]
    public virtual Tree Tree { get; set; } = null!;
}