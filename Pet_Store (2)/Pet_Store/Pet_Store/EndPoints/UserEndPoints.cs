namespace Pet_Store.EndPoints
{
    public class UserEndPoints
    {
        public static string CreateUserWithList() => "v2/user/createWithList";
        public static string GetUserWithUserName(string username) => $"v2/user/{username}";
        public static string UpdateUser(string username) => $"v2/user/{username}";
        public static string DeleteUser(string username) => $"v2/user/{username}";
        public static string LoginUser(string username, string password) => $"v2/user/login?username={username}&password={password}";
        public static string CreateUser() => "v2/user";
        public static string LogoutUser() => "v2/user/logout";
        public static string CreateUserWithArray() => "v2/user/createWithArray";

    }
}
