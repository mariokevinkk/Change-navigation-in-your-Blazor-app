using MyBlazorHybridApp.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBlazorHybridApp.Shared.Data
{
    public class PizzaService
    {
        private readonly List<PizzaSpecial> specials = new()
        {
           new PizzaSpecial
    {
        Id = 1,
        Name = "Pepperoni",
        Description = "Classic pizza topped with pepperoni.",
        BasePrice = 9.99m,
        ImageUrl = "img/pizzas/pepperoni.jpg"
    },
    new PizzaSpecial
    {
        Id = 2,
        Name = "Bacon",
        Description = "Savory bacon layered on cheesy base.",
        BasePrice = 10.49m,
        ImageUrl = "img/pizzas/bacon.jpg"
    },
    new PizzaSpecial
    {
        Id = 3,
        Name = "British Style",
        Description = "Traditional British-style pizza with special toppings.",
        BasePrice = 11.49m,
        ImageUrl = "img/pizzas/brit.jpg"
    },
    new PizzaSpecial
    {
        Id = 4,
        Name = "Cheese Lovers",
        Description = "Loaded with mozzarella and cheddar cheese.",
        BasePrice = 8.99m,
        ImageUrl = "img/pizzas/cheese.jpg"
    },
    new PizzaSpecial
    {
        Id = 5,
        Name = "Margherita",
        Description = "Simple and fresh with tomato, mozzarella, and basil.",
        BasePrice = 7.99m,
        ImageUrl = "img/pizzas/margherita.jpg"
    },
    new PizzaSpecial
    {
        Id = 6,
        Name = "Meaty",
        Description = "Packed with pepperoni, sausage, ham, and beef.",
        BasePrice = 12.49m,
        ImageUrl = "img/pizzas/meaty.jpg"
    },
    new PizzaSpecial
    {
        Id = 7,
        Name = "Mushroom Delight",
        Description = "Topped with fresh mushrooms and herbs.",
        BasePrice = 9.49m,
        ImageUrl = "img/pizzas/mushroom.jpg"
    },
    new PizzaSpecial
    {
        Id = 8,
        Name = "Salad Pizza",
        Description = "Light and fresh with salad toppings.",
        BasePrice = 8.49m,
        ImageUrl = "img/pizzas/salad.jpg"
    }
        };

        // ✅ Async method yang dipanggil di Menu.razor
        public Task<List<PizzaSpecial>> GetSpecialsAsync()
        {
            return Task.FromResult(specials);
        }
    }
}
