using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedalsApi.Migrations;


public partial class InitialCreate : Migration
{
  
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Countries",
            columns: table => new
            {
                Id     = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name   = table.Column<string>(type: "TEXT", nullable: false),
                Gold   = table.Column<int>(type: "INTEGER", nullable: false),
                Silver = table.Column<int>(type: "INTEGER", nullable: false),
                Bronze = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Countries", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Countries_Name",
            table: "Countries",
            column: "Name",
            unique: true);

        
        migrationBuilder.InsertData(
            table: "Countries",
            columns: ["Id", "Name", "Gold", "Silver", "Bronze"],
            values: new object[,]
            {
                { 1, "United States", 40, 44, 42 },
                { 2, "China",         38, 32, 18 },
                { 3, "Great Britain", 22, 21, 22 },
                { 4, "Australia",     18, 19, 16 }
            });
    }

    
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Countries");
    }
}