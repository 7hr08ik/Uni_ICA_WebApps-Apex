# Apex — Event Management Intranet

Student web-app project for the **Web App and Services Development** module
(ICA Component 2). An intranet system for Apex staff to manage events, staff,
guests and food orders.

## Tech stack

- ASP.NET Core 10 — Razor Pages + Web API
- Entity Framework Core (SQL Server)
- C#

## Projects

| Project | Type | What it does |
|---|---|---|
| `Apex.Events` | Razor Pages web app | Main UI — events, guests, staff, food bookings |
| `Apex.Catering` | Web API | Food items, menus and food bookings (standalone, can be sold on) |
| `Apex.Venues` | Web API | Venue reservations (provided — do not modify) |

## Running it

```bash
dotnet run --project Apex.Events
```

Set `Apex.Events` as the startup project in Visual Studio, or run several at
once with `dotnet sln list` + `dotnet run` per project.

## Development notes & alternatives

The spec wants the key problems and alternative solutions I considered, with
references. Fill this in as I work through the requirements — e.g. choice
between overloading a method vs a new named method, API vs Razor Pages for a
feature, etc.

-
-
-

## References

-
-
-

## TODO / next steps

-
