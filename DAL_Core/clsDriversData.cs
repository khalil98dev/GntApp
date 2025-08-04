using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clsDriversData
    {
        static public int AddNewDrivers(DriversDTO newItem)
        {
            int newID = -1;
            string query = "SP_AddNewDrivers";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@LicenseDriverNumber", newItem.LicenseDriverNumber);
                    command.Parameters.AddWithValue("@EmployeeID", newItem.EmployeeID);
                    command.Parameters.AddWithValue("@DriverRole", newItem.DriverRole);
                    command.Parameters.AddWithValue("@CreatedByUserID", newItem.CreatedByUserID);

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

        static public bool UpdateDrivers(DriversDTO updatedItem)
        {
            bool success = false;
            string query = "SP_UpdateDrivers";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@DriverID", updatedItem.DriverID);
                    command.Parameters.AddWithValue("@LicenseDriverNumber", updatedItem.LicenseDriverNumber);
                    command.Parameters.AddWithValue("@EmployeeID", updatedItem.EmployeeID);
                    command.Parameters.AddWithValue("@DriverRole", updatedItem.DriverRole);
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

        static public bool DeleteDrivers(int id)
        {
            bool success = false;
            string query = "SP_DeleteDrivers";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DriverID", id);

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

        static public DriversDTO GetDriversByID(int id)
        {
            DriversDTO item = null;
            string query = "SP_GetDriversById";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DriverID", id);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new DriversDTO
                                (
                                    reader["DriverID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DriverID"]),
                                    reader["LicenseDriverNumber"] == DBNull.Value ? string.Empty : reader["LicenseDriverNumber"].ToString(),
                                    reader["EmployeeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["EmployeeID"]),
                                    reader["DriverRole"] == DBNull.Value ? false : Convert.ToBoolean(reader["DriverRole"]),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? -1 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"])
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

        static public List<DriversDTO> GetAllDriverss()
        {
            List<DriversDTO> list = new List<DriversDTO>();
            string query = "SP_GetAllDriverss";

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
                                var item = new DriversDTO
                                (
                                    reader["DriverID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DriverID"]),
                                    reader["LicenseDriverNumber"] == DBNull.Value ? string.Empty : reader["LicenseDriverNumber"].ToString(),
                                    reader["EmployeeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["EmployeeID"]),
                                    reader["DriverRole"] == DBNull.Value ? false : Convert.ToBoolean(reader["DriverRole"]),
                                    reader["CreatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CreatedByUserID"]),
                                    reader["UpdatedByUserID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["UpdatedByUserID"]),
                                    reader["IsActive"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsActive"])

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

        static public bool ActivateDriver(int DriverID)
        {
            bool success = false;
            string query = "SP_ActivateDriver";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DriverID", DriverID);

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

        static public bool DeactivateDriver(int DriverID)
        {
            bool success = false;
            string query = "SP_DeactivateDriver";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DriverID", DriverID);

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


    }
}
