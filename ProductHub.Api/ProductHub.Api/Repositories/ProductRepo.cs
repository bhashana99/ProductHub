using Microsoft.Data.SqlClient;
using ProductHub.Api.DTOs;
using System.Data;

namespace ProductHub.Api.Repositories
{
    public class ProductRepo
    {

        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public ProductRepo(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        public void AddProduct(ProductDto product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_CreateProduct", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Quantity", product.Quantity);

                    conn.Open();
                    cmd.ExecuteNonQuery();


                }
            }

        }
    }
}
