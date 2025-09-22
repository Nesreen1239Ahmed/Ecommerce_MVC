using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MVC_SYSTEM.Models;
using MVC_SYSTEM.ViewModels;

namespace MVC_SYSTEM.Controllers
{
    public class TraineeController : Controller
    {
        // GET: TraineeController
        public ActionResult Index()
        {
            return View();
        }

        //GetTraineeResult

        public  IActionResult GetTraineeResult(int id, int courseId)
        {
            TraineeDegreeViewModel traineeDegreeViewModel = new TraineeDegreeViewModel();

            CourseResult result = 
        }



        // GET: TraineeController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TraineeController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TraineeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TraineeController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TraineeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TraineeController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TraineeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
