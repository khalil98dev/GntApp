using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsClientStoresData
    {
        static public int AddNewClientStores(ClientStoresDTO newItem)
        {
            int newID = -1;
            string query = "SP_AddNewClientStores";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ClientID", newItem.ClientID);
                    command.Parameters.AddWithValue("@StoreID", newItem.StoreID);
                    command.Parameters.AddWithValue("@Note", newItem.Note);
                    command.Parameters.AddWithValue("@CreateDate", newItem.CreateDate);
                    command.Parameters.AddWithValue("@CreatedByUserID", newItem.CreatedByUserID);
                    command.Parameters.AddWithValue("@UpdatedByUserID", newItem.UpdatedByUserID);
                    command.Parameters.AddWithValue("@IsDeleted", newItem.IsDeleted);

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

        static public bool UpdateClientStores(ClientStoresDTO updatedItem)
        {
            bool success = false;
            string query = "SP_UpdateClientStores";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ClientStoreID", updatedItem.ClientStoreID);
                    command.Parameters.AddWithValue("@ClientID", updatedItem.ClientID);
                    command.Parameters.AddWithValue("@StoreID", updatedItem.StoreID);
                    command.Parameters.AddWithValue("@Note", updatedItem.Note); 
                    command.Parameters.AddWithValue("@UpdatedByUserID", updatedItem.UpdatedByUserID);
                    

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

        static public bool DeleteClientStores(int id)
        {
            bool success = false;
            string query = "SP_DeleteClientStores";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientStoreID", id);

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

        static public ClientStoresDTO GetClientStoresByID(int id)
        {
            ClientStoresDTO item = null;
            string query = "SP_GetClientStoresById";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new ClientStoresDTO
                                (
                                    reader["ClientStoreID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ClientStoreID"]),
                                    reader["ClientID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ClientID"]),
                                    reader["StoreID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StoreID"]),
                                    reader["Note"] == DBNull.Value ? string.Empty : reader["Note"].ToString(),
                                    reader["CreateDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["CreateDate"]),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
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

        static public List<ClientStoresDTO> GetAllClientStoress()
        {
            List<ClientStoresDTO> list = new List<ClientStoresDTO>();
            string query = "SP_GetAllClientStoress";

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
                                var item = new ClientStoresDTO
                                (
                                    reader["ClientStoreID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ClientStoreID"]),
                                    reader["ClientID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ClientID"]),
                                    reader["StoreID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StoreID"]),
                                    reader["Note"] == DBNull.Value ? string.Empty : reader["Note"].ToString(),
                                    reader["CreateDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["CreateDate"]),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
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
    }
}
