using Microsoft.EntityFrameworkCore;

namespace DocumentAssistant.API.Infrastructure;

public class DocumentDbContext : DbContext
{
    public DocumentDbContext(DbContextOptions<DocumentDbContext> options) : base(options)
    {
    }

    public DbSet<DocumentAssistant.API.Models.Document> Documents => Set<DocumentAssistant.API.Models.Document>();
}

    
