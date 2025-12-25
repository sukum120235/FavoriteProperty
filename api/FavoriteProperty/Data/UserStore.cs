using Api.Models;

namespace UserStore
{
    public static class UserStore
    {

        public static List<User> Users = new()
        {
            new User { Id = "u1", Name = "alice" },
            new User { Id = "u2", Name = "bob" },
            new User { Id = "u3", Name = "charlie" }
        };

        public class GetLoginRequest
        {
            public string Name { get; set; } = "";
        }

        public static User? CurrentUser { get; set; }

        public static User? FindByName(string name)
        {
            return Users.FirstOrDefault(u =>
                u.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
