using Microsoft.EntityFrameworkCore;
using Techassignment.Data;
using Techassignment.Exceptions;
using Techassignment.Models;

namespace Techassignment.Services;

/// <summary>
/// Service for tree operations
/// </summary>
public class TreeService
{
    private readonly AppDbContext _context;
    
    public TreeService(AppDbContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// Gets or creates a tree by name
    /// </summary>
    public async Task<MNode> GetOrCreateTreeAsync(string treeName)
    {
        var tree = await _context.Trees
            .FirstOrDefaultAsync(t => t.TreeName == treeName);
            
        if (tree == null)
        {
            tree = new Tree
            {
                TreeName = treeName,
                CreatedAt = DateTime.UtcNow
            };
            _context.Trees.Add(tree);
            await _context.SaveChangesAsync();
        }

        var treeNodes = _context.TreeNodes
            .Include(n => n.Children)
            .Where(n => n.TreeId == tree.Id);
        // Get the root node (first level nodes with no parent)
        var rootNode = await treeNodes.FirstOrDefaultAsync(n => n.ParentNodeId == null);
        
        return MapToMNode(rootNode, treeNodes);
    }
    
    /// <summary>
    /// Creates a new node in the tree
    /// </summary>
    public async Task CreateNodeAsync(string treeName, long? parentNodeId, string nodeName)
    {
        var tree = await _context.Trees
            .FirstOrDefaultAsync(t => t.TreeName == treeName);
            
        if (tree == null)
        {
            throw new TreeNotFoundException($"Tree '{treeName}' not found");
        }
        
        // If no parent specified, this is a root node
        if (parentNodeId == null)
        {
            // Check if root already exists
            var existingRoot = await _context.TreeNodes
                .FirstOrDefaultAsync(n => n.TreeId == tree.Id && n.ParentNodeId == null);
                
            if (existingRoot != null)
            {
                throw new DuplicateNodeNameException("Root node already exists. Specify a parent node ID to add a child.");
            }
            
            var rootNode = new TreeNode
            {
                Name = nodeName,
                TreeId = tree.Id,
                ParentNodeId = null
            };
            
            _context.TreeNodes.Add(rootNode);
        }
        else
        {
            // Validate parent exists and belongs to this tree
            var parentNode = await _context.TreeNodes
                .FirstOrDefaultAsync(n => n.Id == parentNodeId && n.TreeId == tree.Id);
                
            if (parentNode == null)
            {
                throw new NodeNotFoundException($"Parent node with ID {parentNodeId} not found in tree '{treeName}'");
            }
            
            // Check for duplicate name among siblings
            var siblingExists = await _context.TreeNodes
                .AnyAsync(n => n.ParentNodeId == parentNodeId && n.Name == nodeName);
                
            if (siblingExists)
            {
                throw new DuplicateNodeNameException($"A node with name '{nodeName}' already exists among siblings");
            }
            
            var newNode = new TreeNode
            {
                Name = nodeName,
                TreeId = tree.Id,
                ParentNodeId = parentNodeId.Value
            };
            
            _context.TreeNodes.Add(newNode);
        }
        
        await _context.SaveChangesAsync();
    }
    
    /// <summary>
    /// Deletes a node and all its descendants
    /// </summary>
    public async Task DeleteNodeAsync(long nodeId)
    {
        var node = await _context.TreeNodes
            .Include(n => n.Children)
            .FirstOrDefaultAsync(n => n.Id == nodeId);
            
        if (node == null)
        {
            throw new NodeNotFoundException($"Node with ID {nodeId} not found");
        }
        
        // Check if node has children
        if (node.Children.Any())
        {
            throw new NodeHasChildrenException("You have to delete all children nodes first");
        }
        
        _context.TreeNodes.Remove(node);
        await _context.SaveChangesAsync();
    }
    
    /// <summary>
    /// Renames a node
    /// </summary>
    public async Task RenameNodeAsync(long nodeId, string newNodeName)
    {
        var node = await _context.TreeNodes
            .FirstOrDefaultAsync(n => n.Id == nodeId);
            
        if (node == null)
        {
            throw new NodeNotFoundException($"Node with ID {nodeId} not found");
        }
        
        // Check for duplicate name among siblings
        var siblingExists = await _context.TreeNodes
            .AnyAsync(n => n.ParentNodeId == node.ParentNodeId && n.Name == newNodeName && n.Id != nodeId);
                
        if (siblingExists)
        {
            throw new DuplicateNodeNameException($"A node with name '{newNodeName}' already exists among siblings");
        }
        
        node.Name = newNodeName;
        await _context.SaveChangesAsync();
    }
    
    /// <summary>
    /// Maps a TreeNode to MNode (including children)
    /// </summary>
    private MNode MapToMNode(TreeNode? node, IQueryable<TreeNode> treeNodes)
    {
        if (node == null)
        {
            return new MNode();
        }
        
        return new MNode
        {
            Id = node.Id,
            Name = node.Name,
            Children = treeNodes.Select(tn => new MNode { Id = tn.Id, Name = tn.Name, ParentId = tn.ParentNodeId }).ToList()
        };
    }
}