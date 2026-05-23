using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace DSAFinalProject.DL
{
    public class UserCRUD
    {
        private DataStructures.CustomLinkedList<BL.User> userList;
        private DatabaseHelper dbHelper;

        public UserCRUD()
        {
            userList = new DataStructures.CustomLinkedList<BL.User>();
            dbHelper = DatabaseHelper.Instance;
            LoadFromDatabase();
        }

        private void LoadFromDatabase()
        {
            string query = "SELECT * FROM users";
            using (var reader = dbHelper.getData(query))
            {
                while (reader.Read())
                {
                    var user = new BL.User
                    {
                        UserID = reader.GetInt32("user_id"),
                        Username = reader["username"].ToString(),
                        Password = reader["password"].ToString(),
                        Email = reader["email"].ToString(),
                        UserType = reader["user_type"].ToString(),
                        ProfilePicture = reader["profile_picture"] != DBNull.Value ?
                                       reader["profile_picture"].ToString() : null,
                        CreatedAt = reader["created_at"] != DBNull.Value ?
                                   Convert.ToDateTime(reader["created_at"]) : DateTime.Now
                    };
                    userList.AddLast(user);
                }
            }
        }

        public bool AddUser(BL.User user)
        {
            userList.AddLast(user);

            string query = @"
                INSERT INTO users (username, password, email, user_type, created_at)
                VALUES (@Username, @Password, @Email, @UserType, @CreatedAt)";

            var parameters = new Dictionary<string, object>
            {
                { "@Username", user.Username },
                { "@Password", user.Password },
                { "@Email", user.Email },
                { "@UserType", user.UserType },
                { "@CreatedAt", user.CreatedAt }
            };

            int dbResult = dbHelper.Update(query, parameters);
            if (dbResult > 0)
            {
                object id = dbHelper.GetScalarValue("SELECT LAST_INSERT_ID()");
                if (id != null)
                    user.UserID = Convert.ToInt32(id);

                return true;
            }

            RemoveUserFromLinkedList(user.Username);
            return false;
        }

        public BL.User[] GetAllUsers()
        {
            return userList.ToArray();
        }

        public BL.User FindUserByUsername(string username)
        {
            for (int i = 0; i < userList.Count; i++)
            {
                BL.User user = userList.Get(i);
                if (user != null && user.Username == username)
                    return user;
            }
            return null;
        }

        public BL.User FindUserByEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return null;

            for (int i = 0; i < userList.Count; i++)
            {
                BL.User user = userList.Get(i);
                if (user != null && user.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                    return user;
            }
            return null;
        }

        public BL.User AuthenticateUser(string usernameOrEmail, string password)
        {
            string query = "SELECT * FROM users WHERE username = @Username OR email = @Email";
            var parameters = new Dictionary<string, object>
            {
                { "@Username", usernameOrEmail },
                { "@Email", usernameOrEmail }
            };

            using (var reader = dbHelper.getData(query, parameters))
            {
                if (reader.Read())
                {
                    var hashedPassword = reader["password"].ToString();
                    bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, hashedPassword);

                    if (isPasswordValid)
                    {
                        var user = new BL.User
                        {
                            UserID = reader.GetInt32("user_id"),
                            Username = reader["username"].ToString(),
                            Password = hashedPassword,
                            Email = reader["email"].ToString(),
                            UserType = reader["user_type"].ToString(),
                            ProfilePicture = reader["profile_picture"] != DBNull.Value ?
                                           reader["profile_picture"].ToString() : null,
                            CreatedAt = reader["created_at"] != DBNull.Value ?
                                       Convert.ToDateTime(reader["created_at"]) : DateTime.Now
                        };
                        return user;
                    }
                }
            }
            return null;
        }

        public bool UpdatePassword(string email, string newPassword)
        {
            try
            {
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);

                bool dbUpdated = UpdatePasswordInDatabase(email, hashedPassword);

                if (dbUpdated)
                {
                    UpdatePasswordInLinkedList(email, hashedPassword);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating password: {ex.Message}");
            }
        }

        private bool UpdatePasswordInDatabase(string email, string hashedPassword)
        {
            string query = @"
                UPDATE users 
                SET password = @Password 
                WHERE email = @Email";

            var parameters = new Dictionary<string, object>
            {
                { "@Password", hashedPassword },
                { "@Email", email }
            };

            int rowsAffected = dbHelper.Update(query, parameters);
            return rowsAffected > 0;
        }

        private void UpdatePasswordInLinkedList(string email, string hashedPassword)
        {
            int userIndex = FindUserIndexByEmail(email);
            if (userIndex >= 0)
            {
                BL.User user = userList.Get(userIndex);
                if (user != null)
                {
                    user.Password = hashedPassword;
                    userList.RemoveAt(userIndex);
                    userList.Insert(userIndex, user);
                }
            }
        }

        private int FindUserIndexByEmail(string email)
        {
            for (int i = 0; i < userList.Count; i++)
            {
                BL.User user = userList.Get(i);
                if (user != null && user.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        private int FindUserIndexByUsername(string username)
        {
            for (int i = 0; i < userList.Count; i++)
            {
                BL.User user = userList.Get(i);
                if (user != null && user.Username == username)
                    return i;
            }
            return -1;
        }

        public BL.User GetUserById(int userId)
        {
            for (int i = 0; i < userList.Count; i++)
            {
                BL.User user = userList.Get(i);
                if (user != null && user.UserID == userId)
                    return user;
            }

            return GetUserByIdFromDatabase(userId);
        }

        private BL.User GetUserByIdFromDatabase(int userId)
        {
            string query = "SELECT * FROM users WHERE user_id = @UserId";
            var parameters = new Dictionary<string, object> { { "@UserId", userId } };

            using (var reader = dbHelper.getData(query, parameters))
            {
                if (reader.Read())
                {
                    return new BL.User
                    {
                        UserID = reader.GetInt32("user_id"),
                        Username = reader["username"].ToString(),
                        Password = reader["password"].ToString(),
                        Email = reader["email"].ToString(),
                        UserType = reader["user_type"].ToString(),
                        ProfilePicture = reader["profile_picture"] != DBNull.Value ?
                                       reader["profile_picture"].ToString() : null,
                        CreatedAt = reader["created_at"] != DBNull.Value ?
                                   Convert.ToDateTime(reader["created_at"]) : DateTime.Now
                    };
                }
            }
            return null;
        }

        private void RemoveUserFromLinkedList(string username)
        {
            int index = FindUserIndexByUsername(username);
            if (index >= 0)
            {
                userList.RemoveAt(index);
            }
        }

       
        private int FindUserIndexById(int userId)
        {
            for (int i = 0; i < userList.Count; i++)
            {
                BL.User user = userList.Get(i);
                if (user != null && user.UserID == userId)
                    return i;
            }
            return -1;
        }

        public bool UpdateUserProfile(int userId, string newUsername, string newEmail, string profilePicture = null)
        {
            try
            {
                string query;
                var parameters = new Dictionary<string, object>
                {
                    { "@Username", newUsername },
                    { "@Email", newEmail },
                    { "@UserId", userId }
                };

                if (!string.IsNullOrEmpty(profilePicture))
                {
                    query = @"
                        UPDATE users 
                        SET username = @Username, 
                            email = @Email, 
                            profile_picture = @ProfilePicture 
                        WHERE user_id = @UserId";
                    parameters.Add("@ProfilePicture", profilePicture);
                }
                else
                {
                    query = @"
                        UPDATE users 
                        SET username = @Username, 
                            email = @Email 
                        WHERE user_id = @UserId";
                }

                int rowsAffected = dbHelper.Update(query, parameters);

                if (rowsAffected > 0)
                {
                    UpdateUserInLinkedList(userId, newUsername, newEmail, profilePicture);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating profile: {ex.Message}");
            }
        }

        private void UpdateUserInLinkedList(int userId, string newUsername, string newEmail, string profilePicture = null)
        {
            int index = FindUserIndexById(userId);
            if (index >= 0)
            {
                BL.User user = userList.Get(index);
                if (user != null)
                {
                    user.Username = newUsername;
                    user.Email = newEmail;
                    if (!string.IsNullOrEmpty(profilePicture))
                    {
                        user.ProfilePicture = profilePicture;
                    }
                    userList.RemoveAt(index);
                    userList.Insert(index, user);
                }
            }
        }

        public string SaveProfileImage(Image image, string username)
        {
            try
            {
                if (image == null) return null;

                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string profilePicturesDir = Path.Combine(appDirectory, "profile_pictures");

                if (!Directory.Exists(profilePicturesDir))
                {
                    Directory.CreateDirectory(profilePicturesDir);
                }

                string fileName = $"{username}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                string filePath = Path.Combine(profilePicturesDir, fileName);

                image.Save(filePath, System.Drawing.Imaging.ImageFormat.Jpeg);

                return filePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving profile image: {ex.Message}");
                return null;
            }
        }

        public void DeleteOldProfilePicture(string oldPicturePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(oldPicturePath) && File.Exists(oldPicturePath))
                {
                    File.Delete(oldPicturePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting old profile picture: {ex.Message}");
            }
        }
    }
}