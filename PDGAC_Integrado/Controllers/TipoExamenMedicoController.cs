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
    public class TipoExamenMedicoController : Controller
    {
        //
        // GET: /TipoExamenMedico/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoExamenMedico(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_EXAMEN_MEDICO> l_MAE_TIPO_EXAMEN_MEDICO = new T_MAE_TIPO_EXAMEN_MEDICO_LN().prd_sel_pag_tipo_examen_medico(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_EXAMEN_MEDICO.Count == 0 ? 0 : l_MAE_TIPO_EXAMEN_MEDICO[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_EXAMEN_MEDICO = l_MAE_TIPO_EXAMEN_MEDICO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoExamenMedico(string Index = "")
        {
            T_MAE_TIPO_EXAMEN_MEDICO o_MAE_TIPO_EXAMEN_MEDICO = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_EXAMEN_MEDICO = new T_MAE_TIPO_EXAMEN_MEDICO();
                o_MAE_TIPO_EXAMEN_MEDICO.FLG_ESTADO = true;
                o_MAE_TIPO_EXAMEN_MEDICO.XID_TIPO_EXAMEN_MEDICO = Index;
            }
            else
            {
                o_MAE_TIPO_EXAMEN_MEDICO = new T_MAE_TIPO_EXAMEN_MEDICO();
                o_MAE_TIPO_EXAMEN_MEDICO.XID_TIPO_EXAMEN_MEDICO = Index;
                o_MAE_TIPO_EXAMEN_MEDICO = new T_MAE_TIPO_EXAMEN_MEDICO_LN().prd_det_Tipo_Examen_Medico(o_MAE_TIPO_EXAMEN_MEDICO);

            }

            return PartialView("_EditarTipoExamenMedico", o_MAE_TIPO_EXAMEN_MEDICO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoExamenMedico(T_MAE_TIPO_EXAMEN_MEDICO objTipoExamenMedico)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objTipoExamenMedico.FEC_REG = DateTime.Now;
                objTipoExamenMedico.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoExamenMedico.XID_TIPO_EXAMEN_MEDICO).Trim().Equals(string.Empty))
                {
                    
                    objTipoExamenMedico.FEC_REG = Variables.FechaHoy;
                    objTipoExamenMedico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoExamenMedico.FLG_ESTADO = true;
                    result = new T_MAE_TIPO_EXAMEN_MEDICO_LN().prd_inserta_tip_examen_medico(objTipoExamenMedico);
                }
                else
                {                    
                    objTipoExamenMedico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoExamenMedico.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_EXAMEN_MEDICO_LN().prd_act_tip_examen_medico(objTipoExamenMedico);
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
