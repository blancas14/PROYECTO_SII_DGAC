using Entidades;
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
    public class IndiceCumplimientoController : baseController
    {
        //
        // GET: /IndiceCumplimiento/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_lista_ct_rpt();

            return View(o_BEReporteVigilancia);
        }

        [UserSystemAttribute]
        public ActionResult IndexAir()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            int Id_CT = (int)EnumCoordinacionTecnica.Aeronavegavilidad;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_lista_ct_rpt();
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.ID_COORDINACION_TECNICA == Id_CT).ToList();
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica_Idx = CShrapEncryption.EncryptString(Id_CT.ToString(), VariablesWeb.AuthKey);

            return View(o_BEReporteVigilancia);
        }

        [UserSystemAttribute]
        public ActionResult IndexOps()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            int Id_CT = (int)EnumCoordinacionTecnica.Operaciones;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_lista_ct_rpt();
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.ID_COORDINACION_TECNICA == Id_CT).ToList();
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica_Idx = CShrapEncryption.EncryptString(Id_CT.ToString(), VariablesWeb.AuthKey);

            return View(o_BEReporteVigilancia);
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
        public JsonResult GetGiros(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_giro_ic(Id_Plan_Vigilancia)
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
        public JsonResult GetPersonaJuridica(string Id_Plan_Vigilancia, string Id_Giro)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_ic(Id_Plan_Vigilancia, Id_Giro);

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
        public JsonResult GetIndiceCumplimiento(string Id_Plan_Vigilancia, string Id_Giro, string Id_Persona_Juridica, bool flg_export = false)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                                
                rpta = true;
                Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptIndiceCumplimiento(Id_Plan_Vigilancia, Id_Giro, Id_Persona_Juridica, flg_export);
                
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult ListarCumplimiento(string Index = "")
        {
            BEIndiceCumplimiento o_Indice_Cumplimiento = new BEIndiceCumplimiento();

            string[] ArrayIndice = Index.Split('^');
            o_Indice_Cumplimiento.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndice[0].Trim(),VariablesWeb.AuthKey));
            o_Indice_Cumplimiento.ID_GIRO = Convert.ToInt32(ArrayIndice[1]);
            o_Indice_Cumplimiento.ID_PERSONA_JURIDICA = Convert.ToInt32(ArrayIndice[2]);

            o_Indice_Cumplimiento = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_rpt_det_indice_cumpli(o_Indice_Cumplimiento);

            return PartialView("ListarCumplimiento", o_Indice_Cumplimiento);
        }

        [UserSystemAttribute]
        [HttpGet]
        public ActionResult ExcelIndiceCumplimiento(string Id_Plan_Vigilancia, string Id_Giro, string Id_Persona_Juridica, bool flg_export = false)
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


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptIndiceCumplimiento(Id_Plan_Vigilancia, Id_Giro, Id_Persona_Juridica, flg_export).ToString();

            return View();
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGirosCT(string Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_giro_ct(Id_Coordinacion_Tecnica)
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
        public JsonResult GetGiroPJ(string Id_Coordinacion_Tecnica, string Id_Giro)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_giro_pj(Id_Coordinacion_Tecnica, Id_Giro);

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

        [UserSystemAttribute]
        public JsonResult VerGrafico(string Id_Coordinacion_Tecnica, string Id_Giro, string Id_Persona_Juridica)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                rpta = true;
                //Str = new T_MAE_MES_LN().getFChartsMes();
                Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().getFChartsIndiceCumplimiento(Id_Coordinacion_Tecnica, Id_Giro, Id_Persona_Juridica);
                /*
                Str.AppendLine(@"<script type=""text/javascript"">");
                Str.AppendLine(@"alert('aaaaaaaa');");
                Str.AppendLine(@"</script>");
                */

            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetGrafico(string Id_Coordinacion_Tecnica, string Id_Giro, string Id_Persona_Juridica)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<BEIndiceCumplimiento> l_Genm_Indice_Cumplimiento = new List<BEIndiceCumplimiento>();
            

            try
            {
                l_Genm_Indice_Cumplimiento = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_graf_indice_cumpli(Id_Coordinacion_Tecnica, Id_Giro, Id_Persona_Juridica);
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
                l_Genm_Indice_Cumplimiento = l_Genm_Indice_Cumplimiento
            }, JsonRequestBehavior.AllowGet);

        }

    }
}
