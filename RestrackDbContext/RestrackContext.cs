using Microsoft.EntityFrameworkCore;
using RestrackEntityLibrary.Entities;

namespace RestrackDbContext;

public class RestrackContext : DbContext
{
    public RestrackContext(DbContextOptions<RestrackContext> options) : base(options) { }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<ScientificResult> ScientificResults => Set<ScientificResult>();
    public DbSet<ResultType> ResultTypes => Set<ResultType>();
    public DbSet<Publication> Publications => Set<Publication>();
    public DbSet<SearchKeyword> SearchKeywords => Set<SearchKeyword>();

    // reference table (renamed)
    public DbSet<ResultReference> ResultReferences => Set<ResultReference>();

    public DbSet<AuthorWork> AuthorWorks => Set<AuthorWork>();
    public DbSet<ScientificResultReference> ScientificResultReferences => Set<ScientificResultReference>();
    public DbSet<ScientificResultKeyword> ScientificResultKeywords => Set<ScientificResultKeyword>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // composite keys (M:N)
        modelBuilder.Entity<AuthorWork>()
            .HasKey(x => new { x.ScientificResultId, x.AuthorId });

        modelBuilder.Entity<ScientificResultReference>()
            .HasKey(x => new { x.ScientificResultId, x.ResultReferenceId });

        modelBuilder.Entity<ScientificResultKeyword>()
            .HasKey(x => new { x.ScientificResultId, x.SearchKeywordId });

        // unique indexes (optional but useful)
        modelBuilder.Entity<Author>()
            .HasIndex(a => a.Email)
            .IsUnique();

        modelBuilder.Entity<ResultType>()
            .HasIndex(r => r.Name)
            .IsUnique();

        modelBuilder.Entity<SearchKeyword>()
            .HasIndex(k => k.Name)
            .IsUnique();
    }
}