using Microsoft.EntityFrameworkCore;
using Techassignment.Models;

namespace Techassignment.Data;

/// <summary>
/// Database context for the application
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Tree> Trees { get; set; }
    public DbSet<TreeNode> TreeNodes { get; set; }
    public DbSet<ExceptionJournal> ExceptionJournals { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Tree configuration
        modelBuilder.Entity<Tree>(entity =>
        {
            entity.HasIndex(e => e.TreeName).IsUnique();
        });
        
        // TreeNode configuration
        modelBuilder.Entity<TreeNode>(entity =>
        {
            entity.HasOne(e => e.Tree)
                .WithMany()
                .HasForeignKey(e => e.TreeId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentNodeId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Ensure unique name among siblings
            entity.HasIndex(e => new { e.ParentNodeId, e.Name }).IsUnique();
        });
        
        // ExceptionJournal configuration
        modelBuilder.Entity<ExceptionJournal>(entity =>
        {
            entity.HasIndex(e => e.Timestamp);
        });
    }
}