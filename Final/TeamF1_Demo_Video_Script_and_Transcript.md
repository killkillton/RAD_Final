# SaigonBite OFDH Platform — 15-Minute Final Video Script & Transcript
**Team F1 | RAD Sem01_2627**
- **524K0033 — Huỳnh Trung Tín** (`UC1: Place an Order`) — ~5 min (`00:00–05:00`)
- **524K0032 — Trần Minh Nghĩa** (`UC5: Admin Master CRUD`) — ~5 min (`05:00–09:30` + Integration)
- **524K0006 — Thân Vũ Gia Khiêm** (`UC4: Deliver an Order`) — ~5 min (`09:30–15:00`)

**Links Referenced On-Screen:**
- GitHub Repository: `https://github.com/killkillton/RAD_Final` (`v1.0-part3` / `v1.1-final`)
- Figma UI Prototype: `https://www.figma.com/design/5OCBYp8DyPmYTNmaNwXfqQ/RAD_Final?node-id=0-1&t=QEz5HSzFoqUAMuNS-1`

---

## Segment 1 — Team Intro & UC1: Place an Order (`00:00 – 05:00`)
**Speaker:** `524K0033` — Huỳnh Trung Tín

### `[00:00 – 01:15]` Opening, Problem & Architecture Overview
- **[Screen Cue]:** Show Slide 1 (`TeamF1_Presentation_for_SaigonBite.pptx`), then Slide 13 (`subsystem_dcd.png` & `erd_16_tables.png`).
- **Transcript:**
  > "Hello Mr. Trung and everyone. We are Team F1 presenting our final submission for the SaigonBite Online Food Delivery Hub platform. SaigonBite operates delivery-only cloud kitchens across Ho Chi Minh City, where each hub cooks for multiple virtual brands. Previously, manual phone and Zalo orders caused peak-hour kitchen overload, inconsistent delivery quotes, poor support for foreign tourists, and end-of-day cash errors.
  > Together, our three members implemented all six core use cases in a 4-layer ASP.NET Core MVC (.NET 8) application backed by 16 persistent tables in EF Core and SQL Server DDL scripts (`src/sql/`), a 13-screen bilingual Figma prototype, and 40 automated xUnit post-condition tests. Today each member will walk through one flagship use case from analysis and design through Figma UI, test cases, and the live running app."

### `[01:15 – 02:30]` UC1 Analysis & Design Models (`2.2.1` & `3.1`)
- **[Screen Cue]:** Open `TeamF1_BRS_SRS_for_SaigonBite.pdf` via PDF bookmarks at **2.2.1 Use Case 1**, showing the Activity Diagram, SSD (`login`, `browseHubs`, `selectHub`, `addItem`, `checkout`, `chooseHub`, `applyVoucher`, `placeOrder`), Order/Payment State Machines (`Draft -> Pending`, `Initiated -> Paid/CodPending/Failed`), and **3.1.5 Final DCD**.
- **Transcript:**
  > "For **Use Case 1: Place an Order**, I first defined the pre-conditions—registered Local or Foreign Tourist account only, no guest checkout—and eight post-conditions PC1 through PC8 linked directly to our Order and Payment state machines. At checkout, `PricingService` computes Haversine distance up to 10 km (`15,000 VND` for `<= 3 km`, plus `5,000 VND` per started km) with a `50,000 VND` minimum subtotal. `HubLoadBalancer` checks the `15` active-order busy cutoff (`Confirmed` and `Preparing`) and proposes quieter open hubs within 10 km with a 15% quiet-hub discount applied before at most one voucher. Payment goes through our Strategy pattern (`IPaymentStrategy`) supporting MoMo, VNPay, Card, PayPal, and COD."

### `[02:30 – 03:30]` UC1 Figma UI & SSD Traceability (`UC1-S1`..`UC1-S4`)
- **[Screen Cue]:** Open the public Figma file `RAD_Final` and zoom to Row 1 frames `UC1-S1_Login_Register`, `UC1-S2_Browse_Hub_Menu`, `UC1-S3_Cart_Checkout`, `UC1-S4_Order_Receipt`.
- **Transcript:**
  > "Here in our Figma file `RAD_Final`, every operation in the UC1 SSD maps directly to a mobile viewport frame (`390x844`): `UC1-S1` separates Local Customer mobile login from Foreign Tourist passport and hotel room registration; `UC1-S2` shows the hub selector, live capacity meter, brand filters, and EN/VN toggle; `UC1-S3` surfaces the busy-hub 15% switch banner, voucher box (`SAIGON20`), itemized breakdown, and the five `IPaymentStrategy` channels; and `UC1-S4` displays the `Pending` order receipt."

### `[03:30 – 05:00]` UC1 Live App Demo & Post-Condition Tests (`T-01`..`T-08`)
- **[Screen Cue]:** Switch to the running ASP.NET Core MVC app (`http://localhost:5189`). Toggle `EN | VN`, sign in as `customer@saigonbite.demo` (`BiteDemo123!`), browse `/Menu`, switch hubs, open `/Orders/Checkout`, apply `SAIGON20`, select `MoMo`, submit order, and show `/Orders/Details` receipt. Briefly show `T-01`..`T-08` in `PostConditionTests.cs`.
- **Transcript:**
  > "Now looking at our live ASP.NET Core MVC app: I can switch seamlessly between English and Vietnamese with the header toggle, sign in with our seeded local customer account, add items from Saigon Phở House at Hub Bến Thành, apply voucher `SAIGON20`, choose MoMo sandbox payment, and submit. The order transitions cleanly from `Draft` to `Pending`, matching post-conditions PC1–PC4 verified in automated xUnit tests `T-01` through `T-08`. Now I will hand over to Nghĩa for UC5."

---

## Segment 2 — UC5: Admin Master CRUD & 16-Table DB (`05:00 – 09:30`)
**Speaker:** `524K0032` — Trần Minh Nghĩa

### `[05:00 – 06:20]` UC5 Analysis, 16-Table Domain Model & Design (`2.1.7`, `2.2.5`, `3.5`, `4.3.1`)
- **[Screen Cue]:** Jump via PDF bookmarks to **2.1.7 Domain Class Model**, **2.2.5 Use Case 5**, **3.5.5 Final DCD**, and **4.3.1 Figure 111 (16-Table ERD)** + `src/sql/create_db_and_tables.sql`.
- **Transcript:**
  > "Thank you, Tín. I am Trần Minh Nghĩa, Sprint 2 Scrum Master, presenting **Use Case 5: Manage Hubs, Brands, Menu Items, Vouchers, and Accounts**. In Section 2.1.7 and Section 4.3.1, our 16 persistent domain classes map 1:1 to 16 SQL tables—using Table-Per-Hierarchy (`Customers` with `Local` and `Tourist` discriminator), whole-part compositions (`Addresses`, `OrderLines`), and the `HubMenuItems` association table linking hubs and menu items with `Available` or `SoldOut` status.
  > In UC5's state machines and pre/post-conditions (PC1–PC7), an Admin can create and configure hubs (`08:00–22:00`, threshold `15`), manage bilingual brands and menu items, assign items to hubs, expire vouchers, and deactivate accounts. Crucially, closing a hub is guarded: `Hub.Close(activeOrders)` throws an error if any active orders exist."

### `[06:20 – 07:20]` UC5 Figma UI (`UC5-S1_Admin_Master_CRUD`)
- **[Screen Cue]:** Zoom to Figma desktop frame `UC5-S1_Admin_Master_CRUD` (`1440x900`).
- **Transcript:**
  > "In Figma frame `UC5-S1_Admin_Master_CRUD`, Admin workflows use a 1440x900 desktop workspace with left navigation across Hubs, Brands, Menu items, Hub assignment, Vouchers, and Staff & customers, plus an inline Edit Hub panel showing capacity threshold and operating hours—tracing directly to UC5's `openList`, `submitRecord`, `deactivate`, and `assignToHub` SSD operations."

### `[07:20 – 09:30]` UC5 Live App Demo & Post-Condition Tests (`T-27`..`T-33`)
- **[Screen Cue]:** Log in as `admin` (`BiteDemo123!`) on `/Admin`. Walk through tabs (`hubs`, `brands`, `menu`, `assignments`, `vouchers`, `staff`, `customers`), create/edit a voucher or toggle a HubMenuItem assignment, demonstrate the close-hub guard on an active hub, and highlight `T-27`..`T-33`.
- **Transcript:**
  > "In the live app under `/Admin`, I sign in with the seeded Admin role. Here are all seven master-data tabs: we can create or edit a Hub, update bilingual EN/VN names on Brands and Menu Items, assign items to hubs via `HubMenuItems`, manage `Vouchers`, and deactivate staff or customer accounts. Notice that attempting to close Hub D1 while it has active orders is blocked by our domain rule, whereas an idle hub transitions cleanly to `Closed` and can be reopened—verified by xUnit tests `T-27` through `T-33`. Over to Khiêm for UC4."

---

## Segment 3 — UC4: Deliver an Order, Tests & Closing (`09:30 – 15:00`)
**Speaker:** `524K0006` — Thân Vũ Gia Khiêm

### `[09:30 – 10:45]` UC4 Analysis & Design Models (`2.2.4` & `3.4`)
- **[Screen Cue]:** Jump via PDF bookmarks to **2.2.4 Use Case 4** (Activity Diagram, SSD: `viewReadyOrders`, `acceptOrder`, `releaseDelivery`, `confirmPickup`, `completeDelivery`, `reportFailure`, `handOverCash`, Delivery & CashHandover State Machines) and **3.4.5 Final DCD**.
- **Transcript:**
  > "Thank you, Nghĩa. I am Thân Vũ Gia Khiêm, Sprint 3 Scrum Master, presenting **Use Case 4: Deliver an Order**. Once Kitchen Staff mark a confirmed order `Ready` in UC3, shippers assigned to that hub see it in their queue. My UC4 state machines enforce the exact handoff: a `Delivery` starts `Assigned` on `acceptOrder` (and can be `Released` before pickup), moves to `PickedUp` on `confirmPickup`—which transitions the `Order` to `Delivering`—and finishes as either `Completed` (`Order -> Delivered`) or `Failed` (`Order -> Failed`, voiding online payment). For COD orders, completion creates a `CashHandover` entry in `Collected` state, which the shipper can correct, void, or reconcile to `HandedOver` at the end of the day."

### `[10:45 – 11:35]` UC4 Figma UI (`UC4-S1`, `UC4-S2`)
- **[Screen Cue]:** Zoom to Figma Row 2 frames `UC4-S1_Shipper_Ready_Delivery` and `UC4-S2_Shipper_Cash_Handover`.
- **Transcript:**
  > "In Figma, `UC4-S1` presents `Ready` orders with Haversine distance, customer address or hotel room number, and one-tap Accept, Pickup, Complete, and Fail actions; `UC4-S2` presents the Rider COD Cash Handover ledger totaling collected cash ready for hub reconciliation."

### `[11:35 – 13:05]` UC4 Live App Demo + Quick Look at UC6 Reports
- **[Screen Cue]:** Sign in as `shipper` (`BiteDemo123!`), open `/Staff/Deliveries`, accept the seeded `Ready` COD order (`SB-20261212-0004`), confirm pickup, complete delivery, and open `/Staff/Handover` to show the `Collected` COD entry and click `HandOver`. Briefly sign in as `manager` to show `/Reports` and CSV/HTML export.
- **Transcript:**
  > "In the live app, signing in as `shipper` takes me to `/Staff/Deliveries`. Here is our seeded `Ready` COD order `SB-20261212-0004`. I accept the delivery, confirm pickup—moving the order to `Delivering`—and mark it delivered, which automatically records the COD payment as `Collected` and creates a `CashHandover` entry. Opening the Cash Handover tab, I verify the amount and submit `Hand Over to Hub`. And just to show full cross-UC integration, signing in as `manager` on `/Reports` immediately reflects the newly delivered revenue and delivery SLA metrics, ready for CSV or HTML export."

### `[13:05 – 15:00]` Full `dotnet test` Run (40/40), GitHub Release & Closing
- **[Screen Cue]:** Open terminal in `c:\Users\HOME\Downloads\RAD`, run `dotnet test src/SaigonBite.sln --logger "console;verbosity=normal"` showing **40 / 40 Passed (0.94s)**, show `https://github.com/killkillton/RAD_Final` (`v1.0-part3` and `v1.1-final`), and display Slide 16.
- **Transcript:**
  > "Finally, running our full xUnit test suite from the command line executes all 40 post-condition and end-to-end integration tests (`T-01` through `T-40`), including `T-21` to `T-26` for UC4 and `T-39`/`T-40` across all six use cases—passing 40 out of 40 in under one second with zero failures.
  > All code, SQL scripts, editable UML sources, Figma links, the bookmarked BRS/SRS report, Workbook, Marking Sheet, and tagged releases `v1.0-part3` and `v1.1-final` are published in our GitHub repository. Thank you for watching!"
