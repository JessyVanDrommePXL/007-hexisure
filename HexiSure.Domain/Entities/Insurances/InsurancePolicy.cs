using HexiSure.Domain.Entities.Insurables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexiSure.Domain.Entities.Insurances
{
    public abstract class InsurancePolicy
    {
        private List<Coverage> _coverages;

        public double BasePremium { get; set; }
        public int ClientNumber { get; set; }
        public List<Coverage> Coverages
        {
            get { return _coverages; }
        }
        public long PolicyNumber { get; set; }

        public InsurancePolicy(int policyNumber, double basePremium)
        {
            PolicyNumber = policyNumber;
            BasePremium = basePremium;
            ClientNumber = 0;
            _coverages = new List<Coverage>();
        }

        public void AddCivilLiability()
        {
            AddCoverage(new Coverage(10, "Burgelijke aansprakelijkheid"));
        }

        public void AddLegalAid()
        {
            AddCoverage(new Coverage(20, "Rechtsbijstand"));
        }

        // VIRTUAL
        public virtual double CalculateTotalPremiumPerMonth()
        {
            double totalPremium = BasePremium;
            foreach(Coverage coverage in _coverages)
            {
                totalPremium += coverage.CostPerMonth;
            }
            return totalPremium;
        }

        public void AddCoverage(Coverage coverage)
        {
            foreach(Coverage existing in _coverages)
            {
                if (existing.Name == coverage.Name)
                {
                    return;
                }
            }
            _coverages.Add(coverage);
        }

        public void RemoveCoverage(Coverage coverage)
        {
            if (coverage is null)
            {
                return;
            }
            _coverages.Remove(coverage);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach(Coverage coverage in _coverages)
            {
                sb.Append(coverage.Name + " ");
            }
            return sb.ToString();
        }
    }
}
