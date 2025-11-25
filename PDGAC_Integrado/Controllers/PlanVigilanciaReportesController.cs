using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PlanVigilanciaReportesController : Controller
    {
        [UserSystem]
        [HttpGet]
        public ActionResult Index()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();
            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_prepara_reporte();

            BEReporteVigilancia Reportes = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_vigi_general(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;
            o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;

            o_BEReporteVigilancia.l_T_Genm_Persona_Juridica_Id_String = Reportes.l_T_Genm_Persona_Juridica;
            o_BEReporteVigilancia.l_T_Genm_Persona_Inspector_Id_String = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_inpectores_reporte_General(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);

            o_BEReporteVigilancia.l_T_Genm_Plan_Vigilancia = Reportes.l_T_Genm_Plan_Vigilancia;
            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_select_coord_x_giro_habil(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();
            ViewBag.CordinacionTecnica =  Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            o_BEReporteVigilancia.l_T_Genm_Inspector_Usuario = new List<T_GENM_USUARIO>();

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult DataReporte(int Id_Coordinacion_Tecnica)
        {
            try
            {
                return Json(new
                {
                    rpta = true,
                    reporte = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_vigi_general(Id_Coordinacion_Tecnica)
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

            //"0" Referencia a Multiselect Inspector
            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilancia( DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), Id_Persona_Juridica, DataUtil.ObjectToIntTryParse(Id_Estado_Plan_Vigilancia_DS), "0").ToString();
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
            if (Id_Session_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
            {
                string XID_AERODROMO = string.Empty, XID_PERSONA_JURIDICA = string.Empty;
                if (Id_Persona_Juridica.Equals("0")) {
                    XID_PERSONA_JURIDICA = "0";
                    XID_AERODROMO = "0";
                }
                else
                {
                    string[] ArrayIndexPersonaJuridica = Id_Persona_Juridica.Split(',');
                    

                    foreach (var obj in ArrayIndexPersonaJuridica)
                    {
                        XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                        XID_AERODROMO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[3], VariablesWeb.AuthKey) + ",";
                    }
                }
                

                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoNavegacion(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA.TrimEnd(','), Id_Giro, XID_AERODROMO.TrimEnd(',')).ToString();

            }
            else
            {
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimiento(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), Id_Persona_Juridica, Id_Giro).ToString();
            }

            
            return View();
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexInspector()
        {
            
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();
            BEReporteVigilancia Reportes = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_vigi_general(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));

            o_BEReporteVigilancia.l_T_Genm_Plan_Vigilancia = Reportes.l_T_Genm_Plan_Vigilancia;
            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_select_coord_x_giro_habil(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));

            ViewBag.CordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelInspAirOpe(string Id_Plan_Vigilancia_DS)
        {

            int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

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
        public ActionResult ExportToExcelInspAirOpeMes(string Id_Plan_Vigilancia_DS, string Id_Mes)
        {

            int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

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

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeInspMes(Id_Plan_Vigilancia_DS, Id_Inspector, Id_Mes).ToString();
            return View();
        }

        [UserSystem]
        [HttpPost]
        public JsonResult DataReporteInspector(int Id_Coordinacion_Tecnica)
        {
            try
            {
                return Json(new
                {
                    rpta = true,
                    reporte = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_vigi_general_Inspector(Id_Coordinacion_Tecnica)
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
        [HttpGet]
        public ActionResult ExportToExcelInspector(
            string Id_Coordinacion_Tecnica,
            string Id_Plan_Vigilancia_DS,
            string Id_Persona_Juridica,
            string Id_Inspector,
            string Id_Estado_Plan_Vigilancia_DS
           )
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

            /*int Id_Plan_Vigilancia_DS = 1101;
            string Id_Persona_Juridica = "2,3,4,5,6,7,186,241";
            int Id_Estado_Plan_Vigilancia_DS = 881;*/

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilancia_Inspector(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), Id_Persona_Juridica, DataUtil.ObjectToIntTryParse(Id_Estado_Plan_Vigilancia_DS), Id_Inspector).ToString();
            return View();
        }

        public JsonResult GiroPersonaJuridicaReporte(string XId_Giro)
        {
            try
            {
                string[] ArrayIndex = XId_Giro.Split('^');
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                List<int> l_Giros_Aerodromo = new List<int>();
                l_Giros_Aerodromo.Add((int)EnumGiro.Id_AerodromoAutorizacion);
                l_Giros_Aerodromo.Add((int)EnumGiro.Id_AsosiacionAerodeportiva);

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_per_cer_giro_Reporte(Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey)), Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[2], VariablesWeb.AuthKey)));
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos && (l_Giros_Aerodromo.Where(p => p == Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey))).Count() > 0))
                {
                    int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey));
                    int Id_TipoAutorizacion = (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);

                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_auto(Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey)), Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[2], VariablesWeb.AuthKey)), (int)EnumAutorizacionEstado.Id_EstadoVigente, Id_TipoAutorizacion);
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_per_cer_giro_navega(Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey)), Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[2], VariablesWeb.AuthKey)));
                }
                else
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_aero(Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey)), Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[2], VariablesWeb.AuthKey)));
                }

                return Json(new
                {
                    rpta = true,
                    l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica
                }, JsonRequestBehavior.AllowGet);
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
        public JsonResult GetInspectores(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_USUARIO> l_T_Genm_Inspector_Usuario = new List<T_GENM_USUARIO>();

                l_T_Genm_Inspector_Usuario = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_insp_plan_vigilancia(In_Id_Plan_Vigilancia, In_Id_Coordinacion_Tecnica);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Inspector_Usuario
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

                int Id_Inspector = DataUtil.ObjectToIntTryParse(0);

                l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_plan_vigi_cumpl(In_Id_Plan_Vigilancia, In_Id_Coordinacion_Tecnica, Id_Inspector);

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
        public JsonResult GetPersonaJuridicaxReporte(int In_Id_Plan_Vigilancia, string In_Id_Giro)
        {
            try
            {

                string[] ArrayIndexGiro = In_Id_Giro.Split('^');

                int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[1], VariablesWeb.AuthKey));
                int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[2], VariablesWeb.AuthKey));
                int Id_Inspector = DataUtil.ObjectToIntTryParse(0);

                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_per_jur_pv_cumpli(In_Id_Plan_Vigilancia, Id_Giro, Id_Habilitacion, Id_Inspector);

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
        public JsonResult GetGiroxReporteInsp(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_plan_vigi_cumpl(In_Id_Plan_Vigilancia, In_Id_Coordinacion_Tecnica, Id_Inspector);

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
        public JsonResult GetPersonaJuridicaxReporteInsp(int In_Id_Plan_Vigilancia, string In_Id_Giro)
        {
            try
            {

                string[] ArrayIndexGiro = In_Id_Giro.Split('^');

                int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[1], VariablesWeb.AuthKey));
                int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[2], VariablesWeb.AuthKey));
                int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR); 

                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_per_jur_pv_cumpli(In_Id_Plan_Vigilancia, Id_Giro, Id_Habilitacion, Id_Inspector);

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
        public JsonResult GetMesInsp(string In_Id_Plan_Vigilancia)
        {
            try
            {
                               
                int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes_pv(Id_Inspector, In_Id_Plan_Vigilancia);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Mae_Mes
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

    }
}
