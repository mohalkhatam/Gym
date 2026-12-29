using System.ComponentModel.DataAnnotations;
using Gym.Entities.Enums;

namespace Gym.ViewModel.Member
{
    public class MemberFormViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(11, MinimumLength = 11)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        public string Street { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int BuildingNumber { get; set; }
    public IFormFile? Photo { get; set; }
    }
}
