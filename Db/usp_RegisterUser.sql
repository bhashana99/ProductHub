CREATE PROCEDURE usp_RegisterUser
    @Username VARCHAR(100),
    @Email VARCHAR(200),
    @PasswordHash VARCHAR(500),
    @NewUserId INT OUTPUT
AS
BEGIN
    INSERT INTO Users (Username, PasswordHash)
    VALUES (@Username, @PasswordHash);

    SET @NewUserId = SCOPE_IDENTITY();
END
