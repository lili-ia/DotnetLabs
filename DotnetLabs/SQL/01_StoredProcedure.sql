-- Збережена процедура: пошук доступних помешкань за містом та датами
CREATE OR ALTER PROCEDURE sp_GetAvailableProperties
    @City        NVARCHAR(200) = NULL,
    @CheckIn     DATE,
    @CheckOut    DATE,
    @MinGuests   INT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.Id,
        p.Title,
        p.City,
        p.Address,
        p.PricePerNight,
        p.MaxGuests,
        p.AverageRating,
        pt.Name AS PropertyTypeName,
        u.FirstName + ' ' + u.LastName AS HostName
    FROM Properties p
    INNER JOIN PropertyTypes pt ON pt.Id = p.PropertyTypeId
    INNER JOIN Users u ON u.Id = p.HostId
    WHERE
        p.IsActive = 1
        AND p.MaxGuests >= @MinGuests
        AND (@City IS NULL OR p.City LIKE '%' + @City + '%')
        AND p.Id NOT IN (
            SELECT DISTINCT b.PropertyId
            FROM Bookings b
            WHERE
                b.Status != 2  -- Cancelled
                AND b.CheckIn < @CheckOut
                AND b.CheckOut > @CheckIn
        )
    ORDER BY p.AverageRating DESC;
END;
