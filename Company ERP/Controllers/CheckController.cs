using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Company_ERP.Controllers
{
    public class CheckController : Controller
    {
        // GET: CheckController
        public ActionResult Index()
        {
            return View();
        }

        // GET: CheckController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CheckController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CheckController/Create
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

        // GET: CheckController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CheckController/Edit/5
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

        // GET: CheckController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CheckController/Delete/5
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
