# Job Recruitment Platform

A full-stack recruitment platform designed to connect job seekers with potential employers, featuring a web API and a mobile client.

## Tech Stack
* **Backend:** ASP.NET Core, C#, Entity Framework Core, SQL Server
* **Frontend:** .NET MAUI (C# / XAML)

## Key Features
* **Company:** Account management, creating and managing job postings, reviewing applicant profiles, and selecting candidates.
* **Job Seeker:** Advanced job search and filtering, saving favorite listings, submitting applications, tracking status in real time, and email notifications upon hiring.
* **Admin:** Comprehensive system auditing and user activity log monitoring.

---

> **Note:** The mobile client application (**NadjiPosaoMAUI**) is included in the same repository for full-stack testing.

## Setup Instructions

1. **Run the Backend API:** Ensure the backend application is running locally on port **5044** (`http://localhost:5044`).
2. **Database Seeding:** 
   * Trigger the `/api/seed` endpoint to populate the database with initial test data.
   * Trigger the `/api/seed/role` endpoint to assign the required use-case permissions to user roles.
3. **Run the MAUI App:** Launch the **NadjiPosaoMAUI** project to interact with the system.
