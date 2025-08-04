using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_s;

namespace DAL_Core
{
    static public class clssysdiagramsData
    {
        //static public int AddNewsysdiagrams(DTO_s.CreatesysdiagramsDTO newItem)
        //{
        //    int newID = -1;
        //    string query = "SP_AddNewsysdiagrams";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@name", newItem.name);
        //            command.Parameters.AddWithValue("@principal_id", newItem.principal_id);
        //            command.Parameters.AddWithValue("@diagram_id", newItem.diagram_id);
        //            command.Parameters.AddWithValue("@version", newItem.version);
        //            command.Parameters.AddWithValue("@definition", newItem.definition);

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

        //static public bool Updatesysdiagrams(DTO_s.UpdatesysdiagramsDTO updatedItem)
        //{
        //    bool success = false;
        //    string query = "SP_Updatesysdiagrams";

        //    using (SqlConnection connection = new SqlConnection(clsDBSettings.ConnectionString))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            command.Parameters.AddWithValue("@ID", updatedItem.ID);
        //            command.Parameters.AddWithValue("@name", updatedItem.name);
        //            command.Parameters.AddWithValue("@principal_id", updatedItem.principal_id);
        //            command.Parameters.AddWithValue("@diagram_id", updatedItem.diagram_id);
        //            command.Parameters.AddWithValue("@version", updatedItem.version);
        //            command.Parameters.AddWithValue("@definition", updatedItem.definition);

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

        //static public bool Deletesysdiagrams(int id)
        //{
        //    bool success = false;
        //    string query = "SP_Deletesysdiagrams";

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

        //static public DTO_s.sysdiagramsDTO GetsysdiagramsByID(int id)
        //{
        //    DTO_s.sysdiagramsDTO item = null;
        //    string query = "SP_GetsysdiagramsById";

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
        //                        item = new DTO_s.sysdiagramsDTO
        //                        (
        //                            reader["name"] == DBNull.Value ? string.Empty : reader["name"].ToString(),
        //                            reader["principal_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["principal_id"]),
        //                            reader["diagram_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["diagram_id"]),
        //                            reader["version"] == DBNull.Value ? 0 : Convert.ToInt32(reader["version"]),
        //                            reader["definition"] == DBNull.Value ? null : (byte[])reader["definition"]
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

        //static public List<DTO_s.sysdiagramsDTO> GetAllsysdiagramss()
        //{
        //    List<DTO_s.sysdiagramsDTO> list = new List<DTO_s.sysdiagramsDTO>();
        //    string query = "SP_GetAllsysdiagramss";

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
        //                        var item = new DTO_s.sysdiagramsDTO
        //                        (
        //                            reader["name"] == DBNull.Value ? string.Empty : reader["name"].ToString(),
        //                            reader["principal_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["principal_id"]),
        //                            reader["diagram_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["diagram_id"]),
        //                            reader["version"] == DBNull.Value ? 0 : Convert.ToInt32(reader["version"]),
        //                            reader["definition"] == DBNull.Value ? null : (byte[])reader["definition"]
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
