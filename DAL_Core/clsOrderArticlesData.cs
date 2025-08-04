using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;
using static DTO_s.ArticlesDTO;

namespace DAL_Core
{
    static public class clsOrderArticlesData
    {
        static public bool AddNewOrderArticles(OrderArticlesDTO newItem)
        {
            bool Added = false;
            string query = "SP_AddNewOrderArticle";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@OrderID", newItem.OrderID);
                    command.Parameters.AddWithValue("@ArticleID", newItem.ArticleID);
                    command.Parameters.AddWithValue("@Quantity", newItem.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", newItem.UnitPrice);
                    command.Parameters.AddWithValue("@Discount", newItem.Discount);

                    try
                    {
                        connection.Open();
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                            Added=true; 



                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return Added;
        }

        static public bool UpdateOrderArticles(OrderArticlesDTO updatedItem)
        {
            bool success = false;
            string query = "SP_UpdateOrderArticle";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    
                    command.Parameters.AddWithValue("@OrderID", updatedItem.OrderID);
                    command.Parameters.AddWithValue("@ArticleID", updatedItem.ArticleID);
                    command.Parameters.AddWithValue("@Quantity", updatedItem.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", updatedItem.UnitPrice);
                    command.Parameters.AddWithValue("@Discount", updatedItem.Discount);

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

        static public bool DeleteOrderArticles(int ArticleID,int OrderID)
        {
            bool success = false;
            string query = "SP_DeleteOrderArticle";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@OrderID", OrderID);
                    command.Parameters.AddWithValue("@ArticleID", ArticleID);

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

        static public OrderArticlesDTO GetOrderArticlesByID(int ArticleID, int OrderID)
        {
            OrderArticlesDTO item = null;
            string query = "SP_GetOrderArticle";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@OrderID", OrderID);
                    command.Parameters.AddWithValue("@ArticleID", ArticleID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new OrderArticlesDTO
                                (
                                    reader["OrderID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["OrderID"]),
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"]),
                                    reader["UnitPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["UnitPrice"]),
                                    reader["Discount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Discount"])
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

        static public List<OrderArticlesDTO> GetAllOrderArticlesByOrderID(int OrderID)
        {
            List<OrderArticlesDTO> list = new List<OrderArticlesDTO>();

            string query = "SP_GetOrderArticlesByOrderID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@OrderID",OrderID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                /*
                                    this.OrderID = orderID;
                                    this.ArticleID = articleID;
                                    this.Quantity = quantity;
                                    this.UnitPrice = unitPrice;
                                    this.Discount = discount;
                                */
                                var item = new OrderArticlesDTO
                                (
                                     reader["OrderID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["OrderID"]),
                                     reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                     reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"]),
                                     reader["UnitPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["UnitPrice"]),
                                     reader["Discount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Discount"])   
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

        static public List<OrderArticlesDTO> GetAllOrderArticles()
        {
            List<OrderArticlesDTO> list = new List<OrderArticlesDTO>();

            string query = "SP_GetOrderArticles";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
              

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                               
                                var item = new OrderArticlesDTO
                                (
                                     reader["OrderID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["OrderID"]),
                                     reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                     reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"]),
                                     reader["UnitPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["UnitPrice"]),
                                     reader["Discount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Discount"])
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

        static public List<ArticlesListDTO> GetArticlesByBillID(int BillID)
        {
            List<ArticlesListDTO> items = new List<ArticlesListDTO>();
            string query = "SP_GetArticlesByBillID";


            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BillID", BillID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                //BillID	ArticleID	ArticleCode	Name	
                                //Description	PurchasingPrice	Price	
                                //Quantity	FamilyName	CreatedByUserID	UpdatedByUserID

                                var item = new ArticlesListDTO
                                 (
                                     reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                     reader["FamilyName"] == DBNull.Value ? string.Empty : reader["FamilyName"].ToString(),
                                     reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                     reader["ArticleCode"] == DBNull.Value ? string.Empty : reader["ArticleCode"].ToString(),
                                     reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                     reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                                     reader["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"])
                                 );

                                items.Add(item);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return items;
        }



    }
}
