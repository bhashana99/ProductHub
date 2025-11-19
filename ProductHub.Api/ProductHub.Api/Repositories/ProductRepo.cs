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

        public ProductDto AddProduct(ProductDto product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[usp_AddProduct]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Quantity", product.Quantity);

                    SqlParameter outputId = new SqlParameter("@NewId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    cmd.Parameters.Add(outputId);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    product.Id = (int)outputId.Value;
                    product.CreatedAt = DateTime.Now;

                    return product;
                }
            }

        }


    }
}
