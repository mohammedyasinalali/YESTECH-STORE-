using Logistics.Web.Enums;
using Logistics.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CustomerOrder> CustomerOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
                                    
            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Elektronik",         Icon = "💻", Slug = "elektronik" },
                new Category { Id = 2, Name = "Giyim",              Icon = "👗", Slug = "giyim" },
                new Category { Id = 3, Name = "Ev & Yaşam",         Icon = "🏠", Slug = "ev-yasam" },
                new Category { Id = 4, Name = "Spor & Outdoor",     Icon = "⚽", Slug = "spor" },
                new Category { Id = 5, Name = "Kozmetik",           Icon = "💄", Slug = "kozmetik" },
                new Category { Id = 6, Name = "Süpermarket",        Icon = "🛒", Slug = "supermarket" },
                new Category { Id = 7, Name = "Kitap & Hobi",       Icon = "📚", Slug = "kitap" },
                new Category { Id = 8, Name = "Ayakkabı & Çanta",   Icon = "👟", Slug = "ayakkabi" }
            );
 
            // Seed Users
            modelBuilder.Entity<AppUser>().HasData(
                new AppUser { Id = 1, FullName = "Sistem Yöneticisi", Email = "admin@logistik.com",    Password = "admin123",    Role = UserRole.Admin },
                new AppUser { Id = 2, FullName = "Ali Kaya",          Email = "satici@logistik.com",   Password = "satici123",   Role = UserRole.Seller,  ShopName = "Ali Elektronik",    ShopDescription = "En iyi elektronik ürünleri" },
                new AppUser { Id = 3, FullName = "Ayşe Demir",        Email = "satici2@logistik.com",  Password = "satici123",   Role = UserRole.Seller,  ShopName = "Ayşe Moda",         ShopDescription = "Şık giyim ürünleri" },
                new AppUser { Id = 4, FullName = "Müşteri Demo",      Email = "musteri@logistik.com",  Password = "musteri123",  Role = UserRole.Customer },
                new AppUser { Id = 5, FullName = "Depo Görevlisi",    Email = "depo@logistik.com",     Password = "depo123",     Role = UserRole.WarehouseWorker }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                // Electronics
                new Product { Id = 1,  Name = "Laptop HP Pavilion 15",        Description = "Intel Core i7, 16GB RAM, 512GB SSD",        Price = 18999m, OriginalPrice = 22999m, StockQuantity = 10, IsComposite = true,  CategoryId = 1, SellerId = 2, Rating = 4.5, ReviewCount = 1247, IsBestSeller = true,  IsFeatured = true,  ImageEmoji = "💻", ImageBgColor = "#e8f4f8" },
                new Product { Id = 2,  Name = "Samsung Galaxy S24 Ultra",      Description = "12GB RAM, 256GB, 200MP Kamera",             Price = 54999m, OriginalPrice = 59999m, StockQuantity = 15, IsComposite = false, CategoryId = 1, SellerId = 2, Rating = 4.8, ReviewCount = 3520, IsBestSeller = true,  IsFeatured = true,  ImageEmoji = "📱", ImageBgColor = "#f0f0f5" },
                new Product { Id = 3,  Name = "Sony WH-1000XM5 Kulaklık",     Description = "Gürültü Önleme, 30 Saat Pil",               Price = 8499m,  OriginalPrice = 10999m, StockQuantity = 30, IsComposite = false, CategoryId = 1, SellerId = 2, Rating = 4.7, ReviewCount = 892,  IsBestSeller = false, IsFeatured = true,  ImageEmoji = "🎧", ImageBgColor = "#f5f0e8" },
                new Product { Id = 4,  Name = "Logitech MX Master 3 Mouse",   Description = "Kablosuz, Ergonomik, 4000 DPI",              Price = 2199m,  OriginalPrice = 2799m,  StockQuantity = 50, IsComposite = false, CategoryId = 1, SellerId = 2, Rating = 4.6, ReviewCount = 445,  IsBestSeller = false, IsFeatured = false, ImageEmoji = "🖱️", ImageBgColor = "#f0f5f0" },
                // Fashion
                new Product { Id = 5,  Name = "Nike Air Max 270 Spor Ayakkabı", Description = "Erkek, Siyah, 40-45 Numara",             Price = 3499m,  OriginalPrice = 4299m,  StockQuantity = 45, IsComposite = false, CategoryId = 8, SellerId = 3, Rating = 4.4, ReviewCount = 2310, IsBestSeller = true,  IsFeatured = true,  ImageEmoji = "👟", ImageBgColor = "#f0f0f0" },
                new Product { Id = 6,  Name = "Oversize Kapüşonlu Sweatshirt", Description = "Unisex, %100 Pamuk, 5 Renk Seçeneği",      Price = 599m,   OriginalPrice = 899m,   StockQuantity = 120, IsComposite = false, CategoryId = 2, SellerId = 3, Rating = 4.3, ReviewCount = 1890, IsBestSeller = true,  IsFeatured = false, ImageEmoji = "👕", ImageBgColor = "#faf0f0" },
                // Home
                new Product { Id = 7,  Name = "Nespresso Vertuo Pop Kahve",   Description = "Kapsüllü Kahve Makinesi, 5 Renk",           Price = 3299m,  OriginalPrice = 3999m,  StockQuantity = 25, IsComposite = false, CategoryId = 3, SellerId = 2, Rating = 4.6, ReviewCount = 3102, IsBestSeller = true,  IsFeatured = true,  ImageEmoji = "☕", ImageBgColor = "#f5efe8" },
                new Product { Id = 8,  Name = "Mekanik Klavye Redragon",       Description = "RGB, Blue Switch, TKL Format",              Price = 1299m,  OriginalPrice = 1699m,  StockQuantity = 35, IsComposite = false, CategoryId = 1, SellerId = 2, Rating = 4.2, ReviewCount = 678,  IsBestSeller = false, IsFeatured = false, ImageEmoji = "⌨️", ImageBgColor = "#f0f0f5" },
                // Sports
                new Product { Id = 9,  Name = "Yoga Matı Premium",             Description = "6mm Kalınlık, Kaymaz Yüzey, 183x61cm",      Price = 449m,   OriginalPrice = 699m,   StockQuantity = 80, IsComposite = false, CategoryId = 4, SellerId = 3, Rating = 4.5, ReviewCount = 1234, IsBestSeller = false, IsFeatured = false, ImageEmoji = "🧘", ImageBgColor = "#f0f5f0" },
                new Product { Id = 10, Name = "Apple Watch Series 9",          Description = "45mm, GPS, Su Geçirmez, Alüminyum",         Price = 12999m, OriginalPrice = 15999m, StockQuantity = 12, IsComposite = false, CategoryId = 1, SellerId = 2, Rating = 4.9, ReviewCount = 5420, IsBestSeller = true,  IsFeatured = true,  ImageEmoji = "⌚", ImageBgColor = "#f5f5f0" }
            );
        }
    }
}