using System;
using System.Web.UI;
using System.Collections.Generic;

public partial class Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Username"] == null)
        {
            Response.Redirect("Login.aspx");
        }

        LoadDashboardData();
    }

    private void LoadDashboardData()
    {
        // Get counts from session data (in real app, this would come from database)
        int categoryCount = GetCategoryCount();
        int productCount = GetProductCount();

        lblCategoryCount.Text = categoryCount.ToString();
        lblProductCount.Text = productCount.ToString();
    }

    private int GetCategoryCount()
    {
        // Now pulls from SQL via DataHelper
        List<Category> categories = DataHelper.GetCategories();
        return categories.Count;
    }

    private int GetProductCount()
    {
        // Now pulls from SQL via DataHelper
        List<Product> products = DataHelper.GetProducts();
        return products.Count;
    }
}
