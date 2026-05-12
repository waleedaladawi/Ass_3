using System;
using System.Collections.Generic;
using System.Text;

namespace ex2_._7
{
    internal class Bike : Delevary
    {
        public Bike(double dis) : base(dis)
        {
        }
        public override void calcTime()
        {
            Console.WriteLine($"the backege will arrive in {distance / 25}");
        }
    }
}
