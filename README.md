## Demo ASP.NET WebForms App (.NET Framework)

This is a simple ASP.NET WebForms application targeting .NET Framework 4.8.1. It demonstrates products/categories, forms auth, and SQL Server access via a configurable connection string.

### Prerequisites

- Windows with .NET Framework 4.8.1
- SQL Server (Developer/Express) reachable locally
- IIS Express or IIS, or Visual Studio 2019/2022 (recommended)

### Project Structure

- `web.config`: app configuration. The `connectionStrings` section is externalized.
- `connectionStrings.local.config`: local, per-developer connection strings (git-ignored).
- `App_Code/Models.cs`: data access types and logic.
- `*.aspx`: WebForms pages.

### Per-developer connection string (no Git conflicts)

The app reads connection strings from an external file referenced by `web.config`:

```xml
<connectionStrings configSource="connectionStrings.local.config" />
```

Create `connectionStrings.local.config` in the project root with this shape:

```xml
<connectionStrings>
  <add name="DemoApp"
       connectionString="Data Source=lpc:localhost\SQLEXPRESS;Initial Catalog=DemoApp;Integrated Security=True;TrustServerCertificate=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
``;

Notes:

- Change `Data Source` to your local SQL Server instance (e.g., `localhost`, `localhost\SQLEXPRESS`, or a named instance).
- The file is listed in `.gitignore` so each developer keeps their own values out of source control.
- Ensure this file is present on any environment where you run the app (dev/test/prod), with appropriate values.

### Database

- The app expects a SQL Server database named `DemoApp` with the tables referenced in `App_Code/Models.cs`.
- If needed, point `Initial Catalog` to an existing DB or adjust code to create schema.

### Run (Visual Studio)

1. Open the solution (or the folder) in Visual Studio.
2. Ensure `connectionStrings.local.config` exists and is valid.
3. Press F5 to run with IIS Express.

### Run (IIS Express from command line)

```powershell
& "C:\\Program Files\\IIS Express\\iisexpress.exe" /path:"D:\\Academic\\demo_app_dotnet" /port:8100
```

Then open `http://localhost:8100/Login.aspx`.

### Authentication

- Forms Authentication is enabled. See `Login.aspx` and `web.config` for the login page and authorization settings.

### Troubleshooting

- Configuration Error: Unable to open configSource file
  - Ensure `connectionStrings.local.config` exists at the project root and is readable.

- The format of a configSource file must be an element containing the name of the section
  - Your external file must be wrapped with a `<connectionStrings> ... </connectionStrings>` element (see above example).

- SQL connection errors
  - Verify `Data Source` and `Initial Catalog`.
  - If using Windows auth, keep `Integrated Security=True`. If using SQL auth, replace with `User ID=...;Password=...` and set `Integrated Security=False`.

### Deployment

- Include an environment-appropriate `connectionStrings.local.config` alongside the deployed `web.config`, or change the `configSource` to point to a deployment-specific file.
- Avoid committing secrets to source control.

### License

Educational/demo purposes. Use at your own discretion.


