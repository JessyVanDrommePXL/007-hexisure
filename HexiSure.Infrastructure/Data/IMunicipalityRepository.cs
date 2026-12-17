using HexiSure.Domain.Entities.Insurables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexiSure.Infrastructure.Data
{
    public interface IMunicipalityRepository
    {
        IEnumerable<Municipality> GetAll();
    }
}
