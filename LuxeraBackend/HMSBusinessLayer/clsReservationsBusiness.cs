using HMSDataAccessLayer;
using HMSShared.DTOs.Reservations;
using System;
using System.Collections.Generic;

namespace HMSBusinessLayer
{
    public class clsReservationsBusiness
    {
        public static List<ReservationListDTO> GetAllReservations()
        {
            return clsReservationsData.GetAllReservations();
        }


        public static OneReservationListDTO GetReservationByID(int reservationID)
        {
            if (reservationID < 1)
                return null;

            return clsReservationsData.GetReservationByID(reservationID);
        }


        public static int AddReservation(AddNewReservationDTO dto)
        {
            if (dto == null)
                return -1;

            if (dto.RoomID < 1)
                return -1;

            if (dto.ClientId < 1)
                return -1;

            if (dto.CheckOutDate <= dto.CheckInDate)
                return -1;

            bool available =
                clsReservationsData.IsRoomAvailable(
                    dto.RoomID,
                    dto.CheckInDate,
                    dto.CheckOutDate
                );

            if (!available)
                return -1;

            return clsReservationsData.AddNewReservation(dto);
        }


        public static bool UpdateReservation(UpdateReservationDTO dto)
        {
            if (dto == null)
                return false;

            if (dto.ReservationID < 1)
                return false;

            if (dto.RoomID < 1)
                return false;

            if (dto.ClientId < 1)
                return false;

            if (dto.CheckOutDate <= dto.CheckInDate)
                return false;

            OneReservationListDTO reservation =
                clsReservationsData.GetReservationByID(
                    dto.ReservationID
                );

            if (reservation == null)
                return false;

            bool available =
                clsReservationsData.IsRoomAvailableForUpdate(
                    dto.ReservationID,
                    dto.RoomID,
                    dto.CheckInDate,
                    dto.CheckOutDate
                );

            if (!available)
                return false;

            return clsReservationsData.UpdateReservation(dto);
        }


        public static bool DeleteReservation(int reservationID)
        {
            if (reservationID < 1)
                return false;

            return clsReservationsData.DeleteReservation(reservationID);
        }


        public static List<RoomNumberDTO> GetRoomNumbers()
        {
            return clsReservationsData.GetRoomNumbers();
        }


        public static List<RoomTimelineRowDTO> GetHotelTimeline(
            DateTime startDate,
            DateTime endDate)
        {
            List<RoomAvailabilityInfoDTO> rawData =
                clsReservationsData.GetRoomTimelineData(
                    startDate,
                    endDate
                );

            List<RoomTimelineRowDTO> result =
                new List<RoomTimelineRowDTO>();

            foreach (RoomAvailabilityInfoDTO item in rawData)
            {
                bool roomExists = false;

                foreach (RoomTimelineRowDTO row in result)
                {
                    if (row.RoomID == item.RoomID)
                    {
                        roomExists = true;
                        break;
                    }
                }

                if (!roomExists)
                {
                    RoomTimelineRowDTO row =
                        new RoomTimelineRowDTO();

                    row.RoomID = item.RoomID;
                    row.RoomNumber = item.RoomNumber;
                    row.RoomType = item.RoomType;
                    row.RoomCurrentStatus =
                        item.RoomCurrentStatus;

                    row.Days = MapDays(
                        rawData,
                        item.RoomID,
                        startDate,
                        endDate
                    );

                    result.Add(row);
                }
            }

            return result;
        }


        private static Dictionary<DateTime, DayStatusInfoDTO> MapDays(
            List<RoomAvailabilityInfoDTO> data,
            int roomID,
            DateTime startDate,
            DateTime endDate)
        {
            Dictionary<DateTime, DayStatusInfoDTO> days =
                new Dictionary<DateTime, DayStatusInfoDTO>();

            for (
                DateTime day = startDate.Date;
                day <= endDate.Date;
                day = day.AddDays(1)
            )
            {
                RoomAvailabilityInfoDTO reservation = null;
                string roomStatus = "Available";

                foreach (RoomAvailabilityInfoDTO item in data)
                {
                    if (item.RoomID != roomID)
                        continue;

                    roomStatus = item.RoomCurrentStatus;

                    if (
                        item.CheckInDate.HasValue &&
                        item.CheckOutDate.HasValue &&
                        day >= item.CheckInDate.Value.Date &&
                        day < item.CheckOutDate.Value.Date
                    )
                    {
                        reservation = item;
                        break;
                    }
                }

                DayStatusInfoDTO dayInfo =
                    new DayStatusInfoDTO();

                if (reservation != null)
                {
                    dayInfo.Status = "Reserved";
                    dayInfo.GuestName =
                        reservation.GuestName;

                    dayInfo.ReservationID =
                        reservation.ReservationID;
                }
                else
                {
                    dayInfo.Status = roomStatus;
                    dayInfo.GuestName = "";
                    dayInfo.ReservationID = null;
                }

                days.Add(day, dayInfo);
            }

            return days;
        }
    }
}