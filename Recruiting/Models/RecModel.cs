using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Recruiting.Models
{
    public partial class RecModel : DbContext
    {
        public RecModel()
            : base("name=RecModelFinal")
        {
        }

        public virtual DbSet<C__MigrationHistory> C__MigrationHistory { get; set; }
        public virtual DbSet<BmiLevels> BmiLevels { get; set; }
        public virtual DbSet<Degrees> Degrees { get; set; }
        public virtual DbSet<Drivers> Drivers { get; set; }
        public virtual DbSet<EnglishMastery> EnglishMastery { get; set; }
        public virtual DbSet<EvaluatedIndexes> EvaluatedIndexes { get; set; }
        public virtual DbSet<EvaluatedIndexFurmulas> EvaluatedIndexFurmulas { get; set; }
        public virtual DbSet<EvaluatedIndexItems> EvaluatedIndexItems { get; set; }
        public virtual DbSet<Genders> Genders { get; set; }
        public virtual DbSet<IndexTypes> IndexTypes { get; set; }
        public virtual DbSet<LicenceTypes> LicenceTypes { get; set; }
        public virtual DbSet<MaritalStatuses> MaritalStatuses { get; set; }
        public virtual DbSet<Mastery> Mastery { get; set; }
        public virtual DbSet<MilitaryStatuses> MilitaryStatuses { get; set; }
        public virtual DbSet<OveralScoreTypes> OveralScoreTypes { get; set; }
        public virtual DbSet<QualityLevel> QualityLevel { get; set; }
        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<BardiaTesti> BardiaTesti { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BmiLevels>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<Degrees>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<Degrees>()
                .HasMany(e => e.Drivers)
                .WithOptional(e => e.Degrees)
                .HasForeignKey(e => e.DegreeId);

            modelBuilder.Entity<Drivers>()
                .Property(e => e.GraduationYear)
                .IsUnicode(false);

            modelBuilder.Entity<Drivers>()
                .Property(e => e.Weight)
                .HasPrecision(6, 2);

            modelBuilder.Entity<Drivers>()
                .Property(e => e.Height)
                .HasPrecision(6, 2);

            modelBuilder.Entity<Drivers>()
                .Property(e => e.Bmi)
                .HasPrecision(6, 2);

            modelBuilder.Entity<EnglishMastery>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<EvaluatedIndexes>()
                .HasMany(e => e.EvaluatedIndexFurmulas)
                .WithRequired(e => e.EvaluatedIndexes)
                .HasForeignKey(e => e.IndexId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EvaluatedIndexes>()
                .HasMany(e => e.EvaluatedIndexItems)
                .WithRequired(e => e.EvaluatedIndexes)
                .HasForeignKey(e => e.IndexId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EvaluatedIndexFurmulas>()
                .Property(e => e.MinVal)
                .HasPrecision(10, 2);

            modelBuilder.Entity<EvaluatedIndexFurmulas>()
                .Property(e => e.MaxVal)
                .HasPrecision(10, 2);

            modelBuilder.Entity<EvaluatedIndexFurmulas>()
                .Property(e => e.Point)
                .HasPrecision(10, 2);

            modelBuilder.Entity<EvaluatedIndexItems>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<Genders>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<Genders>()
                .HasMany(e => e.Drivers)
                .WithOptional(e => e.Genders)
                .HasForeignKey(e => e.GenderId);

            modelBuilder.Entity<IndexTypes>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<IndexTypes>()
                .HasMany(e => e.EvaluatedIndexes)
                .WithOptional(e => e.IndexTypes)
                .HasForeignKey(e => e.IndexTypeId);

            modelBuilder.Entity<LicenceTypes>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<LicenceTypes>()
                .HasMany(e => e.Drivers)
                .WithOptional(e => e.LicenceTypes)
                .HasForeignKey(e => e.LicenceTypeId);

            modelBuilder.Entity<MaritalStatuses>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<MaritalStatuses>()
                .HasMany(e => e.Drivers)
                .WithOptional(e => e.MaritalStatuses)
                .HasForeignKey(e => e.MaritalId);

            modelBuilder.Entity<Mastery>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<Mastery>()
                .HasMany(e => e.Drivers)
                .WithOptional(e => e.Mastery)
                .HasForeignKey(e => e.EnglishMasteryId);

            modelBuilder.Entity<MilitaryStatuses>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<MilitaryStatuses>()
                .HasMany(e => e.Drivers)
                .WithOptional(e => e.MilitaryStatuses)
                .HasForeignKey(e => e.MilitaryStatusId);

            modelBuilder.Entity<OveralScoreTypes>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<QualityLevel>()
                .Property(e => e.Title)
                .IsUnicode(false);

            modelBuilder.Entity<Users>()
                .Property(e => e.UserName)
                .IsUnicode(false);

            modelBuilder.Entity<Users>()
                .Property(e => e.Password)
                .IsUnicode(false);

        }
    }
}
