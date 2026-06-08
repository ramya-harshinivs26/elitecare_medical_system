using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MedicalInsurance.Infrastructure.Data;

public class MedicalInsuranceDbContextFactory
    : IDesignTimeDbContextFactory<MedicalInsuranceDbContext>
{
    public MedicalInsuranceDbContext CreateDbContext(
        string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<MedicalInsuranceDbContext>();

        optionsBuilder.UseSqlServer(
    "Server=(localdb)\\MSSQLLocalDB;Database=MedicalInsuranceDB;Trusted_Connection=True;TrustServerCertificate=True");

        return new MedicalInsuranceDbContext(
            optionsBuilder.Options);
    }
}
