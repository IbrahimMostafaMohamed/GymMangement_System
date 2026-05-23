using GymMangementDAL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementDAL.Data.DataSeed
{
    public static class IdentityDbContextSeeding
    {
        public static bool SeedData(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            try
            {
                var HasUsers = userManager.Users.Any();
                var HasRoles = roleManager.Roles.Any();
                if (HasUsers && HasRoles) return false;
                if (!HasRoles)
                {
                    var roles = new List<IdentityRole>
                    {
                        new () { Name = "SuperAdmin" },
                        new () { Name = "Admin" }
                    };
                    foreach (var role in roles)
                    {
                        if (!roleManager.RoleExistsAsync(role.Name!).Result)
                        {
                            roleManager.CreateAsync(role).Wait();
                        }
                    }


                }

                if (!HasUsers)
                {
                    var MainAdmin = new ApplicationUser()
                    {
                        FirstName = "Ibrahim",
                        LastName = "Mostafa",
                        UserName = "IbrahimMostafa",
                        Email = "IbrahimMostafa@gmail.com",
                        PhoneNumber = "01100112200"
                    };
                    userManager.CreateAsync(MainAdmin, "P@ssw0rd").Wait();
                    userManager.AddToRoleAsync(MainAdmin, "SuperAdmin").Wait();

                    var Admin = new ApplicationUser()
                    {
                        FirstName = "Mohamed",
                        LastName = "Mahdy",
                        UserName = "MohamedMahdy",
                        Email = "MohamedMahdy@gmail.com",
                        PhoneNumber = "01170132200"
                    };
                    userManager.CreateAsync(Admin, "P@ssw0rd").Wait();
                    userManager.AddToRoleAsync(Admin, "Admin").Wait();
                }

                return true;
            }
            

            catch (Exception ex)
            {
                Console.WriteLine($"DataSeed Failed: {ex.Message}");
                return false;
            }

        }


    }
}
