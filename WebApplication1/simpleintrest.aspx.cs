using System;

namespace InterestWebApp
{
    public partial class Default : System.Web.UI.Page
    {
        protected void BtnCalculate1_Click(object sender, EventArgs e)
        {
            try
            {
                double p = double.Parse(txtPrincipal.Text);
                double r = double.Parse(txtRate.Text);
                double t = double.Parse(txtTime.Text);

                double si = (p * r * t) / 100;
                double ci = p * Math.Pow(1 + r / 100, t) - p;

                lblSimpleInterest.Text = $"Simple Interest: {si:F2}";
                lblCompoundInterest.Text = $"Compound Interest: {ci:F2}";
            }
            catch
            {
                lblSimpleInterest.Text = "Invalid input!";
                lblCompoundInterest.Text = "";
            }
        }
    }
}
