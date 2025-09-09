# MunicipalServicesMvc

ASP.NET Core MVC app (focus: Report Issues).
- Disabled: Local Events & Announcements, Service Request Status.
- Data stored under App_Data:
  - data/issues.json
  - attachments/{issueId}/files

## Run
dotnet build
dotnet run
Open https://localhost:xxxx

## Use
Home → Report Issues → fill form → attach files → Submit.
A simple interactive tour (Intro.js) is available on Home and Create pages.

## Tech
- ASP.NET Core MVC, .NET 8
- JSON persistence via Newtonsoft.Json
- File uploads to App_Data/attachments
- Event handling via MVC actions & model validation