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
    public class FactorPSController : baseController
    {
        //
        // GET: /FactorPS/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_FACTOR_PS o_Factor = new T_MAE_FACTOR_PS();
            return View(o_Factor);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaFactor(string DESCRIPCION, int page = 0, int pageSize = 10)
        {
            List<T_MAE_FACTOR_PS> l_Lista_Factor = new T_MAE_FACTOR_PS_LN().prd_pag_lista_factor(DESCRIPCION, page, pageSize);

            pageSize = l_Lista_Factor.Count == 0 ? 0 : l_Lista_Factor[0].TotalVirtual;

            return Json(new { l_Lista_Factor = l_Lista_Factor, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult FactorPS(string Index = "")
        {
            T_MAE_FACTOR_PS o_Factor = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Factor = new T_MAE_FACTOR_PS();
                o_Factor.XID_FACTOR_PS = Index;
                o_Factor.FLG_ESTADO = true;
            }
            else
            {
                o_Factor = new T_MAE_FACTOR_PS();
                o_Factor.XID_FACTOR_PS = Index;
                o_Factor = new T_MAE_FACTOR_PS_LN().prd_detalle_factor(o_Factor);
            }

            return PartialView(o_Factor);
        }
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveFactorPS(T_MAE_FACTOR_PS objFactor)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objFactor.FEC_REG = DateTime.Now;
                objFactor.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objFactor.XID_FACTOR_PS).Trim().Equals(string.Empty))
                {
                    objFactor.FEC_REG = Variables.FechaHoy;
                    objFactor.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_FACTOR_PS_LN().prd_inserta_factor(objFactor);
                }
                else
                {
                    objFactor.FEC_ACT = Variables.FechaHoy;
                    objFactor.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_FACTOR_PS_LN().prd_actualiza_factor(objFactor);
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
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
