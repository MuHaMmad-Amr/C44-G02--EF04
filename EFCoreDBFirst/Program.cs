using EFCoreDBFirst.Contexts;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDBFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  Scaffold-DbContext
            // -Conncection "Server=LENOVO;database=Northwind;Trusted_Connection=True;trustServerCertificate=True"
            // -provider "Microsoft.EntityFrameworkCore.SqlServer"
            // -Context "myDbContext" - ContextDir "Contexts" -OutputDir "Models" -tables "Products" , "Categories" , "Orders"
            // ,"Sales Totals by Amount"

            // disadvantages => context created and if update on it => it create all without tracking

            // GUI=> Extention

            NorthwindContext context = new NorthwindContext();
            //var categories = context.Categories.ToList();
            //foreach (var category in categories)
            //{
            //    Console.WriteLine($"{category.CategoryID} - {category.CategoryName}");
            //}


            // ------------DQL--------------

            #region FromSqLRow
            //var products = context.Products.FromSqlRaw("SELECT * FROM Products Where CategoryId = 1");
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductID} - {product.ProductName}");
            //}
            #endregion

            #region Interoplated $
            //int categoryId = 1;
            //var products = context.Products.FromSqlInterpolated($"SELECT * FROM Products Where CategoryId = {categoryId}");
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductID} - {product.ProductName}");
            //}
            #endregion

            // ------------DML--------------
            #region ExcuteSqlRaw
            //var res = context.Database.ExecuteSqlRaw("UPDATE Products SET UnitPrice = UnitPrice + 1 WHERE CategoryId = 1");
            //Console.WriteLine(res);
            #endregion

            #region ExcuteSqlInterpolated
            //int categoryId = 1;
            //var res = context.Database.ExecuteSqlInterpolated($"UPDATE Products SET UnitPrice = UnitPrice + 1 WHERE CategoryId = {categoryId}");
            //Console.WriteLine(res);
            #endregion

            // how create view in ef core
            // 1- create view in database
            // 2- Make an Empty Migration
            // 3- In the Up method write the create view script
            // 4- In the Down method write the drop view script
            // 5- Update database
            // 6- create a class for the view
            // 7- create a DbSet in the context for the view
            // 8- create pk for the view using fluent api in the context => modelBuilder.Entity<viewname>().toView("viewname").HasKey(v => new { v.col1, v.col2 });
            // 9- create pk for the view using fluent api in the context => modelBuilder.Entity<viewname>().toView("viewname").HasNoKey();
            // 10- use the view like a table but you cant do DML operations

        }
    }
}
