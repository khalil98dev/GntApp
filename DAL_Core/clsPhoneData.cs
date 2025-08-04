using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_s;
using Microsoft.Data.SqlClient;

namespace DAL_Core
{
    static public  class clsPhoneData
    {
        //Add new Phone 
        public static int AddNewPhone(int PersonID,string PhoneNumber)
        {


            string Query = "SP_AddNewPhone";
            int NewPhoneID = -1; 

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PersonID", PersonID);
                    Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                   




                    try
                    {
                        Connection.Open();
                        object result = Command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int resultedID))
                        {
                            NewPhoneID = resultedID;
                        }



                    }
                    catch (Exception ex) { }


                }


                return NewPhoneID;
            }
        }

        public static bool UpdatePhone(int PhoneID,string NewPhone)
        {


            string Query = "SP_UpdatePhone";
            bool IsUpdated = false;

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PhoneID", PhoneID);
                    Command.Parameters.AddWithValue("@PhoneNewNumber", NewPhone);

                    try
                    {
                        Connection.Open();
                        int result = Command.ExecuteNonQuery();
                        if (result >0)
                        {
                            IsUpdated = true;
                        }



                    }
                    catch (Exception ex) { }


                }


                return IsUpdated;
            }
        }

        public static PhoneDTO GetPhoneByID(int PhoneID)
        {
            string Query = "SP_GetPhoneByID";
            PhoneDTO Phone = new PhoneDTO();

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PhoneID", PhoneID);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read()) {
                            //PhoneID	PhoneNumber	PersonID	ProviderCode	Provider
                            Phone = new PhoneDTO(
                                                 PhoneID,
                                                 reader.GetInt32(reader.GetOrdinal("PersonID")),
                                                 reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                                 reader.GetString(reader.GetOrdinal("Provider")),
                                                 reader.GetString(reader.GetOrdinal("ProviderCode"))
                            );
                        }



                    }
                    catch (Exception ex) { }


                }


                return Phone;
            }
        }

        public static List<PhoneDTO> GetPhoneListByPersonID(int PersonID)
        {
            string Query = "SP_GetPersonPhones";
            List<PhoneDTO> Phones = new List<PhoneDTO>();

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

                            PhoneDTO Phone = new PhoneDTO(
                                                 reader.GetInt32(reader.GetOrdinal("PhoneID")),
                                                 PersonID,
                                                 reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                                 reader.GetString(reader.GetOrdinal("Provider")),
                                                 reader.GetString(reader.GetOrdinal("ProviderCode"))
                            );

                            Phones.Add(Phone);
                        }



                    }
                    catch (Exception ex) { }


                }


                return Phones;
            }
        }

        public static bool DeletePhone(int PhoneID)
        {
            string Query = "SP_DeletePhone";
            bool IsDeleted = false;

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PhoneID", PhoneID);
                  
                    try
                    {
                        Connection.Open();
                        int result = Command.ExecuteNonQuery();
                        if (result >0 )
                        {
                            IsDeleted = true;
                        }



                    }
                    catch (Exception ex) { }


                }


                return IsDeleted;
            }
        }



    }
}
