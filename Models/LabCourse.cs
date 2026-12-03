namespace CollegeCourseRegistration.Models
{
    /// <summary>
    /// Concrete course type representing a hands-on laboratory course.
    /// </summary>
    public class LabCourse : Course
    {
        public string LabRoom { get; }

        public override string CourseType => "Lab";

        public LabCourse(
            string courseCode,
            string title,
            string instructor,
            int credits,
            int capacity,
            string labRoom,
            int initialEnrolled = 0)
            : base(courseCode, title, instructor, credits, capacity, initialEnrolled)
        {
            LabRoom = labRoom.Trim();
        }

        public override string GetFormatDescription()
        {
            return $"Practical • {LabRoom}";
        }
    }
}
