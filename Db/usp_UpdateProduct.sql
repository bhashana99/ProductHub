CREATE PROCEDURE usp_UpdateProduct
    @Id INT,
    @Name VARCHAR(100),
    @Price DECIMAL(10,2),
    @Quantity INT
AS
BEGIN
    UPDATE Products
    SET 
        Name = @Name,
        Price = @Price,
        Quantity = @Quantity,
        UpdatedAt = GETDATE()
    WHERE Id = @Id;
END
