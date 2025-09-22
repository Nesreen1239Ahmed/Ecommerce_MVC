using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_SYSTEM.Models
{
    public class CourseResult
    {
        public int ID { get; set; }


        public int Degree { get; set; }


        [ForeignKey("Trainee")]
        public int TraineeID { get; set; }


        [ForeignKey("Course")]
        public int CourseID { get; set; }

        public Trainee? Trainee { get; set; }
        public Course? Course
        {
            get; set;
        }
    }
}
