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
    public class TipoDocumentoController : baseController
    {
        //
        // GET: /TipoDocumento/
        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_TIPO_DOCUMENTO.Count == 0)
            {
                l_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_TIPO_DOCUMENTO.Count > 0)
            {
                l_MAE_TIPO_DOCUMENTO[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_TIPO_DOCUMENTO[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaTipoDocumento", l_MAE_TIPO_DOCUMENTO);
            }
            else
            {
                return View(l_MAE_TIPO_DOCUMENTO);
            }

        }

        [UserSystemAttribute]
        public ActionResult TipoDocumento(string IDTIPODOCUMENTO = "")
        {
            T_MAE_TIPO_DOCUMENTO o_TMAE_TIPODOCUMENTO = null;

            if (IDTIPODOCUMENTO.Trim().Equals(string.Empty))
            {
                o_TMAE_TIPODOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                o_TMAE_TIPODOCUMENTO.XTIPODOCUMENTO = IDTIPODOCUMENTO;
            }
            else
            {
                o_TMAE_TIPODOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                o_TMAE_TIPODOCUMENTO.XTIPODOCUMENTO = IDTIPODOCUMENTO;
                o_TMAE_TIPODOCUMENTO = new T_MAE_TIPO_DOCUMENTO_LN().prd_detalle_tipo_documento(o_TMAE_TIPODOCUMENTO);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarTipoDocumento", o_TMAE_TIPODOCUMENTO);
            }

            return View(o_TMAE_TIPODOCUMENTO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoDocumento(T_MAE_TIPO_DOCUMENTO oTIPODOCUMENTO)
        {
            oTIPODOCUMENTO.FEC_ACT = DateTime.Now;
            oTIPODOCUMENTO.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_TIPO_DOCUMENTO>(oTIPODOCUMENTO);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                   
                    if (oTIPODOCUMENTO.XTIPODOCUMENTO.Trim().Equals(string.Empty))
                    {
                        oTIPODOCUMENTO.FEC_REG = Variables.FechaHoy;
                        oTIPODOCUMENTO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_TIPO_DOCUMENTO_LN().prd_inserta_tipo_documento(oTIPODOCUMENTO);
                    }
                    else
                    {
                        oTIPODOCUMENTO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTIPODOCUMENTO.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_DOCUMENTO_LN().prd_actualiza_tipo_documento(oTIPODOCUMENTO);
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
