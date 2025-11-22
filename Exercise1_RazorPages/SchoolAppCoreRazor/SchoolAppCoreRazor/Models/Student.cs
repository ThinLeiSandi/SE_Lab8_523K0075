using System;
using System.Collections.Generic;

namespace SchoolAppCoreRazor.Models
{
    public class Student
    {
        public int ID { get; set; } // Standard PK
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public DateTime EnrollmentDate { get; set; }

        // Navigation Property
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
