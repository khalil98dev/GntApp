using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsStoresData
    {
        //static public int AddNewStores(DTO_s.CreateStoresDTO newItem)
        //{
        //    int newID = -1;
        //    string query = "SP_AddNewStores";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@StoreID", newItem.StoreID);
        //            command.Parameters.AddWithValue("@StoreName", newItem.StoreName);
        //            command.Parameters.AddWithValue("@CityID", newItem.CityID);
        //            command.Parameters.AddWithValue("@Address", newItem.Address);
        //            command.Parameters.AddWithValue("@GpsPoint", newItem.GpsPoint);
        //            command.Parameters.AddWithValue("@OpeningTime", newItem.OpeningTime);
        //            command.Parameters.AddWithValue("@CloseTime", newItem.CloseTime);
        //            command.Parameters.AddWithValue("@CreatedByUserID", newItem.CreatedByUserID);
        //            command.Parameters.AddWithValue("@UpdatedByUserID", newItem.UpdatedByUserID);
        //            command.Parameters.AddWithValue("@IsActive", newItem.IsActive);
        //            command.Parameters.AddWithValue("@IsDeleted", newItem.IsDeleted);

        //            try
        //            {
        //                connection.Open();
        //                object result = command.ExecuteScalar();
        //                if (result != null && int.TryParse(result.ToString(), out int id))
        //                    newID = id;
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle exception
        //            }
        //        }
        //    }
        //    return newID;
        //}

        //static public bool UpdateStores(DTO_s.UpdateStoresDTO updatedItem)
        //{
        //    bool success = false;
        //    string query = "SP_UpdateStores";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@ID", updatedItem.ID);
        //            command.Parameters.AddWithValue("@StoreID", updatedItem.StoreID);
        //            command.Parameters.AddWithValue("@StoreName", updatedItem.StoreName);
        //            command.Parameters.AddWithValue("@CityID", updatedItem.CityID);
        //            command.Parameters.AddWithValue("@Address", updatedItem.Address);
        //            command.Parameters.AddWithValue("@GpsPoint", updatedItem.GpsPoint);
        //            command.Parameters.AddWithValue("@OpeningTime", updatedItem.OpeningTime);
        //            command.Parameters.AddWithValue("@CloseTime", updatedItem.CloseTime);
        //            command.Parameters.AddWithValue("@CreatedByUserID", updatedItem.CreatedByUserID);
        //            command.Parameters.AddWithValue("@UpdatedByUserID", updatedItem.UpdatedByUserID);
        //            command.Parameters.AddWithValue("@IsActive", updatedItem.IsActive);
        //            command.Parameters.AddWithValue("@IsDeleted", updatedItem.IsDeleted);

        //            try
        //            {
        //                connection.Open();
        //                int rows = command.ExecuteNonQuery();
        //                success = rows > 0;
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle exception
        //            }
        //        }
        //    }
        //    return success;
        //}

        //static public bool DeleteStores(int id)
        //{
        //    bool success = false;
        //    string query = "SP_DeleteStores";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;
        //            command.Parameters.AddWithValue("@ID", id);

        //            try
        //            {
        //                connection.Open();
        //                int rows = command.ExecuteNonQuery();
        //                success = rows > 0;
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle exception
        //            }
        //        }
        //    }
        //    return success;
        //}

        //static public DTO_s.StoresDTO GetStoresByID(int id)
        //{
        //    DTO_s.StoresDTO item = null;
        //    string query = "SP_GetStoresById";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;
        //            command.Parameters.AddWithValue("@ID", id);

        //            try
        //            {
        //                connection.Open();
        //                using (SqlDataReader reader = command.ExecuteReader())
        //                {
        //                    if (reader.Read())
        //                    {
        //                        item = new DTO_s.StoresDTO
        //                        (
        //                            reader["StoreID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StoreID"]),
        //                            reader["StoreName"] == DBNull.Value ? string.Empty : reader["StoreName"].ToString(),
        //                            reader["CityID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CityID"]),
        //                            reader["Address"] == DBNull.Value ? string.Empty : reader["Address"].ToString(),
        //                            reader["GpsPoint"] == DBNull.Value ? string.Empty : reader["GpsPoint"].ToString(),
        //                            reader["OpeningTime"] == DBNull.Value ? string.Empty : reader["OpeningTime"].ToString(),
        //                            reader["CloseTime"] == DBNull.Value ? string.Empty : reader["CloseTime"].ToString(),
        //                            reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
        //                            reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
        //                            reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
        //                            reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"])
        //                        );
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle exception
        //            }
        //        }
        //    }
        //    return item;
        //}

        //static public List<DTO_s.StoresDTO> GetAllStoress()
        //{
        //    List<DTO_s.StoresDTO> list = new List<DTO_s.StoresDTO>();
        //    string query = "SP_GetAllStoress";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            try
        //            {
        //                connection.Open();
        //                using (SqlDataReader reader = command.ExecuteReader())
        //                {
        //                    while (reader.Read())
        //                    {
        //                        var item = new DTO_s.StoresDTO
        //                        (
        //                            reader["StoreID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StoreID"]),
        //                            reader["StoreName"] == DBNull.Value ? string.Empty : reader["StoreName"].ToString(),
        //                            reader["CityID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CityID"]),
        //                            reader["Address"] == DBNull.Value ? string.Empty : reader["Address"].ToString(),
        //                            reader["GpsPoint"] == DBNull.Value ? string.Empty : reader["GpsPoint"].ToString(),
        //                            reader["OpeningTime"] == DBNull.Value ? string.Empty : reader["OpeningTime"].ToString(),
        //                            reader["CloseTime"] == DBNull.Value ? string.Empty : reader["CloseTime"].ToString(),
        //                            reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
        //                            reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
        //                            reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"]),
        //                            reader["IsDeleted"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsDeleted"])
        //                        );
        //                        list.Add(item);
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                // Handle exception
        //            }
        //        }
        //    }
        //    return list;
        //}
    }
}
