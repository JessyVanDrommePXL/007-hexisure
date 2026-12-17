using HexiSure.Domain.Entities.Insurables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexiSure.Domain.Entities.Insurances
{
    public class HomeInsurance : InsurancePolicy
    {
        public Residence Residence { get; set; }

        public HomeInsurance(int policyNumber, double basePremium, Residence residence) 
            : base(policyNumber, basePremium)
        {
            Residence = residence;
        }

        public void AddHomeFireInsurance()
        {
            AddCoverage(new Coverage(100, "Brandverzekering", Residence));
        }

        public void AddTheftInsurance10K()
        {
            AddCoverage(new Coverage(40, "Diefstalverzekering"));
        }

        public void AddTheftInsurance30K()
        {
            AddCoverage(new Coverage(80, "Diefstalverzekering"));
        }

        public double CalculateTotalPremiumPerMonth()
        {
            double totalPremium = BasePremium * Residence.CalculateCoverageModifier();
            foreach(Coverage coverage in Coverages)
            {
                totalPremium += coverage.CostPerMonth;
            }
            return totalPremium;
        }

        public override string ToString()
        {
            return "Home Insurance: " + base.ToString();
        }
    }
}
