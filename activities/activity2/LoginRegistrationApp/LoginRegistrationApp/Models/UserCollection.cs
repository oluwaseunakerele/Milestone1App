
namespace LoginRegistrationApp.Models
{
    public class UserCollection : IUserManager
    {
        private List<UserModel> _users;

        public UserCollection() 
        {
            _users = new List<UserModel>();
            GenerateUserData();
        }

        private void GenerateUserData()
        {
            UserModel user1 = new UserModel();
            user1.Username = "alice";
            user1.SetPassword("Wonder123!");
            user1.Groups = "Admin";
            AddUser(user1);

            UserModel user2 = new UserModel();
            user2.Username = "bob";
            user2.SetPassword("Builder456!");
            user2.Groups = "Users";
            AddUser(user2);

            UserModel user3 = new UserModel();
            user3.Username = "charlie";
            user3.SetPassword("Delta789!");
            user3.Groups = "Students";
            AddUser(user3);

            UserModel user4 = new UserModel();
            user4.Username = "diana";
            user4.SetPassword("Echo321!");
            user4.Groups = "Users";
            AddUser(user4);

            UserModel user5 = new UserModel();
            user5.Username = "edward";
            user5.SetPassword("Foxtrot654!");
            user5.Groups = "Admin";
            AddUser(user5);
        }

        public int AddUser(UserModel user)
        {
            user.Id = _users.Count + 1;
            _users.Add(user);
            return user.Id;
        }

        public int CheckCredentials(string username, string password)
        {
            foreach (UserModel user in _users)
            {
                if (user.Username == username && user.VerifyPassword(password))
                {
                    return user.Id;
                }
            }

            return -1;
        }

        public void DeleteUser(UserModel user)
        {
            _users.Remove(user);
        }

        public List<UserModel> GetAllUsers()
        {
            return _users;
        }

        public UserModel GetUserById(int id)
        {
            foreach(UserModel user in _users)
            {
                if (user.Id == id)
                {
                    return user;
                }
            }

            return null;
        }

        public void UpdateUser(UserModel user)
        {
            UserModel oldUser = GetUserById(user.Id);

            if (oldUser != null)
            {
                int index = _users.IndexOf(oldUser);
                _users[index] = user;
            }
        }
    }
}
