-- Скалярна функція: розрахунок вартості бронювання
CREATE OR ALTER FUNCTION fn_CalculateBookingCost
(
    @PricePerNight DECIMAL(10,2),
    @CheckIn       DATE,
    @CheckOut      DATE
)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @Nights     INT          = DATEDIFF(DAY, @CheckIn, @CheckOut);
    DECLARE @Subtotal   DECIMAL(10,2) = @PricePerNight * @Nights;
    DECLARE @ServiceFee DECIMAL(10,2) = @Subtotal * 0.12;
    RETURN @Subtotal + @ServiceFee;
END;
GO

-- Таблична функція: бронювання користувача за вказаний період
CREATE OR ALTER FUNCTION fn_GetUserBookings
(
    @GuestId  INT,
    @DateFrom DATE,
    @DateTo   DATE
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        b.Id,
        b.CheckIn,
        b.CheckOut,
        b.Guests,
        b.TotalCost,
        b.Status,
        b.CreatedAt,
        p.Title       AS PropertyTitle,
        p.City        AS PropertyCity,
        p.PricePerNight
    FROM Bookings b
    INNER JOIN Properties p ON p.Id = b.PropertyId
    WHERE
        b.GuestId = @GuestId
        AND b.CheckIn >= @DateFrom
        AND b.CheckIn <= @DateTo
);
