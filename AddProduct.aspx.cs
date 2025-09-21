using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AddProduct : System.Web.UI.Page
{
    private bool IsEditMode
    {
        get { return (bool?)ViewState["IsEditMode"] ?? false; }
        set { ViewState["IsEditMode"] = value; }
    }

    private string EditProductCode
    {
        get { return (string)(ViewState["EditProductCode"] ?? ""); }
        set { ViewState["EditProductCode"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Username"] == null)
        {
            Response.Redirect("Login.aspx");
        }

        // Persist edit intent across postbacks
        if (Request.QueryString["code"] != null)
        {
            EditProductCode = Request.QueryString["code"];
            IsEditMode = true;
        }

        if (!IsPostBack)
        {
            LoadCategories();
            if (IsEditMode)
            {
                LoadProductForEdit();
            }
        }
    }

    private void LoadCategories()
    {
        var categories = DataHelper.GetCategories();
        ddlCategory.DataSource = categories;
        ddlCategory.DataTextField = "CategoryName";
        ddlCategory.DataValueField = "CategoryCode";
        ddlCategory.DataBind();
        ddlCategory.Items.Insert(0, new ListItem("-- Select Category --", ""));
    }

    private void LoadProductForEdit()
    {
        var products = DataHelper.GetProducts();
        var product = products.FirstOrDefault(p => p.ProductCode == EditProductCode);
        
        if (product != null)
        {
            txtProductCode.Text = product.ProductCode;
            txtProductName.Text = product.ProductName;
            txtQuantity.Text = product.Quantity.ToString();
            txtUnitPrice.Text = product.UnitPrice.ToString("F2");
            ddlCategory.SelectedValue = product.CategoryCode;
            txtProductCode.Enabled = false; // Don't allow editing of product code
            Page.Title = "Edit Product";
        }
        else
        {
            ShowMessage("Product not found.", "error");
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            try
            {
                string productCode = txtProductCode.Text.Trim();
                string categoryCode = ddlCategory.SelectedValue;
                string productName = txtProductName.Text.Trim();
                int quantity = int.Parse(txtQuantity.Text);
                decimal unitPrice = decimal.Parse(txtUnitPrice.Text);

                var products = DataHelper.GetProducts();

                if (IsEditMode)
                {
                    // Update existing product
                    var product = products.FirstOrDefault(p => p.ProductCode == EditProductCode);
                    if (product != null)
                    {
                        product.CategoryCode = categoryCode;
                        product.ProductName = productName;
                        product.Quantity = quantity;
                        product.UnitPrice = unitPrice;
                        DataHelper.SaveProducts(products);
                        ShowMessage("Product updated successfully.", "success");
                    }
                }
                else
                {
                    // Add new product
                    if (products.Any(p => p.ProductCode == productCode))
                    {
                        ShowMessage("Product Code already exists. Please choose a different code.", "error");
                        return;
                    }

                    var newProduct = new Product
                    {
                        ProductCode = productCode,
                        CategoryCode = categoryCode,
                        ProductName = productName,
                        Quantity = quantity,
                        UnitPrice = unitPrice
                    };

                    products.Add(newProduct);
                    DataHelper.SaveProducts(products);
                    ShowMessage("Product added successfully.", "success");
                }

                // Clear form after successful save
                if (!IsEditMode)
                {
                    txtProductCode.Text = "";
                    txtProductName.Text = "";
                    txtQuantity.Text = "";
                    txtUnitPrice.Text = "";
                    ddlCategory.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving product: " + ex.Message, "error");
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("Products.aspx");
    }

    private void ShowMessage(string message, string type)
    {
        lblMessage.Text = message;
        pnlMessage.CssClass = type == "error" ? "error-message" : "success-message";
        pnlMessage.Visible = true;
    }
}
