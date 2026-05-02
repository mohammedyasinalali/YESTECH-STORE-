using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Logistics.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    ShopName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShopDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OriginalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    IsComposite = table.Column<bool>(type: "bit", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false),
                    ReviewCount = table.Column<int>(type: "int", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    IsBestSeller = table.Column<bool>(type: "bit", nullable: false),
                    ImageEmoji = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageBgColor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    SellerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Products_Users_SellerId",
                        column: x => x.SellerId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Icon", "Name", "Slug" },
                values: new object[,]
                {
                    { 1, "💻", "Elektronik", "elektronik" },
                    { 2, "👗", "Giyim", "giyim" },
                    { 3, "🏠", "Ev & Yaşam", "ev-yasam" },
                    { 4, "⚽", "Spor & Outdoor", "spor" },
                    { 5, "💄", "Kozmetik", "kozmetik" },
                    { 6, "🛒", "Süpermarket", "supermarket" },
                    { 7, "📚", "Kitap & Hobi", "kitap" },
                    { 8, "👟", "Ayakkabı & Çanta", "ayakkabi" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FullName", "Password", "Role", "ShopDescription", "ShopName" },
                values: new object[,]
                {
                    { 1, "admin@logistik.com", "Sistem Yöneticisi", "admin123", 0, null, null },
                    { 2, "satici@logistik.com", "Ali Kaya", "satici123", 1, "En iyi elektronik ürünleri", "Ali Elektronik" },
                    { 3, "satici2@logistik.com", "Ayşe Demir", "satici123", 1, "Şık giyim ürünleri", "Ayşe Moda" },
                    { 4, "musteri@logistik.com", "Müşteri Demo", "musteri123", 2, null, null },
                    { 5, "depo@logistik.com", "Depo Görevlisi", "depo123", 3, null, null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "ImageBgColor", "ImageEmoji", "IsBestSeller", "IsComposite", "IsFeatured", "Name", "OriginalPrice", "Price", "Rating", "ReviewCount", "SellerId", "StockQuantity" },
                values: new object[,]
                {
                    { 1, 1, "Intel Core i7, 16GB RAM, 512GB SSD", "#e8f4f8", "💻", true, true, true, "Laptop HP Pavilion 15", 22999m, 18999m, 4.5, 1247, 2, 10 },
                    { 2, 1, "12GB RAM, 256GB, 200MP Kamera", "#f0f0f5", "📱", true, false, true, "Samsung Galaxy S24 Ultra", 59999m, 54999m, 4.7999999999999998, 3520, 2, 15 },
                    { 3, 1, "Gürültü Önleme, 30 Saat Pil", "#f5f0e8", "🎧", false, false, true, "Sony WH-1000XM5 Kulaklık", 10999m, 8499m, 4.7000000000000002, 892, 2, 30 },
                    { 4, 1, "Kablosuz, Ergonomik, 4000 DPI", "#f0f5f0", "🖱️", false, false, false, "Logitech MX Master 3 Mouse", 2799m, 2199m, 4.5999999999999996, 445, 2, 50 },
                    { 5, 8, "Erkek, Siyah, 40-45 Numara", "#f0f0f0", "👟", true, false, true, "Nike Air Max 270 Spor Ayakkabı", 4299m, 3499m, 4.4000000000000004, 2310, 3, 45 },
                    { 6, 2, "Unisex, %100 Pamuk, 5 Renk Seçeneği", "#faf0f0", "👕", true, false, false, "Oversize Kapüşonlu Sweatshirt", 899m, 599m, 4.2999999999999998, 1890, 3, 120 },
                    { 7, 3, "Kapsüllü Kahve Makinesi, 5 Renk", "#f5efe8", "☕", true, false, true, "Nespresso Vertuo Pop Kahve", 3999m, 3299m, 4.5999999999999996, 3102, 2, 25 },
                    { 8, 1, "RGB, Blue Switch, TKL Format", "#f0f0f5", "⌨️", false, false, false, "Mekanik Klavye Redragon", 1699m, 1299m, 4.2000000000000002, 678, 2, 35 },
                    { 9, 4, "6mm Kalınlık, Kaymaz Yüzey, 183x61cm", "#f0f5f0", "🧘", false, false, false, "Yoga Matı Premium", 699m, 449m, 4.5, 1234, 3, 80 },
                    { 10, 1, "45mm, GPS, Su Geçirmez, Alüminyum", "#f5f5f0", "⌚", true, false, true, "Apple Watch Series 9", 15999m, 12999m, 4.9000000000000004, 5420, 2, 12 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SellerId",
                table: "Products",
                column: "SellerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
