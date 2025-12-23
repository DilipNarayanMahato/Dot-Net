using System;

namespace WebApplication
{
    public partial class LabelButtonDemo : System.Web.UI.Page
    {
        protected void btnChangeText_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "The text has been changed!";
        }
    }
}