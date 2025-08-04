using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_s;
using Microsoft.Data.SqlClient;

namespace DAL_Core
{
    static public class clsAlgeriaCityData
    {
        //Get all Cities 

        static public List<string> GetAllWilayas() 
        {
            List<string> AllWilaya = new List<string>();

            string Query = "SP_GetAllWilaya";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;


                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            string Wilaya = reader.GetString(reader.GetOrdinal("WilayaName")); 
                            AllWilaya.Add(Wilaya);
                        }



                    }
                    catch (Exception ex) { }


                }
            }
            return AllWilaya;

        }

        static public List<string> GetAllCitiesByWilayaCode(int WilayaCode)
        {
            List<string> AllCities = new List<string>();

            string Query = "SP_GetCommuneByWilayaCode";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@WilayaCode", WilayaCode);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            AllCities.Add(reader.GetString(reader.GetOrdinal("ComuneName")));
                        }

                    }
                    catch (Exception ex) { }


                }
            }
            return AllCities;

        }

        static public List<string> GetAllCitiesByWilayaName(string WilayaName)
        {
            List<string> AllCities = new List<string>();

            string Query = "SP_GetCommuneByWilayaName";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@WilayaName", WilayaName);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            AllCities.Add(reader.GetString(reader.GetOrdinal("ComuneName")));
                        }

                    }
                    catch (Exception ex) { }


                }
            }
            return AllCities;

        }

        static public int GetAllCityCodeByCityName(string CityName)
        {
            int CityCode = -1;

            string Query = "SP_GetCityIDByCityName";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@CityName", CityName);

                    try
                    {
                        Connection.Open();
                        object  Result = Command.ExecuteScalar();
                        
                        if(Result != null && int.TryParse(Result.ToString() ,out int ResultedID))
                        {
                            CityCode = ResultedID;
                        }



                    }
                    catch (Exception ex) { }


                }
            }
            return CityCode;

        }

        static public (string,string) GetWilayaAndCityNamesByCityID(int CityID)
        {
            bool IsFounded = false;
            string Query = "SP_GetCityAndWilayaByCityID";

            string City = "";
            string Wilaya = "";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@CityID", CityID);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();

                        while (reader.Read()) {
                            City= reader["City"].ToString();
                            Wilaya = reader["Wilaya"].ToString();
                        }


                    }
                    catch (Exception ex) { }


                }
            }

            return (Wilaya, City);



        }

        //exec SP_GetWilayaPersDelegateID 15

        public static List<AgeriaCitiesDTO> GetWilayaPerDelegate(int DelegateID) 
        {
            AgeriaCitiesDTO ResultWilaya = null;
            List<AgeriaCitiesDTO> ListWilaya = new List<AgeriaCitiesDTO>();

            string Query = "SP_GetWilayaPersDelegateID";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@DelID", DelegateID);

                    try
                    {
                        Connection.Open();
                        var rader = Command.ExecuteReader();

                        while (rader.Read())
                        {
                            

                            ResultWilaya = new AgeriaCitiesDTO(
                            rader["id"] == DBNull.Value ? -1 : Convert.ToInt32(rader["id"]),
                             rader["DelegateID"] == DBNull.Value ? -1 : Convert.ToInt32(rader["DelegateID"]),
                            rader["ComuneName"] == DBNull.Value ? "null" : rader["ComuneName"].ToString(),
                            rader["DairaName"] == DBNull.Value ? "null" : rader["DairaName"].ToString(),
                            rader["WilayaCode"] == DBNull.Value ? "null" : rader["WilayaCode"].ToString(),
                            rader["WilayaName"] == DBNull.Value ? "null" : rader["WilayaName"].ToString()

                           );

                            ListWilaya.Add(ResultWilaya);
                        }



                    }
                    catch (Exception ex) { }


                }
            }

            return ListWilaya;


        }

    }
}
