using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWPFitnessTracker
{
    public class BoxingClass:FitnessClass
    {
        float BoxingCal;

        public BoxingClass() { } //constructor function

        public float CalculateBoxing(float w, float h, float met)
        {
            Metric1 = w;
            Metric2 = h;
            Metric3 = met;
            BoxingCal = Metric1 * Metric2 * Metric3;
            return BoxingCal;
        }
    }
}
