using Microsoft.EntityFrameworkCore;
using OnionArcApp.Domain.Entities;
using OnionArcApp.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Persistence.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Metodu bul
            var method = typeof(AppDbContext).GetMethod(
                nameof(SoftDeleteFilter),
                BindingFlags.NonPublic | BindingFlags.Static);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType)
                    && entityType.BaseType == null)
                {
                    // 2. Generic tipini belirle
                    var genericMethod = method!.MakeGenericMethod(entityType.ClrType);
                    // 3. Metodu çalıştır
                    genericMethod.Invoke(null, new object[] { modelBuilder });
                }
            }
        }

        private static void SoftDeleteFilter<T>(ModelBuilder modelBuilder)
            where T : BaseEntity
        {
            modelBuilder.Entity<T>()
                .HasQueryFilter(x => !x.IsDeleted);
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
