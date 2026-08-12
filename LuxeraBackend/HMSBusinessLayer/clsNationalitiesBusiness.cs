using HMSDataAccessLayer;
using HMSShared.DTOs.Nationalities;

public class clsNationalitiesBusiness
{
    public static List<NationalityListDTO> GetAllNationalities()
    {
        return clsNationalitiesData.GetAllNationalities();
    }

    public static NationalityListDTO GetNationalityByID(int nationalityID)
    {
        if (nationalityID < 1)
            return null;

        return clsNationalitiesData.GetNationalityByID(nationalityID);
    }
}