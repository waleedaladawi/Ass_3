using System;
using System.Collections.Generic;
using System.Text;

namespace ex2_._7
{
    internal class Car : Delevary
    {
        public Car(double dis) : base(dis)
        {
        }

        public override void calcTime()
        {
            Console.WriteLine($"the backege will arrive in {distance / 80}");
        }
    }
}
