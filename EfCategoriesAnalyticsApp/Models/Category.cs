using System;
using System.Collections.Generic;

namespace EfCategoriesAnalyticsApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<Product> Products { get; set; } = new List<Product>();
    }
}