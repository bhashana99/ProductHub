CREATE PROCEDURE usp_GetUserByUsername
	@Username VARCHAR(100)
AS
BEGIN
	SELECT * FROM Users WHERE Username = @Username;
END