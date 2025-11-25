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
    public class PlanVigilanciaReportesAvsecController : Controller
    {
        //
        // GET: /PlanVigilanciaReportesAvsec/

        [UserSystem]
        [HttpGet]
        public ActionResult Index()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();
            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_prepara_reporte();

            BEReporteVigilancia Reportes = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_vigi_general(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;
            o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;
            o_BEReporteVigilancia.l_T_Genm_Persona_Juridica_Id_String = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_empresas_avsec_report(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            o_BEReporteVigilancia.l_T_Genm_Persona_Inspector_Id_String = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_inpectores_reporte_General(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            o_BEReporteVigilancia.l_T_Genm_Plan_Vigilancia = Reportes.l_T_Genm_Plan_Vigilancia;
            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_select_coord_x_giro_habil(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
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
        public JsonResult LugarEmpGiro(string XCIUDAD)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                if (!XCIUDAD.Trim().Equals(string.Empty))
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_giro_por_lugar_avsec_Reporte(XCIUDAD.Trim().Split('^')[1], VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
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
        public JsonResult GetCiudadxReporte(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                l_T_Genm_Ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_Cumplimiento(In_Id_Plan_Vigilancia);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Ciudad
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
        public JsonResult GetCiudadxReporteInspector(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();
                int In_Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                l_T_Genm_Ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_Cumplimiento_Inspector(In_Id_Plan_Vigilancia, In_Id_Inspector);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Ciudad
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
        public JsonResult GetPersonaJuridicaxReporte(int In_Id_Plan_Vigilancia, string In_Id_Ciudad)
        {
            try
            {

                string[] ArrayIndexGiro = In_Id_Ciudad.Split('^');

                int Id_Pais = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[0], VariablesWeb.AuthKey));
                int Id_Ciudad = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[1], VariablesWeb.AuthKey));

                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_PersJur_avsec_Reporte_Cumpl(In_Id_Plan_Vigilancia, Id_Ciudad);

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
        public JsonResult GetPersonaJuridicaxReporteInspector(int In_Id_Plan_Vigilancia, string In_Id_Ciudad)
        {
            try
            {

                string[] ArrayIndexGiro = In_Id_Ciudad.Split('^');
                int In_Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                int Id_Pais = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[0], VariablesWeb.AuthKey));
                int Id_Ciudad = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexGiro[1], VariablesWeb.AuthKey));

                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_PersJur_avsec_Reporte_Cumpl_Inspector(In_Id_Plan_Vigilancia, Id_Ciudad, In_Id_Inspector);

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
        [HttpGet]
        public ActionResult ExportToExcelReporteCumplimiento(
            string Id_Plan_Vigilancia_DS,
            string Id_Persona_Juridica,
            string Id_Ciudad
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


            string Id_Session_Coordinacion_Tecnica = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);

            string XCIUDAD = string.Empty, XPAIS = string.Empty; 
            string XID_GIRO = string.Empty, XID_PERSONA_JURIDICA = string.Empty, XID_HABILITACION = string.Empty;

            string[] ArrayIndexCiudad = Id_Ciudad.Split(',');
            foreach (var obj in ArrayIndexCiudad)
            {
                XPAIS += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                XCIUDAD += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
            }
            
                if (Id_Persona_Juridica.Equals("0"))
                {
                    XID_PERSONA_JURIDICA = "0";
                    XID_GIRO = "0";
                    XID_HABILITACION = "0";

                }
                else
                {
                    string[] ArrayIndexPersonaJuridica = Id_Persona_Juridica.Split(',');


                    foreach (var obj in ArrayIndexPersonaJuridica)
                    {
                        XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                        XID_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                        XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                        
                    }
                }


                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoAvsec(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA.TrimEnd(','), XID_GIRO.TrimEnd(','), XID_HABILITACION.TrimEnd(','), XCIUDAD.TrimEnd(','), XPAIS.TrimEnd(','), Id_Session_Coordinacion_Tecnica).ToString();

            
            return View();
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
            string XID_GIRO = string.Empty, XID_PERSONA_JURIDICA = string.Empty, XID_HABILITACION = string.Empty, XID_COORDINACIONTEC_GIRO = string.Empty;



            if (Id_Persona_Juridica.Equals("0"))
            {
                XID_PERSONA_JURIDICA = "0";
                XID_GIRO = "0";
                XID_HABILITACION = "0";
                XID_COORDINACIONTEC_GIRO = "0";

            }
            else
            {
                string[] ArrayIndexPersonaJuridica = Id_Persona_Juridica.Split(',');


                foreach (var obj in ArrayIndexPersonaJuridica)
                {
                    XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }
            }

            //"0" Hace Referencia Id Inspector
            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAvsec(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA.TrimEnd(','), DataUtil.ObjectToIntTryParse(Id_Estado_Plan_Vigilancia_DS), "0", XID_GIRO.TrimEnd(','), XID_HABILITACION.TrimEnd(','), Id_Coordinacion_Tecnica).ToString();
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

            string Id_Coordinacion_Tecnica = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
             
            string XID_PERSONA_JURIDICA = "0";
            string XID_GIRO = "0";
            string XID_HABILITACION = "0";
                        

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaInspectorAvsec(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA, Id_Inspector, XID_GIRO, XID_HABILITACION, Id_Coordinacion_Tecnica).ToString();
            return View();
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ReprogramadoCumplimientoAvsec(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Ciudad)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {

                string[] ArrayIndexCiudad = Id_Ciudad.Split('^');

                int Id_Pais = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexCiudad[0], VariablesWeb.AuthKey));
                int Id_Ciudad_dato = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexCiudad[1], VariablesWeb.AuthKey));
                //int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexCiudad[2], VariablesWeb.AuthKey));

                string XID_GIRO = string.Empty, XID_PERSONA_JURIDICA = string.Empty, XID_HABILITACION = string.Empty;
                if (Id_Persona_Juridica.Equals("0"))
                {
                    XID_PERSONA_JURIDICA = "0";
                    XID_GIRO = "0";
                    XID_HABILITACION = "0";
                }
                else
                {
                    string[] ArrayIndexPersonaJuridica = Id_Persona_Juridica.Split(',');


                    foreach (var obj in ArrayIndexPersonaJuridica)
                    {
                        XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                        XID_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                        XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                    }
                }




                rpta = true;
                Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoAvsecWeb(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA.TrimEnd(','), XID_GIRO.TrimEnd(','), XID_HABILITACION.TrimEnd(','), Id_Ciudad_dato);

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
        public ActionResult DetalleInspeccionAvsec(string Index = "")
        {
            string[] ArrayIndex = Index.Split('^');

            int ID_PERSONA_JURIDICA = Convert.ToInt32(ArrayIndex[0]);
            int ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(ArrayIndex[1]);
            int ID_GIRO = Convert.ToInt32(ArrayIndex[2]);
            int ID_HABILITACION = Convert.ToInt32(ArrayIndex[3]);
            int ID_TIPO_INSPECCION = Convert.ToInt32(ArrayIndex[4]);
            int ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(ArrayIndex[7]);
            int ID_CIUDAD = Convert.ToInt32(ArrayIndex[8]);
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
            o_T_Genm_Plan_Vigi_Anual_DS.ID_CIUDAD = ID_CIUDAD;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_select_inspeccion_ds_Avsec(o_T_Genm_Plan_Vigi_Anual_DS);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.XGIRO);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.XHABILITACION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.XPERSONAJURIDICA);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion.XTIPOINSPECCION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS.XTIPO_ACTIVIDAD_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS.XID_PLAN_VIGILANCIA_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_CIUDAD = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosCiudad.XCIUDAD);

            string razon_social = o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.RAZON_SOCIAL.Trim();
            string giro = (o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.DESCRIPCION == null ? "" : o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.DESCRIPCION.Trim());
            string habilitacion = (o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.DESCRIPCION == null ? "" : o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.DESCRIPCION.Trim());


            o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.RAZON_SOCIAL = razon_social + " " + (giro.Length > 0 ? "GIRO: " + giro : "") + (habilitacion.Length > 0 ? "-" + habilitacion : "");


            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleInspeccionAvsec", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ReprogramadoCumplimientoAvsecInspector(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Ciudad)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                string[] ArrayIndexCiudad = Id_Ciudad.Split('^');

                int Id_Pais = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexCiudad[0], VariablesWeb.AuthKey));
                int Id_Ciudad_dato = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexCiudad[1], VariablesWeb.AuthKey));
                //int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndexCiudad[2], VariablesWeb.AuthKey));

                string XID_GIRO = string.Empty, XID_PERSONA_JURIDICA = string.Empty, XID_HABILITACION = string.Empty;
                if (Id_Persona_Juridica.Equals("0"))
                {
                    XID_PERSONA_JURIDICA = "0";
                    XID_GIRO = "0";
                    XID_HABILITACION = "0";
                }
                else
                {
                    string[] ArrayIndexPersonaJuridica = Id_Persona_Juridica.Split(',');


                    foreach (var obj in ArrayIndexPersonaJuridica)
                    {
                        XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                        XID_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                        XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                    }
                }




                rpta = true;
                Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaCumplimientoAvsecWebInspector(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), XID_PERSONA_JURIDICA.TrimEnd(','), XID_GIRO.TrimEnd(','), XID_HABILITACION.TrimEnd(','), Id_Ciudad_dato, Id_Inspector);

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
        public ActionResult DetalleInspeccionAvsecInspector(string Index = "")
        {
            string[] ArrayIndex = Index.Split('^');

            int ID_PERSONA_JURIDICA = Convert.ToInt32(ArrayIndex[0]);
            int ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(ArrayIndex[1]);
            int ID_GIRO = Convert.ToInt32(ArrayIndex[2]);
            int ID_HABILITACION = Convert.ToInt32(ArrayIndex[3]);
            int ID_TIPO_INSPECCION = Convert.ToInt32(ArrayIndex[4]);
            int ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(ArrayIndex[7]);
            int ID_CIUDAD = Convert.ToInt32(ArrayIndex[8]);
            string FLAG_PROGRAMADO = ArrayIndex[5].Trim();
            string FLAG_CUMPLIDO = ArrayIndex[6].Trim();
            string FLAG_CUMPLIDO_INSPECTOR = ArrayIndex[9].Trim();
            int ID_INSPECTOR = Convert.ToInt32(ArrayIndex[10]);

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
            o_T_Genm_Plan_Vigi_Anual_DS.ID_CIUDAD = ID_CIUDAD;
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO_INSPECTOR = FLAG_CUMPLIDO_INSPECTOR;
            o_T_Genm_Plan_Vigi_Anual_DS.ID_INSPECTOR = ID_INSPECTOR;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_select_inspeccion_ds_Avsec_Inspector(o_T_Genm_Plan_Vigi_Anual_DS);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.XGIRO);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.XHABILITACION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.XPERSONAJURIDICA);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion.XTIPOINSPECCION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS.XTIPO_ACTIVIDAD_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS.XID_PLAN_VIGILANCIA_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_CIUDAD = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosCiudad.XCIUDAD);

            string razon_social = o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.RAZON_SOCIAL.Trim();
            string giro = (o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.DESCRIPCION == null ? "" : o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.DESCRIPCION.Trim());
            string habilitacion = (o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.DESCRIPCION == null ? "" : o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.DESCRIPCION.Trim());


            o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.RAZON_SOCIAL = razon_social + " " + (giro.Length > 0 ? "GIRO: " + giro : "") + (habilitacion.Length > 0 ? "-" + habilitacion : "");


            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleInspeccionAvsec", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

    }
}
