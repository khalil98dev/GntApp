using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsStockMovementData
    {
        static public int AddNewStockMovement(StockMovementDTO.Add newItem)
        {
            int newID = -1;
            string query = "SP_AddStockMovement";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    
                    command.Parameters.AddWithValue("@SourceLocationID", newItem.sourceLocationID);
                    command.Parameters.AddWithValue("@DestinationLocationID", newItem.destinationLocationID);
                    command.Parameters.AddWithValue("@MovementType", newItem.movementType);
                    command.Parameters.AddWithValue("@MovementDate", newItem.movementDate);
                    command.Parameters.AddWithValue("@Note", newItem.note);
                    command.Parameters.AddWithValue("@PerformedByUserID", newItem.performedByUserID);
                    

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

        static public bool UpdateStockMovement(StockMovementDTO.update updatedItem)
        {
            bool success = false;
            string query = "SP_UpdateStockMovement";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@MovementID", updatedItem.movementID);
                    command.Parameters.AddWithValue("@SourceLocationID", updatedItem.sourceLocationID);
                    command.Parameters.AddWithValue("@DestinationLocationID", updatedItem.destinationLocationID);
                    command.Parameters.AddWithValue("@MovementType", updatedItem.movementType);
                    command.Parameters.AddWithValue("@MovementDate", updatedItem.movementDate);
                    command.Parameters.AddWithValue("@Note", updatedItem.note);
                   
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

        static public bool DeleteStockMovement(int id)
        {
            bool success = false;
            string query = "SP_DeleteStockMovement";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MovementID", id);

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

        static public StockMovementDTO GetStockMovementByID(int id)
        {
            StockMovementDTO item = null;
            string query = "SP_GetStockMovementByID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MovementID", id);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new StockMovementDTO
                                (
                                    reader["MovementID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MovementID"]),
                                    reader["SourceLocationID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["SourceLocationID"]),
                                    reader["DestinationLocationID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DestinationLocationID"]),
                                    reader["MovementType"] == DBNull.Value ? (byte)0 : Convert.ToByte(reader["MovementType"]),
                                    reader["MovementDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["MovementDate"]),
                                    reader["Note"] == DBNull.Value ? string.Empty : reader["Note"].ToString(),
                                    reader["PerformedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PerformedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"])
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

        static public List<StockMovementDTO> GetAllStockMovements()
        {
            List<StockMovementDTO> list = new List<StockMovementDTO>();
            string query = "SP_GetAllStockMovements";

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
                                var item = new StockMovementDTO
                                (
                                    reader["MovementID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MovementID"]),
                                    reader["SourceLocationID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["SourceLocationID"]),
                                    reader["DestinationLocationID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DestinationLocationID"]),
                                    reader["MovementType"] == DBNull.Value ? (byte)0 : Convert.ToByte(reader["MovementType"]),
                                    reader["MovementDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["MovementDate"]),
                                    reader["Note"] == DBNull.Value ? string.Empty : reader["Note"].ToString(),
                                    reader["PerformedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PerformedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"])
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
