using HexiSure.Domain.Entities.Insurances;
using Microsoft.Data.SqlClient;
using Dapper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexiSure.Infrastructure.Data
{
    public class InsuranceRepository
    {
        public string _connectionstring = @"Server=localhost\SQLEXPRESS;Database=HexiSureDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public InsuranceRepository(string connectionstring)
        {
            _connectionstring = connectionstring;
        }

        public void Add(InsurancePolicy insurance)
        {
            // Vul onderstaande query aan met SqlParameters en voer ze uit.

            string query = @"INSERT INTO Insurances (PolicyNumber, CostPerMonth, BasePremium, ClientNumber, Description)
                                VALUES (@PolicyNumber, @CostPerMonth, @BasePremium, @ClientNumber, @Description)";

            using (SqlConnection connection = new SqlConnection(_connectionstring))
            {
                connection.Execute(query, new
                {
                    PolicyNumber = GetNextPolicyNumber(),
                    CostPerMonth = insurance.CalculateTotalPremiumPerMonth(),
                    BasePremium = insurance.BasePremium,
                    ClientNumber = insurance.ClientNumber,
                    Description = insurance.ToString()
                });
            }
        }

        // Te gebruiken in bijvoorbeeld een DataGrid in de WPF-applicatie.
        public IEnumerable<InsurancePolicy> GetAll()
        {
            string query = @"SELECT * FROM Insurances";

            using (SqlConnection connection = new SqlConnection(_connectionstring))
            {
                IEnumerable<InsurancePolicy> insurances = connection.Query<InsurancePolicy>(query);
                return insurances;
            }
        }

        private int GetTotalInsurances()
        {
            string query = @"SELECT COUNT(*) FROM Insurances";

            using (SqlConnection connection = new SqlConnection(_connectionstring))
            {
                // IEnumerable<InsurancePolicy> insurances = connection.Query<InsurancePolicy>(query);
                // int total = insurances.Count<InsurancePolicy>();
                int total = connection.ExecuteScalar<int>(query);

                return total;
            }
        }

        public long GetNextPolicyNumber()
        {
            string date = DateTime.Now.ToString("yyyyMMdd");
            string total = GetTotalInsurances().ToString("D4");

            string number = date + total;
            long policyNumber = long.Parse(number);

            return policyNumber;
        }
        
    }
}
