
using MVC_SYSTEM.Models;

namespace MVC_SYSTEM.Repository
{
    public interface ICouresResultRepository : ICrudOperation<CourseResult>

    {
        public CourseResult GetCouresResultsByTraineeAndCourse(int traineeID, int courseID);

        public List<CourseResult> GetAllTraineeInCourse(int courseID);

        public List<CourseResult> GetAllCourse(int traineeID);
    }
}