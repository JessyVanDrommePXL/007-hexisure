using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexiSure.Domain.Entities.Insurables
{
    public class Residence : IInsurable
    {
        // TODO: Zorg er voor dat de setter van Type enkel de bovenstaande waardes toelaat.
        private readonly string[] PossibleTypes = ["Open", "Half open", "Gesloten", "Appartement"];

        public string Address { get; set; }
        // TODO: Address (Deze eigenschap bevat de straatnaam, huisnummer en busnummer)
        public DateTime DateBuilt { get; set; }
        public double LivingArea { get; set; }
        public double MarketValue { get; set; }
        public Municipality Municipality { get; set; }

        private string _type;
        public string Type
        {
            get { return _type; }
            set 
            {
                if (PossibleTypes.Contains(value))
                    _type = value;
                else
                    throw new ArgumentException("Ongeldige woningtype.");
            }
        }



        // TODO: Valideer bij instellen van het type of deze voorkomt in de opgelegde lijst.
        public Residence(string address, Municipality municipality, string type, DateTime dateBuilt, double livingArea, double marketValue)
        {
            Address = address;
            Municipality = municipality;
            Type = type;
            DateBuilt = dateBuilt;
            LivingArea = livingArea;
            MarketValue = marketValue;
        }

        public double CalculateCoverageModifier()
        {
            int age = (int)(DateTime.Now - DateBuilt).TotalDays / 365;
            double ageFactor = 1 * Math.Min(age / 50.0, 0.5);
            double sizeFactor = Math.Max(Math.Min(LivingArea / 100.0, 2.0), 0.7);
            double valueFactor = Math.Min(Math.Max(MarketValue / 250000, 0.7), 3.0);
            return ageFactor * sizeFactor * valueFactor;
        }
    }
}
