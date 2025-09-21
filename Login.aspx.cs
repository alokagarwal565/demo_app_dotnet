using System;
using System.Web.UI;
using System.Web.Security;

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Always show the login form; redirect happens only after successful login
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text.Trim();

        // Simple authentication (in real app, validate against database)
        if (ValidateUser(username, password))
        {
            Session["Username"] = username;
            Session["UserFullName"] = GetUserFullName(username);
            // Issue Forms Authentication cookie and redirect to ReturnUrl/Default
            FormsAuthentication.RedirectFromLoginPage(username, false);
            return;
        }
        else
        {
            lblError.Text = "Invalid username or password. Please try again.";
            pnlError.Visible = true;
        }
    }

    private bool ValidateUser(string username, string password)
    {
        // Simple validation for demo purposes
        // In a real application, this would validate against a database
        return (username == "admin" && password == "admin") || 
               (username == "user" && password == "user");
    }

    private string GetUserFullName(string username)
    {
        // Simple mapping for demo purposes
        switch (username.ToLower())
        {
            case "admin":
                return "Administrator";
            case "user":
                return "John Doe";
            default:
                return "User Full Name";
        }
    }
}
