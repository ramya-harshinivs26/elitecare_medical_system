using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        var connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=MedicalInsuranceDB;Trusted_Connection=True;TrustServerCertificate=True;";
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'";
            using (var reader = command.ExecuteReader())
            {
                Console.WriteLine("Tables in the database:");
                while (reader.Read())
                {
                    Console.WriteLine(reader.GetString(0));
                }
            }
        }

        using (var command = connection.CreateCommand())
        {
            // We'll try Claims table
            command.CommandText = "SELECT * FROM Claims WHERE ClaimNumber = 'CLM-2026-000011'";
            try
            {
                using var claimReader = command.ExecuteReader();
                if (claimReader.Read())
                {
                    Console.WriteLine("\nClaim Record Found:");
                    for (int i = 0; i < claimReader.FieldCount; i++)
                    {
                        var name = claimReader.GetName(i);
                        var value = claimReader.IsDBNull(i) ? "NULL" : claimReader.GetValue(i).ToString();
                        Console.WriteLine($"{name}: {value}");
                    }
                }
                else
                {
                    Console.WriteLine("Claim Record not found in Claims table.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading Claims: " + ex.Message);
            }
        }
    }
}
