using DTO_s;
using Microsoft.Data.SqlClient;
using System.Data;
using static DTO_s.PersonRecordDto;


namespace DAL_Core
{
    static public class clsPeopleData
    {

        public static int AddNewPerson(PeopleDTO NewPerson)
        {


            string Query = "SP_AddNewPerson";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Firstname", NewPerson.FirstName);
                    Command.Parameters.AddWithValue("@Lastname", NewPerson.LastName);
                    Command.Parameters.AddWithValue("@DateOfBirth", NewPerson.DateOfBirth);
                    Command.Parameters.AddWithValue("@NationalNumber", NewPerson.NationalNumber);
                    Command.Parameters.AddWithValue("@CityID", NewPerson.CityID);
                    Command.Parameters.AddWithValue("@Address", NewPerson.Address);
                    Command.Parameters.AddWithValue("@Email", NewPerson.Email);
                    Command.Parameters.AddWithValue("@PicPath", NewPerson.PicPath);
                    Command.Parameters.AddWithValue("@Gender", NewPerson.Gender);
                  



                    try
                    {
                        Connection.Open();
                        object result = Command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int resultedID))
                        {
                            NewPerson.PersonID = resultedID;
                        }



                    }
                    catch (Exception ex) { }


                }


                return NewPerson.PersonID;
            }
        }

        public static int AddNewPersonWithMultiplePhones(PeopleDTO NewPerson,List<string> Phones)
        {


            string Query = "SP_AddPersonWithMulitplePhones";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Firstname", NewPerson.FirstName);
                    Command.Parameters.AddWithValue("@Lastname", NewPerson.LastName);
                    Command.Parameters.AddWithValue("@DateOfBirth", NewPerson.DateOfBirth);
                    Command.Parameters.AddWithValue("@NationalNumber", NewPerson.NationalNumber);
                    Command.Parameters.AddWithValue("@CityID", NewPerson.CityID);
                    Command.Parameters.AddWithValue("@Address", NewPerson.Address);
                    Command.Parameters.AddWithValue("@Email", NewPerson.Email);
                    Command.Parameters.AddWithValue("@PicPath", NewPerson.PicPath);
                    Command.Parameters.AddWithValue("@Gender", NewPerson.Gender);

                    DataTable PhoneTable = new DataTable();
                    PhoneTable.Columns.Add("PhoneNumber",typeof(string));

                    Phones.ForEach(p => PhoneTable.Rows.Add(p));

                    Command.Parameters.AddWithValue("@Phones", PhoneTable);

                    try
                    {
                        Connection.Open();
                        object result = Command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int resultedID))
                        {
                            NewPerson.PersonID = resultedID;
                        }



                    }
                    catch (Exception ex) { }


                }


                return NewPerson.PersonID;
            }
        }
        public static bool UpdatePerson(PeopleDTO NewPerson)
        {
            bool IsUpdated = false;

            string Query = "SP_UpdatePerson";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PersonID", NewPerson.PersonID);
                    Command.Parameters.AddWithValue("@Firstname", NewPerson.FirstName);
                    Command.Parameters.AddWithValue("@Lastname", NewPerson.LastName);
                    Command.Parameters.AddWithValue("@DateOfBirth", NewPerson.DateOfBirth);
                    Command.Parameters.AddWithValue("@NationalNumber", NewPerson.NationalNumber);
                    Command.Parameters.AddWithValue("@CityID", NewPerson.CityID);
                    Command.Parameters.AddWithValue("@Address", NewPerson.Address);
                    Command.Parameters.AddWithValue("@Email", NewPerson.Email);
                    Command.Parameters.AddWithValue("@PicPath", NewPerson.PicPath);
                    Command.Parameters.AddWithValue("@Gender", NewPerson.Gender);
                    Command.Parameters.AddWithValue("@PicPath", NewPerson.PicPath);
                    Command.Parameters.AddWithValue("@IsDeleted", NewPerson.IsDeleted);



                    try
                    {
                        Connection.Open();
                        int result = Command.ExecuteNonQuery();
                        if (result>0)
                        {
                            IsUpdated = true; 
                        }



                    }
                    catch (Exception ex) { }


                }


                return IsUpdated;
            }
        }

        public static bool UpdatePersonWithMultiPhones(PeopleDTO NewPerson,List<string> Phones)
        {
            bool IsUpdated = false;

            string Query = "SP_UpdatePersonWithMulitplePhones";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PersonID", NewPerson.PersonID);
                    Command.Parameters.AddWithValue("@Firstname", NewPerson.FirstName);
                    Command.Parameters.AddWithValue("@Lastname", NewPerson.LastName);
                    Command.Parameters.AddWithValue("@DateOfBirth", NewPerson.DateOfBirth);
                    Command.Parameters.AddWithValue("@NationalNumber", NewPerson.NationalNumber);
                    Command.Parameters.AddWithValue("@CityID", NewPerson.CityID);
                    Command.Parameters.AddWithValue("@Address", NewPerson.Address);
                    Command.Parameters.AddWithValue("@Email", NewPerson.Email);
                    Command.Parameters.AddWithValue("@PicPath", NewPerson.PicPath);
                    Command.Parameters.AddWithValue("@Gender", NewPerson.Gender);
                    Command.Parameters.AddWithValue("@IsDeleted", NewPerson.IsDeleted);

                    DataTable PhoneTable = new DataTable();
                    PhoneTable.Columns.Add("PhoneNumber", typeof(string));
                    Phones.ForEach(p => PhoneTable.Rows.Add(p));
                    Command.Parameters.AddWithValue("@Phones", PhoneTable);

                    try
                    {
                        Connection.Open();
                        int result = Command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            IsUpdated = true;
                        }
                    }
                    catch (Exception ex) { }
                }

                return IsUpdated;
            }
        }
        public static bool DeletePerson(int PersonID)
        {
            bool IsDeleted = false;

            string Query = "SP_DeletePerson";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    try
                    {
                        Connection.Open();
                        int result = Command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            IsDeleted = true;
                        }



                    }
                    catch (Exception ex) { }


                }


                return IsDeleted;
            }
        }

        public static PeopleDTO GetPersonInformationByPersonID(int PersonID)
        {
            bool Found = false;

            PeopleDTO FoundPerson= new PeopleDTO();

            string Query = "SP_GetPersonById";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read()) 
                        {
                            FoundPerson = new PeopleDTO(
                            PersonID,
                           reader["Firstname"] ==DBNull.Value ? "" :  reader.GetString(reader.GetOrdinal("Firstname")),
                           reader["Lastname"] ==DBNull.Value ? "" :reader.GetString(reader.GetOrdinal("Lastname")),
                           reader["DateOfBirth"] ==DBNull.Value ? DateTime.Now :reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                           reader["NationalNumber"] ==DBNull.Value ? "" :reader.GetString(reader.GetOrdinal("NationalNumber")),
                           reader["CityID"]==DBNull.Value ? -1 :reader.GetInt32(reader.GetOrdinal("CityID")),
                           reader["Address"] ==DBNull.Value ? "" :reader.GetString(reader.GetOrdinal("Address")),
                           reader["Email"] ==DBNull.Value ? "" :reader.GetString(reader.GetOrdinal("Email")),
                           reader["PicPath"] ==DBNull.Value ? "" :reader.GetString(reader.GetOrdinal("PicPath")),
                           (reader.GetString(reader.GetOrdinal("Gender"))=="1")?true:false,
                           reader["IsDeleted"] == DBNull.Value ? false : reader.GetBoolean(reader.GetOrdinal("IsDeleted"))

                                );


                            

                        }



                    }
                    catch (Exception ex) { }


                }


                return FoundPerson;
            }
        }

        public static PeopleDTO GetPersonInformationByNationalNumber(string NationalNumber)
        {
            bool Found = false;

            PeopleDTO FoundPerson = new PeopleDTO();

            string Query = "SP_GetPersonByNationalNumber";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@NationalNumber", NationalNumber);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            FoundPerson = new PeopleDTO(
                           reader["PersonID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("PersonID")),
                           reader["Firstname"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("Firstname")),
                           reader["Lastname"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("Lastname")),
                           reader["DateOfBirth"] == DBNull.Value ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                           reader["NationalNumber"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("NationalNumber")),
                           reader["CityID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("CityID")),
                           reader["Address"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("Address")),
                           reader["Email"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("Email")),
                           reader["PicPath"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("PicPath")),
                           (reader.GetString(reader.GetOrdinal("Gender")) == "1") ? true : false,
                           reader["IsDeleted"] == DBNull.Value ? false : reader.GetBoolean(reader.GetOrdinal("IsDeleted"))

                                );




                        }



                    }
                    catch (Exception ex) { }


                }


                return FoundPerson;
            }
        }

        public static PeopleDTO GetPersonInformationByFullName(string Fullanme)
        {
            bool Found = false;

            PeopleDTO FoundPerson = new PeopleDTO();

            string Query = "SP_GetPersonByFullName";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@FullName", Fullanme);

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            FoundPerson = new PeopleDTO(
                           reader["PersonID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("PersonID")),
                           reader["Firstname"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("Firstname")),
                           reader["Lastname"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("Lastname")),
                           reader["DateOfBirth"] == DBNull.Value ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                           reader["NationalNumber"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("NationalNumber")),
                           reader["CityID"] == DBNull.Value ? -1 : reader.GetInt32(reader.GetOrdinal("CityID")),
                           reader["Address"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("Address")),
                           reader["Email"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("Email")),
                           reader["PicPath"] == DBNull.Value ? "" : reader.GetString(reader.GetOrdinal("PicPath")),
                           (reader.GetString(reader.GetOrdinal("Gender")) == "1") ? true : false,
                           reader["IsDeleted"] == DBNull.Value ? false : reader.GetBoolean(reader.GetOrdinal("IsDeleted"))

                                );




                        }



                    }
                    catch (Exception ex) { }


                }


                return FoundPerson;
            }
        }

        public static List<PeopleDTO> GetAllPeople()
        {
            bool Found = false;

            List<PeopleDTO> ListOfPeople = new List<PeopleDTO>();


            string Query = "SP_GetAllPeople";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
  

                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {

                            PeopleDTO record = new PeopleDTO(
                            reader["PersonID"] == DBNull.Value ? -1 :reader.GetInt32(reader.GetOrdinal("PersonID")),
                            reader["Firstname"] == DBNull.Value ? "" :reader.GetString(reader.GetOrdinal("Firstname")),
                            reader["Lastname"] == DBNull.Value ? "":reader.GetString(reader.GetOrdinal("Lastname")),
                            reader["DateOfBirth"] == DBNull.Value ? DateTime.Now:reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                            reader["NationalNumber"] == DBNull.Value ? "":reader.GetString(reader.GetOrdinal("NationalNumber")),
                            reader["CityID"] == DBNull.Value ? -1:reader.GetInt32(reader.GetOrdinal("CityID")),
                            reader["Address"] == DBNull.Value ?  "":reader.GetString(reader.GetOrdinal("Address")),
                            reader["Email"] == DBNull.Value ? "":reader.GetString(reader.GetOrdinal("Email")),
                            reader["PicPath"] == DBNull.Value ? "":reader.GetString(reader.GetOrdinal("PicPath")),
                            (reader.GetString(reader.GetOrdinal("Gender")) == "1") ? true : false,
                            reader["IsDeleted"] == DBNull.Value ? false:reader.GetBoolean(reader.GetOrdinal("IsDeleted"))

                                );

                            ListOfPeople.Add(record);

                        }



                    }
                    catch (Exception ex) { }


                }


                return ListOfPeople;
            }
        }

        public static List<PersonRecordDto> GetPeopleRecords()
        {
            bool Found = false;

            List<PersonRecordDto> ListOfPeople = new List<PersonRecordDto>();


            string Query = "SP_GetPeopleRecords";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;


                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            // int PersonID, string FullName, DateTime DateOfBirth,
                           // string City, string Wilaya,string Address, string Email, string PicPath, bool Gender
                           
                            PersonRecordDto record = new PersonRecordDto(
                            reader.IsDBNull(reader.GetOrdinal("PersonID")) ? -1 : reader.GetInt32(reader.GetOrdinal("PersonID")),
                            reader.IsDBNull(reader.GetOrdinal("FullName")) ? "null" : reader.GetString(reader.GetOrdinal("FullName")),
                            reader.IsDBNull(reader.GetOrdinal("DateOfBirth")) ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                            reader.IsDBNull(reader.GetOrdinal("Wilaya")) ? " null" : reader.GetString(reader.GetOrdinal("Wilaya")),
                            reader.IsDBNull(reader.GetOrdinal("City")) ? "null" : reader.GetString(reader.GetOrdinal("City")),
                            reader.IsDBNull(reader.GetOrdinal("Address")) ? "null" : reader.GetString(reader.GetOrdinal("Address")),
                            reader.IsDBNull(reader.GetOrdinal("Email")) ? "null" : reader.GetString(reader.GetOrdinal("Email")),
                            reader.IsDBNull(reader.GetOrdinal("PicPath")) ? "null" : reader.GetString(reader.GetOrdinal("PicPath")),
                            reader.IsDBNull(reader.GetOrdinal("Gender")) && reader.GetString(reader.GetOrdinal("Gender")) == "1");


                           


                            ListOfPeople.Add(record);

                        }

                    }
                    catch (Exception ex) { }


                }


                return ListOfPeople;
            }
        }


        public static PersonInfoDTO GetPeopleInformationsByID(int PersonID)
        {

            PersonInfoDTO PersonInfo = null;


            string Query = "SP_GetPeopleInformations";

            using (SqlConnection Connection = new SqlConnection(clsDBSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@PersonID", PersonID);


                    try
                    {
                        Connection.Open();
                        SqlDataReader reader = Command.ExecuteReader();
                        while (reader.Read())
                        {
                            // int PersonID, string FullName, DateTime DateOfBirth,
                            // string City, string Wilaya,string Address, string Email, string PicPath, bool Gender

                            PersonInfo = new PersonInfoDTO(
                            reader.IsDBNull(reader.GetOrdinal("PersonID")) ? -1 : reader.GetInt32(reader.GetOrdinal("PersonID")),
                            reader.IsDBNull(reader.GetOrdinal("FullName")) ? "null" : reader.GetString(reader.GetOrdinal("FullName")),
                            reader.IsDBNull(reader.GetOrdinal("DateOfBirth")) ? DateTime.Now : reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                            reader.IsDBNull(reader.GetOrdinal("Wilaya")) ? " null" : reader.GetString(reader.GetOrdinal("Wilaya")),
                            reader.IsDBNull(reader.GetOrdinal("City")) ? "null" : reader.GetString(reader.GetOrdinal("City")),
                            reader.IsDBNull(reader.GetOrdinal("Address")) ? "null" : reader.GetString(reader.GetOrdinal("Address")),
                            reader.IsDBNull(reader.GetOrdinal("Email")) ? "null" : reader.GetString(reader.GetOrdinal("Email")),
                            reader.IsDBNull(reader.GetOrdinal("PicPath")) ? "null" : reader.GetString(reader.GetOrdinal("PicPath")),
                            reader.IsDBNull(reader.GetOrdinal("Gender")) ? "Unknow" : reader.GetString(reader.GetOrdinal("Gender")));

                   

                        }

                    }
                    catch (Exception ex) { }


                }


               
            }

            return PersonInfo;
        }
    }
}
