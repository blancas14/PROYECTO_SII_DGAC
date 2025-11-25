using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class TipoMotivoEvaLicController : Controller
    {
        //
        // GET: /TipoMotivoEvaLic/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_MOTIVO_EVA_LIC l_T_MAE_TIPO_MOTIVO_EVA_LIC = new T_MAE_TIPO_MOTIVO_EVA_LIC();

            return View(l_T_MAE_TIPO_MOTIVO_EVA_LIC);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarTipoMotivoEvaLic(string objDescripcion, int page = 0, int pagesize = 10)
        {
            List<T_MAE_TIPO_MOTIVO_EVA_LIC> l_T_MAE_TIPO_MOTIVO_EVA_LIC = new T_MAE_TIPO_MOTIVO_EVA_LIC_LN().prd_sel_pag_tip_mot_eva_lic(objDescripcion, page, pagesize);

            pagesize = l_T_MAE_TIPO_MOTIVO_EVA_LIC.Count == 0 ? 0 : l_T_MAE_TIPO_MOTIVO_EVA_LIC[0].TotalVirtual;

            return Json(new { l_T_MAE_TIPO_MOTIVO_EVA_LIC = l_T_MAE_TIPO_MOTIVO_EVA_LIC, pageSize = pagesize });
        }

        [UserSystemAttribute]
        public ActionResult TipoMotivoEvaLic(string Index = "")
        {
            T_MAE_TIPO_MOTIVO_EVA_LIC o_MAE_TIPO_MOTIVO_EVA_LIC = new T_MAE_TIPO_MOTIVO_EVA_LIC();


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_MOTIVO_EVA_LIC.XID_TIPO_MOTIVO_EVA_LIC = Index;
            }
            else
            {
                o_MAE_TIPO_MOTIVO_EVA_LIC.XID_TIPO_MOTIVO_EVA_LIC = Index;
                o_MAE_TIPO_MOTIVO_EVA_LIC = new T_MAE_TIPO_MOTIVO_EVA_LIC_LN().prd_det_tip_mot_eva_lic(o_MAE_TIPO_MOTIVO_EVA_LIC);

            }

            return PartialView("TipoMotivoEvaLic", o_MAE_TIPO_MOTIVO_EVA_LIC);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoMotivoEvaLic(T_MAE_TIPO_MOTIVO_EVA_LIC objTipoMotivoEvaLic)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objTipoMotivoEvaLic.FEC_REG = DateTime.Now;
                objTipoMotivoEvaLic.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoMotivoEvaLic.XID_TIPO_MOTIVO_EVA_LIC).Trim().Equals(string.Empty))
                {
                    objTipoMotivoEvaLic.FEC_REG = Variables.FechaHoy;
                    objTipoMotivoEvaLic.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_TIPO_MOTIVO_EVA_LIC_LN().prd_inserta_tip_mot_eva_lic(objTipoMotivoEvaLic);
                }
                else
                {
                    objTipoMotivoEvaLic.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoMotivoEvaLic.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_MOTIVO_EVA_LIC_LN().prd_actualiza_tip_mot_eva_lic(objTipoMotivoEvaLic);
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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
