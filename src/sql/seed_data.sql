-- ============================================================================
-- SaigonBite OFDH Platform - Realistic Seed Data Script (All 16 Tables)
-- Team F1 | RAD Sem01_2627
-- Prerequisite: Run src/sql/create_db_and_tables.sql first.
-- ============================================================================

USE SaigonBiteDb;
GO

SET NOCOUNT ON;
GO

-- Clear existing data in reverse FK order if re-seeding
DELETE FROM dbo.Refunds;
DELETE FROM dbo.Complaints;
DELETE FROM dbo.Ratings;
DELETE FROM dbo.CashHandovers;
DELETE FROM dbo.Deliveries;
DELETE FROM dbo.Payments;
DELETE FROM dbo.OrderLines;
DELETE FROM dbo.Orders;
DELETE FROM dbo.Vouchers;
DELETE FROM dbo.HubMenuItems;
DELETE FROM dbo.MenuItems;
DELETE FROM dbo.Brands;
DELETE FROM dbo.StaffAccounts;
DELETE FROM dbo.Hubs;
DELETE FROM dbo.Addresses;
DELETE FROM dbo.Customers;
GO

-- 1. Customers (3 LocalCustomer + 2 ForeignTourist)
SET IDENTITY_INSERT dbo.Customers ON;
INSERT INTO dbo.Customers (
    CustomerId, CustomerType, FullName, Email, PasswordHash, Language, Status, CreatedAt,
    MobileNumber, PassportNumber, Nationality
) VALUES
(1, N'Local',   N'Nguyễn Minh Anh',  N'minhanh.nguyen@saigon.vn', N'AQAAAAEAACcQAAAAEDemoHashLocal01', N'VN', N'Active', '2026-10-01T09:00:00', N'0903123456', NULL, NULL),
(2, N'Local',   N'Lê Hoàng Phúc',    N'hoangphuc.le@saigon.vn',   N'AQAAAAEAACcQAAAAEDemoHashLocal02', N'VN', N'Active', '2026-10-03T11:15:00', N'0918654321', NULL, NULL),
(3, N'Local',   N'Phạm Thảo Vy',     N'thaovy.pham@saigon.vn',    N'AQAAAAEAACcQAAAAEDemoHashLocal03', N'EN', N'Active', '2026-10-05T14:30:00', N'0987112233', NULL, NULL),
(4, N'Tourist', N'Emily Carter',     N'emily.carter@travel.com',  N'AQAAAAEAACcQAAAAEDemoHashTour01',  N'EN', N'Active', '2026-10-10T08:45:00', NULL, N'P98765432', N'Australia'),
(5, N'Tourist', N'Kenji Takahashi',  N'kenji.t@tokyo.jp',         N'AQAAAAEAACcQAAAAEDemoHashTour02',  N'EN', N'Active', '2026-10-12T16:20:00', NULL, N'TK4455667', N'Japan');
SET IDENTITY_INSERT dbo.Customers OFF;
GO

-- 2. Addresses (Home, Office, Hotel + 1 out-of-range >10 km address)
SET IDENTITY_INSERT dbo.Addresses ON;
INSERT INTO dbo.Addresses (
    AddressId, CustomerId, Label, Street, Ward, District, Latitude, Longitude, HotelName, RoomNumber
) VALUES
(1, 1, N'Home',   N'45 Lý Tự Trọng',          N'Bến Nghé',    N'District 1',  10.7760, 106.7010, NULL, NULL),
(2, 1, N'Office', N'182 Võ Văn Tần',           N'Võ Thị Sáu',  N'District 3',  10.7800, 106.6860, NULL, NULL),
(3, 2, N'Home',   N'105 Nguyễn Thị Thập',      N'Tân Quy',     N'District 7',  10.7320, 106.7180, NULL, NULL),
(4, 3, N'Home',   N'78 Điện Biên Phủ',         N'Phường 17',   N'Bình Thạnh',  10.8010, 106.7120, NULL, NULL),
(5, 4, N'Hotel',  N'19 Công Trường Lam Sơn',   N'Bến Nghé',    N'District 1',  10.7766, 106.7034, N'Caravelle Saigon', N'1104'),
(6, 5, N'Hotel',  N'17 Tôn Đức Thắng',         N'Bến Nghé',    N'District 1',  10.7742, 106.7062, N'Liberty Central Riverside', N'708'),
(7, 2, N'Office', N'88 Tỉnh Lộ 8',             N'Tân An Hội',  N'Củ Chi',      10.9500, 106.5500, NULL, NULL);
SET IDENTITY_INSERT dbo.Addresses OFF;
GO

-- 3. Hubs (4 HCMC hubs, 08:00-22:00, CapacityThreshold = 15)
SET IDENTITY_INSERT dbo.Hubs ON;
INSERT INTO dbo.Hubs (
    HubId, Name, Street, District, Latitude, Longitude, CapacityThreshold, OpenTime, CloseTime, Status
) VALUES
(1, N'SaigonBite Hub - Bến Thành (D1)',  N'24 Lê Lai',          N'District 1',  10.7725, 106.6980, 15, '08:00:00', '22:00:00', N'Open'),
(2, N'SaigonBite Hub - Võ Văn Tần (D3)', N'90 Võ Văn Tần',      N'District 3',  10.7772, 106.6889, 15, '08:00:00', '22:00:00', N'Open'),
(3, N'SaigonBite Hub - Landmark (BT)',   N'208 Nguyễn Hữu Cảnh',N'Bình Thạnh',  10.7950, 106.7218, 15, '08:00:00', '22:00:00', N'Open'),
(4, N'SaigonBite Hub - Thủ Đức (Pilot)', N'120 Võ Văn Ngân',    N'Thủ Đức',     10.8505, 106.7719, 15, '08:00:00', '22:00:00', N'Closed');
SET IDENTITY_INSERT dbo.Hubs OFF;
GO

-- 4. StaffAccounts (All 5 roles)
SET IDENTITY_INSERT dbo.StaffAccounts ON;
INSERT INTO dbo.StaffAccounts (StaffId, FullName, Username, PasswordHash, Role, HubId, Status) VALUES
(1, N'Trần Quốc Bảo',  N'kitchen.d1',   N'AQAAAAEAACcQAAAAEDemoHashStaff01', N'KitchenStaff', 1,    N'Active'),
(2, N'Võ Thanh Tùng',  N'kitchen.d3',   N'AQAAAAEAACcQAAAAEDemoHashStaff02', N'KitchenStaff', 2,    N'Active'),
(3, N'Đặng Văn Hùng',  N'shipper.d1',   N'AQAAAAEAACcQAAAAEDemoHashStaff03', N'Shipper',      1,    N'Active'),
(4, N'Bùi Minh Khoa',  N'shipper.bt',   N'AQAAAAEAACcQAAAAEDemoHashStaff04', N'Shipper',      3,    N'Active'),
(5, N'Ngô Ngọc Lan',   N'office.staff', N'AQAAAAEAACcQAAAAEDemoHashStaff05', N'OfficeStaff',  NULL, N'Active'),
(6, N'Trần Minh Nghĩa',N'admin.f1',     N'AQAAAAEAACcQAAAAEDemoHashStaff06', N'Admin',        NULL, N'Active'),
(7, N'Thân Vũ Gia Khiêm', N'manager.f1',N'AQAAAAEAACcQAAAAEDemoHashStaff07', N'Manager',      NULL, N'Active');
SET IDENTITY_INSERT dbo.StaffAccounts OFF;
GO

-- 5. Brands (3 bilingual virtual brands)
SET IDENTITY_INSERT dbo.Brands ON;
INSERT INTO dbo.Brands (BrandId, NameEn, NameVi, Cuisine, Status) VALUES
(1, N'Saigon Phở House',   N'Phở Sài Gòn',        N'Vietnamese Noodle', N'Active'),
(2, N'Bánh Mì Street',     N'Bánh Mì Phố',        N'Vietnamese Banh Mi',N'Active'),
(3, N'Green Bowl Saigon',  N'Salad Xanh Sài Gòn', N'Healthy Bowls',     N'Active');
SET IDENTITY_INSERT dbo.Brands OFF;
GO

-- 6. MenuItems (12 bilingual items across 3 brands)
SET IDENTITY_INSERT dbo.MenuItems ON;
INSERT INTO dbo.MenuItems (
    MenuItemId, BrandId, NameEn, NameVi, DescriptionEn, DescriptionVi, Price, Status
) VALUES
(1,  1, N'Special Beef Phở',        N'Phở Bò Đặc Biệt',        N'Slow-simmered 12h beef broth with brisket, flank, and beef balls.', N'Nước dùng bò hầm 12 giờ cùng nạm, gầu và bò viên.', 85000, N'Active'),
(2,  1, N'Free-Range Chicken Phở',  N'Phở Gà Ta',              N'Aromatic chicken broth with shredded free-range chicken and herbs.',  N'Nước dùng gà thanh ngọt với thịt gà ta xé và rau thơm.', 75000, N'Active'),
(3,  1, N'Wagyu Beef Phở',          N'Phở Bò Wagyu',           N'Premium seared Wagyu slices in signature Saigon beef broth.',       N'Thịt bò Wagyu áp chảo cùng nước dùng phở đặc trưng.', 135000, N'Active'),
(4,  1, N'Crispy Fried Spring Rolls',N'Chả Giò Giòn',          N'Four golden pork and taro spring rolls with fish sauce dip.',       N'Bốn cuốn chả giò nhân thịt khoai môn chấm nước mắm.', 55000, N'Active'),
(5,  2, N'Saigon Cold Cut Bánh Mì', N'Bánh Mì Thịt Nguội',     N'Crispy baguette with pate, pork roll, ham, pickled radish, herbs.', N'Bánh mì giòn với patê, chả lụa, thịt nguội, đồ chua.', 45000, N'Active'),
(6,  2, N'Charcoal Grilled Pork Bánh Mì', N'Bánh Mì Thịt Nướng',N'Lemongrass charcoal-grilled pork belly with chili mayo.',          N'Thịt heo nướng sả trên than hoa cùng sốt mayo ớt.', 52000, N'Active'),
(7,  2, N'Crispy Tofu Bánh Mì',     N'Bánh Mì Đậu Hũ Chay',    N'Soy-glazed crispy tofu, mushroom pate, and fresh herbs.',           N'Đậu hũ chiên giòn sốt tương, patê nấm và rau thơm.', 45000, N'Active'),
(8,  2, N'Saigon Iced Milk Coffee', N'Cà Phê Sữa Đá Sài Gòn',  N'Traditional Robusta phin coffee with condensed milk over ice.',       N'Cà phê phin Robusta truyền thống pha sữa đặc đá.', 35000, N'Active'),
(9,  3, N'Lemongrass Chicken Quinoa Bowl', N'Cơm Quinoa Gà Nướng Sả', N'Grilled chicken, tri-color quinoa, avocado, roasted sesame.', N'Gà nướng sả, diêm mạch ba màu, bơ tươi và mè rang.', 98000, N'Active'),
(10, 3, N'Teriyaki Salmon Poke Bowl', N'Salad Cá Hồi Teriyaki', N'Seared salmon, brown rice, edamame, cucumber, ginger dressing.',    N'Cá hồi áp chảo, gạo lứt, đậu nành Nhật và sốt gừng.', 125000, N'Active'),
(11, 3, N'Tropical Mango Shrimp Salad', N'Gỏi Xoài Tôm Tươi',  N'Green mango, poached tiger prawns, cashews, lime vinaigrette.',     N'Xoài xanh, tôm sú luộc, hạt điều và sốt chanh.', 89000, N'Active'),
(12, 3, N'Cold-Pressed Passion Juice', N'Nước Ép Chanh Dây Tươi', N'Fresh passion fruit and honey cold-pressed 350ml bottle.',         N'Chanh dây tươi ép lạnh pha mật ong chai 350ml.', 42000, N'Active');
SET IDENTITY_INSERT dbo.MenuItems OFF;
GO

-- 7. HubMenuItems (Hubs 1, 2, 3 carry all 12 items; 2 items marked SoldOut for UC3 stock testing)
INSERT INTO dbo.HubMenuItems (HubId, MenuItemId, Availability, UpdatedAt) VALUES
(1, 1,  N'Available', '2026-12-01T08:00:00'),
(1, 2,  N'Available', '2026-12-01T08:00:00'),
(1, 3,  N'SoldOut',   '2026-12-10T11:30:00'),
(1, 4,  N'Available', '2026-12-01T08:00:00'),
(1, 5,  N'Available', '2026-12-01T08:00:00'),
(1, 6,  N'Available', '2026-12-01T08:00:00'),
(1, 7,  N'Available', '2026-12-01T08:00:00'),
(1, 8,  N'Available', '2026-12-01T08:00:00'),
(1, 9,  N'Available', '2026-12-01T08:00:00'),
(1, 10, N'Available', '2026-12-01T08:00:00'),
(1, 11, N'Available', '2026-12-01T08:00:00'),
(1, 12, N'Available', '2026-12-01T08:00:00'),
(2, 1,  N'Available', '2026-12-01T08:00:00'),
(2, 2,  N'Available', '2026-12-01T08:00:00'),
(2, 3,  N'Available', '2026-12-01T08:00:00'),
(2, 4,  N'Available', '2026-12-01T08:00:00'),
(2, 5,  N'Available', '2026-12-01T08:00:00'),
(2, 6,  N'Available', '2026-12-01T08:00:00'),
(2, 7,  N'Available', '2026-12-01T08:00:00'),
(2, 8,  N'Available', '2026-12-01T08:00:00'),
(2, 9,  N'Available', '2026-12-01T08:00:00'),
(2, 10, N'SoldOut',   '2026-12-10T12:10:00'),
(2, 11, N'Available', '2026-12-01T08:00:00'),
(2, 12, N'Available', '2026-12-01T08:00:00'),
(3, 1,  N'Available', '2026-12-01T08:00:00'),
(3, 2,  N'Available', '2026-12-01T08:00:00'),
(3, 3,  N'Available', '2026-12-01T08:00:00'),
(3, 4,  N'Available', '2026-12-01T08:00:00'),
(3, 5,  N'Available', '2026-12-01T08:00:00'),
(3, 6,  N'Available', '2026-12-01T08:00:00'),
(3, 7,  N'Available', '2026-12-01T08:00:00'),
(3, 8,  N'Available', '2026-12-01T08:00:00'),
(3, 9,  N'Available', '2026-12-01T08:00:00'),
(3, 10, N'Available', '2026-12-01T08:00:00'),
(3, 11, N'Available', '2026-12-01T08:00:00'),
(3, 12, N'Available', '2026-12-01T08:00:00');
GO

-- 8. Vouchers (Active Percentage with cap, Active FixedAmount, Expired, Inactive)
SET IDENTITY_INSERT dbo.Vouchers ON;
INSERT INTO dbo.Vouchers (
    VoucherId, Code, DiscountType, DiscountValue, MaxDiscount, MinSpend, StartDate, ExpiryDate, Status
) VALUES
(1, N'SAIGON20',   N'Percentage',  20.00, 40000, 100000, '2026-11-01', '2027-03-31', N'Active'),
(2, N'WELCOME25K', N'FixedAmount', 25000, NULL,   80000, '2026-11-01', '2027-03-31', N'Active'),
(3, N'OLD10',      N'Percentage',  10.00, 20000,  50000, '2026-01-01', '2026-06-30', N'Expired'),
(4, N'PAUSE15',    N'FixedAmount', 15000, NULL,   70000, '2026-11-01', '2027-01-31', N'Inactive');
SET IDENTITY_INSERT dbo.Vouchers OFF;
GO

-- 9. Orders (Covering all 11 OrderStates; pricing strictly follows Haversine + QuietHub 15% + Voucher)
SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (
    OrderId, OrderNo, CustomerId, HubId, AddressId, VoucherId, State,
    PlacedAt, ConfirmedAt, PreparingAt, ReadyAt, DeliveredAt, ClosedAt,
    Subtotal, QuietHubDiscount, VoucherDiscount, DeliveryFee, Total, DistanceKm, ReasonText
) VALUES
-- Order 1: Delivered (COD, Customer 1, Hub 1, 0.5km -> fee 15k, WELCOME25K -> -25k)
(1,  N'SB-20261209-0001', 1, 1, 1, 2, N'Delivered',
     '2026-12-09T11:30:00', '2026-12-09T11:32:00', '2026-12-09T11:35:00', '2026-12-09T11:50:00', '2026-12-09T12:12:00', '2026-12-09T12:12:00',
     170000, 0, 25000, 15000, 160000, 0.5, NULL),

-- Order 2: Delivered (MoMo, Tourist 4 at Hotel, Hub 1, 0.7km -> fee 15k, SAIGON20 20% of 160k = 32k)
(2,  N'SB-20261209-0002', 4, 1, 5, 1, N'Delivered',
     '2026-12-09T18:10:00', '2026-12-09T18:12:00', '2026-12-09T18:15:00', '2026-12-09T18:30:00', '2026-12-09T18:48:00', '2026-12-09T18:48:00',
     160000, 0, 32000, 15000, 143000, 0.7, NULL),

-- Order 3: Refunded (VnPay, Customer 2, Hub 1, 5.0km -> fee 25k, no voucher; approved wrong-order complaint)
(3,  N'SB-20261209-0003', 2, 1, 3, NULL, N'Refunded',
     '2026-12-09T19:00:00', '2026-12-09T19:02:00', '2026-12-09T19:05:00', '2026-12-09T19:20:00', '2026-12-09T19:45:00', '2026-12-09T20:20:00',
     140000, 0, 0, 25000, 165000, 5.0, N'Approved complaint: wrong item packed'),

-- Order 4: Delivering (COD, Customer 3, switched to quieter Hub 3 -> 15% QuietHubDiscount on 180k = 27k, 1.2km -> fee 15k)
(4,  N'SB-20261210-0004', 3, 3, 4, NULL, N'Delivering',
     '2026-12-10T11:40:00', '2026-12-10T11:42:00', '2026-12-10T11:45:00', '2026-12-10T12:00:00', NULL, NULL,
     180000, 27000, 0, 15000, 168000, 1.2, NULL),

-- Order 5: Ready (Card, Tourist 5 at Hotel, Hub 1, 0.9km -> fee 15k)
(5,  N'SB-20261210-0005', 5, 1, 6, NULL, N'Ready',
     '2026-12-10T12:00:00', '2026-12-10T12:02:00', '2026-12-10T12:06:00', '2026-12-10T12:20:00', NULL, NULL,
     125000, 0, 0, 15000, 140000, 0.9, NULL),

-- Order 6: Preparing (PayPal, Tourist 4, Hub 2, 1.6km -> fee 15k)
(6,  N'SB-20261210-0006', 4, 2, 5, NULL, N'Preparing',
     '2026-12-10T12:15:00', '2026-12-10T12:17:00', '2026-12-10T12:20:00', NULL, NULL, NULL,
     135000, 0, 0, 15000, 150000, 1.6, NULL),

-- Order 7: Confirmed (MoMo, Customer 1 at Office, Hub 2, 0.4km -> fee 15k)
(7,  N'SB-20261210-0007', 1, 2, 2, NULL, N'Confirmed',
     '2026-12-10T12:22:00', '2026-12-10T12:24:00', NULL, NULL, NULL, NULL,
     97000, 0, 0, 15000, 112000, 0.4, NULL),

-- Order 8: Pending (COD, Customer 1 at Home, Hub 1, 0.5km -> fee 15k)
(8,  N'SB-20261210-0008', 1, 1, 1, NULL, N'Pending',
     '2026-12-10T12:30:00', NULL, NULL, NULL, NULL, NULL,
     87000, 0, 0, 15000, 102000, 0.5, NULL),

-- Order 9: Cancelled (Customer cancelled while Pending, VnPay voided)
(9,  N'SB-20261210-0009', 2, 1, 3, NULL, N'Cancelled',
     '2026-12-10T10:05:00', NULL, NULL, NULL, NULL, '2026-12-10T10:08:00',
     85000, 0, 0, 25000, 110000, 5.0, N'Customer changed mind before confirmation'),

-- Order 10: Rejected (Kitchen rejected due to ingredient outage, Card voided)
(10, N'SB-20261210-0010', 3, 1, 4, NULL, N'Rejected',
     '2026-12-10T11:25:00', NULL, NULL, NULL, NULL, '2026-12-10T11:28:00',
     135000, 0, 0, 20000, 155000, 3.5, N'Wagyu beef batch sold out'),

-- Order 11: Failed (Delivery failed: customer unreachable at gate, MoMo voided)
(11, N'SB-20261209-0011', 2, 1, 3, NULL, N'Failed',
     '2026-12-09T17:00:00', '2026-12-09T17:02:00', '2026-12-09T17:05:00', '2026-12-09T17:20:00', NULL, '2026-12-09T18:05:00',
     98000, 0, 0, 25000, 123000, 5.0, N'Customer did not answer phone after 3 attempts'),

-- Order 12: Draft (Active cart for Customer 1 at Hub 1)
(12, N'SB-20261210-0012', 1, 1, 1, NULL, N'Draft',
     NULL, NULL, NULL, NULL, NULL, NULL,
     75000, 0, 0, 0, 75000, 0.5, NULL);
SET IDENTITY_INSERT dbo.Orders OFF;
GO

-- 10. OrderLines (Matches each order's exact Subtotal)
INSERT INTO dbo.OrderLines (OrderId, [LineNo], MenuItemId, Quantity, UnitPrice, Note) VALUES
(1,  1, 1,  2, 85000,  N'Extra herbs'),
(2,  1, 1,  1, 85000,  NULL),
(2,  2, 2,  1, 75000,  N'No scallions'),
(3,  1, 1,  1, 85000,  NULL),
(3,  2, 4,  1, 55000,  NULL),
(4,  1, 9,  1, 98000,  NULL),
(4,  2, 12, 1, 42000,  NULL),
(4,  3, 8,  1, 40000,  N'Upsize iced coffee'), -- Note: UnitPrice snapshot at order time
(5,  1, 10, 1, 125000, N'Dressing on the side'),
(6,  1, 3,  1, 135000, N'Medium rare Wagyu'),
(7,  1, 6,  1, 52000,  N'Extra chili'),
(7,  2, 7,  1, 45000,  NULL),
(8,  1, 6,  1, 52000,  NULL),
(8,  2, 8,  1, 35000,  N'Less ice'),
(9,  1, 1,  1, 85000,  NULL),
(10, 1, 3,  1, 135000, NULL),
(11, 1, 9,  1, 98000,  NULL),
(12, 1, 2,  1, 75000,  NULL);
GO

-- 11. Payments (One per placed order; covers all 5 PaymentMethods)
SET IDENTITY_INSERT dbo.Payments ON;
INSERT INTO dbo.Payments (PaymentId, OrderId, Method, Amount, Status, GatewayRef, PaidAt) VALUES
(1,  1,  N'Cod',    160000, N'Collected',  N'COD-D1-0001',   '2026-12-09T12:12:00'),
(2,  2,  N'MoMo',   143000, N'Paid',       N'MOMO-998102',   '2026-12-09T18:10:00'),
(3,  3,  N'VnPay',  165000, N'Refunded',   N'VNPAY-774210',  '2026-12-09T19:00:00'),
(4,  4,  N'Cod',    168000, N'CodPending', NULL,             NULL),
(5,  5,  N'Card',   140000, N'Paid',       N'CARD-550192',   '2026-12-10T12:00:00'),
(6,  6,  N'PayPal', 150000, N'Paid',       N'PP-882014',     '2026-12-10T12:15:00'),
(7,  7,  N'MoMo',   112000, N'Paid',       N'MOMO-998311',   '2026-12-10T12:22:00'),
(8,  8,  N'Cod',    102000, N'CodPending', NULL,             NULL),
(9,  9,  N'VnPay',  110000, N'Voided',     N'VNPAY-774390',  '2026-12-10T10:05:00'),
(10, 10, N'Card',   155000, N'Voided',     N'CARD-550111',   '2026-12-10T11:25:00'),
(11, 11, N'MoMo',   123000, N'Voided',     N'MOMO-998055',   '2026-12-09T17:00:00');
SET IDENTITY_INSERT dbo.Payments OFF;
GO

-- 12. Deliveries (Assigned, PickedUp, Completed, Failed)
SET IDENTITY_INSERT dbo.Deliveries ON;
INSERT INTO dbo.Deliveries (
    DeliveryId, OrderId, ShipperId, Status, AssignedAt, PickedUpAt, CompletedAt, FailureReason
) VALUES
(1, 1,  3, N'Completed', '2026-12-09T11:51:00', '2026-12-09T11:55:00', '2026-12-09T12:12:00', NULL),
(2, 2,  3, N'Completed', '2026-12-09T18:31:00', '2026-12-09T18:34:00', '2026-12-09T18:48:00', NULL),
(3, 3,  3, N'Completed', '2026-12-09T19:21:00', '2026-12-09T19:25:00', '2026-12-09T19:45:00', NULL),
(4, 4,  4, N'PickedUp',  '2026-12-10T12:01:00', '2026-12-10T12:05:00', NULL, NULL),
(5, 11, 3, N'Failed',    '2026-12-09T17:22:00', '2026-12-09T17:26:00', '2026-12-09T18:05:00', N'Customer unreachable after 3 calls');
SET IDENTITY_INSERT dbo.Deliveries OFF;
GO

-- 13. CashHandovers (COD delivery handed over to Hub)
SET IDENTITY_INSERT dbo.CashHandovers ON;
INSERT INTO dbo.CashHandovers (
    HandoverId, DeliveryId, ShipperId, Amount, Status, CollectedAt, HandedOverAt
) VALUES
(1, 1, 3, 160000, N'HandedOver', '2026-12-09T12:12:00', '2026-12-09T21:30:00');
SET IDENTITY_INSERT dbo.CashHandovers OFF;
GO

-- 14. Ratings (Orders 1 and 2 rated by customers)
SET IDENTITY_INSERT dbo.Ratings ON;
INSERT INTO dbo.Ratings (RatingId, OrderId, CustomerId, FoodStars, DeliveryStars, Comment, RatedAt) VALUES
(1, 1, 1, 5, 5, N'Phở nóng hổi, giao nhanh!', '2026-12-09T12:25:00'),
(2, 2, 4, 5, 4, N'Great pho delivered right to the hotel lobby.', '2026-12-09T19:05:00');
SET IDENTITY_INSERT dbo.Ratings OFF;
GO

-- 15. Complaints (1 Open within 2h for Office Staff review; 1 Approved)
SET IDENTITY_INSERT dbo.Complaints ON;
INSERT INTO dbo.Complaints (
    ComplaintId, OrderId, CustomerId, ReviewedByStaffId, Reason, Description, PhotoUrl,
    Status, SubmittedAt, DecidedAt, DecisionNote
) VALUES
(1, 3, 2, 5,    N'WrongOrder', N'Ordered Special Beef Pho + Spring Rolls but received Chicken Pho only.', N'/uploads/complaints/order3-proof.jpg',
    N'Approved', '2026-12-09T20:05:00', '2026-12-09T20:18:00', N'Photo verified; full refund approved.'),
(2, 2, 4, NULL, N'LateOrder',  N'Broth spilled slightly inside bag during rain.', N'/uploads/complaints/order2-proof.jpg',
    N'Open', '2026-12-09T19:15:00', NULL, NULL);
SET IDENTITY_INSERT dbo.Complaints OFF;
GO

-- 16. Refunds (Processed refund for approved Complaint 1)
SET IDENTITY_INSERT dbo.Refunds ON;
INSERT INTO dbo.Refunds (RefundId, ComplaintId, PaymentId, Amount, Status, CreatedAt, ProcessedAt) VALUES
(1, 1, 3, 165000, N'Processed', '2026-12-09T20:18:00', '2026-12-09T20:20:00');
SET IDENTITY_INSERT dbo.Refunds OFF;
GO

SET NOCOUNT OFF;
GO
