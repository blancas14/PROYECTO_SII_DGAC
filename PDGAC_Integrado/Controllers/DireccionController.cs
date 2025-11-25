using Entidades;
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
    public class DireccionController : Controller
    {
        
        [UserSystemAttribute]
        public ActionResult ListaDireccion(string Id_Persona = "")
        {
            List<T_GENM_DIRECCION> l_T_GENM_DIRECCION = new T_GENM_DIRECCION_LN().prd_pagina_Direccion(Id_Persona);

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaDireccion", l_T_GENM_DIRECCION);
            }
            else
            {
                return View(l_T_GENM_DIRECCION);
            }
        }


        public ActionResult Direccion(string Direccion = "", String Id_Persona = "")
        {
            T_GENM_DIRECCION oT_Genm_Direccion = null;

            if (Direccion.Trim().Equals(string.Empty))
            {
                oT_Genm_Direccion = new T_GENM_DIRECCION();
                oT_Genm_Direccion.XID_DIRECCION_PERSONA_NAT = Direccion;
                oT_Genm_Direccion.XID_DIRECCION = Direccion;
                oT_Genm_Direccion.XID_PERSONA_NATURAL = Id_Persona;
                oT_Genm_Direccion.XID_TIPO_VIA = "SELECCIONE";
                oT_Genm_Direccion.XID_TIPO_HABILITACION_URBANA = "SELECCIONE";
            }
            else
            {
                oT_Genm_Direccion = new T_GENM_DIRECCION();
                oT_Genm_Direccion.XID_DIRECCION_PERSONA_NAT = Direccion;
                oT_Genm_Direccion = new T_GENM_DIRECCION_LN().prd_detalle_direccion_pernat(oT_Genm_Direccion);
            }

            LlenarMaestras();

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarDireccion", oT_Genm_Direccion);
            }

            return View(oT_Genm_Direccion);
        }

        private void LlenarMaestras()
        {
            
            ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
            ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);
            
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDireccion(T_GENM_DIRECCION oDireccion)
        {
            oDireccion.FEC_ACT = DateTime.Now;
            oDireccion.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_DIRECCION>(oDireccion);
            string id_direccion = "";

            if (valido)
            {
                try
                {
                    oDireccion.FEC_ACT = Variables.FechaHoy;
                    oDireccion.ID_USUARIO_ACT = 0;
                    if (oDireccion.XID_DIRECCION_PERSONA_NAT.Trim().Equals(string.Empty))
                    {
                        oDireccion.FEC_REG = Variables.FechaHoy;
                        oDireccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        id_direccion = new T_GENM_DIRECCION_LN().prd_inserta_direccion(oDireccion);
                        oDireccion.ID_DIRECCION = Int32.Parse(id_direccion);
                        new T_GENM_DIRECCION_LN().prd_inserta_direccion_persona_natural(oDireccion);
                    }
                    else
                    {
                        oDireccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oDireccion.FEC_ACT = Variables.FechaHoy;
                        new T_GENM_DIRECCION_LN().prd_actualiza_direccion(oDireccion);
                        new T_GENM_DIRECCION_LN().prd_actualiza_direccion_persona_natural(oDireccion);
                    }
                }
                catch (Exception ex)
                {
                    Dictionary<string, object> lista = new Dictionary<string, object>();
                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("_ListaDireccion")
            }, JsonRequestBehavior.AllowGet);

        }
        



    }
}
