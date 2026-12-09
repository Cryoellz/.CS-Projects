

namespace StudentGradeEvaluation
{
    internal class Student
    {
        public string StudentName { get; set; } = string.Empty;
        public double Quiz { get; set; }
        public double Midterm { get; set; }
        public double FinalExam { get; set; }

        public double ComputeFinalGrade() 
        {
            return (Quiz * 0.30) + (Midterm * 0.30) + (FinalExam * 0.40);
        }

        public string AcademicStanding() 
        {
            double finalGrade = ComputeFinalGrade();

            if (finalGrade >= 90)
                return "Excellent";
            else if (finalGrade >= 85)
                return "Very Good";
            else if (finalGrade >= 80)
                return "Good";
            else if (finalGrade >= 75)
                return "Satisfactory";
            else
                return "Failed";
        }

        public string Status()
        {
            return ComputeFinalGrade() >= 75 ? "PASSED" : "FAILED";
        }
    }
}
