using System.ComponentModel.DataAnnotations;

namespace GymApp.ViewModels.Sessions
{
    public class UpdateSessionViewModel
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters")]
        public string Description { get; set; } = default!;

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a trainer")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Start")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "End")]
        public DateTime EndDate { get; set; }
    }
}
