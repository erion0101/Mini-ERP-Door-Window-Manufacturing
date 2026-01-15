# Mini ERP – Door & Window Manufacturing System

Sistem ERP për menaxhimin e porosive, prodhimit dhe stokut për një kompani që prodhon dyer dhe dritare.

## Teknologjitë e Përdorura

- **Backend**: ASP.NET Core Web API
- **Frontend**: Blazor Server
- **Architecture**: Clean Architecture me CQRS dhe Repository Pattern
- **Database**: SQL Server (Entity Framework Core)
- **Authentication**: JWT Tokens (Access Token në memory, Refresh Token në database dhe HttpOnly cookies)
- **Authorization**: Role-based (Admin, Manager, Worker)

## Struktura e Projektit

```
Mini ERP – Door & Window Manufacturing System/
├── Application/          # Application Layer (CQRS, DTOs, Services)
├── Domain/              # Domain Layer (Entities, Enums, Interfaces)
├── Infrastruction/      # Infrastructure Layer (DbContext, Repositories, Migrations)
├── MiniERPLayout/       # Blazor Server Frontend
└── Mini ERP.../         # ASP.NET Core Web API
```

## Modules

### Admin Panel
- **Users**: Menaxhim i përdoruesve dhe roleve
- **Orders**: Krijim dhe menaxhim i porosive
- **Production**: Menaxhim i work orders
- **Stock**: Menaxhim i materialeve dhe stokut
- **Reports**: Raporte dhe analitikë
- **Audit Logs**: Audit trail për të gjitha veprimet

## Features

- ✅ Role-based authentication dhe authorization
- ✅ User management me role assignment
- ✅ Order management me multi-step process (Customer → Order → Products)
- ✅ Product creation me material selection
- ✅ Stock management me transactions
- ✅ Work order management
- ✅ Real-time audit logging
- ✅ Reports dhe analytics
- ✅ Print dhe PDF export për reports

## Setup

1. Klono repository-n
2. Hap solution në Visual Studio
3. Konfiguro connection string në `appsettings.json`
4. Run migrations: `Update-Database` në Package Manager Console
5. Run aplikacionin

## License

Proprietary - Internal use only
