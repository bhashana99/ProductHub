using BCrypt.Net;
using Microsoft.Data.SqlClient;
using ProductHub.Api.DTOs;
using System.Data;

namespace ProductHub.Api.Repositories
{
    public class AuthRepo
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public AuthRepo(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");

        }

        public UserResponseDto userRegister(UserRequestDTO
            userRequestDTO)
        {

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(userRequestDTO.Password);


            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[usp_RegisterUser]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Username", userRequestDTO.Username);
                    cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                    SqlParameter outputId = new SqlParameter("@NewUserId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    cmd.Parameters.Add(outputId);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    userRequestDTO.Id = (int)outputId.Value;
                    userRequestDTO.CreateAt = DateTime.Now;

                    return new UserResponseDto
                    {
                        Id = userRequestDTO.Id,
                        Username = userRequestDTO.Username,
                        CreateAt = userRequestDTO.CreateAt
                    };

                }
            }

        }
    }
}
