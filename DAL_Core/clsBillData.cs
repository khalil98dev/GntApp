using System;
using System.Data;
using System.Text.RegularExpressions;
using DTO_s;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using static Azure.Core.HttpHeader;
using static DTO_s.BillsDTO;

namespace DAL_Core
{
    static public class clsBillData
    {
        static private DataTable CreateArticleDataTable(List<BillsDTO.OrderArticleType> articles)
        {
            DataTable table = new DataTable();

            // Define columns based on your OrderArticleType structure
            // Adjust these columns to match your TVP definition
            table.Columns.Add("ArticleID", typeof(int));
            table.Columns.Add("Quantity", typeof(int));
            table.Columns.Add("UnitPrice", typeof(double));
            table.Columns.Add("Discount", typeof(decimal));
            table.Columns.Add("TTCPrice", typeof(double));
            // Add other columns as needed

            // Populate the DataTable
            foreach (var article in articles)
            {
                DataRow row = table.NewRow();
                row["ArticleID"] = article.ArticleID;
                row["Quantity"] = article.Quantity;
                row["UnitPrice"] = article.unitPrice;
                row["Discount"] = article.Discount;
                row["TTCPrice"] = article.TTCPrice;
                // Set other column values as needed

                table.Rows.Add(row);
            }

            return table;
        }

        static public int AddNewBill(BillsDTO.CreateBillDTO NewBill)
        {
            int BillID = -1;
            string Query = "SP_CreateBill";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BillType", NewBill.BillType);
                    Command.Parameters.AddWithValue("@PaidAmmount", NewBill.PaidAmmount);
                    Command.Parameters.AddWithValue("@RestAmmount", NewBill.RestAmmount);
                    if (NewBill.Notes == string.Empty || NewBill.Notes == null)
                    {
                        Command.Parameters.AddWithValue("@Notes", DBNull.Value);
                    }
                    else
                        Command.Parameters.AddWithValue("@Notes", NewBill.Notes);


                    Command.Parameters.AddWithValue("@CreatedByUserID", NewBill.CreatedByUserID);
                    Command.Parameters.AddWithValue("@ClientID", NewBill.ClientID);
                    Command.Parameters.AddWithValue("@DelegateID", NewBill.DelegateID);


                    if (NewBill.StoreID == 0 || NewBill.StoreID == null)
                    {
                        Command.Parameters.AddWithValue("@StoreID", DBNull.Value);
                    }
                    else
                        Command.Parameters.AddWithValue("@StoreID", NewBill.StoreID);


                    DataTable articleTable = CreateArticleDataTable(NewBill.ListArticles);

                    // Add the TVP parameter
                    SqlParameter tvpParam = Command.Parameters.AddWithValue("@OrderArticles", articleTable);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "OrderArticleType"; 


                    try
                    {
                        Connection.Open();
                        object result = Command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int resultedID))
                        {
                            BillID = resultedID;
                        }

                    }
                    catch (Exception ex) { }
                }

                return BillID;
            }
        }

        static public bool UpdateBill(BillsDTO.UpdateBillDTO UpdatedBill)
        {
            bool IsBillID = false;
            string Query = "SP_UpdateBillWithArticles";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BillID", UpdatedBill.BillID);
                    Command.Parameters.AddWithValue("@BillType", UpdatedBill.BillType);
                    Command.Parameters.AddWithValue("@Status", UpdatedBill.Status);
                    Command.Parameters.AddWithValue("@PaidAmmount", UpdatedBill.PaidAmmount);
                    Command.Parameters.AddWithValue("@RestAmmount", UpdatedBill.RestAmmount);
                    Command.Parameters.AddWithValue("@Notes", UpdatedBill.Notes);
                   
                    Command.Parameters.AddWithValue("@UpdatedByUserID", 1);


                    DataTable articleTable = CreateArticleDataTable(UpdatedBill.ListArticles);

                    // Add the TVP parameter
                    SqlParameter tvpParam = Command.Parameters.AddWithValue("@OrderArticles", articleTable);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "OrderArticleType";

                    try
                    {
                        Connection.Open();
                        int result = Command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            IsBillID = true;
                        }
                    }
                    catch (Exception ex) { }
                }

                return IsBillID;
            }
        }

        public static bool DeleteBill(int BillID)
        {
            bool IsDeleted = false;

            string Query = "SP_DeleteBill";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BillID", BillID);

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


        public static bool CancellBill(int BillID)
        {
            bool IsDeleted = false;

            string Query = "SP_CencellBill";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BillID", BillID);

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

        public static bool ConfirmBill(int BillID)
        {
            bool IsDeleted = false;

            string Query = "SP_ConfirmeBill";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BillID", BillID);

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
        static public BillsDTO GetBillByID(int BillID)
        {
            BillsDTO BillInfo = new BillsDTO();

            string Query = "SP_GetBillById";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BillID", BillID);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                          
                            BillInfo = new BillsDTO
                                (BillID,
                                 reader.GetInt32(reader.GetOrdinal("OrderID")),
                                 reader.GetDateTime(reader.GetOrdinal("BillDate")),
                                 reader["TotalAmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["TotalAmount"]),
                                 reader["BillType"] == DBNull.Value ? (short)0 : Convert.ToInt16(reader["BillType"]),
                                 reader["Status"] == DBNull.Value ? (short)0 : Convert.ToInt16(reader["Status"]),
                                 reader["PaidAmmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["PaidAmmount"]),
                                 reader["RestAmmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["RestAmmount"]),
                                 reader["Notes"] == DBNull.Value ? "-" : Convert.ToString(reader["Notes"]),
                                 reader["CreatedByUserID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                                 reader["UpdatedByUserID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("UpdatedByUserID"))
                                );
                        }
                    }
                    catch (Exception ex) { }
                }
                return BillInfo;
            }

        }

        //static public BillsDTO.BillInfoDTO GetBillInformationsByID(int BillID)
        //{
        //    BillInfoDTO BillInfo = null;
        //    List<OrderArticleType> ListArticles = new List<OrderArticleType>();


        //    string Query = "SP_GetBillInformationsByID";

        //    using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand Command = new SqlCommand(Query, Connection))
        //        {
        //            Command.CommandType = CommandType.StoredProcedure;

        //            Command.Parameters.AddWithValue("@BillID", BillID);

        //            try
        //            {
        //                Connection.Open();
        //                SqlDataReader reader = Command.ExecuteReader();

        //                while (reader.Read())
        //                {
        //                    /*
        //                        ArticleID	Quantity	UnitPrice	Discount	TTCPrice
        //                    */
        //                    var ArticleDetails = new OrderArticleType(
        //                        Convert.ToInt32(reader["ArticleID"]),
        //                        Convert.ToInt32(reader["Quantity"]),
        //                        Convert.ToDouble(reader["UnitPrice"]),
        //                        Convert.ToDecimal(reader["Discount"]),
        //                        Convert.ToDouble(reader["TTCPrice"])
        //                        );

        //                    ListArticles.Add(ArticleDetails);
        //                }


        //                reader.NextResult();
        //                while (reader.Read())
        //                {
        //                    //BillType	PaidAmmount	RestAmmount	Notes	CreatedByUserID	ClientID	DelegateID	StoreID

        //                    //
        //                    BillInfo = new BillsDTO.BillInfoDTO
        //                    (
        //                        reader["BillType"] == DBNull.Value ? (short)0 : Convert.ToInt16(reader["BillType"]),
        //                        reader["PaidAmmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["PaidAmmount"]),
        //                        reader["RestAmmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["RestAmmount"]),
        //                        reader["Notes"] == DBNull.Value ? "-" : Convert.ToString(reader["Notes"]),
        //                        reader["CreatedByUserID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
        //                        reader["ClientID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("ClientID")),
        //                        reader["DelegateID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("DelegateID")),
        //                        reader["StoreID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("StoreID")),
        //                        ListArticles
        //                    );
        //                }
        //            }
        //            catch (Exception ex) { }
        //        }
        //        return BillInfo;
        //    }

        //}

        static public async Task<BillsDTO.BillInfoDTO> GetBillHeaderInformationsByID(int BillID)
        {
            BillInfoDTO BillInfo = null;

            string Query = "SP_GetBillHeaderInfoByID";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BillID", BillID);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                       
                        while (reader.Read())
                        {
                            //BillType	PaidAmmount	RestAmmount	Notes	CreatedByUserID	ClientID	DelegateID	StoreID

                            //
                            BillInfo = new BillInfoDTO
                            (
                                reader["BillID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["BillID"]),
                                reader["BillDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["BillDate"]),
                                reader["BillType"] == DBNull.Value ? "-" : reader["BillType"].ToString(),
                                reader["Status"] == DBNull.Value ? "-" : reader["Status"].ToString(),
                                reader["PaidAmmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["PaidAmmount"]),
                                reader["RestAmmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["RestAmmount"]),
                                reader["TotalAmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["RestAmmount"]),
                                reader["Notes"] == DBNull.Value ? "-" : Convert.ToString(reader["Notes"]),
                                reader["ClientName"] == DBNull.Value ? "-" : Convert.ToString(reader["ClientName"]),
                                reader["DelegateName"] == DBNull.Value ? "-" : Convert.ToString(reader["DelegateName"])

                            );
                        }
                    }
                    catch (Exception ex) { }
                }
                return BillInfo;
            }

        }
        static public async Task<List<BillsDTO.BillInfoDTO>> GetAllBills()
        {

            List<BillsDTO.BillInfoDTO> BillInfo = new List<BillInfoDTO>();
            
            string Query = "GetAllBills";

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

                            var Bill = new BillsDTO.BillInfoDTO
                            (
                            //BillID	BillDate	BilLType	Status	PaidAmmount	RestAmmount	TotalAmount	Notes	ClientName	DelegateName

                                reader["BillID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["BillID"]),
                                reader["BillDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["BillDate"]),
                                reader["BillType"] == DBNull.Value ? "-" : reader["BillType"].ToString(),
                                reader["Status"] == DBNull.Value ? "-" : reader["Status"].ToString(),
                                reader["PaidAmmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["PaidAmmount"]),
                                reader["RestAmmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["RestAmmount"]),
                                reader["TotalAmount"] == DBNull.Value ? 0 : Convert.ToDouble(reader["RestAmmount"]),
                                reader["Notes"] == DBNull.Value ? "-" : Convert.ToString(reader["Notes"]),
                                reader["ClientName"] == DBNull.Value ? "-" : reader["ClientName"].ToString(),
                                reader["DelegateName"] == DBNull.Value ? "-" : reader["DelegateName"].ToString()

                            );

                            BillInfo.Add(Bill);
                        }
                    }
                    catch (Exception ex) { }
                }
                return BillInfo;
            }
        }

        static public List<BillsDTO.BillHistory> GetBillsHistoryByDelegateID(int DelegateID)
        {
            List<BillsDTO.BillHistory> Bills = new List<BillsDTO.BillHistory>();

            string Query = "SP_GetBillsHistoryByDelegateID";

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
                            //BillID	OrderID	BillDate	
                            //
                            //BillHistory(int BillID,int ClientID,string ClientName,int DelegateID,DateTime IssueDate); 

                            BillsDTO.BillHistory BillInfo
                          = new BillsDTO.BillHistory
                                (reader.GetInt32(reader.GetOrdinal("BillID")),
                                 reader["ClientID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("ClientID")),
                                 reader["ClientName"] == DBNull.Value ? "-" : Convert.ToString(reader["ClientName"]),
                                 reader["DelegateID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("DelegateID")),
                                 reader.GetDateTime(reader.GetOrdinal("IssuedDate"))
                                );

                            Bills.Add(BillInfo);
                        }
                    }
                    catch (Exception ex) { }
                }


                return Bills;
            }

        }



    }
}
