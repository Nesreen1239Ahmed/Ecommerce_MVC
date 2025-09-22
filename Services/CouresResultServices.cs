using Microsoft.EntityFrameworkCore;
using MVC_SYSTEM.Models;

namespace MVC_SYSTEM.Services
{
    public class CouresResultServices
    {

        private static Context context = new Context();
        public  static CourseResult GetCourseResultsByTraineeAndCourse(int traineeID, int courseID)
        {
            return context.CourseResults
                .Where(cr => cr.TraineeID == traineeID && cr.CourseID == courseID)
                .Include(e => e.Course)
                .Include(e => e.Trainee)
                .FirstOrDefault();
        }
    }
}
