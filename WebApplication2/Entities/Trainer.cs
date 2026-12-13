using WebApplication2.Entities.Enums;

namespace WebApplication2.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Specialities { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
