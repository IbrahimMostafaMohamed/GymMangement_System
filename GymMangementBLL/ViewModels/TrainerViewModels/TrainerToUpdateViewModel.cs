using GymMangementDAL.Entities.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.ViewModels.TrainerViewModels
{
    public class TrainerToUpdateViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; } 

        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Format")] // Validation
        [DataType(DataType.EmailAddress)] // For UI Hint
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email Must Be Between 5 and 100 Characters")]
        public string Email { get; set; } = null!;


        [Required(ErrorMessage = "Phone Is Required")]
        [Phone(ErrorMessage = "Invalid Phone Number Format")] // Validation
        [DataType(DataType.PhoneNumber)] // For UI Hint
        [StringLength(20, MinimumLength = 7, ErrorMessage = "Phone Number Must Be Between 7 and 20 Characters")]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Phone Number Must Be Egyptian Phone Number")]
        public string Phone { get; set; } = null!;


        [Required(ErrorMessage = "BuildingNumber Is Required")]
        [Range(1, 9000, ErrorMessage = "Building Number Must Be Between 1 and 9000")]
        public int BuildingNumber { get; set; }


        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 And 30")]
        public string Street { get; set; } = null!;


        [Required(ErrorMessage = "City Is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City Must Be Between 2 And 30")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Can Contain Letters And Spaces")]
        public string City { get; set; } = null!;

        public Specialties Specialties { get; set; }


    }
}
