using System;
using System.Collections.Generic;
using System.Text;

namespace gradingCalculator
{
    public class GradingCalculator
    {
        public int Score { get; set; }
        public int AttendancePercentage { get; set; }

        public GradingCalculator(int score, int attendancePercentage)
        {
            Score = score;
            AttendancePercentage = attendancePercentage;
        }

        public char GetGrade()
        {
            if (Score > 90 && AttendancePercentage > 70) return 'A';
            else if (Score > 80 && AttendancePercentage > 60) return 'B';
            else if (Score > 60 && AttendancePercentage > 60) return 'C';
            else return 'F';
        }
    }
}
