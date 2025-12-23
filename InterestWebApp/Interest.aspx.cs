using System;

namespace InterestWebApp
{
    public partial class Interest : System.Web.UI.Page
    {
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double p = double.Parse(txtPrincipal.Text);
                double r = double.Parse(txtRate.Text);
                double t = double.Parse(txtTime.Text);

                double si = (p * r * t) / 100;
                double ci = p * Math.Pow((1 + r / 100), t) - p;

                lblSimpleInterest.Text = "Simple Interest: " + si.ToString("F2");
                lblCompoundInterest.Text = "Compound Interest: " + ci.ToString("F2");
            }
            catch
            {
                lblSimpleInterest.Text = "Invalid Input!";
                lblCompoundInterest.Text = "";
            }
        }
    }
}
