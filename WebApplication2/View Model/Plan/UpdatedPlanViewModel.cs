using System.ComponentModel.DataAnnotations;

namespace WebApplication2.View_Model
{
    public class UpdatedPlanViewModel
    {
        [Display(Name ="Plan")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage ="Description is required")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description must be greater than 5")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage ="Price is required")]
        [Display(Name ="Price(EGP)")]
        [Range(0.01,10000,ErrorMessage ="Price must be greater 0")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Duration is required")]
        [Display(Name = "Duration(Days)")]
        [Range(1,365,ErrorMessage ="Duration must be between 1 and 365")]
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }
    }
}
