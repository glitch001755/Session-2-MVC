using GymManagment.Entites.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagment.ViewModels.Trainers
{
    public class UpdateTrainerViewModel
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can not be longer than 100")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian phone number")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Specialty is required")]
        [EnumDataType(typeof(Specialties), ErrorMessage = "Specialty is required [GeneralFitness , Yoga , Boxing , CrossFit]")]
        public Specialties Specialties { get; set; }

        [Required(ErrorMessage = "BuildingNumber is required")]
        [Range(1, 9000, ErrorMessage = "BuildingNumber must be between 1 and 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "City must be between 2 and 150")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contains letters and spaces")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street is required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contains letters and spaces")]
        public string Street { get; set; } = default!;
    }
}