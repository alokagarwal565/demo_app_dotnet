using System;
using System.Web;
using System.Web.UI;

public partial class Site : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Username"] != null)
        {
            lblWelcome.Text = "Welcome: " + Session["Username"].ToString();
        }
        else
        {
            Response.Redirect("Login.aspx");
        }
    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Response.Redirect("Login.aspx");
    }
}
