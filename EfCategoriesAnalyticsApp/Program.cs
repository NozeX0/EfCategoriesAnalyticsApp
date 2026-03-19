using System;
using System.Linq;
using EfCategoriesAnalyticsApp.Data;
using EfCategoriesAnalyticsApp.Models;

namespace EfCategoriesAnalyticsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            using var db = new AppDbContext();

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Додати категорію");
                Console.WriteLine("2. Додати продукт");
                Console.WriteLine("3. Видалити продукт");
                Console.WriteLine("4. Вивести кількість товарів у категорії");
                Console.WriteLine("5. Товар з найменшою ціною у категорії");
                Console.WriteLine("6. Середня ціна товарів у категорії");
                Console.WriteLine("0. Вихід");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Назва категорії: ");
                        var name = Console.ReadLine();
                        Console.Write("Опис категорії: ");
                        var desc = Console.ReadLine();
                        db.Categories.Add(new Category { Name = name, Description = desc });
                        db.SaveChanges();
                        Console.WriteLine("Категорію додано!");
                        break;

                    case "2":
                        var categories = db.Categories.ToList();
                        if (!categories.Any()) { Console.WriteLine("Спершу додайте категорію!"); break; }

                        Console.WriteLine("Виберіть категорію за ID:");
                        foreach (var c in categories) Console.WriteLine($"{c.Id}: {c.Name}");

                        int catId;
                        while (!int.TryParse(Console.ReadLine(), out catId) || !categories.Any(c => c.Id == catId))
                            Console.Write("Введіть правильний ID: ");

                        Console.Write("Назва продукту: ");
                        var prodName = Console.ReadLine();
                        Console.Write("Опис продукту: ");
                        var prodDesc = Console.ReadLine();
                        Console.Write("Ціна продукту: ");
                        decimal prodPrice;
                        while (!decimal.TryParse(Console.ReadLine(), out prodPrice))
                            Console.Write("Введіть число: ");

                        db.Products.Add(new Product
                        {
                            Name = prodName,
                            Description = prodDesc,
                            Price = prodPrice,
                            CategoryId = catId
                        });
                        db.SaveChanges();
                        Console.WriteLine("Продукт додано!");
                        break;

                    case "3":
                        Console.Write("ID продукту для видалення: ");
                        if (int.TryParse(Console.ReadLine(), out int delId))
                        {
                            var prod = db.Products.Find(delId);
                            if (prod != null)
                            {
                                prod.IsDeleted = true;
                                db.SaveChanges();
                                Console.WriteLine("Продукт видалено (soft delete)!");
                            }
                            else Console.WriteLine("Продукт не знайдено!");
                        }
                        break;

                    case "4":
                        var catsCount = db.Categories.ToList();
                        foreach (var c in catsCount)
                        {
                            var count = db.Products.Count(p => p.CategoryId == c.Id && !p.IsDeleted);
                            Console.WriteLine($"{c.Name}: {count} товарів");
                        }
                        break;

                    case "5":
                        var catsMin = db.Categories.ToList();
                        foreach (var c in catsMin)
                        {
                            var minProd = db.Products
                                .Where(p => p.CategoryId == c.Id && !p.IsDeleted)
                                .OrderBy(p => p.Price)
                                .FirstOrDefault();
                            if (minProd != null)
                                Console.WriteLine($"{c.Name}: {minProd.Name} - {minProd.Price} грн");
                            else
                                Console.WriteLine($"{c.Name}: немає товарів");
                        }
                        break;

                    case "6":
                        var catsAvg = db.Categories.ToList();
                        foreach (var c in catsAvg)
                        {
                            var prods = db.Products.Where(p => p.CategoryId == c.Id && !p.IsDeleted).ToList();
                            if (prods.Any())
                            {
                                var avg = prods.Average(p => p.Price);
                                Console.WriteLine($"{c.Name}: середня ціна {avg:F2} грн");
                            }
                            else
                                Console.WriteLine($"{c.Name}: немає товарів");
                        }
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний пункт меню!");
                        break;
                }
            }
        }
    }
}