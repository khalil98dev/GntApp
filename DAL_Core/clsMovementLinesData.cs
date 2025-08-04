using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsMovementLinesData
    {
        static public int AddNewMovementLines(MovementLinesDTO newItem)
        {
            int newID = -1;
            string query = "SP_AddMovementLine";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@StockMovementID", newItem.StockMovementID);
                    command.Parameters.AddWithValue("@ArticleID", newItem.ArticleID);
                    command.Parameters.AddWithValue("@Quantity", newItem.Quantity);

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

        static public bool UpdateMovementLines(MovementLinesDTO updatedItem)
        {
            bool success = false;
            string query = "SP_UpdateMovementLine";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    
                    command.Parameters.AddWithValue("@MovementLineID", updatedItem.MovementLineID);
                    command.Parameters.AddWithValue("@ArticleID", updatedItem.ArticleID);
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

        static public bool DeleteMovementLines(int id)
        {
            bool success = false;
            string query = "SP_DeleteMovementLine";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MovementLineID", id);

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

        static public MovementLinesDTO GetMovementLinesByID(int MovementLineID)
        {
            MovementLinesDTO item = null;
            string query = "SP_GetMovementLinesByMovementID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MovementLineID", MovementLineID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new MovementLinesDTO
                                (
                                    reader["StockMovementID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["MovementLineID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MovementID"]),
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"]),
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

        static public List<MovementLinesDTO> GetAllMovementLiness()
        {
            List<MovementLinesDTO> list = new List<MovementLinesDTO>();
            string query = "SP_GetAllMovementLines";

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
                                var item = new MovementLinesDTO
                                (
                                    reader["StockMovementID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ArticleID"]),
                                    reader["MovementLineID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MovementID"]),
                                    reader["ArticleID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Quantity"]),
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
