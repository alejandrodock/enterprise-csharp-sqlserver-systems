# Enterprise .NET MVC & SQL Server Information Systems

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Backend](https://img.shields.io/badge/Database-SQL%20Server%20T--SQL-CC2927.svg)](#repository-structure)
[![Desktop](https://img.shields.io/badge/Apps-.NET%20MVC%20%7C%20Python%20Tkinter-512BD4.svg)](#repository-structure)

Layered desktop information systems, relational database architectures, and advanced **T-SQL** server-side logic built with **Visual Basic .NET / C# .NET MVC**, **Microsoft SQL Server**, and **Python (Tkinter + SQLite DAO)**.

---

## Layered Architecture Pattern

```mermaid
flowchart LR
    UI["Presentation Layer (VISTA)<br/>WinForms · Charts · Reports · Tkinter"] --> CTRL["Controller Layer (CONTROLADOR)<br/>Validation · Session Auth · SQL Routing"]
    CTRL --> MOD["Domain Models (MODELO / DAO)<br/>Entities · CRUD Queries"]
    MOD --> DB["Relational Database<br/>SQL Server (Stored Procs & UDFs) / SQLite"]
```

---

## Repository Structure

| # | Directory | Stack | Key Contents |
|---|---|---|---|
| **01** | [`01-academic-management-sql/`](01-academic-management-sql/) | SQL Server (T-SQL) | Complete relational schema for an Academic Management System (`academic_system_schema.sql`) plus operational queries |
| **02** | [`02-school-management-vbnet-mvc/`](02-school-management-vbnet-mvc/) | VB.NET WinForms + SQL Server | Three progressive 3-layer MVC desktop solutions: authentication module (`login-module`), student/guardian/enrollment CRUD (`school-crud-mvc`), and graphical/tabular reporting (`school-reports-mvc`) |
| **03** | [`03-sqlserver-advanced-tsql/`](03-sqlserver-advanced-tsql/) | SQL Server (T-SQL) | Stored procedures (`PROCEDIMIENTOS.sql`), scalar & inline table-valued user-defined functions, multi-table retail schemas, and transactional queries *(all sample records anonymized)* |
| **04** | [`04-python-tkinter-sqlite-catalog/`](04-python-tkinter-sqlite-catalog/) | Python 3 · Tkinter · SQLite | Clean MVC movie catalog desktop application (`client/gui_app.py`, `model/conexion_db.py`, `model/pelicula_dao.py`) |

---

## Quick Start

- **SQL Server Scripts:** Execute `01-academic-management-sql/academic_system_schema.sql` or any script in `03-sqlserver-advanced-tsql/` inside **SQL Server Management Studio (SSMS)** against a local `.\SQLEXPRESS` instance.
- **.NET MVC Solutions:** Open the `.sln` files inside `02-school-management-vbnet-mvc/` in **Visual Studio** and verify the `Data Source=.\SQLEXPRESS` connection string matches your local SQL Server instance.
- **Python Tkinter Catalog:**

```bash
cd 04-python-tkinter-sqlite-catalog
python catalogo_peliculas.py
```

---

## Author & License

- **Author:** Ivan Alejandro Mendoza Mendoza — Electronics & Telecommunications Engineering / Industrial Informatics
- **License:** Released under the [MIT License](LICENSE).
