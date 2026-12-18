# Laundry Shop Management System

C# WinForms + SQL Server (3-layer architecture)

## Layers
- LaundrySystem.WinForms – Presentation (Forms)
- LaundryBusinessLogic – Business rules and validation
- LaundryDataLogic – Data access (all SQL)

## Setup
1. Install SQL Server Express and SSMS.
2. In SSMS, connect to localhost\SQLEXPRESS and run Database/LaundryShopDB.sql.
3. Open LaundryManagementSystem.slnx in Visual Studio 2026 and run LaundrySystem.WinForms.
4. Admin login: admin / admin123

## Features
- Customer order with automatic pricing
- Order status workflow (Pending, Accepted, Ready, Claimed)
- Payment with change and receipt (unpaid orders cannot be claimed)
- Reports: daily sales, pending orders, top customers
