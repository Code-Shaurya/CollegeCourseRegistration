namespace CollegeCourseRegistration.Models
{
    /// <summary>
    /// Concrete course type representing a classroom lecture course.
    /// </summary>
    public class TheoryCourse : Course
    {
        public string LectureHall { get; }

        public override string CourseType => "Theory";

        public TheoryCourse(
            string courseCode,
            string title,
            string instructor,
            int credits,
            int capacity,
            string lectureHall,
            int initialEnrolled = 0)
            : base(courseCode, title, instructor, credits, capacity, initialEnrolled)
        {
            LectureHall = lectureHall.Trim();
        }

        public override string GetFormatDescription()
        {
            return $"Lecture • Hall {LectureHall}";
        }
    }
}
