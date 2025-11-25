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
    public class SeguimientoInspeccionController : baseController
    {
        //
        // GET: /SeguimientoInspeccion/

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

            string airx = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            string opex = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);

            List<string> l_coordinaciontecnica = new List<string>();
            l_coordinaciontecnica.Add(airx);
            l_coordinaciontecnica.Add(opex);
            
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => l_coordinaciontecnica.Any(cord => cord == p.XCOORDINACIONTECNICA)).ToList();

            o_BEReporteVigilancia.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds();
            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia_2 = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds2();

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexAvsec()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            var air = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
            var ope = (int)EnumCoordinacionTecnica.Operaciones;
            var avsec = (int)EnumCoordinacionTecnica.AVSEC;

            string coord_avsec = CShrapEncryption.EncryptString(avsec.ToString(), VariablesWeb.AuthKey);

            ViewData["air"] = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            ViewData["ope"] = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.XCOORDINACIONTECNICA == coord_avsec).ToList();

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica_Idx = coord_avsec;

            o_BEReporteVigilancia.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            o_BEReporteVigilancia.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();

            string anio_actual = DateTime.Now.Year.ToString();

            List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();

            l_Anio = o_BEReporteVigilancia.l_T_Mae_Ano.Where(p => p.DESCRIPCION == anio_actual).ToList();

            o_BEReporteVigilancia.l_T_Mae_Ano_Idx = l_Anio[0].XANO;

            var mes_pa = DateTime.Now.Month.ToString();

            o_BEReporteVigilancia.l_T_Genm_Mes_Id_Inicio = 1;
            o_BEReporteVigilancia.l_T_Genm_Mes_Id_Fin = Convert.ToInt32(mes_pa); 

            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds();


            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexOperaciones()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            var air = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
            var ope = (int)EnumCoordinacionTecnica.Operaciones;

            ViewData["air"] = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            ViewData["ope"] = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);

            string airx = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            string opex = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);

            List<string> l_coordinaciontecnica = new List<string>();
            l_coordinaciontecnica.Add(airx);
            l_coordinaciontecnica.Add(opex);


            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => l_coordinaciontecnica.Any(cord => cord == p.XCOORDINACIONTECNICA)).ToList();
            
            o_BEReporteVigilancia.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds();

            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia_2 = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds2();

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexAeronavegabilidad()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            var air = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
            var ope = (int)EnumCoordinacionTecnica.Operaciones;

            ViewData["air"] = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            ViewData["ope"] = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);

            string airx = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            string opex = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);

            List<string> l_coordinaciontecnica = new List<string>();
            l_coordinaciontecnica.Add(airx);
            l_coordinaciontecnica.Add(opex);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => l_coordinaciontecnica.Any(cord => cord == p.XCOORDINACIONTECNICA)).ToList();

            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds();

            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds();
            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia_2 = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds2();

            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexAerodromo()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            var air = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
            var ope = (int)EnumCoordinacionTecnica.Operaciones;
            var aerodromo = (int)EnumCoordinacionTecnica.Aerodromos;

            string coord_aerodromo = CShrapEncryption.EncryptString(aerodromo.ToString(), VariablesWeb.AuthKey);

            ViewData["air"] = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            ViewData["ope"] = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.XCOORDINACIONTECNICA == coord_aerodromo).ToList();

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica_Idx = coord_aerodromo;

            o_BEReporteVigilancia.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            o_BEReporteVigilancia.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();

            string anio_actual = DateTime.Now.Year.ToString();

            List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();

            l_Anio = o_BEReporteVigilancia.l_T_Mae_Ano.Where(p => p.DESCRIPCION == anio_actual).ToList();

            o_BEReporteVigilancia.l_T_Mae_Ano_Idx = l_Anio[0].XANO;

            var mes_pa = DateTime.Now.Month.ToString();

            o_BEReporteVigilancia.l_T_Genm_Mes_Id_Inicio = 1;
            o_BEReporteVigilancia.l_T_Genm_Mes_Id_Fin = Convert.ToInt32(mes_pa); 

            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds();


            return View(o_BEReporteVigilancia);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexNavAerea()
        {

            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            o_BEReporteVigilancia.l_T_Genm_Giro = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_Get_Giro_Emp_Insp();

            var air = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
            var ope = (int)EnumCoordinacionTecnica.Operaciones;
            var nav = (int)EnumCoordinacionTecnica.NavegacionAerea;

            string coord_nav = CShrapEncryption.EncryptString(nav.ToString(), VariablesWeb.AuthKey);

            ViewData["air"] = CShrapEncryption.EncryptString(air.ToString(), VariablesWeb.AuthKey);
            ViewData["ope"] = CShrapEncryption.EncryptString(ope.ToString(), VariablesWeb.AuthKey);

            o_BEReporteVigilancia.l_T_Genm_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tipo_insp_ct((int)EnumCoordinacionTecnica.NavegacionAerea);
            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica;

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.XCOORDINACIONTECNICA == coord_nav).ToList();

            o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica_Idx = coord_nav;

            o_BEReporteVigilancia.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            o_BEReporteVigilancia.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();

            string anio_actual = DateTime.Now.Year.ToString();

            List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();

            l_Anio = o_BEReporteVigilancia.l_T_Mae_Ano.Where(p => p.DESCRIPCION == anio_actual).ToList();

            o_BEReporteVigilancia.l_T_Mae_Ano_Idx = l_Anio[0].XANO;

            var mes_pa = DateTime.Now.Month.ToString();

            o_BEReporteVigilancia.l_T_Genm_Mes_Id_Inicio = 1;
            o_BEReporteVigilancia.l_T_Genm_Mes_Id_Fin = Convert.ToInt32(mes_pa); 

            o_BEReporteVigilancia.l_T_Mae_Estado_Discrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrep_ds();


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
        public JsonResult GetTipoActividadAirOpe(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_MAE_TIPO_ACTIVIDAD = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                l_T_MAE_TIPO_ACTIVIDAD = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_tip_activi_discrep(Id_Plan_Vigilancia);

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
        public JsonResult GetPersonaJuriAirOpe(string Id_Plan_Vigilancia, string Id_Tipo_Actividad)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_per_tp_acti_insp(Id_Plan_Vigilancia, Id_Tipo_Actividad);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_PERSONA_JURIDICA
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
        public JsonResult GetPersonaJuridica(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA= new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_per_jur_insp(Id_Plan_Vigilancia);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_PERSONA_JURIDICA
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
        public JsonResult GetMesActividades(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_MAE_MES> l_T_MAE_MES = new List<T_MAE_MES>();

                l_T_MAE_MES = new T_MAE_MES_LN().prd_get_mes_actividad(Id_Plan_Vigilancia);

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
        public JsonResult GetInspectorActvidad(string Id_Plan_Vigilancia, string In_Mes)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_GENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

                l_T_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_get_inspector_actividad(Id_Plan_Vigilancia, In_Mes);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_INSPECTOR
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
        public JsonResult DiscrepanciasPV(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Coordinacion_Tecnica, string In_Numero_Oficio, int In_Tipo_Reporte, string Id_Tipo_Actividad, string Id_Estado, int Id_Tipo_Inspeccion= 0, bool Id_Chk_Estado = true)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            StringBuilder Strbase = new StringBuilder();
            try
            {
                int coordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));

                string Id_Chkbox_Estado = Convert.ToInt16(Id_Chk_Estado).ToString();

                if( coordinacion_tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || coordinacion_tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    
                    if (In_Tipo_Reporte == (int)EnumTipoReporteInspeccionPV.INSPECCION_NORMAL)
                    {
                        rpta = true;
                        Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccion(Id_Plan_Vigilancia_DS, Id_Persona_Juridica, In_Numero_Oficio, Id_Tipo_Actividad, Id_Estado, Id_Chkbox_Estado);
                    }
                    else
                    {
                        rpta = true;
                        Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccionBase(Id_Plan_Vigilancia_DS, Id_Persona_Juridica, In_Numero_Oficio, Id_Tipo_Actividad, Id_Estado, Id_Chkbox_Estado);
                    }
                }
                else if (coordinacion_tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    
                    List<int> l_Id_Persona_Juridica = new List<int>();
                    List<int> l_Id_Aerodromo = new List<int>();

                    if (Id_Persona_Juridica == "")
                    {
                        var itemValue = "0";
                        var itemValue2 = "0";

                        l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                        l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));

                    }
                    else
                    {
                        foreach (string obj in Id_Persona_Juridica.Split(','))
                        {

                            var itemValue = CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey);
                            var itemValue2 = CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey);

                            l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                            l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));


                        }
                    }
                    

                    
                    rpta = true;
                    Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccionNav(Id_Plan_Vigilancia_DS, String.Join(",", l_Id_Persona_Juridica), String.Join(",", l_Id_Aerodromo), In_Numero_Oficio, Id_Estado, Id_Chkbox_Estado, Id_Tipo_Inspeccion);
                }
                else if (coordinacion_tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    rpta = true;
                    Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccionAvsec(Id_Plan_Vigilancia_DS, Id_Persona_Juridica, In_Numero_Oficio, Id_Estado);
                }
                else if (coordinacion_tecnica == (int)EnumCoordinacionTecnica.Aerodromos)
                {
                    List<int> l_Id_Persona_Juridica = new List<int>();
                    List<int> l_Id_Aerodromo = new List<int>();
                    if (Id_Persona_Juridica == "")
                    {
                        var itemValue = "0";
                        var itemValue2 = "0";

                        l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                        l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));

                    }
                    else
                    {
                        foreach (string obj in Id_Persona_Juridica.Split(','))
                        {
                            var itemValue = CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey);
                            var itemValue2 = CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey);

                            l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                            l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));
                        }
                    }
                    

                    
                    rpta = true;
                    Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccionNavAerdro(Id_Plan_Vigilancia_DS, String.Join(",", l_Id_Persona_Juridica), String.Join(",", l_Id_Aerodromo), In_Numero_Oficio, Id_Estado, Id_Chkbox_Estado);
                }
                else 
                {
                    
                    rpta = true;
                    Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccion(Id_Plan_Vigilancia_DS, Id_Persona_Juridica, In_Numero_Oficio, Id_Tipo_Actividad, Id_Estado, Id_Chkbox_Estado);
                }
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult CalendarInspectorPV(List<string> l_T_Genm_Inspector_Id , string l_T_Genm_Mes_Idx = "", string l_T_Genm_Plan_Vigilancia_Idx = "", string ANIO = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();

            int contador = 0;

            if (l_T_Genm_Inspector_Id == null)
            {
                contador = 0;
            }
            else
            {
                contador = 1;
            }
            
            //int contador = l_T_Genm_Inspector_Id.Count();

            if (!l_T_Genm_Mes_Idx.Trim().Equals(string.Empty) && !l_T_Genm_Plan_Vigilancia_Idx.Trim().Equals(string.Empty) && !ANIO.Trim().Equals(string.Empty) && contador.Equals(1))
            {

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));


                var DES_ANIO = ANIO.Split('-')[1];

                o_Actividad.XID_PLAN_VIGILANCIA_DS = l_T_Genm_Plan_Vigilancia_Idx;
                o_Actividad.ID_MES = Convert.ToInt32(CShrapEncryption.DecryptString(l_T_Genm_Mes_Idx.Trim(), VariablesWeb.AuthKey));
                o_Actividad.DESC_ANO = DES_ANIO.Trim();
                o_Actividad.XID_INSPECTOR = String.Join(",", l_T_Genm_Inspector_Id.ToArray());

            }
            
            
            return PartialView(o_Actividad);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividadesInspector(string XID_PLAN_VIGILANCIA_DS = "", int ID_MES = 0, string XID_INSPECTOR = "")
        {
            
            List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

            if (!XID_PLAN_VIGILANCIA_DS.Trim().Equals(string.Empty) && !ID_MES.ToString().Trim().Equals(string.Empty) && !XID_INSPECTOR.Trim().Equals(string.Empty))
            {
                Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_rpt_activi_inspec_ds(XID_PLAN_VIGILANCIA_DS, ID_MES, XID_INSPECTOR);
            }
            return Json(Actividades, JsonRequestBehavior.AllowGet);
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
        public JsonResult GetCiudadPVigi( string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            try
            {
                List<T_GENM_CIUDAD> l_T_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_CIUDAD = new T_GENM_CIUDAD_LN().prd_get_pais_ciudad_ds( Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes)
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
        public JsonResult GetJuriAvsecPV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_per_avs_pv_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Giro, Id_Habilitacion);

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
        public JsonResult GetGiroAvsecPVigi(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_Giro_Avsec_PV(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Ciudad)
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
        public JsonResult GetHabilitaAvsecPV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Giro)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_Habilita_Avsec_PV(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Giro)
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
        public JsonResult GetInspectorAvsecPV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_inspector_avsec_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Giro, Id_Habilitacion);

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
        public JsonResult GetGiroNav(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_giro_nav_ds( Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes)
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
        public JsonResult GetJuridicaPVNav(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_per_juri_nav_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro);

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
        public JsonResult GetAerodromoNav(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica)
        {
            try
            {
                List<T_MAE_AERODROMO> l_T_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

                l_T_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_get_aerodromo_nav_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica);

                return Json(new
                {

                    rpta = true,
                    l_T_MAE_AERODROMO = l_T_MAE_AERODROMO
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
        public JsonResult GetInspectorNavPV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_inspector_nav_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo);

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
        public JsonResult GetHabilitaAerodroPV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_Habilita_Aerodro_PV(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro)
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
        public JsonResult GetJuridicaPVAero(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion)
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
        public JsonResult GetAerodromoPVAero(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica)
        {
            try
            {
                List<T_MAE_AERODROMO> l_T_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

                l_T_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_get_aero_PV_aerodro_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica);

                return Json(new
                {

                    rpta = true,
                    l_T_MAE_AERODROMO = l_T_MAE_AERODROMO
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
        public JsonResult GetInspectorAerodroPV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_inspector_aerodro_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Aerodromo);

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
        public JsonResult MostrarToExcelPVCumpliAvsec(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, string Id_Inspector, bool chkinspector = true)
        {

            string resultado = "";

            if (Id_Inspector.ToString().Trim().Length == 0)
            {
                Id_Inspector = "0";
            }

            if( Convert.ToInt32(Id_Tipo_Actividad) == (int)EnumTipoActividad.Id_Programada)
            {
                if (chkinspector)
                {
                    resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoPorAvsec(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Giro, Id_Habilitacion, Id_Inspector).ToString();
                }
                else
                {
                    resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAvsec(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Giro, Id_Habilitacion, Id_Inspector).ToString();
                }
                

            }
            else
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAvsecNoprogramada(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Giro, Id_Habilitacion, Id_Inspector).ToString();

            }
            
            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelCumpliAvsec(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, string Id_Inspector = "0", bool chkinspector = true)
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

            if (Id_Inspector.ToString().Trim().Length == 0)
            {
                Id_Inspector = "0";
            }

            if (Convert.ToInt32(Id_Tipo_Actividad) == (int)EnumTipoActividad.Id_Programada)
            {
                //ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAvsec(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Giro, Id_Habilitacion, Id_Inspector).ToString();
                if (chkinspector)
                {
                    ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoPorAvsec(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Giro, Id_Habilitacion, Id_Inspector).ToString();
                }
                else
                {
                    ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAvsec(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Giro, Id_Habilitacion, Id_Inspector).ToString();
                }

            }
            else
            {
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAvsecNoprogramada(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Giro, Id_Habilitacion, Id_Inspector).ToString();

            }
            
            return View();


        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPVCumpliNav(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
        {

            string resultado = "";

            if (Convert.ToInt32(Id_Tipo_Actividad) == (int)EnumTipoActividad.Id_Programada)
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoNav(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();

            }
            else
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoNavNoprogramada(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();

            }            

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelCumpliNav(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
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
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoNav(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();
            }
            else
            {
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoNavNoprogramada(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();
            }            
            
            return View();


        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelPVCumpliAerodromo(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
        {

            string resultado = "";

            if (Convert.ToInt32(Id_Tipo_Actividad) == (int)EnumTipoActividad.Id_Programada)
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAerodromo(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();

            }
            else
            {
                resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAerodromoNoprogramada(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();

            }     
            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelCumpliAerodromo(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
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
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAerodromoExcel(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();
            }
            else
            {
                ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoAerodromoNoprogramada(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();
            }    
                        
            return View();


        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetMesesCumpNav(string Id_Plan_Vigilancia, string Id_Tipo_Actividad)
        {
            try
            {
                List<T_MAE_MES> l_T_MAE_MES = new List<T_MAE_MES>();

                l_T_MAE_MES = new T_MAE_MES_LN().prd_get_mes_nav_cumpl_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad);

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
        public JsonResult GetGiroCumpNav(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_giro_nav_cumpl_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes)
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
        public JsonResult GetJuridicaCumpNav(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_nav_cumpl_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro);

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
        public JsonResult GetAerodromoCumpNav(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica)
        {
            try
            {
                List<T_MAE_AERODROMO> l_T_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

                l_T_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_get_aerod_nav_cumpl_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica);

                return Json(new
                {

                    rpta = true,
                    l_T_MAE_AERODROMO = l_T_MAE_AERODROMO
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
        public JsonResult GetInspectorCumpNav(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_inspector_nav_cumpl_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo);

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
        public JsonResult MostrarToExcelCumpliNavInsp(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
        {

            string resultado = "";

            resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoInspectorNav(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelCumpliNavInsp(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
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


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumplimientoInspectorNav(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();
            
            return View();


        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetMesesProgNav(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_MAE_MES> l_T_MAE_MES = new List<T_MAE_MES>();

                l_T_MAE_MES = new T_MAE_MES_LN().prd_get_mes_nav_prog_pv(Id_Plan_Vigilancia);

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
        public JsonResult GetGiroProgNav(string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_giro_nav_prog_pv(Id_Plan_Vigilancia, Id_Mes)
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
        public JsonResult GetJuridicaProgNav(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_nav_prog_pv(Id_Plan_Vigilancia, Id_Mes, Id_Giro);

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
        public JsonResult GetAerodromoProgNav(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica)
        {
            try
            {
                List<T_MAE_AERODROMO> l_T_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

                l_T_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_get_aerod_nav_prog_pv(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Persona_Juridica);

                return Json(new
                {

                    rpta = true,
                    l_T_MAE_AERODROMO = l_T_MAE_AERODROMO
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
        public JsonResult GetInspectorProgNav(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            try
            {
                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_inspector_nav_prog_pv(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo);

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
        public JsonResult MostrarToExcelProgNavInsp(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
        {

            string resultado = "";

            resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVProgramadaNav(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelCumpliProgInsp(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo, string Id_Inspector)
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


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVProgramadaNav(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo, Id_Inspector).ToString();

            return View();


        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPersonaJuriDiscrep(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_rpt_pj_discrepancia(Id_Plan_Vigilancia);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_PERSONA_JURIDICA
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
        public JsonResult GetGiroDiscrep(string Id_Plan_Vigilancia, string Id_Persona_Juridica)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_rpt_giro_discrepancia(Id_Plan_Vigilancia, Id_Persona_Juridica);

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
        public JsonResult GetHabilitaDiscrep(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Giro)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_rpt_habi_discrepancia(Id_Plan_Vigilancia, Id_Persona_Juridica, Id_Giro);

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
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetTipoInspDiscrep(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_MAE_TIPO_INSPECCION> l_T_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();

                l_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_rpt_tip_insp_discrepancia(Id_Plan_Vigilancia, Id_Persona_Juridica, Id_Giro, Id_Habilitacion);

                return Json(new
                {
                    rpta = true,
                    data = l_T_MAE_TIPO_INSPECCION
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
        public JsonResult RptDiscrepanciaCT(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion, string Id_Tipo_Inspeccion)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                string Plan_Vigilancia = CShrapEncryption.DecryptString(Id_Plan_Vigilancia, VariablesWeb.AuthKey);
                string Persona_Juridica = CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey);
                string Giro = CShrapEncryption.DecryptString(Id_Giro, VariablesWeb.AuthKey);


                beReporte.NOMBRE_REPORTE = "GraficosPV/rptCriticidad.rdl";
               

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PLAN_VIGILANCIA_DS", Str_Value = Plan_Vigilancia });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = Persona_Juridica });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_GIRO", Str_Value = Giro });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_HABILITACION", Str_Value = Id_Habilitacion });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_INSPECCION", Str_Value = Id_Tipo_Inspeccion });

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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPersonaJuridicaNav(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_nav_discrepancia(Id_Plan_Vigilancia);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_PERSONA_JURIDICA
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
        public JsonResult GetPersonaJuridicaAerodromo(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_aerodro_discrepancia(Id_Plan_Vigilancia);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_PERSONA_JURIDICA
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
        public ActionResult ExportToExcelDiscrepNav(string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Coordinacion_Tecnica, string In_Numero_Oficio, int In_Tipo_Reporte, string Id_Tipo_Actividad, string Id_Estado, bool Id_Chk_Estado, int Id_Tipo_Inspeccion)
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

            List<int> l_Id_Persona_Juridica = new List<int>();
            List<int> l_Id_Aerodromo = new List<int>();
            foreach (string obj in Id_Persona_Juridica.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey);

                l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));
            }

            string Id_Chkbox_Estado = Convert.ToInt16(Id_Chk_Estado).ToString();

            bool flg_logo = false;

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSeguimientoInspeccionNav(Id_Plan_Vigilancia_DS, String.Join(",", l_Id_Persona_Juridica), String.Join(",", l_Id_Aerodromo), In_Numero_Oficio, Id_Estado, Id_Chkbox_Estado, Id_Tipo_Inspeccion, flg_logo);
            
            return View();

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCiudadPVDiscrep(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_GENM_CIUDAD> l_T_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_CIUDAD = new T_GENM_CIUDAD_LN().prd_get_ciudad_discrep(Id_Plan_Vigilancia)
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
        public JsonResult GetEmpGiroAvsDiscrep(string Id_Plan_Vigilancia, string Id_Ciudad)
        {
            try
            {
                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                l_T_Genm_Giro = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_giro_discrep_avsec(Id_Plan_Vigilancia, Id_Ciudad);
                

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Giro.OrderBy(p => p.DESCRIPCION)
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
        public JsonResult GetEmpAvsDiscrep(string Id_Plan_Vigilancia, string Id_Ciudad, string Id_Giro)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_discrep_avsec(Id_Plan_Vigilancia, Id_Ciudad, Id_Giro);


                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Persona_Juridica.OrderBy(p => p.RAZON_SOCIAL)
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerDiscrepanciasRpt(string In_Id_Coordinacion = "", string In_Id_Plan_Vigilancia = "", string In_Id_Ciudad = "", string In_Id_Persona_Juridica = "", bool In_Check_Estado = true)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                if (In_Check_Estado)
                {
                    beReporte.NOMBRE_REPORTE = "Planvigilancia/rptDiscrepanciaAVSPJ.rdl";

                    List<int> l_Id_Persona_Juridica = new List<int>();

                    if (In_Id_Persona_Juridica == "0")
                    {
                        var itemValue = "0";

                        l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                    }
                    else
                    {
                        foreach (string obj in In_Id_Persona_Juridica.Split(','))
                        {
                            var itemValue = CShrapEncryption.DecryptString(obj, VariablesWeb.AuthKey);

                            l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));

                        }
                    }
                    
                    beReporte.RUTA_REPORTE = "";

                    List<BEParameter> lParameter = new List<BEParameter>();

                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PLAN_VIGILANCIA_DS", Str_Value = CShrapEncryption.DecryptString(In_Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey) });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CIUDAD", Str_Value = "0" }); 
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_RAZON_SOCIAL", Str_Value = String.Join(",", l_Id_Persona_Juridica) });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_GIRO", Str_Value = "0" });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_HABILITACION", Str_Value = "0" });
                    
                    beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);



                }
                else
                {
                    beReporte.NOMBRE_REPORTE = "Planvigilancia/rptDiscrepanciaAVS.rdl";


                    List<int> l_Id_Persona_Juridica = new List<int>();
                    List<int> l_Id_Giro = new List<int>();
                    List<int> l_Id_Habilitacion = new List<int>();

                    if (In_Id_Persona_Juridica == "0")
                    {
                        var itemValue = "0";
                        var itemValue2 = "0";
                        var itemValue3 = "0";

                        l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                        l_Id_Giro.Add(Convert.ToInt32(itemValue2));
                        l_Id_Habilitacion.Add(Convert.ToInt32(itemValue3));
                    }
                    else
                    {
                        foreach (string obj in In_Id_Persona_Juridica.Split(','))
                        {
                            var itemValue = CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey);
                            var itemValue2 = CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey);
                            var itemValue3 = CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey);

                            l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                            l_Id_Giro.Add(Convert.ToInt32(itemValue2));
                            l_Id_Habilitacion.Add(Convert.ToInt32(itemValue3));
                        }
                    }

                    


                    beReporte.RUTA_REPORTE = "";

                    List<BEParameter> lParameter = new List<BEParameter>();

                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PLAN_VIGILANCIA_DS", Str_Value = CShrapEncryption.DecryptString(In_Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey) });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CIUDAD", Str_Value = In_Id_Ciudad.Trim() }); 
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_RAZON_SOCIAL", Str_Value = String.Join(",", l_Id_Persona_Juridica) });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_GIRO", Str_Value = String.Join(",", l_Id_Giro) });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_HABILITACION", Str_Value = String.Join(",", l_Id_Habilitacion) });

                    beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

                }

                
                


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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetMesPrograma(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_MAE_MES> l_T_MAE_MES = new List<T_MAE_MES>();

                l_T_MAE_MES = new T_MAE_MES_LN().prd_get_mes_planifica(Id_Plan_Vigilancia);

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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelProgramaAvsec(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, int Id_Mes, bool Id_Estado_Sea = true)
        {

            string resultado = "";


            resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumpleProgramaAvsec(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Estado_Sea).ToString();


            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelProgramaAvsec(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, int Id_Mes, bool Id_Estado_Sea = true)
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


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVCumpleProgramaAvsec(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Mes, Id_Estado_Sea).ToString();

            return View();


        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetTipoInspeccionNav(string Id_Plan_Vigilancia, string Id_Persona_Juridica)
        {
            try
            {
                List<T_MAE_TIPO_INSPECCION> l_T_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();

                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();

                if (Id_Persona_Juridica == "0")
                {
                    l_Id_Persona_Juridica.Add(0);
                    l_Id_Aerodromo.Add(0);
                }
                else
                {
                    foreach (string obj in Id_Persona_Juridica.Split(','))
                    {
                        l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                        l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    }
                }
                

                l_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_pj_nav_tip_insp_dis(Id_Plan_Vigilancia, String.Join(",", l_Id_Persona_Juridica), String.Join(",", l_Id_Aerodromo));

                return Json(new
                {

                    rpta = true,
                    data = l_T_MAE_TIPO_INSPECCION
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
        public JsonResult InspeccionDiscrepanciaPV(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Tipo_Inspeccion, string Id_Estado, bool Id_Chk_Estado = true)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            StringBuilder Strbase = new StringBuilder();
            try
            {
                int coordinacion_tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica.Trim(), VariablesWeb.AuthKey));
                
                bool Id_Flg = false;
                string Id_Chkbox_Estado = Convert.ToInt16(Id_Chk_Estado).ToString();
                                
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();

                if (Id_Persona_Juridica == "0")
                {
                    var itemValue = "0";
                    var itemValue2 = "0";

                    l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                    l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));

                }
                else
                {
                    foreach (string obj in Id_Persona_Juridica.Split(','))
                    {

                        var itemValue = CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey);
                        var itemValue2 = CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey);

                        l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                        l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));


                    }
                }

                rpta = true;
                Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptInspeccionDiscrepanciaNav(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, String.Join(",", l_Id_Persona_Juridica), String.Join(",", l_Id_Aerodromo), Id_Tipo_Inspeccion, Id_Estado, Id_Chkbox_Estado, Id_Flg);
                
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelInspDiscrepNav(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Persona_Juridica, string Id_Tipo_Inspeccion, string Id_Estado, bool Id_Chk_Estado = true)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Inspecciones.xls");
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

            string Id_Chkbox_Estado = Convert.ToInt16(Id_Chk_Estado).ToString();
            bool Id_Flg = true;
            List<int> l_Id_Persona_Juridica = new List<int>();
            List<int> l_Id_Aerodromo = new List<int>();

            if (Id_Persona_Juridica == "0")
            {
                var itemValue = "0";
                var itemValue2 = "0";

                l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));

            }
            else
            {
                foreach (string obj in Id_Persona_Juridica.Split(','))
                {

                    var itemValue = CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey);
                    var itemValue2 = CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey);

                    l_Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                    l_Id_Aerodromo.Add(Convert.ToInt32(itemValue2));


                }
            }


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptInspeccionDiscrepanciaNav(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, String.Join(",", l_Id_Persona_Juridica), String.Join(",", l_Id_Aerodromo), Id_Tipo_Inspeccion, Id_Estado, Id_Chkbox_Estado, Id_Flg);

            return View();

        }

        [UserSystem]
        [HttpGet]
        public ActionResult DetalleInspeccionAerodromo(string Index = "")
        {
            string[] ArrayIndex = Index.Split('^');

            int ID_PERSONA_JURIDICA = Convert.ToInt32(ArrayIndex[0]);
            int ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1].Trim(),VariablesWeb.AuthKey));
            int ID_GIRO = Convert.ToInt32(ArrayIndex[2]);
            int ID_HABILITACION = Convert.ToInt32(ArrayIndex[3]);
            int ID_TIPO_INSPECCION = Convert.ToInt32(ArrayIndex[4]);
            int ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(ArrayIndex[7]);
            string FLAG_PROGRAMADO = ArrayIndex[5].Trim();
            string FLAG_CUMPLIDO = ArrayIndex[6].Trim();
            string ID_INSPECTOR = ArrayIndex[8].Trim();
            int ID_AERODROMO = Convert.ToInt32(ArrayIndex[9]);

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
            o_T_Genm_Plan_Vigi_Anual_DS.ID_AERODROMO = ID_AERODROMO;

            o_T_Genm_Plan_Vigi_Anual_DS.XID_INSPECTOR = ID_INSPECTOR;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_insp_aerodro_admin(o_T_Genm_Plan_Vigi_Anual_DS);

            /*
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosGiro.XGIRO);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion.XHABILITACION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica.XPERSONAJURIDICA);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion.XTIPOINSPECCION);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS.XTIPO_ACTIVIDAD_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS.XID_PLAN_VIGILANCIA_DS);
            o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO_INSPECTOR = FLAG_CONDICION.ToString().Trim();
            */
            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleInspeccionAerodromo", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelOficioAvsec(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS)
        {

            string resultado = "";


            resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSegOficioAvsec(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS).ToString();


            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelSegOficioAvsec(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS)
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


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptSegOficioAvsec(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS).ToString();

            return View();


        }
        
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarDiscrepanciaAvsec(string Id_Plan_Vigilancia_DS, string Id_Ciudad, string Id_Giro, string Id_Persona_Juridica)
        {

            string resultado = "";

            resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_cumpl_discrep_avsec(Id_Plan_Vigilancia_DS, Id_Ciudad, Id_Giro, Id_Persona_Juridica).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelDiscrepanciaAvsec(string Id_Plan_Vigilancia_DS, string Id_Ciudad, string Id_Giro, string Id_Persona_Juridica)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia_Dicrepancia.xls");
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

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_cumpl_discrep_avsec(Id_Plan_Vigilancia_DS, Id_Ciudad, Id_Giro, Id_Persona_Juridica).ToString();

            return View();


        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarDiscrepancia(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Estado, string Id_Persona_Juridica)
        {

            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();

            try
            {
                rpta = true;
                Str = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptDiscrepancia(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Estado, Id_Persona_Juridica);
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelDiscrepancia(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia_DS, string Id_Estado, string Id_Persona_Juridica)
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


            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptDiscrepancia(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia_DS, Id_Estado, Id_Persona_Juridica);

            return View();

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPJAirOpe(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_pv(Id_Plan_Vigilancia);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_PERSONA_JURIDICA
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
