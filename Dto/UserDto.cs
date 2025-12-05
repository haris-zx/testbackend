namespace future.Dto
{
    public class UserDto
    {

        public string Email { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }

        public int OrgId { get; set; }

    }

    public enum Role
    {
        Admin = 0,
        Student = 1
    }
}
