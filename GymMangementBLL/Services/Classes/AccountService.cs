using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.AccountViewModels;
using GymMangementDAL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.Services.Classes
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public ApplicationUser? ValidateUser(LoginViewModel loginViewModel)
        {
            var User = _userManager.FindByEmailAsync(loginViewModel.Email).Result;
            if(User is null) return null;
            var IsPasswordValid = _userManager.CheckPasswordAsync(User, loginViewModel.Password).Result;
            
            return IsPasswordValid ? User : null;

        }
    }
}
