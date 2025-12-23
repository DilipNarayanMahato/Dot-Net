using System;

namespace Session
{
    public partial class SessionPage2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string name = Session["Name"]?.ToString();
            string age = Session["Age"]?.ToString();
            lblSessionData.Text = $"Name: {name}, Age: {age}";
        }
    }
}
