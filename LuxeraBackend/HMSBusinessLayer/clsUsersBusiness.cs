using HMSDataAccessLayer;
using HMSShared.DTOs.Users;

namespace HMSBusinessLayer
{
    public class clsUsersBusiness
    {
        public static UserLoginDTO AuthenticateUser(
            string username,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            UserLoginDTO user =
                clsUsersData.AuthenticateUser(username);

            if (user == null)
                return null;

            if (!user.IsActive)
                return null;

            bool isValidPassword =
                BCrypt.Net.BCrypt.Verify(
                    password,
                    user.PasswordHash
                );

            if (!isValidPassword)
                return null;

            return user;
        }


        public static int AddUser(AddNewUserDTO dto)
        {
            if (dto == null)
                return -1;

            if (string.IsNullOrWhiteSpace(dto.UserName))
                return -1;

            if (string.IsNullOrWhiteSpace(dto.Password))
                return -1;

            if (string.IsNullOrWhiteSpace(dto.FName))
                return -1;

            if (string.IsNullOrWhiteSpace(dto.LName))
                return -1;

            if (clsUsersData.IsUsernameExists(dto.UserName))
                return -1;

            dto.Password =
                BCrypt.Net.BCrypt.HashPassword(dto.Password);

            return clsUsersData.AddNewUser(dto);
        }


        public static bool UpdateUser(UpdateUserDTO dto)
        {
            if (dto == null)
                return false;

            if (dto.UserID < 1)
                return false;

            if (string.IsNullOrWhiteSpace(dto.UserName))
                return false;

            OneUserListDTO currentUser =
                clsUsersData.GetUserByID(dto.UserID);

            if (currentUser == null)
                return false;

            OneUserListDTO userWithSameUsername =
                clsUsersData.GetUserByUsername(dto.UserName);

            if (userWithSameUsername != null &&
                userWithSameUsername.UserID != dto.UserID)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                dto.Password =
                    BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            return clsUsersData.UpdateUser(dto);
        }


        public static (bool Success, string Message)
            DeleteUser(int userId)
        {
            if (userId < 1)
                return (false, "Invalid User ID");

            OneUserListDTO user =
                clsUsersData.GetUserByID(userId);

            if (user == null)
                return (false, "User not found");

            return clsUsersData.DeleteUser(userId);
        }


        public static List<UserListDTO> GetAllUsers()
        {
            return clsUsersData.GetAllUsers();
        }


        public static OneUserListDTO GetUserByID(int id)
        {
            if (id < 1)
                return null;

            return clsUsersData.GetUserByID(id);
        }


        public static OneUserListDTO GetUserByUsername(
            string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            return clsUsersData.GetUserByUsername(username);
        }



    }
}