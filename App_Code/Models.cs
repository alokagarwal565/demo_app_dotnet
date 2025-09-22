using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.Linq;
using System.Data.Linq.Mapping;

[Table(Name = "Categories")]
public class Category
{
    [Column(IsPrimaryKey = true, Name = "CategoryCode")] 
    public string CategoryCode { get; set; }
    [Column(Name = "CategoryName")] 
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
    private sealed class DemoAppDataContext : DataContext
    {
        public DemoAppDataContext(IDbConnection connection) : base(connection) { }
        public Table<Category> Categories { get { return GetTable<Category>(); } }
    }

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
                            // Add Category via LINQ to SQL within the same transaction
                            using (var ctx = new DemoAppDataContext(conn))
                            {
                                ctx.Transaction = tx;
                                ctx.Categories.InsertOnSubmit(new Category
                                {
                                    CategoryCode = c.CategoryCode,
                                    CategoryName = c.CategoryName
                                });
                                ctx.SubmitChanges();
                            }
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
                        using (var cmd = new SqlCommand("usp_AddProduct", conn, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add(new SqlParameter("@ProductCode", SqlDbType.NVarChar, 50) { Value = p.ProductCode });
                            cmd.Parameters.Add(new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 50) { Value = p.CategoryCode });
                            cmd.Parameters.Add(new SqlParameter("@ProductName", SqlDbType.NVarChar, 200) { Value = p.ProductName });
                            cmd.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Int) { Value = p.Quantity });
                            cmd.Parameters.Add(new SqlParameter("@UnitPrice", SqlDbType.Money) { Value = p.UnitPrice });
                            cmd.ExecuteNonQuery();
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
}


