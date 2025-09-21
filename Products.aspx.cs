using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Products : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Username"] == null)
        {
            Response.Redirect("Login.aspx");
        }

        if (!IsPostBack)
        {
            LoadProducts();
        }
    }

    private void LoadProducts()
    {
        var products = DataHelper.GetProducts();
        gvProducts.DataSource = products;
        gvProducts.DataBind();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        Response.Redirect("AddProduct.aspx");
    }

    protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string productCode = e.CommandArgument.ToString();

        if (e.CommandName == "EditProduct")
        {
            Response.Redirect("AddProduct.aspx?code=" + productCode);
        }
        else if (e.CommandName == "DeleteProduct")
        {
            DeleteProduct(productCode);
        }
    }

    protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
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

    private void DeleteProduct(string productCode)
    {
        try
        {
            var products = DataHelper.GetProducts();
            var productToDelete = products.FirstOrDefault(p => p.ProductCode == productCode);
            
            if (productToDelete != null)
            {
                products.Remove(productToDelete);
                DataHelper.SaveProducts(products);
                LoadProducts();
                ShowMessage("Product deleted successfully.", "success");
            }
        }
        catch (Exception ex)
        {
            ShowMessage("Error deleting product: " + ex.Message, "error");
        }
    }

    private void ShowMessage(string message, string type)
    {
        lblMessage.Text = message;
        pnlMessage.CssClass = type == "error" ? "error-message" : "success-message";
        pnlMessage.Visible = true;
    }
}
