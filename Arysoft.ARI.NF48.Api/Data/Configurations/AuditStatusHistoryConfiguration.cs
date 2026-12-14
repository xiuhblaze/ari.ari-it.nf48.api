using Arysoft.ARI.NF48.Api.Models;
using System.Data.Entity;

namespace Arysoft.ARI.NF48.Api.Data.Configurations
{
    public class AuditStatusHistoryConfiguration
    {
        public static void Configure(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AuditStatusHistory>()
                .ToTable("AuditStatusHistories")
                .HasKey(m => m.ID);

            modelBuilder.Entity<AuditStatusHistory>()
                .Property(m => m.ID)
                .HasColumnName("AuditStatusHistoryID");

            modelBuilder.Entity<AuditStatusHistory>()
                .Property(m => m.OldStatus)
                .IsRequired();

            modelBuilder.Entity<AuditStatusHistory>()
                .Property(m => m.NewStatus)
                .IsRequired();

            modelBuilder.Entity<AuditStatusHistory>()
                .Property(m => m.ChangedBy)
                .HasMaxLength(50);

            modelBuilder.Entity<AuditStatusHistory>()
                .Property(m => m.Comments)
                .HasMaxLength(250);

            modelBuilder.Entity<AuditStatusHistory>()
                .Property(m => m.Status)
                .IsRequired();

            modelBuilder.Entity<AuditStatusHistory>()
                .Property(m => m.Created)
                .IsRequired();

            modelBuilder.Entity<AuditStatusHistory>()
                .Property(m => m.Updated)
                .IsRequired();

            modelBuilder.Entity<AuditStatusHistory>()
                .Property(m => m.UpdatedUser)
                .HasMaxLength(50)
                .IsRequired();
        } // Configure
    }
}