# blogsite

## Local setup

1. Restore and build:
   ```
   dotnet build BlogSite.slnx
   ```

2. Set the database connection string as a **user secret** — never put credentials in `appsettings.json` or commit them:
   ```
   dotnet user-secrets --project src/BlogSite.Web/BlogSite.Web.csproj set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=Blog;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
   ```

   For non-local environments, use the `ConnectionStrings__DefaultConnection` environment variable instead. `appsettings.json` intentionally ships with an empty connection string.

3. Run the web app:
   ```
   dotnet run --project src/BlogSite.Web
   ```

4. Verify the secret is configured (the value itself is stored outside the repository):
   ```
   dotnet user-secrets --project src/BlogSite.Web/BlogSite.Web.csproj list
   ```

Apply pending database migrations before using the app. See `docs/PRD.md` for product scope and `docs/IMPLEMENTATION_PLAN.md` for the current work plan.
