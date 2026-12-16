Vikram Tea - Online Assessment (demo)

RUN
1. SQL Server Express must be running (SSMS server name: VTPPLLAP50). Connection string: appsettings.json -> ConnectionStrings:Default
2. dotnet run   (database "VikramAssessment" and demo data are created automatically on first run)
3. Open the URL shown in the console, e.g. https://localhost:5001  -> /Login
   Admin: admin@company.com / Admin@123 (change in appsettings.json BEFORE first run)
   Login asks for an OTP. If SMTP is not configured (appsettings.json -> Smtp) the OTP is shown on screen.

FLOW
Admin: Login (email + password + OTP) -> Assessments list -> menu per assessment:
  Change Settings, Preview, Edit Name, Edit/Composition (sections + questions + CSV import), Share (invite link / email),
  Duplicate, View Results (participant list, status filters, Excel/CSV export, report, reset, stop, block, delete), Archive, Move to Folder, Delete.
Candidate: /t/<key> -> Welcome -> System Check (camera test) -> Registration -> Camera gate -> Section select (50 sec countdown)
  -> Section instructions -> Questions (section timers, auto-save) -> Submitted.
Report: Results -> participant menu -> Download Report (opens printable report, use "Download report (PDF)").

DEMO DATA
First assessment is seeded with 86 + 27 + 15 questions. Only the first question of the first two sections is from the real
test; the rest are demo placeholders with DEMO scoring (sten 1-10 scaled from raw score).
Replace them: Composition -> Manage questions -> Delete all questions -> Import CSV (template download available).

DATABASE RESET: delete the "VikramAssessment" database in SSMS and run again.
