using HexiSure.Application.Abstractions;
using HexiSure.Domain.Entities.Insurables;
using HexiSure.Domain.Entities.Insurances;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexiSure.Application.Services
{
    public class InsuranceService 
    {
        private readonly IInsuranceRepository _insuranceRepository;
        private readonly IMunicipalityRepository _municipalityRepository;

        public InsuranceService(IInsuranceRepository insuranceRepository, IMunicipalityRepository municipalityRepository)
        {
            _insuranceRepository = insuranceRepository;
            _municipalityRepository = municipalityRepository;
        }

        public void Add(InsurancePolicy insurance)
        {
            _insuranceRepository.Add(insurance);
        }

        public IEnumerable<InsurancePolicy> GetAll()
        {
            return _insuranceRepository.GetAll();
        }

        IEnumerable<Municipality> IMunicipalityRepository.GetAll()
        {
            return _municipalityRepository.GetAll();
        }
    }
}
