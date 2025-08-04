using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;
using static DTO_s.ArticlesDTO;
using System.Runtime.Intrinsics.Arm;

namespace DAL_Core
{
    static public class clsStockBalanceData
    {
        static public bool AddNewStockBalance(StockBalanceDTO newItem)
        {
            bool Added =false;
            string query = "SP_AddStockBalance";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ArticleID", newItem.ArticleID);
                    command.Parameters.AddWithValue("@LocationID", newItem.LocationID);
                    command.Parameters.AddWithValue("@Quantity", newItem.Quantity);

                    try
                    {
                        connection.Open();
                        int result = command.ExecuteNonQuery();
                        Added = result > 0; 
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return Added;
        }

        static public bool UpdateStockBalance(StockBalanceDTO updatedItem)
        {
            bool success = false;
            string query = "SP_UpdateStockBalance";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ArticleID", updatedItem.ArticleID);
                    command.Parameters.AddWithValue("@LocationID", updatedItem.LocationID);
                    command.Parameters.AddWithValue("@Quantity", updatedItem.Quantity);

                    try
                    {
                        connection.Open();
                        int rows = command.ExecuteNonQuery();
                        success = rows > 0;
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return success;
        }

        static public bool DeleteStockBalance(int id)
        {
            bool success = false;
            string query = "SP_DeleteStockBalance";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);

                    try
                    {
                        connection.Open();
                        int rows = command.ExecuteNonQuery();
                        success = rows > 0;
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return success;
        }

        static public StockBalanceDTO GetStockBalanceByID(int LocationId)
        {
            StockBalanceDTO item = null;
            string query = "SP_GetStockBalanceByLocationID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@LocationID", LocationId);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new StockBalanceDTO
                                (
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["LocationID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["LocationID"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"])
                                );
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return item;
        }

        static public List<ArticlesListDTO> GetStockBalancesByDelegateID(int DelegateID)
        {
            List<ArticlesListDTO> list = new List<ArticlesListDTO>();
            string query = "SP_GetStockBalanceInfoByDelegateID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DelegateID", DelegateID);
                    
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //ArticleID	FamilyName	ArticleName	ArticleCode	Description	Price	Quantity
                                


                                var item = new ArticlesListDTO
                                (
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["FamilyName"] == DBNull.Value ? string.Empty : reader["FamilyName"].ToString(),
                                    reader["ArticleName"] == DBNull.Value ? string.Empty : reader["ArticleName"].ToString(),
                                    reader["ArticleCode"] == DBNull.Value ? string.Empty : reader["ArticleCode"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"])
                                );
                                list.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return list;
        }

        //SP_InsertListArticlesToStockBalance

        static public bool InsertDataToStock(int LocationID,SortedList<int,int> Articles)
        {
            bool Added = false;
            string query = "SP_InsertListArticlesToStockBalance";


            DataTable tvpTable = new DataTable();
            tvpTable.Columns.Add("Quantity", typeof(int));
            tvpTable.Columns.Add("ArticleID", typeof(int));

            // Fill the DataTable with data from the SortedList
            foreach (var item in Articles)
            {
                int articleId = item.Key; // Or map from string to int some other way
                int quantity = item.Value;

                tvpTable.Rows.Add(quantity, articleId);
            }

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
              
                    command.Parameters.AddWithValue("@LocationID", LocationID);
                    
                    SqlParameter tvpParam = command.Parameters.AddWithValue("@Articles", tvpTable);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "ArticleTVP";

                    try
                    {
                        connection.Open();
                        int result = command.ExecuteNonQuery();
                        Added = result > 0;
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return Added;
        }

    }
}
