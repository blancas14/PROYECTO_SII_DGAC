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
    public class TipoLicenciaController : Controller
    {
        //
        // GET: /TipoLicencia/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult TipoLicencia(string Index = " ")
        {
            T_MAE_TIPO_LICENCIA o_MAE_TIPO_LICENCIA = null;
            ViewBag.listaEvaluacion = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_sel_tipo_evaluacion_Licencia();
            ViewBag.listaHabilitacion = new T_MAE_TIPO_HABILITACION_LIC_LN().prd_sel_tipo_habilitacion_Licencia();
            ViewBag.listaFuncion = new T_MAE_TIPO_FUNCION_LN().prd_select_tipo_funcion();
            ViewBag.listaRestriccion = new T_MAE_TIPO_RESTRICCION_LN().prd_select_Tipo_Restriccion();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                o_MAE_TIPO_LICENCIA.FLG_ESTADO = true;
                o_MAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = Index;
            }
            else
            {
                o_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                o_MAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = Index;
                o_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA_LN().prd_det_tipo_Licencia(o_MAE_TIPO_LICENCIA);

            }

            return PartialView("_EditarTipoLicencia", o_MAE_TIPO_LICENCIA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoLicencia(T_MAE_TIPO_LICENCIA objTipoLicencia, List<T_GEND_TIP_LICEN_TIP_EVALUAC> ObjLicenciaEvalua, List<T_GEND_TIP_LICEN_TIP_HABIL> ObjLicenciaHab, List<T_GEND_TIP_LICEN_TIP_RESTRIC> ObjLicenciaRest)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultEva = new Dictionary<string, object>();
            Dictionary<string, object> resultHab = new Dictionary<string, object>();
            Dictionary<string, object> resultRes = new Dictionary<string, object>();

            try
            {

                objTipoLicencia.FEC_REG = DateTime.Now;
                objTipoLicencia.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoLicencia.XID_TIPO_LICENCIA).Trim().Equals(string.Empty))
                {
                    objTipoLicencia.FEC_REG = Variables.FechaHoy;
                    objTipoLicencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoLicencia.FLG_ESTADO = true;
                    result = new T_MAE_TIPO_LICENCIA_LN().prd_inserta_Tipo_Licencia(objTipoLicencia);
                    objTipoLicencia.XID_TIPO_LICENCIA = Convert.ToString(result["Id_Licencia"]);
                }
                else
                {
                    objTipoLicencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoLicencia.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_LICENCIA_LN().prd_actual_tipo_Licencia(objTipoLicencia);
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

                foreach (T_GEND_TIP_LICEN_TIP_EVALUAC o_T_Gend_Tip_licen_Tip_Evalu_Lic in ObjLicenciaEvalua)
                {
                    o_T_Gend_Tip_licen_Tip_Evalu_Lic.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Tip_licen_Tip_Evalu_Lic.FEC_REG = Variables.FechaHoy;
                    o_T_Gend_Tip_licen_Tip_Evalu_Lic.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Tip_licen_Tip_Evalu_Lic.FEC_ACT = Variables.FechaHoy;
                    o_T_Gend_Tip_licen_Tip_Evalu_Lic.FLG_ESTADO = true;
                    o_T_Gend_Tip_licen_Tip_Evalu_Lic.XID_TIPO_LICENCIA = objTipoLicencia.XID_TIPO_LICENCIA;
                    resultEva = new T_GEND_TIP_LICEN_TIP_EVALUAC_LN().prd_inserta_gend_tip_habil_evaluacion(o_T_Gend_Tip_licen_Tip_Evalu_Lic);
                }

                if (!Convert.ToBoolean(resultEva["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }


                if(ObjLicenciaHab!=null){
                    foreach (T_GEND_TIP_LICEN_TIP_HABIL o_T_Gend_Tip_licen_Tip_Hab_Lic in ObjLicenciaHab)
                    {
                        o_T_Gend_Tip_licen_Tip_Hab_Lic.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Tip_licen_Tip_Hab_Lic.FEC_REG = Variables.FechaHoy;
                        o_T_Gend_Tip_licen_Tip_Hab_Lic.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Tip_licen_Tip_Hab_Lic.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Tip_licen_Tip_Hab_Lic.FLG_ESTADO = true;
                        o_T_Gend_Tip_licen_Tip_Hab_Lic.XID_TIPO_LICENCIA = objTipoLicencia.XID_TIPO_LICENCIA;
                        resultHab = new T_GEND_TIP_LICEN_TIP_HABIL_LN().prd_inserta_gend_tip_lic_hab(o_T_Gend_Tip_licen_Tip_Hab_Lic);
                    }

                    if (!Convert.ToBoolean(resultEva["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }



                foreach (T_GEND_TIP_LICEN_TIP_RESTRIC o_T_Gend_Tip_licen_Tip_Restric in ObjLicenciaRest)
                {
                    o_T_Gend_Tip_licen_Tip_Restric.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Tip_licen_Tip_Restric.FEC_REG = Variables.FechaHoy;
                    o_T_Gend_Tip_licen_Tip_Restric.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Tip_licen_Tip_Restric.FEC_ACT = Variables.FechaHoy;
                    o_T_Gend_Tip_licen_Tip_Restric.FLG_ESTADO = true;
                    o_T_Gend_Tip_licen_Tip_Restric.XID_TIPO_LICENCIA = objTipoLicencia.XID_TIPO_LICENCIA;
                    resultRes = new T_GEND_TIP_LICEN_TIP_RESTRIC_LN().prd_inserta_gend_tip_habil_restriccion(o_T_Gend_Tip_licen_Tip_Restric);
                }

                if (!Convert.ToBoolean(resultRes["flag"]))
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


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipolICENCIA(string objDescripcion_esp, string objDescripcion_ing, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA_LN().prd_sel_pag_tipo_licencia(objDescripcion_esp, objDescripcion_ing, page, pageSize);

            pageSize = l_MAE_TIPO_LICENCIA.Count == 0 ? 0 : l_MAE_TIPO_LICENCIA[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_LICENCIA = l_MAE_TIPO_LICENCIA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult DatosMultiselec(string Id_licencia)
        {
            bool flag = true;
            string message = "";
            string varDatoEvaluacion = "";
            string varDatoHabilitacion = "";
            string varDatoRestriccion = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
                varDatoEvaluacion = new T_MAE_TIPO_LICENCIA_LN().prd_select_gend_tip_lic_eva(Id_licencia);
                varDatoHabilitacion = new T_MAE_TIPO_LICENCIA_LN().prd_select_gend_tip_lic_hab(Id_licencia);
                varDatoRestriccion = new T_MAE_TIPO_LICENCIA_LN().prd_select_gend_tip_lic_Rest(Id_licencia);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }
             
            return Json(new
            {
                rpta = flag,
                message = message,
                varDatoEvaluacion = varDatoEvaluacion,
                varDatoHabilitacion = varDatoHabilitacion,
                varDatoRestriccion = varDatoRestriccion
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoLicenciaHabilitacion(string Id_Licencia, int page = 0, int pageSize = 5)
        {
            List<T_MAE_TIPO_HABILITACION_LIC> l_MAE_TIPO_HABILITACION_LIC = new T_MAE_TIPO_LICENCIA_LN().prd_sel_pag_tip_licen_habiltac(Id_Licencia, page, pageSize);

            pageSize = l_MAE_TIPO_HABILITACION_LIC.Count == 0 ? 0 : l_MAE_TIPO_HABILITACION_LIC[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_HABILITACION_LIC = l_MAE_TIPO_HABILITACION_LIC, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoLicenciaEvaluacion(string Id_Licencia, int page = 0, int pageSize = 5)
        {
            List<T_MAE_TIPO_EVALUACION_LIC> l_MAE_TIPO_EVALUACION_LIC = new T_MAE_TIPO_LICENCIA_LN().prd_sel_pag_tip_licen_Evaluac(Id_Licencia, page, pageSize);

            pageSize = l_MAE_TIPO_EVALUACION_LIC.Count == 0 ? 0 : l_MAE_TIPO_EVALUACION_LIC[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_EVALUACION_LIC = l_MAE_TIPO_EVALUACION_LIC, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoLicenciaRestriccion(string Id_Licencia, int page = 0, int pageSize = 5)
        {
            List<T_MAE_TIPO_RESTRICCION> l_MAE_TIPO_RESTRICCION = new T_MAE_TIPO_LICENCIA_LN().prd_sel_pag_tip_licen_restriccion(Id_Licencia, page, pageSize);

            pageSize = l_MAE_TIPO_RESTRICCION.Count == 0 ? 0 : l_MAE_TIPO_RESTRICCION[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_RESTRICCION = l_MAE_TIPO_RESTRICCION, pageSize = pageSize });
        }
    }
}
