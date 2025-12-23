using JwtAuthSample.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace JwtAuthSample.Model
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

        }

        /// <summary>
        /// 字段和表使用蛇形命名法
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                if(!string.IsNullOrWhiteSpace(entity.GetTableName())) entity.SetTableName(entity.GetTableName()!.ToSnakeCase());
                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(property.Name.ToSnakeCase());
                }

                foreach (var foreignKey in entity.GetForeignKeys())
                {
                    foreach (var property in foreignKey.Properties)
                    {
                        property.SetColumnName(property.Name.ToSnakeCase());
                    }
                }
            }

            // 种子数据
            modelBuilder.Entity<User>()
                .HasData(new List<User>
                {
                    new User {Id = 1, UserName = "Admin", Password="123456", Email="xueqin.cao@bwcs.mal", CreateTime = DateTime.Now},
                    new User {Id = 2, UserName = "Root", Password="123456", Email="root.cao@bwcs.mal", CreateTime = DateTime.Now},
                });
        }

        public DbSet<User> Users { get; set; }
        public DbSet<AccessToken> AccessTokens { get; set; }

    }
}
