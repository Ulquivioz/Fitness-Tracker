using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWPFitnessTracker
{
    public class SwimmingClass:FitnessClass
    {
        float SwimmingCal;

        public SwimmingClass() { }

        public float CalculateSwimming(float w, float h, float met)
        {
            Metric1 = w;
            Metric2 = h;
            Metric3 = met;
            SwimmingCal = Metric1 * Metric2 * Metric3;
            return SwimmingCal;
        }
    }
}
