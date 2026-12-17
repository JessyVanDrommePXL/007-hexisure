using HexiSure.Domain.Entities.Insurables;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexiSure.Infrastructure.Data
{
    public class MunicipalityRepository : IMunicipalityRepository
    {
        private readonly string _filePath = "files/postal-codes-belgium.csv";
        public MunicipalityRepository(string filePath)
        {
            _filePath = filePath;
        }

        public IEnumerable<Municipality> GetAll()
        {
            List<Municipality> municipalities = new List<Municipality>();

            using (StreamReader reader = new StreamReader(_filePath))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] values = line.Split(',');

                    int postcode = int.Parse(values[0]);
                    Municipality municipality;

                    if (!string.IsNullOrWhiteSpace(values[2])) 
                        municipality = new Municipality(postcode, values[2]); // NL
                    else if (!string.IsNullOrWhiteSpace(values[3])) 
                        municipality = new Municipality(postcode, values[3]); // FR
                    else 
                        municipality = new Municipality(postcode, values[1]); // DE

                    municipalities.Add(municipality);
                }
            }
            return municipalities;
        }
    }
}
