

using Microsoft.AspNetCore.Identity;
using System.Data.SqlClient;

namespace LoginRegistrationApp.Models
{
    public class UsersDAO : IUserManager
    {

        readonly string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Test;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";

        public int AddUser(UserModel user)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string query = @"
                    INSERT INTO users (Username, PasswordHash, Salt, Groups)
                    VALUES (@Username, @PasswordHash, @Salt, @Groups);
                    SELECT SCOPE_IDENTITY();";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", user.Username);
            command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            command.Parameters.AddWithValue("@Salt", user.Salt);
            command.Parameters.AddWithValue("@Groups", user.Groups);

            object result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public int CheckCredentials(string username, string password)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string query = "SELECT * FROM users WHERE Username = @Username";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);

            SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                UserModel user = new()
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                    Salt = (byte[])reader["Salt"],
                    Groups = reader.GetString(reader.GetOrdinal("Groups"))
                };

                bool valid = user.VerifyPassword(password);
                if (valid)
                {
                    return user.Id;
                }
                else return 0;
            }
            return 0;
        }

        public void DeleteUser(UserModel user)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string query = "DELETE FROM users WHERE Id = @Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", user.Id);
            command.ExecuteNonQuery();
        }

        public List<UserModel> GetAllUsers()
        {
            List<UserModel> users = [];

            using SqlConnection connection = new SqlConnection(connectionString);
            
            connection.Open();
            string query = "SELECT * FROM users";
            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                UserModel user = new()
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                    Salt = (byte[])reader["Salt"],
                    Groups = reader.GetString(reader.GetOrdinal("Groups"))
                };
                users.Add(user);
            }
            return users;
        }

        public UserModel GetUserById(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string query = "SELECT * FROM users WHERE Id = @Id";
            
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                UserModel user = new()
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                    Salt = (byte[])reader["Salt"],
                    Groups = reader.GetString(reader.GetOrdinal("Groups"))
                };
                return user;
            }
            return null;
        }

        public void UpdateUser(UserModel user)
        {
            int id = user.Id;

            UserModel oldUser = GetUserById(id);
            if (oldUser != null)
            {
                using SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                
                string query = @"UPDATE users SET Username = @Username, PasswordHash = @PasswordHash, Salt = @Salt, Groups = @Groups WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", user.Username);
                command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                command.Parameters.AddWithValue("@Salt", user.Salt);
                command.Parameters.AddWithValue("@Groups", user.Groups);
                command.ExecuteNonQuery();
            }
        }
    }
}
