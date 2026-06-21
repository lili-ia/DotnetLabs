-- Курсор: обхід підтверджених бронювань і нарахування бонусних балів гостям
-- (1 бал за кожні 500 грн витрат)
DECLARE
    @BookingId  INT,
    @GuestId    INT,
    @TotalCost  DECIMAL(10,2),
    @BonusPoints INT;

DECLARE booking_cursor CURSOR FOR
    SELECT Id, GuestId, TotalCost
    FROM Bookings
    WHERE Status = 1  -- Confirmed
    ORDER BY GuestId;

OPEN booking_cursor;

FETCH NEXT FROM booking_cursor INTO @BookingId, @GuestId, @TotalCost;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @BonusPoints = FLOOR(@TotalCost / 500);

    PRINT CONCAT(
        'Booking #', @BookingId,
        ' | Guest #', @GuestId,
        ' | Cost: ', @TotalCost,
        ' | Bonus points: ', @BonusPoints
    );

    FETCH NEXT FROM booking_cursor INTO @BookingId, @GuestId, @TotalCost;
END;

CLOSE booking_cursor;
DEALLOCATE booking_cursor;
