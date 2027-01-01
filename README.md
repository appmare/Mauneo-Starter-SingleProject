# Mauneo Starter, single project: one .NET MAUI project that is also a website

The `dotnet new maui` app, where the project's `net11.0` target is a website served by
[Mauneo](https://mauneo.com). The phone and desktop targets build exactly as before.

| Desktop browser | Phone browser, after a tap |
| --- | --- |
| ![Desktop](docs/desktop.png) | ![Phone](docs/clicked.png) |

## Run it

You need the .NET 11 SDK and the .NET MAUI workload (`dotnet workload install maui`).

```bash
cd src/MyApp
dotnet run -f net11.0
```

Open <http://localhost:5280>. Mauneo is free on localhost and private hosts, with no key.
`dotnet build -f net11.0-android` (or `-ios`, `-maccatalyst`) builds the apps as usual.

## What changed from the template

Two commits; read the history to see each line.

1. **`MyApp.csproj`**: `net11.0` added to `TargetFrameworks`, and one item group for that target only:

   ```xml
   <ItemGroup Condition="'$(TargetFramework)' == 'net11.0'">
     <FrameworkReference Include="Microsoft.AspNetCore.App" />
     <PackageReference Include="AppMare.Mauneo.Maui" Version="1.4.1" />
     <None Include="Resources\**" CopyToOutputDirectory="PreserveNewest" />
   </ItemGroup>
   <ItemGroup Condition="'$(TargetFramework)' != 'net11.0'">
     <Compile Remove="Web\**" />
   </ItemGroup>
   ```

2. **`MauiProgram.cs`**: `CreateMauiApp(Action<MauiAppBuilder>? platform = null)`, so the website can pass `UseMauneo()`.
3. **`Web/Program.cs`** (new): the website's entry point. Only `net11.0` compiles it.

   ```csharp
   var builder = WebApplication.CreateBuilder(args);
   var app = builder.Build();
   app.MapMauneo(() => MauiProgram.CreateMauiApp(b => b.UseMauneo()));
   app.Run();
   ```

4. **`Properties/launchSettings.json`**: a `Website` profile on port 5280.
5. **Page addresses and a website navbar** (the "Step 3" commit): `AppMare.Mauneo.Controls` for every target, a `TabbedPage`
   that is a navbar on the web, `AddWebSection` for Home `/` and About `/about`, `Seo.Description` per page, and
   `TitleFormat` in `Web/Program.cs`. Shared code can use Mauneo's page addresses and `Seo` because the Controls
   package builds for every MAUI platform; the website-only `AppMare.Mauneo.Maui` stays in the `net11.0` item group.

## One project or two?

One project is the quickest way to try Mauneo. For a live site we recommend two projects, as in
[Mauneo-Starter](https://github.com/appmare/Mauneo-Starter): server-only code such as database access and
keys then stays out of the phone app, and the web project deploys on its own.

## Next

- [Docs](https://mauneo.com/docs.html): page addresses, the website navbar, search engines, deploying.
- A site in production needs a license for each developer, from $599 a year, with a 30-day free trial. Open-source projects and students get one free.

## More samples

All the samples, questions and bug reports are in [Mauneo: web support for .NET MAUI](https://github.com/appmare/Mauneo-Maui-Web).

## License

This sample is MIT. Mauneo itself is a commercial package by [AppMare](https://appmare.com), free for local development.
