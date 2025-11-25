using Entidades;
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
    public class RptCoordinacionTecnicaBIController : baseController
    {
        //
        // GET: /RptCoordinacionTecnicaBI/

        [UserSystem]
        [HttpGet]
        public ActionResult Index()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            
            var air = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
            var ope = (int)EnumCoordinacionTecnica.Operaciones;

            ViewData["air"] = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            ViewData["ope"] = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);


            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;
            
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
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCTPV(string Id_Ano)
        {
            try
            {
                List<T_GENM_COORDINACION_TECNICA> l_T_GENM_CT = new List<T_GENM_COORDINACION_TECNICA>();

                l_T_GENM_CT = new T_GENM_COORDINACION_TECNICA_LN().prd_get_anio_pv_ct(Id_Ano);

                return Json(new
                {
                    rpta = true,
                    data = l_T_GENM_CT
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
        public JsonResult GetCTxPV(string Id_Ano)
        {
            try
            {
                int Id_CT = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                
                List<T_GENM_COORDINACION_TECNICA> l_T_GENM_CT = new List<T_GENM_COORDINACION_TECNICA>();

                l_T_GENM_CT = new T_GENM_COORDINACION_TECNICA_LN().prd_get_anio_pv_ct(Id_Ano).Where(p => p.ID_COORDINACION_TECNICA == Id_CT).ToList();

                return Json(new
                {
                    rpta = true,
                    data = l_T_GENM_CT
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
        public JsonResult GetTipoActividadPV(string Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_MAE_TIPO_ACTIVIDAD = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                l_T_MAE_TIPO_ACTIVIDAD = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_tip_activ_ct(Id_Coordinacion_Tecnica);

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
        public JsonResult GetTipoActividadPVMeta(string Id_Coordinacion_Tecnica, string Id_Ano)
        {
            try
            {
                List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_MAE_TIPO_ACTIVIDAD = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                l_T_MAE_TIPO_ACTIVIDAD = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_activ_meta_ct(Id_Coordinacion_Tecnica, Id_Ano);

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
        
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RptBIPVAirOpe(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Inspector)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                string Coordinacion_tecnica = CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey);
                string Plan_Vigilancia = CShrapEncryption.DecryptString(Id_Plan_Vigilancia_DS, VariablesWeb.AuthKey);

                beReporte.NOMBRE_REPORTE = "GraficosPV/RptPVAirOPE.rdl";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_COORDINACION_TECNICA", Str_Value = Coordinacion_tecnica });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PLAN_VIGILANCIA", Str_Value = Plan_Vigilancia });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_GIRO", Str_Value = Id_Giro });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = Id_Persona_Juridica });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECTOR", Str_Value = Id_Inspector });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = Id_Mes });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_HABILITACION", Str_Value = Id_Habilitacion });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_ACTIVIDAD_DS", Str_Value = Id_Tipo_Actividad });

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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RptBIPVCT(string Id_Anio_PV, string Id_Coordinacion_Tecnica, string Id_Tipo_Actividad, string Id_Mes_Inicio, string Id_Mes_Fin)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                string Anio_Plan = CShrapEncryption.DecryptString(Id_Anio_PV, VariablesWeb.AuthKey);                
                string Tipo_Actividad = CShrapEncryption.DecryptString(Id_Tipo_Actividad, VariablesWeb.AuthKey);

                if ( Convert.ToInt32(Tipo_Actividad) == (int)EnumTipoActividad.Id_Programada )
                {
                    beReporte.NOMBRE_REPORTE = "GraficosPV/RptPVCT.rdl";
                }
                else{
                    beReporte.NOMBRE_REPORTE = "GraficosPV/RptPVCTCompleNoProgram.rdl";
                }
                

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANO", Str_Value = Anio_Plan });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_COORDINACION_TECNICA", Str_Value = Id_Coordinacion_Tecnica });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_ACTIVIDAD", Str_Value = Tipo_Actividad });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_MES_INICIO", Str_Value = Id_Mes_Inicio });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_MES_FIN", Str_Value = Id_Mes_Fin });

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
