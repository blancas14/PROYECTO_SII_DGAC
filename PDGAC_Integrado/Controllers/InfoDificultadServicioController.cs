using Entidades;
using Entidades.Base;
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
    public class InfoDificultadServicioController : Controller
    {
        //
        // GET: /InfoDificultadServicio/

        public int Id_Tipo_Modelo_Aeronave = (int)UtilFactoria.EnumMaestras.Id_Tipo_Modelo_Aeronave;
        public int Id_Tipo_Modelo_Motor = (int)UtilFactoria.EnumMaestras.Id_Tipo_Modelo_Motor;
        public int Id_Tipo_Modelo_Helice = (int)UtilFactoria.EnumMaestras.Id_Tipo_Modelo_Helice;
        public int Id_Tipo_Modelo_Trenes = (int)UtilFactoria.EnumMaestras.Id_Tipo_Modelo_Trenes;
        public int Id_Tipo_Modelo_Helicoptero = (int)UtilFactoria.EnumMaestras.Id_Tipo_Modelo_Helicoptero;
        public int Id_ValidaHelicoptero = (int)UtilFactoria.EnumMaestras.Id_ValidaHelicoptero;
        public int Id_Oma = (int)UtilFactoria.EnumCargoIDS.Id_OMA;
        public int Id_Si = (int)UtilFactoria.EnumSituacionIDS.Id_Si;

        [UserSystemAttribute]
        public ActionResult Index(string Index = "")
        {
            T_GENM_AERONAVE_IDS o_GENM_AERONAVE_IDS = null;

            o_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS();

            o_GENM_AERONAVE_IDS.XID_AERONAVE_IDS = Index;
            o_GENM_AERONAVE_IDS.FLG_CARGO = CShrapEncryption.EncryptString(Id_Oma.ToString(), VariablesWeb.AuthKey);
            o_GENM_AERONAVE_IDS.FLG_SITUACION = CShrapEncryption.EncryptString(Id_Si.ToString(), VariablesWeb.AuthKey);
            //CARGA LISTAS
            LlenarCombos();

            o_GENM_AERONAVE_IDS.T_GENM_CONDICION_AERONAVE_IDS = new T_GENM_CONDICION_AERONAVE_IDS_LN().prd_lista_condicion_ids();

            if (DataUtil.NullString(o_GENM_AERONAVE_IDS.XID_AERONAVE_IDS).Trim().Equals(string.Empty))
            {
                o_GENM_AERONAVE_IDS.FECH_REGISTRO = DateTime.Now;
            }
            else
            {
                o_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS_LN().prd_select_aeronave_ids(o_GENM_AERONAVE_IDS);

                ViewBag.ListaModelo = new T_MAE_TIPO_MODELO_PA_LN().prd_sel_det_mod_tip_aer_pa(o_GENM_AERONAVE_IDS.XID_TIPO_AERONAVE_PA, o_GENM_AERONAVE_IDS.XID_FABRICANTE_PA);
            }

            return View("Index", o_GENM_AERONAVE_IDS);
        }

        [UserSystemAttribute]
        private void LlenarCombos()
        {
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_PA = new T_GENM_MODELO_PA_LN().prd_select_modelo_all_pa();

            ViewBag.ListaMaticula = new T_GENM_AERONAVE_PA_LN().prd_sel_matricula_ids();

            ViewBag.ListaTipoAeronave = new T_MAE_TIPO_AERONAVE_PA_LN().prd_select_tip_aer_pa();
            ViewBag.ListaFabricante = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();
                        
            //Razon social
            ViewBag.ListaRazonSocial = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_pa();
            //Modelo
            ViewBag.ListaModelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
                        
            //Origen y Destino
            ViewBag.ListaRutaOrigen = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
            ViewBag.ListaRutaDestino = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();

            ViewBag.ListaFuncionamiento = new T_MAE_FUNCIONAMIENTO_IDS_LN().prd_lista_funcionamiento_ids();
            ViewBag.ListaProcedimiento = new T_MAE_SITUACION_IDS_LN().prd_lista_situacion_ids();

            ViewBag.ListaDefecto = new T_MAE_CAUSA_FALLO_IDS_LN().prd_lista_causa_ids();

            ViewBag.ListaCargoIDS = new T_MAE_CARGO_IDS_LN().prd_lista_cargo_ids();

            ViewBag.ListaSituacion = new T_MAE_SITUACION_IDS_LN().prd_lista_situacion_ids();

            ViewBag.ListaOmaCorrectiva = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_certificado_ids();
            ViewBag.ListaOmaPreventiva = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_certificado_ids();
            
           
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListaMatricula(string Filtro)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_GENM_REPORTE_RAI_LN().prd_BuscaMatriculaRAI(Filtro);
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
        public JsonResult DatosAeronave(string Index)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            string var_Id_Persona_Juridica = "";
            string var_Id_Tipo_Aeronave = "";
            string var_Id_Fabricante = "";            
            string var_Id_Modelo = "";
            string var_Numero_Serie = "";


            List<T_GENM_MOTOR_AERONAVE_IDS> l_Genm_Motor_Aeronave_IDS = new List<T_GENM_MOTOR_AERONAVE_IDS>();
            List<T_GEND_POSICION_MOTOR_PA> l_Genm_Posicion_Motor = new List<T_GEND_POSICION_MOTOR_PA>();
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_Motor = new List<T_GENM_MODELO_PA>();
            List<T_GENM_HELICE_AERONAVE_IDS> l_Genm_Helices_IDS = new List<T_GENM_HELICE_AERONAVE_IDS>();
            List<T_GEND_POSICION_HELICES_PA> l_Genm_Posicion_Helice = new List<T_GEND_POSICION_HELICES_PA>();
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_Helice = new List<T_GENM_MODELO_PA>();
            List<T_GENM_HELICOPTERO_AERONAVE_IDS> l_Genm_Helicoptero_IDS = new List<T_GENM_HELICOPTERO_AERONAVE_IDS>();
            List<T_GEND_POSICION_HELICOPTERO_PA> l_Genm_Posicion_Helicoptero = new List<T_GEND_POSICION_HELICOPTERO_PA>();
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_Helicoptero = new List<T_GENM_MODELO_PA>();
            List<T_MAE_TIPO_HELICOPTERO_PA> l_T_Mae_Tipo_Helicoptero = new List<T_MAE_TIPO_HELICOPTERO_PA>();            
            List<T_MAE_TIPO_MODELO_PA> l_Mae_Tipo_Modelo = new List<T_MAE_TIPO_MODELO_PA>();
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_PA = new List<T_GENM_MODELO_PA>();
            List<T_GENM_FABRICANTE_PA> l_T_Genm_Fabricante = new List<T_GENM_FABRICANTE_PA>();

            

            T_GENM_AERONAVE_PA o_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA();
            o_T_Genm_Aeronave_PA.XAERONAVE_PA = Index;
            o_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_sel_parque_aero_extranet(o_T_Genm_Aeronave_PA);

            
            /*
            
            List<T_GENM_TRENES_PA> l_Genm_Trenes_PA = new List<T_GENM_TRENES_PA>();
            List<T_GENM_HELICOPTERO_PA> l_Genm_Helicoptero_PA = new List<T_GENM_HELICOPTERO_PA>();
            List<T_GEND_HELICOP_ROTOR_PRI_PA> l_Gend_HelicopRotorPri_PA = new List<T_GEND_HELICOP_ROTOR_PRI_PA>();
            List<T_GEND_HELICOP_ROTOR_COLA_PA> l_Gend_HelicopRotorCola_PA = new List<T_GEND_HELICOP_ROTOR_COLA_PA>();
            List<T_GENM_REGISTRADOR_VUELO> l_Genm_Registrador_Vuelo = new List<T_GENM_REGISTRADOR_VUELO>();
            string varDato = "";
            */

            StringBuilder StrMotor = new StringBuilder();
            StringBuilder StrHelice = new StringBuilder();
            StringBuilder StrHelicoptero = new StringBuilder();
            
            

            try
            {
                l_T_Genm_Modelo_PA = new T_GENM_MODELO_PA_LN().prd_select_modelo_all_pa();

                l_T_Genm_Fabricante = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();
                l_Mae_Tipo_Modelo = new T_MAE_TIPO_MODELO_PA_LN().prd_sel_det_mod_tip_aer_pa(o_T_Genm_Aeronave_PA.XTIPO_AERONAVE_PA, o_T_Genm_Aeronave_PA.XFABRICANTE_PA);

                
                var_Numero_Serie = o_T_Genm_Aeronave_PA.NUMERO_SERIE;
                var_Id_Persona_Juridica = o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.XPERSONAJURIDICA;
                var_Id_Tipo_Aeronave = o_T_Genm_Aeronave_PA.XTIPO_AERONAVE_PA;
                var_Id_Fabricante = o_T_Genm_Aeronave_PA.XFABRICANTE_PA;
                var_Id_Modelo = o_T_Genm_Aeronave_PA.XMODELO_PA;

                
                //MOTOR
                l_Genm_Motor_Aeronave_IDS = new T_GENM_MOTOR_AERONAVE_IDS_LN().prd_select_motor_aero_pa(Index);
                l_Genm_Posicion_Motor = new T_GEND_POSICION_MOTOR_PA_LN().prd_select_posicion_motor_pa();
                l_T_Genm_Modelo_Motor = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Motor.ToString(), VariablesWeb.AuthKey).ToString()).ToList();
                
                //HELICE
                l_Genm_Helices_IDS = new T_GENM_HELICE_AERONAVE_IDS_LN().prd_select_helices_pa(Index);
                l_Genm_Posicion_Helice = new T_GEND_POSICION_HELICES_PA_LN().prd_select_pos_helice_pa();
                l_T_Genm_Modelo_Helice = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Helice.ToString(), VariablesWeb.AuthKey).ToString()).ToList();
                
                //HELICOPTERO
                l_Genm_Helicoptero_IDS = new T_GENM_HELICOPTERO_AERONAVE_IDS_LN().prd_select_helicoptero_pa(Index);
                l_Genm_Posicion_Helicoptero = new T_GEND_POSICION_HELICOPTERO_PA_LN().prd_select_pos_helico_pa();
                l_T_Mae_Tipo_Helicoptero = new T_MAE_TIPO_HELICOPTERO_PA_LN().prd_select_tip_helico_pa();
                l_T_Genm_Modelo_Helicoptero = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Helicoptero.ToString(), VariablesWeb.AuthKey).ToString()).ToList();

                StrMotor = new T_GENM_AERONAVE_IDS_LN().prd_list_motor(l_Genm_Motor_Aeronave_IDS, l_Genm_Posicion_Motor, l_T_Genm_Fabricante, l_T_Genm_Modelo_Motor);
                StrHelice = new T_GENM_AERONAVE_IDS_LN().prd_list_helice(l_Genm_Helices_IDS, l_Genm_Posicion_Helice, l_T_Genm_Fabricante, l_T_Genm_Modelo_Helice);
                StrHelicoptero = new T_GENM_AERONAVE_IDS_LN().prd_list_helicoptero(l_Genm_Helicoptero_IDS, l_Genm_Posicion_Helicoptero, l_T_Mae_Tipo_Helicoptero, l_T_Genm_Fabricante, l_T_Genm_Modelo_Helicoptero);
                /*
                if (!o_T_Gend_Datos_Util.XDATOS_TEC_AERONAVE_PA.Trim().Equals(string.Empty))
                {
                    varDato = new T_GEND_DATOS_UTIL_AERONAVE_PA_LN().prd_select_gend_datos_util(o_T_Gend_Datos_Util);
                }

                
                
                l_Genm_Trenes_PA = new T_GENM_TRENES_PA_LN().prd_select_trenes_pa(grillasAeronave);
                l_Genm_Helicoptero_PA = new T_GENM_HELICOPTERO_PA_LN().prd_select_helicoptero_pa(grillasAeronave);
                l_Gend_HelicopRotorPri_PA = new T_GEND_HELICOP_ROTOR_PRI_PA_LN().prd_select_heli_rot_pri_pa(grillasAeronave);
                l_Gend_HelicopRotorCola_PA = new T_GEND_HELICOP_ROTOR_COLA_PA_LN().prd_select_heli_rot_col_pa(grillasAeronave);
                l_Genm_Registrador_Vuelo = new T_GENM_REGISTRADOR_VUELO_LN().prd_select_registrador_vuelo(grillasAeronave);
                */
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
                var_Numero_Serie = var_Numero_Serie,
                var_Id_Persona_Juridica = var_Id_Persona_Juridica,
                var_Id_Tipo_Aeronave = var_Id_Tipo_Aeronave,
                var_Id_Fabricante = var_Id_Fabricante,
                var_Id_Modelo = var_Id_Modelo,
                l_T_Genm_Fabricante = l_T_Genm_Fabricante,
                l_Mae_Tipo_Modelo = l_Mae_Tipo_Modelo,
                l_Genm_Posicion_Motor = l_Genm_Posicion_Motor,
                l_Genm_Posicion_Helice = l_Genm_Posicion_Helice,                
                l_Genm_Posicion_Helicoptero = l_Genm_Posicion_Helicoptero,
                l_T_Mae_Tipo_Helicoptero = l_T_Mae_Tipo_Helicoptero,
                StrMotor = StrMotor.ToString().Trim(),
                StrHelice = StrHelice.ToString().Trim(),
                StrHelicoptero = StrHelicoptero.ToString().Trim(),
                l_T_Genm_Modelo_Motor = l_T_Genm_Modelo_Motor,
                l_T_Genm_Modelo_Helice = l_T_Genm_Modelo_Helice,
                l_T_Genm_Modelo_Helicoptero = l_T_Genm_Modelo_Helicoptero              
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarMaestras()
        {
            try
            {
                StringBuilder StrCondicion = new StringBuilder();

                List<T_MAE_COMPONENTE_PARTE_IDS> l_MAE_COMPONENTE_PARTE_IDS = new List<T_MAE_COMPONENTE_PARTE_IDS>();
                List<T_GENM_CONDICION_AERONAVE_IDS> l_GENM_CONDICION_AERONAVE_IDS = new List<T_GENM_CONDICION_AERONAVE_IDS>();
                List<T_MAE_SITUACION_IDS> l_T_MAE_SITUACION_IDS = new List<T_MAE_SITUACION_IDS>();
                List<T_MAE_CODIGO_ATA> l_T_Mae_Codigo_ATA = new List<T_MAE_CODIGO_ATA>();
                List<T_MAE_SUB_CODIGO_ATA> l_T_Mae_Sub_Codigo_ATA = new List<T_MAE_SUB_CODIGO_ATA>();

                l_MAE_COMPONENTE_PARTE_IDS = new T_MAE_COMPONENTE_PARTE_IDS_LN().prd_lista_componente_ids();

                l_GENM_CONDICION_AERONAVE_IDS = new T_GENM_CONDICION_AERONAVE_IDS_LN().prd_lista_condicion_ids();
                l_T_MAE_SITUACION_IDS = new T_MAE_SITUACION_IDS_LN().prd_lista_situacion_ids();
                l_T_Mae_Codigo_ATA = new T_MAE_CODIGO_ATA_LN().prd_sel_cod_ata_ids();
                l_T_Mae_Sub_Codigo_ATA = new T_MAE_SUB_CODIGO_ATA_LN().prd_sel_sub_cod_ata_ids();

                StrCondicion = new T_GENM_AERONAVE_IDS_LN().prd_list_condicion(l_GENM_CONDICION_AERONAVE_IDS, l_T_MAE_SITUACION_IDS); 


                return Json(new
                {
                    rpta = true,
                    l_MAE_COMPONENTE_PARTE_IDS = l_MAE_COMPONENTE_PARTE_IDS,
                    StrCondicion = StrCondicion.ToString().Trim(),
                    l_T_Mae_Codigo_ATA = l_T_Mae_Codigo_ATA,
                    l_T_Mae_Sub_Codigo_ATA = l_T_Mae_Sub_Codigo_ATA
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
        public JsonResult SaveGeneral(T_GENM_AERONAVE_IDS objAeronave, List<T_GENM_MOTOR_AERONAVE_IDS> ListMotor, List<T_GENM_HELICE_AERONAVE_IDS> ListHelice, List<T_GENM_HELICOPTERO_AERONAVE_IDS> ListHelicoptero)
        {

            Dictionary<string, object> listaAeronave = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaMotor = new Dictionary<string, object>();
            Dictionary<string, object> listaHelice = new Dictionary<string, object>();
            Dictionary<string, object> listaHelicoptero = new Dictionary<string, object>();

            try
            {
                objAeronave.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objAeronave.FEC_REG = Variables.FechaHoy;
                objAeronave.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objAeronave.FEC_ACT = Variables.FechaHoy;                
                objAeronave.FLG_ESTADO = true;


                if (DataUtil.NullString(objAeronave.XID_AERONAVE_IDS).Trim().Equals(string.Empty))
                {
                    listaAeronave = new T_GENM_AERONAVE_IDS_LN().prd_inserta_aeronave_ids(objAeronave);
                }
                else
                {
                    listaAeronave = new T_GENM_AERONAVE_IDS_LN().prd_update_aeronave_ids(objAeronave);
                    listaAeronave["Id_Aeronave_IDS"] = CShrapEncryption.DecryptString(objAeronave.XID_AERONAVE_IDS, VariablesWeb.AuthKey);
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
                    if (ListMotor != null)
                    {
                        foreach (T_GENM_MOTOR_AERONAVE_IDS objMotor in ListMotor)
                        {
                            if (DataUtil.NullString(objMotor.XID_MOTOR_AERONAVE_IDS).Trim().Equals(string.Empty))
                            {
                                objMotor.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                objMotor.FEC_REG = Variables.FechaHoy;
                                objMotor.FLG_ESTADO = true;
                                objMotor.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_IDS"].ToString(), VariablesWeb.AuthKey);
                                listaMotor = new T_GENM_MOTOR_AERONAVE_IDS_LN().prd_inserta_motor_aero_ids(objMotor);

                            }
                            else
                            {
                                objMotor.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                objMotor.FEC_ACT = Variables.FechaHoy;
                                objMotor.FLG_ESTADO = true;                                
                                listaMotor = new T_GENM_MOTOR_AERONAVE_IDS_LN().prd_update_motor_aero_ids(objMotor);

                            }

                            if (!Convert.ToBoolean(listaMotor["flag"]))
                            {
                                listaError.Add("*", listaMotor["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = listaError
                                }, JsonRequestBehavior.AllowGet);
                            }


                        }
                    }

                    if (ListHelice != null)
                    {
                        foreach (T_GENM_HELICE_AERONAVE_IDS objHelice in ListHelice)
                        {
                            if (DataUtil.NullString(objHelice.XID_HELICE_AERONAVE_IDS).Trim().Equals(string.Empty))
                            {
                                objHelice.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                objHelice.FEC_REG = Variables.FechaHoy;
                                objHelice.FLG_ESTADO = true;
                                objHelice.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_IDS"].ToString(), VariablesWeb.AuthKey);
                                listaHelice = new T_GENM_HELICE_AERONAVE_IDS_LN().prd_inserta_helice_aero_ids(objHelice);

                            }
                            else
                            {
                                objHelice.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                objHelice.FEC_ACT = Variables.FechaHoy;
                                objHelice.FLG_ESTADO = true;
                                listaHelice = new T_GENM_HELICE_AERONAVE_IDS_LN().prd_update_helice_aero_ids(objHelice);
                            }

                            if (!Convert.ToBoolean(listaHelice["flag"]))
                            {
                                listaError.Add("*", listaHelice["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = listaError
                                }, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }

                    if (ListHelicoptero != null)
                    {
                        foreach (T_GENM_HELICOPTERO_AERONAVE_IDS objHelicoptero in ListHelicoptero)
                        {
                            if (DataUtil.NullString(objHelicoptero.XID_HELICOPTERO_AERONAVE_IDS).Trim().Equals(string.Empty))
                            {
                                objHelicoptero.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                objHelicoptero.FEC_REG = Variables.FechaHoy;
                                objHelicoptero.FLG_ESTADO = true;
                                objHelicoptero.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_IDS"].ToString(), VariablesWeb.AuthKey);
                                listaHelicoptero = new T_GENM_HELICOPTERO_AERONAVE_IDS_LN().prd_inserta_helicop_aero_ids(objHelicoptero);

                            }
                            else
                            {
                                objHelicoptero.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                objHelicoptero.FEC_ACT = Variables.FechaHoy;
                                objHelicoptero.FLG_ESTADO = true;
                                listaHelicoptero = new T_GENM_HELICOPTERO_AERONAVE_IDS_LN().prd_update_helicop_aero_ids(objHelicoptero);

                            }

                            if (!Convert.ToBoolean(listaHelicoptero["flag"]))
                            {
                                listaError.Add("*", listaHelicoptero["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = listaError
                                }, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }
                    

                }

                
                return Json(new
                {
                    rpta = true,
                    aeronave = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_IDS"].ToString(), VariablesWeb.AuthKey)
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
        public JsonResult SaveSuceso(List<T_GENM_COMPONENTE_FALLA_IDS> ListComponenteFalla, T_GENM_SUCESO_AERONAVE_IDS objSuceso, string objAeronaveIDS)
        {

            Dictionary<string, object> listaComponenteFalla = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaSuceso = new Dictionary<string, object>();
            
            try
            {

                foreach (T_GENM_COMPONENTE_FALLA_IDS objComponenteFalla in ListComponenteFalla)
                {

                    if (DataUtil.NullString(objComponenteFalla.XID_COMPONENTE_FALLA_IDS).Trim().Equals(string.Empty))
                    {
                        objComponenteFalla.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objComponenteFalla.FEC_REG = Variables.FechaHoy;
                        objComponenteFalla.FLG_ESTADO = true;
                        objComponenteFalla.XID_AERONAVE_IDS = objAeronaveIDS;
                        listaComponenteFalla = new T_GENM_COMPONENTE_FALLA_IDS_LN().prd_inserta_comp_falla_ids(objComponenteFalla);

                    }
                    else
                    {
                        objComponenteFalla.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objComponenteFalla.FEC_ACT = Variables.FechaHoy;
                        objComponenteFalla.FLG_ESTADO = true;
                        objComponenteFalla.XID_AERONAVE_IDS = objAeronaveIDS;
                        listaComponenteFalla = new T_GENM_COMPONENTE_FALLA_IDS_LN().prd_update_comp_falla_ids(objComponenteFalla);
                    }

                    if (!Convert.ToBoolean(listaComponenteFalla["flag"]))
                    {
                        listaError.Add("*", listaComponenteFalla["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }


                }


                if (DataUtil.NullString(objSuceso.XID_SUCESO_AERONAVE_IDS).Trim().Equals(string.Empty))
                {
                    objSuceso.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objSuceso.FEC_REG = Variables.FechaHoy;
                    objSuceso.FLG_ESTADO = true;
                    objSuceso.XID_AERONAVE_IDS = objAeronaveIDS;
                    listaSuceso = new T_GENM_SUCESO_AERONAVE_IDS_LN().prd_inserta_suceso_ids(objSuceso);
                }
                else
                {
                    objSuceso.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objSuceso.FEC_ACT = Variables.FechaHoy;
                    objSuceso.FLG_ESTADO = true;
                    objSuceso.XID_AERONAVE_IDS = objAeronaveIDS;
                    listaSuceso = new T_GENM_SUCESO_AERONAVE_IDS_LN().prd_update_suceso_ids(objSuceso);
                    listaSuceso["Id_Suceso_Aer_IDS"] = CShrapEncryption.DecryptString(objSuceso.XID_SUCESO_AERONAVE_IDS, VariablesWeb.AuthKey);
                }

                if (!Convert.ToBoolean(listaSuceso["flag"]))
                {
                    listaError.Add("*", listaSuceso["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }


                return Json(new
                {
                    rpta = true,
                    suceso = CShrapEncryption.EncryptString(listaSuceso["Id_Suceso_Aer_IDS"].ToString(), VariablesWeb.AuthKey)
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
        public JsonResult SaveCorrectiva(T_GENM_ACCION_CORRECTIVA_IDS objCorrectiva, List<T_GENM_COMPO_CORRECTIVA_IDS> ListCompoCorrectiva, string objAeronaveIDS)
        {

            Dictionary<string, object> listaCorrectiva = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaCompCorrectiva = new Dictionary<string, object>();

            try
            {

                if (DataUtil.NullString(objCorrectiva.XID_ACCION_CORRECTIVA_IDS).Trim().Equals(string.Empty))
                {
                    objCorrectiva.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objCorrectiva.FEC_REG = Variables.FechaHoy;
                    objCorrectiva.FLG_ESTADO = true;
                    objCorrectiva.XID_AERONAVE_IDS = objAeronaveIDS;

                    if (Convert.ToInt32(CShrapEncryption.DecryptString(objCorrectiva.XID_CARGO_IDS, VariablesWeb.AuthKey)) == (int)EnumCargoIDS.Id_OMA)
                    {
                        objCorrectiva.XID_PERSONA_JURIDICA = objCorrectiva.XID_PERSONA_JURIDICA.Split('^')[0].ToString();
                    }
                    else
                    {
                        objCorrectiva.XID_PERSONA_JURIDICA = null;
                    }
                                        
                    listaCorrectiva = new T_GENM_ACCION_CORRECTIVA_IDS_LN().prd_inserta_correctiva_ids(objCorrectiva);
                }
                else
                {
                    objCorrectiva.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objCorrectiva.FEC_ACT = Variables.FechaHoy;
                    objCorrectiva.FLG_ESTADO = true;
                    objCorrectiva.XID_AERONAVE_IDS = objAeronaveIDS;

                    if (Convert.ToInt32(CShrapEncryption.DecryptString(objCorrectiva.XID_CARGO_IDS, VariablesWeb.AuthKey)) == (int)EnumCargoIDS.Id_OMA)
                    {
                        objCorrectiva.XID_PERSONA_JURIDICA = objCorrectiva.XID_PERSONA_JURIDICA.Split('^')[0].ToString();
                    }
                    else
                    {
                        objCorrectiva.XID_PERSONA_JURIDICA = null;
                    }

                    
                    listaCorrectiva = new T_GENM_ACCION_CORRECTIVA_IDS_LN().prd_update_correctiva_ids(objCorrectiva);
                    listaCorrectiva["Id_Correctiva_IDS"] = CShrapEncryption.DecryptString(objCorrectiva.XID_ACCION_CORRECTIVA_IDS, VariablesWeb.AuthKey);
                }

                if (!Convert.ToBoolean(listaCorrectiva["flag"]))
                {
                    listaError.Add("*", listaCorrectiva["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }


                if (ListCompoCorrectiva != null)
                {
                    foreach (T_GENM_COMPO_CORRECTIVA_IDS objCompoCorrectiva in ListCompoCorrectiva)
                    {

                        if (DataUtil.NullString(objCompoCorrectiva.XID_COMPO_CORRECTIVA_IDS).Trim().Equals(string.Empty))
                        {
                            objCompoCorrectiva.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            objCompoCorrectiva.FEC_REG = Variables.FechaHoy;
                            objCompoCorrectiva.FLG_ESTADO = true;
                            objCompoCorrectiva.XID_AERONAVE_IDS = objAeronaveIDS;
                            listaCompCorrectiva = new T_GENM_COMPO_CORRECTIVA_IDS_LN().prd_inserta_comp_correct_ids(objCompoCorrectiva);

                        }
                        else
                        {
                            objCompoCorrectiva.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            objCompoCorrectiva.FEC_ACT = Variables.FechaHoy;
                            objCompoCorrectiva.FLG_ESTADO = true;
                            objCompoCorrectiva.XID_AERONAVE_IDS = objAeronaveIDS;
                            listaCompCorrectiva = new T_GENM_COMPO_CORRECTIVA_IDS_LN().prd_update_comp_correct_ids(objCompoCorrectiva);

                        }

                        if (!Convert.ToBoolean(listaCompCorrectiva["flag"]))
                        {
                            listaError.Add("*", listaCompCorrectiva["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = listaError
                            }, JsonRequestBehavior.AllowGet);
                        }


                    }
                }

                

                return Json(new
                {
                    rpta = true,
                    correctiva = CShrapEncryption.EncryptString(listaCorrectiva["Id_Correctiva_IDS"].ToString(), VariablesWeb.AuthKey)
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
        public JsonResult SavePreventiva(List<T_GENM_CONDICION_AERONAVE_IDS> ListCondicion, T_GENM_ACCION_PREVENTIVA_IDS objPreventiva, string objAeronaveIDS)
        {

            Dictionary<string, object> listaCondicion = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaPreventiva = new Dictionary<string, object>();

            try
            {

                foreach (T_GENM_CONDICION_AERONAVE_IDS objCondicion in ListCondicion)
                {

                    if (DataUtil.NullString(objCondicion.XID_CONDICION_AERONAVE_IDS).Trim().Equals(string.Empty))
                    {
                        objCondicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCondicion.FEC_REG = Variables.FechaHoy;
                        objCondicion.FLG_ESTADO = true;
                        objCondicion.XID_AERONAVE_IDS = objAeronaveIDS;
                        listaCondicion = new T_GENM_CONDICION_AERONAVE_IDS_LN().prd_inserta_condicion_aer_ids(objCondicion);

                    }
                    else
                    {
                        objCondicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCondicion.FEC_ACT = Variables.FechaHoy;
                        objCondicion.FLG_ESTADO = true;
                        objCondicion.XID_AERONAVE_IDS = objAeronaveIDS;
                        listaCondicion = new T_GENM_CONDICION_AERONAVE_IDS_LN().prd_update_condicion_aer_ids(objCondicion);

                    }

                    if (!Convert.ToBoolean(listaCondicion["flag"]))
                    {
                        listaError.Add("*", listaCondicion["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }


                }

                if (DataUtil.NullString(objPreventiva.XID_ACCION_PREVENTIVA_IDS).Trim().Equals(string.Empty))
                {
                    objPreventiva.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objPreventiva.FEC_REG = Variables.FechaHoy;
                    objPreventiva.FLG_ESTADO = true;
                    objPreventiva.XID_AERONAVE_IDS = objAeronaveIDS;

                    if (Convert.ToInt32(CShrapEncryption.DecryptString(objPreventiva.XID_CARGO_IDS, VariablesWeb.AuthKey)) == (int)EnumCargoIDS.Id_OMA)
                    {
                        objPreventiva.XID_PERSONA_JURIDICA = objPreventiva.XID_PERSONA_JURIDICA.Split('^')[0].ToString();                    
                    }
                    else
                    {
                        objPreventiva.XID_PERSONA_JURIDICA = null;
                    }

                    
                    listaPreventiva = new T_GENM_ACCION_PREVENTIVA_IDS_LN().prd_inserta_preventiva_ids(objPreventiva);
                }
                else
                {
                    objPreventiva.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objPreventiva.FEC_ACT = Variables.FechaHoy;
                    objPreventiva.FLG_ESTADO = true;
                    objPreventiva.XID_AERONAVE_IDS = objAeronaveIDS;

                    if (Convert.ToInt32(CShrapEncryption.DecryptString(objPreventiva.XID_CARGO_IDS, VariablesWeb.AuthKey)) == (int)EnumCargoIDS.Id_OMA)
                    {
                        objPreventiva.XID_PERSONA_JURIDICA = objPreventiva.XID_PERSONA_JURIDICA.Split('^')[0].ToString();
                    }
                    else
                    {
                        objPreventiva.XID_PERSONA_JURIDICA = null;
                    }

                    
                    listaPreventiva = new T_GENM_ACCION_PREVENTIVA_IDS_LN().prd_update_preventiva_ids(objPreventiva);
                }

                if (!Convert.ToBoolean(listaPreventiva["flag"]))
                {
                    listaError.Add("*", listaPreventiva["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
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
        public JsonResult tablesAeronave(string Index, string varDatoTec)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_FABRICANTE_PA> l_T_Genm_Fabricante = new List<T_GENM_FABRICANTE_PA>();
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_PA = new List<T_GENM_MODELO_PA>();
            List<T_GENM_MOTOR_AERONAVE_IDS> l_Genm_Motor_Aeronave_IDS = new List<T_GENM_MOTOR_AERONAVE_IDS>();
            List<T_GEND_POSICION_MOTOR_PA> l_Genm_Posicion_Motor = new List<T_GEND_POSICION_MOTOR_PA>();
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_Motor = new List<T_GENM_MODELO_PA>();
            List<T_GENM_HELICE_AERONAVE_IDS> l_Genm_Helices_IDS = new List<T_GENM_HELICE_AERONAVE_IDS>();
            List<T_GEND_POSICION_HELICES_PA> l_Genm_Posicion_Helice = new List<T_GEND_POSICION_HELICES_PA>();
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_Helice = new List<T_GENM_MODELO_PA>();
            List<T_GENM_HELICOPTERO_AERONAVE_IDS> l_Genm_Helicoptero_IDS = new List<T_GENM_HELICOPTERO_AERONAVE_IDS>();
            List<T_GEND_POSICION_HELICOPTERO_PA> l_Genm_Posicion_Helicoptero = new List<T_GEND_POSICION_HELICOPTERO_PA>();
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_Helicoptero = new List<T_GENM_MODELO_PA>();
            List<T_MAE_TIPO_HELICOPTERO_PA> l_T_Mae_Tipo_Helicoptero = new List<T_MAE_TIPO_HELICOPTERO_PA>();
            List<T_GENM_COMPONENTE_FALLA_IDS> l_T_Genm_Compon_Falla_IDS = new List<T_GENM_COMPONENTE_FALLA_IDS>();
            List<T_MAE_CODIGO_ATA> l_T_Mae_Codigo_ATA = new List<T_MAE_CODIGO_ATA>();
            List<T_MAE_SUB_CODIGO_ATA> l_T_Mae_Sub_Codigo_ATA = new List<T_MAE_SUB_CODIGO_ATA>();
            List<T_MAE_COMPONENTE_PARTE_IDS> l_T_Mae_Componente_Parte_IDS = new List<T_MAE_COMPONENTE_PARTE_IDS>();
            List<T_GENM_COMPO_CORRECTIVA_IDS> l_T_Genm_Compo_Correctiva_IDS = new List<T_GENM_COMPO_CORRECTIVA_IDS>();
            List<T_GENM_CONDICION_AERONAVE_IDS> l_GENM_CONDICION_AERONAVE_IDS = new List<T_GENM_CONDICION_AERONAVE_IDS>();
            List<T_MAE_SITUACION_IDS> l_T_MAE_SITUACION_IDS = new List<T_MAE_SITUACION_IDS>();

            StringBuilder StrMotor = new StringBuilder();
            StringBuilder StrHelice = new StringBuilder();
            StringBuilder StrHelicoptero = new StringBuilder();
            StringBuilder StrComponenteFalla = new StringBuilder();
            StringBuilder StrCompCorrectiva = new StringBuilder();
            StringBuilder StrCondicion = new StringBuilder();

            try
            {
                l_T_Genm_Modelo_PA = new T_GENM_MODELO_PA_LN().prd_select_modelo_all_pa();
                l_T_Genm_Fabricante = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();
                //Motor
                l_Genm_Motor_Aeronave_IDS = new T_GENM_MOTOR_AERONAVE_IDS_LN().prd_select_motor_aero_ids(Index);
                l_Genm_Posicion_Motor = new T_GEND_POSICION_MOTOR_PA_LN().prd_select_posicion_motor_pa();
                l_T_Genm_Modelo_Motor = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Motor.ToString(), VariablesWeb.AuthKey).ToString()).ToList();

                //HELICE
                l_Genm_Helices_IDS = new T_GENM_HELICE_AERONAVE_IDS_LN().prd_select_helices_ids(Index);
                l_Genm_Posicion_Helice = new T_GEND_POSICION_HELICES_PA_LN().prd_select_pos_helice_pa();
                l_T_Genm_Modelo_Helice = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Helice.ToString(), VariablesWeb.AuthKey).ToString()).ToList();

                //HELICOPTERO
                l_Genm_Helicoptero_IDS = new T_GENM_HELICOPTERO_AERONAVE_IDS_LN().prd_select_helicoptero_ids(Index);
                l_Genm_Posicion_Helicoptero = new T_GEND_POSICION_HELICOPTERO_PA_LN().prd_select_pos_helico_pa();
                l_T_Mae_Tipo_Helicoptero = new T_MAE_TIPO_HELICOPTERO_PA_LN().prd_select_tip_helico_pa();
                l_T_Genm_Modelo_Helicoptero = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Helicoptero.ToString(), VariablesWeb.AuthKey).ToString()).ToList();

                //COMPONENTE FALLA
                l_T_Genm_Compon_Falla_IDS = new T_GENM_COMPONENTE_FALLA_IDS_LN().prd_select_componente_ids(Index);
                l_T_Mae_Codigo_ATA = new T_MAE_CODIGO_ATA_LN().prd_sel_cod_ata_ids();
                l_T_Mae_Sub_Codigo_ATA = new T_MAE_SUB_CODIGO_ATA_LN().prd_sel_sub_cod_ata_ids();
                l_T_Mae_Componente_Parte_IDS = new T_MAE_COMPONENTE_PARTE_IDS_LN().prd_lista_componente_ids();

                //COMPONENTE CORRECTIVA
                l_T_Genm_Compo_Correctiva_IDS = new T_GENM_COMPO_CORRECTIVA_IDS_LN().prd_sel_comp_correctiva_ids(Index);

                //CONDICION AERONAVE
                l_GENM_CONDICION_AERONAVE_IDS = new T_GENM_CONDICION_AERONAVE_IDS_LN().prd_lista_condicion_aer_ids(Index);
                l_T_MAE_SITUACION_IDS = new T_MAE_SITUACION_IDS_LN().prd_lista_situacion_ids();

               

                StrMotor = new T_GENM_AERONAVE_IDS_LN().prd_list_motor(l_Genm_Motor_Aeronave_IDS, l_Genm_Posicion_Motor, l_T_Genm_Fabricante, l_T_Genm_Modelo_Motor);
                StrHelice = new T_GENM_AERONAVE_IDS_LN().prd_list_helice(l_Genm_Helices_IDS, l_Genm_Posicion_Helice, l_T_Genm_Fabricante, l_T_Genm_Modelo_Helice);
                StrHelicoptero = new T_GENM_AERONAVE_IDS_LN().prd_list_helicoptero(l_Genm_Helicoptero_IDS, l_Genm_Posicion_Helicoptero, l_T_Mae_Tipo_Helicoptero, l_T_Genm_Fabricante, l_T_Genm_Modelo_Helicoptero);
                StrComponenteFalla = new T_GENM_AERONAVE_IDS_LN().prd_list_componente_falla(l_T_Genm_Compon_Falla_IDS, l_T_Mae_Componente_Parte_IDS, l_T_Mae_Codigo_ATA, l_T_Mae_Sub_Codigo_ATA);
                StrCompCorrectiva = new T_GENM_AERONAVE_IDS_LN().prd_list_componente_correctiva(l_T_Genm_Compo_Correctiva_IDS, l_T_Mae_Componente_Parte_IDS);
                StrCondicion = new T_GENM_AERONAVE_IDS_LN().prd_list_condicion(l_GENM_CONDICION_AERONAVE_IDS, l_T_MAE_SITUACION_IDS);  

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
                StrMotor = StrMotor.ToString().Trim(),
                StrHelice = StrHelice.ToString().Trim(),
                StrHelicoptero = StrHelicoptero.ToString().Trim(),
                StrComponenteFalla = StrComponenteFalla.ToString().Trim(),
                StrCompCorrectiva = StrCompCorrectiva.ToString().Trim(),
                StrCondicion = StrCondicion.ToString().Trim(),
                l_T_Genm_Fabricante = l_T_Genm_Fabricante,
                l_Genm_Posicion_Motor = l_Genm_Posicion_Motor,
                l_Genm_Posicion_Helice = l_Genm_Posicion_Helice,
                l_Genm_Posicion_Helicoptero = l_Genm_Posicion_Helicoptero,
                l_T_Mae_Tipo_Helicoptero = l_T_Mae_Tipo_Helicoptero,
                l_T_Genm_Modelo_Motor = l_T_Genm_Modelo_Motor,
                l_T_Genm_Modelo_Helice = l_T_Genm_Modelo_Helice,
                l_T_Genm_Modelo_Helicoptero = l_T_Genm_Modelo_Helicoptero
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarFilaMotor(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_MOTOR_AERONAVE_IDS o_T_GENM_MOTOR_AERONAVE_IDS = new T_GENM_MOTOR_AERONAVE_IDS();
                o_T_GENM_MOTOR_AERONAVE_IDS.XID_MOTOR_AERONAVE_IDS = objIndex;
                o_T_GENM_MOTOR_AERONAVE_IDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_MOTOR_AERONAVE_IDS.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_MOTOR_AERONAVE_IDS_LN().prd_delete_motor_aero_ids(o_T_GENM_MOTOR_AERONAVE_IDS);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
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
        public JsonResult EliminarFilaHelice(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_HELICE_AERONAVE_IDS o_T_GENM_HELICE_AERONAVE_IDS = new T_GENM_HELICE_AERONAVE_IDS();
                o_T_GENM_HELICE_AERONAVE_IDS.XID_HELICE_AERONAVE_IDS = objIndex;
                o_T_GENM_HELICE_AERONAVE_IDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_HELICE_AERONAVE_IDS.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_HELICE_AERONAVE_IDS_LN().prd_delete_helice_aero_ids(o_T_GENM_HELICE_AERONAVE_IDS);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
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
        public JsonResult EliminarFilaHelicoptero(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_HELICOPTERO_AERONAVE_IDS o_T_GENM_HELICOPTERO_AERONAVE_IDS = new T_GENM_HELICOPTERO_AERONAVE_IDS();
                o_T_GENM_HELICOPTERO_AERONAVE_IDS.XID_HELICOPTERO_AERONAVE_IDS = objIndex;
                o_T_GENM_HELICOPTERO_AERONAVE_IDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_HELICOPTERO_AERONAVE_IDS.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_HELICOPTERO_AERONAVE_IDS_LN().prd_delete_helicop_aero_ids(o_T_GENM_HELICOPTERO_AERONAVE_IDS);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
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
        public JsonResult EliminarFilaCompFalla(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_COMPONENTE_FALLA_IDS o_T_GENM_COMPONENTE_FALLA_IDS = new T_GENM_COMPONENTE_FALLA_IDS();
                o_T_GENM_COMPONENTE_FALLA_IDS.XID_COMPONENTE_FALLA_IDS = objIndex;
                o_T_GENM_COMPONENTE_FALLA_IDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_COMPONENTE_FALLA_IDS.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_COMPONENTE_FALLA_IDS_LN().prd_delete_comp_falla_ids(o_T_GENM_COMPONENTE_FALLA_IDS);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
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
        public JsonResult EliminarFilaCompCorrec(string objIndex)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_COMPO_CORRECTIVA_IDS o_T_GENM_COMPO_CORRECTIVA_IDS = new T_GENM_COMPO_CORRECTIVA_IDS();
                o_T_GENM_COMPO_CORRECTIVA_IDS.XID_COMPO_CORRECTIVA_IDS = objIndex;
                o_T_GENM_COMPO_CORRECTIVA_IDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_COMPO_CORRECTIVA_IDS.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_COMPO_CORRECTIVA_IDS_LN().prd_delete_comp_correct_ids(o_T_GENM_COMPO_CORRECTIVA_IDS);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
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
        public JsonResult datoSubCodigoAta(string Index)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_SUB_CODIGO_ATA> l_T_Mae_Sub_Codigo_Ata = new List<T_MAE_SUB_CODIGO_ATA>();

            try
            {
                l_T_Mae_Sub_Codigo_Ata = new T_MAE_SUB_CODIGO_ATA_LN().prd_sel_sub_cod_ata_ids();
                l_T_Mae_Sub_Codigo_Ata = l_T_Mae_Sub_Codigo_Ata.Where(p => p.XID_CODIGO_ATA == Index).ToList();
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
                l_T_Mae_Sub_Codigo_Ata = l_T_Mae_Sub_Codigo_Ata
            }, JsonRequestBehavior.AllowGet);

        }

    }
}
