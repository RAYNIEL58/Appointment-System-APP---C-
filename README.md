# Appointment System – Employee App (C#)

Desktop app for Cudiamat Medical Corp. employees. Log in with MySQL, then view and approve appointments from the website.

---

## What You Need to Download

| Software | Purpose | Download |
|----------|---------|----------|
| **MySQL Server** | Database for login | https://dev.mysql.com/downloads/mysql/ (or XAMPP/WAMP) |
| **MySQL Workbench** | Run the SQL script | https://dev.mysql.com/downloads/workbench/ |
| **.NET 8 SDK** | Build and run this app | https://dotnet.microsoft.com/download/dotnet/8.0 |
| **Visual Studio 2022** (or **VS Code** + C#) | Open the project | https://visualstudio.microsoft.com/ or https://code.visualstudio.com/ |

---

## 1. Set Up the Database

1. Install **MySQL Server** and **MySQL Workbench**.
2. Open **MySQL Workbench** and connect (e.g. `localhost`, user `root`, your password).
3. Open **`EmployeeApp/create_table_users.sql`** in this folder and run it (Execute).
4. This creates database **`cud`**, table **`users`**, and user **`employee`** / **`employee`**.

---

## 2. Set Connection (App.config)

Edit **`EmployeeApp/App.config`** (or Project → Properties → Settings):

- **server** – e.g. `127.0.0.1`
- **database** – `cud`
- **dbuser** – e.g. `root`
- **dbpwd** – your MySQL password

---

## 3. Run the App

1. Open **`EmployeeApp.sln`** in Visual Studio (or the `EmployeeApp` folder in VS Code).
2. Build and run (**F5**).
3. Log in with **`employee`** / **`employee`** (or another user you added in `users`).

---

## 4. API URL (Optional)

The app loads appointments from the website API. Default: **http://localhost:3000**.  
If the website runs elsewhere, change the URL in **`EmployeeApp/MainForm.cs`** (search for `http://localhost:3000`).

Make sure the **website is running** when you use the employee app to load or approve appointments.
