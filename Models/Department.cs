namespace MVC_SYSTEM.Models
{
    public class Department
    {
        public int ID { get; set; }
        public string ?Name { get; set; }
        public string ?ManagerName { get; set; }

        public virtual ICollection<Instructor> ?Instructors { get; set; }
        public virtual ICollection<Trainee> ?Trainees { get; set; }
        public virtual ICollection<Course> ?Courses { get; set; }
    }
}
