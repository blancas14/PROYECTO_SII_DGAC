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
    public class RptVigilanciaAdminController : Controller
    {
        //
        // GET: /RptVigilanciaAdmin/
        [UserSystem]
        [HttpGet]
        public ActionResult Index()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            List<int> l_coordinaciontecnica = new List<int>();

            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => l_coordinaciontecnica.Any(cord => cord == p.ID_COORDINACION_TECNICA)).ToList();
            
            o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;

            o_BEReporteVigilancia.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            o_BEReporteVigilancia.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();

            string anio_actual = DateTime.Now.Year.ToString();

            List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();

            l_Anio = o_BEReporteVigilancia.l_T_Mae_Ano.Where(p => p.DESCRIPCION == anio_actual).ToList();

            o_BEReporteVigilancia.l_T_Mae_Ano_Idx = l_Anio[0].XANO;

            var mes_pa = DateTime.Now.Month.ToString();


            o_BEReporteVigilancia.l_T_Genm_Mes_Id_Inicio = 1;
            o_BEReporteVigilancia.l_T_Genm_Mes_Id_Fin = Convert.ToInt32(mes_pa); 


            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexInspector()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            BEReporteVigilancia Reportes = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_vigi_general(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            List<int> l_coordinaciontecnica = new List<int>();

            int cord_usuario = Convert.ToInt32( CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA,VariablesWeb.AuthKey));

            o_BEReporteVigilancia.XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

            l_coordinaciontecnica.Add(cord_usuario);


            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => l_coordinaciontecnica.Any(cord => cord == p.ID_COORDINACION_TECNICA)).ToList();

            o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;

            o_BEReporteVigilancia.l_T_Genm_Plan_Vigilancia = Reportes.l_T_Genm_Plan_Vigilancia;

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetTipoActividad(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds)
        {
            try
            {
                List<T_MAE_TIPO_ACTIVIDAD_DS> l_TMAE_TIPO_ACTIVIDAD_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                return Json(new
                {

                    rpta = true,
                    l_TMAE_TIPO_ACTIVIDAD_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_TipInpeccion_Plan_Vigi_Anual(Id_Coordinacion_Tecnica, Id_Plan_Vigi_Anual_ds)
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
        public JsonResult GetMesActividad(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds,  string Id_Tipo_Actividad_Anual_ds)
        {
            try
            {
                List<T_MAE_MES> l_TMAE_MES = new List<T_MAE_MES>();

                return Json(new
                {

                    rpta = true,
                    l_TMAE_MES = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_mes_plan_vigi_anual_ds(Id_Coordinacion_Tecnica, Id_Plan_Vigi_Anual_ds, Id_Tipo_Actividad_Anual_ds)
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
        public JsonResult GetInspector(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string Id_Mes)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_TGENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

                return Json(new
                {

                    rpta = true,
                    l_TGENM_INSPECTOR = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_inspector_plan_vigi_anual_ds(Id_Coordinacion_Tecnica, Id_Plan_Vigi_Anual_ds, Id_Tipo_Actividad_Anual_ds, Id_Mes)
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
        public JsonResult GetGiroPlanVigi(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string Id_Mes, string Id_Inspector)
        {
            try
            {
                List<T_GENM_GIRO> l_TGENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_TGENM_GIRO = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_giro_plan_vigi_anual_ds(Id_Coordinacion_Tecnica, Id_Plan_Vigi_Anual_ds, Id_Tipo_Actividad_Anual_ds, Id_Mes, Id_Inspector)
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
        public JsonResult GetHabilitacion(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string Id_Mes, string Id_Inspector, string Id_Giro)
        {
            try
            {
                List<T_GENM_HABILITACION> l_TGENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_TGENM_HABILITACION = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_hab_plan_vigi_anual_ds(Id_Coordinacion_Tecnica, Id_Plan_Vigi_Anual_ds, Id_Tipo_Actividad_Anual_ds, Id_Mes, Id_Inspector, Id_Giro)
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
        public JsonResult MostrarReportAdmin1(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_habilitacion)
        {
            int Id_Coord_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey));
            int Id_Plan_Vigi_Anu_ds = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigi_Anual_ds, VariablesWeb.AuthKey));


            int Id_Gir =0;
            if(Id_Giro.ToString().Trim().Length>0)
            {
                 Id_Gir = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey));
            }
            if(Id_habilitacion.ToString().Trim().Length==0)
            {
                Id_habilitacion = "0";
            }


            string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Report_Admin1(Id_Coord_Tecnica, Id_Plan_Vigi_Anu_ds, Id_Tipo_Actividad_Anual_ds, Id_Mes, Id_Inspector, Id_Gir, Id_habilitacion).ToString();

            return Json(new { resultado = resultado });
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
            string FLAG_CONDICION = ArrayIndex[8].Trim();
            string ID_INSPECTOR = ArrayIndex[9].Trim();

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
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO_INSPECTOR = FLAG_CONDICION; // (1 => PROGRAMADO ; 2 => CUMPLIDO)

            o_T_Genm_Plan_Vigi_Anual_DS.XID_INSPECTOR = ID_INSPECTOR;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_select_inspeccion_Admin(o_T_Genm_Plan_Vigi_Anual_DS);


            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.XGIRO);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.XHABILITACION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.XPERSONAJURIDICA);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion.XTIPOINSPECCION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS.XTIPO_ACTIVIDAD_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS.XID_PLAN_VIGILANCIA_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO_INSPECTOR = FLAG_CONDICION.ToString().Trim();

            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleInspeccionAirOpe", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }


        [UserSystem]
        [HttpGet]
        public ActionResult InspeccionNoCumplAirOpe(string Index = "")
        {
            string[] ArrayIndex = Index.Split('^');

            string XID_PERSONA_JURIDICA = ArrayIndex[0];
            string XID_PLAN_VIGILANCIA_DS = ArrayIndex[1];
            string XID_GIRO = ArrayIndex[2];
            string XID_HABILITACION = ArrayIndex[3];
            int ID_TIPO_INSPECCION = Convert.ToInt32(ArrayIndex[4]);
            string XID_MES = ArrayIndex[5].Trim();
            string XID_TIPO_ACTIVIDAD_DS = ArrayIndex[6].Trim();
            string XID_INSPECTOR = ArrayIndex[7].Trim();
            string PROGRAMADO = ArrayIndex[8].Trim();
            string CUMPLIDO = ArrayIndex[9].Trim();
            
            
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = XID_GIRO;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = XID_HABILITACION;            
            o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION = ID_TIPO_INSPECCION;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = XID_MES;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = XID_TIPO_ACTIVIDAD_DS;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_INSPECTOR = XID_INSPECTOR;
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_PLANIFICADO = PROGRAMADO;
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO = CUMPLIDO;

            //o_T_Genm_Plan_Vigi_Anual_DS.l_T_Inspecciones_No_Cumplidas = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_list_insp_x_cumplir_ds(o_T_Genm_Plan_Vigi_Anual_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.l_T_Inspecciones_No_Cumplidas = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_list_insp_pv_ds(o_T_Genm_Plan_Vigi_Anual_DS);


            if (Request.IsAjaxRequest())
            {
                return PartialView("DetInspeccionNoCumplAirOpe", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }


        [UserSystem]
        [HttpGet]
        public ActionResult ExportReportAdmin1(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_habilitacion)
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

            int Id_Coord_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey));
            int Id_Plan_Vigi_Anu_ds = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigi_Anual_ds, VariablesWeb.AuthKey));

            int Id_Gir = 0;
            if (Id_Giro.ToString().Trim().Length > 0)
            {
                Id_Gir = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey));
            }
            if (Id_habilitacion.ToString().Trim().Length == 0)
            {
                Id_habilitacion = "0";
            }

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Report_Admin1_Export(Id_Coord_Tecnica, Id_Plan_Vigi_Anu_ds, Id_Tipo_Actividad_Anual_ds, Id_Mes, Id_Inspector, Id_Gir, Id_habilitacion).ToString();

            return View();
        }


        ///////////////////////////  INSPECTOR ///////////////////

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPlanVigilanciaInspetor(string Id_Coordinacion_Tecnica, string Id_id_Inspector)
        {
            try
            {
                List<T_GENM_PLAN_VIGILANCIA_DS> l_T_GENM_PLAN_VIGILANCIA = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PLAN_VIGILANCIA_dS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_plan_vigilancia_Inspector(Id_Coordinacion_Tecnica, Id_id_Inspector)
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
        public JsonResult GetTipoActividadInspector(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_id_Inspector)
        {
            try
            {
                List<T_MAE_TIPO_ACTIVIDAD_DS> l_TMAE_TIPO_ACTIVIDAD_DS = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                return Json(new
                {

                    rpta = true,
                    l_TMAE_TIPO_ACTIVIDAD_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_TipInpeccion_Plan_Vigi_Anual_Inspec(Id_Coordinacion_Tecnica, Id_Plan_Vigi_Anual_ds, Id_id_Inspector)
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
        public JsonResult GetMesActividadInspector(string Id_Coordinacion_Tecnica, string Id_Plan_Vigi_Anual_ds, string Id_Tipo_Actividad_Anual_ds, string Id_id_Inspector)
        {
            try
            {
                List<T_MAE_MES> l_TMAE_MES = new List<T_MAE_MES>();

                return Json(new
                {

                    rpta = true,
                    l_TMAE_MES = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_mes_plan_vigi_anual_ds_inspec(Id_Coordinacion_Tecnica, Id_Plan_Vigi_Anual_ds, Id_Tipo_Actividad_Anual_ds, Id_id_Inspector)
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
        public JsonResult GetMesInsp(string Id_Plan_Vigilancia)
        {
            try
            {

                int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();

                l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes_pv(Id_Inspector, Id_Plan_Vigilancia);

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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiroPVInsp(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();
                
                var Id_Inspector = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString().Trim();

                l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_Giro_Plan_Vig(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Mes, Id_Inspector);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_GIRO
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
        public JsonResult GetHabiliPVInsp(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                
                var Id_Inspector = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString().Trim();

                l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_Hab_Plan_Vig(Id_Giro, Id_Plan_Vigilancia, Id_Mes, Id_Inspector);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_HABILITACION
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
        public ActionResult ExportToExcelAirOpePVInsp(
            string Id_Plan_Vigilancia_DS,
            string Id_Mes,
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

            var Id_Inspector = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString().Trim();


            //"0" Referencia a Multiselect Inspector
            //ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilancia(DataUtil.ObjectToIntTryParse(Id_Plan_Vigilancia_DS), Id_Persona_Juridica, DataUtil.ObjectToIntTryParse(Id_Estado_Plan_Vigilancia_DS), "0").ToString();
            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeEstado(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Estado).ToString();
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPlanVigInsp(string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Estado)
        {
            List<int> l_coordinaciontecnica = new List<int>();
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Aeronavegavilidad);
            l_coordinaciontecnica.Add((int)EnumCoordinacionTecnica.Operaciones);

            string Id_Coordinacion_Tecnica = String.Join(",", l_coordinaciontecnica.ToArray());

            var Id_Inspector = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString().Trim();

            string resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPlanVigilanciaAirOpeEstado(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion, Id_Estado).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetEstadoPVInsp(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_MAE_ESTADO_PV = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

                var Id_Inspector = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString().Trim();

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

    }
}
