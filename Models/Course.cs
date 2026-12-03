using System;

namespace CollegeCourseRegistration.Models
{
    /// <summary>
    /// Abstract base class defining shared course details and seat-counting behavior.
    /// Concrete subclasses must specify the course type and format description.
    /// </summary>
    public abstract class Course
    {
        public string CourseCode { get; }
        public string Title { get; }
        public string Instructor { get; }
        public int Credits { get; }
        public int Capacity { get; }
        public int EnrolledCount { get; private set; }

        public int AvailableSeats => Capacity - EnrolledCount;

        public abstract string CourseType { get; }

        protected Course(
            string courseCode,
            string title,
            string instructor,
            int credits,
            int capacity,
            int initialEnrolled = 0)
        {
            if (string.IsNullOrWhiteSpace(courseCode))
            {
                throw new ArgumentException("Course code cannot be empty.", nameof(courseCode));
            }

            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1.");
            }

            CourseCode = courseCode.Trim();
            Title = title.Trim();
            Instructor = instructor.Trim();
            Credits = credits;
            Capacity = capacity;

            if (initialEnrolled < 0)
            {
                EnrolledCount = 0;
            }
            else if (initialEnrolled > capacity)
            {
                EnrolledCount = capacity;
            }
            else
            {
                EnrolledCount = initialEnrolled;
            }
        }

        public bool HasAvailableSeats()
        {
            return EnrolledCount < Capacity;
        }

        public bool TryReserveSeat()
        {
            if (!HasAvailableSeats())
            {
                return false;
            }

            EnrolledCount++;
            return true;
        }

        public bool ReleaseSeat()
        {
            if (EnrolledCount <= 0)
            {
                return false;
            }

            EnrolledCount--;
            return true;
        }

        public string GetSeatsDisplay()
        {
            return AvailableSeats == 0
                ? $"Full (0 / {Capacity})"
                : $"{AvailableSeats} / {Capacity}";
        }

        /// <summary>
        /// Describes the delivery format and venue of the course.
        /// Implemented by derived course classes.
        /// </summary>
        public abstract string GetFormatDescription();
    }
}
