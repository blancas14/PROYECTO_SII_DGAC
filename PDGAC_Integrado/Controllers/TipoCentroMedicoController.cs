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
    public class TipoCentroMedicoController : Controller
    {
        //
        // GET: /TipoCentroMedico/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarCentroMedico(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_CENTRO_MEDICO> l_MAE_TIPO_CENTRO_MEDICO = new T_MAE_TIPO_CENTRO_MEDICO_LN().prd_sel_pag_centro_medico(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_CENTRO_MEDICO.Count == 0 ? 0 : l_MAE_TIPO_CENTRO_MEDICO[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_CENTRO_MEDICO = l_MAE_TIPO_CENTRO_MEDICO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoCentroMedico(string Index = "")
        {
            T_MAE_TIPO_CENTRO_MEDICO o_MAE_TIPO_CENTRO_MEDICO = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_CENTRO_MEDICO = new T_MAE_TIPO_CENTRO_MEDICO();
                o_MAE_TIPO_CENTRO_MEDICO.XID_TIPO_CENTRO_MEDICO = Index;
                o_MAE_TIPO_CENTRO_MEDICO.FLG_ESTADO = true;
                o_MAE_TIPO_CENTRO_MEDICO.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_TIPO_CENTRO_MEDICO = new T_MAE_TIPO_CENTRO_MEDICO();
                o_MAE_TIPO_CENTRO_MEDICO.XID_TIPO_CENTRO_MEDICO = Index;
                o_MAE_TIPO_CENTRO_MEDICO = new T_MAE_TIPO_CENTRO_MEDICO_LN().prd_det_centro_medico(o_MAE_TIPO_CENTRO_MEDICO);

            }

            return PartialView("_EditarTipoCentroMedico", o_MAE_TIPO_CENTRO_MEDICO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoCentroMedico(T_MAE_TIPO_CENTRO_MEDICO objCentroMedico)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {
                    objCentroMedico.FEC_REG = DateTime.Now;
                    objCentroMedico.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objCentroMedico.XID_TIPO_CENTRO_MEDICO).Trim().Equals(string.Empty))
                    {
                        objCentroMedico.FEC_REG = Variables.FechaHoy;
                        objCentroMedico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCentroMedico.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_CENTRO_MEDICO_LN().prd_inserta_centro_medico(objCentroMedico);
                    }
                    else
                    {
                        objCentroMedico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCentroMedico.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_CENTRO_MEDICO_LN().prd_actualiza_centro_medico(objCentroMedico);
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
