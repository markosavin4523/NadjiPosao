using Microsoft.EntityFrameworkCore;
using NadjiPosao.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace NadjiPosao.DataAcess
{
    public class NadjiPosaoDbContext : DbContext
    {
        private string _connString;

        public NadjiPosaoDbContext(string connString)
        {
            _connString = connString;
        }
        public NadjiPosaoDbContext()
        {
            _connString = "Server=DESKTOP-6KVCI9U\\SQLEXPRESS;Database=NadjiPosao;Trusted_Connection=True;TrustServerCertificate=True;";
        }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connString).UseLazyLoadingProxies();
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(NadjiPosaoDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges()
        {
            AutoSetProperties();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AutoSetProperties();
            return base.SaveChangesAsync(cancellationToken);
        }
        private void AutoSetProperties()
        {
            DateTime now = DateTime.Now;

            foreach (var entry in ChangeTracker.Entries<Entity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = now;
                        entry.Entity.UpdatedAt = null;
                        entry.Entity.DeletedAt = null;
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = now;
                        break;

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.DeletedAt = now;
                        entry.Entity.IsDeleted = true;
                        break;
                }
            }
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<City> Cities { get; set; }

        public DbSet<CompanyInfo> CompanyInfos { get; set; }

        public DbSet<JobApplication> JobApplications { get; set; }

        public DbSet<JobPosition> JobPositions { get; set; }

        public DbSet<LogEntry> LogEntries { get; set; }

        public DbSet<ProfileInfo> ProfileInfos { get; set;  }

        public DbSet<Role> Roles { get; set; }

        public DbSet<SavedPosition> SavedPositions { get; set; }

        public  DbSet<UseCase> UseCases { get; set; }

        public DbSet<AuthToken> AuthTokens { get; set; }

        public DbSet<ApplicationStatus> ApplicationStatuses { get; set; }


        }
}
