CREATE PROCEDURE usp_CreateProduct
    @Name VARCHAR(100),
    @Price DECIMAL(10,2),
    @Quantity INT
AS
BEGIN
 INSERT INTO Products (Name, Price, Quantity,CreatedAt)
 VALUES (@Name, @Price, @Quantity,GETDATE());

End

