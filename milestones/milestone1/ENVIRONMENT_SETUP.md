
# ENVIRONMENT_SETUP.md

# CST-350 – Milestone 1: Setup Guide

## Requirements
Before working with the project, ensure the following tools are installed:
- **Visual Studio 2022** with the **ASP.NET and web development** workload enabled  
- **.NET 8 SDK** (or the version specified for this project)  
- **SQL Server LocalDB** (ships with Visual Studio) or a standard SQL Server installation  
- **Git** for version control and repository cloning  



## Setup Instructions

### 1. Get the Source Code
Clone the project repository onto your machine:
```bash
git clone https://gitlab.com/gcu6590542/cst350.git
cd cst350
````

### 2. Open in Visual Studio

* Launch **Visual Studio 2022**
* From the main menu, choose **File → Open → Project/Solution**
* Select the solution file:

```text
Milestone1App.sln
```

### 3. Configure Database Connection

* Locate the `appsettings.json` file
* Update the connection string as needed. By default it uses LocalDB:

```json
"ConnectionStrings": {
  "Default": "Server=(localdb)\\MSSQLLocalDB;Database=Cst350Minesweeper;Trusted_Connection=True;MultipleActiveResultSets=True"
}
```

* If you are using a named SQL Server instance, modify the `Server` value and authentication details accordingly.

### 4. Create the Database

Use Entity Framework migrations to initialize the database:

```powershell
Update-Database
```

This command will generate the database `Cst350Minesweeper` and add a `Users` table based on the entity model.

### 5. Launch the Application

* In Visual Studio, choose **IIS Express** or the **Milestone1App** profile
* Press **F5** to build and run the project
* Test navigation:

  * `/Account/Register` → sign up a new account
  * `/Account/Login` → log in with your account
  * `/Game/StartGame` → confirm restricted access behavior

### 6. Confirm Operation

* After registration, verify that the user is added to the `Users` table with a hashed password
* Confirm successful login sets a session and allows entry to the StartGame page
* Test logout and ensure restricted pages redirect back to login when no active session exists


