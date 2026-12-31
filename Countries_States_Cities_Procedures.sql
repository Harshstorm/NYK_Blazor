--Masters Modules

select * from Colors
select * from ShippingLines
select * from Destinations
select * from Vessels
select * from Transporters
select * from Customers
select * from Models
select * from Variants
select * from Drivers

select * from Countries

CREATE TABLE Destinations (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWId(),
    Destination NVARCHAR(100) NULL,
    DestinationCode NVARCHAR(50) NULL,
    CountryId INT NULL,
    StateId INT NULL,
    CityId INT NULL,
    Remarks NVARCHAR(MAX) NULL,
    CreatedBy NVARCHAR(50) NULL,
    CreatedAt DATETIME2 DEFAULT GETDATE() NULL,
    UpdatedBy NVARCHAR(50) NULL,
    UpdatedAt DATETIME2 NULL
);

DROP TABLE Destinations


ALTER PROCEDURE DESTINATION_CRUD
    @Mode VARCHAR(50),
    @Id UNIQUEIDENTIFIER = NULL,
    @Destination NVARCHAR(100) = NULL,
    @DestinationCode NVARCHAR(50) = NULL,
    @CountryId INT = NULL,
    @StateId INT = NULL,
    @CityId INT = NULL,
    @Remarks NVARCHAR(MAX) = NULL,
    @CreatedBy NVARCHAR(50) = NULL,
    @CreatedAt DATETIME2 = NULL,
    @UpdatedBy NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @NewCode NVARCHAR(50), @Next INT, @Rows INT;
 
    IF @Mode = 'GET_DESTINATIONS'
    BEGIN
    SELECT * FROM Destinations
    END
 
    IF @Mode = 'GET_DESTINATIONS_BY_ID'
    BEGIN

    SELECT * FROM Destinations WHERE Id = @Id;
    END

    IF @Mode = 'CREATE_DESTINATIONS'
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.Destinations WHERE Destination = @Destination)
            THROW 50001, 'Destination already exists with the same Name.', 1;

             -- Auto-generate next code: CUST00001, CUST00002, ...
        SELECT @Next = ISNULL(MAX(TRY_CAST(SUBSTRING(DestinationCode, LEN('DEST') + 1, 20) AS INT)), 0) + 1
        FROM dbo.Destinations WITH (UPDLOCK, HOLDLOCK)
        WHERE DestinationCode LIKE 'DEST[0-9]%';
 
        SET @NewCode = 'DEST' + FORMAT(@Next, '00000');
 
        INSERT INTO dbo.Destinations (Destination, DestinationCode, CountryId, StateId, CityId, Remarks, CreatedBy)
        VALUES (@Destination, @NewCode, @CountryId, @StateId, @CityId, @Remarks, @CreatedBy);
 
        SELECT @@ROWCOUNT AS AffectedRows;
    END
 
    IF @Mode = 'UPDATE_DESTINATIONS'
    BEGIN
 
        UPDATE dbo.Destinations
        SET Destination = @Destination,
            DestinationCode = @DestinationCode,
            CountryId = @CountryId,
            StateId = @StateId,
            CityId = @CityId,
            Remarks = @Remarks,
            @CreatedBy = @CreatedBy,
            UpdatedBy = @UpdatedBy,
            UpdatedAt = SYSDATETIME()
        WHERE Id = @Id;
 
        SELECT @@ROWCOUNT AS AffectedRows;
    END
 
    IF @Mode = 'DELETE_DESTINATIONS'
    BEGIN
        DELETE FROM dbo.Destinations WHERE Id = @Id;
 
        SELECT @@ROWCOUNT AS AffectedRows;
    END
END




-- Audit columns (safe to re-run)
IF COL_LENGTH('dbo.Countries','CreatedBy') IS NULL
    ALTER TABLE dbo.Countries ADD CreatedBy NVARCHAR(100) NULL, CreatedAt DATETIME NULL, UpdatedBy NVARCHAR(100) NULL, UpdatedAt DATETIME NULL;
IF COL_LENGTH('dbo.States','CreatedBy') IS NULL
    ALTER TABLE dbo.States ADD CreatedBy NVARCHAR(100) NULL, CreatedAt DATETIME NULL, UpdatedBy NVARCHAR(100) NULL, UpdatedAt DATETIME NULL;
IF COL_LENGTH('dbo.Cities','CreatedBy') IS NULL
    ALTER TABLE dbo.Cities ADD CreatedBy NVARCHAR(100) NULL, CreatedAt DATETIME NULL, UpdatedBy NVARCHAR(100) NULL, UpdatedAt DATETIME NULL;
GO


-- ============================================================ COUNTRIES_CRUD
CREATE OR ALTER PROCEDURE dbo.COUNTRIES_CRUD
    @Mode        NVARCHAR(50),
    @CountryId          INT           = NULL,
    @CountryName NVARCHAR(100) = NULL,
    @Iso2        NVARCHAR(2)   = NULL,
    @Iso3        NVARCHAR(3)   = NULL,
    @PhoneCode   NVARCHAR(30)  = NULL,
    @IsActive    BIT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @CountryName = LTRIM(RTRIM(@CountryName));

    IF @Mode = 'GET_COUNTRIES'
    BEGIN
        SELECT CountryId, CountryName, PhoneCode, IsActive
        FROM dbo.Countries
        WHERE (@IsActive IS NULL OR IsActive = @IsActive)
        ORDER BY CountryName;
    END
    ELSE IF @Mode = 'GET_COUNTRY_BY_ID'
    BEGIN
        SELECT CountryId, CountryName, PhoneCode, IsActive
        FROM dbo.Countries WHERE CountryId = @CountryId;
    END
    ELSE IF @Mode = 'CREATE_COUNTRY'
    BEGIN
        IF ISNULL(@CountryName,'') = '' THROW 50001, 'Country name is required.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Countries WHERE CountryName = @CountryName) THROW 50002, 'Country already exists.', 1;

        INSERT INTO dbo.Countries (CountryName, Iso2, Iso3, PhoneCode, IsActive)
        VALUES (@CountryName, @Iso2, @Iso3, @PhoneCode, ISNULL(@IsActive,1));
        SELECT @@ROWCOUNT;
    END
    ELSE IF @Mode = 'UPDATE_COUNTRY'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE CountryId = @CountryId) THROW 50003, 'Country not found.', 1;
        IF ISNULL(@CountryName,'') = '' THROW 50001, 'Country name is required.', 1;

        UPDATE dbo.Countries
        SET CountryName = @CountryName, Iso2 = @Iso2, Iso3 = @Iso3, PhoneCode = @PhoneCode,
            IsActive = ISNULL(@IsActive, IsActive)
        WHERE CountryId = @CountryId;
        SELECT @@ROWCOUNT;
    END
    ELSE THROW 50000, 'Invalid mode.', 1;   -- no DELETE mode exists
END
GO



-- ============================================================ STATES_CRUD
CREATE OR ALTER PROCEDURE dbo.STATES_CRUD
    @Mode      NVARCHAR(50),
    @StateId   INT = NULL,
    @CountryId INT           = NULL,
    @StateName NVARCHAR(150) = NULL,
    @StateCode NVARCHAR(20)  = NULL,
    @IsActive  BIT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @StateName = LTRIM(RTRIM(@StateName));

    IF @Mode = 'GET_STATES'
    BEGIN
        SELECT s.StateId, s.CountryId, c.CountryName, s.StateName, s.StateCode, s.IsActive
        FROM dbo.States s JOIN dbo.Countries c ON c.CountryId = s.CountryId
        WHERE (ISNULL(@CountryId,0) = 0 OR s.CountryId = @CountryId)
          AND (@IsActive IS NULL OR s.IsActive = @IsActive)
        ORDER BY s.StateName;
    END
    ELSE IF @Mode = 'GET_STATE_BY_ID'
    BEGIN
        SELECT s.StateId, s.CountryId, c.CountryName, s.StateName, s.StateCode, s.IsActive
        FROM dbo.States s JOIN dbo.Countries c ON c.CountryId = s.CountryId
        WHERE s.StateId = @StateId;
    END
    ELSE IF @Mode = 'CREATE_STATE'
    BEGIN
        IF ISNULL(@StateName,'') = '' THROW 50001, 'State name is required.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE CountryId = @CountryId) THROW 50004, 'Country not found.', 1;
        IF EXISTS (SELECT 1 FROM dbo.States WHERE CountryId = @CountryId AND StateName = @StateName) THROW 50002, 'State already exists in this country.', 1;

        INSERT INTO dbo.States (CountryId, StateName, StateCode, IsActive)
        VALUES (@CountryId, @StateName, @StateCode, ISNULL(@IsActive,1));
        SELECT @@ROWCOUNT;
    END
    ELSE IF @Mode = 'UPDATE_STATE'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.States WHERE StateId = @StateId) THROW 50003, 'State not found.', 1;
        IF ISNULL(@StateName,'') = '' THROW 50001, 'State name is required.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Countries WHERE CountryId = @CountryId) THROW 50004, 'Country not found.', 1;

        UPDATE dbo.States
        SET CountryId = @CountryId, StateName = @StateName, StateCode = @StateCode,
            IsActive = ISNULL(@IsActive, IsActive)
        WHERE StateId = @StateId;
        SELECT @@ROWCOUNT;
    END
    ELSE THROW 50000, 'Invalid mode.', 1;
END
GO

select * from Cities

-- ============================================================ CITIES_CRUD
CREATE OR ALTER PROCEDURE dbo.CITIES_CRUD
    @Mode      NVARCHAR(50),
    @CityId        INT           = NULL,
    @StateId   INT           = NULL,
    @CityName  NVARCHAR(200) = NULL,
    @Search    NVARCHAR(200) = NULL,
    @IsActive  BIT           = NULL,
    @CreatedBy NVARCHAR(100) = NULL,
    @UpdatedBy NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @CityName = LTRIM(RTRIM(@CityName));
    SET @Search   = LTRIM(RTRIM(@Search));

    IF @Mode = 'GET_CITIES'
    BEGIN
        SELECT ci.CityId, ci.StateId, s.StateName, s.CountryId, c.CountryName, ci.CityName, ci.IsActive
        FROM dbo.Cities ci
        JOIN dbo.States s    ON s.StateId = ci.StateId
        JOIN dbo.Countries c ON c.CountryId = s.CountryId
        WHERE (ISNULL(@StateId,0) = 0 OR ci.StateId = @StateId)
          AND (ISNULL(@Search,'') = '' OR ci.CityName LIKE @Search + '%')
          AND (@IsActive IS NULL OR ci.IsActive = @IsActive)
        ORDER BY ci.CityName;
    END
    ELSE IF @Mode = 'GET_CITY_BY_ID'
    BEGIN
        SELECT ci.CityId AS Id, ci.StateId, s.StateName, s.CountryId, c.CountryName, ci.CityName, ci.IsActive
        FROM dbo.Cities ci
        JOIN dbo.States s    ON s.StateId = ci.StateId
        JOIN dbo.Countries c ON c.CountryId = s.CountryId
        WHERE ci.CityId = @CityId;
    END
    ELSE IF @Mode = 'CREATE_CITY'
    BEGIN
        IF ISNULL(@CityName,'') = '' THROW 50001, 'City name is required.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.States WHERE StateId = @StateId) THROW 50004, 'State not found.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Cities WHERE StateId = @StateId AND CityName = @CityName) THROW 50002, 'City already exists in this state.', 1;

        INSERT INTO dbo.Cities (StateId, CityName, IsActive)
        VALUES (@StateId, @CityName, ISNULL(@IsActive,1));
        SELECT @@ROWCOUNT;
    END
    ELSE IF @Mode = 'UPDATE_CITY'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.Cities WHERE CityId = @CityId) THROW 50003, 'City not found.', 1;
        IF ISNULL(@CityName,'') = '' THROW 50001, 'City name is required.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.States WHERE StateId = @StateId) THROW 50004, 'State not found.', 1;

        UPDATE dbo.Cities
        SET StateId = @StateId, CityName = @CityName,
            IsActive = ISNULL(@IsActive, IsActive) 
        WHERE CityId = @CityId;
        SELECT @@ROWCOUNT;
    END
    ELSE THROW 50000, 'Invalid mode.', 1;
END
GO