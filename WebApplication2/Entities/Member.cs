namespace WebApplication2.Entities
{
    public class Member : GymUser
    {
         public string Photo { get; set; } = default!;

        public ICollection<MemberShip> MemberShips { get; set; } = default!;
    }
}
