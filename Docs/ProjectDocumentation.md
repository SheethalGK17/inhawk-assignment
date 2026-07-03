# ASP.NET Web Forms Assignment Documentation

## Tech Stack
- ASP.NET Web Forms
- C# code-behind
- HTML + CSS
- JavaScript for minor UI support
- MySQL database
- `MySql.Data` for data access

## Main Features
- Create, read, update, delete person records
- Dynamic loading of states, districts, languages, and occupations
- Conditional spouse and license fields
- File upload validation for `.jpg` and `.png`
- Unique `Name + DateOfBirth` validation
- Soft delete for senior profiles
- GridView with paging and sorting

## Validation Rules
- Name is required
- Address is required and should be at least 10 characters
- Gender is required
- Date of birth is required
- Age must be between 18 and 90
- Marital status is required
- Spouse name is required when marital status is Married
- State and district are required
- District must belong to the selected state
- At least one language must be selected
- Occupation is required
- License number is required when the occupation needs a license and the user says they have one
- Profile photo must be `.jpg` or `.png` and within 2 MB
- Terms and conditions must be checked

## CRUD Workflow
1. Load master data into dropdowns and checkbox list.
2. Validate form values on the client and server.
3. Save person record and selected languages in a transaction.
4. Show all active records in GridView.
5. Load a row into the form for editing.
6. Update person and language mapping records.
7. Delete younger profiles permanently.
8. Soft delete senior profiles by setting `IsActive = 0`.

## Submission Checklist
- Web Forms project files
- SQL schema and sample data
- Screenshots of the working UI
- Demo video

## Setup Notes
1. Open the solution in Visual Studio 2022.
2. Restore the `MySql.Data` NuGet package.
3. Update the MySQL connection string in `Web.config`.
4. Run `Scripts/CreateDatabase.sql`.
5. Set `Default.aspx` as the startup page.

