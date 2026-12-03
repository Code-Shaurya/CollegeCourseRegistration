using System;
using CollegeCourseRegistration.Models;

namespace CollegeCourseRegistration.Services
{
    /// <summary>
    /// Manages the in-memory course catalogue and student registrations using fixed arrays.
    /// </summary>
    public class RegistrationManager : IRegistrationService
    {
        private const int DefaultMaxCoursesPerStudent = 5;
        private const int MaxSessionRegistrations = 100;

        private readonly Course[] availableCourses;
        private readonly Registration[] registrations;
        private int registrationCount;

        public int MaxCoursesPerStudent => DefaultMaxCoursesPerStudent;

        public RegistrationManager()
        {
            availableCourses = CreateSampleCatalogue();
            registrations = new Registration[MaxSessionRegistrations];
            registrationCount = 0;
        }

        public Course[] GetAllCourses()
        {
            Course[] copy = new Course[availableCourses.Length];
            for (int i = 0; i < availableCourses.Length; i++)
            {
                copy[i] = availableCourses[i];
            }

            return copy;
        }

        public bool RegisterCourse(Student student, string courseCode, out string message)
        {
            return TryRegisterSingle(student, courseCode, out message, out _);
        }

        public BatchOperationResult RegisterCourses(Student student, string[] courseCodes)
        {
            if (student == null || !student.HasCompleteDetails())
            {
                return new BatchOperationResult(
                    new string[0],
                    new string[0],
                    "Please enter both your student name and roll number before registering.");
            }

            if (courseCodes == null || courseCodes.Length == 0)
            {
                return new BatchOperationResult(
                    new string[0],
                    new string[0],
                    "Please select one or more courses from the catalogue first.");
            }

            string[] succeededTemp = new string[courseCodes.Length];
            string[] skippedTemp = new string[courseCodes.Length];
            int succeededCount = 0;
            int skippedCount = 0;

            for (int i = 0; i < courseCodes.Length; i++)
            {
                string rawCode = (courseCodes[i] ?? string.Empty).Trim();
                if (TryRegisterSingle(student, rawCode, out _, out string shortReason))
                {
                    succeededTemp[succeededCount] = rawCode;
                    succeededCount++;
                }
                else
                {
                    string label = string.IsNullOrWhiteSpace(rawCode) ? "Invalid selection" : rawCode;
                    skippedTemp[skippedCount] = $"{label} ({shortReason})";
                    skippedCount++;
                }
            }

            string[] succeeded = CopySlice(succeededTemp, succeededCount);
            string[] skipped = CopySlice(skippedTemp, skippedCount);
            string summary = BuildBatchRegisterSummary(student, succeeded, skipped);

            return new BatchOperationResult(succeeded, skipped, summary);
        }

        public bool CancelRegistration(string rollNumber, string courseCode, out string message)
        {
            return TryCancelSingle(rollNumber, courseCode, out message, out _);
        }

        public BatchOperationResult CancelRegistrations(string rollNumber, string[] courseCodes)
        {
            if (string.IsNullOrWhiteSpace(rollNumber))
            {
                return new BatchOperationResult(
                    new string[0],
                    new string[0],
                    "Please enter your roll number to cancel registrations.");
            }

            if (courseCodes == null || courseCodes.Length == 0)
            {
                return new BatchOperationResult(
                    new string[0],
                    new string[0],
                    "Please select one or more registered courses to cancel.");
            }

            string[] succeededTemp = new string[courseCodes.Length];
            string[] skippedTemp = new string[courseCodes.Length];
            int succeededCount = 0;
            int skippedCount = 0;

            for (int i = 0; i < courseCodes.Length; i++)
            {
                string rawCode = (courseCodes[i] ?? string.Empty).Trim();
                if (TryCancelSingle(rollNumber, rawCode, out _, out string shortReason))
                {
                    succeededTemp[succeededCount] = rawCode;
                    succeededCount++;
                }
                else
                {
                    string label = string.IsNullOrWhiteSpace(rawCode) ? "Invalid selection" : rawCode;
                    skippedTemp[skippedCount] = $"{label} ({shortReason})";
                    skippedCount++;
                }
            }

            string[] succeeded = CopySlice(succeededTemp, succeededCount);
            string[] skipped = CopySlice(skippedTemp, skippedCount);
            string summary = BuildBatchCancelSummary(succeeded, skipped);

            return new BatchOperationResult(succeeded, skipped, summary);
        }

        public Registration[] GetStudentRegistrations(string rollNumber)
        {
            if (string.IsNullOrWhiteSpace(rollNumber))
            {
                return new Registration[0];
            }

            int count = GetStudentRegistrationCount(rollNumber);
            Registration[] studentRegistrations = new Registration[count];

            int index = 0;
            for (int i = 0; i < registrationCount; i++)
            {
                if (registrations[i].BelongsToStudent(rollNumber))
                {
                    studentRegistrations[index] = registrations[i];
                    index++;
                }
            }

            return studentRegistrations;
        }

        public int GetStudentRegistrationCount(string rollNumber)
        {
            if (string.IsNullOrWhiteSpace(rollNumber))
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < registrationCount; i++)
            {
                if (registrations[i].BelongsToStudent(rollNumber))
                {
                    count++;
                }
            }

            return count;
        }

        public int GetStudentTotalCredits(string rollNumber)
        {
            if (string.IsNullOrWhiteSpace(rollNumber))
            {
                return 0;
            }

            int totalCredits = 0;
            for (int i = 0; i < registrationCount; i++)
            {
                if (registrations[i].BelongsToStudent(rollNumber))
                {
                    totalCredits += registrations[i].Credits;
                }
            }

            return totalCredits;
        }

        private bool TryRegisterSingle(
            Student student,
            string courseCode,
            out string message,
            out string shortReason)
        {
            if (student == null || !student.HasCompleteDetails())
            {
                message = "Please enter both your student name and roll number before registering.";
                shortReason = "missing student details";
                return false;
            }

            if (string.IsNullOrWhiteSpace(courseCode))
            {
                message = "Please select a course from the catalogue first.";
                shortReason = "no course selected";
                return false;
            }

            Course? course = FindCourseByCode(courseCode);
            if (course == null)
            {
                message = "The selected course could not be found in the catalogue.";
                shortReason = "course not found";
                return false;
            }

            if (IsStudentRegisteredForCourse(student.RollNumber, course.CourseCode))
            {
                message = $"Duplicate registration blocked: {student.RollNumber} is already registered for {course.CourseCode} ({course.Title}).";
                shortReason = "already registered";
                return false;
            }

            int currentCount = GetStudentRegistrationCount(student.RollNumber);
            if (currentCount >= MaxCoursesPerStudent)
            {
                message = $"Course limit reached: {student.RollNumber} already has {MaxCoursesPerStudent} registered courses.";
                shortReason = $"{MaxCoursesPerStudent}-course limit reached";
                return false;
            }

            if (!course.HasAvailableSeats())
            {
                message = $"{course.CourseCode} ({course.Title}) is currently full. No seats are available.";
                shortReason = "course is full";
                return false;
            }

            if (registrationCount >= registrations.Length)
            {
                message = "Session registration capacity has been reached.";
                shortReason = "session capacity full";
                return false;
            }

            if (!course.TryReserveSeat())
            {
                message = $"Unable to reserve a seat in {course.CourseCode}.";
                shortReason = "seat unavailable";
                return false;
            }

            registrations[registrationCount] = new Registration(student, course);
            registrationCount++;

            message = $"Registered {student.Name} ({student.RollNumber}) for {course.CourseCode} — {course.Title}.";
            shortReason = string.Empty;
            return true;
        }

        private bool TryCancelSingle(
            string rollNumber,
            string courseCode,
            out string message,
            out string shortReason)
        {
            if (string.IsNullOrWhiteSpace(rollNumber))
            {
                message = "Please enter your roll number to cancel a registration.";
                shortReason = "missing roll number";
                return false;
            }

            if (string.IsNullOrWhiteSpace(courseCode))
            {
                message = "Please select a registered course to cancel.";
                shortReason = "no course selected";
                return false;
            }

            int foundIndex = -1;
            for (int i = 0; i < registrationCount; i++)
            {
                if (registrations[i].Matches(rollNumber, courseCode))
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex == -1)
            {
                message = $"No active registration found for {courseCode.Trim()} under roll number {rollNumber.Trim()}.";
                shortReason = "not registered";
                return false;
            }

            Registration removed = registrations[foundIndex];

            Course? course = FindCourseByCode(removed.CourseCode);
            if (course != null)
            {
                course.ReleaseSeat();
            }

            for (int i = foundIndex; i < registrationCount - 1; i++)
            {
                registrations[i] = registrations[i + 1];
            }

            registrations[registrationCount - 1] = null!;
            registrationCount--;

            message = $"Cancelled registration for {removed.CourseCode} ({removed.CourseTitle}). A seat has been released.";
            shortReason = string.Empty;
            return true;
        }

        private static string BuildBatchRegisterSummary(Student student, string[] succeeded, string[] skipped)
        {
            if (succeeded.Length > 0 && skipped.Length == 0)
            {
                string noun = succeeded.Length == 1 ? "course" : "courses";
                return $"Registered {student.Name} ({student.RollNumber}) for {succeeded.Length} {noun}: {string.Join(", ", succeeded)}.";
            }

            if (succeeded.Length > 0 && skipped.Length > 0)
            {
                return $"Registered {succeeded.Length} course(s): {string.Join(", ", succeeded)}. Skipped {skipped.Length}: {string.Join("; ", skipped)}.";
            }

            return $"No courses registered. Skipped {skipped.Length}: {string.Join("; ", skipped)}.";
        }

        private static string BuildBatchCancelSummary(string[] succeeded, string[] skipped)
        {
            if (succeeded.Length > 0 && skipped.Length == 0)
            {
                string courseNoun = succeeded.Length == 1 ? "course" : "courses";
                string seatNoun = succeeded.Length == 1 ? "seat" : "seats";
                return $"Cancelled {succeeded.Length} {courseNoun}: {string.Join(", ", succeeded)}. {succeeded.Length} {seatNoun} released.";
            }

            if (succeeded.Length > 0 && skipped.Length > 0)
            {
                return $"Cancelled {succeeded.Length} course(s): {string.Join(", ", succeeded)}. Skipped {skipped.Length}: {string.Join("; ", skipped)}.";
            }

            return $"No registrations cancelled. Skipped {skipped.Length}: {string.Join("; ", skipped)}.";
        }

        private static string[] CopySlice(string[] source, int length)
        {
            string[] result = new string[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = source[i];
            }

            return result;
        }

        private Course? FindCourseByCode(string courseCode)
        {
            string trimmedCode = courseCode.Trim();
            for (int i = 0; i < availableCourses.Length; i++)
            {
                if (string.Equals(availableCourses[i].CourseCode, trimmedCode, StringComparison.OrdinalIgnoreCase))
                {
                    return availableCourses[i];
                }
            }

            return null;
        }

        private bool IsStudentRegisteredForCourse(string rollNumber, string courseCode)
        {
            for (int i = 0; i < registrationCount; i++)
            {
                if (registrations[i].Matches(rollNumber, courseCode))
                {
                    return true;
                }
            }

            return false;
        }

        private static Course[] CreateSampleCatalogue()
        {
            return new Course[]
            {
                new TheoryCourse("CS201", "Data Structures & Algorithms", "Prof. A. Kulkarni", 4, 40, "AB-101", 34),
                new LabCourse("CS202", "Data Structures Lab", "Prof. A. Kulkarni", 2, 25, "CSE-Lab 1", 21),
                new TheoryCourse("CS204", "Object-Oriented Programming in C#", "Dr. R. Menon", 3, 45, "AB-104", 38),
                new LabCourse("CS205", "OOP & Desktop Systems Lab", "Dr. R. Menon", 2, 20, "DotNet Lab", 19),
                new TheoryCourse("CS210", "Database Management Systems", "Prof. S. Iyer", 4, 30, "AB-202", 30),
                new LabCourse("CS211", "SQL & Relational Modeling Lab", "Prof. S. Iyer", 2, 24, "DB-Lab 2", 16),
                new TheoryCourse("CS215", "Computer Networks", "Dr. P. Verma", 3, 35, "NB-301", 28),
                new TheoryCourse("CS220", "Operating Systems", "Dr. K. Nair", 4, 40, "AB-205", 31),
                new LabCourse("CS221", "Operating Systems Lab", "Dr. K. Nair", 2, 22, "Systems Lab", 14),
                new TheoryCourse("MA203", "Discrete Mathematics", "Prof. V. Deshmukh", 3, 50, "LH-102", 42)
            };
        }
    }
}
