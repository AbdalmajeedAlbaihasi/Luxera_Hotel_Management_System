using Microsoft.Data.SqlClient;
using System.Data;
using HMSShared.DTOs.Nationalities;

namespace HMSDataAccessLayer
{
    public class clsNationalitiesData
    {
        public static List<NationalityListDTO> GetAllNationalities()
        {
            var list = new List<NationalityListDTO>();

            using (SqlConnection con =
                new SqlConnection(DBConnection._connectionString))
            {
                using (SqlCommand cmd =
                    new SqlCommand("SP_GetAllNationalities", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new NationalityListDTO(
                                reader.GetInt32(
                                    reader.GetOrdinal("NationalityID")),

                                reader.GetString(
                                    reader.GetOrdinal("NationalityName"))
                            ));
                        }
                    }
                }
            }

            return list;
        }


        public static NationalityListDTO GetNationalityByID(
            int nationalityID)
        {
            using (SqlConnection con =
                new SqlConnection(DBConnection._connectionString))
            {
                using (SqlCommand cmd =
                    new SqlCommand("SP_GetNationalityByID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@NationalityID",
                        nationalityID);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new NationalityListDTO(
                                reader.GetInt32(
                                    reader.GetOrdinal("NationalityID")),

                                reader.GetString(
                                    reader.GetOrdinal("NationalityName"))
                            );
                        }
                    }
                }
            }

            return null;
        }
    }
}