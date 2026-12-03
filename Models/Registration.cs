using System;

namespace CollegeCourseRegistration.Models
{
    /// <summary>
    /// Represents an active course registration linking a student's roll number and a course code.
    /// </summary>
    public class Registration
    {
        public string StudentName { get; }
        public string RollNumber { get; }
        public string CourseCode { get; }
        public string CourseTitle { get; }
        public string CourseType { get; }
        public string FormatDescription { get; }
        public int Credits { get; }
        public DateTime RegisteredAt { get; }

        public Registration(Student student, Course course)
        {
            StudentName = student.Name.Trim();
            RollNumber = student.RollNumber.Trim();
            CourseCode = course.CourseCode.Trim();
            CourseTitle = course.Title;
            CourseType = course.CourseType;
            FormatDescription = course.GetFormatDescription();
            Credits = course.Credits;
            RegisteredAt = DateTime.Now;
        }

        public bool Matches(string rollNumber, string courseCode)
        {
            return string.Equals(RollNumber, (rollNumber ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(CourseCode, (courseCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public bool BelongsToStudent(string rollNumber)
        {
            return string.Equals(RollNumber, (rollNumber ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
