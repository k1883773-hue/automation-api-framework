using Pet_Store.DataObject.Common;

namespace Pet_Store.DataFactory.User
{
    public class CreateUsersWithList
    {
        public static List<Users> ValidData()
        {
            var unique = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var randomId = new Random().Next(10000, 99999);
            var user1 = new Users
            {
                Id = randomId,
                Username = $"TestUser_{unique}",
                FirstName = $"TestFirstName_{unique}",
                LastName = $"TestLastName_{unique}",
                Email = $"test{unique}@mail.com",
                Password = $"TestPassword_{unique}",
                Phone = $"TestPhone_{unique}",
                UserStatus = 1
            };
            var user2 = new Users
            {
                Id = randomId,
                Username = $"TestUser_{unique}",
                FirstName = $"TestFirstName_{unique}",
                LastName = $"TestLastName_{unique}",
                Email = $"test{unique}@mail.com",
                Password = $"TestPassword_{unique}",
                Phone = $"TestPhone_{unique}",
                UserStatus = 1
            };
            return
            [
                user1,
                user2
            ];
        }
    }
}
