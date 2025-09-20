using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HW23.Migrations
{
    /// <inheritdoc />
    public partial class AnimalMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Adopters",
                columns: table => new
                {
                    AdopterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdopterFull = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdopterPhone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adopters", x => x.AdopterId);
                });

            migrationBuilder.CreateTable(
                name: "Donations",
                columns: table => new
                {
                    DonationsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EndAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donations", x => x.DonationsID);
                });

            migrationBuilder.CreateTable(
                name: "Posters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PosterName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    phone_number = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Posters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Animals",
                columns: table => new
                {
                    AnimalID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnimalName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnimalLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnimalImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnimalStory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnimalGender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnimalAge = table.Column<int>(type: "int", nullable: false),
                    AnimalWeight = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    AnimalAdoptionStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AnimalBreed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnimalType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PosterID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animals", x => x.AnimalID);
                    table.ForeignKey(
                        name: "FK_Animals_Posters_PosterID",
                        column: x => x.PosterID,
                        principalTable: "Posters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AdoptionRecords",
                columns: table => new
                {
                    AdoptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdopterId = table.Column<int>(type: "int", nullable: false),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    AdoptionDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdoptionRecords", x => x.AdoptionId);
                    table.ForeignKey(
                        name: "FK_AdoptionRecords_Adopters_AdopterId",
                        column: x => x.AdopterId,
                        principalTable: "Adopters",
                        principalColumn: "AdopterId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AdoptionRecords_Animals_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animals",
                        principalColumn: "AnimalID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdoptionRecords_AdopterId",
                table: "AdoptionRecords",
                column: "AdopterId");

            migrationBuilder.CreateIndex(
                name: "IX_AdoptionRecords_AnimalId",
                table: "AdoptionRecords",
                column: "AnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_Animals_PosterID",
                table: "Animals",
                column: "PosterID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdoptionRecords");

            migrationBuilder.DropTable(
                name: "Donations");

            migrationBuilder.DropTable(
                name: "Adopters");

            migrationBuilder.DropTable(
                name: "Animals");

            migrationBuilder.DropTable(
                name: "Posters");
        }
    }
}
