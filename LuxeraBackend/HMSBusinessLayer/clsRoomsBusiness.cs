using HMSDataAccessLayer;
using HMSShared.DTOs.Rooms;

namespace HMSBusinessLayer
{
    public class clsRoomsBusiness
    {
        public static List<RoomListDTO> GetAllRooms()
        {
            return clsRoomsData.GetAllRooms();
        }

        public static RoomListDTO GetRoomByID(int roomID)
        {
            if (roomID < 1)
                return null;

            return clsRoomsData.GetRoomByID(roomID);
        }

        public static int AddRoom(AddNewRoomDTO dto)
        {
            if (dto == null)
                return -1;

            if (string.IsNullOrWhiteSpace(dto.RoomNumber))
                return -1;

            if (dto.RoomTypeID < 1)
                return -1;

            if (dto.Capacity < 1)
                return -1;

            if (dto.PricePerNight < 0)
                return -1;

            if (clsRoomsData.IsRoomNumberExists(dto.RoomNumber))
                return -1;

            return clsRoomsData.AddNewRoom(dto);
        }

        public static bool UpdateRoom(UpdateRoomDTO dto)
        {
            if (dto == null)
                return false;

            if (dto.RoomID < 1)
                return false;

            if (string.IsNullOrWhiteSpace(dto.RoomNumber))
                return false;

            if (dto.RoomTypeID < 1)
                return false;

            if (dto.Capacity < 1)
                return false;

            if (dto.PricePerNight < 0)
                return false;

            RoomListDTO currentRoom =
                clsRoomsData.GetRoomByID(dto.RoomID);

            if (currentRoom == null)
                return false;

            if (!string.Equals(
                    currentRoom.RoomNumber,
                    dto.RoomNumber,
                    StringComparison.OrdinalIgnoreCase)
                &&
                clsRoomsData.IsRoomNumberExists(dto.RoomNumber))
            {
                return false;
            }

            return clsRoomsData.UpdateRoom(dto);
        }

        public static bool DeleteRoom(int roomID)
        {
            if (roomID < 1)
                return false;

            return clsRoomsData.DeleteRoom(roomID);
        }
    }
}