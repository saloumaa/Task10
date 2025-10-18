using LinqTask10.Data;
using Microsoft.EntityFrameworkCore;
using System;
namespace LinqTask10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _db = new();

            //1-List all customers' first and last names along with their email addresses.
            var result = _db.Customers
               .Select(e => new
               {
                   e.FirstName,
                   e.LastName,
                   e.Email
               })
               .ToList();
            foreach (var c in result)
            {
                Console.WriteLine($"{c.FirstName} {c.LastName} - {c.Email}");
            }
            //2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).
            var orders = _db.Orders
                .Where(o => o.StaffId == 3)
                .ToList();
            foreach (var order in orders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Customer: {order.CustomerId}, Date: {order.OrderDate}, Staff: {order.StaffId}");
            }
            //3- Get all products that belong to a category named "Mountain Bikes".
            var products = _db.Products
            .Include(e => e.Category)
            .Where(e => e.Category.CategoryName == "Mountain Bikes")
            .ToList();
            foreach (var p in products)
            {
                Console.WriteLine($"{p.ProductName} - {p.Category.CategoryName}");
            }
            //4-Count the total number of orders per store.
            var result4 = _db.Orders
           .GroupBy(o => o.StoreId)
           .Select(g => new
           {
               StoreId = g.Key,
               TotalOrders = g.Count()
           })
          .ToList();
            foreach (var item in result4)
            {
                Console.WriteLine($"Store {item.StoreId}: {item.TotalOrders} orders");
            }
            //5- List all orders that have not been shipped yet (shipped_date is null).
            var notShippedOrders = _db.Orders
           .Where(o => o.ShippedDate == null)
           .ToList();
            foreach (var order in notShippedOrders)
            {
                Console.WriteLine($"Order ID: {order.OrderId} - Status: Not Shipped");
            }
            // 6- Display each customer’s full name and the number of orders they have placed
            var q6 = _db.Orders
                .Include(e => e.Customer)
                .GroupBy(e => new { e.Customer.FirstName, e.Customer.LastName })
                .Select(g => new
                {
                    FullName = g.Key.FirstName + " " + g.Key.LastName,
                    OrdersCount = g.Count()
                })
                .ToList();

            foreach (var c in q6)
            {
                Console.WriteLine($"{c.FullName} - {c.OrdersCount} orders");
            }

            // 7- List all products that have never been ordered (not found in order_items)
            var q7 = _db.Products
                .Include(e => e.OrderItems)
                .Where(e => !e.OrderItems.Any())
                .Select(e => new { e.ProductId, e.ProductName })
                .ToList();

            foreach (var p in q7)
            {
                Console.WriteLine($"{p.ProductId} - {p.ProductName}");
            }

            // 8- Display products that have a quantity of less than 5 in any store stock
            var q8 = _db.Stocks
                .Include(e => e.Product)
                .Where(e => e.Quantity < 5)
                .Select(e => new { e.ProductId, e.Product.ProductName, e.Quantity })
                .ToList();

            foreach (var s in q8)
            {
                Console.WriteLine($"{s.ProductId} - {s.ProductName} - Quantity: {s.Quantity}");
            }

            // 9- Retrieve the first product from the products table
            var q9 = _db.Products.FirstOrDefault();
            if (q9 != null)
            {
                Console.WriteLine($"First product: {q9.ProductName}");
            }
            else
            {
                Console.WriteLine("No products found.");
            }

            // 10- Retrieve all products from the products table with a certain model year
            int year = 2022;
            var q10 = _db.Products
                .Where(e => e.ModelYear == year)
                .Select(e => new { e.ProductId, e.ProductName, e.ModelYear })
                .ToList();

            foreach (var p in q10)
            {
                Console.WriteLine($"{p.ProductId} - {p.ProductName} - Year: {p.ModelYear}");
            }

            // 11- Display each product with the number of times it was ordered
            var q11 = _db.OrderItems
                .Include(e => e.Product)
                .GroupBy(e => new { e.ProductId, e.Product.ProductName })
                .Select(g => new
                {
                    g.Key.ProductName,
                    OrdersCount = g.Count()
                })
                .ToList();

            foreach (var p in q11)
            {
                Console.WriteLine($"{p.ProductName} - Ordered {p.OrdersCount} times");
            }

            // 12- Count the number of products in each category
            var q12 = _db.Products
                .Include(e => e.Category)
                .GroupBy(e => e.Category.CategoryName)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    ProductsCount = g.Count()
                })
                .ToList();

            foreach (var c in q12)
            {
                Console.WriteLine($"{c.CategoryName} - {c.ProductsCount} products");
            }

            // 13- Calculate the average list price of products
            var q13 = _db.Products.Average(e => e.ListPrice);
            Console.WriteLine($"Average List Price: {q13}");

            // 14- Retrieve a specific product from the products table by ID
            int productId = 2;
            var q14 = _db.Products.Find(productId);

            if (q14 != null)
            {
                Console.WriteLine($"Product found: {q14.ProductName}");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }

            // 15- List all products that were ordered with a quantity greater than 3 in any order
            var q15 = _db.OrderItems
                .Include(e => e.Product)
                .Where(e => e.Quantity > 3)
                .Select(e => e.Product.ProductName)
                .Distinct()
                .ToList();

            foreach (var p in q15)
            {
                Console.WriteLine($"Product ordered in quantity > 3: {p}");
            }

            // 16- Display each staff member’s name and how many orders they processed
            var q16 = _db.Orders
                .Include(o => o.Staff)
                .GroupBy(o => new { o.StaffId, o.Staff.FirstName, o.Staff.LastName })
                .Select(g => new
                {
                    g.Key.StaffId,
                    StaffName = g.Key.FirstName + " " + g.Key.LastName,
                    OrdersCount = g.Count()
                })
                .ToList();

            foreach (var s in q16)
            {
                Console.WriteLine($"{s.StaffName} - {s.OrdersCount} orders");
            }

            // 17- List active staff members only (active = true) along with their phone numbers
            var active = _db.Staffs.Where(e => e.Active == 1).Select(e => new
            {
                e.FirstName,
                e.Phone
            });
            foreach (var staff in active)
            {
                Console.WriteLine($"{staff.FirstName} - {staff.Phone}");
            }

            // 18- List all products with their brand name and category name
            var q18 = _db.Products
                .Include(e => e.Brand)
                .Include(e => e.Category)
                .Select(e => new
                {
                    e.ProductId,
                    e.ProductName,
                    BrandName = e.Brand.BrandName,
                    CategoryName = e.Category.CategoryName
                })
                .ToList();

            foreach (var p in q18)
            {
                Console.WriteLine($"{p.ProductId} - {p.ProductName} - {p.BrandName} - {p.CategoryName}");
            }

            // 19- Retrieve orders that are completed
            var q19 = _db.Orders
                .Where(e => e.OrderStatus == 1)
                .ToList();

            foreach (var o in q19)
            {
                Console.WriteLine($"Order ID: {o.OrderId} - Status: Completed");
            }

            // 20- List each product with the total quantity sold (sum of quantity from order_items)
            var q20 = _db.OrderItems
                .Include(e => e.Product)
                .GroupBy(e => new { e.ProductId, e.Product.ProductName })
                .Select(g => new
                {
                    g.Key.ProductId,
                    g.Key.ProductName,
                    TotalQuantitySold = g.Sum(x => x.Quantity)
                })
                .ToList();

            foreach (var p in q20)
            {
                Console.WriteLine($"{p.ProductId} - {p.ProductName} - Total Sold: {p.TotalQuantitySold}");
            }
        }
    }
}
