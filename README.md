# CarePoint Hospital Management System

CarePoint is a Windows desktop application for managing hospital records and workflows. It was built with VB.NET, Windows Forms, .NET Framework 4.7.2, and SQL Server Express.

## Features

- Patient, doctor, nurse, and department management
- Outpatient visits, admissions, and billing
- Prescriptions and medication management
- Operational reports
- Role-based dashboards for administrators, doctors, nurses, and receptionists

## Build

Open the `.slnx` file in Visual Studio, restore the NuGet packages if prompted, and select **Build → Rebuild Solution**.

## Database setup

`CarePoint_Schema.sql` contains the database structure only. It does not include patient records or user accounts. The app is configured to use a local SQL Server Express instance. Running the app on a fresh database requires additional setup, including creating the first administrator account.