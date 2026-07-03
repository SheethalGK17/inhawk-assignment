# Person Management System

An ASP.NET Web Forms assignment built with C# code-behind and MySQL. The project manages person records with master-data dropdowns, conditional fields, validation, file upload, and a GridView for CRUD operations.

## Overview

This project is designed as a form-based CRUD application for managing people and their related information:

- Personal details
- Location details
- Languages
- Occupation details
- Profile photo upload
- Terms and conditions acceptance

It uses a classic Web Forms architecture with server-side validation, MySQL-backed master data, and transactional save/update logic.

## Tech Stack

- ASP.NET Web Forms
- C# code-behind
- HTML
- CSS
- JavaScript
- MySQL
- `MySql.Data`
- .NET Framework 4.8

## Project Architecture

The solution follows a simple layered structure:

### Presentation Layer

`Default.aspx` contains the full UI:

- Input fields
- Validators
- Dropdowns
- Checkbox list
- Radio buttons
- File upload
- GridView

`Default.aspx.cs` contains the page logic:

- Loading master data
- Form validation
- Save/update/delete logic
- Edit record loading
- Age calculation
- Conditional field display

### Data Access Layer

The DAL is inside `App_Code/DAL`:

- `Db.cs` creates the MySQL connection
- `MasterDAL.cs` loads and validates lookup data
- `PersonDAL.cs` handles person CRUD and related language mapping

### Model Layer

The model classes are inside `App_Code/Models`:

- `Person.cs`
- `State.cs`
- `District.cs`
- `Language.cs`
- `Occupation.cs`
- `PersonSummary.cs`

## Folder Structure

```text
PersonManagementSystem/
├── App_Code/
│   ├── DAL/
│   │   ├── Db.cs
│   │   ├── MasterDAL.cs
│   │   └── PersonDAL.cs
│   └── Models/
│       ├── District.cs
│       ├── Language.cs
│       ├── Occupation.cs
│       ├── Person.cs
│       ├── PersonSummary.cs
│       └── State.cs
├── Docs/
│   └── ProjectDocumentation.md
├── Scripts/
│   ├── CreateDatabase.sql
│   └── site.js
├── Uploads/
│   └── Profile/
├── bin/
├── packages/
├── Default.aspx
├── Default.aspx.cs
├── Default.aspx.designer.cs
├── Web.config
├── packages.config
├── PersonManagementSystem.csproj
└── PersonManagementSystem.sln
```

## Database Schema

The database name is `sgk24`.

### Tables

#### `States`

Stores active state master data.

- `StateId` INT, primary key
- `StateName` VARCHAR(100)
- `IsActive` BIT

#### `Districts`

Stores district master data and links to `States`.

- `DistrictId` INT, primary key
- `StateId` INT, foreign key to `States.StateId`
- `DistrictName` VARCHAR(100)
- `IsActive` BIT

#### `Languages`

Stores language master data.

- `LanguageId` INT, primary key
- `LanguageName` VARCHAR(100)
- `IsActive` BIT

#### `Occupations`

Stores occupation master data and whether a license is required.

- `OccupationId` INT, primary key
- `OccupationName` VARCHAR(120)
- `RequiresLicense` BIT

#### `Persons`

Stores the main person record.

- `PersonId` INT, primary key
- `Name` VARCHAR(150)
- `Address` VARCHAR(255)
- `StateId` INT, foreign key
- `DistrictId` INT, foreign key
- `OccupationId` INT, foreign key
- `HasLicense` BIT
- `LicenseNumber` VARCHAR(100)
- `DateOfBirth` DATE
- `Gender` VARCHAR(20)
- `MaritalStatus` VARCHAR(20)
- `SpouseName` VARCHAR(150)
- `ProfilePhoto` VARCHAR(255)
- `IsActive` BIT

Important constraints:

- Unique key on `(Name, DateOfBirth)`
- Foreign keys to `States`, `Districts`, and `Occupations`

#### `PersonLanguages`

Many-to-many mapping between people and languages.

- `PersonId` INT, foreign key to `Persons.PersonId`
- `LanguageId` INT, foreign key to `Languages.LanguageId`
- Composite primary key `(PersonId, LanguageId)`

## Relationships

- One `State` has many `Districts`
- One `Person` belongs to one `State`
- One `Person` belongs to one `District`
- One `Person` belongs to one `Occupation`
- One `Person` can have many `Languages`
- One `Language` can belong to many `Persons`

## Main Features

- Create, read, update, and delete person records
- Master data loaded dynamically from MySQL
- Conditional spouse name field for married users
- Conditional license fields for licensed occupations
- Profile photo upload with file type and size validation
- Age auto-calculation from date of birth
- Unique name and date of birth validation
- Soft delete for senior users
- GridView with paging and sorting
- Success and error messages shown inside the page
- Parameterized SQL queries

## Validation Rules

- Name is required
- Address is required and must be at least 10 characters
- Gender is required
- Date of birth is required
- Age must be between 18 and 90
- Marital status is required
- Spouse name is required when marital status is `Married`
- State and district are required
- District must belong to the selected state
- At least one language must be selected
- Occupation is required
- If the occupation requires a license, license fields must be handled properly
- Profile photo must be `.jpg` or `.png`
- Profile photo must be 2 MB or smaller
- Terms and conditions must be checked

## File Upload

Uploaded profile photos are stored in:

```text
Uploads/Profile/
```

The saved path is stored in the `ProfilePhoto` column in the `Persons` table.

## How the App Works

1. The page loads master data for states, districts, languages, and occupations.
2. The user fills personal details and selects related options.
3. Server-side validators check the form.
4. The app checks foreign keys and unique person data.
5. The profile photo is validated and saved.
6. Person data and language mappings are saved in a transaction.
7. The GridView refreshes with the latest records.
8. Edit loads the selected row back into the form.
9. Delete uses hard delete for younger users and soft delete for senior users.

## Setup

1. Open `PersonManagementSystem.sln` in Visual Studio.
2. Make sure ASP.NET Web Forms / .NET Framework 4.8 support is installed.
3. Restore NuGet packages if needed.
4. Make sure MySQL is running locally.
5. Update the connection string in `Web.config` if your MySQL password or host is different.
6. Run `Scripts/CreateDatabase.sql` in MySQL Workbench.
7. Set `Default.aspx` as the startup page.
8. Run the project with `F5`.

## MySQL Connection

The connection string is configured in `Web.config`:

```xml
server=localhost;port=3306;database=sgk24;uid=root;pwd=Sgk@2004;SslMode=None;AllowPublicKeyRetrieval=True;
```

If your MySQL password changes, update it here.

## Useful Queries

Check all persons:

```sql
SELECT * FROM Persons;
```

Check person-language mappings:

```sql
SELECT * FROM PersonLanguages;
```

See a readable person summary:

```sql
SELECT
    p.PersonId,
    p.Name,
    p.Address,
    s.StateName,
    d.DistrictName,
    o.OccupationName,
    GROUP_CONCAT(l.LanguageName ORDER BY l.LanguageName SEPARATOR ', ') AS Languages
FROM Persons p
JOIN States s ON p.StateId = s.StateId
JOIN Districts d ON p.DistrictId = d.DistrictId
JOIN Occupations o ON p.OccupationId = o.OccupationId
LEFT JOIN PersonLanguages pl ON p.PersonId = pl.PersonId
LEFT JOIN Languages l ON pl.LanguageId = l.LanguageId
GROUP BY p.PersonId, p.Name, p.Address, s.StateName, d.DistrictName, o.OccupationName;
```



