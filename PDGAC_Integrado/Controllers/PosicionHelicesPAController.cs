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
    public class PosicionHelicesPAController : baseController
    {
        //
        // GET: /PosicionHelicesPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_GEND_POSICION_HELICES_PA> l_GEND_POSICIONHELICESPA = new T_GEND_POSICION_HELICES_PA_LN().prd_pagina_posicion_helices_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_GEND_POSICIONHELICESPA.Count == 0)
            {
                l_GEND_POSICIONHELICESPA = new T_GEND_POSICION_HELICES_PA_LN().prd_pagina_posicion_helices_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_GEND_POSICIONHELICESPA.Count > 0)
            {
                l_GEND_POSICIONHELICESPA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_GEND_POSICIONHELICESPA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaPosicionHelicesPA", l_GEND_POSICIONHELICESPA);
            }
            else
            {
                return View(l_GEND_POSICIONHELICESPA);
            }
        }

        [UserSystemAttribute]
        public ActionResult PosicionHelicesPA(string IDPOSICIONHELICESPA = "")
        {
            T_GEND_POSICION_HELICES_PA o_TGEND_POSICIONHELICESPA = null;

            if (IDPOSICIONHELICESPA.Trim().Equals(string.Empty))
            {
                o_TGEND_POSICIONHELICESPA = new T_GEND_POSICION_HELICES_PA();
                o_TGEND_POSICIONHELICESPA.XPOSICIONHELICESPA = IDPOSICIONHELICESPA;
            }
            else
            {
                o_TGEND_POSICIONHELICESPA = new T_GEND_POSICION_HELICES_PA();
                o_TGEND_POSICIONHELICESPA.XPOSICIONHELICESPA = IDPOSICIONHELICESPA;
                o_TGEND_POSICIONHELICESPA = new T_GEND_POSICION_HELICES_PA_LN().prd_detalle_posicion_helices_pa(o_TGEND_POSICIONHELICESPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarPosicionHelicesPA", o_TGEND_POSICIONHELICESPA);
            }

            return View(o_TGEND_POSICIONHELICESPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePosicionHelicesPA(T_GEND_POSICION_HELICES_PA oPOSICIONHELICESPA)
        {
            oPOSICIONHELICESPA.FEC_ACT = DateTime.Now;
            oPOSICIONHELICESPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GEND_POSICION_HELICES_PA>(oPOSICIONHELICESPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oPOSICIONHELICESPA.XPOSICIONHELICESPA.Trim().Equals(string.Empty))
                    {
                        oPOSICIONHELICESPA.FEC_REG = Variables.FechaHoy;
                        oPOSICIONHELICESPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GEND_POSICION_HELICES_PA_LN().prd_inserta_posicion_helices_pa(oPOSICIONHELICESPA);
                    }
                    else
                    {
                        oPOSICIONHELICESPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oPOSICIONHELICESPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_POSICION_HELICES_PA_LN().prd_actualiza_posicion_helices_pa(oPOSICIONHELICESPA);
                    }
                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {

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
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

    }
}
