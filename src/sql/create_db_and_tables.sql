-- ============================================================================
-- SaigonBite OFDH Platform - SQL Server DDL Script (16 Persistent Tables)
-- Team F1 | RAD Sem01_2627 | Case Study: SaigonBite Online Food Delivery Hub
-- Matches Section 2.1.7 (Domain Model), Table 28 (CRUD), Table 30 (Enums),
-- and Section III (Detailed Design Classes).
-- ============================================================================

IF DB_ID(N'SaigonBiteDb') IS NULL
BEGIN
    CREATE DATABASE SaigonBiteDb;
END;
GO

USE SaigonBiteDb;
GO

-- Drop tables in reverse foreign-key order for clean re-execution
IF OBJECT_ID(N'dbo.Refunds', N'U') IS NOT NULL DROP TABLE dbo.Refunds;
IF OBJECT_ID(N'dbo.Complaints', N'U') IS NOT NULL DROP TABLE dbo.Complaints;
IF OBJECT_ID(N'dbo.Ratings', N'U') IS NOT NULL DROP TABLE dbo.Ratings;
IF OBJECT_ID(N'dbo.CashHandovers', N'U') IS NOT NULL DROP TABLE dbo.CashHandovers;
IF OBJECT_ID(N'dbo.Deliveries', N'U') IS NOT NULL DROP TABLE dbo.Deliveries;
IF OBJECT_ID(N'dbo.Payments', N'U') IS NOT NULL DROP TABLE dbo.Payments;
IF OBJECT_ID(N'dbo.OrderLines', N'U') IS NOT NULL DROP TABLE dbo.OrderLines;
IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID(N'dbo.Vouchers', N'U') IS NOT NULL DROP TABLE dbo.Vouchers;
IF OBJECT_ID(N'dbo.HubMenuItems', N'U') IS NOT NULL DROP TABLE dbo.HubMenuItems;
IF OBJECT_ID(N'dbo.MenuItems', N'U') IS NOT NULL DROP TABLE dbo.MenuItems;
IF OBJECT_ID(N'dbo.Brands', N'U') IS NOT NULL DROP TABLE dbo.Brands;
IF OBJECT_ID(N'dbo.StaffAccounts', N'U') IS NOT NULL DROP TABLE dbo.StaffAccounts;
IF OBJECT_ID(N'dbo.Hubs', N'U') IS NOT NULL DROP TABLE dbo.Hubs;
IF OBJECT_ID(N'dbo.Addresses', N'U') IS NOT NULL DROP TABLE dbo.Addresses;
IF OBJECT_ID(N'dbo.Customers', N'U') IS NOT NULL DROP TABLE dbo.Customers;
GO

-- 1. Customers (TPH inheritance: Customer -> LocalCustomer / ForeignTourist)
CREATE TABLE dbo.Customers (
    CustomerId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    CustomerType    NVARCHAR(20)  NOT NULL CONSTRAINT CK_Customers_Type CHECK (CustomerType IN (N'Local', N'Tourist')),
    FullName        NVARCHAR(120) NOT NULL,
    Email           NVARCHAR(160) NOT NULL CONSTRAINT UQ_Customers_Email UNIQUE,
    PasswordHash    NVARCHAR(256) NOT NULL,
    Language        NVARCHAR(5)   NOT NULL CONSTRAINT DF_Customers_Language DEFAULT (N'EN')
                                           CONSTRAINT CK_Customers_Language CHECK (Language IN (N'EN', N'VN')),
    Status          NVARCHAR(20)  NOT NULL CONSTRAINT DF_Customers_Status DEFAULT (N'Active')
                                           CONSTRAINT CK_Customers_Status CHECK (Status IN (N'Active', N'Inactive')),
    CreatedAt       DATETIME2(0)  NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT (SYSUTCDATETIME()),
    MobileNumber    NVARCHAR(20)  NULL,
    PassportNumber  NVARCHAR(40)  NULL,
    Nationality     NVARCHAR(80)  NULL,
    CONSTRAINT CK_Customers_SubtypeFields CHECK (
        (CustomerType = N'Local'   AND MobileNumber IS NOT NULL)
        OR
        (CustomerType = N'Tourist' AND PassportNumber IS NOT NULL AND Nationality IS NOT NULL)
    )
);
GO

-- 2. Addresses (composition part of Customer)
CREATE TABLE dbo.Addresses (
    AddressId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Addresses PRIMARY KEY,
    CustomerId  INT           NOT NULL CONSTRAINT FK_Addresses_Customers FOREIGN KEY REFERENCES dbo.Customers(CustomerId) ON DELETE CASCADE,
    Label       NVARCHAR(20)  NOT NULL CONSTRAINT CK_Addresses_Label CHECK (Label IN (N'Home', N'Office', N'Hotel')),
    Street      NVARCHAR(200) NOT NULL,
    Ward        NVARCHAR(100) NOT NULL,
    District    NVARCHAR(100) NOT NULL,
    Latitude    FLOAT         NOT NULL,
    Longitude   FLOAT         NOT NULL,
    HotelName   NVARCHAR(150) NULL,
    RoomNumber  NVARCHAR(40)  NULL
);
GO

-- 3. Hubs (Cloud kitchens in HCMC districts)
CREATE TABLE dbo.Hubs (
    HubId             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Hubs PRIMARY KEY,
    Name              NVARCHAR(120) NOT NULL CONSTRAINT UQ_Hubs_Name UNIQUE,
    Street            NVARCHAR(200) NOT NULL,
    District          NVARCHAR(100) NOT NULL,
    Latitude          FLOAT         NOT NULL,
    Longitude         FLOAT         NOT NULL,
    CapacityThreshold INT           NOT NULL CONSTRAINT DF_Hubs_Capacity DEFAULT (15)
                                             CONSTRAINT CK_Hubs_Capacity CHECK (CapacityThreshold > 0),
    OpenTime          TIME(0)       NOT NULL CONSTRAINT DF_Hubs_OpenTime DEFAULT ('08:00:00'),
    CloseTime         TIME(0)       NOT NULL CONSTRAINT DF_Hubs_CloseTime DEFAULT ('22:00:00'),
    Status            NVARCHAR(20)  NOT NULL CONSTRAINT DF_Hubs_Status DEFAULT (N'Open')
                                             CONSTRAINT CK_Hubs_Status CHECK (Status IN (N'Open', N'Busy', N'Closed'))
);
GO

-- 4. StaffAccounts (KitchenStaff, Shipper, OfficeStaff, Admin, Manager)
CREATE TABLE dbo.StaffAccounts (
    StaffId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StaffAccounts PRIMARY KEY,
    FullName     NVARCHAR(120) NOT NULL,
    Username     NVARCHAR(80)  NOT NULL CONSTRAINT UQ_StaffAccounts_Username UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role         NVARCHAR(30)  NOT NULL CONSTRAINT CK_StaffAccounts_Role CHECK (Role IN (N'KitchenStaff', N'Shipper', N'OfficeStaff', N'Admin', N'Manager')),
    HubId        INT           NULL     CONSTRAINT FK_StaffAccounts_Hubs FOREIGN KEY REFERENCES dbo.Hubs(HubId),
    Status       NVARCHAR(20)  NOT NULL CONSTRAINT DF_StaffAccounts_Status DEFAULT (N'Active')
                                        CONSTRAINT CK_StaffAccounts_Status CHECK (Status IN (N'Active', N'Inactive'))
);
GO

-- 5. Brands (Virtual delivery-only brands)
CREATE TABLE dbo.Brands (
    BrandId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Brands PRIMARY KEY,
    NameEn   NVARCHAR(120) NOT NULL,
    NameVi   NVARCHAR(120) NOT NULL,
    Cuisine  NVARCHAR(80)  NOT NULL,
    Status   NVARCHAR(20)  NOT NULL CONSTRAINT DF_Brands_Status DEFAULT (N'Active')
                                    CONSTRAINT CK_Brands_Status CHECK (Status IN (N'Active', N'Inactive'))
);
GO

-- 6. MenuItems (Composition part of Brand; bilingual EN/VN)
CREATE TABLE dbo.MenuItems (
    MenuItemId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MenuItems PRIMARY KEY,
    BrandId       INT           NOT NULL CONSTRAINT FK_MenuItems_Brands FOREIGN KEY REFERENCES dbo.Brands(BrandId),
    NameEn        NVARCHAR(150) NOT NULL,
    NameVi        NVARCHAR(150) NOT NULL,
    DescriptionEn NVARCHAR(500) NOT NULL,
    DescriptionVi NVARCHAR(500) NOT NULL,
    Price         DECIMAL(12,0) NOT NULL CONSTRAINT CK_MenuItems_Price CHECK (Price > 0),
    Status        NVARCHAR(20)  NOT NULL CONSTRAINT DF_MenuItems_Status DEFAULT (N'Active')
                                         CONSTRAINT CK_MenuItems_Status CHECK (Status IN (N'Active', N'Inactive'))
);
GO

-- 7. HubMenuItems (Association class between Hub and MenuItem)
CREATE TABLE dbo.HubMenuItems (
    HubId        INT          NOT NULL CONSTRAINT FK_HubMenuItems_Hubs FOREIGN KEY REFERENCES dbo.Hubs(HubId),
    MenuItemId   INT          NOT NULL CONSTRAINT FK_HubMenuItems_MenuItems FOREIGN KEY REFERENCES dbo.MenuItems(MenuItemId),
    Availability NVARCHAR(20) NOT NULL CONSTRAINT DF_HubMenuItems_Availability DEFAULT (N'Available')
                                       CONSTRAINT CK_HubMenuItems_Availability CHECK (Availability IN (N'Available', N'SoldOut')),
    UpdatedAt    DATETIME2(0) NOT NULL CONSTRAINT DF_HubMenuItems_UpdatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_HubMenuItems PRIMARY KEY (HubId, MenuItemId)
);
GO

-- 8. Vouchers (At most 1 per order; Percentage with cap or FixedAmount)
CREATE TABLE dbo.Vouchers (
    VoucherId     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vouchers PRIMARY KEY,
    Code          NVARCHAR(40)  NOT NULL CONSTRAINT UQ_Vouchers_Code UNIQUE,
    DiscountType  NVARCHAR(20)  NOT NULL CONSTRAINT CK_Vouchers_DiscountType CHECK (DiscountType IN (N'Percentage', N'FixedAmount')),
    DiscountValue DECIMAL(12,2) NOT NULL CONSTRAINT CK_Vouchers_DiscountValue CHECK (DiscountValue > 0),
    MaxDiscount   DECIMAL(12,0) NULL,
    MinSpend      DECIMAL(12,0) NOT NULL CONSTRAINT DF_Vouchers_MinSpend DEFAULT (0),
    StartDate     DATE          NOT NULL,
    ExpiryDate    DATE          NOT NULL,
    Status        NVARCHAR(20)  NOT NULL CONSTRAINT DF_Vouchers_Status DEFAULT (N'Active')
                                         CONSTRAINT CK_Vouchers_Status CHECK (Status IN (N'Active', N'Inactive', N'Expired')),
    CONSTRAINT CK_Vouchers_Dates CHECK (ExpiryDate >= StartDate)
);
GO

-- 9. Orders (Central entity across UC1-UC6; 11 OrderStates)
CREATE TABLE dbo.Orders (
    OrderId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    OrderNo          NVARCHAR(30)  NOT NULL CONSTRAINT UQ_Orders_OrderNo UNIQUE,
    CustomerId       INT           NOT NULL CONSTRAINT FK_Orders_Customers FOREIGN KEY REFERENCES dbo.Customers(CustomerId),
    HubId            INT           NOT NULL CONSTRAINT FK_Orders_Hubs FOREIGN KEY REFERENCES dbo.Hubs(HubId),
    AddressId        INT           NOT NULL CONSTRAINT FK_Orders_Addresses FOREIGN KEY REFERENCES dbo.Addresses(AddressId),
    VoucherId        INT           NULL     CONSTRAINT FK_Orders_Vouchers FOREIGN KEY REFERENCES dbo.Vouchers(VoucherId),
    State            NVARCHAR(20)  NOT NULL CONSTRAINT DF_Orders_State DEFAULT (N'Draft')
                                            CONSTRAINT CK_Orders_State CHECK (State IN (
                                                N'Draft', N'Pending', N'Confirmed', N'Rejected',
                                                N'Preparing', N'Ready', N'Delivering', N'Delivered',
                                                N'Failed', N'Cancelled', N'Refunded'
                                            )),
    PlacedAt         DATETIME2(0)  NULL,
    ConfirmedAt      DATETIME2(0)  NULL,
    PreparingAt      DATETIME2(0)  NULL,
    ReadyAt          DATETIME2(0)  NULL,
    DeliveredAt      DATETIME2(0)  NULL,
    ClosedAt         DATETIME2(0)  NULL,
    Subtotal         DECIMAL(12,0) NOT NULL CONSTRAINT DF_Orders_Subtotal DEFAULT (0),
    QuietHubDiscount DECIMAL(12,0) NOT NULL CONSTRAINT DF_Orders_QuietHubDiscount DEFAULT (0),
    VoucherDiscount  DECIMAL(12,0) NOT NULL CONSTRAINT DF_Orders_VoucherDiscount DEFAULT (0),
    DeliveryFee      DECIMAL(12,0) NOT NULL CONSTRAINT DF_Orders_DeliveryFee DEFAULT (0),
    Total            DECIMAL(12,0) NOT NULL CONSTRAINT DF_Orders_Total DEFAULT (0),
    DistanceKm       FLOAT         NOT NULL CONSTRAINT DF_Orders_DistanceKm DEFAULT (0),
    ReasonText       NVARCHAR(500) NULL
);
GO

-- 10. OrderLines (Composition part of Order)
CREATE TABLE dbo.OrderLines (
    OrderId    INT           NOT NULL CONSTRAINT FK_OrderLines_Orders FOREIGN KEY REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
    [LineNo]   INT           NOT NULL,
    MenuItemId INT           NOT NULL CONSTRAINT FK_OrderLines_MenuItems FOREIGN KEY REFERENCES dbo.MenuItems(MenuItemId),
    Quantity   INT           NOT NULL CONSTRAINT CK_OrderLines_Quantity CHECK (Quantity > 0),
    UnitPrice  DECIMAL(12,0) NOT NULL CONSTRAINT CK_OrderLines_UnitPrice CHECK (UnitPrice >= 0),
    Note       NVARCHAR(250) NULL,
    CONSTRAINT PK_OrderLines PRIMARY KEY (OrderId, [LineNo])
);
GO

-- 11. Payments (One per order; 5 sandbox channels via IPaymentStrategy)
CREATE TABLE dbo.Payments (
    PaymentId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Payments PRIMARY KEY,
    OrderId    INT           NOT NULL CONSTRAINT UQ_Payments_OrderId UNIQUE
                                      CONSTRAINT FK_Payments_Orders FOREIGN KEY REFERENCES dbo.Orders(OrderId),
    Method     NVARCHAR(20)  NOT NULL CONSTRAINT CK_Payments_Method CHECK (Method IN (N'Cod', N'MoMo', N'VnPay', N'Card', N'PayPal')),
    Amount     DECIMAL(12,0) NOT NULL CONSTRAINT CK_Payments_Amount CHECK (Amount >= 0),
    Status     NVARCHAR(20)  NOT NULL CONSTRAINT DF_Payments_Status DEFAULT (N'Initiated')
                                      CONSTRAINT CK_Payments_Status CHECK (Status IN (
                                          N'Initiated', N'Paid', N'CodPending', N'Collected', N'Failed', N'Voided', N'Refunded'
                                      )),
    GatewayRef NVARCHAR(100) NULL,
    PaidAt     DATETIME2(0)  NULL
);
GO

-- 12. Deliveries (Shipper assignment and fulfilment tracking)
CREATE TABLE dbo.Deliveries (
    DeliveryId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Deliveries PRIMARY KEY,
    OrderId       INT           NOT NULL CONSTRAINT FK_Deliveries_Orders FOREIGN KEY REFERENCES dbo.Orders(OrderId),
    ShipperId     INT           NOT NULL CONSTRAINT FK_Deliveries_StaffAccounts FOREIGN KEY REFERENCES dbo.StaffAccounts(StaffId),
    Status        NVARCHAR(20)  NOT NULL CONSTRAINT DF_Deliveries_Status DEFAULT (N'Assigned')
                                         CONSTRAINT CK_Deliveries_Status CHECK (Status IN (N'Assigned', N'PickedUp', N'Completed', N'Failed', N'Released')),
    AssignedAt    DATETIME2(0)  NOT NULL CONSTRAINT DF_Deliveries_AssignedAt DEFAULT (SYSUTCDATETIME()),
    PickedUpAt    DATETIME2(0)  NULL,
    CompletedAt   DATETIME2(0)  NULL,
    FailureReason NVARCHAR(500) NULL
);
GO

-- 13. CashHandovers (COD cash collected by Shipper and handed over to Hub)
CREATE TABLE dbo.CashHandovers (
    HandoverId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CashHandovers PRIMARY KEY,
    DeliveryId   INT           NOT NULL CONSTRAINT UQ_CashHandovers_DeliveryId UNIQUE
                                        CONSTRAINT FK_CashHandovers_Deliveries FOREIGN KEY REFERENCES dbo.Deliveries(DeliveryId),
    ShipperId    INT           NOT NULL CONSTRAINT FK_CashHandovers_StaffAccounts FOREIGN KEY REFERENCES dbo.StaffAccounts(StaffId),
    Amount       DECIMAL(12,0) NOT NULL CONSTRAINT CK_CashHandovers_Amount CHECK (Amount >= 0),
    Status       NVARCHAR(20)  NOT NULL CONSTRAINT DF_CashHandovers_Status DEFAULT (N'Collected')
                                        CONSTRAINT CK_CashHandovers_Status CHECK (Status IN (N'Collected', N'HandedOver', N'Voided')),
    CollectedAt  DATETIME2(0)  NOT NULL CONSTRAINT DF_CashHandovers_CollectedAt DEFAULT (SYSUTCDATETIME()),
    HandedOverAt DATETIME2(0)  NULL
);
GO

-- 14. Ratings (Food & delivery stars for Delivered orders)
CREATE TABLE dbo.Ratings (
    RatingId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Ratings PRIMARY KEY,
    OrderId       INT           NOT NULL CONSTRAINT UQ_Ratings_OrderId UNIQUE
                                         CONSTRAINT FK_Ratings_Orders FOREIGN KEY REFERENCES dbo.Orders(OrderId),
    CustomerId    INT           NOT NULL CONSTRAINT FK_Ratings_Customers FOREIGN KEY REFERENCES dbo.Customers(CustomerId),
    FoodStars     INT           NOT NULL CONSTRAINT CK_Ratings_FoodStars CHECK (FoodStars BETWEEN 1 AND 5),
    DeliveryStars INT           NOT NULL CONSTRAINT CK_Ratings_DeliveryStars CHECK (DeliveryStars BETWEEN 1 AND 5),
    Comment       NVARCHAR(500) NULL,
    RatedAt       DATETIME2(0)  NOT NULL CONSTRAINT DF_Ratings_RatedAt DEFAULT (SYSUTCDATETIME())
);
GO

-- 15. Complaints (Photo-backed dispute submitted within 2 hours of delivery)
CREATE TABLE dbo.Complaints (
    ComplaintId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Complaints PRIMARY KEY,
    OrderId           INT           NOT NULL CONSTRAINT UQ_Complaints_OrderId UNIQUE
                                             CONSTRAINT FK_Complaints_Orders FOREIGN KEY REFERENCES dbo.Orders(OrderId),
    CustomerId        INT           NOT NULL CONSTRAINT FK_Complaints_Customers FOREIGN KEY REFERENCES dbo.Customers(CustomerId),
    ReviewedByStaffId INT           NULL     CONSTRAINT FK_Complaints_StaffAccounts FOREIGN KEY REFERENCES dbo.StaffAccounts(StaffId),
    Reason            NVARCHAR(30)  NOT NULL CONSTRAINT CK_Complaints_Reason CHECK (Reason IN (N'WrongOrder', N'LateOrder', N'Other')),
    Description       NVARCHAR(500) NOT NULL,
    PhotoUrl          NVARCHAR(300) NOT NULL,
    Status            NVARCHAR(20)  NOT NULL CONSTRAINT DF_Complaints_Status DEFAULT (N'Open')
                                             CONSTRAINT CK_Complaints_Status CHECK (Status IN (N'Open', N'Approved', N'Rejected', N'Withdrawn')),
    SubmittedAt       DATETIME2(0)  NOT NULL CONSTRAINT DF_Complaints_SubmittedAt DEFAULT (SYSUTCDATETIME()),
    DecidedAt         DATETIME2(0)  NULL,
    DecisionNote      NVARCHAR(500) NULL
);
GO

-- 16. Refunds (Full refund created when Office Staff approves a Complaint)
CREATE TABLE dbo.Refunds (
    RefundId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Refunds PRIMARY KEY,
    ComplaintId INT           NOT NULL CONSTRAINT UQ_Refunds_ComplaintId UNIQUE
                                       CONSTRAINT FK_Refunds_Complaints FOREIGN KEY REFERENCES dbo.Complaints(ComplaintId),
    PaymentId   INT           NOT NULL CONSTRAINT FK_Refunds_Payments FOREIGN KEY REFERENCES dbo.Payments(PaymentId),
    Amount      DECIMAL(12,0) NOT NULL CONSTRAINT CK_Refunds_Amount CHECK (Amount > 0),
    Status      NVARCHAR(20)  NOT NULL CONSTRAINT DF_Refunds_Status DEFAULT (N'Pending')
                                       CONSTRAINT CK_Refunds_Status CHECK (Status IN (N'Pending', N'Processed', N'Failed', N'Void')),
    CreatedAt   DATETIME2(0)  NOT NULL CONSTRAINT DF_Refunds_CreatedAt DEFAULT (SYSUTCDATETIME()),
    ProcessedAt DATETIME2(0)  NULL
);
GO

-- Performance Indexes aligned with UC1-UC6 queries
CREATE NONCLUSTERED INDEX IX_Orders_HubId_State ON dbo.Orders (HubId, State);
CREATE NONCLUSTERED INDEX IX_Orders_CustomerId  ON dbo.Orders (CustomerId, PlacedAt DESC);
CREATE NONCLUSTERED INDEX IX_Deliveries_OrderId ON dbo.Deliveries (OrderId, Status);
CREATE NONCLUSTERED INDEX IX_Complaints_Status  ON dbo.Complaints (Status, SubmittedAt);
GO
