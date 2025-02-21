USE [CMS]

ALTER TABLE dbo.BudgetRequest ADD QtyMoved FLOAT NOT NULL DEFAULT 0, QtyAvailable FLOAT NOT NULL DEFAULT 0;

CREATE TABLE BulkingReceiptNote (
    Id INTEGER NOT NULL PRIMARY KEY IDENTITY,
    DocNo VARCHAR(50) NOT NULL UNIQUE,
    BudgetReq VARCHAR(50),
    EntryDate VARCHAR(50) NULL,
    FarmerId VARCHAR(50) NULL,
    FarmerName VARCHAR(50) NULL,
    FarmerPhone VARCHAR(50) NULL,
    Province VARCHAR(50) NULL,
    District VARCHAR(50) NULL,
    Chiefdom VARCHAR(50) NULL,
	Satelite VARCHAR(50) NULL,
	Coordinates VARCHAR(100) NULL,
    ItemNo VARCHAR(50) NULL,
    ItemDescription VARCHAR(100) NULL,
    ItemUnit VARCHAR(50) NULL,
    QuantityBags INTEGER DEFAULT 0,
    ItemUnitCost FLOAT DEFAULT 0,
    DSACost1 FLOAT DEFAULT 0,
    DSACost1Description VARCHAR(100) NULL,
    DSACost2 FLOAT DEFAULT 0,
    DSACost2Description VARCHAR(100) NULL,
    DSACost3 FLOAT DEFAULT 0,
    DSACost3Description VARCHAR(100) NULL,
    DSACost4 FLOAT DEFAULT 0,
    DSACost4Description VARCHAR(100) NULL,
    DSACost5 FLOAT DEFAULT 0,
    DSACost5Description VARCHAR(100) NULL,
    Total FLOAT DEFAULT 0,
    Posted INTEGER DEFAULT 0,
    Synced INTEGER DEFAULT 1,
    Validated INTEGER DEFAULT 0,
    ValidatedBy VARCHAR(50) NULL,
    ValidatedOn VARCHAR(50) NULL,
    ModifiedBy VARCHAR(50) NULL,
    ModifiedOn DATETIME NULL,
    CreatedBy VARCHAR(50) NULL,
    CreatedOn DATETIME NULL,
    Status VARCHAR(50) DEFAULT 'Pending'
);

CREATE TABLE LoadingOrders (
    DocID INTEGER PRIMARY KEY IDENTITY,
    DocNo VARCHAR(50) NOT NULL UNIQUE,
    EntryDate VARCHAR(50),
    BudgetReq VARCHAR(50),
    FromLoc VARCHAR(50) NULL,
    FromLocName VARCHAR(100) NULL,
    ToLoc VARCHAR(50) NULL,
    ToLocName VARCHAR(100) NULL,
    ItemNo VARCHAR(50) NULL,
    ItemDesc VARCHAR(50) NULL,
    ItemUnit VARCHAR(50) NULL,
    ItemUnitWeight INTEGER DEFAULT 1,
    BagsLoaded INTEGER DEFAULT 0,
	QtyLoaded FLOAT DEFAULT 0,
    UnitPrice FLOAT DEFAULT 0,
    TransporterCode VARCHAR(50) NULL,
    TransporterName VARCHAR(100) NULL,
    Driver VARCHAR(50) NULL,
    Id VARCHAR(50) NULL,
    Vehicle VARCHAR(50) NULL,
    Notes TEXT NULL,
    TransporterCost FLOAT DEFAULT 0,
    DSACost1 FLOAT DEFAULT 0,
    DSACost1Description VARCHAR(100) NULL,
    DSACost2 FLOAT DEFAULT 0,
    DSACost2Description VARCHAR(100) NULL,
    DSACost3 FLOAT DEFAULT 0,
    DSACost3Description VARCHAR(100) NULL,
    DSACost4 FLOAT DEFAULT 0,
    DSACost4Description VARCHAR(100) NULL,
    DSACost5 FLOAT DEFAULT 0,
    DSACost5Description VARCHAR(100) NULL,
    Created VARCHAR(50) DEFAULT 'N',
    GRNCreated VARCHAR(50) DEFAULT 'N',
    GRNNo VARCHAR(50) NULL,
    Complete VARCHAR(50) DEFAULT 'N',
    Draft VARCHAR(50) DEFAULT 'N',
    Printed VARCHAR(50) NULL,
    Integrate VARCHAR(50) DEFAULT 'N',
    Synced INTEGER DEFAULT 1,
    Source INTEGER DEFAULT 1,
    PaidBy VARCHAR(50) NULL,
    CreatedBy VARCHAR(50) NULL,
    CreatedOn DATETIME NULL,
    ModifiedBy VARCHAR(50) NULL,
    ModifiedOn DATETIME NULL,
	Status VARCHAR(50) DEFAULT 'Pending'
);

CREATE TABLE GoodsReceivedNote (
    DocID INTEGER PRIMARY KEY IDENTITY,
    DocNo VARCHAR(50) NOT NULL UNIQUE,
    EntryDate VARCHAR(50),
	LONo VARCHAR(50) NOT NULL,
    BudgetReq VARCHAR(50),
    FromLoc VARCHAR(50) NULL,
    FromLocName VARCHAR(100) NULL,
    ToLoc VARCHAR(50) NULL,
    ToLocName VARCHAR(100) NULL,
    ItemNo VARCHAR(50) NULL,
    ItemDesc VARCHAR(50) NULL,
    ItemUnit VARCHAR(50) NULL,
    ItemUnitWeight INTEGER DEFAULT 1,
    BagsReceived INTEGER DEFAULT 0,
	QtyReceived FLOAT DEFAULT 0,
	QtyVariance FLOAT DEFAULT 0,
    UnitPrice FLOAT DEFAULT 0,
    TransporterCode VARCHAR(50) NULL,
    TransporterName VARCHAR(100) NULL,
    Driver VARCHAR(50) NULL,
    Id VARCHAR(50) NULL,
    Vehicle VARCHAR(50) NULL,
    Notes TEXT NULL,
    TransporterCost FLOAT DEFAULT 0,
    DSACost1 FLOAT DEFAULT 0,
    DSACost1Description VARCHAR(100) NULL,
    DSACost2 FLOAT DEFAULT 0,
    DSACost2Description VARCHAR(100) NULL,
    DSACost3 FLOAT DEFAULT 0,
    DSACost3Description VARCHAR(100) NULL,
    DSACost4 FLOAT DEFAULT 0,
    DSACost4Description VARCHAR(100) NULL,
    DSACost5 FLOAT DEFAULT 0,
    DSACost5Description VARCHAR(100) NULL,
    Complete VARCHAR(50) DEFAULT 'N',
    Printed VARCHAR(50) NULL,
    Integrate VARCHAR(50) DEFAULT 'N',
    Synced INTEGER DEFAULT 1,
    Source INTEGER DEFAULT 1,
    CreatedBy VARCHAR(50) NULL,
    CreatedOn DATETIME NULL,
    ModifiedBy VARCHAR(50) NULL,
    ModifiedOn DATETIME NULL,
	Status VARCHAR(50) DEFAULT 'Pending'
);

GO
/****** Object:  StoredProcedure [dbo].[IDTCreate]    Script Date: 2/18/2024 12:39:51 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[LOCreate] 
	@DocNo varchar(50)
      ,@EntryDate DateTime
      ,@BudgetReq varchar(50)
      ,@FromLoc varchar(50)
      ,@FromLocName varchar(100)
      ,@ToLoc varchar(50)
      ,@ToLocName varchar(100)
      ,@ItemNo varchar(50)
      ,@ItemDesc varchar(50)
      ,@ItemUnit varchar(50)
      ,@ItemUnitWeight int
      ,@BagsLoaded int
	  ,@QtyLoaded float
	  ,@UnitPrice float
      ,@TransporterCode varchar(50)
      ,@TransporterName varchar(100)
      ,@Driver varchar(50)
      ,@Id varchar(50)
      ,@Vehicle varchar(50)
      ,@Notes text
	  ,@TransporterCost FLOAT
	  ,@DSACost1 FLOAT
      ,@DSACost1Description VARCHAR(100)
      ,@DSACost2 FLOAT
      ,@DSACost2Description VARCHAR(100)
      ,@DSACost3 FLOAT
      ,@DSACost3Description VARCHAR(100)
      ,@DSACost4 FLOAT
      ,@DSACost4Description VARCHAR(100)
      ,@DSACost5 FLOAT
      ,@DSACost5Description VARCHAR(100)
      ,@Printed varchar(50)
	  ,@PaidBy varchar(50)
	  ,@CreatedBy varchar(50)
	  ,@CreatedOn datetime
	  ,@ModifiedBy varchar(50)
	  ,@ModifiedOn datetime
AS
BEGIN
	SET NOCOUNT ON;
	IF EXISTS (SELECT * FROM CMS.dbo.LoadingOrders WHERE DocNo = LTRIM(RTRIM(@DocNo)))
	BEGIN
		RETURN 0
	END
	ELSE
	BEGIN TRANSACTION
		INSERT INTO LoadingOrders (
        DocNo, EntryDate, BudgetReq, FromLoc, FromLocName, ToLoc, ToLocName,
        ItemNo, ItemDesc, ItemUnit, ItemUnitWeight, BagsLoaded, QtyLoaded, UnitPrice,
        TransporterCode, TransporterName, Driver, Id, Vehicle, Notes,
        TransporterCost, DSACost1, DSACost1Description, DSACost2, DSACost2Description,
        DSACost3, DSACost3Description, DSACost4, DSACost4Description, DSACost5, DSACost5Description,
        Printed, PaidBy, CreatedBy, CreatedOn, ModifiedBy, ModifiedOn
    ) VALUES (
        @DocNo, @EntryDate, @BudgetReq, @FromLoc, @FromLocName, @ToLoc, @ToLocName,
        @ItemNo, @ItemDesc, @ItemUnit, @ItemUnitWeight, @BagsLoaded, @QtyLoaded, @UnitPrice,
        @TransporterCode, @TransporterName, @Driver, @Id, @Vehicle, @Notes,
        @TransporterCost, @DSACost1, @DSACost1Description, @DSACost2, @DSACost2Description,
        @DSACost3, @DSACost3Description, @DSACost4, @DSACost4Description, @DSACost5, @DSACost5Description,
        @Printed, @PaidBy, @CreatedBy, @CreatedOn, @ModifiedBy, @ModifiedOn
    )
	
	IF EXISTS (SELECT * FROM CMS.dbo.LoadingOrders WHERE DocNo = LTRIM(RTRIM(@DocNo)))
		--reduce bags
		Declare @currentTransferedBag float;
		Declare @totalTransferedBag float;
		Declare @totalBag float;

		select @currentTransferedBag = QtyMoved from dbo.BudgetRequest where RequestCode = @BudgetReq;
		SET @totalTransferedBag = @currentTransferedBag + @QtyLoaded;
		SET @totalBag = (SELECT Kilograms FROM dbo.BudgetRequest WHERE RequestCode = @BudgetReq);

		IF(@totalTransferedBag > @totalBag)
			RETURN 0
		ELSE
			update dbo.BudgetRequest set QtyMoved = @currentTransferedBag + @QtyLoaded, [QtyAvailable] = Kilograms - (@currentTransferedBag + @QtyLoaded) where RequestCode = @BudgetReq;
			--select @currentTransferedBag = SQtyBagsPending from SRPOS.dbo.netTrpLO where LONumber = @LONumber;
			--update SRPOS.dbo.netTrpLO set SQtyBagsPending = @currentTransferedBag + @SQtyTransBG where LONumber = @LONumber;
	COMMIT;
END
GO
/****** Object:  StoredProcedure [dbo].[IDTGetByIDTNo]    Script Date: 2/18/2024 12:39:51 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[LOGetByLONo] 
	@DocNo varchar(100)
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [CMS].[dbo].[LoadingOrders]
	where DocNo like '%'+@DocNo+'%'
	
END
GO
/****** Object:  StoredProcedure [dbo].[IDTGetByLocation]    Script Date: 2/18/2024 12:39:51 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[LOGetByLocation] 
	@Location nvarchar(100),
	@Year nvarchar(100) = NULL,
	@Page int = 1,
	@rowCount int = 750
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @rowCount2 INT;
	SET @rowCount2 = 5000;
	SELECT * 
FROM [dbo].[LoadingOrders]
WHERE (FromLoc = @Location OR ToLoc = @Location) 
    ORDER BY EntryDate DESC
	OFFSET (@Page - 1) * @rowCount ROWS
	Fetch next @rowCount2 ROWS ONLY
END
GO
/****** Object:  StoredProcedure [dbo].[PRCNGetAll]    Script Date: 2/18/2024 12:39:51 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[BRNGetAll]
	@shouldFilter bit=NULL,
	@dateFilter bit=NULL,
	@locationFilter bit=NULL,
	@startDate date= NULL,
	@endDate date= NULL,
	@location nvarchar(50)=NULL
AS
BEGIN
	SET NOCOUNT ON;

	--filter
	if(@shouldFilter = 1)
		Begin
		--filter by date
			if (@dateFilter = 1 AND @locationFilter = 0)
				BEGIN
					Select * from [CMS].[dbo].[BulkingReceiptNote] 
					where EntryDate 
					between @startDate and @endDate
					order by EntryDate desc
				END

			--filter by location
			else if (@locationFilter = 1 AND @dateFilter = 0)
				BEGIN
					Select * from [CMS].[dbo].[BulkingReceiptNote] 
					where Chiefdom = @location
					order by EntryDate desc
				END

			-- filter by location and date
			else if (@locationFilter = 1 AND @dateFilter = 1)
				BEGIN
					Select * from [CMS].[dbo].[BulkingReceiptNote] 
					where EntryDate 
					between @startDate and @endDate
					and Chiefdom = @location
					order by EntryDate desc
				END
		END
	else
		BEGIN
			Select * from [CMS].[dbo].[BulkingReceiptNote] 
			order by EntryDate desc
		END  

END

GO
/****** Object:  StoredProcedure [dbo].[PRCNGetByLocation]    Script Date: 2/18/2024 12:39:51 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[BRNGetByLocation] 
	@location nvarchar(100),
	@Page int = 1,
	@rowCount int = 750
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @rowCount2 INT;
	SET @rowCount2 = 5000;
	Select * from [CMS].[dbo].[BulkingReceiptNote]
	where (DocNo like '%'+@location+'%' OR Chiefdom like '%'+@location+'%')
	ORDER BY EntryDate DESC
	OFFSET (@Page - 1) * @rowCount2 ROWS
	Fetch next @rowCount2 ROWS ONLY
END
GO
/****** Object:  StoredProcedure [dbo].[PRCNNCreate]    Script Date: 2/18/2024 12:39:51 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[BRNCreate]
	   @DocNo varchar(50)
      ,@BudgetReq VARCHAR(50)
      ,@EntryDate VARCHAR(50)
      ,@FarmerId VARCHAR(50)
      ,@FarmerName VARCHAR(50)
      ,@FarmerPhone VARCHAR(50)
      ,@Province VARCHAR(50)
      ,@District VARCHAR(50)
      ,@Chiefdom VARCHAR(50)
	  ,@Satelite VARCHAR(50)
	  ,@Coordinates VARCHAR(100)
      ,@ItemNo VARCHAR(50)
      ,@ItemDescription VARCHAR(100)
      ,@ItemUnit VARCHAR(50)
      ,@QuantityBags INTEGER
      ,@ItemUnitCost FLOAT
      ,@DSACost1 FLOAT
      ,@DSACost1Description VARCHAR(100)
      ,@DSACost2 FLOAT
      ,@DSACost2Description VARCHAR(100)
      ,@DSACost3 FLOAT
      ,@DSACost3Description VARCHAR(100)
      ,@DSACost4 FLOAT
      ,@DSACost4Description VARCHAR(100)
      ,@DSACost5 FLOAT
      ,@DSACost5Description VARCHAR(100)
      ,@Total FLOAT
      ,@Validated INTEGER
      ,@ValidatedBy VARCHAR(50)
      ,@ValidatedOn VARCHAR(50)
      ,@ModifiedBy VARCHAR(50)
      ,@ModifiedOn DATETIME
      ,@CreatedBy VARCHAR(50)
      ,@CreatedOn DATETIME
	  ,@Status VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;

	 INSERT INTO [dbo].[BulkingReceiptNote] (
        DocNo, BudgetReq, EntryDate, FarmerId, FarmerName, FarmerPhone,
        Province, District, Chiefdom, Satelite, Coordinates,
        ItemNo, ItemDescription, ItemUnit, QuantityBags, ItemUnitCost,
        DSACost1, DSACost1Description, DSACost2, DSACost2Description,
        DSACost3, DSACost3Description, DSACost4, DSACost4Description,
        DSACost5, DSACost5Description, Total,
        Validated, ValidatedBy, ValidatedOn,
        ModifiedBy, ModifiedOn, CreatedBy, CreatedOn, Status
    ) VALUES (
        @DocNo, @BudgetReq, @EntryDate, @FarmerId, @FarmerName, @FarmerPhone,
        @Province, @District, @Chiefdom, @Satelite, @Coordinates,
        @ItemNo, @ItemDescription, @ItemUnit, @QuantityBags, @ItemUnitCost,
        @DSACost1, @DSACost1Description, @DSACost2, @DSACost2Description,
        @DSACost3, @DSACost3Description, @DSACost4, @DSACost4Description,
        @DSACost5, @DSACost5Description, @Total,
        @Validated, @ValidatedBy, @ValidatedOn,
        @ModifiedBy, @ModifiedOn, @CreatedBy, @CreatedOn, @Status
    )
	
END
GO
/****** Object:  StoredProcedure [dbo].[PRCNNGet]    Script Date: 2/18/2024 12:39:51 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[BRNGet]
	   @DocNo varchar(50) 
AS
BEGIN
	SET NOCOUNT ON;

	SELECT * FROM [CMS].[dbo].[BulkingReceiptNote]
	where DocNo = @DocNo

	Select SCOPE_IDENTITY()
END


GO
/****** Object:  StoredProcedure [dbo].[PRCNNGetById]    Script Date: 2/18/2024 12:39:51 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[BRNGetById]
	@DocNo varchar(50) 
AS
BEGIN
	SET NOCOUNT ON;

	Select * from [CMS].[dbo].[BulkingReceiptNote]
	where DocNo like '%'+@DocNo+'%'

END
GO
/****** Object:  StoredProcedure [dbo].[GRNCreate]    Script Date: 2/20/2024 2:50:12 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[GRNCreate] 
	   @DocNo varchar(50)
      ,@EntryDate DateTime
	  ,@LONo varchar(50)
      ,@BudgetReq varchar(50)
      ,@FromLoc varchar(50)
      ,@FromLocName varchar(100)
      ,@ToLoc varchar(50)
      ,@ToLocName varchar(100)
      ,@ItemNo varchar(50)
      ,@ItemDesc varchar(50)
      ,@ItemUnit varchar(50)
      ,@ItemUnitWeight int
      ,@BagsReceived int
	  ,@QtyReceived float
	  ,@UnitPrice float
      ,@TransporterCode varchar(50)
      ,@TransporterName varchar(100)
      ,@Driver varchar(50)
      ,@Id varchar(50)
      ,@Vehicle varchar(50)
      ,@Notes text
	  ,@TransporterCost FLOAT
	  ,@DSACost1 FLOAT
      ,@DSACost1Description VARCHAR(100)
      ,@DSACost2 FLOAT
      ,@DSACost2Description VARCHAR(100)
      ,@DSACost3 FLOAT
      ,@DSACost3Description VARCHAR(100)
      ,@DSACost4 FLOAT
      ,@DSACost4Description VARCHAR(100)
      ,@DSACost5 FLOAT
      ,@DSACost5Description VARCHAR(100)
      ,@Printed varchar(50)
	  ,@CreatedBy varchar(50)
	  ,@CreatedOn datetime
	  ,@ModifiedBy varchar(50)
	  ,@ModifiedOn datetime
AS
BEGIN
	SET NOCOUNT ON;
	IF EXISTS (SELECT * FROM CMS.dbo.GoodsReceivedNote WHERE DocNo = LTRIM(RTRIM(@DocNo)))
	BEGIN
		RETURN 0
	END
	ELSE
	BEGIN TRANSACTION
		INSERT INTO [CMS].[dbo].[GoodsReceivedNote] (
        DocNo, EntryDate, LONo, BudgetReq, FromLoc, FromLocName, ToLoc, ToLocName,
        ItemNo, ItemDesc, ItemUnit, ItemUnitWeight, BagsReceived, QtyReceived, UnitPrice,
        TransporterCode, TransporterName, Driver, Id, Vehicle, Notes,
        TransporterCost, DSACost1, DSACost1Description, DSACost2, DSACost2Description,
        DSACost3, DSACost3Description, DSACost4, DSACost4Description, DSACost5, DSACost5Description,
        Printed, CreatedBy, CreatedOn, ModifiedBy, ModifiedOn
    ) VALUES (
        @DocNo, @EntryDate, @LONo, @BudgetReq, @FromLoc, @FromLocName, @ToLoc, @ToLocName,
        @ItemNo, @ItemDesc, @ItemUnit, @ItemUnitWeight, @BagsReceived, @QtyReceived, @UnitPrice,
        @TransporterCode, @TransporterName, @Driver, @Id, @Vehicle, @Notes,
        @TransporterCost, @DSACost1, @DSACost1Description, @DSACost2, @DSACost2Description,
        @DSACost3, @DSACost3Description, @DSACost4, @DSACost4Description, @DSACost5, @DSACost5Description,
        @Printed, @CreatedBy, @CreatedOn, @ModifiedBy, @ModifiedOn
    )
	
	IF EXISTS (SELECT * FROM CMS.dbo.GoodsReceivedNote WHERE DocNo = LTRIM(RTRIM(@DocNo)))
		UPDATE [dbo].[LoadingOrders] 
			SET Complete = 'Y', 
				Status='Received', 
				Created='Y',
				GRNCreated='Y',
				GRNNo = @DocNo
			WHERE DocNo = @LONo
	COMMIT;
END
GO
/****** Object:  StoredProcedure [dbo].[GRNGetByGRNNo]    Script Date: 2/20/2024 2:50:12 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[GRNGetByDocNo] 
	@DocNo char(20)
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [CMS].[dbo].[GoodsReceivedNote]
	where DocNo like '%'+@DocNo+'%'
	
END


GO
/****** Object:  StoredProcedure [dbo].[GRNGetByLocation]    Script Date: 2/20/2024 2:50:12 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[GRNGetByLocation] 
	@Location nvarchar(100),
	@Year nvarchar(100) = NULL,
	@Page int = 1,
	@rowCount int = 750
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @rowCount2 INT;
	SET @rowCount2 = 5000;
	SELECT * 
FROM [CMS].[dbo].[GoodsReceivedNote]
WHERE (FromLoc = @Location OR ToLoc = @Location) 
ORDER BY EntryDate DESC
	OFFSET (@Page - 1) * @rowCount ROWS
	Fetch next @rowCount2 ROWS ONLY
END


GO
/****** Object:  StoredProcedure [dbo].[GRNUpdate]    Script Date: 2/20/2024 2:50:12 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[GRNUpdate] 
	   @DocNo varchar(50)
      ,@EntryDate DateTime
	  ,@LONo varchar(50)
      ,@BudgetReq varchar(50)
      ,@FromLoc varchar(50)
      ,@FromLocName varchar(100)
      ,@ToLoc varchar(50)
      ,@ToLocName varchar(100)
      ,@ItemNo varchar(50)
      ,@ItemDesc varchar(50)
      ,@ItemUnit varchar(50)
      ,@ItemUnitWeight int
      ,@BagsReceived int
	  ,@QtyReceived float
	  ,@UnitPrice float
      ,@TransporterCode varchar(50)
      ,@TransporterName varchar(100)
      ,@Driver varchar(50)
      ,@Id varchar(50)
      ,@Vehicle varchar(50)
      ,@Notes text
	  ,@TransporterCost FLOAT
	  ,@DSACost1 FLOAT
      ,@DSACost1Description VARCHAR(100)
      ,@DSACost2 FLOAT
      ,@DSACost2Description VARCHAR(100)
      ,@DSACost3 FLOAT
      ,@DSACost3Description VARCHAR(100)
      ,@DSACost4 FLOAT
      ,@DSACost4Description VARCHAR(100)
      ,@DSACost5 FLOAT
      ,@DSACost5Description VARCHAR(100)
      ,@Printed varchar(50)
	  ,@CreatedBy varchar(50)
	  ,@CreatedOn datetime
	  ,@ModifiedBy varchar(50)
	  ,@ModifiedOn datetime
AS
BEGIN
	SET NOCOUNT ON;
	
	BEGIN TRANSACTION
		UPDATE [CMS].[dbo].[GoodsReceivedNote] SET
			EntryDate = @EntryDate,
			LONo = @LONo,
			BudgetReq = @BudgetReq,
			FromLoc = @FromLoc,
			FromLocName = @FromLocName,
			ToLoc = @ToLoc,
			ToLocName = @ToLocName,
			ItemDesc = @ItemDesc,
			ItemUnit = @ItemUnit,
			ItemUnitWeight = @ItemUnitWeight,
			BagsReceived = @BagsReceived,
			QtyReceived = @QtyReceived,
			UnitPrice = @UnitPrice,
			TransporterCode = @TransporterCode,
			TransporterName = @TransporterName,
			Driver = @Driver,
			Id = @Id,
			Vehicle = @Vehicle,
			Notes = @Notes,
			TransporterCost = @TransporterCost,
			DSACost1 = @DSACost1,
			DSACost1Description = @DSACost1Description,
			DSACost2 = @DSACost2,
			DSACost2Description = @DSACost2Description,
			DSACost3 = @DSACost3,
			DSACost3Description = @DSACost3Description,
			DSACost4 = @DSACost4,
			DSACost4Description = @DSACost4Description,
			DSACost5 = @DSACost5,
			DSACost5Description = @DSACost5Description,
			Printed = @Printed,
			ModifiedBy = @ModifiedBy,
			ModifiedOn = @ModifiedOn
		WHERE
			DocNo = @DocNo
	
	COMMIT;

END
GO
/****** Object:  StoredProcedure [dbo].[GRNCreate]    Script Date: 2/20/2024 2:50:12 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[FarmerCreate] 
	@NRCNumber VARCHAR(50) NULL,
    @Names VARCHAR(100) NULL,
    @Province VARCHAR(50) NULL,
    @District VARCHAR(50) NULL,
    @Validated int,
    @CreatedBy VARCHAR(50),
    @ValidatedBy VARCHAR(50),
    @DOB DATE,
    @PhoneNumber VARCHAR(20),
    @Gender CHAR(1),
    @ProducerGroup VARCHAR(100),
    @ModifiedBy VARCHAR(50),
    @ModifiedOn DATETIME,
	@CreatedOn DATETIME,
	@ValidatedOn DATETIME
AS
BEGIN
	SET NOCOUNT ON;
	IF EXISTS (SELECT * FROM CMS.dbo.Farmers WHERE NRCNumber = LTRIM(RTRIM(@NRCNumber)) OR @PhoneNumber = LTRIM(RTRIM(@PhoneNumber)))
	BEGIN
		RETURN 0
	END
	ELSE
	BEGIN TRANSACTION
		INSERT INTO [dbo].[Farmers] (
        NRCNumber,
        Names,
        Province,
        District,
        Validated,
        CreatedBy,
        ValidatedBy,
        DOB,
        PhoneNumber,
        Gender,
        ProducerGroup,
        ModifiedBy,
        ModifiedOn,
		ValidatedOn,
		CreatedOn
    )
    VALUES (
        @NRCNumber,
        @Names,
        @Province,
        @District,
        @Validated,
        @CreatedBy,
        @ValidatedBy,
        @DOB,
        @PhoneNumber,
        @Gender,
        @ProducerGroup,
        @ModifiedBy,
        @ModifiedOn,
		@ValidatedOn,
		@CreatedOn
    )
	
	COMMIT;
END
GO
/****** Object:  StoredProcedure [dbo].[FarmersGetFromNrc]    Script Date: 2/20/2024 3:31:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-----------------------------------------------------------------------------------------------------------------------------------------
ALTER PROCEDURE [dbo].[FarmersGetFromNrc]
	@nrc nvarchar(100)
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [dbo].[Farmers]
	where NRCNumber = @nrc OR PhoneNumber = @nrc
END

GO
/****** Object:  StoredProcedure [dbo].[FarmersUpdate]    Script Date: 2/20/2024 3:38:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
ALTER PROCEDURE [dbo].[FarmersUpdate]
	@Id int, 
	@NRCNumber VARCHAR(50) NULL,
    @Names VARCHAR(100) NULL,
    @Province VARCHAR(50) NULL,
    @District VARCHAR(50) NULL,
    @Validated int,
    @CreatedBy VARCHAR(50),
    @ValidatedBy VARCHAR(50),
    @DOB DATE,
    @PhoneNumber VARCHAR(20),
    @Gender CHAR(1),
    @ProducerGroup VARCHAR(100),
    @ModifiedBy VARCHAR(50),
    @ModifiedOn DATETIME,
	@CreatedOn DATETIME,
	@ValidatedOn DATETIME
AS
BEGIN
	SET NOCOUNT ON;
	Update [dbo].[Farmers]
	SET
        NRCNumber = @NRCNumber,
        Names = @Names,
        Province = @Province,
        District = @District,
        Validated = @Validated,
        CreatedBy = @CreatedBy,
        ValidatedBy = @ValidatedBy,
        DOB = @DOB,
        PhoneNumber = @PhoneNumber,
        Gender = @Gender,
        ProducerGroup = @ProducerGroup,
        ModifiedBy = @ModifiedBy,
        ModifiedOn = @ModifiedOn,
        CreatedOn = @CreatedOn,
        ValidatedOn = @ValidatedOn
    WHERE
        Id = @Id;
END
GO
/****** Object:  StoredProcedure [dbo].[FarmersCreate]    Script Date: 2/20/2024 3:53:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[CooperativeCreate]
	@RefNo VARCHAR(50),
    @Description VARCHAR(255),
    @ProvinceCode VARCHAR(50),
    @ProvinceName VARCHAR(100),
    @DistrictCode VARCHAR(50),
    @DistrictName VARCHAR(100),
    @FscCode VARCHAR(50),
    @FscName VARCHAR(100),
    @ChiefdomCode VARCHAR(50),
    @ChiefdomName VARCHAR(100),
    @Distance FLOAT,
    @MembershipFee FLOAT,
    @CreatedBy VARCHAR(50),
    @CreatedDate DATETIME,
    @ModifyBy VARCHAR(50),
    @ModifyDate DATETIME,
    @Status INT
AS
BEGIN
    INSERT INTO [dbo].[Cooperatives] (RefNo, Description, ProvinceCode, ProvinceName, DistrictCode, DistrictName, FscCode, FscName, ChiefdomCode, ChiefdomName, Distance, MembershipFee, CreatedBy, CreatedDate, ModifyBy, ModifyDate, Status)
    VALUES (@RefNo, @Description, @ProvinceCode, @ProvinceName, @DistrictCode, @DistrictName, @FscCode, @FscName, @ChiefdomCode, @ChiefdomName, @Distance, @MembershipFee, @CreatedBy, @CreatedDate, @ModifyBy, @ModifyDate, @Status);

	SELECT SCOPE_IDENTITY();
END
GO
/****** Object:  StoredProcedure [dbo].[FarmersDelete]    Script Date: 2/20/2024 3:53:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[CooperativeDelete]
	@Id int
AS
BEGIN
	SET NOCOUNT ON;
	Delete from [dbo].[Cooperatives]
	where Id = @Id
END
GO
/****** Object:  StoredProcedure [dbo].[FarmersGet]    Script Date: 2/20/2024 3:53:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-----------------------------------------------------------------------------------------------------------------------------------------
CREATE PROCEDURE [dbo].[CooperativeGet]
	@Id int
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [dbo].[Cooperatives]
	where Id = @Id
END
GO
/****** Object:  StoredProcedure [dbo].[FarmersUpdate]    Script Date: 2/20/2024 3:53:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[CooperativeUpdate]
	@Id int, 
	@RefNo VARCHAR(50),
    @Description VARCHAR(255),
    @ProvinceCode VARCHAR(50),
    @ProvinceName VARCHAR(100),
    @DistrictCode VARCHAR(50),
    @DistrictName VARCHAR(100),
    @FscCode VARCHAR(50),
    @FscName VARCHAR(100),
    @ChiefdomCode VARCHAR(50),
    @ChiefdomName VARCHAR(100),
    @Distance FLOAT,
    @MembershipFee FLOAT,
    @CreatedBy VARCHAR(50),
    @CreatedDate DATETIME,
    @ModifyBy VARCHAR(50),
    @ModifyDate DATETIME,
    @Status INT
AS
BEGIN
	SET NOCOUNT ON;
	Update [dbo].[Cooperatives]
	SET RefNo = @RefNo,
        Description = @Description,
        ProvinceCode = @ProvinceCode,
        ProvinceName = @ProvinceName,
        DistrictCode = @DistrictCode,
        DistrictName = @DistrictName,
        FscCode = @FscCode,
        FscName = @FscName,
        ChiefdomCode = @ChiefdomCode,
        ChiefdomName = @ChiefdomName,
        Distance = @Distance,
        MembershipFee = @MembershipFee,
        CreatedBy = @CreatedBy,
        CreatedDate = @CreatedDate,
        ModifyBy = @ModifyBy,
        ModifyDate = @ModifyDate,
        Status = @Status
    WHERE Id = @Id
END
GO
/****** Object:  Table [dbo].[Devices]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Devices](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](150) NOT NULL,
	[DeviceId] [nvarchar](250) NOT NULL,
	[DeviceStatusId] [int] NULL,
	[lastSync] [datetime2](7) NULL,
	[DateCreated] [datetime2](7) NOT NULL,
	[DeviceBearerId] [int] NULL,
	[DeviceSupervisorId] [int] NULL,
	[SateliteId] [nvarchar](50) NULL,
	[SerialNumber] [nvarchar](150) NOT NULL,
	[LastPrcnNumber] [nvarchar](100) NULL,
	[Location] [nvarchar](50) NULL,
	[Prefix] [nvarchar](50) NULL,
 CONSTRAINT [PK_Devices] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DeviceStatus]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DeviceStatus](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](150) NOT NULL,
 CONSTRAINT [PK_DeviceStatus] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Devices] ON 
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (209, N'Mkumbudzi - 0769735734', N'c252f8c7995246ee', 1, NULL, CAST(N'2022-07-26T13:47:08.8600000' AS DateTime2), 140, 141, N'EA0113', N'PFQWEAKZAIPVAEDA', NULL, N'EA0113', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (217, N'Zemba', N'78c0275e148ba619', 1, NULL, CAST(N'2022-07-27T08:24:45.2666667' AS DateTime2), 162, 179, N'EA0119', N'JNCYLF9999999999', NULL, N'EA0119', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (218, N'Mangwe - 0769735798', N'ff8cc01d367f9807', 1, NULL, CAST(N'2022-07-27T11:01:02.9100000' AS DateTime2), 175, 177, N'EA0111', N'NZTC99VSSG5HLZT8', NULL, N'EA0111', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (219, N'Chanjowe - 0972562125', N'c62036ecb4ace3f3', 1, NULL, CAST(N'2022-07-27T15:45:50.8500000' AS DateTime2), 160, 202, N'EA0104', N'CQSOUSTW99999999', NULL, N'EA0104', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (220, N'Manje - 950020637', N'5e24a34195416289', 1, NULL, CAST(N'2022-07-27T18:44:14.1800000' AS DateTime2), 176, 148, N'EA0112', N'7TSGGMCQNJTSTCQW', NULL, N'EA0112', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (221, N'Chilenga - 950020490', N'488dada065d76b5c', 1, NULL, CAST(N'2022-07-27T23:34:33.5833333' AS DateTime2), 164, 198, N'EA0105', N'A6FMPVW899999999', NULL, N'EA0105', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (222, N'Kapachi - 0972563136', N'84b71b8685f09be2', 1, NULL, CAST(N'2022-07-27T23:47:15.6800000' AS DateTime2), 172, 201, N'EA0108', N'KBWKKBNZ8PMVMBT8', NULL, N'EA0108', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (223, N'Chanida - 0961175390', N'f394128556d7b802', 1, NULL, CAST(N'2022-07-27T23:55:18.9866667' AS DateTime2), 157, 197, N'EA0103', N'EYBQW8IZ9HMBZLI7', NULL, N'EA0103', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (224, N'Chamandala - 950020647', N'12935091c77d233b', 1, NULL, CAST(N'2022-07-28T00:00:11.9633333' AS DateTime2), 154, 155, N'EA0102', N'TSNN7L5LCAR8CAQG', NULL, N'EA0102', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (225, N'Taferansoni - 950020338', N'cde5916880ef5af3', 1, NULL, CAST(N'2022-07-28T00:03:02.5900000' AS DateTime2), 156, 158, N'EA0118', N'FQDI5DCE99999999', NULL, N'EA0118', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (226, N'Kabvumo - 950020726', N'8c287943f9e0487', 1, NULL, CAST(N'2022-07-28T00:11:28.6033333' AS DateTime2), 168, 166, N'EA0106', N'G6WSINQO99999999', NULL, N'EA0106', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (227, N'Zingalume - 950020350', N'e4185e7e5ece0863', 1, NULL, CAST(N'2022-07-28T00:18:18.0066667' AS DateTime2), 165, 167, N'EA0120', N'AESK89PV99999999', NULL, N'EA0120', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (228, N'Kalemba - 950020529', N'38519b03848c5ab7', 1, NULL, CAST(N'2022-07-28T00:23:51.2700000' AS DateTime2), 169, 199, N'EA0107', N'U4HIOJN799999999', NULL, N'EA0107', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (229, N'Msakanyama - 0972563141', N'5f0be343472fbc4c', 1, NULL, CAST(N'2022-07-28T00:28:04.5166667' AS DateTime2), 142, 143, N'EA0114', N'EEJF599H99999999', NULL, N'EA0114', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (230, N'Mwangazi - 950021039', N'4ac543e427e8c195', 1, NULL, CAST(N'2022-07-28T00:35:40.9066667' AS DateTime2), 196, 170, N'EA0116', N'M7VWBMW899999999', NULL, N'EA0116', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (232, N'Katembwe - 950020851', N'fbd76396d52651b0', 1, NULL, CAST(N'2022-07-28T00:44:57.3933333' AS DateTime2), 174, 173, N'EA0109', N'USEERSIV99999999', NULL, N'EA0109', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (233, N'Msokosera - 950021039', N'ffb72b5edb359c27', 1, NULL, CAST(N'2022-07-28T01:15:24.2666667' AS DateTime2), 144, 146, N'EA0115', N'LFSS55UCVO65GIAY', NULL, N'EA0115', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (234, N'ISOKO  - 0950020624', N'376affa650bbdafd', 1, NULL, CAST(N'2022-07-28T11:28:13.7866667' AS DateTime2), 105, 101, N'NT0505', N'8985OJNBZS49E6T4', NULL, N'NT0505', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (236, N'NORAD-0950021026', N'fcf7593d07ae7487', 1, NULL, CAST(N'2022-07-29T09:18:51.8333333' AS DateTime2), 114, 115, N'NT0521', N'LFOVZHSW99999999', NULL, N'NT0521', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (237, N'KALONGOLA - 0950021170', N'74a8a9e3ceab2d4d', 1, NULL, CAST(N'2022-07-29T09:58:10.9733333' AS DateTime2), 126, 127, N'NT0507', N'TSEIRGW48DK7KNVG', NULL, N'NT0507', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (238, N'CHITIMBWA  - 0950020514', N'c0edfb2316ff9e9b', 1, NULL, CAST(N'2022-07-29T10:11:21.6166667' AS DateTime2), 93, 96, N'NT0504', N'JZLJ9TJ799999999', NULL, N'NT0504', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (239, N'KAVUMBU-0950020693', N'd152046935e5e988', 1, NULL, CAST(N'2022-07-29T10:11:25.8400000' AS DateTime2), 124, 125, N'NT0510', N'NVKRPJGIDEINBI6P', NULL, N'NT0510', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (241, N'KALONDA  -0950021077', N'94b9338ad9e1285a', 1, NULL, CAST(N'2022-07-29T10:32:12.6000000' AS DateTime2), 123, 118, N'NT0506', N'VKEQZH45SGVCVC49', NULL, N'NT0506', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (243, N'CHINAKILA-0976877044', N'2f1a81ebfc891a0b', 1, NULL, CAST(N'2022-07-29T11:34:12.1400000' AS DateTime2), 89, 88, N'NT0503', N'IVSOI7JRLVQ8T4W8', NULL, N'NT0503', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (244, N'KASIMANGO-0950020337', N'172452ce316e445f', 1, NULL, CAST(N'2022-07-29T11:45:43.2666667' AS DateTime2), 133, 112, N'NT0509', N'9TBYAA8TYT6DYS89', NULL, N'NT0509', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (248, N'MUSOMBIZI-0950020843', N'4a8e708b41be19e3', 1, NULL, CAST(N'2022-07-29T12:27:16.9966667' AS DateTime2), 117, 116, N'NT0513', N'J7E6ZTPZEMB6FYAU', NULL, N'NT0513', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (249, N'JEKAPU - 0950020959', N'cb2061c5e3d3b5df', 1, NULL, CAST(N'2022-07-29T12:35:02.7800000' AS DateTime2), 106, 107, N'NT0502', N'UWKVWGHM99999999', NULL, N'NT0502', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (250, N'KALAMBWE - 0950020558', N'1f0bdeeb1b10f750', 1, NULL, CAST(N'2022-07-29T12:49:52.7700000' AS DateTime2), 110, 113, N'NT0525', N'BQ69UWNN99999999', NULL, N'NT0525', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (251, N'SHIMWALOTA -0950020728', N'c1a866120d638a9c', 1, NULL, CAST(N'2022-07-29T12:56:20.6300000' AS DateTime2), 111, 135, N'NT0523', N'AY4H6TAYQ885NBEA', NULL, N'NT0523', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (252, N'KABAMBA  -0950020862', N'55d4c43759809cc5', 1, NULL, CAST(N'2022-07-29T13:03:20.1833333' AS DateTime2), 108, 109, N'NT0519', N'WOOJVWJF99999999', NULL, N'NT0519', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (253, N'CHIPOTE  -0950021168', N'b540e869d62d6dd2', 1, NULL, CAST(N'2022-07-29T13:12:45.3433333' AS DateTime2), 92, 90, N'NT0514', N'T8RO8HPJSO79Q8IN', NULL, N'NT0514', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (257, N'CHAULU   -0950020524', N'821c011978ae4bd', 1, NULL, CAST(N'2022-07-29T14:37:21.5766667' AS DateTime2), 85, 97, N'NT0501', N'LN5LAIGM99999999', NULL, N'NT0501', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (258, N'KOPEKA  -0950020498', N'f1c921db654f332', 1, NULL, CAST(N'2022-07-29T14:47:19.0233333' AS DateTime2), 121, 122, N'NT0511', N'KJFURKZTUKWSTSGE', NULL, N'NT0511', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (260, N'KANZOMBO  -0950020383', N'259a3fefe1be1e85', 1, NULL, CAST(N'2022-07-30T17:18:23.1200000' AS DateTime2), 180, 181, N'NT0517', N'9LUCCAVW99999999', NULL, N'NT0517', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (261, N'Sinalo - 950020916', N'38e0ed79dd78e722', 1, NULL, CAST(N'2022-07-31T18:58:01.8666667' AS DateTime2), 152, 150, N'EA0117', N'7D75SKAI8S9P7HVO', NULL, N'EA0117', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (264, N'CHIBOTE     -0950020393', N'cbc9b6141fd6a5cc', 1, NULL, CAST(N'2022-08-02T14:17:51.7100000' AS DateTime2), 86, 87, N'NT0515', N'LRCQIBCU99999999', NULL, N'NT0515', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (265, N'FUNDIAMALI - 0950021178', N'216c6e5f31ea2d88', 1, NULL, CAST(N'2022-08-10T08:00:30.1733333' AS DateTime2), 84, 98, N'NT0524', N'QSHA7D6TMRLJF6NN', NULL, N'NT0524', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (267, N'Mpulungu Central 0950020860', N'94766113da991639', 1, NULL, CAST(N'2022-08-19T16:15:18.5633333' AS DateTime2), 120, 119, N'NT0512', N'D6ZHZ9HA9DVSIF49', NULL, N'NT0512', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (272, N'Ciontek', N'4a8e708b41be19e3', 1, NULL, CAST(N'2022-09-15T16:07:37.5566667' AS DateTime2), 117, 116, N'NT0513', N'J7E6ZTPZEMB6FYAU', NULL, N'NT0513', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (274, N'Ciontek', N'f85dd3eeda54247b', 1, NULL, CAST(N'2022-09-20T08:38:16.3466667' AS DateTime2), 2334, 2334, N'CE02H1', N'YTIZCITW99999999', NULL, N'CE02H1', N'A04')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (275, N'Z91', N'3394822638d229c7', 1, NULL, CAST(N'2022-10-06T08:33:05.2700000' AS DateTime2), 200, 200, N'NT01H1', N'0300221120150995', NULL, N'NT01H1', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (276, N'Z91', N'7755bcdd86cea36b', 1, NULL, CAST(N'2022-10-11T17:00:08.3766667' AS DateTime2), 203, 203, N'LSH1', N'0300221120150972', NULL, N'LSH1', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (277, N'Z91', N'10bbfad7cf396460', 1, NULL, CAST(N'2022-10-19T11:41:44.2933333' AS DateTime2), 1203, 1204, N'EA0121', N'0300221120150466', NULL, N'EA0121', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (278, N'Z91', N'f9c35c5232dad3ae', 1, NULL, CAST(N'2022-10-19T12:40:04.6400000' AS DateTime2), 1205, 1206, N'EA0123', N'0300221120150961', NULL, N'EA0123', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (279, N'Z91', N'ac41a3a8f9290a94', 1, NULL, CAST(N'2022-10-20T17:15:32.4633333' AS DateTime2), 1207, 1208, N'NT0248', N'0300221120150441', NULL, N'NT0248', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (280, N'Z91', N'572f4ee3c8235c11', 1, NULL, CAST(N'2022-11-21T09:30:48.0300000' AS DateTime2), 1250, 1250, N'EA0203', N'0300221120152675', NULL, N'EA0203', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (281, N'Z91', N'0cbea880080b8039', 1, NULL, CAST(N'2022-11-25T10:51:58.9033333' AS DateTime2), 1251, 1251, N'EA0401', N'0300221120152689', NULL, N'EA0401', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (282, N'Infinix', N'17f59f31885a2dd4', 1, NULL, CAST(N'2023-03-06T16:42:02.8366667' AS DateTime2), 1252, 1252, N'LS0406', N'Infinix Hot 10', NULL, N'LS0406', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (283, N'Z91', N'9c47615b501da86c', 1, NULL, CAST(N'2023-03-06T16:57:06.9966667' AS DateTime2), 1252, 2361, N'CE0218', N'0300221120150700', NULL, N'CE0218', N'A05')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (284, N'Ciontek', N'f85dd3eeda54247b', 1, NULL, CAST(N'2023-03-06T17:17:52.0666667' AS DateTime2), 1252, 1252, N'LS0406', N'YTIZCITW6676767', NULL, N'LS0406', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (285, N'Z91', N'59440b128ae24dfe', 1, NULL, CAST(N'2023-03-06T17:49:45.9533333' AS DateTime2), 85, 85, N'NT0501', N'0300221120150701', NULL, N'NT0501', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (286, N'google', N'3e73ca361cf32059', 0, NULL, CAST(N'2023-03-09T15:19:08.5366667' AS DateTime2), 0, 0, NULL, N'Test10', NULL, NULL, NULL)
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (287, N'Z91', N'c5644e45e440d36f', 1, NULL, CAST(N'2023-03-20T10:28:36.5333333' AS DateTime2), 2475, 2476, N'NW0501', N'0300221120150992', NULL, N'NW0501', N'A05')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (288, N'Z91', N'9e2610cbb08ad997', 1, NULL, CAST(N'2023-03-20T10:49:14.2100000' AS DateTime2), 2376, 2377, N'NW0603', N'0300222060194158', NULL, N'NW0603', N'A13')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (289, N'google', N'3e73ca361cf32059', 1, NULL, CAST(N'2023-03-20T15:34:40.6200000' AS DateTime2), 1253, 1252, N'CE0218', N'123321', NULL, N'CE0218', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (290, N'samsung', N'e4df27898d508afb', 1, NULL, CAST(N'2023-03-27T09:28:58.7400000' AS DateTime2), 1256, 1256, N'EA03H1', N'R9AN30VE7XJ', NULL, N'EA03H1', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (291, N'samsung', N'f2bf05668016bb36', 0, NULL, CAST(N'2023-03-28T10:05:54.3633333' AS DateTime2), 0, 0, NULL, N'ne12345test', NULL, NULL, NULL)
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (292, N'HT9', N'0547537050002682', 1, NULL, CAST(N'2023-03-28T14:13:42.0600000' AS DateTime2), 1253, 1253, N'CE0221', N'0547537050002682', NULL, N'CE0221', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (293, N'Infinix', N'7203d9d1e3aaaf5d', 1, NULL, CAST(N'2023-03-28T16:15:53.3600000' AS DateTime2), 1253, 1253, N'CE0221', N'12345678', NULL, N'CE0221', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (294, N'Z91', N'lumezi', 1, NULL, CAST(N'2023-04-04T10:35:52.5133333' AS DateTime2), 2491, 2492, N'EA0420', N'0300221120153222', NULL, N'EA0420', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (295, N'Z91', N'9c47615b501da86c', 1, NULL, CAST(N'2023-04-04T22:29:53.7300000' AS DateTime2), 2334, 2334, N'CE02H1', N'03002211201507009', NULL, N'CE02H1', N'A04')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (296, N'Z91', N'e53b2a7596a3e765', 1, NULL, CAST(N'2023-04-05T10:01:41.9166667' AS DateTime2), 2376, 2377, N'NW0603', N'0300221120153101', NULL, N'NW0603', N'A05')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (297, N'Z91', N'580346e03eaafb77', 1, NULL, CAST(N'2023-04-05T11:17:30.3000000' AS DateTime2), 2428, 2429, N'LP0424', N'0300221120153218', NULL, N'LP0424', N'A06')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (298, N'Z91', N'3a223f5ac33ea11d', 1, NULL, CAST(N'2023-04-05T16:00:05.8466667' AS DateTime2), 2437, 2438, N'LP0614', N'0300221120151928', NULL, N'LP0614', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (299, N'Z91', N'NGOLI 0951595745', 1, NULL, CAST(N'2023-04-06T16:20:50.7666667' AS DateTime2), 2457, 2458, N'NT0117', N'0300221120152151', NULL, N'NT0117', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (300, N'Z91', N'MUNGWI CHIMBA MAIN ', 1, NULL, CAST(N'2023-04-06T20:04:49.4833333' AS DateTime2), 1267, 1265, N'NT06H3', N'0300221120152362', NULL, N'NT06H3', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (301, N'Z91', N'MUNGWI MAKASA HOLDING', 1, NULL, CAST(N'2023-04-06T20:08:31.0300000' AS DateTime2), 1266, 1266, N'NT06H2', N'0300221120152341', NULL, N'NT06H2', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (302, N'Z91', N'd4c3743e18e4b342', 1, NULL, CAST(N'2023-04-07T08:43:54.0300000' AS DateTime2), 1270, 1271, N'CE0601', N'0300221120153237', NULL, N'CE0601', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (303, N'Mawaya Kawambwa LP Z91', N'57373e31d1a17909', 1, NULL, CAST(N'2023-04-07T08:45:16.7266667' AS DateTime2), 2488, 2487, N'LP0116', N'0300221120151895', NULL, N'LP0116', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (304, N'Z91', N'87aaa56d4ac8c36c', 1, NULL, CAST(N'2023-04-07T16:14:13.7333333' AS DateTime2), 2488, 2487, N'LP0116', N'0300221120153279', NULL, N'LP0116', N'A07')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (305, N'Z91', N'd452a8d4c17e991d', 1, NULL, CAST(N'2023-04-07T16:32:24.8500000' AS DateTime2), 2437, 2438, N'LP0614', N'0300221120151933', NULL, N'LP0614', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (306, N'Z91', N'Luano/Masansa', 1, NULL, CAST(N'2023-04-08T06:53:32.9300000' AS DateTime2), 2428, 2429, N'LP0424', N'0300221120151904', NULL, N'LP0424', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (307, N'Z91', N'Mbala Main', 1, NULL, CAST(N'2023-04-08T11:40:43.1066667' AS DateTime2), 1280, 1279, N'NT03H1', N'0300221120152380', NULL, N'NT03H1', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (308, N'Z91', N'KAKA', 1, NULL, CAST(N'2023-04-08T12:23:46.6633333' AS DateTime2), 1287, 1286, N'NT03H2', N'0300221120152342', NULL, N'NT03H2', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (309, N'Z91', N'MWAMBA  HOLDING', 1, NULL, CAST(N'2023-04-08T12:31:30.6833333' AS DateTime2), 1284, 1285, N'NT03H3', N'0300221120152379', NULL, N'NT03H3', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (310, N'Z91', N'VYAMBA/MPULUNGU MAIN 0957663835', 1, NULL, CAST(N'2023-04-09T08:57:50.2000000' AS DateTime2), 1293, 1293, N'NT05H1', N'0300221120152406', NULL, N'NT05H1', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (311, N'Z91', N'Tuyu-Luano', 1, NULL, CAST(N'2023-04-09T10:16:25.1900000' AS DateTime2), 2488, 2487, N'LP0116', N'0300221120153234', NULL, N'LP0116', N'A06')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (312, N'Z91', N'a2999b35214698e6', 1, NULL, CAST(N'2023-04-10T10:33:18.5066667' AS DateTime2), 2437, 2438, N'LP0614', N'0300221120151898', NULL, N'LP0614', N'A05')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (313, N'Z91', N'Chalilo', 1, NULL, CAST(N'2023-04-10T10:33:35.6266667' AS DateTime2), 2488, 2487, N'LP0116', N'0300221120153273', NULL, N'LP0116', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (314, N'Z91', N'MPOROKOSO 0951595722', 1, NULL, CAST(N'2023-04-10T12:03:51.8533333' AS DateTime2), 1268, 1269, N'NT04H1', N'0300221120152369', NULL, N'NT04H1', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (315, N'Z91', N'KASAMA MAIN  0951595744', 1, NULL, CAST(N'2023-04-11T09:16:01.3300000' AS DateTime2), 1262, 1264, N'NT01H1', N'0300221120152340', NULL, N'NT01H1', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (316, N'Z91', N'72def9ee74c0902c', 1, NULL, CAST(N'2023-04-11T09:35:55.4566667' AS DateTime2), 1302, 1254, N'NT0101', N'0300221120152365', NULL, N'NT0101', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (317, N'Z91', N'Mulanshi', 1, NULL, CAST(N'2023-04-11T09:43:14.3333333' AS DateTime2), 1304, 1265, N'NT01H4', N'0300221120152372', NULL, N'NT01H4', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (318, N'Z91', N'Chiombo  Holding 0951595720', 1, NULL, CAST(N'2023-04-11T10:13:54.7166667' AS DateTime2), 1302, 1302, N'NT01H2', N'0300221120152367', NULL, N'NT01H2', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (319, N'Z91', N'Luwingu Main. 0951595732', 1, NULL, CAST(N'2023-04-11T11:48:35.5066667' AS DateTime2), 1307, 1306, N'NT02H1', N'0300221120152440', NULL, N'NT02H1', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (320, N'Z91', N'Matipa Holding  0951595723', 1, NULL, CAST(N'2023-04-11T11:50:49.3533333' AS DateTime2), 1309, 1308, N'NT02H2', N'0300221120152368', NULL, N'NT02H2', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1315, N'Z91', N'Mpika', 1, NULL, CAST(N'2023-04-13T09:03:16.9533333' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153224', NULL, N'MC04H1', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1316, N'Z91', N'5694bfa826a06f4b', 1, NULL, CAST(N'2023-04-13T09:10:48.0000000' AS DateTime2), 2376, 2377, N'NW0603', N'0300221120153275', NULL, N'NW0603', N'A06')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1318, N'samsung', N'd0781a849c76eba3', 1, NULL, CAST(N'2023-04-13T16:52:16.0800000' AS DateTime2), 2310, 2310, N'EA03H2', N'RZ8T61ES8SJ', NULL, N'EA03H2', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1319, N'Z91', N'8aabe36b8639327c', 1, NULL, CAST(N'2023-04-13T17:27:56.7900000' AS DateTime2), 2475, 2476, N'NW0501', N'0300221120151479', NULL, N'NW0501', N'A04')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1320, N'Z91', N'e789702ccdfb9bb4', 1, NULL, CAST(N'2023-04-13T17:35:03.4566667' AS DateTime2), 2475, 2476, N'NW0501', N'0300221120151471', NULL, N'NW0501', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1321, N'Z91', N'c38fb507a199a939', 1, NULL, CAST(N'2023-04-13T18:25:33.9900000' AS DateTime2), 2475, 2476, N'NW0501', N'0300221120151400', NULL, N'NW0501', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1322, N'Z91', N'Kamisamba - Chavuma', 1, NULL, CAST(N'2023-04-14T16:41:59.4033333' AS DateTime2), 2316, 2317, N'NW0104', N'0300221120151931', NULL, N'NW0104', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1323, N'Z91', N'Kawambwa-0951595733', 1, NULL, CAST(N'2023-04-14T17:47:17.3400000' AS DateTime2), 2315, 2314, N'LP03H1', N'0300221120151535', NULL, N'LP03H1', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1324, N'Z91', N'Nchelenge Main-0951595739', 1, NULL, CAST(N'2023-04-15T10:27:10.5466667' AS DateTime2), 2318, 2318, N'LP07H1', N'0300221120151457', NULL, N'LP07H1', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1325, N'Z91', N'308c8ea8299397e5', 1, NULL, CAST(N'2023-04-15T12:37:11.8033333' AS DateTime2), 2376, 2377, N'NW0603', N'0300221120151520', NULL, N'NW0603', N'A08')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1326, N'Z91', N'6b57cd3d1cc38f56', 1, NULL, CAST(N'2023-04-15T13:08:22.5333333' AS DateTime2), 2488, 2487, N'LP0116', N'0300221120153245', NULL, N'LP0116', N'A04')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1327, N'Z91', N'Kaputa Main-0951595738', 1, NULL, CAST(N'2023-04-16T08:50:00.5533333' AS DateTime2), 2324, 2323, N'LP02H1', N'0300221120151396', NULL, N'LP02H1', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1328, N'Z91', N'Samfya Main', 1, NULL, CAST(N'2023-04-16T09:19:23.1366667' AS DateTime2), 2360, 2359, N'LP0301', N'0300221120153214', NULL, N'LP0301', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1329, N'Z91', N'19ee5d3a200cdd04', 1, NULL, CAST(N'2023-04-16T11:41:28.2700000' AS DateTime2), 2376, 2377, N'NW0603', N'0300221120151488', NULL, N'NW0603', N'A06')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1330, N'Z91', N'MWANSA KOMBE-LP', 1, NULL, CAST(N'2023-04-16T15:52:29.8433333' AS DateTime2), 2487, 2487, N'LP0116', N'0300221120153197', NULL, N'LP0116', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1331, N'Z91', N'WS01H2- kaoma', 1, NULL, CAST(N'2023-04-17T09:09:33.1400000' AS DateTime2), 2364, 2363, N'WS01H2', N'0300221120151946', NULL, N'WS01H2', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1332, N'Z91', N'Mansa Main-0951595737', 1, NULL, CAST(N'2023-04-17T10:01:15.6433333' AS DateTime2), 2329, 2312, N'LP04H1', N'0300221120150922', NULL, N'LP04H1', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1333, N'xiaomi', N'JM-Training', 3, NULL, CAST(N'2023-04-18T11:04:08.2200000' AS DateTime2), 2306, 2306, N'LP08H1', N'864277040052903', NULL, N'LP08H1', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1334, N'Z91', N'Samfya', 1, NULL, CAST(N'2023-05-03T10:49:58.7866667' AS DateTime2), 2488, 2487, N'LP0116', N'0300221120153293', NULL, N'LP0116', N'A05')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1335, N'Z91', N'Charles-0955420809', 1, NULL, CAST(N'2023-05-03T10:50:49.0000000' AS DateTime2), 2377, 2376, N'NW0603', N'0300221120153302', NULL, N'NW0603', N'A04')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1337, N'Z91', N'mwachisompola main-0977569126', 1, NULL, CAST(N'2023-05-03T12:35:40.3466667' AS DateTime2), 2475, 2476, N'NW0501', N'0300221120153285', NULL, N'NW0501', N'A06')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1338, N'Z91', N'Kalubula Luano-0977569126', 1, NULL, CAST(N'2023-05-03T12:36:21.8633333' AS DateTime2), 2493, 2494, N'CE0706', N'0300221120153294', NULL, N'CE0706', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1339, N'Z91', N'Mika Main', 1, NULL, CAST(N'2023-05-03T12:40:14.0333333' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153316', NULL, N'MC04H1', N'A05')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1340, N'Z91', N'Chankhanga-', 1, NULL, CAST(N'2023-05-03T12:40:34.0100000' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153299', NULL, N'MC04H1', N'A09')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1341, N'Z91', N'Demu-260979130884', 1, NULL, CAST(N'2023-05-03T14:08:12.0400000' AS DateTime2), 2354, 2355, N'SB0107', N'0300221120153300', NULL, N'SB0107', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1342, N'Z91', N'Kalubula Luano-0976569126', 1, NULL, CAST(N'2023-05-04T08:01:50.4400000' AS DateTime2), 2493, 2494, N'CE0706', N'0300221120153263', NULL, N'CE0706', N'A05')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1343, N'Z91', N'c41c0a0ff5f142b4', 1, NULL, CAST(N'2023-05-04T10:02:38.5500000' AS DateTime2), 2475, 2476, N'NW0501', N'0300221120153303', NULL, N'NW0501', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1344, N'Z91', N'A06', 1, NULL, CAST(N'2023-05-04T12:59:47.8800000' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153297', NULL, N'MC04H1', N'A10')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1345, N'Z91', N'Nkeyema Holding - 0972391328', 1, NULL, CAST(N'2023-05-05T09:11:38.9533333' AS DateTime2), 2364, 2363, N'WS01H2', N'0300221120153292', NULL, N'WS01H2', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1346, N'Z91', N'Mphomwa', 1, NULL, CAST(N'2023-05-10T22:25:07.9600000' AS DateTime2), 2368, 2369, N'EA0502', N'0300221120152909', NULL, N'EA0502', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1347, N'Z91', N'Chipata Main Holdig', 1, NULL, CAST(N'2023-05-10T23:19:25.8966667' AS DateTime2), 2370, 2371, N'EA03H1', N'0300221120152712', NULL, N'EA03H1', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1348, N'Z91', N'1ed40948d5fbed75', 1, NULL, CAST(N'2023-05-11T09:02:45.9000000' AS DateTime2), 2475, 2476, N'NW0501', N'0300221120151482', NULL, N'NW0501', N'A07')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1349, N'Z91', N'b6b3736a2a34b991', 1, NULL, CAST(N'2023-05-11T09:53:20.0966667' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153298', NULL, N'MC04H1', N'A12')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1350, N'Z91', N'ea8bafe73f3dc5d4', 1, NULL, CAST(N'2023-05-11T10:53:50.2100000' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120151456', NULL, N'MC04H1', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1351, N'Z91', N'Kalubula Luano-0976569126', 1, NULL, CAST(N'2023-05-12T05:06:35.7966667' AS DateTime2), 2493, 2494, N'CE0706', N'0300221120153290', NULL, N'CE0706', N'A04')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1352, N'Z91', N'Kalubula Luano-0976569126', 1, NULL, CAST(N'2023-05-12T05:19:26.3366667' AS DateTime2), 2493, 2494, N'CE0706', N'0300221120153105', NULL, N'CE0706', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1353, N'Z91', N'Kalubula Luano-0976569126', 1, NULL, CAST(N'2023-05-12T05:29:23.5533333' AS DateTime2), 2493, 2494, N'CE0706', N'0300221120153304', NULL, N'CE0706', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1354, N'Z91', N'78f3d2ab1368456d', 1, NULL, CAST(N'2023-05-12T09:36:17.2800000' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153295', NULL, N'MC04H1', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1355, N'Z91', N'Chalabesa - Mpika', 1, NULL, CAST(N'2023-05-12T10:12:07.2733333' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153288', NULL, N'MC04H1', N'A11')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1356, N'Z91', N'abbd20165c40004e', 1, NULL, CAST(N'2023-05-12T10:20:23.5300000' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153296', NULL, N'MC04H1', N'A04')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1357, N'Z91', N'e38f2b5838d8e4b6', 1, NULL, CAST(N'2023-05-12T10:26:15.9733333' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153286', NULL, N'MC04H1', N'A06')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1358, N'Z91', N'6be5e8361409b0eb', 1, NULL, CAST(N'2023-05-12T10:33:09.3266667' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153301', NULL, N'MC04H1', N'A07')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1359, N'Z91', N'b6ff6e8c85a9b22b', 1, NULL, CAST(N'2023-05-12T10:39:09.3733333' AS DateTime2), 2379, 2379, N'MC04H1', N'0300221120153284', NULL, N'MC04H1', N'A08')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1360, N'Z91', N'2c38b55458bf4569', 1, NULL, CAST(N'2023-05-12T16:07:56.8100000' AS DateTime2), 2397, 2398, N'EB0404', N'0300221120152716', NULL, N'EB0404', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1361, N'Z91', N'Chanda Mukulu', 1, NULL, CAST(N'2023-05-12T16:44:35.0600000' AS DateTime2), 2381, 2380, N'NT0102', N'0300221120150447', NULL, N'NT0102', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1362, N'Z91', N'Chilongoshi', 1, NULL, CAST(N'2023-05-12T16:53:40.5366667' AS DateTime2), 2400, 2401, N'NT0103', N'0300221120150987', NULL, N'NT0103', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1363, N'Z91', N'Chilubanama', 1, NULL, CAST(N'2023-05-13T06:03:37.4966667' AS DateTime2), 2402, 2403, N'NT0108', N'0300221120152350', NULL, N'NT0108', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1364, N'Z91', N'Lwabwe', 1, NULL, CAST(N'2023-05-13T06:07:31.0166667' AS DateTime2), 2418, 2419, N'NT0111', N'0300221120150958', NULL, N'NT0111', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1365, N'Z91', N'Chiombo ', 1, NULL, CAST(N'2023-05-13T06:11:41.3333333' AS DateTime2), 2404, 2405, N'NT0105', N'0300221120151008', NULL, N'NT0105', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1366, N'Z91', N'Kasama Central Town', 1, NULL, CAST(N'2023-05-13T06:36:41.0833333' AS DateTime2), 2410, 2411, N'NT0101', N'0300221120150445', NULL, N'NT0101', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1367, N'Z91', N'Kasakula', 1, NULL, CAST(N'2023-05-13T06:39:52.6566667' AS DateTime2), 2408, 2409, N'NT0107', N'0300221120150471', NULL, N'NT0107', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1368, N'Z91', N'Lubushi', 1, NULL, CAST(N'2023-05-13T06:43:23.4600000' AS DateTime2), 2414, 2415, N'NT0109', N'0300221120150955', NULL, N'NT0109', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1369, N'Z91', N'Kapanda', 1, NULL, CAST(N'2023-05-13T06:49:55.0300000' AS DateTime2), 2407, 2406, N'NT01H3', N'0300221120150968', NULL, N'NT01H3', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1370, N'Z91', N'Lwimbo', 1, NULL, CAST(N'2023-05-13T06:59:08.2100000' AS DateTime2), 2421, 2420, N'NT0112', N'0300221120150985', NULL, N'NT0112', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1371, N'Z91', N'Lukulu North', 1, NULL, CAST(N'2023-05-13T07:03:30.6433333' AS DateTime2), 2417, 2416, N'NT0110', N'0300221120151001', NULL, N'NT0110', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1372, N'Z91', N'Mbala Kasama Test', 1, NULL, CAST(N'2023-05-13T07:04:25.8300000' AS DateTime2), 2380, 2381, N'NT0102', N'0300221120150767', NULL, N'NT0102', N'A02')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1373, N'Z91', N'EGICHICKENI', 1, NULL, CAST(N'2023-05-13T16:08:19.2333333' AS DateTime2), 2481, 2481, N'EA0424', N'0300221120152938', NULL, N'EA0424', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1374, N'Z91', N'2ce6e4535e67c824', 1, NULL, CAST(N'2023-05-15T11:14:30.6233333' AS DateTime2), 2473, 2474, N'LP0210', N'0300221120153277', NULL, N'LP0210', N'A03')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1375, N'Z91', N'LUKULU-DONGWE', 1, NULL, CAST(N'2023-05-17T10:03:58.7900000' AS DateTime2), 2467, 2468, N'WS0201', N'0300221120151467', NULL, N'WS0201', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1376, N'Z91', N'NGOMA ', 1, NULL, CAST(N'2023-05-18T09:46:34.0566667' AS DateTime2), 2459, 2460, N'NT0118', N'0300221120150999', NULL, N'NT0118', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1377, N'Z91', N'Chifunda', 1, NULL, CAST(N'2023-05-18T22:04:20.5900000' AS DateTime2), 2485, 2486, N'EA0201', N'0300221120152928', NULL, N'EA0201', N'A01')
GO
INSERT [dbo].[Devices] ([Id], [Title], [DeviceId], [DeviceStatusId], [lastSync], [DateCreated], [DeviceBearerId], [DeviceSupervisorId], [SateliteId], [SerialNumber], [LastPrcnNumber], [Location], [Prefix]) VALUES (1378, N'Z91', N'MBALA MAIN DEVICE 02', 1, NULL, CAST(N'2023-05-20T09:09:08.7533333' AS DateTime2), 1282, 1281, N'NT03H1', N'0300221120152419', NULL, N'NT03H1', N'A02')
GO
SET IDENTITY_INSERT [dbo].[Devices] OFF
GO
SET IDENTITY_INSERT [dbo].[DeviceStatus] ON 
GO
INSERT [dbo].[DeviceStatus] ([Id], [Title]) VALUES (1, N'Active')
GO
INSERT [dbo].[DeviceStatus] ([Id], [Title]) VALUES (2, N'On Hold')
GO
INSERT [dbo].[DeviceStatus] ([Id], [Title]) VALUES (3, N'Deactivated')
GO
SET IDENTITY_INSERT [dbo].[DeviceStatus] OFF
GO
ALTER TABLE [dbo].[Devices] ADD  CONSTRAINT [DF_Devices_DateCreated]  DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[Devices] ADD  CONSTRAINT [DF_Devices_IMEI]  DEFAULT ((0.0)) FOR [SerialNumber]
GO
ALTER TABLE [dbo].[Devices] ADD  CONSTRAINT [DF_Devices_LastPrcnNumber]  DEFAULT ((0)) FOR [LastPrcnNumber]
GO
/****** Object:  StoredProcedure [dbo].[DevicesCreate]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[DevicesCreate]
	@Title nvarchar(100), 
	@LastPrcnNumber nvarchar(100),
	@Location nvarchar(100),
	@DeviceId nvarchar(100),
	@DeviceBearerId int,
	@DeviceSupervisorId int,
	@DeviceStatusId int ,
	@SerialNumber nvarchar(100) ,
	@SateliteId nvarchar(100)
AS
BEGIN
	SET NOCOUNT ON;
	Insert into [CMS].[dbo].[Devices] (Title,DeviceId,DeviceBearerId,DeviceStatusId,SateliteId,SerialNumber,Location,LastPrcnNumber,DeviceSupervisorId)
	Values (@Title,@DeviceId,@DeviceBearerId,@DeviceStatusId,@SateliteId,@SerialNumber,@Location,@LastPrcnNumber,@DeviceSupervisorId)

	Select SCOPE_IDENTITY()
END
GO
/****** Object:  StoredProcedure [dbo].[DevicesDelete]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DevicesDelete]
	@id int
AS
BEGIN
	SET NOCOUNT ON;
	Delete from [CMS].[dbo].[Devices]
	where id = @id
END
GO
/****** Object:  StoredProcedure [dbo].[DevicesGet]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DevicesGet]
	@id int
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [CMS].[dbo].[Devices]
	where Id = @id
END
GO
/****** Object:  StoredProcedure [dbo].[DevicesGetAll]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DevicesGetAll] 
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [CMS].[dbo].[Devices] 
END
GO
/****** Object:  StoredProcedure [dbo].[DevicesGetByLocation]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DevicesGetByLocation]
	@location nvarchar(50)
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [CMS].[dbo].[Devices]
	where Location = @location
END
GO
/****** Object:  StoredProcedure [dbo].[DevicesGetBySateliteId]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DevicesGetBySateliteId]
	@id int
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [CMS].[dbo].[Devices]
	where SateliteId = @id
END
GO
/****** Object:  StoredProcedure [dbo].[DevicesGetBySerialNumber]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DevicesGetBySerialNumber]
	@SerialNumber nvarchar(150)
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [CMS].[dbo].[Devices]
	where SerialNumber = @SerialNumber
END
GO
/****** Object:  StoredProcedure [dbo].[DevicesGetStatus]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DevicesGetStatus]
	@DeviceId int
AS
BEGIN
	SET NOCOUNT ON;
	Select ds.* 
	from [CMS].[dbo].[Devices] d
	Inner Join [CMS].[dbo].[DeviceStatus] ds on ds.Id = d.DeviceStatusId
	where d.DeviceId = @DeviceId
END
GO
/****** Object:  StoredProcedure [dbo].[DeviceStats]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-----------------------------------------------------------------------------------------------------------------------------------------
CREATE PROCEDURE [dbo].[DeviceStats] 
AS
BEGIN
	SET NOCOUNT ON;
	
	Select 
	(Select COUNT(*) from [CMS].[dbo].[Devices]) as DeviceCount,
	(Select COUNT(d.Id) from [CMS].[dbo].[Devices] d INNER JOIN [CMS].[dbo].[DeviceStatus] ds on ds.Id = d.DeviceStatusId 
		where ds.Title='active') as ActiveDevices,
	(Select COUNT(d.Id) from [CMS].[dbo].[Devices] d INNER JOIN [CMS].[dbo].[DeviceStatus] ds on ds.Id = d.DeviceStatusId 
		where ds.Title='deactivated') as DeactiveDevices,
	(Select COUNT(d.Id) from [CMS].[dbo].[Devices] d INNER JOIN [CMS].[dbo].[DeviceStatus] ds on ds.Id = d.DeviceStatusId 
		where ds.Title='on hold') as DevicesOnHold

END
GO
/****** Object:  StoredProcedure [dbo].[DeviceStatusCreate]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[DeviceStatusCreate]
	@Title nvarchar(100)
AS
BEGIN
	SET NOCOUNT ON;
	Insert into [CMS].[dbo].[DeviceStatus] (Title)
	Values (@Title)

	Select SCOPE_IDENTITY()
END
GO
/****** Object:  StoredProcedure [dbo].[DeviceStatusDelete]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DeviceStatusDelete]
	@id int
AS
BEGIN
	SET NOCOUNT ON;
	Delete from [CMS].[dbo].[DeviceStatus]
	where id = @id
END
GO
/****** Object:  StoredProcedure [dbo].[DeviceStatusGet]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-----------------------------------------------------------------------------------------------------------------------------------------
CREATE PROCEDURE [dbo].[DeviceStatusGet]
	@id int
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [CMS].[dbo].[DeviceStatus]
	where id = @id
END
GO
/****** Object:  StoredProcedure [dbo].[DeviceStatusGetAll]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DeviceStatusGetAll] 
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [CMS].[dbo].[DeviceStatus] 
END
GO
/****** Object:  StoredProcedure [dbo].[DeviceStatusUpdate]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DeviceStatusUpdate]
	@id int,
	@Title nvarchar(100)
AS
BEGIN
	SET NOCOUNT ON;
	Update [CMS].[dbo].[DeviceStatus]
	Set Title = @Title
	where id = @id
END
GO
/****** Object:  StoredProcedure [dbo].[DevicesUpdate]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DevicesUpdate]
	@id int,
	@Title nvarchar(100),
	@Prefix nvarchar(100),
	@LastPrcnNumber nvarchar(100),
	@Location nvarchar(100),
	@DeviceId nvarchar(100),
	@DeviceBearerId int,
	@DeviceStatusId int, 
	@DeviceSupervisorId int,
	@SerialNumber nvarchar(100) ,
	@SateliteId nvarchar(100)
AS
BEGIN
	SET NOCOUNT ON;
	Update [CMS].[dbo].[Devices]
	Set Title = @Title,DeviceId=@DeviceId,DeviceBearerId=@DeviceBearerId,
	DeviceStatusId=@DeviceStatusId,SateliteId=@SateliteId,SerialNumber=@SerialNumber,Location=@Location,[Prefix]=@Prefix,
	DeviceSupervisorId =@DeviceSupervisorId
	where id = @id
END
GO
/****** Object:  StoredProcedure [dbo].[DevicesUpdateLastSync]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DevicesUpdateLastSync]
	@DeviceId  int,
	@lastSync datetime2
AS
BEGIN
	SET NOCOUNT ON;
	Update [CMS].[dbo].[Devices]
	Set lastSync = @lastSync
	where DeviceId = @DeviceId 
END
GO
/****** Object:  StoredProcedure [dbo].[DevicesUpdatePrcn]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DevicesUpdatePrcn]
	@id int,
	@Prcn nvarchar(100)
AS
BEGIN
	SET NOCOUNT ON;
	update [CMS].[dbo].[Devices] set LastPrcnNumber = @Prcn
	where id = @id
END
GO
/****** Object:  StoredProcedure [dbo].[DeviceSync]    Script Date: 2/22/2024 4:50:05 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--
CREATE PROCEDURE [dbo].[DeviceSync]
	@SerialNumber nvarchar(100)
AS
BEGIN
	SET NOCOUNT ON;
	Select * from [CMS].[dbo].[Devices]
	where SerialNumber = @SerialNumber
END
GO
/****** Object:  StoredProcedure [dbo].[NetLocationGet]    Script Date: 2/22/2024 5:49:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-----------------------------------------------------------------------------------------------------------------------------------------
ALTER PROCEDURE [dbo].[NetLocationGet] 
	@Location nvarchar(50)
AS
BEGIN
	SET NOCOUNT ON;
	Select * from netPURLOCATION
	where LOCATION=@Location OR NAME LIKE '%' + @Location + '%'
	order by NAME
END
GO
