using Task1Backend.Models;

namespace Task1Backend.Storage
{
    public static class UserStorage
    {
        private static readonly List<User> _users = new();

        public static List<User> GetAll() => _users;

        public static User Add(User user)
        {
            user.Id = Guid.NewGuid();
            _users.Add(user);
            return user;
        }
    }

}
