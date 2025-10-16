using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderDiscount
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Order Total : ");
            double orderTotal = Convert.ToDouble(Console.ReadLine());
            double finalPrice = ApplyDiscount(orderTotal);

            Console.WriteLine($"Final Price after discount : {finalPrice}");


        }
        static double ApplyDiscount(double orderTotal)
        {
            double discount = 0;

            if(orderTotal >10000)
            {
                discount = 0.20;
            }
            else if(orderTotal>5000)
            {
                discount = 0.10;
            }

            double finalPrice = orderTotal - (orderTotal * discount);
            return finalPrice;
        }
    }
}
