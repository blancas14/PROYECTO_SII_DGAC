using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    public class PlanVigilanciaReportesNavAerController : Controller
    {
        //
        // GET: /PlanVigilanciaReportesNavAer/
        [UserSystem]
        public ActionResult Index()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();
            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_prepara_reporte();

            BEReporteVigilancia Reportes = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_vigi_general(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;
            o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;

            o_BEReporteVigilancia.l_T_Genm_Persona_Juridica_Id_String = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_Persona_Juridica_Navegacion_Reporte();//Reportes.l_T_Genm_Persona_Juridica;
            o_BEReporteVigilancia.l_T_Genm_Persona_Inspector_Id_String = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_inpectores_reporte_General(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);

            o_BEReporteVigilancia.l_T_Genm_Plan_Vigilancia = Reportes.l_T_Genm_Plan_Vigilancia;
            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_select_coord_x_giro_habil(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();
            o_BEReporteVigilancia.l_T_Genm_Inspector = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_Vigi_Inspe_select_inspector(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            ViewBag.CordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexInspector()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();
            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_prepara_reporte();

            BEReporteVigilancia Reportes = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_vigi_general(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));

            o_BEReporteVigilancia.l_T_Genm_Persona_Inspector_Id_String = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_inpectores_reporte_General(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            o_BEReporteVigilancia.l_T_Genm_Plan_Vigilancia = Reportes.l_T_Genm_Plan_Vigilancia;
            ViewBag.CordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcel(
            string Id_Plan_Vigilancia_DS,
            string Id_Persona_Juridica,
            string Id_Estado_Plan_Vigilancia_DS
           )
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia.xls");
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

            string Id_Session_Coordinacion_Tecnica = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
            string Id_Coordinacion_Tecnica = Id_Session_Coordinacion_Tecnica;

            //NUEVO CODIGO NAVEGACION AEREA
            string XID_PERSONA_JURIDICA = string.Empty, XID_AERODROMO = string.Empty ;

            if (Id_Persona_Juridica.Equals("0"))
            {
                XID_PERSONA_JURIDICA = "0";
                XID_AERODROMO = "0";
                //XID_HABILITACION = "0";
                //XID_COORDINACIONTEC_GIRO = "0";

            }
            else
            {
                string[] ArrayIndexPersonaJuridica = Id_Persona_Juridica.Split(',');


                foreach (var obj in ArrayIndexPersonaJuridica)
                {
                    XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_AERODROMO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[3], VariablesWeb.AuthKey) + ",";
                    //XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }
            }


            //NUEVO CODIGO NAVEGACION AEREA



            //"0" Referencia a Multiselect Inspector
            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaNavegacionAerea(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA.TrimEnd(','), DataUtil.ObjectToIntTryParse(Id_Estado_Plan_Vigilancia_DS), Id_Coordinacion_Tecnica, XID_AERODROMO.TrimEnd(','), "0").ToString();
            return View();
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelReporteCumplimiento(
            string Id_Plan_Vigilancia_DS,
            string Id_Persona_Juridica,
            string Id_Giro
           )
        {



            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Cumplimiento.xls");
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


            int Id_Session_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            
                string XID_AERODROMO = string.Empty, XID_PERSONA_JURIDICA = string.Empty;
                if (Id_Persona_Juridica.Equals("0"))
                {
                    XID_PERSONA_JURIDICA = "0";
                    XID_AERODROMO = "0";
                }
                else
                {
                    string[] ArrayIndexPersonaJuridica = Id_Persona_Juridica.Split(',');


                    foreach (var obj in ArrayIndexPersonaJuridica)
                    {
                        XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                        XID_AERODROMO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    }
                }


                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoNavegacion(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA.TrimEnd(','), Id_Giro, XID_AERODROMO.TrimEnd(',')).ToString();

            


            return View();
        }


        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelReporteInspector(
            string Id_Plan_Vigilancia_DS,
            string Id_Inspector
           )
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia_Por_Inspector.xls");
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

            if (Id_Inspector.Equals("inspector"))
            {
                Id_Plan_Vigilancia_DS = CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey);
                Id_Inspector = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString();
            }
            else if (Id_Inspector.Equals("menu_inspector"))
            {
                Id_Inspector = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString();
            }


            string Id_Session_Coordinacion_Tecnica = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
            string Id_Coordinacion_Tecnica = Id_Session_Coordinacion_Tecnica;

            //NUEVO CODIGO NAVEGACION AEREA
            string XID_PERSONA_JURIDICA = "0", XID_AERODROMO = "0";
                        
            //"0" Referencia a Multiselect Inspector
            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaInspectorNavegacionAerea(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA, Id_Coordinacion_Tecnica, XID_AERODROMO, Id_Inspector).ToString();
            return View();
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiroxReporteInspector(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();
                int In_Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_plan_vigi_cumpl_Aerodro_Navegac_Inspector(In_Id_Plan_Vigilancia, In_Id_Coordinacion_Tecnica, In_Id_Inspector);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Giro
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiroxReporte(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_plan_vigi_cumpl_Aerodro_Navegac(In_Id_Plan_Vigilancia, In_Id_Coordinacion_Tecnica);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Giro
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPersonaJuridicaxReporteInspector(int In_Id_Plan_Vigilancia, string In_Id_Giro)
        {
            try
            {

                string[] ArrayIndexGiro = In_Id_Giro.Split('^');

                int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[1], VariablesWeb.AuthKey));
                int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[2], VariablesWeb.AuthKey));
                int In_Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_PersJur_Navegacion_Reporte_Cumpl_Inspector(In_Id_Plan_Vigilancia, Id_Giro, Id_Habilitacion, In_Id_Inspector);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Persona_Juridica
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPersonaJuridicaxReporte(int In_Id_Plan_Vigilancia, string In_Id_Giro)
        {
            try
            {

                string[] ArrayIndexGiro = In_Id_Giro.Split('^');

                int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[1], VariablesWeb.AuthKey));
                int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[2], VariablesWeb.AuthKey));

                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_PersJur_Aerodromo_Reporte_Cumpl_Navegacion(In_Id_Plan_Vigilancia, Id_Giro, Id_Habilitacion);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Persona_Juridica
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ReprogramadoCumplimientoNavegacion(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {

                string[] ArrayIndexGiro = Id_Giro.Split('^');

                int Id_ct_giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[0], VariablesWeb.AuthKey));
                int Id_Giros = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[1], VariablesWeb.AuthKey));
                int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[2], VariablesWeb.AuthKey));

                string XID_AERODROMO = string.Empty, XID_PERSONA_JURIDICA = string.Empty, XID_HELIPUERTO = string.Empty;
                if (Id_Persona_Juridica.Equals("0"))
                {
                    XID_PERSONA_JURIDICA = "0";
                    XID_AERODROMO = "0";
                    XID_HELIPUERTO = "0";
                }
                else
                {
                    string[] ArrayIndexPersonaJuridica = Id_Persona_Juridica.Split(',');


                    foreach (var obj in ArrayIndexPersonaJuridica)
                    {
                        XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                        XID_AERODROMO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                        XID_HELIPUERTO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                    }
                }




                rpta = true;
                Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoNavegacionWeb(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA.TrimEnd(','), Id_Giros, XID_AERODROMO.TrimEnd(','), XID_HELIPUERTO.TrimEnd(','), Id_ct_giro.ToString(), Id_Habilitacion);

                //Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoAirOpe(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), Id_Persona_Juridica, Id_Giros, Id_Habilitacion);
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult DetalleInspeccionNavegacion(string Index = "")
        {
            string[] ArrayIndex = Index.Split('^');

            int ID_PERSONA_JURIDICA = Convert.ToInt32(ArrayIndex[0]);
            int ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(ArrayIndex[1]);
            int ID_GIRO = Convert.ToInt32(ArrayIndex[2]);
            int ID_HABILITACION = Convert.ToInt32(ArrayIndex[3]);
            int ID_TIPO_INSPECCION = Convert.ToInt32(ArrayIndex[4]);
            int ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(ArrayIndex[7]);
            int ID_AERODORMO = Convert.ToInt32(ArrayIndex[8]);
            int ID_HELIPUERTO = Convert.ToInt32(ArrayIndex[9]);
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
            o_T_Genm_Plan_Vigi_Anual_DS.ID_AERODROMO = ID_AERODORMO;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_HELIPUERTO = ID_HELIPUERTO;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_select_inspeccion_ds_Aerodromo_Nav(o_T_Genm_Plan_Vigi_Anual_DS);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.XGIRO);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.XHABILITACION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.XPERSONAJURIDICA);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion.XTIPOINSPECCION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS.XTIPO_ACTIVIDAD_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS.XID_PLAN_VIGILANCIA_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosAerodromos.XAERODROMO);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosHelipuerto.XHELIPUERTO);

            string razon_social = o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.RAZON_SOCIAL.Trim();
            string Aerodromo = (o_T_Genm_Plan_Vigi_Anual_DS.datosAerodromos.DESCRIPCION == null ? "" : o_T_Genm_Plan_Vigi_Anual_DS.datosAerodromos.DESCRIPCION.Trim());
            string Helipuerto = (o_T_Genm_Plan_Vigi_Anual_DS.datosHelipuerto.DESCRIPCION == null ? "" : o_T_Genm_Plan_Vigi_Anual_DS.datosHelipuerto.DESCRIPCION.Trim());


            o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.RAZON_SOCIAL = razon_social + " " + (Aerodromo.Length > 0 ? "- AERODROMO: " + Aerodromo : "") + (Helipuerto.Length > 0 ? "- HELIPUERTO: " + Helipuerto : "");


            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleInspeccionNavegacion", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ReprogramadoCumplimientoNavegacionInspector(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Giro)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                string[] ArrayIndexGiro = Id_Giro.Split('^');

                int Id_ct_giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[0], VariablesWeb.AuthKey));
                int Id_Giros = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[1], VariablesWeb.AuthKey));
                int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[2], VariablesWeb.AuthKey));

                string XID_AERODROMO = string.Empty, XID_PERSONA_JURIDICA = string.Empty, XID_HELIPUERTO = string.Empty;
                if (Id_Persona_Juridica.Equals("0"))
                {
                    XID_PERSONA_JURIDICA = "0";
                    XID_AERODROMO = "0";
                    XID_HELIPUERTO = "0";
                }
                else
                {
                    string[] ArrayIndexPersonaJuridica = Id_Persona_Juridica.Split(',');


                    foreach (var obj in ArrayIndexPersonaJuridica)
                    {
                        XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                        XID_AERODROMO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                        XID_HELIPUERTO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                    }
                }




                rpta = true;
                Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoNavegacionWebInspector(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA.TrimEnd(','), Id_Giros, XID_AERODROMO.TrimEnd(','), XID_HELIPUERTO.TrimEnd(','), Id_ct_giro.ToString(), Id_Habilitacion, Id_Inspector);

                //Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoAirOpe(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), Id_Persona_Juridica, Id_Giros, Id_Habilitacion);
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult DetalleInspeccionNavegacionInspector(string Index = "")
        {
            string[] ArrayIndex = Index.Split('^');

            int ID_PERSONA_JURIDICA = Convert.ToInt32(ArrayIndex[0]);
            int ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(ArrayIndex[1]);
            int ID_GIRO = Convert.ToInt32(ArrayIndex[2]);
            int ID_HABILITACION = Convert.ToInt32(ArrayIndex[3]);
            int ID_TIPO_INSPECCION = Convert.ToInt32(ArrayIndex[4]);
            int ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(ArrayIndex[7]);
            int ID_AERODORMO = Convert.ToInt32(ArrayIndex[8]);
            int ID_HELIPUERTO = Convert.ToInt32(ArrayIndex[9]);
            string FLAG_PROGRAMADO = ArrayIndex[5].Trim();
            string FLAG_CUMPLIDO = ArrayIndex[6].Trim();
            string FLAG_CUMPLIDO_INSPECTOR = ArrayIndex[10].Trim();
            int ID_INSPECTOR = Convert.ToInt32(ArrayIndex[11]);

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
            o_T_Genm_Plan_Vigi_Anual_DS.ID_AERODROMO = ID_AERODORMO;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_HELIPUERTO = ID_HELIPUERTO;
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO_INSPECTOR = FLAG_CUMPLIDO_INSPECTOR;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_INSPECTOR = ID_INSPECTOR;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_select_inspeccion_ds_Aerodromo_Nav_Inspector(o_T_Genm_Plan_Vigi_Anual_DS);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.XGIRO);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.XHABILITACION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.XPERSONAJURIDICA);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion.XTIPOINSPECCION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS.XTIPO_ACTIVIDAD_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS.XID_PLAN_VIGILANCIA_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosAerodromos.XAERODROMO);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosHelipuerto.XHELIPUERTO);

            string razon_social = o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.RAZON_SOCIAL.Trim();
            string Aerodromo = (o_T_Genm_Plan_Vigi_Anual_DS.datosAerodromos.DESCRIPCION == null ? "" : o_T_Genm_Plan_Vigi_Anual_DS.datosAerodromos.DESCRIPCION.Trim());
            string Helipuerto = (o_T_Genm_Plan_Vigi_Anual_DS.datosHelipuerto.DESCRIPCION == null ? "" : o_T_Genm_Plan_Vigi_Anual_DS.datosHelipuerto.DESCRIPCION.Trim());


            o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.RAZON_SOCIAL = razon_social + " " + (Aerodromo.Length > 0 ? "- AERODROMO: " + Aerodromo : "") + (Helipuerto.Length > 0 ? "- HELIPUERTO: " + Helipuerto : "");


            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleInspeccionNavegacion", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

    }
}
