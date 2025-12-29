namespace Library.REST.Models
{
    public class MemberDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Age { get; set; }
        public string MembershipNumber { get; set; } = null!;
    }
}