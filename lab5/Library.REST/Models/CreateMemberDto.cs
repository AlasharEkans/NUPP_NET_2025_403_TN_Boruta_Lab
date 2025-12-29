namespace Library.REST.Models
{
    public class CreateMemberDto
    {
        public string Name { get; set; } = null!;
        public int Age { get; set; }
        public string MembershipNumber { get; set; } = null!;
    }
}