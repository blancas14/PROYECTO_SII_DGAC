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
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [Obsolete("Esta clase está obsoleto. Usa la clase InspectorDGACController en su lugar.")]
    [UserSystem]
    public class InspectorController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ReporteCargos()
        {
            T_GENM_INSPECTOR o_T_GENM_INSPECTOR = new T_GENM_INSPECTOR();

            ViewBag.listaInspector = new T_GENM_INSPECTOR_LN().prd_combo_inspector();

            return View();
        }

        [HttpPost]
        public JsonResult ListarInspector(string objnNombreInspector, int page = 0, int pageSize = 10)
        {
            List<T_GENM_INSPECTOR> l_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_sel_pag_Inspector(objnNombreInspector, page, pageSize);

            pageSize = l_GENM_INSPECTOR.Count == 0 ? 0 : l_GENM_INSPECTOR[0].TotalVirtual;

            return Json(new { l_GENM_INSPECTOR = l_GENM_INSPECTOR, pageSize = pageSize });
        }

        public ActionResult Inspector(string Index = " ")
        {
            T_GENM_INSPECTOR o_GENM_INSPECTOR = null;
            //ViewBag.listaEvaluacion = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_sel_tipo_evaluacion_Licencia();
            //ViewBag.listaHabilitacion = new T_MAE_TIPO_HABILITACION_LIC_LN().prd_sel_tipo_habilitacion_Licencia();
            //ViewBag.listaFuncion = new T_MAE_TIPO_FUNCION_LN().prd_select_tipo_funcion();
            //ViewBag.listaRestriccion = new T_MAE_TIPO_RESTRICCION_LN().prd_select_Tipo_Restriccion();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_INSPECTOR = new T_GENM_INSPECTOR();
                o_GENM_INSPECTOR.FLG_ESTADO = true;
                o_GENM_INSPECTOR.XIDINSPECTOR = Index;
                o_GENM_INSPECTOR.T_GENM_DIRECCIONES_MTC = new T_GENM_TRABAJADOR_LN().prd_get_direcciones_mtc().Where(o => !(o.ID_DIRECCION_MTC == 61)).ToList();
            }
            else
            {
                o_GENM_INSPECTOR = new T_GENM_INSPECTOR();
                o_GENM_INSPECTOR.XIDINSPECTOR = Index;
                o_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_det_inspector(o_GENM_INSPECTOR);

            }

            return PartialView("_EditarInspector", o_GENM_INSPECTOR);
        }

        public ActionResult SearchPersonaNatural(string FULLNAME_PERSONA_NATURAL = "")
        {
            List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new T_GENM_TRABAJADOR_LN().prd_get_personas(FULLNAME_PERSONA_NATURAL);
            List<Object> referenceObject = new List<Object>();

            foreach (var item in T_GENM_PERSONA_NATURALES)
            {
                var obj = new
                {
                    XID_PERSONA_NATURAL = item.XPERSONANATURAL,
                    NOMBRE_COMPLETO = item.NOMBRE_COMPLETO + " - " + item.NUMERO_DOCUMENTO
                };
                referenceObject.Add(obj);
            }

            return Json(new { T_GENM_PERSONA_NATURALES = referenceObject }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        public ActionResult ComboCoordinacionTecnicas(string XID_DIRECCION_MTC)
        {
            int ID_DIRECCION_MTC = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_MTC, VariablesWeb.AuthKey));
            List<T_GENM_COORDINACION_TECNICA> COORDINACION_TECNICAS = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(ID_DIRECCION_MTC);

            return Json(new { T_GENM_COORDINACION_TECNICAS = COORDINACION_TECNICAS }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveInspector(T_GENM_INSPECTOR objInspector)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objInspector.FEC_REG = DateTime.Now;
                objInspector.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objInspector.XIDINSPECTOR).Trim().Equals(string.Empty))
                {
                    objInspector.FEC_REG = Variables.FechaHoy;
                    objInspector.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objInspector.FLG_ESTADO = true;
                    objInspector.ID_CARGO = 1;
                    result = new T_GENM_INSPECTOR_LN().prd_create_inspector(objInspector);
                }
                else
                {
                    objInspector.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objInspector.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_INSPECTOR_LN().prd_actualiza_inspector(objInspector);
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

        [HttpPost]
        public JsonResult VerReporteCargos(string Inspector)
        {

            Inspector = CShrapEncryption.DecryptString(Inspector, VariablesWeb.AuthKey);
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "Licencias/rptInspectores.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECTOR", Str_Value = Inspector });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

    }
}
