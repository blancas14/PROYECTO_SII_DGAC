using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PlanVigilanciaOperacionesController : Controller
    {
        //
        // GET: /PlanVigilancia/

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult RevisionPlanVigilanciaInspector()
        {
            return View();
        }
        public ActionResult PlanVigilanciaDetalleMes()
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
            string IDINSPECCION = "";
            T_GENM_INSPECCION o_GENM_INSPECCION = null;
            //ViewData["XPAIS_"] = CShrapEncryption.EncryptString(Id_Pais.ToString(), VariablesWeb.AuthKey).ToString();

            if (IDINSPECCION.Trim().Equals(string.Empty))
            {
                o_GENM_INSPECCION = new T_GENM_INSPECCION();
                o_GENM_INSPECCION.XINSPECCION = IDINSPECCION;
                o_GENM_INSPECCION.XPERSONA_JURIDICA = "LAN PERU S.A";
                o_GENM_INSPECCION.XTIPO_INSPECCION = "EN RUTA";
            }
            else
            {

            }
            return View(o_GENM_INSPECCION);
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
