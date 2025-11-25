using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;

namespace PDGAC_Integrado.Controllers
{
    public class ContactoEController : Controller
    {
        //
        // GET: /ContactoE/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_CONTACTO O_Contacto = new T_GENM_CONTACTO();
            return View(O_Contacto);
        }

        [UserSystemAttribute]
        public ActionResult Contacto(string Contacto = "", string FLG_RESULT = "false")
        {
            T_GENM_CONTACTO o_GenmContacto = null;

            if (Contacto.Trim().Equals(string.Empty))
            {
                o_GenmContacto = new T_GENM_CONTACTO();
                o_GenmContacto.XCONTACTO = Contacto;
                o_GenmContacto.XPERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                ViewData["FLG_RESULTADO"] = FLG_RESULT;
            }
            else
            {
                o_GenmContacto = new T_GENM_CONTACTO();
                o_GenmContacto.XCONTACTO = Contacto;
                o_GenmContacto = new T_GENM_CONTACTO_LN().prd_detalle_contacto(o_GenmContacto);
            }

            LlenarMaestras();

            if (Request.IsAjaxRequest())
            {
                return PartialView("_Contacto", o_GenmContacto);
            }
            return PartialView("_Contacto", o_GenmContacto);

        }

        private void LlenarMaestras()
        {
            ViewBag.ListaCargo = new T_GENM_CARGO_LN().prd_select_cargo();
        }
        

    }
}
