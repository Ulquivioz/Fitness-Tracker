using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWPFitnessTracker
{
    public class FitnessClass
    {
        float metric1;
        float metric2;
        float metric3;
        float totalCal;
        DatabaseClass databaseClass;

        public float Metric1
        { 
            get { return metric1; } 
            set { metric1 = value; } 
        }
        public float Metric2
        {
            get { return metric2; }
            set { metric2 = value; }
        }
        public float Metric3
        {
            get { return metric3; }
            set { metric3 = value; }
        }
        public float TotalCal(int uid)
        {
            databaseClass = new DatabaseClass();
            float totalCal = databaseClass.getTotalCal(uid);
            return totalCal;
        }
    }
}
