using System;

public partial class FormValidation : System.Web.UI.Page
{
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
            lblOutput.Text = $"Name: {txtName.Text}, Email: {txtEmail.Text}";
    }
}
