using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class PlanVigilanciaAvsecController : Controller
    {
        //
        // GET: /PlanVigilancia/

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult PlanVigilanciaDetalleMes()
        {
            return View();
        }
        public ActionResult RevisionPlanVigilanciaInspector()
        {
            return View();
        }
        //
        // GET: /PlanVigilancia/Details/5

        public ActionResult RevisionPlanVigilanciaCT()
        {
            return View();
        }

        public ActionResult Inspeccion()
        {
            return View();
        }

        public ActionResult PlanVigilancia()
        {
            return View();
        }

        //
        // GET: /PlanVigilancia/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /PlanVigilancia/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /PlanVigilancia/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /PlanVigilancia/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /PlanVigilancia/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /PlanVigilancia/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
