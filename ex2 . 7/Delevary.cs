using System;
using System.Collections.Generic;
using System.Text;

namespace ex2_._7
{
    internal abstract class Delevary : IDelevary
    {
        public Delevary(double dis)
        {
            distance = dis;
        }
        private double _distance {  get; set; }
        public double distance {
            get
            {
                return _distance;
            }
            set
            {
                if(value < 1)
                {
                    throw new Exception("invaled distance");
                }
                else
                {
                    _distance = value;
                }
            }
        }
        public abstract void calcTime();
    }
}
