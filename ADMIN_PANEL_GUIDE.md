# MiniERP Admin Panel - Guide

## Struktura e Krijuar

### Models
- `UserRole.cs` - Enum dhe RolePermissions klasë
- `UserModel.cs` - User model dhe DashboardStats

### Services
- `AuthService.cs` - Service për authentication dhe role management

### Shared Components
- `AdminLayout.razor` - Layout kryesor për admin panel
- `AdminNavMenu.razor` - Navigation menu bazuar në role
- `Header.razor` - Header me user info dhe logout
- `StatCard.razor` - Component për statistikat në dashboard

### Pages
- `Index.razor` - Login page (demo me role selection)
- `Admin/Dashboard.razor` - Dashboard kryesor
- `Admin/Users.razor` - User management
- `Admin/Orders.razor` - Order management
- `Admin/Production.razor` - Production/WorkOrder management
- `Admin/Stock.razor` - Stock management
- `Admin/Reports.razor` - Reports
- `Admin/Audit.razor` - Audit logs

## Si të Përdoret

1. **Run projektin:**
   ```bash
   cd MiniERPLayout
   dotnet run
   ```

2. **Login me role:**
   - Në Index page, zgjidh një rol (Admin, Manager, Worker)
   - Do të navigojë në Dashboard

3. **Role-Based Access:**
   - Menu items shfaqen bazuar në role
   - Butonat dhe aksionet fshihen/nuk shfaqen nëse nuk ka permission

## Features

✅ Role-based navigation menu
✅ Permission-based button visibility
✅ Dashboard me statistikat
✅ Responsive design
✅ Modern UI me Bootstrap

## Hapat e Ardhshëm

1. **Integro me API:**
   - Krijo API Service për komunikim me backend
   - Zëvendëso mock data me API calls

2. **Authentication Real:**
   - Integro JWT token authentication
   - Replace mock user me real authentication

3. **Complete CRUD Operations:**
   - Implement create/edit/delete për secilin modul
   - Add modals për forms

4. **Search & Filter:**
   - Add search functionality
   - Add filtering options

5. **Real-time Updates:**
   - SignalR për real-time notifications
   - Live updates për WorkOrders dhe Stock
