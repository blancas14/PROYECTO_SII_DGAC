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
    public class GestionUITController : Controller
    {
        //
        // GET: /GestionUIT/
        [UserSystem]
        public ActionResult Index()
        {
            T_MAE_UIT o_T_MAE_UIT = new T_MAE_UIT();

            o_T_MAE_UIT.l_T_Mae_Anio = new T_MAE_ANO_LN().prd_pagina_Ano("");

            return View(o_T_MAE_UIT);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarGestionUIT(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_UIT> l_MAE_UIT = new T_MAE_UIT_LN().prd_sel_pag_GestionUIT(objDescripcion, page, pageSize);

            pageSize = l_MAE_UIT.Count == 0 ? 0 : l_MAE_UIT[0].TotalVirtual;

            return Json(new { l_MAE_UIT = l_MAE_UIT, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult GetAniosUIT()
        {
            List<T_MAE_ANO> l_MAE_ANIOS = new T_MAE_ANO_LN().prd_pagina_Ano("");

            return Json(new { l_T_MAE_ANO = l_MAE_ANIOS });
        }

        [UserSystem]
        public ActionResult GestionUIT(string Index = "")
        {
            T_MAE_UIT o_MAE_UIT = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_UIT = new T_MAE_UIT();
                o_MAE_UIT.XID_UIT = "";
                o_MAE_UIT.XID_ANO = Index;
                o_MAE_UIT.FLG_ESTADO = true;
                o_MAE_UIT.l_T_Mae_Anio = new T_MAE_ANO_LN().prd_pagina_Ano("");
            }
            else
            {
                o_MAE_UIT = new T_MAE_UIT();
                o_MAE_UIT.XID_ANO = Index;
                o_MAE_UIT = new T_MAE_UIT_LN().prd_det_GestionUIT(Index);
            }

            return PartialView("_GestionUIT", o_MAE_UIT);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult GetnombreAnio(string Id_Anio)
        {
            T_MAE_ANO o_T_MAE_ANO=new T_MAE_ANO();
            o_T_MAE_ANO.XANO=Id_Anio;
            o_T_MAE_ANO = new T_MAE_UIT_LN().prd_detalle_Ano(o_T_MAE_ANO);

            return Json(new { NOMBRE_ANIO = o_T_MAE_ANO.NOM_ANIO });
        }

        public bool ValidaSaveTipoInfraccion(T_MAE_UIT oT_MAE_UIT)
        {
            ModelState.Clear();
            //declaramos las variables
            double monto = oT_MAE_UIT.MONTO_UIT;

            //evaluamos mensajes de dsalida segun Condicion
            if (monto == 0)
            {
                ModelState.AddModelError("TXT_UIT", "El campo UIT debe ser mayor a 0");
            }

            return ModelState.IsValid;
        }
                


        public JsonResult SaveGestionUIT(T_MAE_UIT oT_MAE_UIT)
        {

            var valido = ValidaSaveTipoInfraccion(oT_MAE_UIT);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if(valido)
            {
                try
                {
                    oT_MAE_UIT.FEC_REG = DateTime.Now;
                    oT_MAE_UIT.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oT_MAE_UIT.XID_UIT).Trim().Equals(string.Empty))
                    {
                        oT_MAE_UIT.FEC_REG = Variables.FechaHoy;
                        oT_MAE_UIT.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oT_MAE_UIT.FLG_ESTADO = true;
                        result = new T_MAE_UIT_LN().prd_inserta_UIT(oT_MAE_UIT);
                    }
                    else
                    {
                        oT_MAE_UIT.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oT_MAE_UIT.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_UIT_LN().prd_actualiza_UIT(oT_MAE_UIT);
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
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
