# College Course Registration System

An offline, in-memory C# Windows Forms (.NET 8) desktop application demonstrating core Object-Oriented Programming concepts and fixed-array data handling.

## How to Open and Run in Visual Studio

1. Ensure you have **Visual Studio 2022** (17.8 or later) with the **.NET desktop development** workload (including the **.NET 8.0 SDK**) installed.
2. Open `CollegeCourseRegistration.sln` in Visual Studio.
3. Confirm `CollegeCourseRegistration` is set as the startup project.
4. Press **F5** (or click **Start**) to build and run the application.

*(If running from a terminal with the .NET 8 SDK installed, run `dotnet run` inside this folder.)*

## File & Module Guide

| File | Purpose |
| --- | --- |
| `CollegeCourseRegistration.csproj` / `.sln` | .NET 8 Windows Forms project and Visual Studio solution files. |
| `Program.cs` | Application entry point; initializes WinForms and injects `RegistrationManager` into `MainForm`. |
| `Models/Student.cs` | `Student` model holding `Name`, `RollNumber`, and validation helpers. |
| `Models/Course.cs` | Abstract base class `Course` with shared fields, seat-counting methods, and `abstract GetFormatDescription()`. |
| `Models/TheoryCourse.cs` | Concrete subclass of `Course` adding `LectureHall` and overriding `GetFormatDescription()`. |
| `Models/LabCourse.cs` | Concrete subclass of `Course` adding `LabRoom` and overriding `GetFormatDescription()`. |
| `Models/Registration.cs` | `Registration` model linking a student's `RollNumber` and a `CourseCode`. |
| `Models/BatchOperationResult.cs` | Holds `string[]` succeeded codes, `string[]` skipped reasons, and summary text for batch actions. |
| `Services/IRegistrationService.cs` | Interface defining course lookup, single/batch registration, single/batch cancellation, and student queries. |
| `Services/RegistrationManager.cs` | Implements `IRegistrationService` using fixed `Course[]` and `Registration[]` arrays with `for` loops. |
| `MainForm.cs` | Windows Forms UI with student details, multi-select `Course Catalogue`, grouped `My Registrations` view, and status banner. |

## Where Required C# Concepts Appear

- **OOP (Encapsulation, Classes & Objects):** `Models/Student.cs`, `Models/Course.cs`, `Models/Registration.cs`, `Models/BatchOperationResult.cs`, and `Services/RegistrationManager.cs` encapsulate state with properties, constructors, and methods.
- **Abstraction:** `Models/Course.cs` defines `public abstract class Course` with shared seat-tracking methods (`TryReserveSeat`, `ReleaseSeat`) plus the abstract property `CourseType` and abstract method `GetFormatDescription()`.
- **Inheritance:** `Models/TheoryCourse.cs` (adds `LectureHall`) and `Models/LabCourse.cs` (adds `LabRoom`) inherit from `Course` and override `CourseType` and `GetFormatDescription()`.
- **Interfaces:** `Services/IRegistrationService.cs` defines the contract implemented by `RegistrationManager` (`Services/RegistrationManager.cs`) and consumed by `MainForm` (`MainForm.cs`).
- **Arrays (No `List<T>` or LINQ):** `RegistrationManager` stores the 10-course catalogue in `Course[] availableCourses` and active enrollments in `Registration[] registrations` alongside `int registrationCount`, using `for` loops and index shifting for lookups, duplicate checks, batch actions, and cancellations. `MainForm` populates both `DataGridView` controls directly from those arrays.

## Simple Demo Sequence

> **Seat Display Note:** In the **Open Seats** column, numbers show `available / total capacity` (for example, `1 / 20` means **1 seat remaining out of 20 total seats**, and `Full (0 / 30)` means **0 seats remaining out of 30 total seats**).

1. **Missing Details & Empty Selection Check:** Click **Register Selected Courses** with blank Name/Roll Number fields to see the validation message. Then enter `Aarav Sharma` and `CS24-014` and click **Register Selected Courses** with 0 rows selected.
2. **Multi-Select Batch Registration:** Hold `Ctrl` (or `Shift`) and select `CS201`, `CS202`, and `CS205` (which starts at `1 / 20`). Confirm the selection counter displays `3 courses selected: CS201, CS202, CS205`, then click **Register Selected Courses**. Verify all three succeed, `Registered: 3 / 5` updates, and `CS205` becomes `Full (0 / 20)`.
3. **Partial Batch Success (Mixed Batch):** Hold `Ctrl` and select `CS201` (already registered), `CS204` (open), and `CS210` (`Full (0 / 30)`), then click **Register Selected Courses**. Observe the warning summary confirming `CS204` registered while `CS201` (already registered) and `CS210` (course is full) were skipped.
4. **5-Course Limit in Batch:** Select `CS211`, `CS215`, and `CS220` (`3` courses when `4 / 5` are already registered) and click **Register Selected Courses**. Verify `CS211` succeeds (`5 / 5`) while `CS215` and `CS220` are skipped due to the 5-course limit.
5. **Grouped Student Registrations View & Multi-Student Switching:** Switch to **My Registrations (5)**. Confirm the student details card shows `Aarav Sharma` and `CS24-014` once above the compact course list (`5 of 5 courses`, `13 total credits`). Change Roll Number to `CS24-099` and Name to `Diya Patel` to verify the view clears cleanly for the new student, then switch back to `CS24-014`.
6. **Batch Cancellation with Confirmation & Seat Restoration:** Hold `Ctrl` to select `CS201` and `CS205` in **My Registrations (5)** and click **Cancel Selected Courses**. Click **Yes** on the confirmation prompt (or **No** first to verify aborting leaves data untouched). Switch back to **Course Catalogue** to verify `CS201` and `CS205` seats were restored (`CS205` returns from `Full (0 / 20)` to `1 / 20`) and no courses were removed from the catalogue.
