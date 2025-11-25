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
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ProgramacionMensualMedicoController : baseController
    {
        public int coordinacion_tecnica_id = (int)EnumCoordinacionTecnica.Operaciones;
        public string x_coordinacion_tecnica_id = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse((int)EnumCoordinacionTecnica.Operaciones), VariablesWeb.AuthKey);

        [UserSystem]
        public ActionResult Index(string Index = "")
        {
            if (Index.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_ANUAL_MEDICO o_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO();
            o_Plan_Anual.XID_PLAN_MEDICO = Index;
            o_Plan_Anual.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;

            o_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_get_data_plan_anual(o_Plan_Anual);

            o_Plan_Anual.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();
            
            var mes_pa = DateTime.Now.Month.ToString();
            o_Plan_Anual.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_Plan_Anual);
        }

        [UserSystem]
        public ActionResult IndexMedico(string Index = "")
        {
            if (Index.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_ANUAL_MEDICO o_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO();
            o_Plan_Anual.XID_PLAN_MEDICO = Index;
            o_Plan_Anual.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;

            o_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_get_data_plan_anual(o_Plan_Anual);

            o_Plan_Anual.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();
            o_Plan_Anual.ID_PERSONA_NATURAL = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            var mes_pa = DateTime.Now.Month.ToString();
            o_Plan_Anual.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_Plan_Anual);
        }

        [UserSystem]
        public ActionResult Calendario(T_GENM_PLAN_ANUAL_MEDICO o_Plan_Medico)
        {
            List<int> l_Id_Giro = new List<int>();
            List<int> l_Id_Habilitacion = new List<int>();
            foreach (string objg in o_Plan_Medico.XID_GIRO.Split(','))
            {
                l_Id_Giro.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[0], VariablesWeb.AuthKey)));
                l_Id_Habilitacion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[1], VariablesWeb.AuthKey)));
            }

            List<int> l_Id_Persona_Juridica = new List<int>();
            foreach (string objp in o_Plan_Medico.XID_PERSONA_JURIDICA.Split(','))
            {
                l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objp.Split('^')[0], VariablesWeb.AuthKey)));                
            }

            List<int> l_Id_Aerodromo = new List<int>();
            if (DataUtil.ObjectToStringTryParse(o_Plan_Medico.XID_AERODROMO).Equals(string.Empty))
            {
                l_Id_Aerodromo.Add(0);
            }
            else
            {                
                foreach (string objp in o_Plan_Medico.XID_AERODROMO.Split(','))
                {
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objp.Split('^')[0], VariablesWeb.AuthKey)));
                }
            }

            

            T_GENM_PROGRAMACION_MEDICO o_Programacion = new T_GENM_PROGRAMACION_MEDICO();

            o_Programacion.XID_GIRO = String.Join(",", l_Id_Giro.ToArray());
            o_Programacion.XID_HABILITACION = String.Join(",", l_Id_Habilitacion.ToArray());
            o_Programacion.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
            o_Programacion.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
            o_Programacion.ID_MES = o_Plan_Medico.ID_MES;
            o_Programacion.ID_PERSONA_NATURAL = o_Plan_Medico.ID_PERSONA_NATURAL;
            o_Programacion.l_T_Mae_Tipo_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(x_coordinacion_tecnica_id).Where(item => item.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Programada || item.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_NoProgramada).ToList();
            o_Programacion.l_T_Mae_Estado_Actividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();

            return PartialView("_Calendario", o_Programacion);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividades(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            T_GENM_PROGRAMACION_MEDICO Actividades = new T_GENM_PROGRAMACION_MEDICO();


            Actividades = new T_GENM_PROGRAMACION_MEDICO_LN().prd_select_programacion(o_Programacion);
           
            return Json(new { Actividades = Actividades }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult AddOrdenInspeccion(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            T_GENM_PROGRAMACION_MEDICO o_Plan = new T_GENM_PROGRAMACION_MEDICO_LN().prd_sel_det_programacion();
            o_Plan.l_T_Mae_Tipo_Lugar = o_Plan.l_T_Mae_Tipo_Lugar.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero && p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Helipuerto).ToList();
            o_Plan.l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_lista_pj_medico().Where(p => o_Programacion.XID_PERSONA_JURIDICA.Contains(p.ID_PERSONA_JURIDICA.ToString())).ToList();

            //o_Programacion.l_T_Genm_Persona_Natural = new T_GENM_PERSONA_NATURAL_LN().prd_get_medico().Where(p => p.ID_PERSONA_NATURAL == VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL).ToList();


            return PartialView(o_Plan);
        }

        [UserSystem]
        public ActionResult ComboInspPlanVigiProgramada(string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_PLAN_MEDICO = "", string XID_ANO = "", int ID_MES = 0, int ID_PERSONA_NATURAL = 0, string XID_AERODROMO = "0")
        {
            List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

            string XID_COORDINACION_TECNICA = x_coordinacion_tecnica_id;

            int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[0], VariablesWeb.AuthKey));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey)));

            int IdPersonaJuridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));
            int IdAerodromo = 0;

            List<int> Id_Persona_Juridica = new List<int>();
            Id_Persona_Juridica.Add(Convert.ToInt32(IdPersonaJuridica));
            
            List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new T_GENM_GIRO_LN().prd_lista_aerodromo_medico(Id_Persona_Juridica);
            l_T_Mae_Aerodromo = l_T_Mae_Aerodromo.Where(p => XID_AERODROMO.Contains(p.ID_AERODROMO.ToString()) && p.ID_AERODROMO != 0).ToList();
            if (l_T_Mae_Aerodromo.Count > 0)
            {
                IdAerodromo = l_T_Mae_Aerodromo[0].ID_AERODROMO;
            }

            List<T_MAE_TIPO_INSPECCION_MEDICO> TiposInsp = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_tip_insp_x_planif(XID_PLAN_MEDICO, ID_GIRO, IdPersonaJuridica, XID_ANO, ID_MES, ID_HABILITACION, ID_PERSONA_NATURAL, IdAerodromo);
            

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, IdAerodromo = IdAerodromo }, JsonRequestBehavior.AllowGet);
        }

        public void ValidarOrdenInspeccion(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            ModelState.Clear();

            if (DataUtil.ObjectToString(o_Programacion.XID_PERSONA_JURIDICA).ToString().Trim().Equals(string.Empty))
            {
                ModelState.AddModelError("XID_PERSONA_JURIDICA", "La persona juridica debe ser seleccionada");
            }
            if (o_Programacion.ID_TIPO_INSPECCION_MEDICO.ToString() == Variables.ValorFalso)
            {
                ModelState.AddModelError("ID_TIPO_INSPECCION_MEDICO", "El campo Tipo Inspección es obligatorio.");
            }
            if (o_Programacion.ID_TIPO_LUGAR_DS.ToString() == Variables.ValorFalso)
            {
                ModelState.AddModelError("ID_TIPO_LUGAR_DS", "El campo Tipo Lugar es obligatorio.");
            }
            else
            {
                if (o_Programacion.ID_TIPO_LUGAR_DS == 883)
                {
                    if (o_Programacion.ID_AERODROMO.ToString() == Variables.ValorFalso)
                    {
                        ModelState.AddModelError("ID_AERODROMO", "El campo Aerodromo es obligatorio.");
                    }
                    else
                    {
                        o_Programacion.ID_LUGAR = o_Programacion.ID_AERODROMO;
                        o_Programacion.XDISTRITO = "";
                    }
                }

                if (o_Programacion.ID_TIPO_LUGAR_DS == 901)
                {
                    if (o_Programacion.ID_HELIPUERTO.ToString() == Variables.ValorFalso)
                    {
                        ModelState.AddModelError("ID_HELIPUERTO", "El campo Helipuerto es obligatorio.");
                    }
                    else
                    {
                        o_Programacion.ID_LUGAR = o_Programacion.ID_HELIPUERTO;
                        o_Programacion.XDISTRITO = "";
                    }
                }

                if (o_Programacion.ID_TIPO_LUGAR_DS == 902)
                {
                    if (String.IsNullOrEmpty(o_Programacion.XDISTRITO))
                    {
                        ModelState.AddModelError("XDISTRITO", "El campo Distrito es obligatorio.");
                    }
                    else
                    {
                        o_Programacion.ID_LUGAR = 0;
                        o_Programacion.XDISTRITO = o_Programacion.XDISTRITO;
                    }
                }
            }
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult SaveOrdenInspeccion(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            ValidarOrdenInspeccion(o_Programacion);
            //o_Actividad.ID_INSPECTOR_OTRO = DataUtil.ObjectToIntTryParse(o_Actividad.ID_INSPECTOR_OTRO);

            var valido = TryUpdateModel<T_GENM_PROGRAMACION_MEDICO>(o_Programacion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    o_Programacion.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;
                    o_Programacion.ID_TIPO_ACTIVIDAD_DS = (int)EnumTipoActividad.Id_Programada;
                    o_Programacion.FLG_ESTADO = true;
                    o_Programacion.FEC_REG = Variables.FechaHoy;
                    o_Programacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_GIRO.Split('^')[0], VariablesWeb.AuthKey));
                    o_Programacion.ID_AERODROMO = Id_Giro != (int)EnumGiro.Id_AerodromoAutorizacion ? 0 : o_Programacion.ID_AERODROMO;

                    result = new T_GENM_PROGRAMACION_MEDICO_LN().prd_inserta_orden_inspeccion(o_Programacion);
                    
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
        public ActionResult CalendarProgramacion(string XID_PROGRAMACION_MEDICO)
        {
            T_GENM_PROGRAMACION_MEDICO o_Programacion = new T_GENM_PROGRAMACION_MEDICO_LN().prd_get_programacion(XID_PROGRAMACION_MEDICO);
            
            return PartialView(o_Programacion);
        }

        [UserSystem]
        public ActionResult SaveProgramacion(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            bool valido = false;
            try
            {
                
                
                o_Programacion.FLG_ESTADO = true;
                o_Programacion.FEC_ACT = Variables.FechaHoy;
                o_Programacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_PROGRAMACION_MEDICO_LN().prd_edita_programacion(o_Programacion);
                valido = Convert.ToBoolean(result["flag"]);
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
            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult VerInspecciones(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            T_GENM_PROGRAMACION_MEDICO o_Plan = new T_GENM_PROGRAMACION_MEDICO_LN().prd_sel_det_programacion();
            o_Plan.l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_lista_pj_medico().Where(p => o_Programacion.XID_PERSONA_JURIDICA.Contains(p.ID_PERSONA_JURIDICA.ToString())).ToList();

            return PartialView(o_Plan);
        }

        [UserSystem]
        public ActionResult GetInspecciones(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            
            o_Programacion.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_GIRO.Split('^')[0], VariablesWeb.AuthKey));
            o_Programacion.ID_HABILITACION = (o_Programacion.XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey)));

            o_Programacion.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Programacion.XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));

            List<int> Id_Persona_Juridica = new List<int>();
            Id_Persona_Juridica.Add(Convert.ToInt32(o_Programacion.ID_PERSONA_JURIDICA));

            List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new T_GENM_GIRO_LN().prd_lista_aerodromo_medico(Id_Persona_Juridica);
            string[] aerodromoIds = o_Programacion.XID_AERODROMO.Split(',');
            l_T_Mae_Aerodromo = l_T_Mae_Aerodromo.Where(p => aerodromoIds.Contains(p.ID_AERODROMO.ToString()) && p.ID_AERODROMO != 0).ToList();
            

            List<T_MAE_TIPO_INSPECCION_MEDICO> TiposInsp = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_get_tip_insp_pv(o_Programacion);

            bool FLG_GIRO = o_Programacion.ID_GIRO == (int)EnumGiro.Id_AerodromoAutorizacion ? true : false;
            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp , FLG_GIRO = FLG_GIRO, l_T_Mae_Aerodromo = l_T_Mae_Aerodromo }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult GetInspeccionesAerodromo(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            bool rpta = true;
            o_Programacion.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_GIRO.Split('^')[0], VariablesWeb.AuthKey));
            o_Programacion.ID_HABILITACION = (o_Programacion.XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_Programacion.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey)));

            o_Programacion.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Programacion.XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));
            o_Programacion.ID_AERODROMO = DataUtil.ObjectToIntTryParse(o_Programacion.XID_AERODROMO);

            List<T_MAE_TIPO_INSPECCION_MEDICO> TiposInsp = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_get_tip_insp_pv(o_Programacion);
                        
            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, rpta = rpta }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridica(string Index = "")
        {
            List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();
            

            if (Index != "")
            {
                List<int> Id_Persona_Juridica = new List<int>();

                foreach (var item in Index.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey);

                    Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                }

                Giros = new T_GENM_GIRO_LN().prd_list_coord_x_giro_habil(coordinacion_tecnica_id, Id_Persona_Juridica);
                
                foreach (var obj in new T_GENM_GIRO_LN().prd_lista_autorizacion_giro(Id_Persona_Juridica))
                {
                    Giros.Add(obj);
                }
            }

            return Json(new { rpta = true, T_GENM_GIRO = Giros }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAerodromos(string Index)
        {
            try
            {
                List<int> Id_Persona_Juridica = new List<int>();

                foreach (var item in Index.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey);

                    Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                }

                List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new T_GENM_GIRO_LN().prd_lista_aerodromo_medico(Id_Persona_Juridica);

                return Json(new
                {
                    rpta = true,
                    l_T_Mae_Aerodromo = l_T_Mae_Aerodromo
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
        [AjaxOnly]
        public JsonResult GetGiroxPJ(string XID_GIRO, string XID_PERSONA_JURIDICA, string XID_HABILITACIONES)
        {
            List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();


            if (XID_PERSONA_JURIDICA != "")
            {
                List<int> Id_Persona_Juridica = new List<int>();

                foreach (var item in XID_PERSONA_JURIDICA.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey);

                    Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                }

                Giros = new T_GENM_GIRO_LN().prd_list_coord_x_giro_habil(coordinacion_tecnica_id, Id_Persona_Juridica);

                foreach (var obj in new T_GENM_GIRO_LN().prd_lista_autorizacion_giro(Id_Persona_Juridica))
                {
                    Giros.Add(obj);
                }
                Giros = Giros.Where(p => XID_GIRO.Contains(p.ID_GIRO.ToString()) && XID_HABILITACIONES.Contains(p.ID_HABILITACION.ToString())).ToList();


            }

            return Json(new { rpta = true, T_GENM_GIRO = Giros }, JsonRequestBehavior.AllowGet);
        }


    }
}
