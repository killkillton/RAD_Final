# Nền Tảng SaigonBite OFDH — Kịch Bản & Lời Thoại Video Demo 15 Phút
**Nhóm F1 | Môn RAD Sem01_2627**
**Trình chiếu chính:** `Final/TeamF1_Presentation_for_SaigonBite.pptx` (26 slides gộp đầy đủ Part 1 + Part 2 + Part 3)
- **524K0033 — Huỳnh Trung Tín**: Giới thiệu + `UC1` trên Slide & **toàn bộ phần chạy demo ứng dụng MVC trực tiếp + `dotnet test`** (~6,5 phút)
- **524K0032 — Trần Minh Nghĩa**: `UC5: Admin Master CRUD` — **chỉ thuyết trình trên Slide (Slides 6, 15, 19, 23, 24)**, không cần thao tác app (~4 phút)
- **524K0006 — Thân Vũ Gia Khiêm**: `UC4: Deliver an Order` & Tổng kết — **chỉ thuyết trình trên Slide (Slides 12, 20, 24, 26)**, không cần thao tác app (~4,5 phút)

**Các liên kết hiển thị trên Slide & Video:**
- GitHub Repository: `https://github.com/killkillton/RAD_Final` (`v1.0-part3` / `v1.1-final`)
- Figma UI Prototype: `https://www.figma.com/design/5OCBYp8DyPmYTNmaNwXfqQ/RAD_Final?node-id=0-1&t=QEz5HSzFoqUAMuNS-1`

---

## Phần 1 — Tổng Quan Dự Án & UC1: Place an Order (`00:00 – 03:30`)
**Người trình bày:** `524K0033` — Huỳnh Trung Tín *(trình chiếu Slides 1, 3, 5, 16, 23, 24)*

### `[00:00 – 01:15]` Giới thiệu Nhóm, Bài toán SaigonBite & Luồng Nghiệp Vụ (`Slides 1, 3, 5`)
- **[Slide 1 → Slide 3 → Slide 5]:** Mở `Final/TeamF1_Presentation_for_SaigonBite.pptx` từ **Slide 1** (trang bìa 3 thành viên), chuyển sang **Slide 3** (5 điểm nghẽn thực tế & giá trị OFDH) và **Slide 5** (5 giai đoạn khép kín End-to-End).
- **Lời thoại (Tín):**
  > "Xin chào thầy Trung và các bạn. Chúng em là Nhóm F1 — gồm em là Huỳnh Trung Tín (`524K0033`), Trần Minh Nghĩa (`524K0032`) và Thân Vũ Gia Khiêm (`524K0006`). Hôm nay nhóm xin trình bày sản phẩm cuối kỳ cho nền tảng **SaigonBite Online Food Delivery Hub (OFDH)** thông qua bộ slide tổng hợp từ Part 1 đến Part 3 và phần demo chạy ứng dụng thực tế.
  > Như trên **Slide 3**, SaigonBite vận hành các bếp trung tâm tại TP. Hồ Chí Minh nấu cho nhiều thương hiệu ảo, nhưng quy trình thủ công gây ra 5 điểm nghẽn lớn: quá tải cục bộ giữa các hub giờ cao điểm, hết món không kịp báo khách, khách du lịch nước ngoài thiếu số `+84` khó đặt hàng, đối soát tiền mặt COD sai lệch cuối ngày và thiếu báo cáo quản trị.
  > **Slide 5** thể hiện luồng nghiệp vụ khép kín gồm 5 giai đoạn từ lúc khách đặt món, thanh toán, bếp chế biến, shipper giao hàng thu COD đến khiếu nại hoàn tiền và báo cáo quản trị. Nhóm đã hiện thực hóa toàn bộ trên kiến trúc ASP.NET Core MVC 4 tầng, 16 bảng CSDL, 13 màn hình Figma song ngữ và 40 test case tự động."

### `[01:15 – 02:45]` Phân tích, Thiết kế & Kiến trúc cho UC1 (`Slides 16, 23`)
- **[Slide 16 → Slide 23]:** Chuyển tới **Slide 16** (`UC1: Place an Order — Analysis & Design`), sau đó sang **Slide 23** (`4-Layer ASP.NET Core MVC Architecture`).
- **Lời thoại (Tín):**
  > "Đi vào use case đại diện đầu tiên của em là **UC1: Place an Order** trên **Slide 16**. Em xây dựng đặc tả đầy đủ với tiền điều kiện bắt buộc đăng ký Local (`+84`) hoặc Foreign Tourist (Passport + phòng khách sạn, không có guest checkout) và 8 hậu điều kiện PC1–PC8 gắn trực tiếp với máy trạng thái của `Order` (`Draft -> Pending`) và `Payment` (`Initiated -> Paid / CodPending / Failed`).
  > Các quy tắc cốt lõi được tách gọn vào tầng Domain và Service như trên **Slide 23**: `PricingService` tính khoảng cách Haversine tối đa 10 km (`15.000 VND` cho `<= 3 km`, cộng `5.000 VND` mỗi km tiếp theo) với đơn tối thiểu `50.000 VND`; `HubLoadBalancer` kiểm tra ngưỡng `15` đơn đang xử lý (`Confirmed` và `Preparing`) để gợi ý hub rảnh hơn kèm ưu đãi giảm 15% trước khi áp dụng tối đa 1 voucher; và `IPaymentStrategy` hỗ trợ 5 kênh sandbox gồm MoMo, VNPay, Card, PayPal và COD."

### `[02:45 – 03:30]` Giao diện Figma UC1 trên Slide (`Slide 24`)
- **[Slide 24]:** Chuyển tới **Slide 24** (`Bilingual EN/VN Figma Design Kit`), chỉ trực tiếp vào hàng trên cùng của ảnh tổng quan Figma (`UC1-S1` đến `UC1-S4`). *(Tùy chọn: mở nhanh link Figma công khai để zoom gần 1 giây nếu muốn.)*
- **Lời thoại (Tín):**
  > "Trên **Slide 24** là toàn bộ bộ màn hình Figma `RAD_Final` của nhóm, trong đó hàng trên cùng gồm 4 màn hình di động `390x844` ánh xạ 1:1 từ SSD của UC1: `UC1-S1` phân tách đăng ký Local và Tourist; `UC1-S2` cho chọn hub kèm nút chuyển ngôn ngữ `EN | VN`; `UC1-S3` hiển thị cảnh báo hub bận kèm ưu đãi -15%, nhập mã `SAIGON20` và 5 kênh thanh toán; và `UC1-S4` hiển thị biên nhận `Pending`. Tiếp theo, mời Nghĩa trình bày UC5 trên slide."

---

## Phần 2 — UC5: Admin Master CRUD & Thiết Kế 16 Bảng (`03:30 – 07:30`)
**Người trình bày:** `524K0032` — Trần Minh Nghĩa *(chỉ thuyết trình trên Slides 6, 15, 19, 23, 24 — không thao tác app)*

### `[03:30 – 05:30]` Tác nhân, Domain Model 16 Bảng & UC5 Analysis/Design (`Slides 6, 15, 19`)
- **[Slide 6 → Slide 15 → Slide 19]:** Trình chiếu **Slide 6** (6 tác nhân & phân công UC), **Slide 15** (Domain Model & ma trận CRUD 0 lỗ hổng) và **Slide 19** (`UC5: Manage Hubs, Brands, Items, Vouchers & Accounts`).
- **Lời thoại (Nghĩa):**
  > "Cảm ơn Tín. Em là Trần Minh Nghĩa, Scrum Master của Sprint 2, xin trình bày **Use Case 5: Manage Hubs, Brands, Menu Items, Vouchers and Accounts**.
  > Như trên **Slide 6** và **Slide 15**, UC5 thuộc nhóm quản trị CRUD đầy đủ dành cho tác nhân Admin, đảm bảo mọi lớp dữ liệu bền vững trong mô hình miền đều có đầy đủ Create–Read–Update–Delete/Archive và đạt 0 lỗ hổng trên toàn bộ 16 thực thể.
  > Trên **Slide 19**, em trình bày chi tiết phân tích và thiết kế 4 tầng cho UC5: từ SSD (`openList`, `submitRecord`, `deactivate`, `assignToHub`), máy trạng thái của `Hub` và `Voucher` cho đến các Controller và Repository tương ứng. Điểm nghiệp vụ quan trọng nhất được khóa chặt ở tầng Domain là quy tắc `Hub.Close(activeOrders)`: hệ thống chỉ cho phép đóng một hub sang `Closed` khi số đơn đang xử lý bằng 0 và từ chối ngay nếu còn đơn hoạt động — các điều kiện này được kiểm chứng bằng 7 test case từ `T-27` đến `T-33`."

### `[05:30 – 07:30]` Ánh Xạ CSDL 16 Bảng & Giao diện Desktop UC5 (`Slides 23, 24`)
- **[Slide 23 → Slide 24]:** Chuyển tới **Slide 23** (nửa bên phải: `erd_16_tables.png`), sau đó sang **Slide 24** (chỉ vào frame desktop giữa ở hàng dưới: `UC5-S1_Admin_Master_CRUD`).
- **Lời thoại (Nghĩa):**
  > "Nhìn sang sơ đồ ERD 16 bảng bên phải **Slide 23**, toàn bộ 16 lớp miền ánh xạ 1:1 xuống SQL Server và EF Core Code-First (`src/sql/create_db_and_tables.sql`): bảng `Customers` dùng mô hình kế thừa Table-Per-Hierarchy phân biệt `Local` và `Tourist`; `Addresses` và `OrderLines` gắn quan hệ thành phần; còn bảng kết hợp `HubMenuItems` quản lý tình trạng `Available` hoặc `SoldOut` của từng món tại từng hub.
  > Trên **Slide 24**, giao diện quản trị `UC5-S1_Admin_Master_CRUD` được thiết kế theo khung desktop `1440x900` với menu 7 phân hệ bên trái, bảng hiển thị ngưỡng tải `15` đơn và giờ mở cửa `08:00–22:00` ở giữa, cùng bảng `Edit hub` bên phải giúp Admin thao tác trực quan theo đúng SSD. Tiếp theo, mời Khiêm trình bày UC4 và tổng kết Sprint."

---

## Phần 3 — UC4: Deliver an Order & Tổng Kết Sprint (`07:30 – 11:15`)
**Người trình bày:** `524K0006` — Thân Vũ Gia Khiêm *(chỉ thuyết trình trên Slides 12, 20, 24, 26 — không thao tác app)*

### `[07:30 – 09:45]` Backlog, Burndown & UC4 Analysis/Design (`Slides 12, 20`)
- **[Slide 12 → Slide 20]:** Trình chiếu **Slide 12** (Sprint Backlog & Burndown), sau đó chuyển sang **Slide 20** (`UC4: Deliver an Order & COD Reconciliation`).
- **Lời thoại (Khiêm):**
  > "Cảm ơn Nghĩa. Em là Thân Vũ Gia Khiêm, Scrum Master của Sprint 3, xin trình bày **Use Case 4: Deliver an Order**.
  > Trên **Slide 12**, toàn bộ tiến độ Sprint đã được bám sát qua Backlog và biểu đồ Burndown, và ở giai đoạn thực thi UC4 kết nối trực tiếp đầu ra `Ready` của bếp (UC3) tới khâu giao hàng cuối cùng.
  > Như thể hiện trên **Slide 20**, thiết kế của UC4 tập trung vào hai thực thể trung tâm là `Delivery` và `CashHandover` để thay thế hoàn toàn việc điều phối qua nhóm chat và ghi sổ tay. Khi shipper nhận đơn (`acceptOrder`), `Delivery` vào trạng thái `Assigned` (hoặc `Released` nếu nhả đơn trước khi lấy). Khi xác nhận lấy hàng (`confirmPickup`), `Delivery` sang `PickedUp` đồng thời đưa `Order` sang `Delivering`. Nếu giao thành công (`completeDelivery`), `Delivery` thành `Completed` và `Order` sang `Delivered`; nếu thất bại kèm lý do (`reportFailure`), hệ thống chuyển `Failed` và hủy thanh toán online. Với đơn COD, khi giao xong hệ thống tự sinh bản ghi `CashHandover` ở trạng thái `Collected` để cuối ngày shipper chỉnh sửa nếu cần, hủy hoặc nộp quỹ `HandedOver` về hub — tất cả hậu điều kiện PC1–PC6 đều đạt qua test `T-21` đến `T-26`."

### `[09:45 – 11:15]` Giao diện Figma UC4 & Tổng kết Sprint 2–3 (`Slides 24, 26`)
- **[Slide 24 → Slide 26]:** Quay lại **Slide 24** (chỉ 2 frame hàng giữa bên phải: `UC4-S1` và `UC4-S2`), sau đó sang **Slide 26** (`40/40 xUnit Tests, Deployment & Sprint 2–3 Retrospective`).
- **Lời thoại (Khiêm):**
  > "Trên **Slide 24**, luồng di động của shipper gồm `UC4-S1_Shipper_Ready_Delivery` hiển thị các đơn `Ready`, khoảng cách Haversine và địa chỉ hoặc số phòng khách sạn; cùng `UC4-S2_Shipper_Cash_Handover` tổng hợp số tiền COD shipper đang giữ để đối soát.
  > Nhìn sang **Slide 26**, kết thúc cả 3 Sprint nhóm hoàn thành 77/77 Story Points, hoàn thiện báo cáo BRS/SRS có bookmark PDF, Team Workbook, Marking Sheet tự đánh giá và đạt **40/40 test case xUnit**. Sau đây mời Tín chuyển sang **Slide 25** và chạy demo trực tiếp ứng dụng cùng bộ kiểm thử cho cả 3 use case."

---

## Phần 4 — Demo Trực Tiếp Ứng Dụng MVC & 40/40 xUnit Tests (`11:15 – 15:00`)
**Người trình bày & trực tiếp thao tác màn hình:** `524K0033` — Huỳnh Trung Tín

### `[11:15 – 12:30]` Slide 25 & Demo Live UC1 — Đặt món song ngữ (`customer@saigonbite.demo`)
- **[Slide 25 → Live App (`http://localhost:5189`)]:** Chiếu nhanh **Slide 25** (ảnh chụp giao diện MVC EN/VN & các quy tắc đã cài đặt), rồi chuyển sang trình duyệt đang chạy `SaigonBite.Web`. Bấm chuyển đổi `EN | VN`, đăng nhập `customer@saigonbite.demo` (`BiteDemo123!`), vào `/Menu`, chọn món, mở `/Orders/Checkout`, nhập `SAIGON20`, chọn `MoMo` và đặt đơn để mở trang biên nhận `/Orders/Details` (`Pending`).
- **Lời thoại (Tín):**
  > "Như tóm tắt trên **Slide 25**, bây giờ em chạy demo trực tiếp trên ứng dụng ASP.NET Core MVC. Đầu tiên với **UC1**: ngay trên trang chủ và `/Menu`, nút `EN | VN` chuyển đổi ngôn ngữ tức thời qua cookie `SaigonBite.Lang`. Em đăng nhập tài khoản `customer@saigonbite.demo`, chọn món tại Hub Bến Thành, sang `/Orders/Checkout` hệ thống tự tính khoảng cách Haversine và phí ship, áp dụng mã `SAIGON20`, chọn MoMo sandbox và bấm đặt đơn. Hóa đơn mới xuất hiện ngay ở trạng thái `Pending`."

### `[12:30 – 13:20]` Demo Live UC5 — Quản trị 7 phân hệ Admin (`/Admin`)
- **[Live App]:** Đăng xuất và đăng nhập tài khoản `admin` (`BiteDemo123!`) tại `/Admin`. Lướt qua các tab `Hubs`, `Brands`, `Menu`, `Assignments`, `Vouchers`, `Staff`, `Customers`, thao tác sửa nhanh một Voucher hoặc `HubMenuItem`, và thử đóng hub đang có đơn để thấy thông báo chặn.
- **Lời thoại (Tín):**
  > "Tiếp theo là phần thực thi **UC5** của Nghĩa: em đăng nhập quyền `admin` vào `/Admin`. Toàn bộ 7 bảng quản trị từ Hubs, Brands, MenuItems song ngữ, phân bổ HubMenuItems, Vouchers đến tài khoản đều cập nhật trực tiếp xuống EF Core, và hệ thống chặn đúng quy tắc khi thử đóng hub còn đơn đang hoạt động."

### `[13:20 – 14:10]` Demo Live UC4 — Shipper Giao Hàng & Đối Soát COD (`/Staff/Deliveries`)
- **[Live App]:** Đăng nhập tài khoản `shipper` (`BiteDemo123!`), mở `/Staff/Deliveries`, nhận đơn `SB-20261212-0004` (`Ready`, COD), bấm Confirm Pickup (`Delivering`), bấm Complete Delivery (`Delivered`), rồi sang `/Staff/Handover` bấm `HandOver` để nộp quỹ COD.
- **Lời thoại (Tín):**
  > "Kế tiếp là luồng **UC4** của Khiêm: với tài khoản `shipper` tại `/Staff/Deliveries`, em nhận đơn COD `SB-20261212-0004` đang `Ready`, bấm Confirm Pickup để chuyển sang `Delivering`, rồi hoàn tất giao hàng. Thanh toán COD lập tức chuyển `Collected` và xuất hiện ở mục `/Staff/Handover` để bấm `HandOver` nộp quỹ cuối ngày."

### `[14:10 – 15:00]` Chạy `dotnet test` (40/40 Passed) & Kết thúc trên Slide 26
- **[Terminal → Slide 26]:** Mở terminal tại `c:\Users\HOME\Downloads\RAD`, chạy `dotnet test src/SaigonBite.sln --logger "console;verbosity=normal"` hiển thị **40 / 40 Passed (0.94s)**, sau đó quay lại **Slide 26** chỉ rõ link GitHub (`v1.0-part3` và `v1.1-final`).
- **Lời thoại (Tín):**
  > "Cuối cùng, em chạy `dotnet test` trên `src/SaigonBite.sln`: toàn bộ **40/40 test case hậu điều kiện (`T-01` đến `T-40`)** đều vượt qua 100% trong chưa đầy 1 giây.
  > Quay lại **Slide 26**, toàn bộ mã nguồn, script SQL, file nguồn sơ đồ UML, link Figma công khai, báo cáo BRS/SRS hoàn chỉnh có bookmark PDF, Workbook, Marking Sheet và các bản release `v1.0-part3`, `v1.1-final` đã sẵn sàng trên GitHub của nhóm. Nhóm F1 xin chân thành cảm ơn thầy và các bạn đã theo dõi!"
