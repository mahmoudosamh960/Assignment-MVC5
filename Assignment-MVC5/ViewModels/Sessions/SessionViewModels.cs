using System.ComponentModel.DataAnnotations;

namespace Assignment_MVC5.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public string TrainerName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public string Status { get; set; } = null!;
        public bool CanEdit => Status == "Upcoming";
        public bool CanDelete => Status != "Ongoing";
    }

    public class SessionFormViewModel : IValidatableObject
    {
        [Required]
        public string Description { get; set; } = null!;

        [Required]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

        [Required]
        [Display(Name = "Start Date & Time")]
        public DateTime? StartDate { get; set; }

        [Required]
        [Display(Name = "End Date & Time")]
        public DateTime? EndDate { get; set; }

        [Range(1, 25)]
        public int Capacity { get; set; } = 10;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate is not null && StartDate <= DateTime.Now)
            {
                yield return new ValidationResult("Start date must be in the future.", [nameof(StartDate)]);
            }

            if (StartDate is not null && EndDate is not null && EndDate <= StartDate)
            {
                yield return new ValidationResult("End date must be after the start date.", [nameof(EndDate)]);
            }
        }
    }
}

