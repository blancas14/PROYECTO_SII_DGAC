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
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PlanVigilanciaDetalleMesController : Controller
    {
        [UserSystem]
        public ActionResult Index(string XID_PLAN_VIGILANCIA_DS = "")
        {
            if (XID_PLAN_VIGILANCIA_DS.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            //ViewBag.ListGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_select_coord_x_giro_habil(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            List<T_GENM_GIRO> l_T_Genm_Giro = new T_GEND_ACTIVIDAD_DS_LN().prd_select_coord_x_giro_habil(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListGiro = l_T_Genm_Giro;
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            o_PlanVigilanciaDS.XGIRO = l_T_Genm_Giro.Select(x => x.XGIRO).ToList();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);
        }
        /* AGREGADO */
        
        [UserSystem]
        public ActionResult IndexAirOpe(string XID_PLAN_VIGILANCIA_DS = "")
        {
            if (XID_PLAN_VIGILANCIA_DS.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            ViewBag.ListPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_air_ope_cord_tec_inter(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);            
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);
        }

        /* AGREGADO */
        [UserSystem]
        public ActionResult IndexAerodromo(string XID_PLAN_VIGILANCIA_DS = "")
        {
            if (XID_PLAN_VIGILANCIA_DS.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            ViewBag.ListGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_select_coord_x_giro_habil(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();
            ViewBag.ListaAerodromo = new List<T_MAE_AERODROMO>();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);
        }

        [UserSystem]
        public ActionResult IndexAvsec(string XID_PLAN_VIGILANCIA_DS = "")
        {
            if (XID_PLAN_VIGILANCIA_DS.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();
            ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);
        }

        [UserSystem]
        public ActionResult IndexInstorAvsec(string XID_PLAN_VIGILANCIA_DS = "")
        {
            var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

            if (XID_PLAN_VIGILANCIA_DS.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);
            //ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds_insp(XID_INSPECTOR, o_PlanVigilanciaDS.XID_ANO);

            return View(o_PlanVigilanciaDS);
        }

        [UserSystem]
        public ActionResult CalendarIndex(List<string> XGIRO, List<string> ID_PERSONA_JURIDICA, int ID_MES = 0, string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_ANO = "", string DESCRIPCION_ANO = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {                
                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());
                
                List<int> l_Id_Giro = new List<int>();
                List<int> l_Id_Habilitacion = new List<int>();
                foreach (string objg in XGIRO)
                {
                    l_Id_Giro.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Habilitacion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[2], VariablesWeb.AuthKey)));
                }
                o_Actividad.XID_GIROS = String.Join(",", l_Id_Giro.ToArray());
                o_Actividad.XID_HABILITACIONES = String.Join(",", l_Id_Habilitacion.ToArray()); 

                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();                
                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));                    
                }

                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }
            else
            {
                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();
                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }

                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }
            

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult CalendarIndexAerodromo(List<string> XGIRO, List<string> ID_PERSONA_JURIDICA, List<string> XAERODROMO, int ID_MES = 0, string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_ANO = "", string DESCRIPCION_ANO = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.DESC_ANO = DESCRIPCION_ANO;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;

            List<int> l_Id_Persona_Juridica = new List<int>();
            List<int> l_Id_Aerodromo = new List<int>();
            List<int> l_Id_Helipuerto = new List<int>();

            foreach (string obj in ID_PERSONA_JURIDICA)
            {
                l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
            }

            if (XAERODROMO != null)
            {
                foreach (string obj in XAERODROMO)
                {
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }
            }
            else
            {
                l_Id_Aerodromo.Add(0);
                l_Id_Helipuerto.Add(0);
            }

            o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
            o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
            o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());

            ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult CalendarIndexAvsec(List<string> XPERSONAJURIDICA, string XCIUDAD, int ID_MES = 0, string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_ANO = "", string DESCRIPCION_ANO = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.DESC_ANO = DESCRIPCION_ANO;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_GIRO = "";
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;

            o_Actividad.XID_PERSONA_JURIDICA = "";
            o_Actividad.XID_AERODROMO = "";
            o_Actividad.XID_HELIPUERTO = "";

            o_Actividad.XCIUDAD = CShrapEncryption.DecryptString(XCIUDAD.Split('^')[1].ToString(), VariablesWeb.AuthKey);
            o_Actividad.XID_PERSONA_JURIDICA = "";

            foreach (string obj in XPERSONAJURIDICA)
            {
                o_Actividad.XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey) + ",";
                o_Actividad.XID_GIRO += CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey) + ",";
                o_Actividad.XID_HABILITACION += CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey) + ",";
                o_Actividad.XID_COORDINACIONTEC_GIRO += CShrapEncryption.DecryptString(obj.Split('^')[3], VariablesWeb.AuthKey) + ",";
            }

            o_Actividad.XID_PERSONA_JURIDICA = o_Actividad.XID_PERSONA_JURIDICA.TrimEnd(',');
            o_Actividad.XID_GIRO = o_Actividad.XID_GIRO.TrimEnd(',');
            o_Actividad.XID_HABILITACION = o_Actividad.XID_HABILITACION.TrimEnd(',');
            o_Actividad.XID_COORDINACIONTEC_GIRO = o_Actividad.XID_COORDINACIONTEC_GIRO.TrimEnd(',');

            ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult CalendarIndexInstorAvsec(List<string> XPERSONAJURIDICA, string XCIUDAD, int ID_MES = 0, string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_ANO = "", string DESCRIPCION_ANO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.DESC_ANO = DESCRIPCION_ANO;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_GIRO = "";
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;

            o_Actividad.XID_PERSONA_JURIDICA = "";
            o_Actividad.XID_AERODROMO = "";
            o_Actividad.XID_HELIPUERTO = "";

            o_Actividad.XCIUDAD = CShrapEncryption.DecryptString(XCIUDAD.Split('^')[1].ToString(), VariablesWeb.AuthKey);
            o_Actividad.XID_PERSONA_JURIDICA = "";

            foreach (string obj in XPERSONAJURIDICA)
            {
                o_Actividad.XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey) + ",";
                o_Actividad.XID_GIRO += CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey) + ",";
                o_Actividad.XID_HABILITACION += CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey) + ",";
                o_Actividad.XID_COORDINACIONTEC_GIRO += CShrapEncryption.DecryptString(obj.Split('^')[3], VariablesWeb.AuthKey) + ",";
            }

            o_Actividad.XID_PERSONA_JURIDICA = o_Actividad.XID_PERSONA_JURIDICA.TrimEnd(',');
            o_Actividad.XID_GIRO = o_Actividad.XID_GIRO.TrimEnd(',');
            o_Actividad.XID_HABILITACION = o_Actividad.XID_HABILITACION.TrimEnd(',');
            o_Actividad.XID_COORDINACIONTEC_GIRO = o_Actividad.XID_COORDINACIONTEC_GIRO.TrimEnd(',');

            ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
            ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();

            return PartialView(o_Actividad);
        }

        /**/
        [UserSystem]
        public ActionResult AddInspeccionesPlanVigiProgramadasAerodromos(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;//CShrapEncryption.EncryptString(XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey);
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);

            return PartialView(o_Actividad);
        }
        [UserSystem]
        public ActionResult AddInspeccionesPlanVigiProgramadasAvsec(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XCIUDAD = "", string XID_HABILITACION = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_giro_por_lugar_avsec_a(CShrapEncryption.EncryptString(XCIUDAD, VariablesWeb.AuthKey), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACION); //CShrapEncryption.EncryptString(XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey);            
            //new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_giro_por_lugar_avsec_a(CShrapEncryption.EncryptString(XCIUDAD, VariablesWeb.AuthKey), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACION);
            o_Actividad.XID_AERODROMO = DataUtil.ObjectToStringTryParse("0");
            o_Actividad.XID_HELIPUERTO = DataUtil.ObjectToStringTryParse("0"); 
            o_Actividad.XCIUDAD = XCIUDAD;
            o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);

            return PartialView(o_Actividad);
        }
        /**/
        [UserSystem]
        public ActionResult AddInspeccionesPlanVigiProgramadas(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);            
            
            return PartialView(o_Actividad);
        }
        /**/
        [UserSystem]
        public ActionResult AddInspeccionesPlanVigiProgramadasAirOpe(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            //o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
            o_Actividad.XID_GIROS = XID_GIROS;
            o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;
           

            return PartialView(o_Actividad);
        }
        /**/

        [UserSystem]
        public ActionResult AddInspCumplProgramadasAirOpe(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            //o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
            o_Actividad.XID_GIROS = XID_GIROS;
            o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;


            return PartialView(o_Actividad);
        }

        /**/
        [UserSystem]
        public ActionResult GetInspeccionesPlanVigiProgramadasAerodromos(string XID_PERSONA_JURIDICA_AERO = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO_PERSONA_JURIDICA = "")
        {
            var XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            var ID_GIRO = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey)));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));
            int ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO, VariablesWeb.AuthKey));
            int ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_AERODROMO_PERSONA_JURIDICA.Split('^')[1], VariablesWeb.AuthKey));
            int ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_AERODROMO_PERSONA_JURIDICA.Split('^')[2], VariablesWeb.AuthKey));

            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_plan_vigilancia(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_lista_instor_responsables(ID_PERSONA_JURIDICA, XID_ANO, ID_MES, XID_COORDINACION_TECNICA);

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult GetInspeccionesPlanVigiProgramadasAvsec(string XID_PERSONA_JURIDICA_AERO = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XCIUDAD = "")
        {
            var XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            var ID_GIRO = (XID_PERSONA_JURIDICA_AERO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey)));
            var ID_HABILITACION = (XID_PERSONA_JURIDICA_AERO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey)));
            int ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
            int ID_AERODROMO = DataUtil.ObjectToIntTryParse("0");
            int ID_HELIPUERTO = DataUtil.ObjectToIntTryParse("0");
            var ID_CIUDAD = (XCIUDAD.Trim() == "" ? 0 : Convert.ToInt32(XCIUDAD));
            string XIdCiudad = CShrapEncryption.EncryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey);

            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tip_ins_x_plan_vig_avsec(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_CIUDAD, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_lista_instor_respons_avsec(ID_PERSONA_JURIDICA, XID_ANO, ID_MES, XID_COORDINACION_TECNICA, XIdCiudad, ID_GIRO, ID_HABILITACION);

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
        }

        /**/
        [UserSystem]
        public ActionResult GetInspeccionesPlanVigiProgramadas(string XID_PERSONA_JURIDICA_AERO = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0)
        {
            var XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            var ID_GIRO = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey)));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));
            int ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
            int ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey));
            int ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey));

            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_plan_vigilancia(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_lista_instor_responsables(ID_PERSONA_JURIDICA, XID_ANO, ID_MES, XID_COORDINACION_TECNICA);

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        public ActionResult GetInspeccionesPlanVigiProgramadasAirOpe(string XID_PERSONA_JURIDICA_AERO = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0)
        {
            var XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            var ID_GIRO = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey)));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));
            int ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
            int ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey));
            int ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey));
            int ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            //List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_plan_vigilancia(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tip_insp_x_pv_air_ope(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO, ID_USUARIO);
            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_list_insp_resp_air_ope(ID_PERSONA_JURIDICA, XID_ANO, ID_MES, XID_COORDINACION_TECNICA, ID_GIRO, ID_HABILITACION);

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult GetInspecCumpliProgramadasAirOpe(string XID_PERSONA_JURIDICA_AERO = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0)
        {
            var XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            var ID_GIRO = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey)));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));
            int ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
            int ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey));
            int ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey));
            int ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_plan_vigilancia(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);            
            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_list_insp_resp_air_ope(ID_PERSONA_JURIDICA, XID_ANO, ID_MES, XID_COORDINACION_TECNICA, ID_GIRO, ID_HABILITACION);

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
        }

        /**/
        [UserSystem]
        public ActionResult AddOtroServicio(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_MAE_TIPO_ACTIVIDAD_DS = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_otro_servicio_x_coord(XID_COORDINACION_TECNICA);
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey)));
            o_Actividad.ID_PERSONA_JURIDICA = 1;
            o_Actividad.XID_GIRO = XID_GIRO.Split(',')[0];

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult AddOtroServicioAvsec(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XID_HABILITACION = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_MAE_TIPO_ACTIVIDAD_DS = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_otro_servicio_x_coord(XID_COORDINACION_TECNICA);
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey)));
            o_Actividad.ID_PERSONA_JURIDICA = 1;
            o_Actividad.XID_GIRO = XID_GIRO.Split(',')[0];
            o_Actividad.XID_HABILITACION = XID_HABILITACION.Split(',')[0];
            o_Actividad.XCIUDAD = DataUtil.ObjectToStringTryParse("0");  

            return PartialView(o_Actividad);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividadesAerodromo(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();
            List<int> Id_Tipo_Inspeccion_Base = new List<int>();
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionBase);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMA);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMAE);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCITM);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac1);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac2);

            foreach (var item in XID_GIRO.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                Id_Giros.Add(Convert.ToInt32(itemValue));
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }

            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_base_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, 0, String.Join(",", Id_Habilitacion), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, String.Join(",", Id_Tipo_Inspeccion_Base), XID_AERODROMO, XID_HELIPUERTO);
            }
            else
            {
                Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_ds_aero(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, 0, 0, String.Join(",", Id_Habilitacion), XID_AERODROMO, XID_HELIPUERTO);
            }

            return Json(Actividades, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividades(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();
            /*List<int> Id_Tipo_Inspeccion_Base = new List<int>();
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionBase);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMA);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMAE);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCITM);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac1);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac2);
            */

            string valorTipoInspeccion = string.Join(", ", Enum.GetValues(typeof(EnumTipoInspeccion))
                                                    .Cast<EnumTipoInspeccion>()
                                                    .Select(v => ((int)v).ToString()));

            

            foreach (var item in XID_GIRO.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                Id_Giros.Add(Convert.ToInt32(itemValue));
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }

            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                //Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_base_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, 0, String.Join(",", Id_Habilitacion), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, (int)EnumTipoInspeccion.IdInspeccionBase, XID_AERODROMO, XID_HELIPUERTO);
                Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_base_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, 0, String.Join(",", Id_Habilitacion), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, valorTipoInspeccion, XID_AERODROMO, XID_HELIPUERTO);                
            }
            else
            {
                Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, 0, 0, String.Join(",", Id_Habilitacion), XID_AERODROMO, XID_HELIPUERTO);
            }

            return Json(Actividades, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividadesAvsec(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_HABILITACION = "", string XCIUDAD = "")
        {
            List<T_GEND_ACTIVIDAD_DS> Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_avsec_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XID_GIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, 0, XID_HABILITACION, XCIUDAD);

            return Json(Actividades, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividadesInstorAvsec(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_HABILITACION = "", string XCIUDAD = "")
        {

            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            List<T_GEND_ACTIVIDAD_DS> Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_avsec_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XID_GIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, XID_HABILITACION, XCIUDAD);

            return Json(Actividades, JsonRequestBehavior.AllowGet);
        }


        [UserSystem]
        public ActionResult CalendarActividad(string XID_ACTIVIDAD_DS)
        {
            T_GEND_ACTIVIDAD_DS Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_get_actividad_ds(XID_ACTIVIDAD_DS);

            Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));



            if (Enum.IsDefined(typeof(EnumTipoInspeccion), Actividad.ID_TIPO_INSPECCION) && DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Actividad.XID_INSPECTOR, VariablesWeb.AuthKey)) == 0)
            {
                ViewBag.flgRegistroBase = true;

                List<T_GENM_INSPECTOR> objInspectoresCoordinacion = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                ViewBag.listInspectorResponsable = objInspectoresCoordinacion;

            }
            else
            {
                ViewBag.flgRegistroBase = false;
            }

            return PartialView(Actividad);
        }
        
        public bool ValidarCalendarActividad(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ModelState.Clear();

            int cargo = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));

            if (o_Actividad.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.AVSEC )
            {
                if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)
                {

                }
                else if ((o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4 || o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3) && o_Actividad.MOTIVO.Trim() == "")
                {
                    ModelState.AddModelError("MOTIVO", "El campo Motivo es obligatorio.");
                }
                else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)
                {
                    if (o_Actividad.ID_INSPECTOR == 0)
                    {
                        ModelState.AddModelError("ID_INSPECTOR", "El campo Inspector es obligatorio.");
                    }
                    if (o_Actividad.XFECHA_INICIO == "")
                    {
                        ModelState.AddModelError("XFECHA_INICIO", "El campo Fecha Inicio es obligatorio.");
                    }

                    if (o_Actividad.XFECHA_FIN == "")
                    {
                        ModelState.AddModelError("XFECHA_FIN", "El campo Fecha Fin es obligatorio.");
                    }
                }

                return ModelState.IsValid;
            }
            else if (o_Actividad.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.NavegacionAerea)
            {
                if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)
                {

                }
                else if ((o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4 || o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3) && o_Actividad.MOTIVO.Trim() == "")
                {
                    ModelState.AddModelError("MOTIVO", "El campo Motivo es obligatorio.");
                }
                else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)
                {
                    

                    if (cargo == (int)EnumCargoTrabajador.Id_Coordinador_Tecnico)
                    {
                        if (o_Actividad.ID_INSPECTOR == 0)
                        {
                            ModelState.AddModelError("ID_INSPECTOR", "El campo Inspector es obligatorio.");
                        }
                    }                    
                    
                    if (o_Actividad.XFECHA_INICIO == "")
                    {
                        ModelState.AddModelError("XFECHA_INICIO", "El campo Fecha Inicio es obligatorio.");
                    }

                    if (o_Actividad.XFECHA_FIN == "")
                    {
                        ModelState.AddModelError("XFECHA_FIN", "El campo Fecha Fin es obligatorio.");
                    }
                }

                return ModelState.IsValid;
            }
            else if (o_Actividad.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.Aeronavegavilidad || o_Actividad.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.Operaciones)
            {
                int ID_INSPECCION_BASE = (int)EnumTipoInspeccion.IdInspeccionBase;
                int ID_INSPECCION_BASE_CIAC = (int)EnumTipoInspeccion.IdInspeccionCiac;
                int ID_INSPECCION_BASE_OMA = (int)EnumTipoInspeccion.IdInspeccionOMA;
                int ID_INSPECCION_BAS_OMAE = (int)EnumTipoInspeccion.IdInspeccionOMAE;
                int ID_INSPECCION_BASE_CITM = (int)EnumTipoInspeccion.IdInspeccionCITM;
                int ID_INSPECCION_BASE_CIAC1 = (int)EnumTipoInspeccion.IdInspeccionCiac1;
                int ID_INSPECCION_BASE_CIAC2 = (int)EnumTipoInspeccion.IdInspeccionCiac2;

                if (ID_INSPECCION_BASE == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BASE_CIAC == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BASE_OMA == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BAS_OMAE == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BASE_CITM == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BASE_CIAC1 == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BASE_CIAC2 == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) )
                {
                    if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)
                    {

                    }
                    else if ((o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4 || o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3) && o_Actividad.MOTIVO.Trim() == "")
                    {
                        ModelState.AddModelError("MOTIVO", "El campo Motivo es obligatorio.");
                    }
                    else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)
                    {
                        if (cargo == (int)EnumCargoTrabajador.Id_Coordinador_Tecnico)
                        {
                            if (o_Actividad.ID_INSPECTOR == 0)
                            {
                                ModelState.AddModelError("ID_INSPECTOR", "El campo Inspector es obligatorio.");
                            }
                        }  
                        
                        if (o_Actividad.XFECHA_INICIO == "")
                        {
                            ModelState.AddModelError("XFECHA_INICIO", "El campo Fecha Inicio es obligatorio.");
                        }

                        if (o_Actividad.XFECHA_FIN == "")
                        {
                            ModelState.AddModelError("XFECHA_FIN", "El campo Fecha Fin es obligatorio.");
                        }
                    }

                    return ModelState.IsValid;
                }
                else
                {
                    if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)
                    {

                    }
                    else if ((o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4 || o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3) && o_Actividad.MOTIVO.Trim() == "")
                    {
                        ModelState.AddModelError("MOTIVO", "El campo Motivo es obligatorio.");
                    }
                    else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)
                    {
                        if (o_Actividad.XFECHA_INICIO == "")
                        {
                            ModelState.AddModelError("XFECHA_INICIO", "El campo Fecha Inicio es obligatorio.");
                        }

                        if (o_Actividad.XFECHA_FIN == "")
                        {
                            ModelState.AddModelError("XFECHA_FIN", "El campo Fecha Fin es obligatorio.");
                        }
                    }

                    return ModelState.IsValid;
                }


                
            }
            else
            {
                if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)
                {

                }
                else if ((o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4 || o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3) && o_Actividad.MOTIVO.Trim() == "")
                {
                    ModelState.AddModelError("MOTIVO", "El campo Motivo es obligatorio.");
                }
                else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)
                {
                    if (o_Actividad.XFECHA_INICIO == "")
                    {
                        ModelState.AddModelError("XFECHA_INICIO", "El campo Fecha Inicio es obligatorio.");
                    }

                    if (o_Actividad.XFECHA_FIN == "")
                    {
                        ModelState.AddModelError("XFECHA_FIN", "El campo Fecha Fin es obligatorio.");
                    }
                }

                return ModelState.IsValid;
            }

            
        }

        [UserSystem]
        public ActionResult SaveActividad(string XID_ACTIVIDAD_DS, int ID_ESTADO_ACTIVIDAD_DS, string MOTIVO = "", string XFECHA_INICIO = "", string XFECHA_FIN = "", int INSPECTOR = 0, string COLABORADOR = "0")
        {
            int Coordinacion_Tecnica_Id = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ACTIVIDAD_DS, VariablesWeb.AuthKey));
            o_Actividad.ID_ESTADO_ACTIVIDAD_DS = ID_ESTADO_ACTIVIDAD_DS;

            o_Actividad.ID_COORDINACION_TECNICA = Coordinacion_Tecnica_Id;

            o_Actividad.ID_CARGO = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO.Trim(), VariablesWeb.AuthKey));
            o_Actividad.MOTIVO = MOTIVO;
            o_Actividad.XFECHA_INICIO = XFECHA_INICIO;
            o_Actividad.XFECHA_FIN = XFECHA_FIN;
            o_Actividad.FEC_ACT = Variables.FechaHoy;
            o_Actividad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            T_GEND_ACTIVIDAD_DS Actividad_TIPO_INSPECCION = new T_GEND_ACTIVIDAD_DS_LN().prd_get_actividad_ds(XID_ACTIVIDAD_DS);
            var Tipo_Inspecciones = Actividad_TIPO_INSPECCION.ID_TIPO_INSPECCION;

            o_Actividad.ID_TIPO_INSPECCION = Tipo_Inspecciones;
            
            int ID_INSPECCION_BASE = (int)EnumTipoInspeccion.IdInspeccionBase;
            int ID_INSPECCION_BASE_CIAC = (int)EnumTipoInspeccion.IdInspeccionCiac;
            int ID_INSPECCION_BASE_OMA = (int)EnumTipoInspeccion.IdInspeccionOMA;
            int ID_INSPECCION_BAS_OMAE = (int)EnumTipoInspeccion.IdInspeccionOMAE;
            int ID_INSPECCION_BASE_CITM = (int)EnumTipoInspeccion.IdInspeccionCITM;
            int ID_INSPECCION_BASE_CIAC1 = (int)EnumTipoInspeccion.IdInspeccionCiac1;
            int ID_INSPECCION_BASE_CIAC2 = (int)EnumTipoInspeccion.IdInspeccionCiac2;


            if (Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.AVSEC )
            {
                o_Actividad.ID_INSPECTOR = INSPECTOR;
                o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
            }
            else if (Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.Operaciones )
            {
                if (ID_INSPECCION_BASE == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BASE_CIAC == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BASE_OMA == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BAS_OMAE == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BASE_CITM == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BASE_CIAC1 == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BASE_CIAC2 == Convert.ToInt32(Tipo_Inspecciones))
                {
                    o_Actividad.ID_INSPECTOR = INSPECTOR;
                    o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
                }
                else
                {
                    o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
                }
            }
            else if (Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.NavegacionAerea)
            {
                if (o_Actividad.ID_CARGO == (int)EnumCargoTrabajador.Id_Inspector)
                {
                    o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
                }else
                {
                    o_Actividad.ID_INSPECTOR = INSPECTOR;
                    o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
                }
            }
            else
            {
                o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
            }
            
            var valido = ValidarCalendarActividad(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.AVSEC || Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.NavegacionAerea)
                    {
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_save_actividad_avsec_ds(o_Actividad);
                    }
                    else
                    {
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_save_actividad_ds(o_Actividad);
                    }
                    
                    try
                    {
                        #region Envio de Correo Electronico

                        if (Convert.ToBoolean(result["flag"]))
                        {
                            if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)//Aprobado
                            {
                                #region Acciones Aprobadas
                                int IdCargo = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
                                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                                CCorreo mail = new CCorreo();

                                if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if(IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aerodromos)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_avsec_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_avsec_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }


                                
                                #endregion
                            }
                            else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)//Reprogramado
                            {
                                string ACTIVIDAD_NEW = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_actividad_reprog(o_Actividad.ID_ACTIVIDAD_DS);
                                                                
                                XID_ACTIVIDAD_DS = ACTIVIDAD_NEW;
                                
                                #region Acciones Reprogramadas
                                int IdCargo = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
                                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                                CCorreo mail = new CCorreo();

                                if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aerodromos)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else
                                {
                                    //AVSEC
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_avsec_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_avsec_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }

                                
                                #endregion
                            }
                            else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4)//Desaprobado
                            {
                                #region Acciones Desaprobadas
                                int IdCargo = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
                                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                                CCorreo mail = new CCorreo();

                                if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aerodromos)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_avsec_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_avsec_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }

                                
                                #endregion
                            }
                        }
                        else
                        {
                            lista.Add("*", result["message"]);
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        #endregion
                    }
                    catch (Exception e)
                    {
                        lista.Add("*", "No se pudieron enviar los correos");
                        return Json(new
                        {
                            rpta = valido,
                            errores = lista,
                            url = Url.Action("Index")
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboHabilitacion(int ID_GIRO = 0)
        {
            List<T_GENM_HABILITACION> Habilitaciones = new T_GENM_HABILITACION_LN().prd_get_habilitacion_x_giro(ID_GIRO);

            return Json(new { T_GENM_HABILITACION = Habilitaciones }, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public JsonResult DetalleCertificacionCoordinadorAerodromo(string XEMPRESA = "")
        {
            List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

            if (!XEMPRESA.Equals(string.Empty))
            {
                string varEmpresa = string.Empty;

                foreach (var obj in XEMPRESA.Split(','))
                {
                    varEmpresa += CShrapEncryption.DecryptString(obj, VariablesWeb.AuthKey) + ",";
                }

                l_T_Mae_Aerodromo = new T_GENM_GIRO_LN().prd_sel_per_aero_helip_ae(0, 0, varEmpresa.TrimEnd(','));
            }

            return Json(new { l_T_Mae_Aerodromo = l_T_Mae_Aerodromo }, JsonRequestBehavior.AllowGet);
        }
        /**/

        [UserSystem]
        [AjaxOnly]
        public JsonResult DetalleCertificacionInspectorAerodromo(string XID_PLAN_VIGILANCIA_DS = "", string XEMPRESA = "")
        {
            List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

            if (!XEMPRESA.Equals(string.Empty))
            {
                string varEmpresa = string.Empty;
                int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                foreach (var obj in XEMPRESA.Split(','))
                {
                    varEmpresa += CShrapEncryption.DecryptString(obj, VariablesWeb.AuthKey) + ",";
                }

                l_T_Mae_Aerodromo = new T_GENM_GIRO_LN().prd_sel_insp_aero_helip_ae(Id_Inspector, XID_PLAN_VIGILANCIA_DS, varEmpresa.TrimEnd(','));
            }

            return Json(new { l_T_Mae_Aerodromo = l_T_Mae_Aerodromo }, JsonRequestBehavior.AllowGet);
        }


        /**/
        [UserSystem]
        [AjaxOnly]
        public JsonResult AerodromosPersonaJuridica(string XID_GIRO = "", string XID_PERSONA_JURIDICA_AERO = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, string XAERODROMO = "", string XHELIPUERTO = "")
        {
            List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();
            List<T_MAE_TIPO_INSPECCION> TiposInsp = new List<T_MAE_TIPO_INSPECCION>();
            List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();
            XAERODROMO = (XAERODROMO.Trim().Equals(string.Empty)) ? "0" : XAERODROMO.Trim();
            XHELIPUERTO = (XHELIPUERTO.Trim().Equals(string.Empty)) ? "0" : XHELIPUERTO.Trim();
            string datoVacio = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);

            if (!XID_PERSONA_JURIDICA_AERO.Equals(string.Empty))
            {
                string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

                int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));

                int IdPersonaJuridica = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Trim(), VariablesWeb.AuthKey));

                Inspectores = new T_GENM_INSPECTOR_LN().prd_lista_instor_responsables(IdPersonaJuridica, XID_ANO, ID_MES, XID_COORDINACION_TECNICA);

                string[] arrayAerodromo = XAERODROMO.Split(',');
                string[] arrayHelipuerto = XHELIPUERTO.Split(',');

                if ((Array.IndexOf(arrayAerodromo, "0") >= 0) && (Array.IndexOf(arrayHelipuerto, "0") >= 0))
                {
                    l_T_Mae_Aerodromo.Add(new T_MAE_AERODROMO() { XAERODROMO = XID_PERSONA_JURIDICA_AERO + "^" + datoVacio + "^" + datoVacio, DESCRIPCION = "SIN AERODROMO" });
                }

                foreach (var obj in new T_GENM_GIRO_LN().prd_sel_per_aerodromo_helip_ae(0, 0, IdPersonaJuridica, XAERODROMO, XHELIPUERTO))
                {
                    l_T_Mae_Aerodromo.Add(new T_MAE_AERODROMO() { XAERODROMO = obj.XAERODROMO, DESCRIPCION = obj.DESCRIPCION });
                }
            }

            return Json(new { T_GENM_INSPECTOR = Inspectores, l_T_Mae_Aerodromo = l_T_Mae_Aerodromo }, JsonRequestBehavior.AllowGet);
        }
        /**/
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaAerodromo(string XGIRO = "")
        {
            List<T_GENM_PERSONA_JURIDICA> PersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<int> l_Giros_AerodromoAutorizacion = new List<int>();
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AerodromoAutorizacion);
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AsosiacionAerodeportiva);

            if (XGIRO != "")
            {
                List<int> Id_Giros = new List<int>();
                List<int> Id_Habilitacion = new List<int>();

                foreach (var item in XGIRO.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                    var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                    Id_Giros.Add(Convert.ToInt32(itemValue));
                    Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
                }

                if ((Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos) && Id_Giros.Where(p => p == (int)EnumGiro.Id_AerodromoAutorizacion || p == (int)EnumGiro.Id_AsosiacionAerodeportiva).Count() > 0)
                {
                    List<int> Id_Autorizaciones = new List<int>();
                    if (Id_Giros.Where(p => p == (int)EnumGiro.Id_AerodromoAutorizacion).Count() > 0)
                    {
                        Id_Autorizaciones.Add((int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto);
                    }

                    if (Id_Giros.Where(p => p == (int)EnumGiro.Id_AsosiacionAerodeportiva).Count() > 0)
                    {
                        Id_Autorizaciones.Add((int)EnumTipoAutorizacion.Id_Aeroclubes);
                    }

                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_auto_ae(Id_Giros, Id_Habilitacion, (int)EnumAutorizacionEstado.Id_EstadoVigente, string.Join(",", Id_Autorizaciones.ToArray()));
                }
                else
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_aero_aero(Id_Giros, Id_Habilitacion);
                }
            }

            return Json(new { T_GENM_PERSONA_JURIDICA = PersonaJuridica }, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridica(string XGIRO = "")
        {
            List<T_GENM_PERSONA_JURIDICA> PersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<int> l_Giros_AerodromoAutorizacion = new List<int>();
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AerodromoAutorizacion);
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AsosiacionAerodeportiva);

            if (XGIRO != "")
            {
                List<int> Id_Giros = new List<int>();
                List<int> Id_Habilitacion = new List<int>();

                foreach (var item in XGIRO.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                    var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                    Id_Giros.Add(Convert.ToInt32(itemValue));
                    Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
                }

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro(Id_Giros, Id_Habilitacion);
                }
                else if ((Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos) && Id_Giros.Where(p => p == (int)EnumGiro.Id_AerodromoAutorizacion || p == (int)EnumGiro.Id_AsosiacionAerodeportiva).Count() > 0)
                {
                    List<int> Id_Autorizaciones = new List<int>();
                    if (Id_Giros.Where(p => p == (int)EnumGiro.Id_AerodromoAutorizacion).Count() > 0)
                    {
                        Id_Autorizaciones.Add((int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto);
                    }

                    if (Id_Giros.Where(p => p == (int)EnumGiro.Id_AsosiacionAerodeportiva).Count() > 0)
                    {
                        Id_Autorizaciones.Add((int)EnumTipoAutorizacion.Id_Aeroclubes);
                    }

                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_auto(Id_Giros, Id_Habilitacion, (int)EnumAutorizacionEstado.Id_EstadoVigente, string.Join(",", Id_Autorizaciones.ToArray()));
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_nav(Id_Giros, Id_Habilitacion);
                }
                else
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_aero(Id_Giros, Id_Habilitacion);
                }
            }

            return Json(new { T_GENM_PERSONA_JURIDICA = PersonaJuridica }, JsonRequestBehavior.AllowGet);
        }
        /**/
        /* Agregado  */
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaAirOpe(string XID_PERSONA_JURIDICA = "")
        {
            List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));



            if (XID_PERSONA_JURIDICA != "")
            {               
                List<int> Id_Persona_Juridica = new List<int>();

                foreach (var item in XID_PERSONA_JURIDICA.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey);

                    Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                }

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                {
                    Giros = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_list_giro_habi_per_j(Id_Coordinacion_Tecnica, Id_Persona_Juridica);

                    foreach (var obj in new T_GEND_ACTIVIDAD_DS_LN().prd_sel_list_gir_hab_pj_int(Id_Coordinacion_Tecnica, Id_Persona_Juridica) )
                    {
                        Giros.Add(obj);
                    }
                }
            }

            return Json(new { T_GENM_GIRO = Giros }, JsonRequestBehavior.AllowGet);
        }
        /**/

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaXGiroAerodromo(string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            List<T_GENM_PERSONA_JURIDICA> PersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();
            string dato = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
            int Id_Coordinacion_Tecnica = Convert.ToInt32(dato);

            List<int> l_Giros_AerodromoAutorizacion = new List<int>();
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AerodromoAutorizacion);
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AsosiacionAerodeportiva);

            if (XID_GIRO != "")
            {
                int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey), 10);
                int ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));

                if ((Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos) && (l_Giros_AerodromoAutorizacion.Where(p => p == ID_GIRO).Count() > 0))
                {
                    int Id_TipoAutorizacion = (ID_GIRO == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_giro_auto_hab_aero(ID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION, (int)EnumAutorizacionEstado.Id_EstadoVigente, Id_TipoAutorizacion);

                }
                else
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_giro_hab_aero(ID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION);
                }
            }

            return Json(new { T_GENM_PERSONA_JURIDICA = PersonaJuridica }, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaXGiro(string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            List<T_GENM_PERSONA_JURIDICA> PersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();
            string dato = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
            int Id_Coordinacion_Tecnica = Convert.ToInt32(dato);

            List<int> l_Giros_AerodromoAutorizacion = new List<int>();
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AerodromoAutorizacion);
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AsosiacionAerodeportiva);

            if (XID_GIRO != "")
            {
                int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey), 10);
                int ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro(ID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION);
                }
                else if ((Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos) && (l_Giros_AerodromoAutorizacion.Where(p => p == ID_GIRO).Count() > 0))
                {
                    int Id_TipoAutorizacion = (ID_GIRO == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro2_auto(ID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION, XID_AERODROMO, (int)EnumAutorizacionEstado.Id_EstadoVigente, Id_TipoAutorizacion, XID_HELIPUERTO);

                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_nav(ID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION, XID_AERODROMO);
                }
                else
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro2_ae(ID_GIRO, XID_PERSONA_JURIDICA, ID_HABILITACION, XID_AERODROMO, XID_HELIPUERTO);
                }
            }

            return Json(new { T_GENM_PERSONA_JURIDICA = PersonaJuridica }, JsonRequestBehavior.AllowGet);
        }
        /*AGREGADO*/
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaXGiroAirOpe(string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XID_HABILITACIONES = "")
        {
            List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));


            if (XID_PERSONA_JURIDICA != "")
            {               
                int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                {
                    Giros = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_giro_habi_x_perj(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACIONES);

                    foreach (var obj in new T_GEND_ACTIVIDAD_DS_LN().prd_sel_giro_hab_pj_int(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACIONES))
                    {
                        Giros.Add(obj);
                    }

                }

            }

            return Json(new { T_GENM_GIRO = Giros }, JsonRequestBehavior.AllowGet);

        }
        /*AGREGADO*/
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboInspectorResponsable(int ID_PERSONA_JURIDICA = 0, string XID_ANO = "", int ID_MES = 0)
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_lista_instor_responsables(ID_PERSONA_JURIDICA, XID_ANO, ID_MES, XID_COORDINACION_TECNICA);

            return Json(new { T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult addVacacion(string XID_GIRO, string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;

            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.ID_TIPO_ACTIVIDAD_DS = 903;
            o_Actividad.XID_GIRO = XID_GIRO.Split(',')[0];
            o_Actividad.ID_PERSONA_JURIDICA = 1;
            o_Actividad.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey)));
            //o_Actividad.FECHA_INICIO = new DateTime(Convert.ToInt32(DESC_ANO), ID_MES, 1);
            //o_Actividad.FECHA_FIN = o_Actividad.FECHA_INICIO.Value.AddMonths(1).AddDays(-1);

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult addVacacionAvsec(string XID_GIRO, string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XID_HABILITACION = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;

            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.ID_TIPO_ACTIVIDAD_DS = 903;
            o_Actividad.XID_GIRO = XID_GIRO.Split(',')[0];
            o_Actividad.ID_PERSONA_JURIDICA = 1;
            o_Actividad.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey)));
            o_Actividad.XCIUDAD = DataUtil.ObjectToStringTryParse("0");
            o_Actividad.XID_HABILITACION = XID_HABILITACION.Split(',')[0];
            //o_Actividad.FECHA_INICIO = new DateTime(Convert.ToInt32(DESC_ANO), ID_MES, 1);
            //o_Actividad.FECHA_FIN = o_Actividad.FECHA_INICIO.Value.AddMonths(1).AddDays(-1);

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult SaveOtroServicioAvsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            var valido = TryUpdateModel<T_GEND_ACTIVIDAD_DS>(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (o_Actividad.ID_ACTIVIDAD_DS.ToString() == Variables.ValorFalso)
                    {
                        o_Actividad.FEC_REG = Variables.FechaHoy;
                        o_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_otro_servi_avsec(o_Actividad);
                    }
                    else
                    {
                        // update otro servicio 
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult SaveOtroServicio(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            var valido = TryUpdateModel<T_GEND_ACTIVIDAD_DS>(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (o_Actividad.ID_ACTIVIDAD_DS.ToString() == Variables.ValorFalso)
                    {
                        o_Actividad.FEC_REG = Variables.FechaHoy;
                        o_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_otro_servicio(o_Actividad);
                    }
                    else
                    {
                        // update otro servicio 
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult AddOrdenInspeccion(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            o_Actividad.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();
            //o_Actividad.FECHA_INICIO = new DateTime(Convert.ToInt32(DESC_ANO), ID_MES, 1);
            //o_Actividad.FECHA_FIN = o_Actividad.FECHA_INICIO.Value.AddMonths(1).AddDays(-1);

            return PartialView(o_Actividad);
        }
        /* AGREGADO */
        [UserSystem]
        public ActionResult AddOrdenInspeccionAirOpe(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
            o_Actividad.T_MAE_TIPO_LUGAR_DS = o_Actividad.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero).ToList();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            //o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
            //o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            //o_Actividad.XID_GIRO = XID_GIRO;
            o_Actividad.XID_GIROS = XID_GIROS;
            o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            o_Actividad.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();           
            //o_Actividad.FECHA_INICIO = new DateTime(Convert.ToInt32(DESC_ANO), ID_MES, 1);
            //o_Actividad.FECHA_FIN = o_Actividad.FECHA_INICIO.Value.AddMonths(1).AddDays(-1);

            return PartialView(o_Actividad);
        }
        /* AGREGADO */
        [UserSystem]
        public ActionResult AddOrdenInspeccionAerodromo(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            o_Actividad.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();
            //o_Actividad.FECHA_INICIO = new DateTime(Convert.ToInt32(DESC_ANO), ID_MES, 1);
            //o_Actividad.FECHA_FIN = o_Actividad.FECHA_INICIO.Value.AddMonths(1).AddDays(-1);

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult AddOrdenInspeccionAvsec(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "",string XID_HABILITACION = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XCIUDAD = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_activi_avsec_ds();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_giro_por_lugar_avsec_a(CShrapEncryption.EncryptString(XCIUDAD, VariablesWeb.AuthKey), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACION); //List<T_GENM_GIRO>(); //new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XCIUDAD = XCIUDAD;
            o_Actividad.XID_GIRO = XID_GIRO;
            o_Actividad.XID_HABILITACION = XID_HABILITACION;
            o_Actividad.T_MAE_TIPO_LUGAR_DS = o_Actividad.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo).ToList();
            o_Actividad.T_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();
            o_Actividad.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();
            o_Actividad.T_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
            o_Actividad.T_MAE_AERODROMO = o_Actividad.T_MAE_AERODROMO.Where(p => p.ID_CIUDAD == Convert.ToInt32(XCIUDAD)).ToList();
            o_Actividad.T_GENM_HELIPUERTO = new T_GENM_HELIPUERTO_LN().prd_select_Helipuerto();
            o_Actividad.T_GENM_HELIPUERTO = o_Actividad.T_GENM_HELIPUERTO.Where(p => p.ID_CIUDAD == Convert.ToInt32(XCIUDAD)).ToList();

            List<T_GENM_CIUDAD> l_t_genm_ciudad = new List<T_GENM_CIUDAD>();
            l_t_genm_ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
            l_t_genm_ciudad = l_t_genm_ciudad.Where(p => p.XID_CIUDAD == Convert.ToInt32(XCIUDAD.Trim())).ToList();

            o_Actividad.DESC_CIUDAD = l_t_genm_ciudad[0].DESCRIPCION;

            
            //o_Actividad.FECHA_INICIO = new DateTime(Convert.ToInt32(DESC_ANO), ID_MES, 1);
            //o_Actividad.FECHA_FIN = o_Actividad.FECHA_INICIO.Value.AddMonths(1).AddDays(-1);

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult AddOrdenInspeccionInstorAvsec(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_HABILITACION = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XCIUDAD = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_activi_avsec_ds();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_giro_por_lugar_avsec_a(CShrapEncryption.EncryptString(XCIUDAD, VariablesWeb.AuthKey), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACION); //List<T_GENM_GIRO>(); //new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XCIUDAD = XCIUDAD;
            o_Actividad.XID_GIRO = XID_GIRO;
            o_Actividad.XID_HABILITACION = XID_HABILITACION;
            o_Actividad.T_MAE_TIPO_LUGAR_DS = o_Actividad.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)UtilFactoria.EnumInspeccionTipoLugar.Id_Ubigeo).ToList();            
            o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            o_Actividad.T_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();
            o_Actividad.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();
            o_Actividad.T_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
            o_Actividad.T_MAE_AERODROMO = o_Actividad.T_MAE_AERODROMO.Where(p => p.ID_CIUDAD == Convert.ToInt32(XCIUDAD)).ToList();
            o_Actividad.T_GENM_HELIPUERTO = new T_GENM_HELIPUERTO_LN().prd_select_Helipuerto();
            o_Actividad.T_GENM_HELIPUERTO = o_Actividad.T_GENM_HELIPUERTO.Where(p => p.ID_CIUDAD == Convert.ToInt32(XCIUDAD)).ToList();

            List<T_GENM_CIUDAD> l_t_genm_ciudad = new List<T_GENM_CIUDAD>();
            l_t_genm_ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
            l_t_genm_ciudad = l_t_genm_ciudad.Where(p => p.XID_CIUDAD == Convert.ToInt32(XCIUDAD.Trim())).ToList();

            o_Actividad.DESC_CIUDAD = l_t_genm_ciudad[0].DESCRIPCION;
            //o_Actividad.FECHA_INICIO = new DateTime(Convert.ToInt32(DESC_ANO), ID_MES, 1);
            //o_Actividad.FECHA_FIN = o_Actividad.FECHA_INICIO.Value.AddMonths(1).AddDays(-1);

            return PartialView(o_Actividad);
        }


        [UserSystem]
        public ActionResult ComboInspPlanVigiProgramadaAvsec(string ID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, string XCIUDAD = "")
        {
            string XIdPersonaJuridica = ID_PERSONA_JURIDICA.Trim().Split('^')[0].ToString();
            string XIdGiro = ID_PERSONA_JURIDICA.Trim().Split('^')[1].ToString();
            string XIdHabilitacion = ID_PERSONA_JURIDICA.Trim().Split('^')[2].ToString();
            string XIdCiudad = CShrapEncryption.EncryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey);

            int IdPersonaJuridica = Convert.ToInt32(CShrapEncryption.DecryptString(XIdPersonaJuridica.Trim(), VariablesWeb.AuthKey));
            int IdGiro = Convert.ToInt32(CShrapEncryption.DecryptString(XIdGiro.Trim(), VariablesWeb.AuthKey));
            int IdHabilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(XIdHabilitacion.Trim(), VariablesWeb.AuthKey));

            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tip_ins_x_planifi_avsec(XID_PLAN_VIGILANCIA_DS, XIdGiro, XIdPersonaJuridica, XID_ANO, ID_MES, XIdHabilitacion, XIdCiudad);

            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_lista_instor_respons_avsec(IdPersonaJuridica, XID_ANO, ID_MES, VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XIdCiudad, IdGiro, IdHabilitacion);

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ComboInspReprogramarAvsec(string ID_PERSONA_JURIDICA = "", string XID_ANO = "", string XCIUDAD = "", string ID_GIRO = "", string ID_HABILITACION = "")
        {
            int IdPersonaJuridica = Convert.ToInt32(ID_PERSONA_JURIDICA.Trim());
            int IdGiro = Convert.ToInt32(ID_GIRO.Trim());
            int IdHabilitacion = Convert.ToInt32(ID_HABILITACION.Trim());
            string XIdCiudad = XCIUDAD.Trim();


            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_lista_instor_avsec_reg(IdPersonaJuridica, XID_ANO, VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XIdCiudad, IdGiro, IdHabilitacion);

            return Json(new { T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ComboReprogramarAvsec()
        {
            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_list_insp_avsec_prog(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);

            return Json(new { T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
        }
        
        [UserSystem]
        public ActionResult ComboInspPlanVigiProgramada(string XID_GIRO = "", string ID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0)
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));

            int IdPersonaJuridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));
            int IdAerodromo = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[1], VariablesWeb.AuthKey));
            int IdHelipuerto = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[2], VariablesWeb.AuthKey));

            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_planificar(XID_PLAN_VIGILANCIA_DS, ID_GIRO, IdPersonaJuridica, XID_ANO, ID_MES, ID_HABILITACION, IdAerodromo, IdHelipuerto);

            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_lista_instor_responsables(IdPersonaJuridica, XID_ANO, ID_MES, XID_COORDINACION_TECNICA);

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores, IdAerodromo = IdAerodromo, IdHelipuerto = IdHelipuerto }, JsonRequestBehavior.AllowGet);
        }
        /*AGREGADO*/
        [UserSystem]
        public ActionResult ComboInspPlanVigiProgramadaAirOpe(string XID_GIRO = "", string ID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, int ID_TIPO_INSPECCION = 0)
        {
            List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));

            int IdPersonaJuridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));
            int IdAerodromo = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[1], VariablesWeb.AuthKey));
            int IdHelipuerto = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[2], VariablesWeb.AuthKey));
            
            int ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            //List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_planificar(XID_PLAN_VIGILANCIA_DS, ID_GIRO, IdPersonaJuridica, XID_ANO, ID_MES, ID_HABILITACION, IdAerodromo, IdHelipuerto);
            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tip_insp_x_planif_air_ope(XID_PLAN_VIGILANCIA_DS, ID_GIRO, IdPersonaJuridica, XID_ANO, ID_MES, ID_HABILITACION, IdAerodromo, IdHelipuerto, ID_USUARIO);

            if (ID_TIPO_INSPECCION == (int)EnumOtroTipoInspeccion.IdInspeccionInternacional)
            {
                Inspectores = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey)));
            }
            else
            {
                Inspectores = new T_GENM_INSPECTOR_LN().prd_list_insp_resp_air_ope(IdPersonaJuridica, XID_ANO, ID_MES, XID_COORDINACION_TECNICA, ID_GIRO, ID_HABILITACION);
            }

            

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores, IdAerodromo = IdAerodromo, IdHelipuerto = IdHelipuerto }, JsonRequestBehavior.AllowGet);
        }
        /*AGREGADO*/
        [UserSystem]
        public ActionResult ComboInspPlanVigiProgramadaAerodromo(string XID_GIRO = "", string ID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, string XAERODROMO = "", string XHELIPUERTO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));

            int IdPersonaJuridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));
            int IdAerodromo = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey));
            int IdHelipuerto = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XHELIPUERTO, VariablesWeb.AuthKey));

            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_planificar(XID_PLAN_VIGILANCIA_DS, ID_GIRO, IdPersonaJuridica, XID_ANO, ID_MES, ID_HABILITACION, IdAerodromo, IdHelipuerto);



            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, IdAerodromo = IdAerodromo, IdHelipuerto = IdHelipuerto }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ComboPlanVigiProgramadaAerodromoInspector(string XID_GIRO = "", string ID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, string XAERODROMO = "", string XHELIPUERTO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            
            int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));

            int IdPersonaJuridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));
            int IdAerodromo = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey));
            int IdHelipuerto = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XHELIPUERTO, VariablesWeb.AuthKey));

            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_inspec_tipinsp_planifica(XID_PLAN_VIGILANCIA_DS, ID_GIRO, IdPersonaJuridica, XID_ANO, ID_MES, ID_HABILITACION, IdAerodromo, IdHelipuerto, Id_Inspector);



            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, IdAerodromo = IdAerodromo, IdHelipuerto = IdHelipuerto }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        [HttpGet]
        public ActionResult ComboInspeccionBase(int ID_TIPO_INSPECCION = 0, int INSPECTOR = 0, string INSPECTORPRINCIPAL = "")
        {
           
            bool flg_result = false;
            string labelCombo = string.Empty;

            List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

            if (INSPECTORPRINCIPAL == "")
            {
                if (Enum.IsDefined(typeof(EnumTipoInspeccion), ID_TIPO_INSPECCION))
                {
                    flg_result = true;
                    Inspectores = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                    Inspectores = Inspectores.Where(p => p.ID_INSPECTOR != INSPECTOR).ToList();
                    labelCombo = "";
                }
            }
            else
            {
                if (Enum.IsDefined(typeof(EnumTipoInspeccion), ID_TIPO_INSPECCION))
                {
                    flg_result = true;
                    Inspectores = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                    Inspectores = Inspectores.Where(p => p.ID_INSPECTOR != INSPECTOR).ToList();
                    Inspectores = Inspectores.Where(p => p.ID_INSPECTOR != Convert.ToInt32(INSPECTORPRINCIPAL)).ToList();
                    labelCombo = "Otros Inspectores";
                }
            }

            return Json(new
            {
                flg_result = flg_result,
                labelCombo = labelCombo,
                T_GENM_INSPECTORES = Inspectores

            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboProvincia(string XDEPARTAMENTO = "")
        {
            List<T_GENM_PROVINCIA> Provincias = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XDEPARTAMENTO);

            return Json(new { T_GENM_PROVINCIA = Provincias }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboDistrito(string XPROVINCIA = "")
        {
            List<T_GENM_DISTRITO> Distritos = new T_GENM_DISTRITO_LN().prd_select_distrito(XPROVINCIA);

            return Json(new { T_GENM_DISTRITO = Distritos }, JsonRequestBehavior.AllowGet);
        }

        public void ValidarOrdenInspeccionAvsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ModelState.Clear();

            if (DataUtil.ObjectToString(o_Actividad.XID_PERSONA_JURIDICA_AERO).ToString().Trim().Equals(string.Empty))
            {
                ModelState.AddModelError("XID_PERSONA_JURIDICA_AERO", "La persona juridica debe ser seleccionada");
            }/*
            if (o_Actividad.ID_TIPO_INSPECCION.ToString() == Variables.ValorFalso)
            {
                ModelState.AddModelError("ID_TIPO_INSPECCION", "El campo Tipo Inspección es obligatorio.");
            }*/
            if (o_Actividad.ID_TIPO_LUGAR_DS.ToString() == Variables.ValorFalso)
            {
                ModelState.AddModelError("ID_TIPO_LUGAR_DS", "El campo Tipo Lugar es obligatorio.");
            }
            else
            {
                if (o_Actividad.ID_TIPO_LUGAR_DS == 883)
                {
                    if (o_Actividad.ID_AERODROMO.ToString() == Variables.ValorFalso)
                    {
                        ModelState.AddModelError("ID_AERODROMO", "El campo Aerodromo es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = o_Actividad.ID_AERODROMO;
                        o_Actividad.XDISTRITO = "";
                    }
                }

                if (o_Actividad.ID_TIPO_LUGAR_DS == 901)
                {
                    if (o_Actividad.ID_HELIPUERTO.ToString() == Variables.ValorFalso)
                    {
                        ModelState.AddModelError("ID_HELIPUERTO", "El campo Helipuerto es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = o_Actividad.ID_HELIPUERTO;
                        o_Actividad.XDISTRITO = "";
                    }
                }

                if (o_Actividad.ID_TIPO_LUGAR_DS == 902)
                {
                    if (String.IsNullOrEmpty(o_Actividad.XDISTRITO))
                    {
                        ModelState.AddModelError("XDISTRITO", "El campo Distrito es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = 0;
                        o_Actividad.XDISTRITO = o_Actividad.XDISTRITO;
                    }
                }
            }
        }

        public void ValidarOrdenInspeccionInstorAvsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ModelState.Clear();
                        
            if (o_Actividad.ID_TIPO_LUGAR_DS.ToString() == Variables.ValorFalso)
            {
                ModelState.AddModelError("ID_TIPO_LUGAR_DS", "El campo Tipo Lugar es obligatorio.");
            }
            else
            {
                if (o_Actividad.ID_TIPO_LUGAR_DS == 883)
                {
                    if (o_Actividad.ID_AERODROMO.ToString() == Variables.ValorFalso)
                    {
                        ModelState.AddModelError("ID_AERODROMO", "El campo Aerodromo es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = o_Actividad.ID_AERODROMO;
                        o_Actividad.XDISTRITO = "";
                    }
                }

                if (o_Actividad.ID_TIPO_LUGAR_DS == 901)
                {
                    if (o_Actividad.ID_HELIPUERTO.ToString() == Variables.ValorFalso)
                    {
                        ModelState.AddModelError("ID_HELIPUERTO", "El campo Helipuerto es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = o_Actividad.ID_HELIPUERTO;
                        o_Actividad.XDISTRITO = "";
                    }
                }

                if (o_Actividad.ID_TIPO_LUGAR_DS == 902)
                {
                    if (String.IsNullOrEmpty(o_Actividad.XDISTRITO))
                    {
                        ModelState.AddModelError("XDISTRITO", "El campo Distrito es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = 0;
                        o_Actividad.XDISTRITO = o_Actividad.XDISTRITO;
                    }
                }
            }
        }

        public void ValidarOrdenInspeccion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ModelState.Clear();

            if (DataUtil.ObjectToString(o_Actividad.XID_PERSONA_JURIDICA_AERO).ToString().Trim().Equals(string.Empty))
            {
                ModelState.AddModelError("XID_PERSONA_JURIDICA_AERO", "La persona juridica debe ser seleccionada");
            }
            if (o_Actividad.ID_TIPO_INSPECCION.ToString() == Variables.ValorFalso)
            {
                ModelState.AddModelError("ID_TIPO_INSPECCION", "El campo Tipo Inspección es obligatorio.");
            }
            if (o_Actividad.ID_TIPO_LUGAR_DS.ToString() == Variables.ValorFalso)
            {
                ModelState.AddModelError("ID_TIPO_LUGAR_DS", "El campo Tipo Lugar es obligatorio.");
            }
            else
            {
                if (o_Actividad.ID_TIPO_LUGAR_DS == 883)
                {
                    if (o_Actividad.ID_AERODROMO.ToString() == Variables.ValorFalso)
                    {
                        ModelState.AddModelError("ID_AERODROMO", "El campo Aerodromo es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = o_Actividad.ID_AERODROMO;
                        o_Actividad.XDISTRITO = "";
                    }
                }

                if (o_Actividad.ID_TIPO_LUGAR_DS == 901)
                {
                    if (o_Actividad.ID_HELIPUERTO.ToString() == Variables.ValorFalso)
                    {
                        ModelState.AddModelError("ID_HELIPUERTO", "El campo Helipuerto es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = o_Actividad.ID_HELIPUERTO;
                        o_Actividad.XDISTRITO = "";
                    }
                }

                if (o_Actividad.ID_TIPO_LUGAR_DS == 902)
                {
                    if (String.IsNullOrEmpty(o_Actividad.XDISTRITO))
                    {
                        ModelState.AddModelError("XDISTRITO", "El campo Distrito es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = 0;
                        o_Actividad.XDISTRITO = o_Actividad.XDISTRITO;
                    }
                }
            }
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult SaveOrdenInspeccionAerodromo(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ValidarOrdenInspeccion(o_Actividad);
            //o_Actividad.ID_INSPECTOR_OTRO = DataUtil.ObjectToIntTryParse(o_Actividad.ID_INSPECTOR_OTRO);

            var valido = TryUpdateModel<T_GEND_ACTIVIDAD_DS>(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                    if (o_Actividad.ID_ACTIVIDAD_DS.ToString() == Variables.ValorFalso)
                    {
                        o_Actividad.FEC_REG = Variables.FechaHoy;
                        o_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO, VariablesWeb.AuthKey));
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_AERODROMO_PERSONA_JURIDICA.Split('^')[1], VariablesWeb.AuthKey));
                        o_Actividad.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_AERODROMO_PERSONA_JURIDICA.Split('^')[2], VariablesWeb.AuthKey));

                        if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionBase || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMA || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMAE || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCITM || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac1 || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {
                            if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                o_Actividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? o_Actividad.ID_INSPECTOR : 0;
                                o_Actividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                    }
                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                        }
                    }
                    else
                    {
                        // update orden inspeccion 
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult SaveOrdenInspeccionAvsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ValidarOrdenInspeccionAvsec(o_Actividad);
            //o_Actividad.ID_INSPECTOR_OTRO = DataUtil.ObjectToIntTryParse(o_Actividad.ID_INSPECTOR_OTRO);

            var valido = TryUpdateModel<T_GEND_ACTIVIDAD_DS>(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                    if (o_Actividad.ID_ACTIVIDAD_DS.ToString() == Variables.ValorFalso)
                    {
                        o_Actividad.FEC_REG = Variables.FechaHoy;
                        o_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
                        o_Actividad.ID_GIRO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey));
                        o_Actividad.ID_HABILITACION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey));
                        o_Actividad.ID_CIUDAD = DataUtil.ObjectToIntTryParse(o_Actividad.XCIUDAD);

                        if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionBase || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMA || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMAE || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCITM || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac1 || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {
                            if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                o_Actividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? o_Actividad.ID_INSPECTOR : 0;
                                o_Actividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                    {
                                        T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                        T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                        T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                        T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                        Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                        resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                    }
                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                            }
                        }
                        else
                        {
                            foreach (int obj in o_Actividad.XID_INSPECCIONES)
                            {
                                o_Actividad.ID_TIPO_INSPECCION = obj;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion_avsec(o_Actividad);
                            }
                            
                        }
                    }
                    else
                    {
                        // update orden inspeccion 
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult SaveOrdenInspeccionInstorAvsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ValidarOrdenInspeccionInstorAvsec(o_Actividad);
            //o_Actividad.ID_INSPECTOR_OTRO = DataUtil.ObjectToIntTryParse(o_Actividad.ID_INSPECTOR_OTRO);

            var valido = TryUpdateModel<T_GEND_ACTIVIDAD_DS>(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                    if (o_Actividad.ID_ACTIVIDAD_DS.ToString() == Variables.ValorFalso)
                    {
                        o_Actividad.FEC_REG = Variables.FechaHoy;
                        o_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Actividad.ID_CIUDAD = DataUtil.ObjectToIntTryParse(o_Actividad.XCIUDAD);
                        
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_avsec_pv(o_Actividad);
                        
                    }
                    else
                    {
                        // update orden inspeccion 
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult SaveOrdenInspeccion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ValidarOrdenInspeccion(o_Actividad);
            //o_Actividad.ID_INSPECTOR_OTRO = DataUtil.ObjectToIntTryParse(o_Actividad.ID_INSPECTOR_OTRO);

            var valido = TryUpdateModel<T_GEND_ACTIVIDAD_DS>(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                    if (o_Actividad.ID_ACTIVIDAD_DS.ToString() == Variables.ValorFalso)
                    {
                        o_Actividad.FEC_REG = Variables.FechaHoy;
                        o_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey));
                        o_Actividad.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey));

                        if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionBase || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac2 )
                        {

                            
                            if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                o_Actividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? o_Actividad.ID_INSPECTOR : 0;
                                o_Actividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null )
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }
                                    
                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                            }
                        }
                        else if (Enum.IsDefined(typeof(Enum_Tipo_Inspeccion_One_CT), o_Actividad.ID_TIPO_INSPECCION))
                        {
                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                o_Actividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_ord_air_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                            }
                        }
                        else if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac1  )
                        {
                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                            {
                                o_Actividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_ord_ope_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                        }
                    }
                    else
                    {
                        // update orden inspeccion 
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        //[UserSystem]
        //[AjaxOnly]
        //public ActionResult AprobarMes(string XID_ACTIVIDAD_DS = "")
        //{
        //    Dictionary<string, object> result = new Dictionary<string, object>();
        //    Dictionary<string, object> lista = new Dictionary<string, object>();

        //    try
        //    {
        //        result = new T_GEND_ACTIVIDAD_DS_LN().prd_aprobar_orden_inspeccion_x_mes(XID_ACTIVIDAD_DS, Variables.FechaHoy, VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
        //    }
        //    catch (Exception ex)
        //    {
        //        lista.Add("*", ex.Message);
        //        return Json(new
        //        {
        //            rpta = false,
        //            errores = lista
        //        }, JsonRequestBehavior.AllowGet);
        //    }

        //    return Json(new
        //    {
        //        rpta = true,
        //        errores = Utiles.GetErrorsFromModelState(ModelState),
        //        url = Url.Action("Index")
        //    }, JsonRequestBehavior.AllowGet);
        //}

        /**
         * Inspector
         */
        [UserSystem]
        public ActionResult IndexInstor(string XID_PLAN_VIGILANCIA_DS = "")
        {
            if (XID_PLAN_VIGILANCIA_DS.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            //ViewBag.ListGiro = ViewBag.ListGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_select_coord_x_giro_habil(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            List<T_GENM_GIRO> l_T_Genm_Giro = new T_GEND_ACTIVIDAD_DS_LN().prd_select_coord_x_giro_habil(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListGiro = l_T_Genm_Giro;
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            o_PlanVigilanciaDS.XGIRO = l_T_Genm_Giro.Select(x => x.XGIRO).ToList();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);
        }
        /*AGREGADO*/
        
        /*AGREGADO*/
        [UserSystem]
        public ActionResult IndexInstorAirOpe(string XID_PLAN_VIGILANCIA_DS = "")
        {
            int In_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            if (XID_PLAN_VIGILANCIA_DS.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);
                        
            ViewBag.ListPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_air_ope_insp_int(In_Coordinacion_Tecnica, VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, o_PlanVigilanciaDS.DESCRIPCION_ANO);
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);

        }

        /*AGREGADO*/
        /**/
        [UserSystem]
        public ActionResult IndexInstorAerodromo(string XID_PLAN_VIGILANCIA_DS = "")
        {
            if (XID_PLAN_VIGILANCIA_DS.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            int Id_Inspector = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            List<T_GENM_GIRO> o_T_Genm_Giro = new List<T_GENM_GIRO>();

            List<int> l_Tipo_Autorizacion = new List<int>();
            l_Tipo_Autorizacion.Add((int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto);
            l_Tipo_Autorizacion.Add((int)EnumTipoAutorizacion.Id_Aeroclubes);

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            //ViewBag.ListGiro = ViewBag.ListGiro = new T_GEND_ACTIVIDAD_DS_LN().prd_select_coord_x_giro_habil(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);

            o_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_coor_x_gir_hab_aero_insp(Id_Coordinacion_Tecnica, Id_Inspector, l_Tipo_Autorizacion, o_PlanVigilanciaDS.DESCRIPCION_ANO);

            ViewBag.ListGiro = o_T_Genm_Giro;

            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();
            ViewBag.ListaAerodromo = new List<T_MAE_AERODROMO>();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);
        }
        /**/
        [UserSystem]
        public ActionResult CalendarIndexInstorAerodromo(List<string> XGIRO, List<string> ID_PERSONA_JURIDICA, List<string> XAERODROMO, string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_ANO = "", int ID_MES = 0, string DESCRIPCION_ANO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.DESC_ANO = DESCRIPCION_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
            List<int> l_Id_Persona_Juridica = new List<int>();
            List<int> l_Id_Aerodromo = new List<int>();
            List<int> l_Id_Helipuerto = new List<int>();

            foreach (string obj in ID_PERSONA_JURIDICA)
            {
                l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
            }

            if (XAERODROMO != null)
            {
                foreach (string obj in XAERODROMO)
                {
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }
            }
            else
            {
                l_Id_Aerodromo.Add(0);
                l_Id_Helipuerto.Add(0);
            }

            o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
            o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
            o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());

            ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
            ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();

            return PartialView(o_Actividad);
        }
        /**/
        [UserSystem]
        public ActionResult CalendarIndexInstor(List<string> XGIRO, List<string> ID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_ANO = "", int ID_MES = 0, string DESCRIPCION_ANO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                List<int> l_Id_Giro = new List<int>();
                List<int> l_Id_Habilitacion = new List<int>();
                foreach (string objg in XGIRO)
                {
                    l_Id_Giro.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Habilitacion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[2], VariablesWeb.AuthKey)));
                }
                o_Actividad.XID_GIROS = String.Join(",", l_Id_Giro.ToArray());
                o_Actividad.XID_HABILITACIONES = String.Join(",", l_Id_Habilitacion.ToArray()); 

                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();

                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }

                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }
            else 
            {
                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();

                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }

                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }
            

            return PartialView(o_Actividad);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaInstorAerodromo(int DESCRIPCION_ANO, string XGIRO = "")
        {
            var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

            List<T_GENM_PERSONA_JURIDICA> PersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<int> l_Giros_AerodromoAutorizacion = new List<int>();
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AerodromoAutorizacion);
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AsosiacionAerodeportiva);

            if (XGIRO != "")
            {
                List<int> Id_Giros = new List<int>();
                List<int> Id_Habilitacion = new List<int>();

                foreach (var item in XGIRO.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                    var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                    Id_Giros.Add(Convert.ToInt32(itemValue));
                    Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
                }

                if ((Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos) && Id_Giros.Where(p => p == (int)EnumGiro.Id_AerodromoAutorizacion || p == (int)EnumGiro.Id_AsosiacionAerodeportiva).Count() > 0)
                {
                    List<int> Id_Autorizaciones = new List<int>();
                    if (Id_Giros.Where(p => p == (int)EnumGiro.Id_AerodromoAutorizacion).Count() > 0)
                    {
                        Id_Autorizaciones.Add((int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto);
                    }

                    if (Id_Giros.Where(p => p == (int)EnumGiro.Id_AsosiacionAerodeportiva).Count() > 0)
                    {
                        Id_Autorizaciones.Add((int)EnumTipoAutorizacion.Id_Aeroclubes);
                    }

                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_aut_ae_i(Id_Giros, XID_INSPECTOR, DESCRIPCION_ANO, Id_Habilitacion, (int)EnumAutorizacionEstado.Id_EstadoVigente, string.Join(",", Id_Autorizaciones.ToArray()));
                }
                else
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_aer_aer_i(Id_Giros, XID_INSPECTOR, DESCRIPCION_ANO, Id_Habilitacion);
                }
            }

            return Json(new { T_GENM_PERSONA_JURIDICA = PersonaJuridica }, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaInstor(int DESCRIPCION_ANO, string XGIRO = "")
        {
            var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

            List<T_GENM_PERSONA_JURIDICA> PersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<int> l_Giros_AerodromoAutorizacion = new List<int>();
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AerodromoAutorizacion);
            l_Giros_AerodromoAutorizacion.Add((int)EnumGiro.Id_AsosiacionAerodeportiva);

            if (XGIRO != "")
            {
                List<int> Id_Giros = new List<int>();
                List<int> Id_Habilitacion = new List<int>();

                foreach (var item in XGIRO.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                    var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                    Id_Giros.Add(Convert.ToInt32(itemValue));
                    Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
                }
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_insp(Id_Giros, XID_INSPECTOR, DESCRIPCION_ANO, Id_Habilitacion);
                }
                else if ((Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos) && Id_Giros.Where(p => p == (int)EnumGiro.Id_AerodromoAutorizacion || p == (int)EnumGiro.Id_AsosiacionAerodeportiva).Count() > 0)
                {
                    List<int> Id_Autorizaciones = new List<int>();
                    if (Id_Giros.Where(p => p == (int)EnumGiro.Id_AerodromoAutorizacion).Count() > 0)
                    {
                        Id_Autorizaciones.Add((int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto);
                    }

                    if (Id_Giros.Where(p => p == (int)EnumGiro.Id_AsosiacionAerodeportiva).Count() > 0)
                    {
                        Id_Autorizaciones.Add((int)EnumTipoAutorizacion.Id_Aeroclubes);
                    }

                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_insp_auto(Id_Giros, XID_INSPECTOR, DESCRIPCION_ANO, Id_Habilitacion, (int)EnumAutorizacionEstado.Id_EstadoVigente, string.Join(",", Id_Autorizaciones.ToArray()));
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_insp_nav(Id_Giros, XID_INSPECTOR, DESCRIPCION_ANO, Id_Habilitacion);
                }
                else
                {
                    PersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_per_cer_giro_insp_ae(Id_Giros, XID_INSPECTOR, DESCRIPCION_ANO, Id_Habilitacion);
                }


            }

            return Json(new { T_GENM_PERSONA_JURIDICA = PersonaJuridica }, JsonRequestBehavior.AllowGet);
        }
        /**/
        /*AGREGADO*/
       
        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaInstorAirOpe(int DESCRIPCION_ANO, string XPERSONAJURIDICA = "")
        {
            string[] ArrayIndex = XPERSONAJURIDICA.Split('^');
            List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            if (XPERSONAJURIDICA != "")
            {
                List<int> Id_Persona_Juridica = new List<int>();

                foreach (var item in XPERSONAJURIDICA.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey);

                    Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                }
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                {
                    Giros = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_gir_hab_perj_x_insp(Id_Persona_Juridica, Id_Coordinacion_Tecnica, VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, DESCRIPCION_ANO);

                    foreach (var obj in new T_GEND_ACTIVIDAD_DS_LN().prd_sel_giha_pj_ins_int(Id_Persona_Juridica, Id_Coordinacion_Tecnica, VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, DESCRIPCION_ANO))
                    {
                        Giros.Add(obj);
                    }

                }

            }

            return Json(new { T_GENM_GIRO = Giros }, JsonRequestBehavior.AllowGet);
        }


        /*AGREGADO*/
        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividadesInstorAerodromo(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();

            foreach (var item in XID_GIRO.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                Id_Giros.Add(Convert.ToInt32(itemValue));
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }

            List<T_GEND_ACTIVIDAD_DS> Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_ds_aero(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, 0, String.Join(",", Id_Habilitacion), XID_AERODROMO, XID_HELIPUERTO);

            return Json(Actividades, JsonRequestBehavior.AllowGet);
        }
        /**/
        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividadesInstor(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();
            /*
            List<int> Id_Tipo_Inspeccion_Base = new List<int>();
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionBase);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMA);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMAE);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCITM);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac1);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac2);*/

            string valorTipoInspeccion = string.Join(", ", Enum.GetValues(typeof(EnumTipoInspeccion))
                                                    .Cast<EnumTipoInspeccion>()
                                                    .Select(v => ((int)v).ToString()));

            foreach (var item in XID_GIRO.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                Id_Giros.Add(Convert.ToInt32(itemValue));
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                List<T_GEND_ACTIVIDAD_DS> Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_actividad_base_pv_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, 0, String.Join(",", Id_Habilitacion), XID_AERODROMO, XID_HELIPUERTO, valorTipoInspeccion);
                Actividades = Actividades.Where(p => p.FLG_REPROGRAMADO != 1).ToList();
                
                return Json(Actividades, JsonRequestBehavior.AllowGet);
            }
            else
            {
                List<T_GEND_ACTIVIDAD_DS> Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, 0, String.Join(",", Id_Habilitacion), XID_AERODROMO, XID_HELIPUERTO);
                Actividades = Actividades.Where(p => p.FLG_REPROGRAMADO != 1).ToList();
                
                return Json(Actividades, JsonRequestBehavior.AllowGet);
            }

            

            
        }
        [UserSystem]
        public ActionResult getCantidad(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {            
            int ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            int total = 0;
            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();

            foreach (var item in XID_GIRO.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                Id_Giros.Add(Convert.ToInt32(itemValue));
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }
            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                total = new T_MAE_TIPO_INSPECCION_LN().prd_t_insp_x_pv_cont_air_ope(XID_PLAN_VIGILANCIA_DS, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, String.Join(",", Id_Habilitacion), XID_ANO, ID_MES, XID_AERODROMO, XID_HELIPUERTO, ID_USUARIO);
            }
            else 
            {
                total = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_plan_vigi_cont(XID_PLAN_VIGILANCIA_DS, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, String.Join(",", Id_Habilitacion), XID_ANO, ID_MES, XID_AERODROMO, XID_HELIPUERTO);
            }
            
            return Json(new { total = total }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult getCantidadAerodromo(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            int total = 0;
            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();

            foreach (var item in XID_GIRO.Split(','))
            {
                
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                Id_Giros.Add(Convert.ToInt32(itemValue));
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }

            total = new T_MAE_TIPO_INSPECCION_LN().prd_inspector_plan_vigi_cont(XID_PLAN_VIGILANCIA_DS, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, String.Join(",", Id_Habilitacion), XID_ANO, ID_MES, XID_AERODROMO, XID_HELIPUERTO, ID_INSPECTOR);

            return Json(new { total = total }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult getCantidadAvsec(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_HABILITACION = "", string XCIUDAD = "")
        {
            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            int total = 0;

            total = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_plan_cont_avse(XID_PLAN_VIGILANCIA_DS, XID_GIRO, XID_PERSONA_JURIDICA, XID_HABILITACION, XID_ANO, ID_MES, XCIUDAD);

            return Json(new { total = total }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult CalendarActividadInstor(string XID_ACTIVIDAD_DS = "")
        {
            T_GEND_ACTIVIDAD_DS Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_get_actividad_ds(XID_ACTIVIDAD_DS);

            ViewBag.flgRegistroBase = false;
            ViewBag.flgReeprogramarBase = true;
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            Actividad.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;

            if (Actividad.ID_ESTADO_ACTIVIDAD_DS == (int)EnumEstadoActividadVigilancia.Id_ReProgramado)
            {
                ViewBag.flgReeprogramarBase = false;
            }

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
            {
                if (Enum.IsDefined(typeof(EnumTipoInspeccion), Actividad.ID_TIPO_INSPECCION))
                {
                    if (DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Actividad.XID_INSPECTOR, VariablesWeb.AuthKey)) == 0)
                    {
                        ViewBag.flgRegistroBase = true;

                        List<T_GENM_INSPECTOR> objInspectoresCoordinacion = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                        objInspectoresCoordinacion = objInspectoresCoordinacion.Where(p => p.ID_INSPECTOR != Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR)).ToList();
                        ViewBag.listInspectorResponsable = objInspectoresCoordinacion;
                    }
                    else if (DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR) != Actividad.ID_INSPECTOR_RESPONSABLE)
                    {
                        ViewBag.flgReeprogramarBase = false;
                    }
                }
            }

            return PartialView(Actividad);
        }

        [UserSystem]
        public ActionResult AddOrdenInspeccionInstor(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();

            return PartialView(o_Actividad);
        }
        /*AGREGADO*/
        [UserSystem]
        public ActionResult AddOrdenInspeccionInstorAirOpe(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
            o_Actividad.T_MAE_TIPO_LUGAR_DS = o_Actividad.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero).ToList();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            //o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
            o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            //o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_GIROS = XID_GIROS;
            o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();

            return PartialView(o_Actividad);
        }
        /*AGREGADO*/

        /**/
        [UserSystem]
        public ActionResult AddOrdenInspeccionInstorAerodromo(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();

            return PartialView(o_Actividad);
        }
        /**/

        [UserSystem]
        [AjaxOnly]
        public ActionResult ActualizaResponsableInpBase(string XId_Actividad, int XId_Inspector, string listaInspector)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            try
            {
                
                int Id_Actividad = Convert.ToInt32(CShrapEncryption.DecryptString(XId_Actividad, VariablesWeb.AuthKey));
                result = new T_GEND_ACTIVIDAD_DS_LN().prd_act_inp_base_responsable(Id_Actividad, XId_Inspector, VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

                if (Convert.ToBoolean(result["flag"]))
                {
                    if ( !string.IsNullOrEmpty(listaInspector))
                    {
                        foreach (string obj in listaInspector.Split(','))
                        {
                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = Convert.ToInt32(obj);
                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                        }
                    }
                    
                }
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    message = e.Message.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(
                new
                {
                    rpta = Convert.ToBoolean(result["flag"]),
                    message = "Registro"
                }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult LugarEmpGiroInsp(string XCIUDAD, int DESCRIPCION_ANO)
        {
            try
            {
                var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                if (!XCIUDAD.Trim().Equals(string.Empty))
                {
                    l_T_Genm_Persona_Juridica = new T_GEND_ACTIVIDAD_DS_LN().prd_emp_gir_x_lug_avsec_insp(XCIUDAD.Trim().Split('^')[1], VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XID_INSPECTOR, DESCRIPCION_ANO);
                }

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

        [UserSystem]
        public ActionResult SaveAprobarActividad(string XID_ACTIVIDAD_DS, int ID_ESTADO_ACTIVIDAD_DS)
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ACTIVIDAD_DS, VariablesWeb.AuthKey));
            o_Actividad.ID_ESTADO_ACTIVIDAD_DS = ID_ESTADO_ACTIVIDAD_DS;
            o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);           
            o_Actividad.FEC_ACT = Variables.FechaHoy;
            o_Actividad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            
            try
            {
                result = new T_GEND_ACTIVIDAD_DS_LN().prd_aprobar_reprogramacion(o_Actividad);
                try
                {
                    #region Envio de Correo Electronico

                    if (Convert.ToBoolean(result["flag"]))
                    {
                        if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)//Aprobado
                        {
                            #region Acciones Aprobadas
                            int IdCargo = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
                            int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                            CCorreo mail = new CCorreo();

                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                            {
                                if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                {
                                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                    StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                            VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                }
                                else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                {
                                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                    StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                            VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                }
                            }    
                            #endregion
                        }
                    }
                    else
                    {
                        lista.Add("*", result["message"]);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    #endregion
                }
                catch (Exception e)
                {
                    lista.Add("*", "No se pudieron enviar los correos");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista,
                        url = Url.Action("Index")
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

        [UserSystem]
        [AjaxOnly]
        public ActionResult SaveOrdenInspAirOps(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ValidarOrdenInspeccion(o_Actividad);
            //o_Actividad.ID_INSPECTOR_OTRO = DataUtil.ObjectToIntTryParse(o_Actividad.ID_INSPECTOR_OTRO);

            var valido = TryUpdateModel<T_GEND_ACTIVIDAD_DS>(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                    if (o_Actividad.ID_ACTIVIDAD_DS.ToString() == Variables.ValorFalso)
                    {
                        o_Actividad.FEC_REG = Variables.FechaHoy;
                        o_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey));
                        o_Actividad.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey));

                        if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionBase || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {


                            if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                o_Actividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? o_Actividad.ID_INSPECTOR : 0;
                                o_Actividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_air_ops(o_Actividad);
                            }
                        }
                        else if (Enum.IsDefined(typeof(Enum_Tipo_Inspeccion_One_CT), o_Actividad.ID_TIPO_INSPECCION))
                        {
                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                o_Actividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_ord_air_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_air_ops(o_Actividad);
                            }
                        }
                        else if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac1)
                        {
                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                            {
                                o_Actividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_ord_ope_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_air_ops(o_Actividad);
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_air_ops(o_Actividad);
                        }
                    }
                    else
                    {
                        // update orden inspeccion 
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
