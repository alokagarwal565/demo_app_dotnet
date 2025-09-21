using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Categories : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Username"] == null)
        {
            Response.Redirect("Login.aspx");
        }

        if (!IsPostBack)
        {
            LoadCategories();
        }
    }

    private void LoadCategories()
    {
        var categories = DataHelper.GetCategories();
        gvCategories.DataSource = categories;
        gvCategories.DataBind();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        Response.Redirect("AddCategory.aspx");
    }

    protected void gvCategories_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string categoryCode = e.CommandArgument.ToString();

        if (e.CommandName == "EditCategory")
        {
            Response.Redirect("AddCategory.aspx?code=" + categoryCode);
        }
        else if (e.CommandName == "DeleteCategory")
        {
            DeleteCategory(categoryCode);
        }
    }

    protected void gvCategories_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // Style the edit and delete links
            LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
            LinkButton lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");

            if (lnkEdit != null)
            {
                lnkEdit.CssClass = "btn-link";
            }
            if (lnkDelete != null)
            {
                lnkDelete.CssClass = "btn-link";
                lnkDelete.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    private void DeleteCategory(string categoryCode)
    {
        try
        {
            var categories = DataHelper.GetCategories();
            var categoryToDelete = categories.FirstOrDefault(c => c.CategoryCode == categoryCode);
            
            if (categoryToDelete != null)
            {
                // Check if category is used by any products
                var products = DataHelper.GetProducts();
                if (products.Any(p => p.CategoryCode == categoryCode))
                {
                    ShowMessage("Cannot delete category. It is being used by one or more products.", "error");
                    return;
                }

                categories.Remove(categoryToDelete);
                DataHelper.SaveCategories(categories);
                LoadCategories();
                ShowMessage("Category deleted successfully.", "success");
            }
        }
        catch (Exception ex)
        {
            ShowMessage("Error deleting category: " + ex.Message, "error");
        }
    }

    private void ShowMessage(string message, string type)
    {
        lblMessage.Text = message;
        pnlMessage.CssClass = type == "error" ? "error-message" : "success-message";
        pnlMessage.Visible = true;
    }
}
