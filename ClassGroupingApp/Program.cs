using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassGroupingApp
{
    class Result
    {
        public int Id { get; set; }
        public string ClassName { get; set; }
        public string Subject { get; set; }
        public int Marks { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // Connection string
            string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Tasks;Integrated Security=True";

            List<Result> results = new List<Result>();

            //Fetch data from SQL Server
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, ClassName, Subject, Marks FROM Results";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new Result
                        {
                            Id = (int)reader["Id"],
                            ClassName = reader["ClassName"].ToString(),
                            Subject = reader["Subject"].ToString(),
                            Marks = (int)reader["Marks"]
                        });
                    }
                }
            }

            //Multi-level grouping
            var grouped = results
                .GroupBy(r => r.ClassName)
                .Select(classGroup => new
                {
                    ClassName = classGroup.Key,
                    Subjects = classGroup
                        .GroupBy(r => r.Subject)
                        .Select(subGroup => new
                        {
                            Subject = subGroup.Key,
                            AverageMarks = subGroup.Average(r => r.Marks)
                        })
                        .ToList()
                })
                .ToList();

            //Print results in required format
            foreach (var cls in grouped)
            {
                Console.Write($"{cls.ClassName} → ");
                string subjectsStr = string.Join(", ", cls.Subjects.Select(s => $"{s.Subject}:{s.AverageMarks}"));
                Console.WriteLine(subjectsStr);
            }
        }
    }
}
