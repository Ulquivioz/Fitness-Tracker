using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWPFitnessTracker
{
    public class WalkingClass:FitnessClass
    {
        float Walkingcal;
        public WalkingClass() { } //constructor function
        public float CalculateWalking(float w, float t, float met) 
        {
            Metric1 = w;
            Metric2 = t;
            Metric3 = met;

            Walkingcal = Metric1 * Metric2 * Metric3; 

            return Walkingcal;

        }
    }
}
