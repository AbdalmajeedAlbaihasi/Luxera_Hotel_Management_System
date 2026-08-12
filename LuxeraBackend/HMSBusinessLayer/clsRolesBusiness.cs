using HMSDataAccessLayer;
using HMSShared.DTOs.Roles;

namespace HMSBusinessLayer
{
    public class clsRolesBusiness
    {
        public static List<RoleListDTO> GetAllRoles()
        {
            return clsRolesData.GetAllRoles();
        }

        public static RoleListDTO GetRoleByID(int roleID)
        {
            if (roleID < 1)
                return null;

            return clsRolesData.GetRoleByID(roleID);
        }

        public static RoleListDTO GetRoleByName(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return null;

            return clsRolesData.GetRoleByName(roleName);
        }

        public static int AddRole(AddNewRoleDTO dto)
        {
            if (dto == null)
                return -1;

            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return -1;

            if (clsRolesData.IsRoleNameExists(dto.RoleName))
                return -1;

            return clsRolesData.AddNewRole(dto);
        }

        public static bool UpdateRole(UpdateRoleDTO dto)
        {
            if (dto == null)
                return false;

            if (dto.RoleID < 1)
                return false;

            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return false;

            RoleListDTO currentRole =
                clsRolesData.GetRoleByID(dto.RoleID);

            if (currentRole == null)
                return false;

            RoleListDTO existingRole =
                clsRolesData.GetRoleByName(dto.RoleName);

            if (existingRole != null &&
                existingRole.RoleID != dto.RoleID)
            {
                return false;
            }

            return clsRolesData.UpdateRole(dto);
        }

        public static bool DeleteRole(int roleID)
        {
            if (roleID < 1)
                return false;

            return clsRolesData.DeleteRole(roleID);
        }

        public static bool IsRoleNameExists(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return false;

            return clsRolesData.IsRoleNameExists(roleName);
        }
    }
}