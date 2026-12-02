using LINQ.DataSources;
using LINQ.Models;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = Source.ProductList;
            var customers = Source.CustomerList;

            // 1. Seafood products: name and price
            Console.WriteLine("1. Seafood products");
            var seafood = products.Where(p => p.Category == "Seafood");
            foreach (var p in seafood)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:F2}");

            // 2. Only the product names
            Console.WriteLine("\n2. Product names");
            var names = products.Select(p => p.ProductName);
            foreach (var name in names)
                Console.WriteLine(name);

            // 3. Sort by UnitPrice ascending
            Console.WriteLine("\n3. Products sorted by UnitPrice (ascending)");
            var byPrice = products.OrderBy(p => p.UnitPrice);
            foreach (var p in byPrice)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:F2}");

            // 4. UnitPrice between 10 and 30
            Console.WriteLine("\n4. Products with UnitPrice between 10 and 30");
            var between = products.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            foreach (var p in between)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice:F2}");

            // 5. In stock and in the Condiments category
            Console.WriteLine("\n5. In-stock condiments");
            var condiments = products.Where(p => p.UnitsInStock > 0 && p.Category == "Spices & Condiments");
            foreach (var p in condiments)
                Console.WriteLine($"{p.ProductName} - stock {p.UnitsInStock}");

            // 6. Anonymous type with StockStatus
            Console.WriteLine("\n6. Name, Price and StockStatus");
            var status = products.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });
            foreach (var item in status)
                Console.WriteLine($"{item.Name} | {item.Price:F2} | {item.StockStatus}");

            // 7. Name with its 1-based position
            Console.WriteLine("\n7. Name with position");
            var indexed = products.Select((p, i) => $"{i + 1}. {p.ProductName}");
            foreach (var line in indexed)
                Console.WriteLine(line);

            // 8. Category ascending, then UnitPrice descending
            Console.WriteLine("\n8. Sorted by Category, then UnitPrice descending");
            var sorted = products.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            foreach (var p in sorted)
                Console.WriteLine($"{p.Category} | {p.ProductName} | {p.UnitPrice:F2}");

            // 9. Beverages sorted by UnitsInStock descending
            Console.WriteLine("\n9. Beverages sorted by UnitsInStock (descending)");
            var beverages = products.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);
            foreach (var p in beverages)
                Console.WriteLine($"{p.ProductName} - stock {p.UnitsInStock}");

            // 10. Query syntax with a compound from clause: orders placed in 1997 or later
            Console.WriteLine("\n10. Orders placed in 1997 or later (query syntax)");
            var orders = from c in customers
                         from o in c.Orders
                         where o.OrderDate.Year >= 1997
                         select new { c.CustomerID, o.OrderDate };
            foreach (var o in orders.Take(20))
                Console.WriteLine($"{o.CustomerID} - {o.OrderDate:d}");
            Console.WriteLine($"... total: {orders.Count()} orders");

            // 11. Position number next to ProductName
            Console.WriteLine("\n11. Position number alongside ProductName");
            var positions = products.Select((p, i) => new { Position = i + 1, p.ProductName });
            foreach (var item in positions)
                Console.WriteLine($"{item.Position} - {item.ProductName}");

            // 12. Sort by word length, then case-insensitively
            Console.WriteLine("\n12. Words sorted by length, then case-insensitive");
            string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var words = arr.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var w in words)
                Console.WriteLine(w);

            // 13. Digit names whose second letter is 'i', in reverse order of the original array
            Console.WriteLine("\n13. Digit names with 'i' as second letter (reversed)");
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result = digits.Where(d => d[1] == 'i').Reverse();
            foreach (var d in result)
                Console.WriteLine(d);
        }
    }
}
