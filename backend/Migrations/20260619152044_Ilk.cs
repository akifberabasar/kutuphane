using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Kutuphane.Migrations
{
    /// <inheritdoc />
    public partial class Ilk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kitaplar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Yazar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stok = table.Column<int>(type: "int", nullable: false),
                    Kategori = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KapakUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Puan = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kitaplar", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Kitaplar",
                columns: new[] { "Id", "Ad", "Fiyat", "KapakUrl", "Kategori", "Puan", "Stok", "Yazar" },
                values: new object[,]
                {
                    { 1, "Suç ve Ceza", 145.50m, "", "Roman", 4.7999999999999998, 12, "Dostoyevski" },
                    { 2, "Sefiller", 189.90m, "", "Roman", 4.7000000000000002, 7, "Victor Hugo" },
                    { 3, "1984", 98.00m, "", "Distopya", 4.9000000000000004, 25, "George Orwell" },
                    { 4, "Kürk Mantolu Madonna", 75.25m, "", "Roman", 4.5999999999999996, 0, "Sabahattin Ali" },
                    { 5, "Sapiens", 210.00m, "", "Tarih", 4.5, 9, "Yuval Noah Harari" },
                    { 6, "Simyacı", 89.90m, "", "Roman", 4.2999999999999998, 18, "Paulo Coelho" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kitaplar");
        }
    }
}
