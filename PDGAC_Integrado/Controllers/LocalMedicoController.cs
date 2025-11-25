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
    public class LocalMedicoController : Controller
    {
        //
        // GET: /LocalMedico/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarLocalMedico(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_LOCAL_MEDICO> l_MAE_LOCAL_MEDICO = new T_MAE_LOCAL_MEDICO_LN().prd_sel_pag_local_medico(objDescripcion, page, pageSize);

            pageSize = l_MAE_LOCAL_MEDICO.Count == 0 ? 0 : l_MAE_LOCAL_MEDICO[0].TotalVirtual;

            return Json(new { l_MAE_LOCAL_MEDICO = l_MAE_LOCAL_MEDICO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult LocalMedico(string Index = "")
        {
            
            T_MAE_LOCAL_MEDICO o_MAE_LOCAL_MEDICO = null;
            ViewBag.listaCentroMedico = new T_MAE_TIPO_CENTRO_MEDICO_LN().prd_select_centro_medico();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_LOCAL_MEDICO = new T_MAE_LOCAL_MEDICO();
                o_MAE_LOCAL_MEDICO.XID_LOCAL_MEDICO = Index;
                o_MAE_LOCAL_MEDICO.FLG_ESTADO = true;
                o_MAE_LOCAL_MEDICO.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_LOCAL_MEDICO = new T_MAE_LOCAL_MEDICO();
                o_MAE_LOCAL_MEDICO.XID_LOCAL_MEDICO = Index;
                o_MAE_LOCAL_MEDICO = new T_MAE_LOCAL_MEDICO_LN().prd_det_local_medico(o_MAE_LOCAL_MEDICO);

            }

            return PartialView("_EditarLocalMedico", o_MAE_LOCAL_MEDICO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveLocalMedico(T_MAE_LOCAL_MEDICO objLocalMedico)
        {           

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {
                    objLocalMedico.FEC_REG = DateTime.Now;
                    objLocalMedico.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objLocalMedico.XID_LOCAL_MEDICO).Trim().Equals(string.Empty))
                    {
                        objLocalMedico.FEC_REG = Variables.FechaHoy;
                        objLocalMedico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objLocalMedico.FLG_ESTADO = true;
                        result = new T_MAE_LOCAL_MEDICO_LN().prd_inserta_local_medico(objLocalMedico);
                    }
                    else
                    {
                        objLocalMedico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objLocalMedico.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_LOCAL_MEDICO_LN().prd_actualiza_local_medico(objLocalMedico);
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
