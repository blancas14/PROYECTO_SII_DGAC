using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PlanVigilanciaRptAirOpeController : baseController
    {
        //
        // GET: /PlanVigilanciaRptAirOpe/
        [UserSystem]
        [HttpGet]
        public ActionResult Index()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();
            BEReporteVigilancia Reportes = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_vigi_general(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));

            o_BEReporteVigilancia.l_T_Genm_Persona_Juridica_Id_String = Reportes.l_T_Genm_Persona_Juridica;
            o_BEReporteVigilancia.l_T_Genm_Plan_Vigilancia = Reportes.l_T_Genm_Plan_Vigilancia;

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcel(string Id_Plan_Vigilancia_DS,string Id_Persona_Juridica)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Planificación_Anual.xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Report Data</x:Name>");
            Response.Write("<x:WorksheetOptions>");
            Response.Write("<x:Print>");
            Response.Write("<x:ValidPrinterInfo/>");
            Response.Write("</x:Print>");
            Response.Write("</x:WorksheetOptions>");
            Response.Write("</x:ExcelWorksheet>");
            Response.Write("</x:ExcelWorksheets>");
            Response.Write("</x:ExcelWorkbook>");
            Response.Write("</xml>");
            Response.Write("<![endif]--> ");

            //"0" Referencia a Multiselect Inspector
            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpe(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), Id_Persona_Juridica, "0").ToString();
            return View();
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelInspAirOpe(string Id_Plan_Vigilancia_DS, int Id_Inspector)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Planificación_Anual.xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Report Data</x:Name>");
            Response.Write("<x:WorksheetOptions>");
            Response.Write("<x:Print>");
            Response.Write("<x:ValidPrinterInfo/>");
            Response.Write("</x:Print>");
            Response.Write("</x:WorksheetOptions>");
            Response.Write("</x:ExcelWorksheet>");
            Response.Write("</x:ExcelWorksheets>");
            Response.Write("</x:ExcelWorkbook>");
            Response.Write("</xml>");
            Response.Write("<![endif]--> ");

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeInsp(Id_Plan_Vigilancia_DS, Id_Inspector).ToString();
            return View();
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelCoordAirOpe(int Id_Plan_Vigilancia_DS, string Id_Inspector)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Planificación_Anual.xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Report Data</x:Name>");
            Response.Write("<x:WorksheetOptions>");
            Response.Write("<x:Print>");
            Response.Write("<x:ValidPrinterInfo/>");
            Response.Write("</x:Print>");
            Response.Write("</x:WorksheetOptions>");
            Response.Write("</x:ExcelWorksheet>");
            Response.Write("</x:ExcelWorksheets>");
            Response.Write("</x:ExcelWorkbook>");
            Response.Write("</xml>");
            Response.Write("<![endif]--> ");

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeCoord(Id_Plan_Vigilancia_DS, Id_Inspector).ToString();
            return View();
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ReprogramadoCumplimientoAirOpe(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {

                string[] ArrayIndexGiro = Id_Giro.Split('^');

                int Id_Giros = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[1], VariablesWeb.AuthKey));
                int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[2], VariablesWeb.AuthKey));

                rpta = true;
                Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoAirOpe(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), Id_Persona_Juridica, Id_Giros, Id_Habilitacion);
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult DetalleInspeccionAirOpe(string Index = "")
        {
            string[] ArrayIndex = Index.Split('^');

            int ID_PERSONA_JURIDICA = Convert.ToInt32(ArrayIndex[0]);
            int ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(ArrayIndex[1]);
            int ID_GIRO = Convert.ToInt32(ArrayIndex[2]);
            int ID_HABILITACION = Convert.ToInt32(ArrayIndex[3]);
            int ID_TIPO_INSPECCION = Convert.ToInt32(ArrayIndex[4]);            
            int ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(ArrayIndex[7]);
            string FLAG_PROGRAMADO = ArrayIndex[5].Trim();
            string FLAG_CUMPLIDO = ArrayIndex[6].Trim();

            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGILANCIA_DS = ID_PLAN_VIGILANCIA_DS;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_GIRO = ID_GIRO;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION = ID_HABILITACION;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_PERSONA_JURIDICA = ID_PERSONA_JURIDICA;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION = ID_TIPO_INSPECCION;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS = ID_TIPO_ACTIVIDAD_DS;
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO = FLAG_PROGRAMADO;
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO = FLAG_CUMPLIDO;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_select_inspeccion_ds(o_T_Genm_Plan_Vigi_Anual_DS);


            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.XGIRO);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.XHABILITACION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.XPERSONAJURIDICA);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion.XTIPOINSPECCION);            
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS.XTIPO_ACTIVIDAD_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS.XID_PLAN_VIGILANCIA_DS);            
            
            
            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleInspeccionAirOpe", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ReprogramadoCumplimientoInspAirOpe(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {

                string[] ArrayIndexGiro = Id_Giro.Split('^');

                int Id_Giros = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[1], VariablesWeb.AuthKey));
                int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[2], VariablesWeb.AuthKey));
                int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                rpta = true;
                Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoInspAirOpe(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), Id_Persona_Juridica, Id_Giros, Id_Habilitacion, Id_Inspector);
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult DetalleInspeccionAirOpeInsp(string Index = "")
        {
            string[] ArrayIndex = Index.Split('^');

            int ID_PERSONA_JURIDICA = Convert.ToInt32(ArrayIndex[0]);
            int ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(ArrayIndex[1]);
            int ID_GIRO = Convert.ToInt32(ArrayIndex[2]);
            int ID_HABILITACION = Convert.ToInt32(ArrayIndex[3]);
            int ID_TIPO_INSPECCION = Convert.ToInt32(ArrayIndex[4]);
            int ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(ArrayIndex[7]);
            string FLAG_PROGRAMADO = ArrayIndex[5].Trim();
            string FLAG_CUMPLIDO = ArrayIndex[6].Trim();
            int ID_INSPECTOR = Convert.ToInt32(ArrayIndex[8]);

            int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGILANCIA_DS = ID_PLAN_VIGILANCIA_DS;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_GIRO = ID_GIRO;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION = ID_HABILITACION;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_PERSONA_JURIDICA = ID_PERSONA_JURIDICA;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION = ID_TIPO_INSPECCION;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS = ID_TIPO_ACTIVIDAD_DS;
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO = FLAG_PROGRAMADO;
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO = FLAG_CUMPLIDO;
            o_T_Genm_Plan_Vigi_Anual_DS.INSPECTOR_PROGRAMA = Id_Inspector;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_select_inspeccion_insp_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            if (ID_TIPO_ACTIVIDAD_DS == 881)
            {
                
                if (Convert.ToBoolean(Convert.ToInt16(FLAG_CUMPLIDO.ToString().Trim())))
                {
                    if (ID_INSPECTOR == 0)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones = o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones.Where(p => p.ID_USUARIO_REG != Id_Inspector).ToList();
                    }
                    else
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones = o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones.Where(p => p.ID_USUARIO_REG == Id_Inspector).ToList();
                    }
                }                
            }
            
            




            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.XGIRO);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.XHABILITACION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.XPERSONAJURIDICA);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion.XTIPOINSPECCION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS.XTIPO_ACTIVIDAD_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS.XID_PLAN_VIGILANCIA_DS);


            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleInspeccionAirOpe", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

    }
}
