using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalProject
{

    public interface ITeacher // interface- (למלמדים (מתרגל ומרצה
    {
        List<Course> TeachingCourses { get; set; } //קורסים שהוא מלמד
        List<Student> TeachingStudents { get; set; } //תלמידים שהוא מלמד
    }
}
