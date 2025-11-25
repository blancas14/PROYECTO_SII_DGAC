using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PlanVigilanciaRptAdminController : baseController
    {
        //
        // GET: /PlanVigilanciaRptAdmin/
        [UserSystem]
        [HttpGet]
        public ActionResult Index()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            //o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            List<int> l_coordinaciontecnica = new List<int>();

            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => l_coordinaciontecnica.Any(cord => cord == p.ID_COORDINACION_TECNICA)).ToList();

            string anio_actual = DateTime.Now.Year.ToString();

            List<T_MAE_ANO> Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            o_BEReporteVigilancia.l_T_Mae_Ano = Ano;

            List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();
            l_Anio = Ano.Where(p => p.DESCRIPCION == anio_actual).ToList();

            o_BEReporteVigilancia.l_T_Mae_Ano_Idx = l_Anio[0].XANO;

            //o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual; 

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexAdmin()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            List<int> l_coordinaciontecnica = new List<int>();

            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => !l_coordinaciontecnica.Any(cord => cord == p.ID_COORDINACION_TECNICA)).ToList();


            o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiroEmpDS(string Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                string[] array = Id_Coordinacion_Tecnica.Split(',');
                string cadena = "";
                string dato = "";
                string str_coordinacion = "";
                foreach (string clave in array)
                {
                    dato = CShrapEncryption.DecryptString(clave, VariablesWeb.AuthKey);
                    cadena = dato + ",";
                    str_coordinacion = str_coordinacion + cadena;
                }
                str_coordinacion = str_coordinacion.Substring(0, str_coordinacion.Length - 1);

                return Json(new
                {
                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp_2(str_coordinacion)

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
        public JsonResult GetPlanVigilancia(string Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_PLAN_VIGILANCIA_DS> l_T_GENM_PLAN_VIGILANCIA = new List<T_GENM_PLAN_VIGILANCIA_DS>();
                
                return Json(new
                {
                    
                    rpta = true,
                    l_T_GENM_PLAN_VIGILANCIA_dS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_plan_vigilancia(Id_Coordinacion_Tecnica)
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
        public JsonResult Get_Habilitacion_x_Giro2(string Id_Giro, string Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                //Coordinacion
                string[] array = Id_Coordinacion_Tecnica.Split(',');
                string cadena = "";
                string dato = "";
                string str_coordinacion = "";
                foreach (string clave in array)
                {
                    dato = CShrapEncryption.DecryptString(clave, VariablesWeb.AuthKey);
                    cadena = dato + ",";
                    str_coordinacion = str_coordinacion + cadena;
                }
                str_coordinacion = str_coordinacion.Substring(0, str_coordinacion.Length - 1);
                
                //Giro
                string[] arrayGiro = Id_Giro.Split(',');
                string cadenaGiro = "";
                string datoGiro = "";
                string str_Giro = "";

                if (Id_Giro.ToString().Equals("0"))
                {
                    str_Giro = "0";
                }
                else{
                    foreach (string clave in arrayGiro)
                {
                    datoGiro = CShrapEncryption.DecryptString(clave, VariablesWeb.AuthKey);
                    cadenaGiro = datoGiro + ",";
                    str_Giro = str_Giro + cadenaGiro;
                }
                str_Giro = str_Giro.Substring(0, str_Giro.Length - 1);
                }
                
                return Json(new
                {
                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_HabilitacionGiro(str_Giro, str_coordinacion)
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
        public JsonResult Get_Habilitacion_x_Giro(string Id_Giro)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                int str_Aeronavegavilidad = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
                int str_Operaciones = (int)EnumCoordinacionTecnica.Operaciones;

                string str_coordinacion = str_Aeronavegavilidad.ToString() + "," + str_Operaciones.ToString();

                return Json(new
                {
                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_HabilitacionGiro(Id_Giro, str_coordinacion)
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
        public JsonResult GetPersonaJuridicaPlanVigi(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_per_jur_vig_anual(Id_Plan_Vigilancia)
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
        public JsonResult GetPersonaJuridicaCoordinacion(string Id_Coordinacion)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_per_jur_Coordinacion(Id_Coordinacion)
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
        public JsonResult GetGiroPlanVigi(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_per_jur_vig_anual(Id_Plan_Vigilancia)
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
        public JsonResult GetInspectores(string Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_GENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

                int Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.ToString(), VariablesWeb.AuthKey));

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Coordinacion_Tecnica)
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
        public ActionResult ExportToExcelPlanAdmin(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Estado_Plan_Vigilancia_DS)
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

            int Id_Plan_Vigilancia = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
            int Id_Estado_Plan_Vigilancia = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Estado_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));
                       
            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilancia(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia), Id_Persona_Juridica, DataUtil.ObjectToIntTryParse(Id_Estado_Plan_Vigilancia), "0").ToString();
            return View();
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelRPTEmpresas(string Str_Coordinacion, string Id_Coordinacion, string Id_Persona_Juridica)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Empresas_Certificadas.xls");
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

            int In_Id_Coordinacion = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion.Trim(), VariablesWeb.AuthKey));
            string Str_Persona_Juridica = Id_Persona_Juridica.Trim();

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaEmpresas(Str_Coordinacion, In_Id_Coordinacion, Str_Persona_Juridica).ToString();
            return View();
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelInspectorGiroHab(string Id_Coordinacion_Tecnica, string Id_Inspector)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Inspectores.xls");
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

            int coordinacion = (int)EnumCoordinacionTecnica.Aeronavegavilidad;


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptInspectorGiroHab(Id_Coordinacion_Tecnica, Id_Inspector, coordinacion).ToString();
            return View();
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelInspectorGiroHab(string Id_Coordinacion_Tecnica, string Id_Inspector)
        {


            int coordinacion = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
            string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptInspectorGiroHab2(Id_Coordinacion_Tecnica, Id_Inspector, coordinacion).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelEmpresasGiroHab(string Id_Coorinacion, string Id_Giro, string Str_Habilitacion, string Id_Condicion, string Id_Anio)
        {
            //COORDINACION
            string[] array = Id_Coorinacion.Split(',');
            string cadena = "";
            string dato = "";
            string str_coordinacion = "";
            foreach (string clave in array)
            {
                dato = CShrapEncryption.DecryptString(clave, VariablesWeb.AuthKey);
                cadena = dato + ",";
                str_coordinacion = str_coordinacion + cadena;
            }
            str_coordinacion = str_coordinacion.Substring(0, str_coordinacion.Length - 1);

            //GIRO
            string[] arrayGiro = Id_Giro.Split(',');
            string cadenaGiro = "";
            string datoGiro = "";
            string str_giro = "";

            if (Id_Giro.ToString().Equals("0"))
            {
                str_giro = "0";
            }
            else
            {
                foreach (string clave in arrayGiro)
                {
                    datoGiro = CShrapEncryption.DecryptString(clave, VariablesWeb.AuthKey);
                    cadenaGiro = datoGiro + ",";
                    str_giro = str_giro + cadenaGiro;
                }
                str_giro = str_giro.Substring(0, str_giro.Length - 1);
            }


            string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Report_Emp_Gir_Hab(str_giro, Str_Habilitacion, str_coordinacion, Id_Condicion, Id_Anio).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportarToExcelEmpresasGiroHab(string Id_Coorinacion, string Id_Giro, string Str_Habilitacion, string Id_Condicion, string Id_Anio)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte Inspeccion Empresas.xls");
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


            //COORDINACION
            string[] array = Id_Coorinacion.Split(',');
            string cadena = "";
            string dato = "";
            string str_coordinacion = "";
            foreach (string clave in array)
            {
                dato = CShrapEncryption.DecryptString(clave, VariablesWeb.AuthKey);
                cadena = dato + ",";
                str_coordinacion = str_coordinacion + cadena;
            }
            str_coordinacion = str_coordinacion.Substring(0, str_coordinacion.Length - 1);

            //GIRO

            string[] arrayGiro = Id_Giro.Split(',');
            string cadenaGiro = "";
            string datoGiro = "";
            string str_giro = "";

            if (Id_Giro.ToString().ToString().Equals("0"))
            {
                str_giro = "0";
            }
            else
            {
                foreach (string clave in arrayGiro)
                {
                    datoGiro = CShrapEncryption.DecryptString(clave, VariablesWeb.AuthKey);
                    cadenaGiro = datoGiro + ",";
                    str_giro = str_giro + cadenaGiro;
                }
                str_giro = str_giro.Substring(0, str_giro.Length - 1);
            }


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Report_Emp_Gir_Hab(str_giro, Str_Habilitacion, str_coordinacion, Id_Condicion, Id_Anio).ToString();
            return View();
        }


        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiroPV(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_Giro_Plan_Vig(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Mes, Id_Inspector)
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
        public JsonResult GetHabiliPV(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_Hab_Plan_Vig(Id_Giro, Id_Plan_Vigilancia, Id_Mes, Id_Inspector)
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
        public JsonResult GetEstadoPV(string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_MAE_ESTADO_PV = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                l_T_MAE_ESTADO_PV = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_get_Estado_Plan_Vig(Id_Plan_Vigilancia, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion);

                return Json(new
                {

                    rpta = true,
                    data = l_T_MAE_ESTADO_PV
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
        public JsonResult GetMesPV(string Id_Plan_Vigilancia, string Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_MAE_MES> l_T_MAE_MES = new List<T_MAE_MES>();

                l_T_MAE_MES = new T_MAE_MES_LN().prd_get_Mes_Plan_Vig(Id_Plan_Vigilancia, Id_Coordinacion_Tecnica);

                return Json(new
                {
                    rpta = true,
                    data = l_T_MAE_MES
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
        public JsonResult GetInspectoresPA(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_USUARIO> l_T_Genm_Inspector_Usuario = new List<T_GENM_USUARIO>();

                l_T_Genm_Inspector_Usuario = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_insp_planif_anual_vigi(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Mes);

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
        [HttpGet]
        public ActionResult ExportToExcelAirOpePV(
            string Id_Plan_Vigilancia_DS,
            string Id_Mes,
            string Id_Inspector,
            string Id_Giro,
            string Id_Habilitacion,
            string Id_Estado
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

            List<int> l_coordinaciontecnica = new List<int>();
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);

            string Id_Coordinacion_Tecnica = String.Join(",", l_coordinaciontecnica.ToArray());

           
            //"0" Referencia a Multiselect Inspector            
            //ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeEstado(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Estado).ToString();
            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeEstadoPlanif(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Estado).ToString();
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPlanVig(string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Estado)
        {
            List<int> l_coordinaciontecnica = new List<int>();
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);

            string Id_Coordinacion_Tecnica = String.Join(",", l_coordinaciontecnica.ToArray());


            //string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeEstado(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Estado).ToString();
            string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeEstadoPlanif(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Estado).ToString();
            
            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetHabiliPV2(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_Hab_Plan_Vig2(Id_Giro, Id_Plan_Vigilancia, Id_Mes, Id_Inspector)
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
        public JsonResult GetTipoInspectionPV(string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_MAE_TIPO_INSPECCION> l_T_MAE_TIPO_INSPECCION_PV = new List<T_MAE_TIPO_INSPECCION>();

                return Json(new
                {

                    rpta = true,
                    l_T_MAE_TIPO_INSPECCION_PV = new T_MAE_TIPO_INSPECCION_LN().prd_get_TInspec_Plan_Vig(Id_Plan_Vigilancia, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion)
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
        public JsonResult GetEstadoPV2(string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Tipo_Inspeccion)
        {
            try
            {
                List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_MAE_ESTADO_PV = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                l_T_MAE_ESTADO_PV = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_get_Estado_Plan_Vig2(Id_Plan_Vigilancia, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Tipo_Inspeccion);

                return Json(new
                {

                    rpta = true,
                    data = l_T_MAE_ESTADO_PV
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPlanVig2(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Tip_Inspeccion, string Id_Estado)
        {
            List<int> l_coordinaciontecnica = new List<int>();
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);

            //string Id_Coordinacion_Tecnica = String.Join(",", l_coordinaciontecnica.ToArray());


            string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeEstado2(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Tip_Inspeccion, Id_Estado).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelAirOpePV2(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Tip_Inspeccion, string Id_Estado)
        {
            List<int> l_coordinaciontecnica = new List<int>();
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);


            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia por Inspecciones.xls");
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

            
            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeEstado2(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Tip_Inspeccion, Id_Estado).ToString();
            return View();


        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPlanVigilanciaRepro(string Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_PLAN_VIGILANCIA_DS> l_T_GENM_PLAN_VIGILANCIA = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PLAN_VIGILANCIA_dS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_plan_vigilancia(Id_Coordinacion_Tecnica)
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPlanVigReprog(string Id_Plan_Vigilancia_DS)
        {
            var coordinacion = VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA;
            string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaReprogramacion(Id_Plan_Vigilancia_DS, coordinacion).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelPlanVigReprog(string Id_Plan_Vigilancia_DS)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia_Reprogramaciones.xls");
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
            //ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilancia(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), Id_Persona_Juridica, DataUtil.ObjectToIntTryParse(Id_Estado_Plan_Vigilancia_DS), "0").ToString();
            var coordinacion = VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA;
            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaReprogramacion(Id_Plan_Vigilancia_DS, coordinacion).ToString();
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPVCumpliAirOpe(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector)
        {

            string resultado = "";

            if( Convert.ToInt32(Id_Tipo_Actividad) == (int)EnumTipoActividad.Id_Programada)
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAirOpe(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector).ToString();

            }
            else
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAirOpeNoPrograComplemen(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector).ToString();

            }

            
            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelCumplInspAirOpe(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector)
        {
           
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia por Inspecciones.xls");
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

            if (Convert.ToInt32(Id_Tipo_Actividad) == (int)EnumTipoActividad.Id_Programada)
            {
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAirOpeExportExcel(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector).ToString();

            }
            else
            {
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAirOpeNoPrograComplemen(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector).ToString();

            }

            return View();


        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetInspectorPrincipal(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_GENM_USUARIO> l_T_Genm_Inspector_Usuario = new List<T_GENM_USUARIO>();

                l_T_Genm_Inspector_Usuario = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_insp_tipo_emp_ds(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion);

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
        public JsonResult GetGiroPVTotal(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_Giro_PV_Total(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Mes)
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
        public JsonResult GetHabiliPVTotal(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_Hab_PV_Total(Id_Giro, Id_Plan_Vigilancia, Id_Mes)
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
        public JsonResult GetTipoActividadPV(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_MAE_TIPO_ACTIVIDAD = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                l_T_MAE_TIPO_ACTIVIDAD = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_tip_activi_pv_ds(Id_Plan_Vigilancia);

                return Json(new
                {
                    rpta = true,
                    data = l_T_MAE_TIPO_ACTIVIDAD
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
        public JsonResult GetMesesPV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad)
        {
            try
            {
                List<T_MAE_MES> l_T_MAE_MES = new List<T_MAE_MES>();

                l_T_MAE_MES = new T_MAE_MES_LN().prd_get_Meses_PV(Id_Plan_Vigilancia, Id_Tipo_Actividad);

                return Json(new
                {
                    rpta = true,
                    data = l_T_MAE_MES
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
        public JsonResult GetGiroPVigi(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_Giro_PV(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes)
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
        public JsonResult GetHabilitacionPV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro )
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_Habilita_PV(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro)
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
        public JsonResult GetInspectorPV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_GENM_USUARIO> l_T_Genm_Inspector_Usuario = new List<T_GENM_USUARIO>();

                l_T_Genm_Inspector_Usuario = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_inspector_pv_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion);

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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPVTotalizado(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion)
        {

            string resultado = "";

            if( Convert.ToInt32(Id_Tipo_Actividad_DS) == (int)EnumTipoActividad.Id_Programada)
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAirOpeTotalizado(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion).ToString();

            }
            else
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumpAirOpeNoProgComple(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion).ToString();

            }
            
            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelPVTotalAirOpe(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia por Inspecciones.xls");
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

            if (Convert.ToInt32(Id_Tipo_Actividad_DS) == (int)EnumTipoActividad.Id_Programada)
            {
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAirOpeTotalizado(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion).ToString();

            }
            else
            {
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumpAirOpeNoProgComple(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion).ToString();

            }

            return View();

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetHabilAirOpePV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_habil_air_ope_PV(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro)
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
        public JsonResult GetJuridAirOpePV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_per_juri_aero_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = l_T_GENM_PERSONA_JURIDICA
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
        public JsonResult GetInspectorAirOpePV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_inspector_air_ope_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Inspector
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPVCumpliDetAirOpeDS(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector)
        {

            List<int> l_tipo_Actividad = new List<int>();


            l_tipo_Actividad.Add((int)EnumTipoActividad.Id_Programada);
            l_tipo_Actividad.Add((int)EnumTipoActividad.Id_NoProgramada);

            string resultado = "";

            

            if (Id_Inspector.Trim().Equals(string.Empty))
            {
                Id_Inspector = "0";
            }
            if (Id_Tipo_Actividad.Trim().Equals("0"))
            {
                Id_Tipo_Actividad = String.Join(",", l_tipo_Actividad.ToArray());
            }


            resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoDetalladoAirOpeDS(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector).ToString();



            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelCumplDetAirOpeDS(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector = "0")
        {
            if (Id_Inspector.Trim().Equals(string.Empty))
            {
                Id_Inspector = "0";
            }

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia por Inspecciones.xls");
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


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoDetalladoAirOpeDS(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector).ToString();

            return View();


        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiroPVPlanifi(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_Giro_Planifi_Vig(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Mes)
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
        public JsonResult GetHabiliPVPlanifi(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_Hab_Planifi_Vig(Id_Giro, Id_Plan_Vigilancia, Id_Mes)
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
        public JsonResult GetEstadoPVPlanifi(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_MAE_ESTADO_PV = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                l_T_MAE_ESTADO_PV = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_get_Estado_Planifi_Vig(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion);

                return Json(new
                {

                    rpta = true,
                    data = l_T_MAE_ESTADO_PV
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
        public JsonResult GetInspectorAirOpePVPlanif(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Estado_Plan_Vigilancia_DS)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_insp_air_ope_pv_planif(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion, Id_Estado_Plan_Vigilancia_DS);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Inspector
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
        public JsonResult GetTipoInspectionPVPlanif(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_MAE_TIPO_INSPECCION> l_T_MAE_TIPO_INSPECCION_PV = new List<T_MAE_TIPO_INSPECCION>();

                return Json(new
                {

                    rpta = true,
                    l_T_MAE_TIPO_INSPECCION_PV = new T_MAE_TIPO_INSPECCION_LN().prd_get_tip_inspec_planif(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion)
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
        public JsonResult GetEstadoTipInspPVPlanifi(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Tipo_Inspeccion)
        {
            try
            {
                List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_MAE_ESTADO_PV = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                l_T_MAE_ESTADO_PV = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_get_Estado_Plan_Vigi(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion, Id_Tipo_Inspeccion);

                return Json(new
                {

                    rpta = true,
                    data = l_T_MAE_ESTADO_PV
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
        public JsonResult GetInspectorAirOpeTipInspPV(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Estado_Plan_Vigilancia_DS, string Id_Tipo_Inspeccion)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_air_ope_tinsp_planif(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion, Id_Estado_Plan_Vigilancia_DS, Id_Tipo_Inspeccion);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Inspector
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPlanVigxTipoInsp(string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion, string Id_Estado, string Id_Tipo_Inspeccion)
        {
            List<int> l_coordinaciontecnica = new List<int>();
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);

            string Id_Coordinacion_Tecnica = String.Join(",", l_coordinaciontecnica.ToArray());

            string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeTipInspPlanif(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Estado, Id_Tipo_Inspeccion).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelAirOpePVTipoInsp(
            string Id_Plan_Vigilancia_DS,
            string Id_Mes,
            string Id_Inspector,
            string Id_Giro,
            string Id_Habilitacion,
            string Id_Estado,
            string Id_Tipo_Inspeccion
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

            List<int> l_coordinaciontecnica = new List<int>();
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);

            string Id_Coordinacion_Tecnica = String.Join(",", l_coordinaciontecnica.ToArray());


            //"0" Referencia a Multiselect Inspector            

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeTipInspPlanif(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Estado, Id_Tipo_Inspeccion).ToString();
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelMetaPV(string Id_Anio, string Id_Coordinacion_Tecnica, string Id_Tipo_Actividad, int Id_Mes_Inicio, int Id_Mes_Fin, int Id_Tipo_Reporte = 0)
        {
                    
            string[] array = Id_Tipo_Actividad.Split(',');
            string cadena = "";
            string dato = "";
            string str_tipoactividad = "";
            string resultado = "";
            foreach (string clave in array)
            {
                dato = CShrapEncryption.DecryptString(clave, VariablesWeb.AuthKey);
                cadena = dato + ",";
                str_tipoactividad = str_tipoactividad + cadena;
            }
            str_tipoactividad = str_tipoactividad.Substring(0, str_tipoactividad.Length - 1);


            if (Id_Tipo_Reporte == 1)
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptMetaDSAPV(Id_Anio, Id_Coordinacion_Tecnica, str_tipoactividad, Id_Mes_Inicio, Id_Mes_Fin).ToString();

            } else {
                if (Id_Tipo_Reporte == 2)
                {
                    resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptMetaDSAPVMeses(Id_Anio, Id_Coordinacion_Tecnica, str_tipoactividad, Id_Mes_Inicio, Id_Mes_Fin).ToString();
                }
                else
                {
                    if (Id_Tipo_Reporte == 3)
                    {
                        resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptMetaPlanificadaDSAPV(Id_Anio, Id_Coordinacion_Tecnica, str_tipoactividad, Id_Mes_Inicio, Id_Mes_Fin).ToString();
                    }
                    else
                    {
                        resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptMetaDiaUtilDSA(Id_Anio, Id_Coordinacion_Tecnica, str_tipoactividad, Id_Mes_Inicio, Id_Mes_Fin).ToString();
                    }                        
                }
                
            }
            

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelMetaPV(string Id_Anio, string Id_Coordinacion_Tecnica, string Id_Tipo_Actividad, int Id_Mes_Inicio, int Id_Mes_Fin, int Id_Tipo_Reporte = 0)
        {
            

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia por Inspecciones.xls");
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

            string[] array = Id_Tipo_Actividad.Split(',');
            string cadena = "";
            string dato = "";
            string str_tipoactividad = "";
            foreach (string clave in array)
            {
                dato = CShrapEncryption.DecryptString(clave, VariablesWeb.AuthKey);
                cadena = dato + ",";
                str_tipoactividad = str_tipoactividad + cadena;
            }
            str_tipoactividad = str_tipoactividad.Substring(0, str_tipoactividad.Length - 1);

            if (Id_Tipo_Reporte == 1)
            {
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptMetaDSAPV(Id_Anio, Id_Coordinacion_Tecnica, str_tipoactividad, Id_Mes_Inicio, Id_Mes_Fin).ToString();

            }
            else
            {
                if (Id_Tipo_Reporte == 2)
                {
                    ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptMetaDSAPVMeses(Id_Anio, Id_Coordinacion_Tecnica, str_tipoactividad, Id_Mes_Inicio, Id_Mes_Fin).ToString();
                }
                else
                {
                    if (Id_Tipo_Reporte == 3)
                    {
                        ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptMetaPlanificadaDSAPV(Id_Anio, Id_Coordinacion_Tecnica, str_tipoactividad, Id_Mes_Inicio, Id_Mes_Fin).ToString();
                    }
                    else
                    {
                        ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptMetaDiaUtilDSA(Id_Anio, Id_Coordinacion_Tecnica, str_tipoactividad, Id_Mes_Inicio, Id_Mes_Fin).ToString();
                    }

                    
                }

            }
            
            return View();


        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelAsignaEmpresas(string Id_Coordinacion_Tecnica, string Id_Anio)
        {

            string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptAsignacionEmps(Id_Coordinacion_Tecnica, Id_Anio).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelAsignaEmpresas(string Id_Coordinacion_Tecnica, string Id_Anio)
        {


            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia por Inspecciones.xls");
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


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptAsignacionEmps(Id_Coordinacion_Tecnica, Id_Anio).ToString();

            return View();


        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPersonaJuridicaCT(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                int ct =Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(),VariablesWeb.AuthKey));

                if(ct == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_per_navega(Id_Plan_Vigilancia_DS);
                }
                else if (ct == (int)EnumCoordinacionTecnica.Aerodromos)
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_pj_aero_ct(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS);
                }
                else
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_empresas_avsec_ct(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS);
                }
                
                

                return Json(new
                {

                    rpta = true,
                    l_T_Genm_Persona_Juridica = l_T_Genm_Persona_Juridica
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
        public ActionResult ExportToExcel(string Id_CT, string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Estado_Plan_Vigilancia_DS)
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


            string Id_Coordinacion_Tecnica = CShrapEncryption.DecryptString(Id_CT.Trim(), VariablesWeb.AuthKey);

            string XID_GIRO = string.Empty, XID_PERSONA_JURIDICA = string.Empty, XID_HABILITACION = string.Empty, XID_COORDINACIONTEC_GIRO = string.Empty, XID_AERODROMO = string.Empty, XID_HELIPUERTO = string.Empty;

            int Id_PV = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS.Trim(), VariablesWeb.AuthKey));


            if( Convert.ToInt32(Id_Coordinacion_Tecnica) == (int)EnumCoordinacionTecnica.NavegacionAerea )
            {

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
                        XID_AERODROMO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[3], VariablesWeb.AuthKey) + ",";
                
                    }
                }

                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaNavegacionAerea(DataUtil.ObjectToIntTryParse(Id_PV), XID_PERSONA_JURIDICA.TrimEnd(','), DataUtil.ObjectToIntTryParse(Id_Estado_Plan_Vigilancia_DS), Id_Coordinacion_Tecnica, XID_AERODROMO.TrimEnd(','), "0").ToString();
            

            }
            else if (Convert.ToInt32(Id_Coordinacion_Tecnica) == (int)EnumCoordinacionTecnica.Aerodromos)
            {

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


                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAerodromos(DataUtil.ObjectToIntTryParse(Id_PV), XID_PERSONA_JURIDICA.TrimEnd(','), DataUtil.ObjectToIntTryParse(Id_Estado_Plan_Vigilancia_DS), Id_Coordinacion_Tecnica, XID_AERODROMO.TrimEnd(','), "0", XID_HELIPUERTO.TrimEnd(',')).ToString();
            

            }
            else
            {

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

                
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAvsec(DataUtil.ObjectToIntTryParse(Id_PV), XID_PERSONA_JURIDICA.TrimEnd(','), DataUtil.ObjectToIntTryParse(Id_Estado_Plan_Vigilancia_DS), "0", XID_GIRO.TrimEnd(','), XID_HABILITACION.TrimEnd(','), Id_Coordinacion_Tecnica).ToString();
            
            }
            
            return View();
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetInspectorRegAirOpePV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_reg_insp_air_ope_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Inspector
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPVCumpliRegAirOpe(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector)
        {

            string resultado = "";

            if (Convert.ToInt32(Id_Tipo_Actividad) == (int)EnumTipoActividad.Id_Programada)
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoRegAirOpe(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector).ToString();

            }
            else
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAirOpeNoPrograComplemen(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector).ToString();

            }


            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetTipoInspector(string Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_MAE_TIPO_INSPECTOR> l_T_MAE_TIPO_INSPECTOR = new List<T_MAE_TIPO_INSPECTOR>();

                l_T_MAE_TIPO_INSPECTOR = new T_MAE_TIPO_INSPECTOR_LN().prd_select_tipo_inspector(Id_Coordinacion_Tecnica);

                return Json(new
                {

                    rpta = true,
                    data = l_T_MAE_TIPO_INSPECTOR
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
        public JsonResult GetInspectorxTipoInspectorPV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, int Id_Tipo_Inspector)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_insp_x_tipo_inspector(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Tipo_Inspector);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Inspector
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarInspectorAirOpe(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector, string Id_Tipo_Inspector)
        {

            string resultado = "";
            string message = "";
            bool flag = false;
            try
            {
                
                if (Convert.ToInt32(Id_Tipo_Actividad) == (int)EnumTipoActividad.Id_Programada)
                {
                    resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptInspectorRegAirOpe(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector, Id_Tipo_Inspector).ToString();
                    
                }
                else
                {
                    resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAirOpeNoPrograComplemen(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector).ToString();
                    
                }
                flag = true;
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    rpta = false,
                    message = ex.Message                    
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = flag,
                message = message,
                resultado = resultado
            }, JsonRequestBehavior.AllowGet);
            
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelInspectorAirOpe(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector, string Id_Tipo_Inspector)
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

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptInspectorRegAirOpe(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Inspector, Id_Tipo_Inspector).ToString();
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelInspectorPV(string Id_Coordinacion_Tecnica, string Id_Anio)
        {

            string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptInspectorAsigPV(Id_Coordinacion_Tecnica, Id_Anio).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelInspectorPV(string Id_Coordinacion_Tecnica, string Id_Anio)
        {


            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Rpt_Inspector_PV.xls");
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


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptInspectorAsigPV(Id_Coordinacion_Tecnica, Id_Anio).ToString();

            return View();


        }

    }
}
