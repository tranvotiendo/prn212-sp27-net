namespace TranscriptNullOperators
{
    /// <summary>
    /// Represents a student's academic transcript record in the university portal.
    /// </summary>
    public class StudentTranscript
    {
        private string _studentId;
        private string _fullName;
        private int _enrollmentYear;

        // Kept public temporarily in Project 1 to demonstrate shared Heap mutation across reference aliases.
        public double CapstoneScore;

        /// <summary>
        /// Initializes a new instance of the "StudentTranscript" class.
        /// </summary>
        public StudentTranscript(string studentId, string fullName, int enrollmentYear, double capstoneScore)
        {
            _studentId = studentId;
            _fullName = fullName;
            _enrollmentYear = enrollmentYear;
            CapstoneScore = capstoneScore;
        }

        /// <summary>
        /// Prints the formatted academic transcript profile to the console.
        /// </summary>
        public void ShowTranscript()
        {
            Console.WriteLine(
                $"| ID: {_studentId,-8} | Name: {_fullName,-18} | Year: {_enrollmentYear} | Capstone: {CapstoneScore,5:F2} |");
        }
    }
}