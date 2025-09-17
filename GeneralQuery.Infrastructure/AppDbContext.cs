using GeneralQuery.Domain.Entities.GeneralQuery;
using Microsoft.EntityFrameworkCore;

namespace GeneralQuery.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<GeneralQueryAction> GeneralQueryActions => Set<GeneralQueryAction>();
        public DbSet<GeneralQueryField> GeneralQueryFields => Set<GeneralQueryField>();
        public DbSet<GeneralQueryType> GeneralQueryTypes => Set<GeneralQueryType>();
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //加载当前程序集的实体类
            modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
        }
    }
}
