using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWPFitnessTracker
{
    public class JumpRopeClass:FitnessClass
    {
        float JumpRopecal;
        public JumpRopeClass() { } //constructor function
        public float CalculateJumpRope(float w, float t, float met)
        {
            Metric1 = w;
            Metric2 = t;
            Metric3 = met;

            JumpRopecal = Metric1 * Metric2 * Metric3;

            return JumpRopecal;

        }
    }
}
