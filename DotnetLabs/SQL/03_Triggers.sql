-- Тригер 1: блокування бронювання при перетині дат
-- AFTER INSERT (не INSTEAD OF) — сумісно з EF Core OUTPUT clause.
-- b.Id != i.Id виключає щойно вставлений рядок із перевірки.
CREATE OR ALTER TRIGGER trg_PreventOverlappingBookings
ON Bookings
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN Bookings b ON b.PropertyId = i.PropertyId
        WHERE
            b.Status != 2   -- Cancelled
            AND b.Id != i.Id
            AND b.CheckIn  < i.CheckOut
            AND b.CheckOut > i.CheckIn
    )
    BEGIN
        RAISERROR(N'Помешкання вже заброньоване на обрані дати.', 16, 1);
        ROLLBACK TRANSACTION;
    END;
END;
GO

-- Тригер 2: оновлення середнього рейтингу помешкання після відгуку
CREATE OR ALTER TRIGGER trg_UpdatePropertyRating
ON Reviews
AFTER INSERT, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @PropertyId INT;

    SELECT @PropertyId = COALESCE(
        (SELECT TOP 1 PropertyId FROM inserted),
        (SELECT TOP 1 PropertyId FROM deleted)
    );

    UPDATE Properties
    SET AverageRating = (
        SELECT ISNULL(AVG(CAST(Rating AS FLOAT)), 0)
        FROM Reviews
        WHERE PropertyId = @PropertyId
    )
    WHERE Id = @PropertyId;
END;
