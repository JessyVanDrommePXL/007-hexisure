using HexiSure.Domain.Entities.Insurables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexiSure.Domain.Entities.Insurances
{
    public class Coverage
    {
        private readonly double _baseCostPerMonth;

        public double CostPerMonth { get; }
        public IInsurable InsuredObject { get; set; }
        public string Name { get; set; }

        public Coverage(double baseCostPerMonth, string name)
        {
            _baseCostPerMonth = baseCostPerMonth;
            Name = name;
        }

        public Coverage(double baseCostPerMonth, string name, IInsurable insuredObject)
        {
            _baseCostPerMonth = baseCostPerMonth;
            Name = name;
            InsuredObject = insuredObject;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
