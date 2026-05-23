using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.ViewModels.MemberViewModels
{
    public class HealthRecordViewModel
    {
        [Required(ErrorMessage = "Height is required")]
        [Range(0.1, 300, ErrorMessage = "Height must be Greater Than 0 And Less Than 300")]
        public decimal Height { get; set; }



        [Required(ErrorMessage = "Weight is required")]
        [Range(0.1, 500, ErrorMessage = "Weight must be Greater Than 0 And Less Than 500")]
        public decimal Weight { get; set; }


        [Required(ErrorMessage = "BloodType is required")]
        [StringLength(3, ErrorMessage = "BloodType Must Be 3 Characters Or Less")]

        public string BloodType { get; set; } = null!;

        public string? Note { get; set; }



    }
}
