using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AutoImportManager.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Brand = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    OriginCountry = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    BasePriceHuf = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    EngineCc = table.Column<int>(type: "INTEGER", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ImportOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CarId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    CustomerName = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    ShippingCostHuf = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    CustomsDutyHuf = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    VatHuf = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    RegistrationFeeHuf = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    TotalEstimatedCostHuf = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    IsVeteranImport = table.Column<bool>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImportOrders_Cars_CarId",
                        column: x => x.CarId,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "BasePriceHuf", "Brand", "EngineCc", "ImageUrl", "IsAvailable", "Model", "OriginCountry", "Year" },
                values: new object[,]
                {
                    { 1, 18500000m, "Nissan", 2568, "https://images.unsplash.com/photo-1611312752514-9439fdba223d?auto=format&fit=crop&w=900&q=80", true, "Skyline GT-R (R32)", "Japán", 1992 },
                    { 2, 14200000m, "Ford", 5038, "https://images.unsplash.com/photo-1625231334168-35067f8853ed?auto=format&fit=crop&w=900&q=80", true, "Mustang GT", "USA", 2021 },
                    { 3, 11900000m, "Subaru", 2457, "https://images.unsplash.com/photo-1530648006762-8d9578c273c4?auto=format&fit=crop&w=900&q=80", true, "WRX STI", "Japán", 2020 },
                    { 4, 21500000m, "Land Rover", 2996, "https://images.unsplash.com/photo-1753030505007-98ceef668415?auto=format&fit=crop&w=900&q=80", true, "Defender 110", "Egyéb", 2022 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ImportOrders_CarId",
                table: "ImportOrders",
                column: "CarId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImportOrders");

            migrationBuilder.DropTable(
                name: "Cars");
        }
    }
}
