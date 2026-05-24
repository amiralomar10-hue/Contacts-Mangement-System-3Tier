using System;
using System.Data;
using System.Net;
using System.Data.SqlClient;
using MyConnectionString;
using System.Security.Policy;

namespace ContactsDataAccessLayer
{
    public class clsContactDataAccess
    {
        static string connectionString = Connection.connectionString;
        public static bool getContactInfoByID(int ID, ref string FirstName, ref string LastName, ref string Email, ref string Phone, ref string Address, ref DateTime DateOfBirth, ref int CountryID, ref string ImagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(connectionString);
            string query = "SELECT * FROM Contacts\r\nwhere ContactID = @id;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    FirstName = (string)reader["FirstName"];
                    LastName = (string)reader["LastName"];
                    Email = (string)reader["Email"];
                    Phone = (string)reader["Phone"];
                    Address = (string)reader["Address"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    CountryID = (int)reader["CountryID"];
                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)reader["ImagePath"];
                    }

                    else
                    {
                        ImagePath = "";
                    }

                }
                reader.Close();

            }

            catch (Exception e)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddNewContact(string firstName, string lastName, string email, string phone, string address, int countryID, DateTime dateOfBirth, string imagePath)
        {
            int ContactID = 0;
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "INSERT INTO Contacts (FirstName,LastName,Email,Phone,Address,CountryID,DateOfBirth,ImagePath)\r\nVALUES(@FirstName,@lastName,@email,@phone,@address,@countryID,@dateOfBirth,@imagePath);" +
              "\n\r\nselect SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@FirstName", firstName);
            cmd.Parameters.AddWithValue("@lastName", lastName);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@countryID", countryID);
            cmd.Parameters.AddWithValue("@dateOfBirth", dateOfBirth);
            if (imagePath != "")
            {
                cmd.Parameters.AddWithValue("@imagePath", imagePath);
            }
            else
            {
                cmd.Parameters.AddWithValue("@imagePath", DBNull.Value);
            }

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ContactID = insertedID;
                }

            }
            catch (Exception ex)
            {
            }
            finally { connection.Close(); }

            return ContactID;
        }

        public static bool UpdateContact(int ID, string firstName, string lastName, string email, string phone, string address, int countryID, DateTime dateOfBirth, string imagePath)
        {

            SqlConnection connection = new SqlConnection(connectionString);
            string query = "UPDATE Contacts\r\n   SET [FirstName] = @FirstName\r\n      ,[LastName] = @LastName\r\n      ,[Email] = @Email\r\n      ,[Phone] = @Phone\r\n      ,[Address] = @Address\r\n      ,[CountryID] = @CountryID  , [DateOfBirth] =  @DateOfBirth, [ImagePath] = @ImagePath \r\n WHERE [ContactID] = @ContactID\r\n ";

            SqlCommand cmd = new SqlCommand(query, connection);
            int RowsAffected = 0;
            cmd.Parameters.AddWithValue("@FirstName", firstName);
            cmd.Parameters.AddWithValue("@LastName", lastName);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Phone", phone);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@CountryID", countryID);
            cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
            if (imagePath != "")
            {
                cmd.Parameters.AddWithValue("@ImagePath", imagePath);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@ContactID", ID);
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                return false;
            }

            finally
            {
                connection.Close();
            }
            return (RowsAffected > 0);
        }

        public static bool DeleteContact(int ID)
        {
            int rowsAffectes = 0;
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "DELETE FROM Contacts     WHERE ContactID = @ContactID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ContactID", ID);
            try
            {
                connection.Open();
                rowsAffectes = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                return false;
            }

            finally
            {
                connection.Close();
            }
            return (rowsAffectes > 0);
        }


        public static DataTable GetAllContacts()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(connectionString);
            string query = "SELECT * FROM Contacts;";
            SqlCommand cmd = new SqlCommand(query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }
            return dt;
        }

        public static bool IsContactExist(int ID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "SELECT Found = 1 FROM Contacts\r\nwhere ContactID = @id;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();

            }

            catch (Exception e)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static bool GetCountryByName(string name,ref int CountryID , ref string Code , ref string PhoneCode)
        {
            bool isFound = false;
            SqlConnection connection =  new SqlConnection(connectionString);

            string query = "SELECT * FROM Countries\r\nwhere CountryName = @Name ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", name);

            try { 
              connection.Open();
              SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    CountryID = (int)reader["CountryID"];
                    Code = (string)reader["Code"];
                    PhoneCode = (string)reader["PhoneCode"];
                    reader.Close();
                }
            }
            catch (Exception e) { 
              isFound= false;
            
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static bool IsCountryExist(string Name)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "SELECT Found = 1 FROM Countries\r\nwhere CountryName = @Name\r\n;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Name", Name);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();

            }

            catch (Exception e)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
                
            return isFound;
        }



        public static bool getCountryByID(int ID, ref string Name , ref string Code ,  ref string PhoneCode)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(connectionString);
            string query = "SELECT * FROM Countries\r\nwhere CountryID = @id\r\n";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    Name = (string)reader["CountryName"];
                    Code = (string)reader["Code"];
                    PhoneCode = (string)reader["PhoneCode"];


                }
                reader.Close();

            }

            catch (Exception e)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static int AddNewCountry(string Name , string Code , string PhoneCode)
        {
            int ContactID = 0;
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "INSERT INTO Countries (CountryName ,Code ,PhoneCode )\r\nVALUES(@Name , @Code , @PhoneCode);" +
              "\n\r\nselect SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Name", Name);
            cmd.Parameters.AddWithValue("@Code", Code);
            cmd.Parameters.AddWithValue("@PhoneCode", PhoneCode);
            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ContactID = insertedID;
                }

            }
            catch (Exception ex)
            {
            }
            finally { connection.Close(); }

            return ContactID;
        }
           public static bool UpdateCountry(int ID  , string Name, string Code, string PhoneCode)
        {

            SqlConnection connection = new SqlConnection(connectionString);
            string query = "UPDATE Countries\r\n   SET [CountryName] = @Name     ,[Code] = @Code\r\n      ,[PhoneCode] = @PhoneCode \r\n \r\n WHERE [CountryID] = @ID\r\n ";

            SqlCommand cmd = new SqlCommand(query, connection);
            int RowsAffected = 0;
            cmd.Parameters.AddWithValue("@Name", Name);
            cmd.Parameters.AddWithValue("@Code", Code);
            cmd.Parameters.AddWithValue("@PhoneCode", PhoneCode);
            cmd.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                return false;
            }

            finally
            {
                connection.Close();
            }
            return (RowsAffected > 0);
        }

        public static bool DeleteCountry(int ID)
        {
            int rowsAffectes = 0;
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "DELETE FROM Countries  WHERE CountryID = @ID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                rowsAffectes = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                return false;
            }

            finally
            {
                connection.Close();
            }
            return (rowsAffectes > 0);
        }

        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(connectionString);
            string query = "SELECT * FROM Countries;";
            SqlCommand cmd = new SqlCommand(query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }
            return dt;
        }


        public static bool IsCountryExist(int ID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(connectionString);
            string query = "SELECT Found = 1 FROM Countries\r\nwhere CountryID = @id;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@id", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();

            }

            catch (Exception e)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

    }

}
    

