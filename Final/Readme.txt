================================================================================
SaigonBite Online Food Delivery Hub (OFDH) Platform - Submission README
Team F1 | RAD Sem01_2627 | Ton Duc Thang University (TDTU)
================================================================================

1. TEAM MEMBERS & USE CASE OWNERSHIP
--------------------------------------------------------------------------------
- 524K0033  Huynh Trung Tin    | UC1 (Place an Order), UC3 (Kitchen Fulfilment) [Sprint 1 SM]
- 524K0032  Tran Minh Nghia    | UC2 (Track/Cancel/Rate/Complaint/Refund), UC5 (Admin CRUD) [Sprint 2 SM]
- 524K0006  Than Vu Gia Khiem  | UC4 (Deliver an Order), UC6 (Management Reports) [Sprint 3 SM]

2. PROJECT LINKS
--------------------------------------------------------------------------------
- GitHub Repository:  https://github.com/killkillton/RAD_Final
- Tagged Releases:    v1.0-part3  (https://github.com/killkillton/RAD_Final/releases/tag/v1.0-part3)
                      v1.1-final  (https://github.com/killkillton/RAD_Final/releases/tag/v1.1-final)
- Figma UI Design:    https://www.figma.com/design/5OCBYp8DyPmYTNmaNwXfqQ/RAD_Final?node-id=0-1&t=QEz5HSzFoqUAMuNS-1
- 15-Min Demo Video:  [INSERT 15-MINUTE DEMO VIDEO LINK HERE - YouTube Unlisted / Google Drive]

3. REPOSITORY FOLDER LAYOUT
--------------------------------------------------------------------------------
- Part 1/   TeamF1_Proposal_for_SaigonBite.pdf, TeamF1_Proposal_for_SaigonBite.pptx
- Part 2/   TeamF1_BRS_SRS_for_SaigonBite.docx/.pdf (Sections I-III), TeamF1_Presentation_for_SaigonBite.pptx
- Part 3/   TeamF1_BRS_SRS_for_SaigonBite.docx/.pdf (Complete I-V), TeamF1_Presentation_for_SaigonBite.pptx (16 slides),
            modelling_sources/ (.dot, .mmd, .png), screenshots/, Readme.txt
- Final/    TeamF1_BRS_SRS_for_SaigonBite.docx/.pdf (Complete I-V + Exec Summary/Conclusions/Appendices),
            TeamF1_Presentation_for_SaigonBite.pptx (26 slides merged Part 1+2+3),
            TeamF1_Demo_Video_Script_and_Transcript.docx, Readme.txt
- src/      SaigonBite.sln (SaigonBite.Web ASP.NET Core MVC .NET 8 + SaigonBite.Tests xUnit T-01..T-40),
            sql/ (create_db_and_tables.sql + seed_data.sql for 16 persistent tables)
- Root:     TeamF1_RAD_Team_Workbook.xlsx, TeamF1_MarkingSheet.xlsx

4. QUICK START (BUILD, TEST & RUN LOCALLY)
--------------------------------------------------------------------------------
Prerequisites: .NET 8 SDK (or .NET 10+ with DOTNET_ROLL_FORWARD=Major).
SQLite is enabled by default (auto-seeded on startup); SQL Server LocalDB scripts are in src/sql/.

  a) Run all 40 post-condition xUnit tests:
     dotnet test src/SaigonBite.sln --logger "console;verbosity=normal"
     (Expected: Total: 40, Passed: 40, Failed: 0)

  b) Launch the ASP.NET Core MVC web application:
     dotnet run --project src/SaigonBite.Web/SaigonBite.Web.csproj

  c) Optional SQL Server setup:
     Run src/sql/create_db_and_tables.sql then src/sql/seed_data.sql in SSMS/sqlcmd,
     and set Database:Provider = "SqlServer" in src/SaigonBite.Web/appsettings.json.

5. SEEDED DEMO ACCOUNTS (Password for all: BiteDemo123!)
--------------------------------------------------------------------------------
- Customer (Local):    customer@saigonbite.demo
- Kitchen Staff (D1):  kitchen
- Shipper (D1):        shipper
- Office Staff:        office
- Admin:               admin
- Manager:             manager
