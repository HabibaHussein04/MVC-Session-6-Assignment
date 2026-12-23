# MVC Session 6 Assignment — Gym Management System

ASP.NET Core MVC (.NET 9), EF Core 9, SQL Server and AutoMapper. Continues Session 5 and implements the eight Session 6 video demos using the supplied plan JSON and Razor membership templates.

## Session 6 demo
1. **Plan data seeding:** startup migrates the SQL Server database, then loads the four plans from `DataSeeding/Files/plans.json` if the Plans table is empty. Seeding does not duplicate plans.
2. **Membership creation (GET):** member and active-plan selection using SelectList and dedicated dropdown ViewModels; optionally preselect a member from their details page.
3. **Membership creation (POST):** verify member and active plan, validate the date, and calculate EndDate from the plan duration. Renewals are moved after the latest existing EndDate if needed, following the recorded demo. Membership index displays all statuses, including expired history, as shown in the final demo code.
4. **Cancellation:** terminate an active membership immediately and keep the history; delete an upcoming membership because it has not begun. A cancel form identifies the exact membership and member.
5. **Attachment service:** reusable stream-based upload, delete and read methods; accepts JPG/JPEG/PNG up to 5 MB, uses a unique GUID filename, checks image signatures, and stores files outside wwwroot. The database stores only the filename.
6. **Member photo usage:** required photo on new member creation; multipart form and preview; upload cleanup if the database insert fails; photo deletion after successful member deletion; Picture action returns the image with its content type; default avatar for old or missing photos.

The generic repository, plan management and member CRUD from Sessions 2–5 remain available. The separate Session module is a slide task, not implemented in the recorded Session 6 demos; Trainer and Session CRUD are intentionally outside this assignment.

## Run in Visual Studio
1. Open `GymManagementSystem.sln` with Visual Studio, the ASP.NET and web development workload and .NET 9 SDK.
2. Ensure SQL Server is running. The connection in `GymManagementSystem/appsettings.json` defaults to the local default SQL Server instance, Windows authentication and a separate database named `GymDbSession06`. Change the server name if needed, for example `(localdb)\\MSSQLLocalDB` in JSON for LocalDB.
3. Press F5. The app applies the existing migration and seeds the initial four plans automatically. Alternatively, run `Update-Database` in Package Manager Console before starting.
4. Open Members, create a member with a photo, then open Memberships and assign or cancel a plan. Use Plans for plan management. Optional fictional example rows are in `SampleMembers.sql`; run this in SSMS after the initial launch.
5. To use the CLI: `dotnet run --project GymManagementSystem`. A reachable SQL Server and compatible connection configuration are still required.

Uploaded images are stored in `GymManagementSystem/MembersPictures` when launching from the project directory. This runtime folder is ignored by Git; keep it with the database when backing up or moving the application. No production credentials or user photos are committed.

AutoMapper 15.1.4 is restored through NuGet. This is an educational demo; review package licensing before commercial deployment.

## Verification
The SQL Server project builds on .NET 9 without warnings or errors, and EF Core reports no pending model changes and generates the SQL Server migration script. Application-level HTTP and persistence tests were run using a temporary SQLite relational test copy (not included in this project). A running SQL Server instance is still required to verify the exact database connection on your computer.
