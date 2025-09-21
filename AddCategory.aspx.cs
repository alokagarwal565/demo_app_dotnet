using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

public partial class AddCategory : System.Web.UI.Page
{
    private bool IsEditMode
    {
        get { return (bool?)ViewState["IsEditMode"] ?? false; }
        set { ViewState["IsEditMode"] = value; }
    }

    private string EditCategoryCode
    {
        get { return (string)(ViewState["EditCategoryCode"] ?? ""); }
        set { ViewState["EditCategoryCode"] = value; }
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
            EditCategoryCode = Request.QueryString["code"];
            IsEditMode = true;
        }

        if (!IsPostBack)
        {
            if (IsEditMode)
            {
                LoadCategoryForEdit();
            }
        }
    }

    private void LoadCategoryForEdit()
    {
        var categories = DataHelper.GetCategories();
        var category = categories.FirstOrDefault(c => c.CategoryCode == EditCategoryCode);
        
        if (category != null)
        {
            txtCategoryCode.Text = category.CategoryCode;
            txtCategoryName.Text = category.CategoryName;
            txtCategoryCode.Enabled = false; // Don't allow editing of category code
            Page.Title = "Edit Product Category";
        }
        else
        {
            ShowMessage("Category not found.", "error");
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            try
            {
                string categoryCode = txtCategoryCode.Text.Trim();
                string categoryName = txtCategoryName.Text.Trim();

                var categories = DataHelper.GetCategories();

                if (IsEditMode)
                {
                    // Update existing category
                    var category = categories.FirstOrDefault(c => c.CategoryCode == EditCategoryCode);
                    if (category != null)
                    {
                        category.CategoryName = categoryName;
                        DataHelper.SaveCategories(categories);
                        ShowMessage("Category updated successfully.", "success");
                    }
                }
                else
                {
                    // Add new category
                    if (categories.Any(c => c.CategoryCode == categoryCode))
                    {
                        ShowMessage("Category Code already exists. Please choose a different code.", "error");
                        return;
                    }

                    var newCategory = new Category
                    {
                        CategoryCode = categoryCode,
                        CategoryName = categoryName
                    };

                    categories.Add(newCategory);
                    DataHelper.SaveCategories(categories);
                    ShowMessage("Category added successfully.", "success");
                }

                // Clear form after successful save
                if (!IsEditMode)
                {
                    txtCategoryCode.Text = "";
                    txtCategoryName.Text = "";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving category: " + ex.Message, "error");
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("Categories.aspx");
    }

    private void ShowMessage(string message, string type)
    {
        lblMessage.Text = message;
        pnlMessage.CssClass = type == "error" ? "error-message" : "success-message";
        pnlMessage.Visible = true;
    }
}
