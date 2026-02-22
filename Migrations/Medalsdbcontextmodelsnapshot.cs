using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MedalsApi.Data;

#nullable disable

namespace MedalsApi.Migrations;

[DbContext(typeof(MedalsDbContext))]
partial class MedalsDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "8.0.0");

        modelBuilder.Entity("MedalsApi.Models.Country", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            b.Property<int>("Bronze")
                .HasColumnType("INTEGER");

            b.Property<int>("Gold")
                .HasColumnType("INTEGER");

            b.Property<string>("Name")
                .IsRequired()
                .HasColumnType("TEXT");

            b.Property<int>("Silver")
                .HasColumnType("INTEGER");

            b.HasKey("Id");

            b.HasIndex("Name").IsUnique();

            b.ToTable("Countries");

            b.HasData(
                new { Id = 1, Bronze = 42, Gold = 40, Name = "United States", Silver = 44 },
                new { Id = 2, Bronze = 18, Gold = 38, Name = "China",         Silver = 32 },
                new { Id = 3, Bronze = 22, Gold = 22, Name = "Great Britain", Silver = 21 },
                new { Id = 4, Bronze = 16, Gold = 18, Name = "Australia",     Silver = 19 }
            );
        });
#pragma warning restore 612, 618
    }
}