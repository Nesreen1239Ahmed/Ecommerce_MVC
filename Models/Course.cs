using Microsoft.AspNetCore.Cors.Infrastructure;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MVC_SYSTEM.Models
{
    public class Course
    {

        public int ID { get; set; }
        public int Degree { get; set; }
        public int Houres { get; set; }
        public int MinDegree { get; set; }
        [Required(ErrorMessage = "please enter name")]
        public string ?Name { get; set; }
        //public int Hours {  get; set; }

        [ForeignKey("Department")]
        public int DepartmentID { get; set; }

        public virtual Department ?Department { get; set; }
        public virtual Collection<Instructor> ?Instructors { get; set; }
        public virtual Collection<CourseResult> ?CourseResults { get; set; }
    }
}
