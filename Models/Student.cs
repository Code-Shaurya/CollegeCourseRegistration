namespace CollegeCourseRegistration.Models
{
    /// <summary>
    /// Represents a student entering details to register for courses.
    /// </summary>
    public class Student
    {
        public string Name { get; set; }
        public string RollNumber { get; set; }

        public Student(string name, string rollNumber)
        {
            Name = (name ?? string.Empty).Trim();
            RollNumber = (rollNumber ?? string.Empty).Trim();
        }

        public bool HasCompleteDetails()
        {
            return !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(RollNumber);
        }

        public string GetDisplayLabel()
        {
            return $"{Name} ({RollNumber})";
        }
    }
}
