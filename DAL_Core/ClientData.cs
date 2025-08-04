using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_s;
using Microsoft.Data.SqlClient;
using static DTO_s.clsClientDto;

namespace DAL_Core
{
    public class ClientData
    {
        public static int AddNewClient(clsClientDto.CreateClientDTO NewClient)
        {
            int ClientID = -1; 

            string Query = "SP_AddNewClient";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@PersonID", NewClient.PersonID);
                    Command.Parameters.AddWithValue("@CityID", NewClient.CityID);
                    Command.Parameters.AddWithValue("@CommercialNumber", NewClient.CommercialNumber);
                    Command.Parameters.AddWithValue("@Sold", NewClient.Sold);
                    Command.Parameters.AddWithValue("@Debt", NewClient.Debt);
                    Command.Parameters.Add("@Rate", SqlDbType.TinyInt).Value = (byte)NewClient.Rate;
                    Command.Parameters.AddWithValue("@CreatedByUserID", NewClient.CreatedByUserID);
                    Command.Parameters.AddWithValue("@DelegateID", NewClient.DelegateID);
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

        public static bool UpdateClient(UpdateClientDTO UpdateClient)
        {
            bool IsUpdated = false;

            string Query = "SP_UpdateClient";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ClientID", UpdateClient.ClientID);
                    Command.Parameters.AddWithValue("@CityID", UpdateClient.CityID);
                    Command.Parameters.AddWithValue("@CommercialNumber", UpdateClient.CommercilaNumber);
                    Command.Parameters.AddWithValue("@UpdatedByUserID", UpdateClient.UpdateByUserID);
                    Command.Parameters.AddWithValue("@DelegateID", UpdateClient.DelegateID);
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

        public static bool UpdateClientSold(int ClientID, double Sold, int UpdateByUserID)
        {
            bool IsUpdated = false;

            string Query = "SP_UpdateSOld";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ClientID", ClientID);
                    Command.Parameters.AddWithValue("@Sold", Sold);
                    Command.Parameters.AddWithValue("@UpdatedByUserID", UpdateByUserID);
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

        public static bool UpdateClientDebt(int ClientID, double Debt, int UpdateByUserID)
        {
            bool IsUpdated = false;

            string Query = "SP_UpdateDebts";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ClientID", ClientID);
                    Command.Parameters.AddWithValue("@Debts", Debt);
                    Command.Parameters.AddWithValue("@UpdatedByUserID", UpdateByUserID);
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

        public static bool SetClientInactive(int ClientID, int UpdateByUserID)
        {
            bool IsUpdated = false;

            string Query = "SP_SetClientInActive";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ClientID", ClientID);
                    Command.Parameters.AddWithValue("@UpdatedByUserID", UpdateByUserID);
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

        public static bool SetClientActive(int ClientID, int UpdateByUserID)
        {
            bool IsUpdated = false;

            string Query = "SP_SetClientActive";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ClientID", ClientID);
                    Command.Parameters.AddWithValue("@UpdatedByUserID", UpdateByUserID);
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

        public static bool DeleteClient(int ClientID)
        {
            bool IsDeleted = false;

            string Query = "SP_DeleteClient";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ClientID", ClientID);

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

        public static List<clsClientDto> GetAllClients()
        {
            List<clsClientDto> ListOfPeople = new List<clsClientDto>();

            string Query = "Sp_GetAllClients";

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
                            /*
 int ?CityID, string CommercialNumber, double? Sold, double ?Debt, 
            int? Rate, int? CreatedByUserID,int? UpdatedUserID)
                            */
                            //ClientID	PersonID	CityID	CommercialNumber	Sold	Debt	Rate
                            //IsActive	IsDeleted	
                            //CreatedByUserID	UpdatedByUserID
                            clsClientDto Client = new clsClientDto(
                             reader.GetInt32(reader.GetOrdinal("ClientID")),
                             reader.GetInt32(reader.GetOrdinal("PersonID")),
                             reader.GetInt32(reader.GetOrdinal("CityID")),
                             reader.GetString(reader.GetOrdinal("CommercialNumber")),
                             reader.GetDouble(reader.GetOrdinal("Sold")),
                             reader.GetDouble(reader.GetOrdinal("Debt")),
                             reader.GetInt32(reader.GetOrdinal("Rate")),
                             reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                             reader.GetInt32(reader.GetOrdinal("UpdatedByUserID")),
                             reader.GetInt32(reader.GetOrdinal("DelegateID")),
                             reader["Location"] == DBNull.Value ? "null" : reader["Location"].ToString(),
                             reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"])
                                );
                            ListOfPeople.Add(Client);
                        }



                    }
                    catch (Exception ex) { }


                }


                return ListOfPeople;
            }
        }

        public static List<ClientSimpleRecordDTO> GetSimpleClientData()
        {
            List<ClientSimpleRecordDTO> ListOfPeople = new List<ClientSimpleRecordDTO>();

            string Query = "SP_GetClientsInformation";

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
                             ClientSimpleRecordDTO Client = new ClientSimpleRecordDTO(
                             Convert.ToInt32(reader["ClientID"]),
                             reader["FullName"] == DBNull.Value? " ": reader.GetString(reader.GetOrdinal("FullName")),
                             reader["Wilaya"] == DBNull.Value? " ": reader.GetString(reader.GetOrdinal("Wilaya")),
                             reader["City"] == DBNull.Value? " ": reader.GetString(reader.GetOrdinal("City")),
                             reader["AllPhones"] == DBNull.Value ? " ": reader.GetString(reader.GetOrdinal("AllPhones")),
                             reader["DelegateID"] == DBNull.Value ? -1 : Convert.ToInt32(reader["DelegateID"]),
                             reader["Location"] == DBNull.Value ? "null" : reader["Location"].ToString()
                             );

                            ListOfPeople.Add(Client);
                        }
                    }
                    catch (Exception ex) { }

                }
                return ListOfPeople;
            }
        }

        public static clsClientDto GetClientByClinetID(int ClientID)
        {

            clsClientDto FoundClient = null;

            string Query = "SP_GetClientByID";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ClientID", ClientID);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                          
                            
                            FoundClient = new clsClientDto
                                (ClientID,
                                 reader.GetInt32(reader.GetOrdinal("PersonID")),
                                 reader["CityID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CityID"]),
                                 (reader["CommercialNumber"] == DBNull.Value ? "-" : reader["CommercialNumber"].ToString()) ?? "-",
                                 reader["Sold"] == DBNull.Value ? 0 : Convert.ToDouble(reader["Sold"]),
                                 reader["Debt"] == DBNull.Value ? 0 : Convert.ToDouble(reader["Debt"]),
                                 reader["Rate"] == DBNull.Value ? 0 : Convert.ToByte(reader["Rate"]),
                                 reader["CreatedByUserID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                                 reader["UpdatedByUserID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("UpdatedByUserID")),
                                 reader["DelegateID"] == DBNull.Value ? -1: reader.GetInt32(reader.GetOrdinal("DelegateID")),
                                 reader["Location"] == DBNull.Value ? "null" : reader["Location"].ToString(),
                                 reader["IsActive"]==DBNull.Value ? false: Convert.ToBoolean(reader["IsActive"])
                                );

                        }

                    }
                    catch (Exception ex) { }
                 

                }


                return FoundClient;
            }
        }

        public static List<ClientSimpleRecordDTO> GetClientsByDelegateID(int DelegateID)
        {

            List<ClientSimpleRecordDTO> FoundClient = new List<ClientSimpleRecordDTO>();

            string Query = "Sp_GetClientsPerDelegate";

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
                            ClientSimpleRecordDTO Client = new ClientSimpleRecordDTO
                               (reader["ClientID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("ClientID")),
                                reader.GetString(reader.GetOrdinal("FullName")),
                                reader.GetString(reader.GetOrdinal("Wilaya")),
                                reader.GetString(reader.GetOrdinal("City")),
                               (reader["AllPhones"] == DBNull.Value) ? " " : reader.GetString(reader.GetOrdinal("AllPhones")),
                                DelegateID,
                                reader["Location"] == DBNull.Value ? "null" : reader["Location"].ToString()

                                 );


                            FoundClient.Add(Client);
                        }



                    }
                    catch (Exception ex) { }


                }


                return FoundClient;
            }
        }

        public static List<SalesOverViewRecord> GetClientSalesOverView(int ClientID)
        {
            List<SalesOverViewRecord> SalesReport = new List<SalesOverViewRecord>() ; 


            string Query = "SP_SaleReportByClientID";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure   ;
                    Command.Parameters.AddWithValue("@ClientID", ClientID); 

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            //BillID	ClientID	FullName	BillDate	TotalAmount	PaidAmmount	RestAmmount
                           
                            SalesOverViewRecord SaleRecord = new SalesOverViewRecord
                               (
                                reader["BillID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("ClientID")),
                                reader["ClientID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("ClientID")),
                                reader["FullName"] ==DBNull.Value ? " ":reader.GetString(reader.GetOrdinal("FullName")),
                                reader["BillDate"] ==DBNull.Value ? DateTime.Now:reader.GetDateTime(reader.GetOrdinal("BillDate")),
                                reader["TotalAmount"] ==DBNull.Value ? -1:reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                                reader["PaidAmmount"] ==DBNull.Value ? -1:reader.GetDecimal(reader.GetOrdinal("PaidAmmount")),
                                reader["RestAmmount"] ==DBNull.Value ? -1:reader.GetDecimal(reader.GetOrdinal("RestAmmount"))
                               );
                            SalesReport.Add(SaleRecord);
                        }
                    }
                    catch (Exception ex) { }
                }
                return SalesReport;
            }
        } public static List<ClientRecordDto> GetClientRecords()
        {
            List<ClientRecordDto> FoundClient = new List<ClientRecordDto>();

            string Query = "select * from ClientRecord_View order by FullName Desc";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            //ClientID	FullName	Wilaya	City	AllPhones	DelegateName
                            ClientRecordDto Client = new ClientRecordDto
                               (reader["ClientID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("ClientID")),
                                reader["FullName"] ==DBNull.Value ? "":reader.GetString(reader.GetOrdinal("FullName")),
                                reader["Wilaya"] ==DBNull.Value ? "":reader.GetString(reader.GetOrdinal("Wilaya")),
                                reader["City"] == DBNull.Value ?"" : reader.GetString(reader.GetOrdinal("City")),
                               (reader["AllPhones"] == DBNull.Value) ? "N/A" : reader.GetString(reader.GetOrdinal("AllPhones")),
                               reader["DelegateName"] ==DBNull.Value ? "N/A" : reader["DelegateName"].ToString(),
                               reader["Location"] == DBNull.Value ? "null" : reader["Location"].ToString());
                            FoundClient.Add(Client);
                        }
                    }
                    catch (Exception ex) { }
                }
                return FoundClient;
            }
        }

    }
}
