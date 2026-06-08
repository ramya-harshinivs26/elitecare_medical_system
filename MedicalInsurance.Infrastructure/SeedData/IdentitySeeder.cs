using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalInsurance.Infrastructure.SeedData
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var dbContext = serviceProvider.GetRequiredService<MedicalInsuranceDbContext>();

            // Ensure Roles — Hospital role allows hospital staff to log in and file claims
            string[] roles = { "Insuree", "Hospital", "HospitalAdmin", "InsuranceAdmin", "ReviewerAdmin", "Finance" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Seed Admin User
            var adminUser = await userManager.FindByEmailAsync("admin@elitecare.com");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin@elitecare.com",
                    Email = "admin@elitecare.com",
                    FirstName = "System",
                    LastName = "Admin",
                    RoleType = "InsuranceAdmin"
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123!");
                if(result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "InsuranceAdmin");
                }
            }

            // Seed Finance User
            var financeUser = await userManager.FindByEmailAsync("finance@elitecare.com");
            if (financeUser == null)
            {
                financeUser = new ApplicationUser
                {
                    UserName = "finance@elitecare.com",
                    Email = "finance@elitecare.com",
                    FirstName = "Finance",
                    LastName = "Admin",
                    RoleType = "Finance"
                };
                var result = await userManager.CreateAsync(financeUser, "Finance@123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(financeUser, "Finance");
                }
            }

            // Seed Reviewer User
            var reviewerUser = await userManager.FindByEmailAsync("reviewer@elitecare.com");
            if (reviewerUser == null)
            {
                reviewerUser = new ApplicationUser
                {
                    UserName = "reviewer@elitecare.com",
                    Email = "reviewer@elitecare.com",
                    FirstName = "Medical",
                    LastName = "Reviewer",
                    RoleType = "ReviewerAdmin"
                };
                var result = await userManager.CreateAsync(reviewerUser, "Reviewer@123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(reviewerUser, "ReviewerAdmin");
                }
            }

            // Seed Hospital and Hospital User
            var hospitalUser = await userManager.FindByEmailAsync("hospital@elitecare.com");
            if (hospitalUser == null)
            {
                var hospitalEntity = new Hospital
                {
                    HospitalCode = "HOSP-2026-000001",
                    HospitalName = "Apollo Hospital",
                    RegistrationNumber = "AP-123456",  // valid format: 2-4 uppercase letters, dash, 4-10 digits
                    Email = "hospital@elitecare.com",
                    PhoneNumber = "1234567890",
                    ContactPerson = "Apollo Admin",
                    AddressLine1 = "1 Hospital Road",
                    City = "Metropolis",
                    State = "NY",
                    PostalCode = "10001",
                    Country = "India",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };

                if (!dbContext.Hospitals.Any(h => h.HospitalCode == "HOSP-2026-000001"))
                {
                    dbContext.Hospitals.Add(hospitalEntity);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    hospitalEntity = dbContext.Hospitals.First(h => h.HospitalCode == "HOSP-2026-000001");
                }

                hospitalUser = new ApplicationUser
                {
                    UserName = "hospital@elitecare.com",
                    Email = "hospital@elitecare.com",
                    FirstName = "Apollo",
                    LastName = "Hospital",
                    RoleType = "Hospital",
                    HospitalCode = hospitalEntity.HospitalCode
                };
                var result = await userManager.CreateAsync(hospitalUser, "Hospital@123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(hospitalUser, "Hospital");

                    var hospitalUserEntity = new HospitalUser
                    {
                        HospitalId = hospitalEntity.HospitalId,
                        UserId = hospitalUser.Id,
                        FirstName = "Apollo",
                        LastName = "Hospital",
                        Email = "hospital@elitecare.com",
                        Designation = "Administrator",
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    };
                    dbContext.HospitalUsers.Add(hospitalUserEntity);
                    await dbContext.SaveChangesAsync();
                }
            }
        }
    }
}
