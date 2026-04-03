using Pet_Store.DataObject.Common;

namespace Pet_Store.DataFactory.User
{
    public class CreateUsers
    {
        public static Users ValidData()
        {
            var unique = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var randomId = new Random().Next(10000, 99999);

            return new Users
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
        }
        public static string InvalidUserName()
        {
            return ""; // empty = invalid
        }
        public static string NonExistingUserName()
        {
            return $"user_{Guid.NewGuid()}";
        }
        public static List<Users> ValidDataList()
        {
            return new List<Users>
        {
            ValidData(),
            ValidData()
        };
        }

        public static Users UpdatedData(Users existingUser)
        {
            return new Users
            {
                Id = existingUser.Id,
                Username = existingUser.Username,
                FirstName = $"Updated_{Guid.NewGuid()}",
                LastName = existingUser.LastName,
                Email = existingUser.Email,
                Password = existingUser.Password,
                Phone = existingUser.Phone,
                UserStatus = existingUser.UserStatus
            };
        }
        public static class UpdateUserInvalidData
        {
            public static Users EmptyUsername()
            {
                return new Users
                {
                    Username = "", 
                    FirstName = "Test",
                    LastName = "User",
                    Email = "test@email.com",
                    Password = "123456",
                    Phone = "1234567890",
                    UserStatus = 1
                };
            }
        }
    }
}
