# Udhëzime për Copilot (TodoApp)

Ky skedar lexohet automatikisht nga GitHub Copilot në çdo bisedë në këtë projekt.

## Projekti
- ASP.NET Core 10 MVC (jo Razor Pages, jo Blazor), C# me nullable i aktivizuar.
- Baza: SQLite përmes Entity Framework Core. Pa Azure SQL.
- Pa autentikim në këtë version.

## Stili i kodit
- Komentet në kod shkruaji në shqip dhe shkurt: vetëm aty ku kuptimi nuk është i qartë.
- Emrat e klasave, metodave dhe variablave në anglisht (PascalCase / camelCase).
- Controller-ët përdorin `async/await` dhe `ValidateAntiForgeryToken` te çdo POST.
- Forma pranon vetëm fushat e nevojshme (`[Bind(...)]`), jo të gjithë modelin.
- Tekstet që i sheh përdoruesi (butona, mesazhe) janë në shqip.

## Rregulla pune
- Pas çdo ndryshimi të rëndësishëm ekzekuto `dotnet build` dhe sigurohu që nuk ka gabime.
- Mos shto paketa NuGet pa i thënë përdoruesit pse.
- Mos vendos kurrë sekrete (çelësa, fjalëkalime, tokena) në kod ose në skedarët e konfigurimit.
