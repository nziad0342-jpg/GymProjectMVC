using WebApplication2.Entities.Enums;

namespace WebApplication2.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate;
        public Specialities Specialities { get; set; } 
            
    }
}
