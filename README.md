### Requirements

See [SRS document](https://docs.google.com/document/d/1Luq4SzilKKOuf-xOaeI8qnIUYTr-38Tx_36KlQczMdc/edit?usp=sharing)

### Architecture tree
```
Panteleimon
│
├── Platform
│   ├── Identity & Access
│   ├── Administration
│   ├── Support
│   ├── Billing
│   └── Reporting
│
├── Business
│   ├── Area
│   ├── Owner
│   ├── Pharmacy
│   ├── Doctor
│   ├── Patient
│   ├── Prescription
│   └── Order
│
├── Operations
│   ├── Delivery Planning
│   ├── Fleet Management
│   ├── Flight Control
│   ├── Scheduling
│   └── Notifications
│
├── Interfaces
│   ├── REST API
│   ├── Blazor Web
│   └── SignalR
│
├── Infrastructure
│   ├── Persistence
│   ├── MAVLink
│   ├── Payment Providers
│   ├── Notification Providers
│   └── External Integrations
│
└── Cross-cutting
    ├── Logging
    ├── Observability
    ├── Performance Monitoring
    └── Security
```

### Local database

PostgreSQL 19 with PostGIS on `localhost:5432`. Create the role and databases once, as a superuser:

```powershell
& "C:\Program Files\PostgreSQL\19\bin\psql.exe" -h localhost -U postgres -f Utils\PanteleimonCreateUser.sql
```

| | |
|---|---|
| Host, port | `localhost`, `5432` |
| Test database | `PanteleimonTest` (integration tests only when `PANTELEIMON_TEST_DB` is set, as in `local.runsettings`; otherwise they start a Docker container) |
| Development database | `PanteleimonDev` (the API) |
| User | `PanteleimonApiUser` |
| Password | `Password` (local development only) |

Connect to the test database by hand:

```powershell
& "C:\Program Files\PostgreSQL\19\bin\psql.exe" "host=localhost port=5432 dbname=PanteleimonTest user=PanteleimonApiUser password=Password"
```

Inside `psql`: `\dt` lists the tables, `\q` quits. The `Owners` table needs quotes: `select * from "Owners";`
