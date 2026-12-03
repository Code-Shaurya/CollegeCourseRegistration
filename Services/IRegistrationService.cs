using CollegeCourseRegistration.Models;

namespace CollegeCourseRegistration.Services
{
    /// <summary>
    /// Contract for managing course lookups, student registrations, and cancellations.
    /// </summary>
    public interface IRegistrationService
    {
        int MaxCoursesPerStudent { get; }

        Course[] GetAllCourses();

        bool RegisterCourse(Student student, string courseCode, out string message);

        BatchOperationResult RegisterCourses(Student student, string[] courseCodes);

        bool CancelRegistration(string rollNumber, string courseCode, out string message);

        BatchOperationResult CancelRegistrations(string rollNumber, string[] courseCodes);

        Registration[] GetStudentRegistrations(string rollNumber);

        int GetStudentRegistrationCount(string rollNumber);

        int GetStudentTotalCredits(string rollNumber);
    }
}
