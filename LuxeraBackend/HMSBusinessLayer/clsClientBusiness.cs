using HMSDataAccessLayer;
using HMSShared.DTOs.Client;

namespace HMSBusinessLayer
{
    public class clsClientsBusiness
    {
        public static List<ClientListDTO> GetAllClients()
        {
            return clsClientsData.GetAllClients();
        }


        public static ClientListDTO GetClientByID(int clientID)
        {
            if (clientID < 1)
                return null;

            return clsClientsData.GetClientByID(clientID);
        }


        public static List<ClientNameAndIDDTO> GetClientNamesAndIDs()
        {
            return clsClientsData.GetClientNamesAndIDs();
        }


        public static int AddClient(AddNewClientDTO dto)
        {
            if (dto == null)
                return -1;

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                return -1;

            if (string.IsNullOrWhiteSpace(dto.LastName))
                return -1;

            if (dto.NationalityID < 1)
                return -1;

            return clsClientsData.AddNewClient(dto);
        }


        public static bool UpdateClient(UpdateClientDTO dto)
        {
            if (dto == null)
                return false;

            if (dto.ClientID < 1)
                return false;

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                return false;

            if (string.IsNullOrWhiteSpace(dto.LastName))
                return false;

            if (dto.NationalityID < 1)
                return false;

            ClientListDTO client =
                clsClientsData.GetClientByID(dto.ClientID);

            if (client == null)
                return false;

            return clsClientsData.UpdateClient(dto);
        }


        public static bool DeleteClient(int clientID)
        {
            if (clientID < 1)
                return false;

            return clsClientsData.DeleteClient(clientID);
        }
    }
}