using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    public class InspectorCorreccionAeronaveController : Controller
    {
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
        public int Id_TipoUnidadConsumoCombustible = (int)UtilFactoria.EnumMaestras.Id_TipoUnidadConsumoCombustible;
        public int Id_TipoCalendario = (int)UtilFactoria.EnumMaestras.Id_TipoCalendario;
        public int Id_Registrador_Vuelo = (int)UtilFactoria.EnumMaestras.Id_Registrador_Vuelo;

        [UserSystemAttribute]
        private void LlenarCombos()
        {
            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_PA = new T_GENM_MODELO_PA_LN().prd_select_modelo_all_pa();

            ViewBag.ListaTipoAeronave = new T_MAE_TIPO_AERONAVE_PA_LN().prd_select_tip_aer_pa();
            ViewBag.ListaFabricante = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();
            ViewBag.ListaCondicionSolicitante = new T_MAE_CONDICION_SOLIC_PA_LN().prd_select_condi_sol_pa();

            ViewBag.DatoHelicoptero = CShrapEncryption.EncryptString(Id_ValidaHelicoptero.ToString(), VariablesWeb.AuthKey);
            //MOTORES
            ViewBag.ListaPosicionMotores = new T_GEND_POSICION_MOTOR_PA_LN().prd_select_posicion_motor_pa();
            ViewBag.ListaModeloMotor = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Motor.ToString(), VariablesWeb.AuthKey).ToString()).ToList();
            //HELICES
            ViewBag.ListaPosicionHelices = new T_GEND_POSICION_HELICES_PA_LN().prd_select_pos_helice_pa();
            ViewBag.ListaModeloHelice = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Helice.ToString(), VariablesWeb.AuthKey).ToString()).ToList();
            //TRENES
            ViewBag.ListaModeloTrenes = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Trenes.ToString(), VariablesWeb.AuthKey).ToString()).ToList();
            ViewBag.ListaPosicionTrenes = new T_GEND_POSICION_TRENES_PA_LN().prd_select_posicion_tren_pa();
            ViewBag.ListaTipoTrenes = new T_MAE_TIPO_TRENES_PA_LN().prd_select_tipo_tren_pa();
            //HELICOPTERO
            ViewBag.ListaPosicionHelicop = new T_GEND_POSICION_HELICOPTERO_PA_LN().prd_select_pos_helico_pa();
            ViewBag.ListaTipoHelicop = new T_MAE_TIPO_HELICOPTERO_PA_LN().prd_select_tip_helico_pa();
            ViewBag.ListaModeloHelicop = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Helicoptero.ToString(), VariablesWeb.AuthKey).ToString()).ToList();//new T_GENM_MODELO_PA_LN().prd_select_modelo_pa();
            //HELICOPTERO ROTOR PRINCIPAL
            ViewBag.ListaPosicionHelicopPri = new T_GEND_POS_HC_ROTOR_PRI_PA_LN().prd_select_hc_rotor_pri();
            //HELICOPTERO ROTOR COLA
            ViewBag.ListaPosicionHelicopCola = new T_GEND_POS_HC_ROTOR_COLA_PA_LN().prd_select_hc_rotor_cola();
            //Datos Tecnicos
            ViewBag.ListaRap = new T_GEND_UTIL_AERONAVE_RAP_PA_LN().prd_select_rap_pa();
            ViewBag.IdentificadorMotor = new T_MAE_IDENT_DISCO_LIMITANTE_PA_LN().prd_select_disco_limitante_pa();
            ViewBag.ListaCategoriaAeronave = new T_MAE_CATEGORIA_AERONAVE_PA_LN().prd_select_categ_aer_pa();
            ViewBag.ListaTipoServicio = new T_MAE_TIPO_SERVICIO_PA_LN().prd_select_tipo_servicio_pa();
            //Declaracion
            ViewBag.ListaLeyenda = new T_MAE_TIPO_LEYENDA_PA_LN().prd_pagina_tipo_leyenda_pa("", 1, 50);
            ViewBag.ListaSolicitud = new T_GENM_SOLICITUD_AERONAVE_PA_LN().prd_select_sol_aero_pa(1);
            //Pais
            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
            //Aerodromo
            ViewBag.ListaAerodromo = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
            //Registrador Vuelo
            ViewBag.ListaTipoRegistradorVuelo = new T_MAE_TIPO_REGISTRADOR_VUELO_LN().prd_select_tipo_reg_vuelo();
            ViewBag.ListaModeloRegVuelo = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Registrador_Vuelo.ToString(), VariablesWeb.AuthKey).ToString() && p.XFABRICANTEPA == "").ToList();
            
        }
        [UserSystemAttribute]
        public ActionResult RegistroAeronave(string Index = "")
        {
            o_T_Genm_Aeronave_PA.XAERONAVE_PA = Index;

            //CARGA LISTAS
            LlenarCombos();
            List<T_MAE_UNIDAD_MEDIDA> o_T_Mae_Unidad_Medida = new T_MAE_UNIDAD_MEDIDA_LN().prd_select_unidad_medida();

            o_T_Genm_Aeronave_PA.datosMotores = new T_GENM_MOTOR_AERONAVE_PA();
            o_T_Genm_Aeronave_PA.datosHelices = new T_GENM_HELICES_PA();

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

                o_T_Genm_Aeronave_PA.listRegistradorVuelo = new List<T_GENM_REGISTRADOR_VUELO>();

                T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
                ViewBag.RazonSocial = oT_Genm_Usuario.RAZON_SOCIAL;
                ViewBag.NombreCompleto = oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                ViewBag.ListaModelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
            }
            else
            {
                o_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_select_registro_aero_pa(o_T_Genm_Aeronave_PA);
                T_GENM_INSPECTOR oInspectir = new T_GENM_INSPECTOR_LN().prd_sel_insp_per_natu(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL);
                ViewBag.XINSPECTOR = oInspectir.XIDINSPECTOR;
                ViewBag.ListaModelo = new T_MAE_TIPO_MODELO_PA_LN().prd_sel_det_mod_tip_aer_pa(o_T_Genm_Aeronave_PA.XTIPO_AERONAVE_PA, o_T_Genm_Aeronave_PA.XFABRICANTE_PA);
            }

            //Uniades de Medida de Datos Tecnicos
            ViewBag.UMedida_PESO_BASICO_VACIO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_PESO_BASICO_VACIO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosTecnicos.XUNIDAD_PESO_BASICO_VACIO), "#PESO_BASICO_VACIO", "81", "KG").ToString();
            ViewBag.UMedida_PESO_OPERACIONAL_BAS = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_PESO_OPERACIONAL_BAS", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosTecnicos.XUNIDAD_PESO_OPERACIONAL_BAS), "#PESO_OPERACIONAL", "81", "KG").ToString();
            ViewBag.UMedida_PESO_MAXIMO_TAXEO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_PESO_MAXIMO_TAXEO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosTecnicos.XUNIDAD_PESO_MAXIMO_TAXEO), "#PESO_MAXIMO_TAXEO", "81", "KG").ToString();
            ViewBag.UMedida_MAXIMO_DECOLAJE = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MAXIMO_DECOLAJE", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosTecnicos.XUNIDAD_MAXIMO_DECOLAJE), "#MAXIMO_DECOLAJE", "81", "KG").ToString();
            ViewBag.UMedida_MAXIMO_ATERRIZAJE = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MAXIMO_ATERRIZAJE", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosTecnicos.XUNIDAD_MAXIMO_ATERRIZAJE), "#MAXIMO_ATERRIZAJE", "81", "KG").ToString();
            ViewBag.UMedida_MAXIMO_CERO_COMBUSTI = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MAXIMO_CERO_COMBUSTI", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosTecnicos.XUNIDAD_MAXIMO_CERO_COMBUSTI), "#MAXIMO_CERO_COMBUSTIBLE", "81", "KG").ToString();

            //Unidades de Medida de Datos Tecnicos II
            ViewBag.UMedida_MEDIDA_COMBUSTIBLE = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadVolumen.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_COMBUSTIBLE", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosTanques.XUNIDAD_MEDIDA_COMBUSTIBLE), "#CAPACIDAD_COMBUSTIBLE", "109", "GL").ToString();
            ViewBag.UMedida_MEDIDA_CAP_OXIGENO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadVolumen.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_OXIGENO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosTanques.XUNIDAD_MEDIDA_CAP_OXIGENO), "#CAPACIDAD_OXIGENO_TRIPULACION", "107", "M3").ToString();
            ViewBag.UMedida_MEDIDA_CAP_PASA = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadVolumen.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_PASA", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosTanques.XUNIDAD_MEDIDA_CAP_PASA), "#CAPACIDAD_OXIGENO_PASAJEROS", "107", "M3").ToString();

            //Unidades de Equipos de Avionica
            ViewBag.UMedida_MEDIDA_VHF = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadFrecuencia.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_VHF", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoAvionica.XUNIDAD_MEDIDA_VHF), "#VHF_RANGO_FRECUENCIA_FIN", "110", "MHZ").ToString();
            ViewBag.UMedida_MEDIDA_HF = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadFrecuencia.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_HF", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoAvionica.XUNIDAD_MEDIDA_HF), "#HF_RANGO_FRECUENCIA_FIN", "110", "MHZ").ToString();
            ViewBag.UMedida_MEDIDA_VOR = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadFrecuencia.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_VOR", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoAvionica.XUNIDAD_MEDIDA_VOR), "#VOR_ILS_RANGO_FRECUENCIA_FIN", "110", "MHZ").ToString();
            ViewBag.UMedida_MEDIDA_ADF = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadFrecuencia.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_ADF", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoAvionica.XUNIDAD_MEDIDA_ADF), "#ADF_RANGO_FRECUENCIA_FIN", "110", "MHZ").ToString();

            //Unidades de Datos Operacionales
            ViewBag.UMedida_MEDIDA_CAP_CARGA = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_CARGA", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_CARGA), "#CAPACIDAD_CARGA_UTIL", "81", "KG").ToString();
            ViewBag.UMedida_MEDIDA_CAP_CARGA_BO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_CARGA_BO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_CARGA_BO), "#CAPACIDAD_CARGA_BODEGAS", "81", "KG").ToString();
            ViewBag.UMedida_MEDIDA_CAP_VOL_BO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadVolumen.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_VOL_BO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_VOL_BO), "#CAPACIDAD_VOLUMETRICA_BODEGAS", "81", "KG").ToString();
            ViewBag.UMedida_MEDIDA_HORAS_VUELO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadTiempo.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_HORAS_VUELO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_HORAS_VUELO), "#XUNIDAD_MEDIDA_HORAS_VUELO", "121", "HRS").ToString();
            ViewBag.UMedida_MEDIDA_CONS_COMB = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadConsumoCombustible.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CONS_COMB", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CONS_COMB), "#CONSUMO_HORARIO_COMBUSTIBLE", "141", "GAL/H").ToString(); 
            ViewBag.UMedida_MEDIDA_TECHO_MAX = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadLongitud.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_TECHO_MAX", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_TECHO_MAX), "#TECHO_MAXIMO", "102", "FT").ToString();
            ViewBag.UMedida_MEDIDA_TECHO_CRU = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadLongitud.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_TECHO_CRU", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_TECHO_CRU), "#TECHO_CRUCERO", "102", "FT").ToString();
            ViewBag.UMedida_MEDIDA_VEL_MAX = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadVelocidad.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_VEL_MAX", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_VEL_MAX), "#VELOCIDAD_MAXIMA", "125", "NUDO").ToString();
            ViewBag.UMedida_MEDIDA_VEL_CRU = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadVelocidad.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_VEL_CRU", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_VEL_CRU), "#VELOCIDAD_CRUCERO", "125", "NUDO").ToString();

            //Unidades de Datos Motores
            ViewBag.UMedida_VIDA_LIMITE = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoCalendario.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CALENDARIO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosMotores.XUNIDAD_MEDIDA_CALENDARIO), "#MEDIDA_CALENDARIO_MOTOR", "182", "AÑO").ToString();
            //Unidades de Datos Helices
            ViewBag.UMedida_VIDA_LIMITE_HELICES = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoCalendario.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MED_CALEND_HELICE", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datosHelices.XUNIDAD_MED_CALEND_HELICE), "#MEDIDA_CALENDARIO_HELICE", "182", "AÑO").ToString();
            
            return View(o_T_Genm_Aeronave_PA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveCorreccion(List<T_GENM_CORRECCION_PA> Correccion, List<T_GENM_CORRECCION_PA> Eliminar)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            try
            {
                if (Correccion != null)
                {
                    foreach (T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA in Correccion)
                    {
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        
                        new T_GENM_CORRECCION_PA_LN().prd_crud_correccion_pa(o_T_Genm_Correccion_PA);
                    }
                }

                if (Eliminar != null)
                {
                    foreach (T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA in Eliminar)
                    {
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;

                        new T_GENM_CORRECCION_PA_LN().prd_delete_correccion_pa(o_T_Genm_Correccion_PA);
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
            List<T_GENM_REGISTRADOR_VUELO> l_Genm_Registrador_Vuelo = new List<T_GENM_REGISTRADOR_VUELO>();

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
                l_Genm_Registrador_Vuelo = new T_GENM_REGISTRADOR_VUELO_LN().prd_select_registrador_vuelo(grillasAeronave);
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
                varDatoUtil = varDato,
                l_Genm_Registrador_Vuelo = l_Genm_Registrador_Vuelo
            }, JsonRequestBehavior.AllowGet);

        }
    }
}
