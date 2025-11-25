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
    public class TipoInspectorEmpDSController : baseController
    {
        //
        // GET: /TipoInspectorEmpDS/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
            
            LlenarCombos();
            
            return View(o_T_GENM_TIPO_INSPECTOR_EMP_DS);
        }

        private void LlenarCombos()
        {   
            ViewBag.ListaTipoInspector = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_select_tipo_inspector_ds();
            ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certificada();
            ViewBag.ListaInspector = new T_GENM_INSPECTOR_LN().prd_select_inspectores();
        }
        
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoInspectorEmpDS(string objRazonSocial, string objInspector, string objTipoInspector, int page = 0, int pageSize = 10)
        {
            List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_sel_pag_tip_ins_emp_ds(objRazonSocial, objInspector, objTipoInspector, page, pageSize);

            pageSize = l_GENM_TIPO_INSPECTOR_EMP_DS.Count == 0 ? 0 : l_GENM_TIPO_INSPECTOR_EMP_DS[0].TotalVirtual;
            
            return Json(new { l_GENM_TIPO_INSPECTOR_EMP_DS = l_GENM_TIPO_INSPECTOR_EMP_DS, pageSize = pageSize});
        }

        [UserSystemAttribute]
        public ActionResult TipoInspectorEmpDS(string Index = "")
        {
            T_GENM_TIPO_INSPECTOR_EMP_DS o_GENM_TIPO_INSPECTOR_EMP_DS = null;

            ViewBag.ListaTipoInspector = new T_MAE_TIPO_INSPECTOR_DS_LN().prd_select_tipo_inspector_ds();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                ViewBag.ListaPersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();
                ViewBag.ListaInspector = new List<T_GENM_INSPECTOR>();
                
                o_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                o_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_INICIO = DateTime.Now;
                o_GENM_TIPO_INSPECTOR_EMP_DS.FECHA_FIN = DateTime.Now;
                
            }
            else
            {
                o_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();
                o_GENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_EMP_DS = Index;
                o_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_detalle_tip_ins_emp_ds(o_GENM_TIPO_INSPECTOR_EMP_DS);

                ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certificadas(o_GENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS);
                ViewBag.ListaInspector = new T_GENM_INSPECTOR_LN().prd_sel_inspectores_ds(o_GENM_TIPO_INSPECTOR_EMP_DS.XTIPO_INSPECTOR_DS); 
            }
            
            return PartialView("_TipoInspectorEmpDS", o_GENM_TIPO_INSPECTOR_EMP_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroTipoInspectorEmpDS(T_GENM_TIPO_INSPECTOR_EMP_DS objTipoInspectorEmpDS)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objTipoInspectorEmpDS.FEC_REG = DateTime.Now;
                objTipoInspectorEmpDS.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoInspectorEmpDS.XTIPO_INSPECTOR_EMP_DS).Trim().Equals(string.Empty))
                {
                    objTipoInspectorEmpDS.FEC_REG = Variables.FechaHoy;
                    objTipoInspectorEmpDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;                   
                    result = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_inserta_tip_ins_emp_ds(objTipoInspectorEmpDS);
                }
                else
                {
                    objTipoInspectorEmpDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoInspectorEmpDS.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_actualiza_tip_ins_emp_ds(objTipoInspectorEmpDS);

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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoPersonaJuridica(string XTIPOINSPECTOR)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

            try
            {
                l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certificadas(XTIPOINSPECTOR);
                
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
                l_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoInspector(string XTIPOINSPECTOR)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_INSPECTOR> l_TGENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

            try
            {
                l_TGENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_sel_inspectores_ds(XTIPOINSPECTOR);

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
                l_TGENM_INSPECTOR = l_TGENM_INSPECTOR
            }, JsonRequestBehavior.AllowGet);

        }
        

    }
}
