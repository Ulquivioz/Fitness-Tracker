using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWPFitnessTracker
{
    public class CyclingClass:FitnessClass
    {
        float CyclingCal;

        public CyclingClass() { } //constructor function

        public float CalculateCycling (float w, float h, float met)
        {
            Metric1 = w;
            Metric2 = h;
            Metric3 = met;
            CyclingCal = Metric1 * Metric2 * Metric3;
            return CyclingCal;
        }
    }
}
