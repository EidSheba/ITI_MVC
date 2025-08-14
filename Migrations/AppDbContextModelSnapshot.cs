// AppDbContextModelSnapshot.cs
// This file stores the current model snapshot for EF Core migrations
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ThirdTask.Data;

#nullable disable

namespace ThirdTask.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        // Builds the current model state so EF can track changes
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            // Database-level configuration
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.8")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            // Many-to-many relation table between Courses and Instructors
            modelBuilder.Entity("CourseInstructor", entity =>
            {
                entity.Property<Guid>("CoursesId")
                    .HasColumnType("uniqueidentifier");

                entity.Property<int>("InstructorsId")
                    .HasColumnType("int");

                entity.HasKey("CoursesId", "InstructorsId");

                entity.HasIndex("InstructorsId");

                entity.ToTable("CourseInstructor");
            });

            // Courses table definition
            modelBuilder.Entity("Task1.Models.Course", entity =>
            {
                entity.Property<Guid>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("uniqueidentifier");

                entity.Property<int>("Category")
                    .HasColumnType("int");

                entity.Property<string>("Description")
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnType("nvarchar(500)");

                entity.Property<DateTime>("EndDate")
                    .HasColumnType("datetime2");

                entity.Property<bool>("IsActive")
                    .HasColumnType("bit");

                entity.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("nvarchar(100)");

                entity.Property<DateTime>("StartDate")
                    .HasColumnType("datetime2");

                entity.HasKey("Id");

                entity.ToTable("Courses");
            });

            // Instructors table definition
            modelBuilder.Entity("Task1.Models.Instructor", entity =>
            {
                entity.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(entity.Property<int>("Id"));

                entity.Property<string>("Bio")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                entity.Property<string>("FirstName")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                entity.Property<bool>("IsActive")
                    .HasColumnType("bit");

                entity.Property<string>("LastName")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                entity.Property<int>("specialization")
                    .HasColumnType("int");

                entity.HasKey("Id");

                entity.ToTable("Instructors");
            });

            // Define foreign key relations for the join table
            modelBuilder.Entity("CourseInstructor", entity =>
            {
                entity.HasOne("Task1.Models.Course", null)
                    .WithMany()
                    .HasForeignKey("CoursesId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                entity.HasOne("Task1.Models.Instructor", null)
                    .WithMany()
                    .HasForeignKey("InstructorsId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });
#pragma warning restore 612, 618
        }
    }
}
