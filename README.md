# ASP Starter

Minimal ASP.NET Core 8 starter project combining:

- MVC controllers and views
- Razor Pages
- Simple Web API endpoints

## Stack

- .NET 8
- ASP.NET Core MVC
- Razor Pages

## Project Structure

- `Program.cs` - application bootstrap and route mapping
- `Controllers/HomeController.cs` - MVC controller for the home page
- `Controllers/Api/UserController.cs` - sample API endpoint
- `Views/Home/Index.cshtml` - MVC view
- `Pages/Admin/Dashboard.cshtml` - Razor Page sample

## Run Locally

Requirements:

- .NET 8 SDK

Commands:

```bash
dotnet restore
dotnet run
```

Default local URLs are defined in `Properties/launchSettings.json`.

## Available Endpoints

- `GET /` - MVC home page
- `GET /api/user` - sample API response
- `GET /Admin/Dashboard` - Razor Page

## Publish

```bash
dotnet publish -c Release
```
## 👤 Author

**Shawon Hossain**

- GitHub: [@samoba-islam](https://github.com/samoba-islam)
- Website: [samoba.pages.dev](https://samoba.pages.dev)

---
## License

This project is licensed under the GNU General Public License v3.0. See `LICENSE`.

## Notes

- Generated folders like `bin/`, `obj/`, and `.vs/` are excluded through `.gitignore`.
- If you add secrets or API keys later, keep them out of source control and prefer user secrets or environment variables.
