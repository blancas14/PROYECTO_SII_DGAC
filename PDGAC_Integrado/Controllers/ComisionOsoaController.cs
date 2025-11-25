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
    public class ComisionOsoaController : baseController
    {
        //
        // GET: /ComisionOsoa/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            T_GENM_COMISION_OSOA o_Comision_Osoa = new T_GENM_COMISION_OSOA();
            o_Comision_Osoa.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
            o_Comision_Osoa.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            o_Comision_Osoa.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            ViewBag.ListPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_air_ope_cord_tec_inter(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);

            var mes_pa = DateTime.Now.Month.ToString();
            o_Comision_Osoa.ID_MES = Convert.ToInt32(mes_pa);

            DateTime hoy = DateTime.Now;
            o_Comision_Osoa.ID_ANO = o_Comision_Osoa.l_T_Mae_Ano.Where(p => p.DESCRIPCION == hoy.Year.ToString()).First().ID_ANO;

            return View(o_Comision_Osoa);

        }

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

                    foreach (var obj in new T_GEND_ACTIVIDAD_DS_LN().prd_sel_list_gir_hab_pj_int(Id_Coordinacion_Tecnica, Id_Persona_Juridica))
                    {
                        Giros.Add(obj);
                    }
                }
            }

            return Json(new { T_GENM_GIRO = Giros }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult CalendarioOsoa(List<string> ID_PERSONA_JURIDICA, List<string> XGIRO, int ID_MES = 0, int ID_ANO = 0, int ID_COORDINACION_TECNICA = 0)
        {
            
            T_GENM_COMISION_OSOA o_Comision = new T_GENM_COMISION_OSOA();
            
            o_Comision.ID_COORDINACION_TECNICA = ID_COORDINACION_TECNICA;
            o_Comision.DESC_ANO = new T_MAE_ANO_LN().prd_cb_Ano().Where(p => p.ID_ANO == ID_ANO).First().DESCRIPCION;
            o_Comision.ID_MESES = ID_MES;
            o_Comision.XID_PERSONA_JURIDICA = String.Join(",", ID_PERSONA_JURIDICA.ToArray());
            o_Comision.XID_GIRO = String.Join(",", XGIRO.ToArray());
                //o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                //o_Actividad.ID_MES = ID_MES;
                //o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                //o_Actividad.XID_ANO = XID_ANO;
                //o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                //o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                //o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                //o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                //List<int> l_Id_Giro = new List<int>();
                //List<int> l_Id_Habilitacion = new List<int>();
                //foreach (string objg in XGIRO)
                //{
                //    l_Id_Giro.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[1], VariablesWeb.AuthKey)));
                //    l_Id_Habilitacion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[2], VariablesWeb.AuthKey)));
                //}
                //o_Actividad.XID_GIROS = String.Join(",", l_Id_Giro.ToArray());
                //o_Actividad.XID_HABILITACIONES = String.Join(",", l_Id_Habilitacion.ToArray());

                //List<int> l_Id_Persona_Juridica = new List<int>();
                //List<int> l_Id_Aerodromo = new List<int>();
                //List<int> l_Id_Helipuerto = new List<int>();
                //foreach (string obj in ID_PERSONA_JURIDICA)
                //{
                //    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                //    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                //    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                //}

                //o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                //o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                //o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());


            return PartialView(o_Comision);
        }

        [UserSystem]
        public ActionResult AddRolComision()
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            T_GENM_COMISION_OSOA o_Comision = new T_GENM_COMISION_OSOA();
            o_Comision.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;

            o_Comision = new T_GENM_COMISION_OSOA_LN().prd_get_datos_oi(o_Comision);
            o_Comision.l_T_Mae_Turno_Osoa = new List<T_MAE_TURNO_OSOA>();
            o_Comision.l_T_Genm_Provincia = new List<T_GENM_PROVINCIA>();
            o_Comision.l_T_Genm_Distrito = new List<T_GENM_DISTRITO>();

            return PartialView("AddRolComision", o_Comision);
        }

        [UserSystem]
        [AjaxOnly]
        public JsonResult ComboProvincia(string XDEPARTAMENTO = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_PROVINCIA> Provincias = new List<T_GENM_PROVINCIA>();

            try
            {
                Provincias = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XDEPARTAMENTO);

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
                T_GENM_PROVINCIA = Provincias
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [AjaxOnly]
        public JsonResult ComboDistrito(string XPROVINCIA = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_DISTRITO> Distritos = new List<T_GENM_DISTRITO>();

            try
            {
                Distritos = new T_GENM_DISTRITO_LN().prd_select_distrito(XPROVINCIA);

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
                T_GENM_DISTRITO = Distritos
            }, JsonRequestBehavior.AllowGet);

        }
        
    }
}
