using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeGroupingApp
{
  
    class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Department { get; set; }
    }

    class Program
    {
        static void Main()
        {
            //Connection string (update your DB name)
            string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Tasks;Integrated Security=True";

            List<Employee> employees = new List<Employee>();

            //Fetch data from SQL Server
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT EmployeeId, Name, City, Department FROM Employees";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(new Employee
                        {
                            EmployeeId = (int)reader["EmployeeId"],
                            Name = reader["Name"].ToString(),
                            City = reader["City"].ToString(),
                            Department = reader["Department"].ToString()
                        });
                    }
                }
            }

            //Multi-level Grouping (City → Department → Names)
            var groupedData = employees
                .GroupBy(e => e.City)
                .Select(cityGroup => new
                {
                    City = cityGroup.Key,
                    Departments = cityGroup
                        .GroupBy(e => e.Department)
                        .Select(deptGroup => new
                        {
                            Department = deptGroup.Key,
                            Names = deptGroup.Select(e => e.Name).ToList()
                        })
                        .ToList()
                })
                .ToList();

            //Print in required format
            foreach (var city in groupedData)
            {
                Console.WriteLine($"{city.City}:");
                foreach (var dept in city.Departments)
                {
                    string names = string.Join(", ", dept.Names);
                    Console.WriteLine($"  {dept.Department}: {names}");
                }
            }
        }
    }


}

