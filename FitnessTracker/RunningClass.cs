using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWPFitnessTracker
{
    public class RunningClass:FitnessClass
    {
        float Runningcal;
        public RunningClass() { } //constructor function
        public float CalculateRunning(float w, float t, float met)
        {
            Metric1 = w;
            Metric2 = t;
            Metric3 = met;

            Runningcal = Metric1 * Metric2 * Metric3;

            return Runningcal;

        }
    }
}
