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
    public class DireccionMTCController : baseController
    {
        //
        // GET: /DireccionMTC/
        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_GENM_DIRECCION_MTC> l_GENM_DIRECCION_MTC = new T_GENM_DIRECCION_MTC_LN().prd_pagina_direccion_mtc(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);
            
            if (l_GENM_DIRECCION_MTC.Count == 0)
            {
                l_GENM_DIRECCION_MTC = new T_GENM_DIRECCION_MTC_LN().prd_pagina_direccion_mtc(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_GENM_DIRECCION_MTC.Count > 0)
            {
                l_GENM_DIRECCION_MTC[0].CantRegxPag = hdRegxPag_otragrilla;
                l_GENM_DIRECCION_MTC[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaDireccionMTC", l_GENM_DIRECCION_MTC);
            }
            else
            {
                return View(l_GENM_DIRECCION_MTC); 
            }
            
        }

        [UserSystemAttribute]
        public ActionResult DireccionMTC(string IDDIRECCIONMTC = "")
        {
            T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC = null;

            if (IDDIRECCIONMTC.Trim().Equals(string.Empty))
            {
                o_TGENM_DIRECCIONMTC = new T_GENM_DIRECCION_MTC();
                o_TGENM_DIRECCIONMTC.XDIRECCIONMTC = IDDIRECCIONMTC;
            }
            else
            {
                o_TGENM_DIRECCIONMTC = new T_GENM_DIRECCION_MTC();
                o_TGENM_DIRECCIONMTC.XDIRECCIONMTC = IDDIRECCIONMTC;
                o_TGENM_DIRECCIONMTC = new T_GENM_DIRECCION_MTC_LN().prd_detalle_direccion_mtc(o_TGENM_DIRECCIONMTC);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarDireccionMTC", o_TGENM_DIRECCIONMTC);
            }

            return View(o_TGENM_DIRECCIONMTC);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDireccionMTC(T_GENM_DIRECCION_MTC oDIRECCIONMTC)
        {
            oDIRECCIONMTC.FEC_ACT = DateTime.Now;
            oDIRECCIONMTC.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_DIRECCION_MTC>(oDIRECCIONMTC);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    
                    if (oDIRECCIONMTC.XDIRECCIONMTC.Trim().Equals(string.Empty))
                    {
                        oDIRECCIONMTC.FEC_REG = Variables.FechaHoy;
                        oDIRECCIONMTC.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_DIRECCION_MTC_LN().prd_inserta_direccion_mtc(oDIRECCIONMTC);
                    }
                    else
                    {
                        oDIRECCIONMTC.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oDIRECCIONMTC.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_DIRECCION_MTC_LN().prd_actualiza_direccion_mtc(oDIRECCIONMTC);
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
