using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using UtilFactoria;
using UtilesWeb;
using Entidades.Helpers;
using Entidades.Base;
using UtilesMVC;
namespace PDGAC_Integrado.Controllers
{
    public class AeronaveInternacionalController : baseController
    {
        //
        // GET: /Aeronave/
        public T_GENM_AERONAVE_PA o_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA();
        public int Id_Tipo_Modelo_Aeronave = (int)UtilFactoria.EnumMaestras.Id_Tipo_Modelo_Aeronave;
        public int Id_Tipo_Modelo_Motor = (int)UtilFactoria.EnumMaestras.Id_Tipo_Modelo_Motor;
        public int Id_Tipo_Modelo_Helice = (int)UtilFactoria.EnumMaestras.Id_Tipo_Modelo_Helice;
        public int Id_Tipo_Modelo_Trenes = (int)UtilFactoria.EnumMaestras.Id_Tipo_Modelo_Trenes;
        public int Id_Tipo_Modelo_Helicoptero = (int)UtilFactoria.EnumMaestras.Id_Tipo_Modelo_Helicoptero;
        public int Id_ValidaHelicoptero = (int)UtilFactoria.EnumMaestras.Id_ValidaHelicoptero;
        public int Id_TipoUnidadLongitud = (int)UtilFactoria.EnumMaestras.Id_TipoUnidadLongitud;
        public int Id_TipoUnidadPeso = (int)UtilFactoria.EnumMaestras.Id_TipoUnidadPeso;
        public int Id_TipoUnidadVolumen = (int)UtilFactoria.EnumMaestras.Id_TipoUnidadVolumen;
        public int Id_TipoUnidadFrecuencia = (int)UtilFactoria.EnumMaestras.Id_TipoUnidadFrecuencia;
        public int Id_TipoUnidadTiempo = (int)UtilFactoria.EnumMaestras.Id_TipoUnidadTiempo;
        public int Id_TipoUnidadVelocidad = (int)UtilFactoria.EnumMaestras.Id_TipoUnidadVelocidad;

        [UserSystemAttribute]
        private void LlenarCombos()
        {
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_PA = new T_GENM_MODELO_PA_LN().prd_select_modelo_all_pa();

            ViewBag.ListaTipoAeronave = new T_MAE_TIPO_AERONAVE_PA_LN().prd_select_tip_aer_pa();
            ViewBag.ListaFabricante = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();
            ViewBag.ListaCondicionSolicitante = new T_MAE_CONDICION_SOLIC_PA_LN().prd_select_condi_sol_pa();
            ViewBag.ListaSolicitud = new T_GENM_SOLICITUD_AERONAVE_PA_LN().prd_select_sol_aero_pa(2);
            ViewBag.TipoAeronaveDefault = CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey);
            ViewBag.ListaRap = new T_GEND_UTIL_AERONAVE_RAP_PA_LN().prd_select_rap_pa_i();
            
        }
        [UserSystemAttribute]
        public ActionResult RevisionAeronave(string Index = "")
        {
            o_T_Genm_Aeronave_PA.XAERONAVE_PA = Index;

            //CARGA LISTAS
            LlenarCombos();
            List<T_MAE_UNIDAD_MEDIDA> o_T_Mae_Unidad_Medida = new T_MAE_UNIDAD_MEDIDA_LN().prd_select_unidad_medida();
            ViewBag.Listaestadoaeronave = new T_MAE_ESTADO_BANDEJA_INTER_PA_LN().prd_select_est_bandeja_inter_pa();
            ViewBag.EstadoObservado = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);

            if (DataUtil.NullString(o_T_Genm_Aeronave_PA.XAERONAVE_PA).Trim().Equals(string.Empty))
            {
                o_T_Genm_Aeronave_PA.FECHA_FABRICACION = DateTime.Now;
                o_T_Genm_Aeronave_PA.datosSolicitante = new T_GENM_SOLICITANTE_PA();
                o_T_Genm_Aeronave_PA.listaMotores = new List<T_GENM_MOTOR_AERONAVE_PA>();
                o_T_Genm_Aeronave_PA.listaHelices = new List<T_GENM_HELICES_PA>();
                o_T_Genm_Aeronave_PA.listaTrenes = new List<T_GENM_TRENES_PA>();
                o_T_Genm_Aeronave_PA.listaHelicoptero = new List<T_GENM_HELICOPTERO_PA>();
                o_T_Genm_Aeronave_PA.datosTecnicos = new T_GENM_DATOS_TEC_AERONAVE_PA();
                o_T_Genm_Aeronave_PA.datosTanques = new T_GENM_TANQUES_PA();
                o_T_Genm_Aeronave_PA.datoAvionica = new T_GENM_EQUIPO_AVIONICA_PA();
                o_T_Genm_Aeronave_PA.datoOperaciones = new T_GENM_DATOS_OPERACIONALES_PA();
                o_T_Genm_Aeronave_PA.listaDeclaracionConformidad = new T_GENM_DECLA_CONFORMIDAD_PA_LN().prd_select_decla_conformidad();
                o_T_Genm_Aeronave_PA.ID_ESTADO_AERONAVE_PA = 1;
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante = new T_GENM_PERSONA_NATURAL();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante.XPERSONANATURAL = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL.ToString().Trim(), VariablesWeb.AuthKey);
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante.NOMBRE_COMPLETO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante.NUMERO_DOCUMENTO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO;

                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.XPERSONAJURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.NOMBRE_COMERCIAL = VariablesWeb.oT_Genm_Usuario.NOMBRE_COMERCIAL.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.DIRECCION_COMPLETA = VariablesWeb.oT_Genm_Usuario.DIRECCION_COMPLETA.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.RUC = VariablesWeb.oT_Genm_Usuario.RUC;

                T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
                ViewBag.RazonSocial = oT_Genm_Usuario.RAZON_SOCIAL;
                ViewBag.NombreCompleto = oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                ViewBag.ListaModelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
            }
            else
            {
                o_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_select_registro_aero_i_pa(o_T_Genm_Aeronave_PA);

                ViewBag.ListaModelo = new T_MAE_TIPO_MODELO_PA_LN().prd_sel_det_mod_tip_aer_pa(o_T_Genm_Aeronave_PA.XTIPO_AERONAVE_PA, o_T_Genm_Aeronave_PA.XFABRICANTE_PA);
            }
            o_T_Genm_Aeronave_PA.FECHA_INFORMACION = DateTime.Now;

            return View(o_T_Genm_Aeronave_PA);
        }

        [UserSystemAttribute]
        public ActionResult RegistroAeronave(string Index = "")
        {
            o_T_Genm_Aeronave_PA.XAERONAVE_PA = Index;

            //CARGA LISTAS
            LlenarCombos();
            List<T_MAE_UNIDAD_MEDIDA> o_T_Mae_Unidad_Medida = new T_MAE_UNIDAD_MEDIDA_LN().prd_select_unidad_medida();

            string ESTADO_BANDEJA = "";
            string OBSERVACION = "";

            if (DataUtil.NullString(o_T_Genm_Aeronave_PA.XAERONAVE_PA).Trim().Equals(string.Empty))
            {
                o_T_Genm_Aeronave_PA.FECHA_FABRICACION = DateTime.Now;
                o_T_Genm_Aeronave_PA.datosSolicitante = new T_GENM_SOLICITANTE_PA();
                o_T_Genm_Aeronave_PA.listaMotores = new List<T_GENM_MOTOR_AERONAVE_PA>();
                o_T_Genm_Aeronave_PA.listaHelices = new List<T_GENM_HELICES_PA>();
                o_T_Genm_Aeronave_PA.listaTrenes = new List<T_GENM_TRENES_PA>();
                o_T_Genm_Aeronave_PA.listaHelicoptero = new List<T_GENM_HELICOPTERO_PA>();
                o_T_Genm_Aeronave_PA.datosTecnicos = new T_GENM_DATOS_TEC_AERONAVE_PA();
                o_T_Genm_Aeronave_PA.datosTanques = new T_GENM_TANQUES_PA();
                o_T_Genm_Aeronave_PA.datoAvionica = new T_GENM_EQUIPO_AVIONICA_PA();
                o_T_Genm_Aeronave_PA.datoOperaciones = new T_GENM_DATOS_OPERACIONALES_PA();
                o_T_Genm_Aeronave_PA.listaDeclaracionConformidad = new T_GENM_DECLA_CONFORMIDAD_PA_LN().prd_select_decla_conformidad();
                o_T_Genm_Aeronave_PA.ID_ESTADO_AERONAVE_PA = 1;
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante = new T_GENM_PERSONA_NATURAL();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante.XPERSONANATURAL = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL.ToString().Trim(), VariablesWeb.AuthKey);
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante.NOMBRE_COMPLETO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaNaturalSolicitante.NUMERO_DOCUMENTO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO;

                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.XPERSONAJURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.NOMBRE_COMERCIAL = VariablesWeb.oT_Genm_Usuario.NOMBRE_COMERCIAL.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.DIRECCION_COMPLETA = VariablesWeb.oT_Genm_Usuario.DIRECCION_COMPLETA.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.RUC = VariablesWeb.oT_Genm_Usuario.RUC;

                T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
                ViewBag.RazonSocial = oT_Genm_Usuario.RAZON_SOCIAL;
                ViewBag.NombreCompleto = oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                ViewBag.ListaModelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();                
            }
            else
            {
                T_GENM_BANDEJA_INTER_PA o_Bandeja_Inter_PA = new T_GENM_BANDEJA_INTER_PA_LN().prd_sel_bande_inter_aero_pa(o_T_Genm_Aeronave_PA.XAERONAVE_PA);

                ESTADO_BANDEJA = o_Bandeja_Inter_PA.ESTADO_BANDEJA;
                OBSERVACION = o_Bandeja_Inter_PA.OBSERVACION;

                o_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_select_registro_aero_i_pa(o_T_Genm_Aeronave_PA);

                ViewBag.ListaModelo = new T_MAE_TIPO_MODELO_PA_LN().prd_sel_det_mod_tip_aer_pa(o_T_Genm_Aeronave_PA.XTIPO_AERONAVE_PA,o_T_Genm_Aeronave_PA.XFABRICANTE_PA);
            }
            o_T_Genm_Aeronave_PA.FECHA_INFORMACION = DateTime.Now;

            ViewBag.EstadoInternacional = ESTADO_BANDEJA;
            ViewBag.EstadoObservacion = OBSERVACION;

            return View(o_T_Genm_Aeronave_PA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SolicitudAeronave(string XAERONAVEPA)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            int Id_SolicitudAeronaveExclusion = (int)EnumMaestras.Id_SolicitudAeronaveExclusion;

            o_T_Genm_Aeronave_PA.XAERONAVE_PA = XAERONAVEPA;
            o_T_Genm_Aeronave_PA.XSOLICITUD_AERONAVE_PA = CShrapEncryption.EncryptString(Id_SolicitudAeronaveExclusion.ToString(), VariablesWeb.AuthKey);

            try
            {
                listaError = new T_GENM_BANDEJA_INTER_PA_LN().prd_act_sol_aer_int_pa(o_T_Genm_Aeronave_PA);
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
                message = listaError["message"]
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoCorreccion(string XAERONAVEPA)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_CORRECCION_PA> l_Genm_Correccion_PA = new List<T_GENM_CORRECCION_PA>();

            try
            {
                l_Genm_Correccion_PA = new T_GENM_CORRECCION_PA_LN().prd_sel_correccion_pa(XAERONAVEPA);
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
                l_Genm_Correccion_PA = l_Genm_Correccion_PA
            }, JsonRequestBehavior.AllowGet);

        }
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoTipoModelo(string XTIPOMODELO,string XFABRICANTE)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_TIPO_MODELO_PA> l_Genm_Correccion_PA = new List<T_MAE_TIPO_MODELO_PA>();

            try
            {
                l_Genm_Correccion_PA = new T_MAE_TIPO_MODELO_PA_LN().prd_sel_det_mod_tip_aer_pa(XTIPOMODELO, XFABRICANTE);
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
                l_Genm_Correccion_PA = l_Genm_Correccion_PA
            }, JsonRequestBehavior.AllowGet);

        }
        
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult grillasAeronave(string grillasAeronave, string varDatoTec)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor_Aeronave_PA = new List<T_GENM_MOTOR_AERONAVE_PA>();
            List<T_GENM_HELICES_PA> l_Genm_Helices_PA = new List<T_GENM_HELICES_PA>();
            List<T_GENM_TRENES_PA> l_Genm_Trenes_PA = new List<T_GENM_TRENES_PA>();
            List<T_GENM_HELICOPTERO_PA> l_Genm_Helicoptero_PA = new List<T_GENM_HELICOPTERO_PA>();
            List<T_GEND_HELICOP_ROTOR_PRI_PA> l_Gend_HelicopRotorPri_PA = new List<T_GEND_HELICOP_ROTOR_PRI_PA>();
            List<T_GEND_HELICOP_ROTOR_COLA_PA> l_Gend_HelicopRotorCola_PA = new List<T_GEND_HELICOP_ROTOR_COLA_PA>();

            string varDato = "";

            T_GEND_DATOS_UTIL_AERONAVE_PA o_T_Gend_Datos_Util = new T_GEND_DATOS_UTIL_AERONAVE_PA();
            o_T_Gend_Datos_Util.XDATOS_TEC_AERONAVE_PA = varDatoTec;

            try
            {
                if (!o_T_Gend_Datos_Util.XDATOS_TEC_AERONAVE_PA.Trim().Equals(string.Empty))
                {
                    varDato = new T_GEND_DATOS_UTIL_AERONAVE_PA_LN().prd_select_gend_datos_util(o_T_Gend_Datos_Util);
                }

                l_Genm_Motor_Aeronave_PA = new T_GENM_MOTOR_AERONAVE_PA_LN().prd_select_motor_aero_pa(grillasAeronave);
                l_Genm_Helices_PA = new T_GENM_HELICES_PA_LN().prd_select_helices_pa(grillasAeronave);
                l_Genm_Trenes_PA = new T_GENM_TRENES_PA_LN().prd_select_trenes_pa(grillasAeronave);
                l_Genm_Helicoptero_PA = new T_GENM_HELICOPTERO_PA_LN().prd_select_helicoptero_pa(grillasAeronave);
                l_Gend_HelicopRotorPri_PA = new T_GEND_HELICOP_ROTOR_PRI_PA_LN().prd_select_heli_rot_pri_pa(grillasAeronave);
                l_Gend_HelicopRotorCola_PA = new T_GEND_HELICOP_ROTOR_COLA_PA_LN().prd_select_heli_rot_col_pa(grillasAeronave);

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
                l_Genm_Motor_Aeronave_PA = l_Genm_Motor_Aeronave_PA,
                l_Genm_Helices_PA = l_Genm_Helices_PA,
                l_Genm_Trenes_PA = l_Genm_Trenes_PA,
                l_Genm_Helicoptero_PA = l_Genm_Helicoptero_PA,
                l_Gend_HelicopRotorPri_PA = l_Gend_HelicopRotorPri_PA,
                l_Gend_HelicopRotorCola_PA = l_Gend_HelicopRotorCola_PA,
                varDatoUtil = varDato
            }, JsonRequestBehavior.AllowGet);

        }
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveCorreccionInternacional(T_GENM_BANDEJA_INTER_PA oBandejaInter)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
                oBandejaInter.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oBandejaInter.FEC_REG = Variables.FechaHoy;
                oBandejaInter.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oBandejaInter.FEC_ACT = Variables.FechaHoy;
                oBandejaInter.FLG_ESTADO = true;

                new T_GENM_BANDEJA_INTER_PA_LN().prd_actualiza_bandeja_inter_pa(oBandejaInter);

                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);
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
        }
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveGeneral(T_GENM_AERONAVE_PA objAeronave
                                        , T_GENM_SOLICITANTE_PA objSolicitante
                                        , List<T_GEND_DATOS_UTIL_AERO_INTE_PA> objDataUtil
                                        , string divAeronaveP = ""
                                        , string divAeronaveS = ""
                                        , string divSolicitante = ""
                                        , string flagCrAeronaveP = ""
                                        , string flagCrAeronaveS = ""
                                        , string flagCrSolicitante = ""
                                        , string EstadoAeronave = ""
                                      )
        {

            Dictionary<string, object> listaAeronave = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listasolicitante = new Dictionary<string, object>();
            Dictionary<string, object> listaRap = new Dictionary<string, object>();

            try
            {
                objAeronave.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objAeronave.FEC_REG = Variables.FechaHoy;
                objAeronave.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objAeronave.FEC_ACT = Variables.FechaHoy;
                objAeronave.XESTADO_AERONAVE_PA = CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey);
                objAeronave.FECHA_INFORMACION = Variables.FechaHoy;
                objAeronave.FLG_ESTADO = true;

                if (DataUtil.NullString(EstadoAeronave).Trim().Equals("4"))
                {
                    objAeronave.ID_ESTADO_AERONAVE_PA = 4;
                }
                else
                {
                    objAeronave.ID_ESTADO_AERONAVE_PA = 1;
                }

                if (DataUtil.NullString(objAeronave.XAERONAVE_PA).Trim().Equals(string.Empty))
                {
                    listaAeronave = new T_GENM_AERONAVE_PA_LN().prd_inserta_aeronave_pa_i(objAeronave);
                }
                else
                {
                    listaAeronave = new T_GENM_AERONAVE_PA_LN().prd_actualiza_aeronave_pa_i(objAeronave);
                    listaAeronave["Id_Aeronave_PA"] = CShrapEncryption.DecryptString(objAeronave.XAERONAVE_PA, VariablesWeb.AuthKey);
                }

                if (!Convert.ToBoolean(listaAeronave["flag"]))
                {
                    listaError.Add("*", listaAeronave["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    objSolicitante.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objSolicitante.FEC_REG = Variables.FechaHoy;
                    objSolicitante.XAERONAVE_PA = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_PA"].ToString(), VariablesWeb.AuthKey);
                    objSolicitante.XPERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                    objSolicitante.XPERSONA_NATURAL_REPRE = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL.ToString(), VariablesWeb.AuthKey);
                    objSolicitante.FLG_ESTADO = true;
                    objSolicitante.XCONDICION_SOLIC_PA = CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey);
                    if (DataUtil.NullString(objSolicitante.XSOLICITANTE_PA).Trim().Equals(string.Empty))
                    {
                        listasolicitante = new T_GENM_SOLICITANTE_PA_LN().prd_inserta_solicitante_pa(objSolicitante);
                    }
                    else
                    {
                        listasolicitante = new T_GENM_SOLICITANTE_PA_LN().prd_actualiza_solicitante_pa(objSolicitante);
                        listasolicitante["Id_Solicitante_PA"] = CShrapEncryption.DecryptString(objSolicitante.XSOLICITANTE_PA, VariablesWeb.AuthKey);
                    }
                }

                foreach (T_GEND_DATOS_UTIL_AERO_INTE_PA o_T_Gend_Datos_Util in objDataUtil)
                {
                    o_T_Gend_Datos_Util.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Datos_Util.FEC_REG = Variables.FechaHoy;
                    o_T_Gend_Datos_Util.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Datos_Util.FEC_ACT = Variables.FechaHoy;
                    o_T_Gend_Datos_Util.FLG_ESTADO = true;
                    o_T_Gend_Datos_Util.XID_AERONAVE_PA = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_PA"].ToString(), VariablesWeb.AuthKey);
                    listaRap = new T_GEND_DATOS_UTIL_AERO_INTE_PA_LN().prd_insert_gend_dat_util_int(o_T_Gend_Datos_Util);
                }

                if (DataUtil.NullString(EstadoAeronave).Trim().Equals("4"))
                {
                    if (DataUtil.NullString(flagCrAeronaveP).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divAeronaveP;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_PA"].ToString(), VariablesWeb.AuthKey);
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
                    }
                    if (DataUtil.NullString(flagCrAeronaveS).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divAeronaveS;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_PA"].ToString(), VariablesWeb.AuthKey);
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
                    }
                    
                }

                T_GENM_BANDEJA_INTER_PA o_T_Genm_Bandeja = new T_GENM_BANDEJA_INTER_PA();
                o_T_Genm_Bandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.FEC_REG = Variables.FechaHoy;
                o_T_Genm_Bandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.FEC_ACT = Variables.FechaHoy;
                o_T_Genm_Bandeja.FLG_ESTADO = true;
                o_T_Genm_Bandeja.XAERONAVE_PA = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                o_T_Genm_Bandeja.XESTADO_BANDEJA_INTER_PA = CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey);
                new T_GENM_BANDEJA_INTER_PA_LN().prd_inserta_paso_uno_bandeja(o_T_Genm_Bandeja);

                return Json(new
                {
                    rpta = true,
                    aeronave = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_PA"].ToString(), VariablesWeb.AuthKey),
                }, JsonRequestBehavior.AllowGet);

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
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult FilterContacto(string criterio)
        {
            string message = "";

            //public List<BEAutocomplete> prd_lista_contacto_emp(string XPERSONA_JURIDICA, string CRITERIO)
            criterio = "%" + criterio + "%";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_GENM_CONTACTO_LN().prd_lista_contacto_emp(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.ToString(), criterio);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult gridHeliceDataHelicoptero(string Index)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            try
            {
                List<T_GEND_HELICE_HELICOP_PA> l_Gend_Helice_Helicop_PA = new T_GENM_HELICOPTERO_PA_LN().prd_select_helice_helicop_pa(Index);
                List<T_MAE_POS_HELICE_HELICOP_PA> l_Mae_Pos_Helice_Helicop_PA = new T_GENM_HELICOPTERO_PA_LN().prd_select_pos_helice_helic_pa();

                return Json(new
                {
                    rpta = true,
                    l_Gend_Helice_Helicop_PA = l_Gend_Helice_Helicop_PA,
                    l_Mae_Pos_Helice_Helicop_PA = l_Mae_Pos_Helice_Helicop_PA
                }, JsonRequestBehavior.AllowGet);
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
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult dataHeliceDataHelicoptero(string Index)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            try
            {
                T_GEND_HELICE_HELICOP_PA l_Gend_Helice_Helicop_PA = new T_GENM_HELICOPTERO_PA_LN().prd_sel_helice_helicop_pa(Index);
                List<T_GEND_PALA_HELICE_HELICOP_PA> l_Gend_Pala_Helice_Helicop_PA = new T_GENM_HELICOPTERO_PA_LN().prd_select_pala_helice_pa(Index);

                return Json(new
                {
                    rpta = true,
                    l_Gend_Helice_Helicop_PA = l_Gend_Helice_Helicop_PA,
                    l_Gend_Pala_Helice_Helicop_PA = l_Gend_Pala_Helice_Helicop_PA
                }, JsonRequestBehavior.AllowGet);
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
        }

        [UserSystemAttribute]
        [HttpGet]
        public ActionResult ListaCambioMatricula(string Index = "")
        {
            List<T_GENM_DATOS_INSPECCION_PA> l_GENM_DATOS_AERONAVE = new T_GENM_DATOS_INSPECCION_PA_LN().prd_sel_dato_aeroanve(Index);
            ViewData["XMATRICULA_"] = l_GENM_DATOS_AERONAVE[0].MATRICULA;
            ViewData["XNUMEROSERIE_"] = l_GENM_DATOS_AERONAVE[0].NUMERO_SERIE;
            ViewData["XRAZONSOCIAL_"] = l_GENM_DATOS_AERONAVE[0].XRAZONSOCIAL;
            ViewData["XFABRIMODEL_"] = l_GENM_DATOS_AERONAVE[0].XFABRIMODEL;

            ViewData["XAERONAVEPA_"] = Index;

            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveHelicePala(T_GEND_HELICE_HELICOP_PA objHelice
            , List<T_GEND_PALA_HELICE_HELICOP_PA> objPalaHelice
            )
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaHelicop = new Dictionary<string, object>();

            try
            {
                if (objHelice != null)
                {
                    objHelice.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objHelice.FEC_REG = Variables.FechaHoy;
                    objHelice.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objHelice.FEC_ACT = Variables.FechaHoy;
                    objHelice.FLG_ESTADO = true;

                    if (DataUtil.NullString(objHelice.XHELICE_HELICOP_PA).Trim().Equals(string.Empty))
                    {
                        listaHelicop = new T_GENM_HELICOPTERO_PA_LN().prd_insert_helice_helicop_pa(objHelice);
                        objHelice.XHELICE_HELICOP_PA = CShrapEncryption.EncryptString(listaHelicop["IdHeliceHelicop"].ToString(), VariablesWeb.AuthKey);
                    }
                    else
                    {
                        listaHelicop = new T_GENM_HELICOPTERO_PA_LN().prd_act_helice_helicop_pa(objHelice);
                    }
                    if (objPalaHelice != null)
                    {
                        foreach (T_GEND_PALA_HELICE_HELICOP_PA oPala in objPalaHelice)
                        {
                            oPala.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            oPala.FEC_REG = Variables.FechaHoy;
                            oPala.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            oPala.FEC_ACT = Variables.FechaHoy;
                            oPala.FLG_ESTADO = true;
                            oPala.XHELICE_HELICOP_PA = objHelice.XHELICE_HELICOP_PA;
                            if (DataUtil.NullString(oPala.XPALA_HELICE_HELICOP_PA).Trim().Equals(string.Empty))
                            {
                                listaHelicop = new T_GENM_HELICOPTERO_PA_LN().prd_inserta_pala_helice_pa(oPala);
                            }
                            else
                            {
                                listaHelicop = new T_GENM_HELICOPTERO_PA_LN().prd_actualiza_pala_helice_pa(oPala);
                            }
                        }
                    }
                }

                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);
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
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult rapAeronave(string Id_Aeronave)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            string varDato = "";
            T_GEND_DATOS_UTIL_AERO_INTE_PA o_T_Gend_Datos_Util = new T_GEND_DATOS_UTIL_AERO_INTE_PA();
            o_T_Gend_Datos_Util.XID_AERONAVE_PA = Id_Aeronave;

            try
            {
                if (!Id_Aeronave.Trim().Equals(string.Empty))
                {
                    varDato = new T_GEND_DATOS_UTIL_AERO_INTE_PA_LN().prd_select_gend_dat_util_int(o_T_Gend_Datos_Util);
                }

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
                varDatoUtil = varDato                
            }, JsonRequestBehavior.AllowGet);

        }

    }
}
