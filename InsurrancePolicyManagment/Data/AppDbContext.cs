using InsurrancePolicyManagment.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InsurrancePolicyManagment.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
			
		}

		public DbSet<User> Users { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<User>(entity =>
			{
				entity.HasKey(e => e.Id);
				entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
				entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
				entity.Property(e => e.PasswordHash).IsRequired();
				entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
				entity.HasIndex(e => e.Email).IsUnique();
			});
		}
	}
}
