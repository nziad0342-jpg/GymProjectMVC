using System.ComponentModel.DataAnnotations.Schema;
using WebApplication2.Entities.Enums;

namespace WebApplication2.Entities
{
    public abstract class GymUser:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        [NotMapped]
        public Address Address { get; set; }= default!;

    }
}
