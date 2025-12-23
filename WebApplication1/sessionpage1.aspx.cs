using System;
using System.Web.UI;

namespace session
{
    public partial class SessionPage1 : Page
    {
        protected void btnNext_Click(object sender, EventArgs e)
        {
            Session["Name"] = txtName.Text;
            Session["Age"] = txtAge.Text;
            Response.Redirect("SessionPage2.aspx");
        }
    }
}
