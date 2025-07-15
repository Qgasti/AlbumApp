using Microsoft.EntityFrameworkCore;

namespace AlbumApp.Models
{
    public class AlbumDbContext : DbContext
    {
        public AlbumDbContext(DbContextOptions<AlbumDbContext> options) : base(options) { }

        public DbSet<TPhotos> Photos { get; set; }
        public DbSet<TMembers> Members { get; set; }
        public DbSet<TAlbums> Albums { get; set; }
    }
}