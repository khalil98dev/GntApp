using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;
using static DTO_s.ArticlesDTO;

namespace DAL_Core
{
    static public class clsStockLocationsData
    {
        static public int AddNewStockLocations(StockLocationsDTO.Add newItem)
        {
            int newID = -1;
            string query = "SP_AddNewStockLocation";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
 
                    command.Parameters.AddWithValue("@LocationName", newItem.name);
                    command.Parameters.AddWithValue("@Description", newItem.description);
                    command.Parameters.AddWithValue("@LocationType", newItem.locationType);
                    if(newItem.createdByUserID == 0 || newItem.createdByUserID ==-1 || newItem.createdByUserID == null)
                        command.Parameters.AddWithValue("@CreatedByUserID", 1);
                    else 
                        command.Parameters.AddWithValue("@CreatedByUserID", newItem.createdByUserID);
             
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int id))
                            newID = id;
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }
            }
            return newID;
        }

        static public bool UpdateStockLocations(StockLocationsDTO.Update updatedItem)
        {
            bool success = false;
            string query = "SP_UpdateStockLocation";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                   
                    command.Parameters.AddWithValue("@LocationID", updatedItem.locationID);
                    command.Parameters.AddWithValue("@LocationName", updatedItem.name);
                    command.Parameters.AddWithValue("@Description", updatedItem.description);
                    command.Parameters.AddWithValue("@LocationType", updatedItem.locationType);
                    command.Parameters.AddWithValue("@UpdatedByUserID", updatedItem.updatedByUserID);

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

        static public bool DeleteStockLocations(int LocationID)
        {
            bool success = false;
            string query = "SP_DeleteStockLocation";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@LocationID", LocationID);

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

        static public StockLocationsDTO GetStockLocationsByID(int LocationID)
        {
            StockLocationsDTO item = null;
            string query = "SP_GetStockLocationByID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@LocationID", LocationID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new StockLocationsDTO
                                (
                                    LocationID,
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["LocationType"] == DBNull.Value ? (byte)0 : Convert.ToByte(reader["LocationType"]),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
                                    reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"])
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

        static public List<StockLocationsDTO> GetAllStockLocationss()
        {
            List<StockLocationsDTO> list = new List<StockLocationsDTO>();
            string query = "SP_GetAllStockLocation";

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
                                var item = new StockLocationsDTO
                                (
                                    reader["LocationID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["LocationID"]),
                                    reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString(),
                                    reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString(),
                                    reader["LocationType"] == DBNull.Value ? (byte)0 : Convert.ToByte(reader["LocationType"]),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
                                    reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"])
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
        static public List<ArticlesListDTO> GetStockBalancesByLocationID(int LocationID)
        {
            List<ArticlesListDTO> list = new List<ArticlesListDTO>();
            string query = "SP_GetStockBalanceInfoByLocationID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@LocationID", LocationID);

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

    }
}
