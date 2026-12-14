using Arysoft.ARI.NF48.Api.Models;
using System.Data.Entity;

namespace Arysoft.ARI.NF48.Api.Data.Configurations
{
    public class DocumentRuleConfiguration
    {
        public static void Configure(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentRule>()
                .ToTable("DocumentRules")
                .HasKey(m => m.ID);

            modelBuilder.Entity<DocumentRule>()
                .Property(m => m.ID)
                .HasColumnName("DocumentRuleID");

            //modelBuilder.Entity<DocumentRule>()
            //    .Property(m => m.DocumentOwnerType)
            //    .IsRequired();

            modelBuilder.Entity<DocumentRule>()
                .Property(m => m.Description)
                .HasMaxLength(500);

            modelBuilder.Entity<DocumentRule>()
                .Property(m => m.Status)
                .IsRequired();

            modelBuilder.Entity<DocumentRule>()
                .Property(m => m.Created)
                .IsRequired();

            modelBuilder.Entity<DocumentRule>()
                .Property(m => m.Updated)
                .IsRequired();

            modelBuilder.Entity<DocumentRule>()
                .Property(m => m.UpdatedUser)
                .HasMaxLength(50)
                .IsRequired();
        } // Configure
    }
}