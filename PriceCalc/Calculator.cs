using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriceCalc
{
    internal class Calculator
    {
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        public decimal Quantity { get; set; }

        public decimal PrisBeregn(Student student, decimal pris, decimal mængde)
        {
            Subtotal = mængde * pris;
            Total = Subtotal - (Subtotal * 0.05m);
            Console.WriteLine(Total);
            if (Subtotal >= 5000)
            {
                Total -= Total-(Total * 0.90m);
                Console.WriteLine(Total);
            }
            else if (Subtotal >= 1000)
            {
                Total -= Total-(Total * 0.95m);
                Console.WriteLine(Total);
            }
                return Math.Round(Total, 2, MidpointRounding.AwayFromZero);
        }

        //Alt over eller ligmed 5000 = 10% rabat
        // Alt over eller ligmed 1000 = 5% rabat
    }
}
