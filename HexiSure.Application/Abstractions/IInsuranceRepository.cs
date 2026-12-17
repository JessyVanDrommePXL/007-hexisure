using HexiSure.Domain.Entities.Insurances;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexiSure.Application.Abstractions
{
    public interface IInsuranceRepository
    {
        IEnumerable<InsurancePolicy> GetAll();
        void Add(InsurancePolicy insurance);
    }
}
