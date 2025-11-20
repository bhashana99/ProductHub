using BCrypt.Net;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using ProductHub.Api.DTOs;
using ProductHub.Api.Models;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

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

        public UserResponseDto UserRegister(UserRequestDTO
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

        public User? GetUserByUsername(string username)
        {
            User user = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("usp_GetUserByUsername", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new User
                        {
                            Id = (int)reader["Id"],
                            Username = (string)reader["Username"],
                            Password = (string)reader["PasswordHash"],
                            CreateAt = (DateTime)reader["CreatedAt"]
                        };
                    }
                }
            }

            return user;
        }



        public UserResponseDto? UserLogin(string username, string password)
        {
            var user = GetUserByUsername(username);

            if (user == null)
            {
                return null;
            }


            bool isCorrect = BCrypt.Net.BCrypt.Verify(password, user.Password);

            if (!isCorrect)
            {
                return null;
            }

            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                CreateAt = user.CreateAt
            };
        }

        public string GenerateJwtToken(UserResponseDto user)
        {
            var securityKey = new SymmetricSecurityKey(
       Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
   );

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username)
    };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
