using System;
using System.Collections.Generic;
using System.Linq;

namespace FRAPASA_C_shap.Services
{
    public class Product
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string Image { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public double Rating { get; set; }
        public string? Badge { get; set; }
        public List<string>? Colors { get; set; }
        public List<string>? Sizes { get; set; }
    }

    public class CartItem : Product
    {
        public int Quantity { get; set; }
        public string? SelectedColor { get; set; }
        public string? SelectedSize { get; set; }
    }

    public class AppState
    {
        public List<Product> Products { get; } = new()
        {
            new Product
            {
                Id = "1",
                Name = "Écouteurs Sans Fil Premium",
                Price = 179400,
                Image = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800&q=80",
                Description = "Découvrez un son cristallin avec nos écouteurs sans fil premium dotés de la réduction active du bruit.",
                Category = "Électronique",
                Rating = 4.8,
                Badge = "NOUVEAU",
                Colors = new() { "#000000", "#FFFFFF", "#FF6B6B" }
            },
            new Product
            {
                Id = "2",
                Name = "Montre en Cuir Minimaliste",
                Price = 269400,
                Image = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=800&q=80",
                Description = "Garde-temps élégant avec bracelet en cuir véritable et mouvement suisse.",
                Category = "Accessoires",
                Rating = 4.9,
                Badge = "BEST SELLER"
            },
            new Product
            {
                Id = "3",
                Name = "Baskets Design",
                Price = 113400,
                Image = "https://images.unsplash.com/photo-1549298916-b41d501d3772?w=800&q=80",
                Description = "Baskets confortables et élégantes pour un usage quotidien.",
                Category = "Chaussures",
                Rating = 4.7,
                Badge = "-20%",
                Sizes = new() { "US 7", "US 8", "US 9", "US 10", "US 11" }
            },
            new Product
            {
                Id = "4",
                Name = "Tracker de Fitness Intelligent",
                Price = 119400,
                Image = "https://images.unsplash.com/photo-1575311373937-040b8e1fd5b6?w=800&q=80",
                Description = "Suivez vos objectifs de santé et de fitness avec des capteurs avancés.",
                Category = "Électronique",
                Rating = 4.6
            },
            new Product
            {
                Id = "5",
                Name = "Lunettes de Soleil Luxe",
                Price = 209400,
                Image = "https://images.unsplash.com/photo-1572635196237-14b3f281503f?w=800&q=80",
                Description = "Protection UV avec un design intemporel et des matériaux premium.",
                Category = "Accessoires",
                Rating = 4.8,
                Badge = "NOUVEAU"
            },
            new Product
            {
                Id = "6",
                Name = "Écouteurs Sans Fil Pro",
                Price = 149400,
                Image = "https://images.unsplash.com/photo-1590658268037-6bf12165a8df?w=800&q=80",
                Description = "Véritables écouteurs sans fil avec une qualité sonore premium.",
                Category = "Électronique",
                Rating = 4.9,
                Colors = new() { "#000000", "#FFFFFF" }
            }
        };

        public List<CartItem> Cart { get; private set; } = new();
        public List<string> Favorites { get; private set; } = new();
        public string ViewMode { get; private set; } = "grid";

        public int CartCount => Cart.Sum(i => i.Quantity);

        public void AddToCart(Product product, string? color = null, string? size = null)
        {
            var existing = Cart.FirstOrDefault(i => i.Id == product.Id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                Cart.Add(new CartItem
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Image = product.Image,
                    Description = product.Description,
                    Category = product.Category,
                    Rating = product.Rating,
                    Badge = product.Badge,
                    Colors = product.Colors,
                    Sizes = product.Sizes,
                    Quantity = 1,
                    SelectedColor = color,
                    SelectedSize = size
                });
            }
        }

        public void RemoveFromCart(string id)
        {
            Cart = Cart.Where(i => i.Id != id).ToList();
        }

        public void UpdateQuantity(string id, int quantity)
        {
            if (quantity == 0)
            {
                RemoveFromCart(id);
                return;
            }

            var item = Cart.FirstOrDefault(i => i.Id == id);
            if (item != null)
            {
                item.Quantity = quantity;
            }
        }

        public void ToggleFavorite(string id)
        {
            if (Favorites.Contains(id))
                Favorites.Remove(id);
            else
                Favorites.Add(id);
        }

        public void SetViewMode(string mode)
        {
            ViewMode = mode;
        }
    }
}
