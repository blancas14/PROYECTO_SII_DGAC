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
    public class TipoEstadoCivilController : baseController
    {
        //
        // GET: /TipoEstadoCivil/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_ESTADO_CIVIL> l_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_ESTADO_CIVIL.Count == 0)
            {
                l_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_ESTADO_CIVIL.Count > 0)
            {
                l_MAE_TIPO_ESTADO_CIVIL[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_ESTADO_CIVIL[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoEstadoCivil", l_MAE_TIPO_ESTADO_CIVIL);
            }
            else
            {
                return View(l_MAE_TIPO_ESTADO_CIVIL);
            }

        }

        [UserSystemAttribute]
        public ActionResult TipoEstadoCivil(string IDTIPOESTADOCIVIL = "")
        {
            T_MAE_TIPO_ESTADO_CIVIL o_TMAE_TIPOESTADOCIVIL = null;

            if (IDTIPOESTADOCIVIL.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPOESTADOCIVIL = new T_MAE_TIPO_ESTADO_CIVIL();
                o_TMAE_TIPOESTADOCIVIL.XTIPOESTADOCIVIL = IDTIPOESTADOCIVIL;
            }
            else
            {
                o_TMAE_TIPOESTADOCIVIL = new T_MAE_TIPO_ESTADO_CIVIL();
                o_TMAE_TIPOESTADOCIVIL.XTIPOESTADOCIVIL = IDTIPOESTADOCIVIL;
                o_TMAE_TIPOESTADOCIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_detalle_tipo_estado_civil(o_TMAE_TIPOESTADOCIVIL);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoEstadoCivil", o_TMAE_TIPOESTADOCIVIL);
            }

            return View(o_TMAE_TIPOESTADOCIVIL);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoEstadoCivil(T_MAE_TIPO_ESTADO_CIVIL oTIPOESTADOCIVIL)
        {
            oTIPOESTADOCIVIL.FEC_ACT = DateTime.Now;
            oTIPOESTADOCIVIL.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_ESTADO_CIVIL>(oTIPOESTADOCIVIL);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    
                    if (oTIPOESTADOCIVIL.XTIPOESTADOCIVIL.Trim().Equals(string.Empty))
                    {
                        oTIPOESTADOCIVIL.FEC_REG = Variables.FechaHoy;
                        oTIPOESTADOCIVIL.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_inserta_tipo_estado_civil(oTIPOESTADOCIVIL);
                    }
                    else
                    {
                        oTIPOESTADOCIVIL.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPOESTADOCIVIL.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_actualiza_tipo_estado_civil(oTIPOESTADOCIVIL);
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
