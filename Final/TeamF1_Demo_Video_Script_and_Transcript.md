# Nền Tảng SaigonBite OFDH — Kịch Bản & Lời Thoại Video Demo 15 Phút
**Nhóm F1 | Môn RAD Sem01_2627**
- **524K0033 — Huỳnh Trung Tín** (`UC1: Place an Order` / Đặt món) — ~5 phút (`00:00–05:00`)
- **524K0032 — Trần Minh Nghĩa** (`UC5: Admin Master CRUD` / Quản trị dữ liệu gốc) — ~4,5 phút (`05:00–09:30`)
- **524K0006 — Thân Vũ Gia Khiêm** (`UC4: Deliver an Order` / Giao hàng & Đóng gói kiểm thử) — ~5,5 phút (`09:30–15:00`)

**Các liên kết hiển thị trong video:**
- GitHub Repository: `https://github.com/killkillton/RAD_Final` (`v1.0-part3` / `v1.1-final`)
- Figma UI Prototype: `https://www.figma.com/design/5OCBYp8DyPmYTNmaNwXfqQ/RAD_Final?node-id=0-1&t=QEz5HSzFoqUAMuNS-1`

---

## Phần 1 — Giới Thiệu Nhóm & UC1: Place an Order (`00:00 – 05:00`)
**Người trình bày:** `524K0033` — Huỳnh Trung Tín

### `[00:00 – 01:15]` Mở đầu, Bài toán SaigonBite & Tổng quan Kiến trúc
- **[Thao tác màn hình]:** Mở Slide 1 (`TeamF1_Presentation_for_SaigonBite.pptx`), sau đó chuyển sang Slide 13 (`subsystem_dcd.png` và `erd_16_tables.png`).
- **Lời thoại:**
  > "Xin chào thầy Trung và các bạn. Chúng em là Nhóm F1, hôm nay xin trình bày bài nộp cuối kỳ cho nền tảng SaigonBite Online Food Delivery Hub (OFDH). SaigonBite vận hành các bếp trung tâm chỉ phục vụ giao hàng tại TP. Hồ Chí Minh, nơi mỗi hub nấu cho nhiều thương hiệu ảo. Trước đây, việc nhận đơn thủ công qua điện thoại và Zalo khiến bếp quá tải vào giờ cao điểm, báo phí giao hàng thiếu nhất quán, khách du lịch nước ngoài khó đặt món và việc đối soát tiền mặt cuối ngày dễ sai sót.
  > Nhóm gồm 3 thành viên đã hoàn thiện cả 6 use case cốt lõi trên kiến trúc ASP.NET Core MVC (.NET 8) 4 tầng kết hợp 16 bảng dữ liệu bền vững trong EF Core và bộ script SQL Server (`src/sql/`), bộ giao diện Figma song ngữ Anh–Việt gồm 13 màn hình, cùng 40 test case tự động xUnit. Trong video 15 phút này, mỗi thành viên sẽ trình bày một use case tiêu biểu từ mô hình phân tích – thiết kế đến Figma UI, test case và chạy thử trực tiếp trên ứng dụng."

### `[01:15 – 02:30]` Mô hình Phân tích & Thiết kế UC1 (`2.2.1` & `3.1`)
- **[Thao tác màn hình]:** Mở `TeamF1_BRS_SRS_for_SaigonBite.pdf` qua PDF bookmarks tại mục **2.2.1 Use Case 1**, trình chiếu Activity Diagram, SSD (`login`, `browseHubs`, `selectHub`, `addItem`, `checkout`, `chooseHub`, `applyVoucher`, `placeOrder`), State Machine của Order/Payment (`Draft -> Pending`, `Initiated -> Paid/CodPending/Failed`) và **3.1.5 Final DCD**.
- **Lời thoại:**
  > "Với **Use Case 1: Place an Order**, trước hết em xác định các tiền điều kiện — chỉ cho phép khách hàng đã đăng ký (Local hoặc Foreign Tourist), không cho đặt ẩn danh — cùng 8 hậu điều kiện từ PC1 đến PC8 gắn trực tiếp với máy trạng thái của Order và Payment. Khi thanh toán, `PricingService` tính khoảng cách Haversine tối đa 10 km (`15.000 VND` cho `<= 3 km`, cộng `5.000 VND` cho mỗi km bắt đầu tiếp theo) với giá trị đơn tối thiểu `50.000 VND`. `HubLoadBalancer` kiểm tra ngưỡng quá tải `15` đơn đang xử lý (`Confirmed` và `Preparing`) để gợi ý hub lân cận vắng hơn trong bán kính 10 km kèm ưu đãi giảm 15% trước khi áp dụng tối đa một voucher. Thanh toán đi qua Strategy Pattern (`IPaymentStrategy`) hỗ trợ 5 kênh sandbox: MoMo, VNPay, Card, PayPal và COD."

### `[02:30 – 03:30]` Giao diện Figma UC1 & Truy vết từ SSD (`UC1-S1`..`UC1-S4`)
- **[Thao tác màn hình]:** Mở file Figma công khai `RAD_Final`, phóng to hàng 1 gồm 4 frame `UC1-S1_Login_Register`, `UC1-S2_Browse_Hub_Menu`, `UC1-S3_Cart_Checkout`, `UC1-S4_Order_Receipt`.
- **Lời thoại:**
  > "Trên file Figma `RAD_Final`, mỗi thao tác trong SSD của UC1 được ánh xạ 1:1 sang màn hình di động (`390x844`): `UC1-S1` tách biệt đăng ký Local Customer (số điện thoại) và Foreign Tourist (hộ chiếu, quốc tịch, khách sạn); `UC1-S2` hiển thị bộ chọn hub, mức tải hiện tại, bộ lọc thương hiệu và nút chuyển đổi EN/VN; `UC1-S3` hiển thị cảnh báo hub bận kèm ưu đãi -15%, ô nhập mã `SAIGON20`, bảng kê giá chi tiết và 5 kênh thanh toán `IPaymentStrategy`; cuối cùng `UC1-S4` hiển thị hóa đơn xác nhận đơn ở trạng thái `Pending`."

### `[03:30 – 05:00]` Demo trực tiếp ứng dụng MVC & Test hậu điều kiện (`T-01`..`T-08`)
- **[Thao tác màn hình]:** Chuyển sang ứng dụng ASP.NET Core MVC đang chạy (`http://localhost:5189`). Bấm nút chuyển đổi `EN | VN`, đăng nhập `customer@saigonbite.demo` (`BiteDemo123!`), vào `/Menu`, chọn món, mở `/Orders/Checkout`, nhập mã `SAIGON20`, chọn thanh toán `MoMo`, đặt hàng và xem màn hình `/Orders/Details`. Mở nhanh `PostConditionTests.cs` chỉ các test `T-01`..`T-08`.
- **Lời thoại:**
  > "Đây là ứng dụng ASP.NET Core MVC đang chạy thực tế: em có thể chuyển đổi tức thời giữa tiếng Anh và tiếng Việt ngay trên thanh tiêu đề, đăng nhập bằng tài khoản khách hàng demo, thêm món từ Saigon Phở House tại Hub Bến Thành, áp dụng mã `SAIGON20`, chọn MoMo và xác nhận đặt đơn. Hệ thống chuyển đơn từ `Draft` sang `Pending`, đáp ứng đúng các hậu điều kiện PC1–PC4 đã được kiểm chứng qua các test case `T-01` đến `T-08`. Tiếp theo, mời Nghĩa trình bày UC5."

---

## Phần 2 — UC5: Admin Master CRUD & Cơ sở dữ liệu 16 Bảng (`05:00 – 09:30`)
**Người trình bày:** `524K0032` — Trần Minh Nghĩa

### `[05:00 – 06:20]` Mô hình Phân tích, ERD 16 Bảng & Thiết kế UC5 (`2.1.7`, `2.2.5`, `3.5`, `4.3.1`)
- **[Thao tác màn hình]:** Chuyển bookmark PDF sang **2.1.7 Domain Class Model**, **2.2.5 Use Case 5**, **3.5.5 Final DCD** và **4.3.1 Figure 111 (ERD 16 bảng)** + mở nhanh `src/sql/create_db_and_tables.sql`.
- **Lời thoại:**
  > "Cảm ơn Tín. Em là Trần Minh Nghĩa, Scrum Master của Sprint 2, xin trình bày **Use Case 5: Manage Hubs, Brands, Menu Items, Vouchers and Accounts**. Trong mục 2.1.7 và 4.3.1, toàn bộ 16 lớp bền vững của Domain Model được ánh xạ 1:1 sang 16 bảng SQL — áp dụng chiến lược Table-Per-Hierarchy cho bảng `Customers` (phân biệt `Local` và `Tourist`), quan hệ thành phần cho `Addresses` và `OrderLines`, cùng bảng kết hợp `HubMenuItems` quản lý tình trạng `Available` hoặc `SoldOut` theo từng hub.
  > Ở UC5 cùng các hậu điều kiện PC1–PC7, Admin có thể tạo và cấu hình hub (giờ mở cửa `08:00–22:00`, ngưỡng `15`), quản lý thương hiệu và món ăn song ngữ, phân bổ món vào hub, vô hiệu hóa/hết hạn voucher và khóa tài khoản. Đặc biệt, thao tác đóng hub được bảo vệ chặt: `Hub.Close(activeOrders)` sẽ từ chối nếu hub vẫn còn đơn đang xử lý."

### `[06:20 – 07:20]` Giao diện Figma UC5 (`UC5-S1_Admin_Master_CRUD`)
- **[Thao tác màn hình]:** Phóng to frame desktop `UC5-S1_Admin_Master_CRUD` (`1440x900`) trên Figma.
- **Lời thoại:**
  > "Trong Figma frame `UC5-S1_Admin_Master_CRUD`, giao diện Admin được thiết kế ở kích thước desktop `1440x900` với thanh điều hướng bên trái cho Hubs, Brands, Menu items, Hub assignment, Vouchers và Staff & customers, kèm bảng điều chỉnh nhanh Edit Hub — truy vết trực tiếp từ các thao tác SSD `openList`, `submitRecord`, `deactivate` và `assignToHub` của UC5."

### `[07:20 – 09:30]` Demo trực tiếp Admin CRUD & Test hậu điều kiện (`T-27`..`T-33`)
- **[Thao tác màn hình]:** Đăng nhập bằng tài khoản `admin` (`BiteDemo123!`) tại `/Admin`. Chuyển qua các tab (`hubs`, `brands`, `menu`, `assignments`, `vouchers`, `staff`, `customers`), tạo/sửa một voucher hoặc cập nhật phân bổ `HubMenuItem`, minh họa quy tắc chặn đóng hub khi còn đơn hoạt động và chỉ các test `T-27`..`T-33`.
- **Lời thoại:**
  > "Trên ứng dụng web tại đường dẫn `/Admin`, em đăng nhập với quyền Admin. Giao diện hiển thị đầy đủ 7 phân hệ dữ liệu gốc: quản lý Hub, Brand, MenuItem song ngữ EN/VN, phân bổ món theo Hub qua `HubMenuItems`, Voucher và tài khoản nhân viên/khách hàng. Khi thử đóng Hub D1 đang có đơn hoạt động, hệ thống chặn lại đúng như thiết kế miền nghiệp vụ, còn với hub không có đơn đang mở thì cho phép đóng sang `Closed` và mở lại bình thường — tất cả đã vượt qua các test case `T-27` đến `T-33`. Mời Khiêm tiếp tục với UC4."

---

## Phần 3 — UC4: Deliver an Order, Kiểm thử & Tổng kết (`09:30 – 15:00`)
**Người trình bày:** `524K0006` — Thân Vũ Gia Khiêm

### `[09:30 – 10:45]` Mô hình Phân tích & Thiết kế UC4 (`2.2.4` & `3.4`)
- **[Thao tác màn hình]:** Mở bookmark PDF tại **2.2.4 Use Case 4** (Activity Diagram, SSD: `viewReadyOrders`, `acceptOrder`, `releaseDelivery`, `confirmPickup`, `completeDelivery`, `reportFailure`, `handOverCash`, State Machine của Delivery và CashHandover) và **3.4.5 Final DCD**.
- **Lời thoại:**
  > "Cảm ơn Nghĩa. Em là Thân Vũ Gia Khiêm, Scrum Master của Sprint 3, xin trình bày **Use Case 4: Deliver an Order**. Khi nhân viên bếp chuyển đơn sang trạng thái `Ready` ở UC3, shipper thuộc hub đó sẽ nhìn thấy đơn trong danh sách chờ giao. Máy trạng thái UC4 kiểm soát chặt quy trình bàn giao: `Delivery` bắt đầu ở `Assigned` khi nhận đơn (`acceptOrder`, có thể nhả đơn `Released` trước khi lấy hàng), chuyển sang `PickedUp` khi xác nhận lấy món (`confirmPickup` đồng thời đưa `Order` sang `Delivering`), và kết thúc ở `Completed` (`Order -> Delivered`) hoặc `Failed` (`Order -> Failed` và hủy thanh toán online). Với đơn COD, khi giao thành công hệ thống tự tạo bản ghi `CashHandover` ở trạng thái `Collected` để shipper sửa số tiền, hủy hoặc nộp quỹ `HandedOver` cuối ngày."

### `[10:45 – 11:35]` Giao diện Figma UC4 (`UC4-S1`, `UC4-S2`)
- **[Thao tác màn hình]:** Phóng to hai frame di động hàng 2 trên Figma: `UC4-S1_Shipper_Ready_Delivery` và `UC4-S2_Shipper_Cash_Handover`.
- **Lời thoại:**
  > "Trên Figma, màn hình `UC4-S1` hiển thị danh sách đơn `Ready` kèm khoảng cách Haversine, địa chỉ nhà/văn phòng hoặc số phòng khách sạn và các nút thao tác Accept, Pickup, Complete, Fail; màn hình `UC4-S2` hiển thị sổ đối soát tiền mặt COD của shipper để nộp lại cho hub."

### `[11:35 – 13:05]` Demo trực tiếp Giao hàng UC4 & Xem nhanh Báo cáo UC6
- **[Thao tác màn hình]:** Đăng nhập tài khoản `shipper` (`BiteDemo123!`), mở `/Staff/Deliveries`, nhận đơn COD mẫu `SB-20261212-0004` đang ở `Ready`, bấm Confirm Pickup, bấm Complete Delivery để thu COD, rồi sang `/Staff/Handover` bấm `HandOver`. Sau đó đăng nhập nhanh `manager` mở `/Reports` và minh họa nút xuất CSV/HTML.
- **Lời thoại:**
  > "Trên ứng dụng thực tế, khi đăng nhập với vai trò `shipper` tại `/Staff/Deliveries`, ta thấy đơn COD `SB-20261212-0004` đang ở trạng thái `Ready`. Em bấm nhận đơn, xác nhận lấy hàng — đơn chuyển sang `Delivering` — và hoàn tất giao hàng, hệ thống tự động ghi nhận thanh toán COD thành `Collected` và tạo dòng `CashHandover`. Sang mục đối soát tiền mặt, em bấm nộp quỹ về hub (`HandedOver`). Để thấy sự tích hợp xuyên suốt cả 6 use case, khi đăng nhập quyền `manager` tại `/Reports`, doanh thu và chỉ số giao hàng của đơn vừa hoàn tất được cập nhật ngay và có thể xuất ra file CSV hoặc bản in HTML."

### `[13:05 – 15:00]` Chạy trực tiếp 40/40 xUnit Tests, GitHub Release & Kết thúc
- **[Thao tác màn hình]:** Mở terminal tại `c:\Users\HOME\Downloads\RAD`, chạy lệnh `dotnet test src/SaigonBite.sln --logger "console;verbosity=normal"` hiển thị **40 / 40 Passed (0.94s)**, mở trang GitHub `https://github.com/killkillton/RAD_Final` (`v1.0-part3` và `v1.1-final`) và chiếu Slide 16.
- **Lời thoại:**
  > "Cuối cùng, khi chạy toàn bộ bộ kiểm thử xUnit từ dòng lệnh, tất cả 40 test case hậu điều kiện và kiểm thử tích hợp (`T-01` đến `T-40`) — bao gồm `T-21` đến `T-26` của UC4 và `T-39`, `T-40` nối liền cả 6 use case — đều đạt 40/40 thành công trong chưa đầy 1 giây với 0 lỗi.
  > Toàn bộ mã nguồn C#, script SQL, file nguồn sơ đồ UML, link Figma công khai, báo cáo BRS/SRS hoàn chỉnh có bookmark PDF, Team Workbook, Marking Sheet và các bản phát hành gắn thẻ `v1.0-part3`, `v1.1-final` đều đã được đẩy đầy đủ lên GitHub của nhóm. Nhóm F1 xin chân thành cảm ơn thầy và các bạn đã theo dõi!"
