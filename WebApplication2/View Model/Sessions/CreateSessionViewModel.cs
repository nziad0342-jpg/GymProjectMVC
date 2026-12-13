using System.ComponentModel.DataAnnotations;

namespace WebApplication2.View_Model.Sessions
{
    public class CreateSessionViewModel
    {

        [Display(Name = "Trainer")]
        [Range(1, int.MaxValue, ErrorMessage = "Please Choose a Trainer.")]
        public int TrainerId { get; set; }
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "Capacity Required")]
        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25.")]
        public int Capacity { get; set; }
        [Display(Name = "Start Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
        public DateTime StartDate { get; set; }
        [Display(Name = "End Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
        public DateTime EndDate { get; set; }
    }

    
}
