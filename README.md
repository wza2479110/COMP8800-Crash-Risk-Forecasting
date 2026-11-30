# COMP 8800 — Interactive Geospatial Crash Risk Forecasting

**Student:** Alex Wang (`A00927017`)  
**Program:** Bachelor of Science in Applied Computer Science, Database option  
**Course:** COMP 8800 Major Project (6 credits)

This repository extends a previous Database-course (COMP-8071) crash-mapping application. The approved major-project work adds **site-level expected-count forecasts** for Metro Vancouver using:

- **M1** seasonal (month-conditional) rates  
- **M2** recency-weighted rates  
- **B1** annual-average baseline (a rescaling of historical totals `C` when every site shares the same window `D`)  
- **B2** last-year persistence baseline  

Hold-out scoring uses **MAE / RMSE**. Ranking by `C/D` versus ranking by `C` is **not** treated as forecast skill.

Repository: [github.com/wza2479110/COMP8800-Crash-Risk-Forecasting](https://github.com/wza2479110/COMP8800-Crash-Risk-Forecasting)

---

## Prototype (current milestone)

The prototype shows that the evaluation design is addressable **before** rebuilding the full map UI.

| Path | What it does |
|------|----------------|
| `/Prototype` | Fixture report in the browser |
| `/Prototype/Evaluate` | Same report as JSON |
| `dotnet test CrashForecast.sln` | 8 unit tests (season vs yearly totals, recency vs equal totals, denominators, names) |
| `COMP8800_Prototype/` | Assignment PDF, user stories, test log |

User stories: [`COMP8800_Prototype/USER_STORIES.md`](COMP8800_Prototype/USER_STORIES.md)

---

## Stack

- ASP.NET Core MVC (.NET 8)
- PostgreSQL + PostGIS
- Entity Framework Core + NetTopologySuite
- Leaflet.js + Bootstrap
- xUnit

---

## Prerequisites

1. [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. PostgreSQL 12+ with the PostGIS extension

---

## Database setup

```sql
CREATE DATABASE crashdb;
\c crashdb
CREATE EXTENSION IF NOT EXISTS postgis;

CREATE TABLE collisions (
    id SERIAL PRIMARY KEY,
    latitude DOUBLE PRECISION,
    longitude DOUBLE PRECISION,
    location VARCHAR(255),
    municipality VARCHAR(255),
    crash_type VARCHAR(255),
    month VARCHAR(50),
    year INTEGER,
    crash_count INTEGER,
    geom GEOGRAPHY(Point, 4326)
);

CREATE INDEX idx_collisions_geom ON collisions USING GIST (geom);
```

Optional CSV load (`Lower Mainland Crashes_data.csv`):

```sql
COPY collisions(latitude, longitude, location, municipality, crash_type, month, year, crash_count)
FROM 'C:\path\to\Lower Mainland Crashes_data.csv'
WITH (FORMAT csv, HEADER true, DELIMITER ',');

UPDATE collisions
SET geom = ST_SetSRID(ST_MakePoint(longitude, latitude), 4326)::geography
WHERE longitude IS NOT NULL AND latitude IS NOT NULL;
```

Copy `CrashMapApi_Project/appsettings.example.json` to `appsettings.json` and set your local password. Do not commit `appsettings.json`.

---

## Run

```bash
cd CrashMapApi_Project
dotnet restore
dotnet run
```

Then open the URL printed in the terminal (often `http://localhost:5180`).

| Page | Route |
|------|--------|
| Home | `/` |
| Crash table | `/Collisions` |
| Historical map | `/Collisions/Map` |
| Area query | `/Collisions/Area` |
| COMP 8800 prototype | `/Prototype` |

```bash
dotnet test CrashForecast.sln
```

---

## Project layout

```
CrashForecast.sln
CrashMapApi_Project/           # MVC app
  Controllers/PrototypeController.cs
  Services/Forecasting/        # M1, M2, B1, B2, hold-out MAE/RMSE
CrashMapApi_Project.Tests/     # xUnit
COMP8800_Prototype/            # Prototype assignment files
```

---

## Troubleshooting

- **Cannot connect to PostgreSQL:** service running, `crashdb` exists, PostGIS enabled, connection string matches `appsettings.json`.
- **Missing table:** run the `CREATE TABLE` script above.
- **Map tiles missing:** Leaflet loads from a CDN; check the browser console.
- **Port in use:** `dotnet run --urls "http://localhost:5181"`

---

## License

Personal academic project for COMP 8800.
