using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_s;
using Microsoft.Data.SqlClient;
using static DTO_s.DelegateDTO;

namespace DAL_Core
{
    static public class clsDelegateData
    {
        public static int AddNewDelegate(AddNewDelegateDTO NewDelegate)
        {
            int ClientID = -1;

            string Query = "SP_AddNewDelegate";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@EmployeeID", NewDelegate.EmployeeID);
                    Command.Parameters.AddWithValue("@DelCode", NewDelegate.DelCode);

                    try
                    {
                        Connection.Open();
                        object result = Command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int resultedID))
                        {
                            ClientID = resultedID;
                        }

                    }
                    catch (Exception ex) { }
                }
                return ClientID;
            }
        }
        public static bool UpdateDelegate(UpdateDelegateDTO UpdateDelegate)
        {
            bool IsUpdated = false;

            string Query = "SP_UpdateDelegate";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DelegateID", UpdateDelegate.DelegateID);
                    Command.Parameters.AddWithValue("@DelCode", UpdateDelegate.DelCode);
                    try
                    {
                        Connection.Open();
                        int result = Command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            IsUpdated = true;
                        }
                    }
                    catch (Exception ex) { }
                }
                return IsUpdated;
            }
        }
        public static bool DeleteDelegate(int DelegateID)
        {
            bool IsDeleted = false;

            string Query = "SP_DeleteDelegate";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DelegateID", DelegateID);

                    try
                    {
                        Connection.Open();
                        int result = Command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            IsDeleted = true;
                        }
                    }
                    catch (Exception ex) { }
                }


                return IsDeleted;
            }
        }
        public static List<DelegateInformationsDTO> GetAllDelegates()
        {
            List<DelegateInformationsDTO> ListOfDelegates = new List<DelegateInformationsDTO>();

            string Query = "SP_GetDelegateInformations";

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
                            DelegateInformationsDTO Delegate = new DelegateInformationsDTO(
                                          reader.GetInt32(reader.GetOrdinal("DelegateID")),
                                          reader.GetString(reader.GetOrdinal("DelCode")),
                                          reader.GetString(reader.GetOrdinal("Status")),
                                          reader.GetString(reader.GetOrdinal("FullName")),
                                          reader["Manager"] == DBNull.Value ? "-" : reader["Manager"].ToString(),
                                          reader["StockLocationID"] == DBNull.Value ? (int) 0 : Convert.ToInt32(reader["StockLocationID"]));  

                            ListOfDelegates.Add(Delegate);
                        }

                    }
                    catch (Exception ex) { }

                }
                return ListOfDelegates;
            }
        }
        public static DelegateDTO GetDelegateByID(int DelegateID)
        {

            DelegateDTO FoundClient = null;

            string Query = "SP_GetDelegateByID";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DelegateID", DelegateID);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                           
                          
                            FoundClient = new DelegateDTO(
                                reader.GetInt32(reader.GetOrdinal("DelegateID")),
                                reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                                reader.GetString(reader.GetOrdinal("DelCode")),
                                reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                (reader["StockLocationID"] == DBNull.Value) ? -1 : reader.GetInt32(reader.GetOrdinal("StockLocationID")));
                        }


                    }
                    catch (Exception ex) { }


                }


                return FoundClient;
            }
        }
        public static bool ActivateDelegate(int DelegateID)
        {
            bool IsDeleted = false;

            string Query = "SP_SetDelegateActive";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DelegateID", DelegateID);

                    try
                    {
                        Connection.Open();
                        int result = Command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            IsDeleted = true;
                        }
                    }
                    catch (Exception ex) { }
                }


                return IsDeleted;
            }
        }
        public static bool DeactivateDelegate(int DelegateID)
        {
            bool IsDeleted = false;

            string Query = "SP_SetDelegateDeactive";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DelegateID", DelegateID);

                    try
                    {
                        Connection.Open();
                        int result = Command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            IsDeleted = true;
                        }
                    }
                    catch (Exception ex) { }
                }


                return IsDeleted;
            }
        }
        public static PeopleDTO GetPersonByDelegateID(int DelegateID)
        {
            bool Found = false;

            PeopleDTO FoundPerson = new PeopleDTO();

            string Query = "SP_GetPersonDetailsByDelegateID";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DelegateID", DelegateID);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            FoundPerson = new PeopleDTO(
                           reader.GetInt32(reader.GetOrdinal("PersonID")),
                            reader.GetString(reader.GetOrdinal("Firstname")),
                            reader.GetString(reader.GetOrdinal("Lastname")),

                            reader["DateOfBirth"] == DBNull.Value ? DateTime.Now: reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                            reader["NationalNumber"] == DBNull.Value ? "-": reader.GetString(reader.GetOrdinal("NationalNumber")),
                            reader["CityID"] == DBNull.Value ? 1 :reader.GetInt32(reader.GetOrdinal("CityID")),
                            reader["Address"] == DBNull.Value ? "-":reader.GetString(reader.GetOrdinal("Address")),
                            reader["Email"] == DBNull.Value ?  "-":reader.GetString(reader.GetOrdinal("Email")),
                            reader["PicPath"] == DBNull.Value ? "-": reader.GetString(reader.GetOrdinal("PicPath")),


                            (reader.GetString(reader.GetOrdinal("Gender")) == "1") ? true : false,


                            reader.GetBoolean(reader.GetOrdinal("IsDeleted"))

                                );

                        }
                    }
                    catch (Exception ex) { }

                }


                return FoundPerson;
            }
        }
        public static DelegateInformationsDTO GetDelegateInformations(int DelegateID)
        {
            DelegateInformationsDTO ListOfDelegates = new DelegateInformationsDTO(-1,"","","","",-1);

            string Query = "SP_GetDelegateInformationsByID";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DelegateID", DelegateID);
                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            ListOfDelegates = new DelegateInformationsDTO(
                                          reader.GetInt32(reader.GetOrdinal("DelegateID")),
                                          reader.GetString(reader.GetOrdinal("DelCode")),
                                          reader.GetString(reader.GetOrdinal("Status")),
                                          reader.GetString(reader.GetOrdinal("FullName")),
                                          reader["Manager"] == DBNull.Value ? "-" : reader["Manager"].ToString(),
                                          reader["StockLocationID"] == DBNull.Value ? (int)0 : Convert.ToInt32(reader["StockLocationID"]));

                        }

                    }
                    catch (Exception ex) { }

                }
                return ListOfDelegates;
            }
        }

        public static DelegateDTO GetDelegateByPersonID(int PersonID)
        {

            DelegateDTO FoundClient = null;

            string Query = "SP_GetDelegetePerPersonID";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            FoundClient = new DelegateDTO(
                                reader.GetInt32(reader.GetOrdinal("DelegateID")),
                                reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                                reader.GetString(reader.GetOrdinal("DelCode")),
                                reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                reader.GetInt32(reader.GetOrdinal("StockLocationID")));

                        }


                    }
                    catch (Exception ex) { }


                }


                return FoundClient;
            }
        }

        public static DelegateDTO GetDelegateBy(int PersonID)
        {

            DelegateDTO FoundClient = null;

            string Query = "SP_GetDelegetePerPersonID";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            FoundClient = new DelegateDTO(
                                reader.GetInt32(reader.GetOrdinal("DelegateID")),
                                reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                                reader.GetString(reader.GetOrdinal("DelCode")),
                                reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                reader.GetInt32(reader.GetOrdinal("StockLocationID")));

                        }


                    }
                    catch (Exception ex) { }


                }


                return FoundClient;
            }
        }

        public static int GetDelegateIDByDelegateCode(string DelegateCode)
        {

            int DelegateID = -1;

            string Query = @"select D.DelegateID from Delegates D 
                             where DelCode = @DelegateCode";


            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {

                    Command.Parameters.AddWithValue("@DelegateCode", DelegateCode);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            DelegateID =
                                reader.GetInt32(reader.GetOrdinal("DelegateID")); 
                      
                        }


                    }
                    catch (Exception ex) { }


                }


                return DelegateID;
            }
        }

    }
}
