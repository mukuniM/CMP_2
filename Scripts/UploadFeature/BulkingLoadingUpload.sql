USE [CMS]

ALTER TABLE dbo.BudgetRequest ADD QtyMoved FLOAT NOT NULL DEFAULT 0, QtyAvailable FLOAT NOT NULL DEFAULT 0;
ALTER TABLE dbo.Farmers ADD UniqueId VARCHAR(100) NULL, CooperativeGroupId INT NOT NULL DEFAULT 0;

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
	BulkingPoint VARCHAR(100) NULL,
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
	  ,@BulkingPoint VARCHAR(50)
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
AS
BEGIN
	SET NOCOUNT ON;

	 INSERT INTO [dbo].[BulkingReceiptNote] (
        DocNo, BudgetReq, EntryDate, FarmerId, FarmerName, FarmerPhone,
        Province, District, Chiefdom, Satelite, BulkingPoint, Coordinates,
        ItemNo, ItemDescription, ItemUnit, QuantityBags, ItemUnitCost,
        DSACost1, DSACost1Description, DSACost2, DSACost2Description,
        DSACost3, DSACost3Description, DSACost4, DSACost4Description,
        DSACost5, DSACost5Description, Total,
        Validated, ValidatedBy, ValidatedOn,
        ModifiedBy, ModifiedOn, CreatedBy, CreatedOn
    ) VALUES (
        @DocNo, @BudgetReq, @EntryDate, @FarmerId, @FarmerName, @FarmerPhone,
        @Province, @District, @Chiefdom, @Satelite, @BulkingPoint, @Coordinates,
        @ItemNo, @ItemDescription, @ItemUnit, @QuantityBags, @ItemUnitCost,
        @DSACost1, @DSACost1Description, @DSACost2, @DSACost2Description,
        @DSACost3, @DSACost3Description, @DSACost4, @DSACost4Description,
        @DSACost5, @DSACost5Description, @Total,
        @Validated, @ValidatedBy, @ValidatedOn,
        @ModifiedBy, @ModifiedOn, @CreatedBy, @CreatedOn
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
/****** Object:  StoredProcedure [dbo].[FarmersCreate]    Script Date: 2/24/2024 5:23:56 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[FarmersCreate]
	@Names VARCHAR(50),
    @UniqueId VARCHAR(50),
    @NRCNumber VARCHAR(50),
    @Province VARCHAR(50),
    @District VARCHAR(50),
    @PhoneNumber VARCHAR(50),
    @Gender VARCHAR(50),
    @DOB VARCHAR(50),
    @CooperativeGroup VARCHAR(50),
    @CooperativeGroupId INT,
    @ProducerGroup VARCHAR(50),
    @MembershipStatus VARCHAR(50),
    @MembershipFrom VARCHAR(50),
    @MembershipTo VARCHAR(50),
    @ModifiedBy VARCHAR(50),
    @ModifiedOn DATETIME,
    @CreatedBy VARCHAR(50),
    @CreatedOn DATETIME,
    @Validated INT,
    @ValidatedBy VARCHAR(50),
    @ValidatedOn DATETIME,
    @Synced INT
AS
BEGIN
	SET NOCOUNT ON;
	
	BEGIN TRANSACTION
		INSERT INTO [dbo].[Farmers] (Names, UniqueId, NRCNumber, Province, District, Verified, PhoneNumber, Gender, DOB, CooperativeGroup, CooperativeGroupId, ProducerGroup, MembershipStatus, MembershipFrom, MembershipTo, ModifiedBy, ModifiedOn, CreatedBy, CreatedOn, Validated, ValidatedBy, ValidatedOn, Synced)
		VALUES (@Names, @UniqueId, @NRCNumber, @Province, @District, @Validated, @PhoneNumber, @Gender, @DOB, @CooperativeGroup, @CooperativeGroupId, @ProducerGroup, @MembershipStatus, @MembershipFrom, @MembershipTo, @ModifiedBy, @ModifiedOn, @CreatedBy, @CreatedOn, @Validated, @ValidatedBy, @ValidatedOn, @Synced);
	Select SCOPE_IDENTITY()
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
	@Names VARCHAR(50),
    @UniqueId VARCHAR(50),
    @NRCNumber VARCHAR(50),
    @Province VARCHAR(50),
    @District VARCHAR(50),
    @Verified BIT,
    @VerifiedString VARCHAR(50),
    @PhoneNumber VARCHAR(50),
    @Gender VARCHAR(50),
    @DOB VARCHAR(50),
    @CooperativeGroup VARCHAR(50),
    @CooperativeGroupId INT,
    @ProducerGroup VARCHAR(50),
    @MembershipStatus VARCHAR(50),
    @MembershipFrom VARCHAR(50),
    @MembershipTo VARCHAR(50),
    @ModifiedBy VARCHAR(50),
    @ModifiedOn DATETIME,
    @CreatedBy VARCHAR(50),
    @CreatedOn DATETIME,
    @Validated INT,
    @ValidatedBy VARCHAR(50),
    @ValidatedOn DATETIME,
    @Synced INT
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE [dbo].[Farmers]
    SET Names = @Names,
        UniqueId = @UniqueId,
        NRCNumber = @NRCNumber,
        Province = @Province,
        District = @District,
        Verified = @Verified,
        VerifiedString = @VerifiedString,
        PhoneNumber = @PhoneNumber,
        Gender = @Gender,
        DOB = @DOB,
        CooperativeGroup = @CooperativeGroup,
        CooperativeGroupId = @CooperativeGroupId,
        ProducerGroup = @ProducerGroup,
        MembershipStatus = @MembershipStatus,
        MembershipFrom = @MembershipFrom,
        MembershipTo = @MembershipTo,
        ModifiedBy = @ModifiedBy,
        ModifiedOn = @ModifiedOn,
        CreatedBy = @CreatedBy,
        CreatedOn = @CreatedOn,
        Validated = @Validated,
        ValidatedBy = @ValidatedBy,
        ValidatedOn = @ValidatedOn,
        Synced = @Synced
    WHERE Id = @Id;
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
