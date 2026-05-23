using System;
using System.Collections.Generic;
using System.Linq;

namespace DSAFinalProject.DL
{
    public class AuthCRUD
    {
        private DataStructures.CustomHashTable<int, BL.User> userHashTable;
        private DataStructures.CustomHashTable<string, int> emailToUserIdHashTable;

        public AuthCRUD()
        {
            userHashTable = new DataStructures.CustomHashTable<int, BL.User>();
            emailToUserIdHashTable = new DataStructures.CustomHashTable<string, int>();
        }

        public bool RegisterUser(BL.User user)
        {
            if (userHashTable.ContainsKey(user.UserID))
                return false;

            userHashTable.Add(user.UserID, user);

            if (!string.IsNullOrEmpty(user.Email))
            {
                emailToUserIdHashTable.Add(user.Email.ToLower(), user.UserID);
            }

            return true;
        }

        public BL.User Login(string usernameOrEmail, string password)
        {
            if (IsValidEmail(usernameOrEmail))
            {
                if (emailToUserIdHashTable.TryGetValue(usernameOrEmail.ToLower(), out int userId))
                {
                    if (userHashTable.TryGetValue(userId, out BL.User user))
                    {
                        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.Password);
                        return isPasswordValid ? user : null;
                    }
                }
            }

            var userList = userHashTable.GetValues();
            foreach (var user in userList)
            {
                if (user.Username.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase))
                {
                    bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.Password);
                    return isPasswordValid ? user : null;
                }
            }

            return null;
        }

        public BL.User FindUserByEmail(string email)
        {
            if (emailToUserIdHashTable.TryGetValue(email.ToLower(), out int userId))
            {
                if (userHashTable.TryGetValue(userId, out BL.User user))
                {
                    return user;
                }
            }
            return null;
        }

        public bool UpdatePasswordByEmail(string email, string newPassword)
        {
            try
            {
                BL.User user = FindUserByEmail(email);
                if (user == null)
                    return false;

                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);

                // Update in user hash table
                user.Password = hashedPassword;

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void LoadUsers(UserCRUD userCRUD)
        {
            if (userCRUD == null) return;

            BL.User[] allUsers = userCRUD.GetAllUsers();
            foreach (var user in allUsers)
            {
                RegisterUser(user);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

    }
}