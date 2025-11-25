using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class EspecialidadMedicoController : Controller
    {
        [UserSystem]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarEspecialidadMedico(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESPECIALIDAD_MEDICO> l_MAE_ESPECIALIDAD_MEDICO = new T_MAE_ESPECIALIDAD_MEDICO_LN().Prd_Sel_Pag_Especialidad_Medico(objDescripcion, page, pageSize);
            pageSize = l_MAE_ESPECIALIDAD_MEDICO.Count == 0 ? 0 : l_MAE_ESPECIALIDAD_MEDICO[0].TotalVirtual;
            return Json(new { l_MAE_ESPECIALIDAD_MEDICO = l_MAE_ESPECIALIDAD_MEDICO, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult EspecialidadMedico(string Index = "")
        {
            T_MAE_ESPECIALIDAD_MEDICO o_MAE_ESPECIALIDAD_MEDICO = new T_MAE_ESPECIALIDAD_MEDICO();
            o_MAE_ESPECIALIDAD_MEDICO.XID_ESPECIALIDAD_MEDICO = Index;

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
                o_MAE_ESPECIALIDAD_MEDICO = new T_MAE_ESPECIALIDAD_MEDICO_LN().Prd_Det_Especialidad_Medico(o_MAE_ESPECIALIDAD_MEDICO);

            return PartialView("_EditarEspecialidadMedico", o_MAE_ESPECIALIDAD_MEDICO);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveEspecialidadMedico(T_MAE_ESPECIALIDAD_MEDICO objEspecialidadMedico)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (DataUtil.NullString(objEspecialidadMedico.XID_ESPECIALIDAD_MEDICO).Trim().Equals(string.Empty))
                {
                    objEspecialidadMedico.FEC_REG = Variables.FechaHoy;
                    objEspecialidadMedico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_ESPECIALIDAD_MEDICO_LN().Prd_Inserta_Especialidad_Medico(objEspecialidadMedico);
                }
                else
                {
                    objEspecialidadMedico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEspecialidadMedico.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ESPECIALIDAD_MEDICO_LN().Prd_Actualiza_Especialidad_Medico(objEspecialidadMedico);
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
