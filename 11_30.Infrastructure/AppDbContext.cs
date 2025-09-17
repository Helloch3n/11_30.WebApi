using _11_30.Domain.Entities.QuestionBank;
using Microsoft.EntityFrameworkCore;

namespace _11_30.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<QuestionBank> QuestionBanks => Set<QuestionBank>();
        public DbSet<Question> Questions => Set<Question>();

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
