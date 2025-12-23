namespace WebApplication2.Models
{
    public class InterestCalculator
    {
        public decimal Principal { get; set; }
        public decimal Rate { get; set; }
        public int Time { get; set; }
        public decimal Interest { get; set; }
        public decimal TotalAmount { get; set; }

        public void Calculate()
        {
            Interest = (Principal * Rate * Time) / 100;
            
        }
    }
}
