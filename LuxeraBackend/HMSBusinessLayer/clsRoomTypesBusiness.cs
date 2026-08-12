using HMSDataAccessLayer;
using HMSShared.DTOs.RoomTypes;

namespace HMSBusinessLayer
{
    public class clsRoomTypesBusiness
    {
        public static List<RoomTypeListDTO> GetAllRoomTypes()
        {
            return clsRoomTypesData.GetAllRoomTypes();
        }

        public static RoomTypeListDTO GetRoomTypeByID(int roomTypeID)
        {
            if (roomTypeID < 1)
                return null;

            return clsRoomTypesData.GetRoomTypeByID(roomTypeID);
        }

        public static RoomTypeListDTO GetRoomTypeByName(string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return null;

            return clsRoomTypesData.GetRoomTypeByName(typeName);
        }

        public static int AddRoomType(AddNewRoomTypeDTO dto)
        {
            if (dto == null)
                return -1;

            if (string.IsNullOrWhiteSpace(dto.TypeName))
                return -1;

            if (clsRoomTypesData.IsRoomTypeNameExists(dto.TypeName))
                return -1;

            return clsRoomTypesData.AddNewRoomType(dto);
        }

        public static bool UpdateRoomType(UpdateRoomTypeDTO dto)
        {
            if (dto == null)
                return false;

            if (dto.RoomTypeID < 1)
                return false;

            if (string.IsNullOrWhiteSpace(dto.TypeName))
                return false;

            RoomTypeListDTO currentRoomType =
                clsRoomTypesData.GetRoomTypeByID(dto.RoomTypeID);

            if (currentRoomType == null)
                return false;

            RoomTypeListDTO existingRoomType =
                clsRoomTypesData.GetRoomTypeByName(dto.TypeName);

            if (existingRoomType != null &&
                existingRoomType.RoomTypeID != dto.RoomTypeID)
            {
                return false;
            }

            return clsRoomTypesData.UpdateRoomType(dto);
        }

        public static bool DeleteRoomType(int roomTypeID)
        {
            if (roomTypeID < 1)
                return false;

            return clsRoomTypesData.DeleteRoomType(roomTypeID);
        }
    }
}