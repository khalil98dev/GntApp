using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;
using static EmployeesDTO;

namespace DAL_Core
{
    static public class clsEmployeesData
    {
        static public int AddNewEmployees(AddEmployeeDTO newItem)
        {
            int newID = -1;
            string query = "SP_AddNewEmployee";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PersonID", newItem.PersonID);
                    command.Parameters.AddWithValue("@JobTitle", newItem.JobTitle);
                    command.Parameters.AddWithValue("@CreateAt", newItem.CreatedAt);
                    command.Parameters.AddWithValue("@Salary", newItem.Salary);
                    command.Parameters.AddWithValue("@CreatedByUserID", newItem.CreatedByUserID);
                    command.Parameters.AddWithValue("@DepartementID", newItem.DepartementID);
                    command.Parameters.AddWithValue("@HiringDate", newItem.HiringDate);
                    command.Parameters.AddWithValue("@ManagerID", newItem.ManagerID);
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

        static public bool UpdateEmployees(EmployeesDTO updatedItem)
        {
            bool success = false;
            string query = "SP_UpdateEmployee";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@EmployeeID", updatedItem.EmployeeID);
                    command.Parameters.AddWithValue("@DepartementID", updatedItem.DepartementID);
                    command.Parameters.AddWithValue("@HiringDate", updatedItem.HiringDate);
                    command.Parameters.AddWithValue("@ManagerID", updatedItem.ManagerID);
                    command.Parameters.AddWithValue("@Salary", updatedItem.Salary);
                    command.Parameters.AddWithValue("@JobTitle", updatedItem.JobTitle);
                    command.Parameters.AddWithValue("@EmergencyCall", updatedItem.EmergencyContact);
                    command.Parameters.AddWithValue("@Status", updatedItem.Status);
                    command.Parameters.AddWithValue("@UpdatedByUSerID", updatedItem.UpdatedByUserID);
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

        static public bool DeleteEmployees(int id)
        {
            bool success = false;
            string query = "SP_DeleteEmployee";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@EmployeeID", id);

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

        static public EmployeesDTO GetEmployeesByID(int id)
        {
            EmployeesDTO item = null;
            string query = "SP_GetEmployeeByID";

            using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@EmployeeID", id);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                item = new EmployeesDTO
                                (
                                    reader["EmployeeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["EmployeeID"]),
                                    reader["PersonID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PersonID"]),
                                    reader["DepartementID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DepartementID"]),
                                    reader["HiringDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["HiringDate"]),
                                    reader["ManagerID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ManagerID"]),
                                    reader["Salary"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Salary"]),
                                    reader["JobTitle"] == DBNull.Value ? string.Empty : reader["JobTitle"].ToString(),
                                    reader["EmergencyContact"] == DBNull.Value ? string.Empty : reader["EmergencyContact"].ToString(),
                                    reader["Status"] == DBNull.Value ? false : Convert.ToBoolean(reader["Status"]),
                                    reader["CreatedAt"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["CreatedAt"]),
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

        static public List<EmployeesDTO> GetAllEmployeess()
        {
            List<EmployeesDTO> list = new List<EmployeesDTO>();
            string query = "SP_GetAllEmployeess";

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
                                var item = new EmployeesDTO
                                (
                                    reader["EmployeeID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["EmployeeID"]),
                                    reader["PersonID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PersonID"]),
                                    reader["DepartementID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DepartementID"]),
                                    reader["HiringDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["HiringDate"]),
                                    reader["ManagerID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ManagerID"]),
                                    reader["Salary"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Salary"]),
                                    reader["JobTitle"] == DBNull.Value ? string.Empty : reader["JobTitle"].ToString(),
                                    reader["EmergencyContact"] == DBNull.Value ? string.Empty : reader["EmergencyContact"].ToString(),
                                    reader["Status"] == DBNull.Value ? false : Convert.ToBoolean(reader["Status"]),
                                    reader["CreatedAt"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["CreatedAt"]),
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
