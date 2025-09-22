using Microsoft.AspNetCore.Cors.Infrastructure;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_SYSTEM.Models
{
    public class Trainee
    {

        public int ID { get; set; }
        public int Grade { get; set; }
        public string ?Name { get; set; }
        public string ?Image { get; set; }
        public string? Address { get; set; }

        [ForeignKey("Department")]
        public int DepartmentID { get; set; }

        public virtual Department ?Department { get; set; }

        public virtual Collection<CourseResult> ?CourseResults
        {
            get; set;
        }
    }
}
