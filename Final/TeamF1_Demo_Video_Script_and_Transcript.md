# Nền Tảng SaigonBite OFDH — Kịch Bản & Lời Thoại Video Demo 15 Phút
**Nhóm F1 | Môn RAD Sem01_2627**
- **524K0033 — Huỳnh Trung Tín** (`UC1: Place an Order` + Toàn bộ phần chạy demo ứng dụng MVC trực tiếp & `dotnet test`) — ~6,5 phút
- **524K0032 — Trần Minh Nghĩa** (`UC5: Admin Master CRUD` — thuyết trình mô hình, CSDL 16 bảng & Figma, không cần thao tác app) — ~4 phút
- **524K0006 — Thân Vũ Gia Khiêm** (`UC4: Deliver an Order` & Tổng kết Sprint — thuyết trình mô hình, trạng thái & Figma, không cần thao tác app) — ~4,5 phút

**Các liên kết hiển thị trong video:**
- GitHub Repository: `https://github.com/killkillton/RAD_Final` (`v1.0-part3` / `v1.1-final`)
- Figma UI Prototype: `https://www.figma.com/design/5OCBYp8DyPmYTNmaNwXfqQ/RAD_Final?node-id=0-1&t=QEz5HSzFoqUAMuNS-1`

---

## Phần 1 — Mở Đầu & UC1: Place an Order (`00:00 – 03:30`)
**Người trình bày:** `524K0033` — Huỳnh Trung Tín *(trình chiếu slide/PDF/Figma)*

### `[00:00 – 01:15]` Giới thiệu Nhóm, Bài toán SaigonBite & Tổng quan Kiến trúc
- **[Thao tác màn hình — Tín]:** Mở Slide 1 (`Final/TeamF1_Presentation_for_SaigonBite.pptx`), chuyển nhanh qua Slide `subsystem_dcd.png` và `erd_16_tables.png`.
- **Lời thoại (Tín):**
  > "Xin chào thầy Trung và các bạn. Chúng em là Nhóm F1, hôm nay xin trình bày sản phẩm cuối kỳ cho nền tảng SaigonBite Online Food Delivery Hub (OFDH). SaigonBite vận hành các bếp trung tâm chỉ phục vụ giao hàng tại TP. Hồ Chí Minh, nơi mỗi hub nấu cho nhiều thương hiệu ảo. Trước đây, việc nhận đơn thủ công qua điện thoại và Zalo gây quá tải bếp vào giờ cao điểm, báo phí giao hàng thiếu nhất quán, khách du lịch nước ngoài khó đặt món và đối soát tiền mặt cuối ngày dễ sai lệch.
  > Nhóm gồm 3 thành viên đã hoàn thiện cả 6 use case cốt lõi trên kiến trúc ASP.NET Core MVC (.NET 8) 4 tầng với 16 bảng dữ liệu bền vững trong EF Core và script SQL Server (`src/sql/`), bộ thiết kế Figma song ngữ Anh–Việt gồm 13 màn hình và 40 test case tự động xUnit. Hôm nay mỗi thành viên sẽ trình bày phần phân tích – thiết kế và UI cho một use case tiêu biểu, sau đó em sẽ trực tiếp chạy demo toàn bộ hệ thống và kiểm thử tự động."

### `[01:15 – 02:30]` Mô hình Phân tích & Thiết kế UC1 (`2.2.1` & `3.1`)
- **[Thao tác màn hình — Tín]:** Mở `TeamF1_BRS_SRS_for_SaigonBite.pdf` qua bookmark tới mục **2.2.1 Use Case 1**, trình chiếu Activity Diagram, SSD (`login`, `browseHubs`, `selectHub`, `addItem`, `checkout`, `chooseHub`, `applyVoucher`, `placeOrder`), State Machine của Order/Payment và **3.1.5 Final DCD**.
- **Lời thoại (Tín):**
  > "Với **Use Case 1: Place an Order**, em đặt tiền điều kiện bắt buộc khách hàng phải đăng ký (Local hoặc Foreign Tourist, không cho đặt ẩn danh) và 8 hậu điều kiện PC1–PC8 gắn chặt với máy trạng thái của Order và Payment. Tại bước Checkout, `PricingService` tính khoảng cách Haversine tối đa 10 km (`15.000 VND` cho `<= 3 km`, cộng `5.000 VND` mỗi km bắt đầu tiếp theo) và kiểm tra mức tối thiểu `50.000 VND`. `HubLoadBalancer` kiểm tra ngưỡng `15` đơn đang xử lý (`Confirmed` và `Preparing`) để gợi ý các hub vắng hơn trong bán kính 10 km kèm ưu đãi giảm 15% trước khi áp dụng tối đa một voucher. Thanh toán sử dụng Strategy Pattern (`IPaymentStrategy`) hỗ trợ 5 kênh sandbox: MoMo, VNPay, Card, PayPal và COD."

### `[02:30 – 03:30]` Giao diện Figma UC1 (`UC1-S1`..`UC1-S4`)
- **[Thao tác màn hình — Tín]:** Mở file Figma công khai `RAD_Final`, phóng to hàng 1 gồm 4 frame `UC1-S1_Login_Register`, `UC1-S2_Browse_Hub_Menu`, `UC1-S3_Cart_Checkout`, `UC1-S4_Order_Receipt`.
- **Lời thoại (Tín):**
  > "Trên Figma `RAD_Final`, từng thao tác SSD của UC1 được chuyển thành màn hình di động `390x844`: `UC1-S1` phân tách đăng ký Local (số điện thoại) và Foreign Tourist (hộ chiếu, quốc tịch, khách sạn); `UC1-S2` có bộ chọn hub, thanh mức tải và nút chuyển đổi EN/VN; `UC1-S3` hiển thị cảnh báo hub bận kèm ưu đãi -15%, mã giảm giá `SAIGON20` và 5 kênh thanh toán; và `UC1-S4` hiển thị biên nhận trạng thái `Pending`. Tiếp theo, mời Nghĩa trình bày phần mô hình và giao diện của UC5."

---

## Phần 2 — UC5: Admin Master CRUD & Cơ sở dữ liệu 16 Bảng (`03:30 – 07:30`)
**Người trình bày:** `524K0032` — Trần Minh Nghĩa *(chỉ nói trên PDF/Slide/Figma — không thao tác app)*

### `[03:30 – 05:30]` Mô hình Phân tích, ERD 16 Bảng & Thiết kế UC5 (`2.1.7`, `2.2.5`, `3.5`, `4.3.1`)
- **[Thao tác màn hình — Tín chuyển trang giùm hoặc Nghĩa mở Slide/PDF]:** Mở **2.1.7 Domain Class Model**, **2.2.5 Use Case 5**, **3.5.5 Final DCD** và **4.3.1 Figure 111 (ERD 16 bảng)** + đoạn trích `src/sql/create_db_and_tables.sql`.
- **Lời thoại (Nghĩa):**
  > "Cảm ơn Tín. Em là Trần Minh Nghĩa, Scrum Master của Sprint 2, xin trình bày **Use Case 5: Manage Hubs, Brands, Menu Items, Vouchers and Accounts**.
  > Về mô hình dữ liệu trong mục 2.1.7 và 4.3.1, toàn bộ 16 lớp bền vững ánh xạ 1:1 xuống 16 bảng SQL Server và EF Core: bảng `Customers` sử dụng chiến lược Table-Per-Hierarchy với cột phân biệt `Local` và `Tourist`; các quan hệ thành phần như `Addresses` và `OrderLines` dùng khóa ngoại xóa nối tầng; còn liên kết nhiều–nhiều giữa `Hub` và `MenuItem` được quản lý qua bảng kết hợp `HubMenuItems` lưu trạng thái `Available` hoặc `SoldOut` riêng cho từng bếp.
  > Trong đặc tả phân tích và máy trạng thái của UC5 (PC1–PC7), Admin toàn quyền tạo, sửa và ngừng kích hoạt Hub, Brand, MenuItem song ngữ EN/VN, Voucher cũng như tài khoản nhân viên và khách hàng. Điểm quan trọng nhất ở thiết kế miền là luật bảo vệ `Hub.Close(activeOrders)`: hệ thống chỉ cho phép chuyển Hub sang `Closed` khi số đơn đang hoạt động bằng 0, và chặn ngay nếu hub vẫn còn đơn chưa hoàn tất. Mọi điều kiện này đều được ánh xạ thành test case từ `T-27` đến `T-33` trong bộ kiểm thử xUnit."

### `[05:30 – 07:30]` Giao diện Figma UC5 (`UC5-S1_Admin_Master_CRUD`) & Truy vết SSD
- **[Thao tác màn hình]:** Phóng to frame desktop `UC5-S1_Admin_Master_CRUD` (`1440x900`) trên Figma và Slide 14.
- **Lời thoại (Nghĩa):**
  > "Khác với giao diện di động dành cho khách hàng, bếp và shipper, màn hình quản trị của UC5 trên Figma (`UC5-S1_Admin_Master_CRUD`) được thiết kế ở khung desktop `1440x900` để thao tác bảng biểu nhanh và rõ ràng. Thanh điều hướng bên trái chuyển đổi qua lại giữa Hubs, Brands, Menu items, Hub assignment, Vouchers và Staff & customers; ở giữa là bảng dữ liệu hiển thị sức chứa `15` đơn, giờ hoạt động `08:00–22:00` và nhãn trạng thái `Open/Busy/Closed`; còn bên phải là khung `Edit hub` để tạo mới hoặc cập nhật trực tiếp — bám sát 1:1 với các thao tác SSD `openList`, `submitRecord`, `deactivate` và `assignToHub`. Sau đây mời Khiêm trình bày UC4."

---

## Phần 3 — UC4: Deliver an Order & Tổng Kết Sprint (`07:30 – 11:15`)
**Người trình bày:** `524K0006` — Thân Vũ Gia Khiêm *(chỉ nói trên PDF/Slide/Figma — không thao tác app)*

### `[07:30 – 09:30]` Mô hình Phân tích & Thiết kế UC4 (`2.2.4` & `3.4`)
- **[Thao tác màn hình]:** Mở **2.2.4 Use Case 4** trong PDF (Activity Diagram, SSD: `viewReadyOrders`, `acceptOrder`, `releaseDelivery`, `confirmPickup`, `completeDelivery`, `reportFailure`, `handOverCash`, State Machine của Delivery và CashHandover) và **3.4.5 Final DCD**.
- **Lời thoại (Khiêm):**
  > "Cảm ơn Nghĩa. Em là Thân Vũ Gia Khiêm, Scrum Master của Sprint 3, xin trình bày **Use Case 4: Deliver an Order**.
  > Ngay khi nhân viên bếp hoàn tất chế biến và chuyển đơn sang `Ready` ở UC3, shipper thuộc hub đó sẽ nhận được đơn trong danh sách sẵn sàng giao. Để giải quyết triệt để tình trạng gọi shipper qua nhóm chat và sai sót tiền mặt cuối ngày, máy trạng thái UC4 quy định rõ vòng đời của hai thực thể: `Delivery` và `CashHandover`.
  > Khi shipper nhận đơn (`acceptOrder`), `Delivery` vào trạng thái `Assigned` (và có thể `Release` trả lại nếu chưa lấy hàng). Khi bấm xác nhận lấy món (`confirmPickup`), `Delivery` sang `PickedUp` đồng thời chuyển `Order` sang `Delivering`. Nếu giao thành công (`completeDelivery`), `Delivery` thành `Completed`, `Order` sang `Delivered`; còn nếu giao thất bại (`reportFailure` kèm lý do), `Delivery` và `Order` chuyển `Failed` và tự động hủy giao dịch thanh toán online. Riêng đơn COD, khi hoàn tất giao hàng hệ thống tự tạo bản ghi `CashHandover` ở trạng thái `Collected` để cuối ngày shipper chỉnh sửa nếu có sai lệch, hủy hoặc nộp quỹ `HandedOver` về hub — toàn bộ các hậu điều kiện PC1–PC6 này được kiểm chứng qua các test case `T-21` đến `T-26`."

### `[09:30 – 11:15]` Giao diện Figma UC4 (`UC4-S1`, `UC4-S2`) & Tổng kết Sprint 2–3
- **[Thao tác màn hình]:** Phóng to Figma `UC4-S1_Shipper_Ready_Delivery`, `UC4-S2_Shipper_Cash_Handover`, rồi chiếu Slide 26 (Retrospective & Release).
- **Lời thoại (Khiêm):**
  > "Trên Figma, luồng di động của shipper gồm hai màn hình chính: `UC4-S1_Shipper_Ready_Delivery` hiển thị các đơn `Ready` kèm khoảng cách Haversine, địa chỉ nhà/văn phòng hoặc tên khách sạn và số phòng của khách du lịch; còn `UC4-S2_Shipper_Cash_Handover` là sổ đối soát tiền mặt COD cho thấy tổng tiền đang giữ để bàn giao cuối ngày.
  > Nhìn lại Sprint 1, 2 và 3, nhóm đã hoàn thành 77/77 Story Points, đồng bộ toàn bộ Workbook, Marking Sheet tự đánh giá và tài liệu hướng dẫn triển khai. Sau đây, mời Tín trực tiếp chạy demo ứng dụng ASP.NET Core MVC và bộ kiểm thử tự động cho cả ba use case UC1, UC5 và UC4."

---

## Phần 4 — Demo Trực Tiếp Toàn Hệ Thống & 40/40 xUnit Tests (`11:15 – 15:00`)
**Người trình bày & trực tiếp thao tác màn hình:** `524K0033` — Huỳnh Trung Tín

### `[11:15 – 12:30]` Demo Live UC1 — Đặt món song ngữ & Checkout (`customer@saigonbite.demo`)
- **[Thao tác màn hình — Tín]:** Mở trình duyệt vào ứng dụng `SaigonBite.Web` (`http://localhost:5189`). Bấm chuyển đổi `EN | VN` trên thanh tiêu đề, đăng nhập `customer@saigonbite.demo` (`BiteDemo123!`), vào `/Menu`, chọn món, mở `/Orders/Checkout`, nhập voucher `SAIGON20`, chọn kênh thanh toán `MoMo` và đặt đơn để mở trang `/Orders/Details` (`Pending`).
- **Lời thoại (Tín):**
  > "Bây giờ em sẽ demo trực tiếp toàn bộ luồng hoạt động trên ứng dụng ASP.NET Core MVC. Đầu tiên là **UC1**: ngay trên giao diện trang chủ và thực đơn, nút `EN | VN` chuyển đổi ngôn ngữ tức thời qua cookie `SaigonBite.Lang`. Em đăng nhập với tài khoản `customer@saigonbite.demo`, chọn món tại Hub Bến Thành, sang trang Checkout thấy hệ thống tự tính khoảng cách Haversine và phí giao hàng, áp dụng voucher `SAIGON20`, chọn ví MoMo sandbox và bấm đặt hàng. Đơn hàng mới lập tức được lưu vào CSDL ở trạng thái `Pending` với đầy đủ biên nhận."

### `[12:30 – 13:20]` Demo Live UC5 — Quản trị Master Data (`admin`)
- **[Thao tác màn hình — Tín]:** Đăng xuất và đăng nhập nhanh tài khoản `admin` (`BiteDemo123!`), mở `/Admin`. Lướt qua các tab `Hubs`, `Brands`, `Menu`, `Assignments`, `Vouchers`, `Staff`, `Customers`; thử cập nhật một Voucher hoặc `HubMenuItem` và minh họa thông báo chặn đóng hub khi còn đơn hoạt động.
- **Lời thoại (Tín):**
  > "Tiếp theo là phần thực thi của **UC5** mà Nghĩa vừa trình bày: em đăng nhập bằng tài khoản `admin` vào trang `/Admin`. Tại đây đầy đủ 7 tab CRUD quản lý Hubs, Brands, MenuItems song ngữ, phân bổ món theo Hub, Vouchers và tài khoản đều kết nối trực tiếp với EF Core. Em có thể bật/tắt trạng thái món hoặc voucher ngay lập tức, và khi thử đóng một hub đang có đơn hoạt động, hệ thống từ chối để đảm bảo toàn vẹn dữ liệu."

### `[13:20 – 14:10]` Demo Live UC4 — Shipper Giao Hàng & Đối Soát COD (`shipper` + xem nhanh `manager`)
- **[Thao tác màn hình — Tín]:** Đăng nhập tài khoản `shipper` (`BiteDemo123!`), mở `/Staff/Deliveries`, nhận đơn `SB-20261212-0004` (`Ready`, thanh toán COD), bấm Confirm Pickup (`Delivering`), bấm Complete Delivery (`Delivered`), rồi sang `/Staff/Handover` bấm `HandOver` để nộp quỹ COD. Mở nhanh `/Reports` (hoặc nhắc tích hợp UC6).
- **Lời thoại (Tín):**
  > "Và đây là luồng **UC4** mà Khiêm vừa giới thiệu: khi đăng nhập với vai trò `shipper` tại `/Staff/Deliveries`, đơn COD `SB-20261212-0004` đang ở trạng thái `Ready`. Em bấm nhận giao, xác nhận đã lấy hàng để đưa đơn sang `Delivering`, rồi hoàn tất giao hàng — lúc này thanh toán COD tự động chuyển `Collected` và sinh dòng đối soát ở tab `/Staff/Handover` để bấm nộp quỹ `HandedOver` cuối ngày."

### `[14:10 – 15:00]` Chạy trực tiếp 40/40 xUnit Tests & Kết thúc
- **[Thao tác màn hình — Tín]:** Mở terminal tại `c:\Users\HOME\Downloads\RAD`, chạy `dotnet test src/SaigonBite.sln --logger "console;verbosity=normal"` hiển thị **40 / 40 Passed (0.94s)**, sau đó mở trang GitHub `https://github.com/killkillton/RAD_Final` chỉ 2 thẻ `v1.0-part3` và `v1.1-final`.
- **Lời thoại (Tín):**
  > "Cuối cùng, em chạy trực tiếp lệnh `dotnet test` trên solution `SaigonBite.sln`: toàn bộ **40/40 test case hậu điều kiện (`T-01` đến `T-40`)** — bao gồm cả test kiểm tra từng use case lẫn hai test tích hợp xuyên suốt `T-39` và `T-40` — đều vượt qua 100% trong chưa đầy 1 giây.
  > Toàn bộ mã nguồn, script SQL, file nguồn sơ đồ UML, link Figma công khai, báo cáo PDF có bookmark, Team Workbook, Marking Sheet và các release `v1.0-part3`, `v1.1-final` đã sẵn sàng trên GitHub của nhóm. Nhóm F1 xin cảm ơn thầy và các bạn đã lắng nghe!"
