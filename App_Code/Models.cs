using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class Category
{
    public string CategoryCode { get; set; }
    public string CategoryName { get; set; }
}

public class Product
{
    public string ProductCode { get; set; }
    public string CategoryCode { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public static class DataHelper
{
    private static string GetConnectionString()
    {
        return ConfigurationManager.ConnectionStrings["DemoApp"].ConnectionString;
    }

    public static List<Category> GetCategories()
    {
        var categories = new List<Category>();
        using (var conn = new SqlConnection(GetConnectionString()))
        using (var cmd = new SqlCommand("SELECT CategoryCode, CategoryName FROM Categories ORDER BY CategoryCode", conn))
        {
            conn.Open();
            using (var rdr = cmd.ExecuteReader())
            {
                while (rdr.Read())
                {
                    categories.Add(new Category
                    {
                        CategoryCode = rdr.GetString(0),
                        CategoryName = rdr.GetString(1)
                    });
                }
            }
        }
        return categories;
    }

    public static List<Product> GetProducts()
    {
        var products = new List<Product>();
        using (var conn = new SqlConnection(GetConnectionString()))
        using (var cmd = new SqlCommand(@"SELECT ProductCode, CategoryCode, ProductName, Quantity, UnitPrice
                                          FROM Products
                                          ORDER BY ProductCode", conn))
        {
            conn.Open();
            using (var rdr = cmd.ExecuteReader())
            {
                while (rdr.Read())
                {
                    products.Add(new Product
                    {
                        ProductCode = rdr.GetString(0),
                        CategoryCode = rdr.GetString(1),
                        ProductName = rdr.GetString(2),
                        Quantity = rdr.GetInt32(3),
                        UnitPrice = rdr.GetDecimal(4)
                    });
                }
            }
        }
        return products;
    }

    public static void SaveCategories(List<Category> categories)
    {
        using (var conn = new SqlConnection(GetConnectionString()))
        {
            conn.Open();
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    // 1) Load existing categories
                    var existingCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    using (var getCmd = new SqlCommand("SELECT CategoryCode FROM Categories", conn, tx))
                    using (var rdr = getCmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            existingCodes.Add(rdr.GetString(0));
                        }
                    }

                    // 2) Upsert incoming categories
                    foreach (var c in categories)
                    {
                        if (existingCodes.Contains(c.CategoryCode))
                        {
                            var update = new SqlCommand("UPDATE Categories SET CategoryName = @name WHERE CategoryCode = @code", conn, tx);
                            update.Parameters.AddWithValue("@code", c.CategoryCode);
                            update.Parameters.AddWithValue("@name", c.CategoryName);
                            update.ExecuteNonQuery();
                        }
                        else
                        {
                            var insert = new SqlCommand("INSERT INTO Categories (CategoryCode, CategoryName) VALUES (@code, @name)", conn, tx);
                            insert.Parameters.AddWithValue("@code", c.CategoryCode);
                            insert.Parameters.AddWithValue("@name", c.CategoryName);
                            insert.ExecuteNonQuery();
                        }
                    }

                    // 3) Delete categories that are no longer present, but only if not referenced by Products
                    foreach (var existing in existingCodes)
                    {
                        bool stillPresent = categories.Exists(c => string.Equals(c.CategoryCode, existing, StringComparison.OrdinalIgnoreCase));
                        if (!stillPresent)
                        {
                            var delete = new SqlCommand(@"DELETE FROM Categories
                                                            WHERE CategoryCode = @code
                                                              AND NOT EXISTS (SELECT 1 FROM Products WHERE CategoryCode = @code)", conn, tx);
                            delete.Parameters.AddWithValue("@code", existing);
                            delete.ExecuteNonQuery();
                            // If referenced, the row remains; we silently keep it to avoid FK violations
                        }
                    }

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }

    public static void SaveProducts(List<Product> products)
    {
        using (var conn = new SqlConnection(GetConnectionString()))
        {
            conn.Open();
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    new SqlCommand("DELETE FROM Products", conn, tx).ExecuteNonQuery();
                    foreach (var p in products)
                    {
                        var cmd = new SqlCommand(@"INSERT INTO Products (ProductCode, CategoryCode, ProductName, Quantity, UnitPrice)
                                                     VALUES (@code, @cat, @name, @qty, @price)", conn, tx);
                        cmd.Parameters.AddWithValue("@code", p.ProductCode);
                        cmd.Parameters.AddWithValue("@cat", p.CategoryCode);
                        cmd.Parameters.AddWithValue("@name", p.ProductName);
                        cmd.Parameters.AddWithValue("@qty", p.Quantity);
                        cmd.Parameters.AddWithValue("@price", p.UnitPrice);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}


