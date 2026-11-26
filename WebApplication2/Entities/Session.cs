  namespace WebApplication2.Entities
{
    public class Session : BaseEntity
    {
        public string Dscription { get; set; } = default!;
        public int Capacity {  get; set; }
        public DateTime StartDate {  get; set; }
        public DateTime EndDate {  get; set; }
    }
}
