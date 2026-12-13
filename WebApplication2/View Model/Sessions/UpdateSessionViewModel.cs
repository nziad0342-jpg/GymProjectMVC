using System.ComponentModel.DataAnnotations;

namespace WebApplication2.View_Model.Sessions
{
    public class UpdateSessionViewModel
    {
        [Display(Name = "Trainer")]
        [Range(1, int.MaxValue, ErrorMessage = "Please Choose a Trainer.")]
        public int TrainerId { get; set; }
        public string Description { get; set; } = default!;
        [Display(Name = "Start Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime StartDate { get; set; }
        [Display(Name = "End Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime EndDate { get; set; }

    }
}
