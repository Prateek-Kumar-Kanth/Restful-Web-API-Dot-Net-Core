using Microsoft.Data.SqlClient;
using Restful_API_Project.Models;
namespace Restful_API_Project.Services

{
    public class UserService
    {
        public bool CreateRecord(Users user)
        {

            string ConStr = "Data Source=DESKTOP-QA6D9NP\\SQLEXPRESS;Initial Catalog=RestfulDB;Integrated Security=true;TrustServerCertificate=True;";
            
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
