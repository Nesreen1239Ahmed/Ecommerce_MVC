
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MVC_SYSTEM.Models;


namespace MVC_SYSTEM.Repository
{
    public class CouresResultRepository : ICouresResultRepository, ICrudOperation<CourseResult>
    {
        private Context context;

        public CouresResultRepository(Context context)
        { 
            this.context = context;
        
        }

        public List<CourseResult> GetAll()
        {
            return context.CourseResults.ToList();
        }

        public void Add(CourseResult newCouresResult)

        {
            context.CourseResults.Add(newCouresResult);
            context.SaveChanges();
        }

        public void Update(CourseResult UpdateCouresResult)
        {

        }

        public void Delete(int id)
        {
            
        }

    }
}
