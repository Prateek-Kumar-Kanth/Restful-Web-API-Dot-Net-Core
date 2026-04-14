using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Restful_API_Project.Models;
namespace Restful_API_Project.Services

{
    public class UserService
    {
        private IConfiguration _Configuration;
        public UserService(IConfiguration Config) 
        {
            _Configuration = Config;
        }
        public bool CreateRecord(Users user)
        {

             string ConStr = _Configuration.GetConnectionString("ConStr");

            using (SqlConnection Conn = new SqlConnection(ConStr))
            {
                Conn.Open();

                string Query = "INSERT INTO UserTbl (Id, Name, Email) VALUES (@Id, @Name, @Email)";

                using (SqlCommand cmd = new SqlCommand(Query, Conn))
                {
                    cmd.Parameters.AddWithValue("@Id", user.Id);
                    cmd.Parameters.AddWithValue("@Name", user.Name);
                    cmd.Parameters.AddWithValue("@Email", user.Email);

                    cmd.ExecuteNonQuery();
                }
            }

            return true;
        }
    }
}
