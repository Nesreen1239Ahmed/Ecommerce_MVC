using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MVC_SYSTEM.Controllers
{
    public class CourseResultController : Controller
    {
        // GET: CourseResultController
        public ActionResult Index()
        {
            return View();
        }

        // GET: CourseResultController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CourseResultController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CourseResultController/Create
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

        // GET: CourseResultController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CourseResultController/Edit/5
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

        // GET: CourseResultController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CourseResultController/Delete/5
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
