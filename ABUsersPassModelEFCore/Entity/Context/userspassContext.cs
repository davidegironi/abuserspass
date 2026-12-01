using AB.UsersPass.Model.Entity.Models;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace AB.UsersPass.Model.Entity.Context
{
    public partial class userspassContext : DbContext
    {
        public userspassContext()
        {
        }

        public userspassContext(DbContextOptions<userspassContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ugp_passusers> ugp_passusers { get; set; }
        public virtual DbSet<ugp_passusersextra> ugp_passusersextra { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(System.Configuration.ConfigurationManager.AppSettings["userspassConnectionString"]);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ugp_passusers>(entity =>
            {
                entity.HasKey(e => e.passusers_id);

                entity.Property(e => e.passusers_contacts).HasColumnType("text");

                entity.Property(e => e.passusers_email)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.passusers_name)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.passusers_notes).HasColumnType("text");

                entity.Property(e => e.passusers_passhash)
                    .IsRequired()
                    .HasMaxLength(72)
                    .IsUnicode(false);

                entity.Property(e => e.passusers_username)
                    .IsRequired()
                    .HasMaxLength(64)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ugp_passusersextra>(entity =>
            {
                entity.HasKey(e => e.passusersextra_id);

                entity.Property(e => e.passusersextra_datetime).HasColumnType("datetime");

                entity.Property(e => e.passusersextra_key)
                    .IsRequired()
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.passusersextra_value).HasColumnType("text");

                entity.HasOne(d => d.passusers)
                    .WithMany(p => p.ugp_passusersextra)
                    .HasForeignKey(d => d.passusers_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_passusersextra_ugp_passusers");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
