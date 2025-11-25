using Entidades;
using Entidades.Base;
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
    public class AeronavePADMController : baseController
    {
        //
        // GET: /AeronavePADM/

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
            ViewBag.ListaModeloMotor = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Motor.ToString(), VariablesWeb.AuthKey).ToString() && p.XFABRICANTEPA == "").ToList();

            ViewBag.ListaSistemaPropulsion = new T_MAE_SISTEMA_PROPULSION_PA_LN().prd_ListaSistemaPropulsion("");
            
            //HELICES
            ViewBag.ListaPosicionHelices = new T_GEND_POSICION_HELICES_PA_LN().prd_select_pos_helice_pa();
            ViewBag.ListaModeloHelice = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Helice.ToString(), VariablesWeb.AuthKey).ToString() && p.XFABRICANTEPA == "").ToList();
            //TRENES
            ViewBag.ListaModeloTrenes = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Trenes.ToString(), VariablesWeb.AuthKey).ToString()).ToList();
            ViewBag.ListaPosicionTrenes = new T_GEND_POSICION_TRENES_PA_LN().prd_select_posicion_tren_pa();
            ViewBag.ListaTipoTrenes = new T_MAE_TIPO_TRENES_PA_LN().prd_select_tipo_tren_pa();
            //HELICOPTERO
            ViewBag.ListaPosicionHelicop = new T_GEND_POSICION_HELICOPTERO_PA_LN().prd_select_pos_helico_pa();
            ViewBag.ListaTipoHelicop = new T_MAE_TIPO_HELICOPTERO_PA_LN().prd_select_tip_helico_pa();
            ViewBag.ListaModeloHelicop = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Helicoptero.ToString(), VariablesWeb.AuthKey).ToString() && p.XFABRICANTEPA == "").ToList();
            //Datos Tecnicos
            ViewBag.ListaRap = new T_GEND_UTIL_AERONAVE_RAP_PA_LN().prd_select_rap_pa();
            ViewBag.IdentificadorMotor = new T_MAE_IDENT_DISCO_LIMITANTE_PA_LN().prd_select_disco_limitante_pa();
            ViewBag.ListaCategoriaAeronave = new T_MAE_CATEGORIA_AERONAVE_PA_LN().prd_select_categ_aer_pa();
            ViewBag.ListaTipoServicio = new T_MAE_TIPO_SERVICIO_PA_LN().prd_select_tipo_servicio_pa();
            //Declaracion
            ViewBag.ListaLeyenda = new T_MAE_TIPO_LEYENDA_PA_LN().prd_pagina_tipo_leyenda_pa("", 1, 50);
            ViewBag.ListaSolicitud = new T_GENM_SOLICITUD_AERONAVE_PA_LN().prd_select_sol_aero_pa(1);
            //Razon social
            ViewBag.ListaRazonSocial = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_pa(); 
            //Pais
            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
            //Aerodromo
            ViewBag.ListaAerodromo = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
            //Registrador Vuelo
            ViewBag.ListaTipoRegistradorVuelo = new T_MAE_TIPO_REGISTRADOR_VUELO_LN().prd_select_tipo_reg_vuelo();
            ViewBag.ListaModeloRegVuelo = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Registrador_Vuelo.ToString(), VariablesWeb.AuthKey).ToString() && p.XFABRICANTEPA == "").ToList();
            
        }

        //PRUEBA
        [UserSystemAttribute]
        public ActionResult RegistroAeronave(string Index = "", string ID_PERSONA_JURIDICA = "")
        {
            //o_T_Genm_Aeronave_PA.XAERONAVE_PA = CShrapEncryption.EncryptString("82", VariablesWeb.AuthKey);

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

           /* ViewBag.IDPERSONAJURIDICA = oT_Genm_Usuario.XPERSONA_JURIDICA;
            if (ViewBag.IDPERSONAJURIDICA == null)
            {
                return RedirectToAction("Index", "SeleccionarEmpresaPA");
            }
            */

            o_T_Genm_Aeronave_PA.XAERONAVE_PA = Index;

            //CARGA LISTAS
            LlenarCombos();
            List<T_MAE_UNIDAD_MEDIDA> o_T_Mae_Unidad_Medida = new T_MAE_UNIDAD_MEDIDA_LN().prd_select_unidad_medida();
            
            o_T_Genm_Aeronave_PA.datosMotores = new T_GENM_MOTOR_AERONAVE_PA();
            o_T_Genm_Aeronave_PA.datosHelices = new T_GENM_HELICES_PA();

            if (DataUtil.NullString(o_T_Genm_Aeronave_PA.XAERONAVE_PA).Trim().Equals(string.Empty))
            {
                o_T_Genm_Aeronave_PA.FECHA_FABRICACION = DateTime.Now;
                o_T_Genm_Aeronave_PA.FECHA_INSCRIPCION = DateTime.Now;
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

                o_T_Genm_Aeronave_PA.listRegistradorVuelo = new List<T_GENM_REGISTRADOR_VUELO>();
                /*
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.XPERSONAJURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.NOMBRE_COMERCIAL = VariablesWeb.oT_Genm_Usuario.NOMBRE_COMERCIAL.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.DIRECCION_COMPLETA = VariablesWeb.oT_Genm_Usuario.DIRECCION_COMPLETA.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.RUC = VariablesWeb.oT_Genm_Usuario.RUC;
                */
                //T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
                ViewBag.RazonSocial = oT_Genm_Usuario.RAZON_SOCIAL;
                ViewBag.NombreCompleto = oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                ViewBag.ListaModelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
            }
            else
            {
                o_T_Genm_Aeronave_PA.XPERSONAJURIDICA = ID_PERSONA_JURIDICA;
                o_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_select_registro_aero_pa(o_T_Genm_Aeronave_PA);

                ViewBag.ListaModelo = new T_MAE_TIPO_MODELO_PA_LN().prd_sel_det_mod_tip_aer_pa(o_T_Genm_Aeronave_PA.XTIPO_AERONAVE_PA, o_T_Genm_Aeronave_PA.XFABRICANTE_PA);
            }
            o_T_Genm_Aeronave_PA.FECHA_INFORMACION = DateTime.Now;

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
            ViewBag.UMedida_MEDIDA_ADF = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadFrecuencia.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_ADF", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoAvionica.XUNIDAD_MEDIDA_ADF), "#ADF_RANGO_FRECUENCIA_FIN", "111", "KHZ").ToString();

            //Unidades de Datos Operacionales
            ViewBag.UMedida_MEDIDA_CAP_CARGA = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_CARGA", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_CARGA), "#CAPACIDAD_CARGA_UTIL", "81", "KG").ToString();
            ViewBag.UMedida_MEDIDA_CAP_CARGA_BO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_CARGA_BO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_CARGA_BO), "#CAPACIDAD_CARGA_BODEGAS", "81", "KG").ToString();
            ViewBag.UMedida_MEDIDA_CAP_VOL_BO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadVolumen.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_VOL_BO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_VOL_BO), "#CAPACIDAD_VOLUMETRICA_BODEGAS", "107", "M3").ToString();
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
        public ActionResult VerRegistroAeronave(string Index = "", string ID_PERSONA_JURIDICA = "", string FLG = "")
        {
            //o_T_Genm_Aeronave_PA.XAERONAVE_PA = CShrapEncryption.EncryptString("82", VariablesWeb.AuthKey);
            ViewData["FLG_PERSONA_JURIDICA_"] = FLG;

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            /* ViewBag.IDPERSONAJURIDICA = oT_Genm_Usuario.XPERSONA_JURIDICA;
             if (ViewBag.IDPERSONAJURIDICA == null)
             {
                 return RedirectToAction("Index", "SeleccionarEmpresaPA");
             }
             */

            o_T_Genm_Aeronave_PA.XAERONAVE_PA = Index;

            //CARGA LISTAS
            LlenarCombos();
            List<T_MAE_UNIDAD_MEDIDA> o_T_Mae_Unidad_Medida = new T_MAE_UNIDAD_MEDIDA_LN().prd_select_unidad_medida();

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
                /*
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.XPERSONAJURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.NOMBRE_COMERCIAL = VariablesWeb.oT_Genm_Usuario.NOMBRE_COMERCIAL.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.DIRECCION_COMPLETA = VariablesWeb.oT_Genm_Usuario.DIRECCION_COMPLETA.ToString();
                o_T_Genm_Aeronave_PA.datosSolicitante.PersonaJuridica.RUC = VariablesWeb.oT_Genm_Usuario.RUC;
                */
                //T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
                ViewBag.RazonSocial = oT_Genm_Usuario.RAZON_SOCIAL;
                ViewBag.NombreCompleto = oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                ViewBag.ListaModelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
            }
            else
            {
                o_T_Genm_Aeronave_PA.XPERSONAJURIDICA = ID_PERSONA_JURIDICA;
                o_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_select_registro_aero_pa(o_T_Genm_Aeronave_PA);

                ViewBag.ListaModelo = new T_MAE_TIPO_MODELO_PA_LN().prd_sel_det_mod_tip_aer_pa(o_T_Genm_Aeronave_PA.XTIPO_AERONAVE_PA, o_T_Genm_Aeronave_PA.XFABRICANTE_PA);
            }
            o_T_Genm_Aeronave_PA.FECHA_INFORMACION = DateTime.Now;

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
            ViewBag.UMedida_MEDIDA_ADF = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadFrecuencia.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_ADF", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoAvionica.XUNIDAD_MEDIDA_ADF), "#ADF_RANGO_FRECUENCIA_FIN", "111", "KHZ").ToString();

            //Unidades de Datos Operacionales
            ViewBag.UMedida_MEDIDA_CAP_CARGA = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_CARGA", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_CARGA), "#CAPACIDAD_CARGA_UTIL", "81", "KG").ToString();
            ViewBag.UMedida_MEDIDA_CAP_CARGA_BO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadPeso.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_CARGA_BO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_CARGA_BO), "#CAPACIDAD_CARGA_BODEGAS", "81", "KG").ToString();
            ViewBag.UMedida_MEDIDA_CAP_VOL_BO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadVolumen.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CAP_VOL_BO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CAP_VOL_BO), "#CAPACIDAD_VOLUMETRICA_BODEGAS", "107", "M3").ToString();
            ViewBag.UMedida_MEDIDA_HORAS_VUELO = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadTiempo.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_HORAS_VUELO", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_HORAS_VUELO), "#XUNIDAD_MEDIDA_HORAS_VUELO", "121", "HRS").ToString();
            ViewBag.UMedida_MEDIDA_CONS_COMB = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadConsumoCombustible.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_CONS_COMB", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_CONS_COMB), "#CONSUMO_HORARIO_COMBUSTIBLE", "141", "GAL/H").ToString();
            ViewBag.UMedida_MEDIDA_TECHO_MAX = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadLongitud.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_TECHO_MAX", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_TECHO_MAX), "#TECHO_MAXIMO", "102", "FT").ToString();
            ViewBag.UMedida_MEDIDA_TECHO_CRU = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadLongitud.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_TECHO_CRU", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_TECHO_CRU), "#TECHO_CRUCERO", "102", "FT").ToString();
            ViewBag.UMedida_MEDIDA_VEL_MAX = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadVelocidad.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_VEL_MAX", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_VEL_MAX), "#VELOCIDAD_MAXIMA", "125", "NUDO").ToString();
            ViewBag.UMedida_MEDIDA_VEL_CRU = HtmlHelperLibrary.HtmlTipoUnidadMenuCombox(o_T_Mae_Unidad_Medida.Where(p => p.XTIPOUNIDADMEDIDA == CShrapEncryption.EncryptString(Id_TipoUnidadVelocidad.ToString(), VariablesWeb.AuthKey).ToString()).ToList(), "XUNIDAD_MEDIDA_VEL_CRU", DataUtil.ObjectToString(o_T_Genm_Aeronave_PA.datoOperaciones.XUNIDAD_MEDIDA_VEL_CRU), "#VELOCIDAD_CRUCERO", "125", "NUDO").ToString();

            return View(o_T_Genm_Aeronave_PA);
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
        public JsonResult datoTipoModelo(string XTIPOMODELO, string XFABRICANTE)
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
        public JsonResult datoModeloMotor(string XFABRICANTE)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_PA = new List<T_GENM_MODELO_PA>();

            try
            {
                l_T_Genm_Modelo_PA = new T_GENM_MODELO_PA_LN().prd_select_modelo_all_pa();
                l_T_Genm_Modelo_PA = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Motor.ToString(), VariablesWeb.AuthKey).ToString() && p.XFABRICANTEPA == XFABRICANTE).ToList();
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
                l_T_Genm_Modelo_PA = l_T_Genm_Modelo_PA
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoModeloHelice(string XFABRICANTE)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_PA = new List<T_GENM_MODELO_PA>();

            try
            {
                l_T_Genm_Modelo_PA = new T_GENM_MODELO_PA_LN().prd_select_modelo_all_pa();
                l_T_Genm_Modelo_PA = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Helice.ToString(), VariablesWeb.AuthKey).ToString() && p.XFABRICANTEPA == XFABRICANTE).ToList();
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
                l_T_Genm_Modelo_PA = l_T_Genm_Modelo_PA
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoModeloHelicoptero(string XFABRICANTE)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_PA = new List<T_GENM_MODELO_PA>();

            try
            {
                l_T_Genm_Modelo_PA = new T_GENM_MODELO_PA_LN().prd_select_modelo_all_pa();
                l_T_Genm_Modelo_PA = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Tipo_Modelo_Helicoptero.ToString(), VariablesWeb.AuthKey).ToString() && p.XFABRICANTEPA == XFABRICANTE).ToList();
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
                l_T_Genm_Modelo_PA = l_T_Genm_Modelo_PA
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoModeloRegistradorVuelo(string XFABRICANTE)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_MODELO_PA> l_T_Genm_Modelo_PA = new List<T_GENM_MODELO_PA>();

            try
            {
                l_T_Genm_Modelo_PA = new T_GENM_MODELO_PA_LN().prd_select_modelo_all_pa();
                l_T_Genm_Modelo_PA = l_T_Genm_Modelo_PA.Where(p => p.XIDTIPOMODELOPA == CShrapEncryption.EncryptString(Id_Registrador_Vuelo.ToString(), VariablesWeb.AuthKey).ToString() && p.XFABRICANTEPA == XFABRICANTE).ToList();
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
                l_T_Genm_Modelo_PA = l_T_Genm_Modelo_PA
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveConformidad(List<T_GEND_ITEM_CONFORMIDAD_PA> objConfor
            , string flagCrConformidad = ""
            , string divDatosDeclaracion = ""
            , string EstadoAeronave = ""
            , string XAERONAVE_PA = ""
            )
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaConfor = new Dictionary<string, object>();

            try
            {
                foreach (T_GEND_ITEM_CONFORMIDAD_PA oConfor in objConfor)
                {
                    oConfor.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oConfor.FEC_REG = Variables.FechaHoy;
                    oConfor.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oConfor.FEC_ACT = Variables.FechaHoy;
                    oConfor.FLG_ESTADO = true;
                    if (DataUtil.NullString(oConfor.XITEM_CONFORMIDAD_PA).Trim().Equals(string.Empty))
                    {
                        listaConfor = new T_GEND_ITEM_CONFORMIDAD_PA_LN().prd_inserta_item_conf_pa(oConfor);
                    }
                    else
                    {
                        listaConfor = new T_GEND_ITEM_CONFORMIDAD_PA_LN().prd_actualiza_item_conf_pa(oConfor);
                    }

                    T_GENM_BANDEJA o_T_Genm_Bandeja = new T_GENM_BANDEJA();


                    o_T_Genm_Bandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Bandeja.FEC_REG = Variables.FechaHoy;
                    o_T_Genm_Bandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Bandeja.FEC_ACT = Variables.FechaHoy;
                    o_T_Genm_Bandeja.FLG_ESTADO = "1";
                    o_T_Genm_Bandeja.XAERONAVE_PA = objConfor[0].XAERONAVE_PA;

                    //new T_GENM_BANDEJA_LN().prd_inserta_paso_uno_bandeja(o_T_Genm_Bandeja);

                }

                if (DataUtil.NullString(EstadoAeronave).Trim().Equals("4"))
                {
                    if (DataUtil.NullString(flagCrConformidad).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divDatosDeclaracion;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = XAERONAVE_PA;
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
                    }

                    T_GEND_AERONAVE_PA_BANDEJA o_T_Gend_Aeronave_PA_Bandeja = new T_GEND_AERONAVE_PA_BANDEJA();
                    o_T_Gend_Aeronave_PA_Bandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Aeronave_PA_Bandeja.FEC_REG = Variables.FechaHoy;
                    o_T_Gend_Aeronave_PA_Bandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Aeronave_PA_Bandeja.FEC_ACT = Variables.FechaHoy;
                    o_T_Gend_Aeronave_PA_Bandeja.FLG_ESTADO = true;
                    o_T_Gend_Aeronave_PA_Bandeja.XID_AERONAVE_PA = XAERONAVE_PA;

                    new T_GEND_AERONAVE_PA_BANDEJA_LN().prd_inserta_bandeja_devolucion(o_T_Gend_Aeronave_PA_Bandeja);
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
        public JsonResult SaveHelicop(List<T_GENM_HELICOPTERO_PA> objHelicop
            , string flagCrHelicop = ""
            , string divDatosHelicopteros = ""
            , string EstadoAeronave = ""
            , string XAERONAVE_PA = ""
            )
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaHelicop = new Dictionary<string, object>();

            try
            {
                if (objHelicop != null)
                {
                    foreach (T_GENM_HELICOPTERO_PA oHelicop in objHelicop)
                    {
                        oHelicop.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oHelicop.FEC_REG = Variables.FechaHoy;
                        oHelicop.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oHelicop.FEC_ACT = Variables.FechaHoy;
                        oHelicop.FLG_ESTADO = true;
                        if (DataUtil.NullString(oHelicop.XHELICOPTERO_PA).Trim().Equals(string.Empty))
                        {
                            listaHelicop = new T_GENM_HELICOPTERO_PA_LN().prd_inserta_helicoptero_pa(oHelicop);
                        }
                        else
                        {
                            listaHelicop = new T_GENM_HELICOPTERO_PA_LN().prd_actualiza_helicoptero_pa(oHelicop);
                        }
                    }
                }
                if (DataUtil.NullString(EstadoAeronave).Trim().Equals("4"))
                {
                    if (DataUtil.NullString(flagCrHelicop).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divDatosHelicopteros;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = XAERONAVE_PA;
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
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
        public JsonResult SaveTrenes(List<T_GENM_TRENES_PA> objTrenes
            , string flagCrTrenes = ""
            , string divDatosTrenes = ""
            , string EstadoAeronave = ""
            , string XAERONAVE_PA = ""
            )
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaTrenes = new Dictionary<string, object>();

            try
            {
                if (objTrenes != null)
                {
                    foreach (T_GENM_TRENES_PA oTrenes in objTrenes)
                    {
                        oTrenes.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTrenes.FEC_REG = Variables.FechaHoy;
                        oTrenes.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTrenes.FEC_ACT = Variables.FechaHoy;
                        oTrenes.FLG_ESTADO = true;
                        if (DataUtil.NullString(oTrenes.XTRENES_PA).Trim().Equals(string.Empty))
                        {
                            listaTrenes = new T_GENM_TRENES_PA_LN().prd_inserta_trenes_pa(oTrenes);
                        }
                        else
                        {
                            listaTrenes = new T_GENM_TRENES_PA_LN().prd_actualiza_trenes_pa(oTrenes);
                        }
                    }
                }
                if (DataUtil.NullString(EstadoAeronave).Trim().Equals("4"))
                {
                    if (DataUtil.NullString(flagCrTrenes).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divDatosTrenes;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = XAERONAVE_PA;
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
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
        public JsonResult SaveHelices(List<T_GENM_HELICES_PA> objHelices
            , string flagCrHelices = ""
            , string divDatosHelices = ""
            , string EstadoAeronave = ""
            , string XAERONAVE_PA = ""
            )
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaHelice = new Dictionary<string, object>();

            try
            {
                if (objHelices != null)
                {
                    foreach (T_GENM_HELICES_PA oHelices in objHelices)
                    {
                        oHelices.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oHelices.FEC_REG = Variables.FechaHoy;
                        oHelices.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oHelices.FEC_ACT = Variables.FechaHoy;
                        oHelices.FLG_ESTADO = true;
                        if (DataUtil.NullString(oHelices.XHELICES_PA).Trim().Equals(string.Empty))
                        {
                            listaHelice = new T_GENM_HELICES_PA_LN().prd_inserta_helices_pa(oHelices);
                        }
                        else
                        {
                            listaHelice = new T_GENM_HELICES_PA_LN().prd_actualiza_helices_pa(oHelices);
                        }
                    }
                }

                if (DataUtil.NullString(EstadoAeronave).Trim().Equals("4"))
                {
                    if (DataUtil.NullString(flagCrHelices).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divDatosHelices;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = XAERONAVE_PA;
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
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
        public JsonResult SaveRegistradorVuelo(List<T_GENM_REGISTRADOR_VUELO> objRegistroVuelo
            , string flagCrRegistradorVuelo = ""
            , string divDatosRegistradorVuelo = ""
            , string EstadoAeronave = ""
            , string XAERONAVE_PA = ""
            )
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaRegistraVuelo = new Dictionary<string, object>();

            try
            {
                if (objRegistroVuelo != null)
                {
                    foreach (T_GENM_REGISTRADOR_VUELO oRegistroVuelo in objRegistroVuelo)
                    {
                        oRegistroVuelo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oRegistroVuelo.FEC_REG = Variables.FechaHoy;
                        oRegistroVuelo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oRegistroVuelo.FEC_ACT = Variables.FechaHoy;
                        oRegistroVuelo.FLG_ESTADO = true;
                        if (DataUtil.NullString(oRegistroVuelo.XID_REGISTRADOR_VUELO).Trim().Equals(string.Empty))
                        {
                            listaRegistraVuelo = new T_GENM_REGISTRADOR_VUELO_LN().prd_inserta_registrador_vuelo(oRegistroVuelo);
                        }
                        else
                        {
                            listaRegistraVuelo = new T_GENM_REGISTRADOR_VUELO_LN().prd_actualiza_registra_vuelo(oRegistroVuelo);
                        }
                    }
                }

                if (DataUtil.NullString(EstadoAeronave).Trim().Equals("4"))
                {
                    if (DataUtil.NullString(flagCrRegistradorVuelo).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divDatosRegistradorVuelo;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = XAERONAVE_PA;
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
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
        public JsonResult SaveMotores(List<T_GENM_MOTOR_AERONAVE_PA> objMotores
            , string flagCrMotores = ""
            , string divDatosMotores = ""
            , string EstadoAeronave = ""
            , string XAERONAVE_PA = ""
            )
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaMotor = new Dictionary<string, object>();

            try
            {
                if (objMotores != null)
                {
                    foreach (T_GENM_MOTOR_AERONAVE_PA oMotores in objMotores)
                    {
                        oMotores.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oMotores.FEC_REG = Variables.FechaHoy;
                        oMotores.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oMotores.FEC_ACT = Variables.FechaHoy;
                        oMotores.FLG_ESTADO = true;
                        oMotores.XIDENTIFICADOR_DISCO_LIMITANTE = DataUtil.NullString(oMotores.IDENTIFICADOR_DISCO_LIMITANTE).Trim();
                        oMotores.IDENTIFICADOR_DISCO_LIMITANTE = "";

                        if (DataUtil.NullString(oMotores.XMOTOR_AERONAVE_PA).Trim().Equals(string.Empty))
                        {
                            listaMotor = new T_GENM_MOTOR_AERONAVE_PA_LN().prd_inserta_motor_aero_pa(oMotores);
                        }
                        else
                        {
                            listaMotor = new T_GENM_MOTOR_AERONAVE_PA_LN().prd_actualiza_motor_aero_pa(oMotores);
                        }

                        foreach (var objValue in oMotores.XIDENTIFICADOR_DISCO_LIMITANTE.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            T_GEND_MOT_AERO_IDEN_DIS_LI_PA oIdentificador = new T_GEND_MOT_AERO_IDEN_DIS_LI_PA();
                            oIdentificador.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            oIdentificador.FEC_REG = Variables.FechaHoy;
                            oIdentificador.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            oIdentificador.FEC_ACT = Variables.FechaHoy;
                            oIdentificador.FLG_ESTADO = true;
                            oIdentificador.ID_MOTOR_AERONAVE_PA = Convert.ToInt32(listaMotor["Id_Motor_Aeronave"].ToString().Trim());
                            oIdentificador.XIDENT_DISCO_LIMITANTE_PA = objValue;

                            new T_GEND_MOT_AERO_IDEN_DIS_LI_PA_LN().prd_inserta_mot_aero_iden_pa(oIdentificador);
                        }

                        if (!(bool)listaMotor["flag"])
                        {

                            listaError.Add("*", listaMotor["message"].ToString() + " Numero de Serie: " + oMotores.NUMERO_SERIE.ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = listaError
                            }, JsonRequestBehavior.AllowGet);
                            break;
                        }
                    }
                }
                if (DataUtil.NullString(EstadoAeronave).Trim().Equals("4"))
                {
                    if (DataUtil.NullString(flagCrMotores).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divDatosMotores;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = XAERONAVE_PA;
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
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
        public JsonResult SaveTecnicoDos(T_GENM_TANQUES_PA objTanques
            , T_GENM_EQUIPO_AVIONICA_PA objAvionica
            , T_GENM_DATOS_OPERACIONALES_PA objOperaciones
            , string flagCrTanque = ""
            , string flagCrAvionica = ""
            , string flagCrOperacion = ""
            , string divDatosTanques = ""
            , string divDatosAvionica = ""
            , string divDatosOperaciones = ""
            , string EstadoAeronave = "")
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaTanques = new Dictionary<string, object>();
            Dictionary<string, object> listaAvionica = new Dictionary<string, object>();
            Dictionary<string, object> listaOperaciones = new Dictionary<string, object>();

            try
            {

                objTanques.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objTanques.FEC_REG = Variables.FechaHoy;
                objTanques.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objTanques.FEC_ACT = Variables.FechaHoy;
                objTanques.FLG_ESTADO = true;
                if (DataUtil.NullString(objTanques.XTANQUES_PA).Trim().Equals(string.Empty))
                {
                    listaTanques = new T_GENM_TANQUES_PA_LN().prd_inserta_tanques_pa(objTanques);
                }
                else
                {
                    listaTanques = new T_GENM_TANQUES_PA_LN().prd_actualiza_tanques_pa(objTanques);
                    listaTanques["Id_Tanques_PA"] = CShrapEncryption.DecryptString(objTanques.XTANQUES_PA, VariablesWeb.AuthKey);
                }

                objAvionica.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objAvionica.FEC_REG = Variables.FechaHoy;
                objAvionica.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objAvionica.FEC_ACT = Variables.FechaHoy;
                objAvionica.FLG_ESTADO = true;
                objAvionica.OTRO = "";

                if (DataUtil.NullString(objAvionica.XEQUIPO_AVIONICA_PA).Trim().Equals(string.Empty))
                {
                    listaAvionica = new T_GENM_EQUIPO_AVIONICA_PA_LN().prd_inserta_equip_avion_pa(objAvionica);
                }
                else
                {
                    listaAvionica = new T_GENM_EQUIPO_AVIONICA_PA_LN().prd_actualiza_equip_avion_pa(objAvionica);
                    listaAvionica["Id_equipo_avionica_PA"] = CShrapEncryption.DecryptString(objAvionica.XEQUIPO_AVIONICA_PA, VariablesWeb.AuthKey);
                }

                objOperaciones.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objOperaciones.FEC_REG = Variables.FechaHoy;
                objOperaciones.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objOperaciones.FEC_ACT = Variables.FechaHoy;
                objOperaciones.FLG_ESTADO = true;
                if (DataUtil.NullString(objOperaciones.XDATOS_OPERACIONALES_PA).Trim().Equals(string.Empty))
                {
                    listaOperaciones = new T_GENM_DATOS_OPERACIONALES_PA_LN().prd_inserta_dat_operac_pa(objOperaciones);
                }
                else
                {
                    listaOperaciones = new T_GENM_DATOS_OPERACIONALES_PA_LN().prd_actualiza_dat_operac_pa(objOperaciones);
                    listaOperaciones["Id_datos_operacionales_PA"] = CShrapEncryption.DecryptString(objOperaciones.XDATOS_OPERACIONALES_PA, VariablesWeb.AuthKey);
                }

                if (DataUtil.NullString(EstadoAeronave).Trim().Equals("4"))
                {
                    if (DataUtil.NullString(flagCrTanque).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divDatosTanques;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = objOperaciones.XAERONAVE_PA;
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
                    }
                    if (DataUtil.NullString(flagCrAvionica).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divDatosAvionica;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = objOperaciones.XAERONAVE_PA;
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
                    }
                    if (DataUtil.NullString(flagCrOperacion).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divDatosOperaciones;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = objOperaciones.XAERONAVE_PA;
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
                    }
                }

                return Json(new
                {
                    rpta = true,
                    tanque = CShrapEncryption.EncryptString(listaTanques["Id_Tanques_PA"].ToString().Trim(), VariablesWeb.AuthKey),
                    avionica = CShrapEncryption.EncryptString(listaAvionica["Id_equipo_avionica_PA"].ToString().Trim(), VariablesWeb.AuthKey),
                    operacional = CShrapEncryption.EncryptString(listaOperaciones["Id_datos_operacionales_PA"].ToString().Trim(), VariablesWeb.AuthKey)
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
        public JsonResult SaveTecnico(T_GENM_DATOS_TEC_AERONAVE_PA objTecnico
                    , List<T_GEND_DATOS_UTIL_AERONAVE_PA> objDataUtil
                    , string flagCrDatosTec = ""
                    , string divDatosTecnicos = ""
                    , string EstadoAeronave = ""
                    )
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaTecnico = new Dictionary<string, object>();
            Dictionary<string, object> listaRap = new Dictionary<string, object>();

            try
            {

                objTecnico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objTecnico.FEC_REG = Variables.FechaHoy;
                objTecnico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objTecnico.FEC_ACT = Variables.FechaHoy;
                objTecnico.FLG_ESTADO = true;

                if (DataUtil.NullString(objTecnico.XDATOS_TEC_AERONAVE_PA).Trim().Equals(string.Empty))
                {
                    listaTecnico = new T_GENM_DATOS_TEC_AERONAVE_PA_LN().prd_inserta_dat_tec_aer_pa(objTecnico);
                }
                else
                {
                    listaTecnico = new T_GENM_DATOS_TEC_AERONAVE_PA_LN().prd_actualiza_dat_tec_aer_pa(objTecnico);
                    listaTecnico["Id_Datos_Tec_Aeronave_PA"] = objTecnico.XDATOS_TEC_AERONAVE_PA;
                }

                foreach (T_GEND_DATOS_UTIL_AERONAVE_PA o_T_Gend_Datos_Util in objDataUtil)
                {
                    o_T_Gend_Datos_Util.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Datos_Util.FEC_REG = Variables.FechaHoy;
                    o_T_Gend_Datos_Util.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Datos_Util.FEC_ACT = Variables.FechaHoy;
                    o_T_Gend_Datos_Util.FLG_ESTADO = true;
                    o_T_Gend_Datos_Util.XDATOS_TEC_AERONAVE_PA = listaTecnico["Id_Datos_Tec_Aeronave_PA"].ToString();
                    listaRap = new T_GEND_DATOS_UTIL_AERONAVE_PA_LN().prd_inserta_gend_datos_util(o_T_Gend_Datos_Util);
                }

                if (DataUtil.NullString(EstadoAeronave).Trim().Equals("4"))
                {
                    if (DataUtil.NullString(flagCrDatosTec).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divDatosTecnicos;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = objTecnico.XAERONAVE_PA;
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
                    }
                }

                return Json(new
                {
                    rpta = true,
                    tecnico = listaTecnico["Id_Datos_Tec_Aeronave_PA"].ToString().Trim()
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
                    listaAeronave = new T_GENM_AERONAVE_PA_LN().prd_inserta_aeronave_pa(objAeronave);
                }
                else
                {
                    listaAeronave = new T_GENM_AERONAVE_PA_LN().prd_actualiza_aeronave_pa(objAeronave);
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
                    //objSolicitante.XPERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                    objSolicitante.XPERSONA_NATURAL_REPRE = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL.ToString(), VariablesWeb.AuthKey);
                    objSolicitante.FLG_ESTADO = true;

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
                    if (DataUtil.NullString(flagCrSolicitante).Trim().Equals("1"))
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Correccion_PA.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Correccion_PA.FLG_ESTADO = true;
                        o_T_Genm_Correccion_PA.DETDIV = divSolicitante;
                        o_T_Genm_Correccion_PA.XAERONAVEPA = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_PA"].ToString(), VariablesWeb.AuthKey);
                        new T_GENM_CORRECCION_PA_LN().prd_corregido_correccion_pa(o_T_Genm_Correccion_PA);
                    }
                }

                T_GENM_BANDEJA o_T_Genm_Bandeja = new T_GENM_BANDEJA();
                o_T_Genm_Bandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.FEC_REG = Variables.FechaHoy;
                o_T_Genm_Bandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.FEC_ACT = Variables.FechaHoy;
                o_T_Genm_Bandeja.FLG_ESTADO = "1";
                o_T_Genm_Bandeja.XAERONAVE_PA = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                o_T_Genm_Bandeja.XIDPERSONAJURIDICA = objSolicitante.XPERSONA_JURIDICA;

                new T_GENM_BANDEJA_LN().prd_inserta_paso_uno_bandeja_PADM(o_T_Genm_Bandeja);

                if (!Convert.ToBoolean(listasolicitante["flag"]))
                {
                    listaError.Add("*", listasolicitante["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        rpta = true,
                        aeronave = CShrapEncryption.EncryptString(listaAeronave["Id_Aeronave_PA"].ToString(), VariablesWeb.AuthKey),
                        solicitante = CShrapEncryption.EncryptString(listasolicitante["Id_Solicitante_PA"].ToString(), VariablesWeb.AuthKey)
                    }, JsonRequestBehavior.AllowGet);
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
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult FilterContacto(string criterio, string id_persona_juridica)
     {
            string message = "";

            //public List<BEAutocomplete> prd_lista_contacto_emp(string XPERSONA_JURIDICA, string CRITERIO)
            criterio = "%" + criterio + "%";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_GENM_CONTACTO_LN().prd_lista_contacto_emp(id_persona_juridica, criterio);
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
        public JsonResult datoPersonaJuridica(string XPERSONAJURIDICA)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA = XPERSONAJURIDICA;

            List<T_GENM_PERSONA_JURIDICA> l_Genm_Persona_Juridica_PA = new List<T_GENM_PERSONA_JURIDICA>();

            try
            {
                l_Genm_Persona_Juridica_PA = new T_GENM_PERSONA_JURIDICA_LN().prd_det_persona_juridica(XPERSONAJURIDICA);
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
                l_Genm_Persona_Juridica_PA = l_Genm_Persona_Juridica_PA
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
                    //objHelice.FLG_ESTADO = true;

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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarArchivoRegistraVuelo(string objArchivoRegistraVuelo)
        {
            List<T_GEND_ARCHIVO_REGISTRA_VUELO> l_T_GEND_ARCHIVO_REGISTRA_VUELO = new T_GEND_ARCHIVO_REGISTRA_VUELO_LN().prd_sel_files_registra_vuelo(objArchivoRegistraVuelo);

            return Json(new { l_T_GEND_ARCHIVO_REGISTRA_VUELO = l_T_GEND_ARCHIVO_REGISTRA_VUELO  });
        }

        [UserSystem]
        [HttpPost]
        public ActionResult SaveRegisVueloFile(T_GENM_REGISTRADOR_VUELO RegisVueloFile)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaRegistraVuelo = new Dictionary<string, object>();


            RegisVueloFile.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            RegisVueloFile.FEC_REG = Variables.FechaHoy;
            RegisVueloFile.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            RegisVueloFile.FEC_ACT = Variables.FechaHoy;
            RegisVueloFile.FLG_ESTADO = true;

            if (DataUtil.ObjectToStringTryParse(RegisVueloFile.XID_REGISTRADOR_VUELO).Trim().Equals(string.Empty))
            {                
                listaRegistraVuelo = new T_GENM_REGISTRADOR_VUELO_LN().prd_inserta_registrador_vuelo(RegisVueloFile);
            }
            else
            {
                listaRegistraVuelo = new T_GENM_REGISTRADOR_VUELO_LN().prd_actualiza_registra_vuelo(RegisVueloFile);
            }

            if (!Convert.ToBoolean(listaRegistraVuelo["flag"]))
            {
                listaError.Add("*", listaRegistraVuelo["message"].ToString());
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                Id_Registrador_Vuelo = listaRegistraVuelo["Id_Registrador_Vuelo"]
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult FileRegistroVuelo(T_GEND_ARCHIVO_REGISTRA_VUELO o_T_Gend_Archivo, HttpPostedFileBase DOCUMENTO_ADJUNTO)
        {
            o_T_Gend_Archivo.FEC_ACT = DateTime.Now;
            o_T_Gend_Archivo.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                string message = "";
                                
                if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, o_T_Gend_Archivo, out message))
                {
                    if (DataUtil.ObjectToStringTryParse(o_T_Gend_Archivo.XID_ARCHIVO_REGISTRA_VUELO).Trim().Equals(string.Empty))
                    {
                        o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                        o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Archivo.FLG_ESTADO = true;
                        o_T_Gend_Archivo.ARCHIVO = message;
                        result = new T_GEND_ARCHIVO_REGISTRA_VUELO_LN().prd_insert_file_reg_vuelo(o_T_Gend_Archivo);
                    }
                    else
                    {
                        o_T_Gend_Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Archivo.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Archivo.FLG_ESTADO = true;
                        o_T_Gend_Archivo.ARCHIVO = message;
                        result = new T_GEND_ARCHIVO_REGISTRA_VUELO_LN().prd_actualiza_file_reg_vuelo(o_T_Gend_Archivo);
                    }
                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        DeleteArchivoFisico(message);

                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    lista.Add("*", message);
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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, T_GEND_ARCHIVO_REGISTRA_VUELO o_Genm_Documento, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRegistradorVuelo"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta
                    ;
                /*
                string Ruta_Documento = @"\\100600-0011\d$\DOCUMENTO_ARCHIVOREGVUELO";
                */
                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + Archivo.FileName;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Archivo.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    return false;
                }

                message = Ruta_Documento;

                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        [HttpPost]
        public JsonResult DeleteArchivo(string fileName)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                result = new T_GEND_ARCHIVO_REGISTRA_VUELO_LN().prd_del_file_reg_vuelo(fileName);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    System.IO.File.Delete(result["ruta"].ToString());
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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }
        
        [UserSystem]
        public bool DeleteArchivoFisico(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [UserSystem]
        public ActionResult DownloadDocumento(string Id_file)
        {
            T_GEND_ARCHIVO_REGISTRA_VUELO o_GEND_ARCHIVO_REGISTRA_VUELO = new T_GEND_ARCHIVO_REGISTRA_VUELO_LN().prd_det_archivo_reg_vuelo(Id_file);

            string contentType = MimeMapping.GetMimeMapping(o_GEND_ARCHIVO_REGISTRA_VUELO.ARCHIVO);

            byte[] pdf_bytes = System.IO.File.ReadAllBytes(o_GEND_ARCHIVO_REGISTRA_VUELO.ARCHIVO);

            o_GEND_ARCHIVO_REGISTRA_VUELO.REPORTE_PDF = pdf_bytes;

            return PartialView("DownloadDocumento", o_GEND_ARCHIVO_REGISTRA_VUELO);

        }

        [UserSystemAttribute]
        public ActionResult RegContacto(string Index = "")
        {
            //T_GENM_PERSONA_NATURAL o_GenmPersonaNatural = null;

            T_GENM_CONTACTO_PNATURAL o_GenmContactoPNatural = null;

            List<int> l_tipo_docu = new List<int>();
            l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.DNI);
            l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.PASAPORTE);
            l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.CE);

            ViewData["Id_Pasaporte"] = CShrapEncryption.EncryptString(((int)EnumTipoDocumentoIdentidad.PASAPORTE).ToString(), VariablesWeb.AuthKey);

            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100).Where(p => l_tipo_docu.Any(td => td == p.ID_TIPO_DOCUMENTO)).ToList();

            ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
            ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);

            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);

            ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

            ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
            ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

            List<T_GENM_CARGO> L_Cargo = new T_GENM_CARGO_LN().prd_select_cargo();
            ViewBag.ListaCargo = L_Cargo;
            ViewBag.FLG_DNI = true;
            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL();
                o_GenmContactoPNatural.XID_CPNATURAL = null;
                o_GenmContactoPNatural.FLG_ESTADO_C = true;

                var genero = (int)EnumGenero.MASCULINO;
                var pais = (int)EnumPais.Peru;
                var nacionalidad = (int)EnumNacionalidad.Peruano;
                var tipodoc = (int)EnumTipoDocumentoIdentidad.DNI;



                o_GenmContactoPNatural.XID_CGENERO = CShrapEncryption.EncryptString(genero.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CPAIS = CShrapEncryption.EncryptString(pais.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CNACIONALIDAD = CShrapEncryption.EncryptString(nacionalidad.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CTDOCUMENTO = CShrapEncryption.EncryptString(tipodoc.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.FECHA_NACIMIENTO_C = "01/01/1900";
                o_GenmContactoPNatural.TELEFONO_C = "1234567";

                o_GenmContactoPNatural.XCONTACTO = DataUtil.NullString(Index);
            }


            return PartialView("RegContacto", o_GenmContactoPNatural);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAddContactoPA(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XPERSONAJURIDICA)
        {
            oContactoPNatural.FEC_ACT_C = DateTime.Now;
            oContactoPNatural.FEC_REG_C = DateTime.Now;

            var valido = true;

            var valido2 = ValidarContactoPNatural(oContactoPNatural);
            var valido3 = TryUpdateModel<T_GENM_CONTACTO_PNATURAL>(oContactoPNatural);

            if (!valido2 || !valido3)
            {
                valido = false;
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oContactoPNatural.FEC_ACT_C = Variables.FechaHoy;
                    oContactoPNatural.ID_USUARIO_ACT_C = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oContactoPNatural.FEC_REG_C = Variables.FechaHoy;
                    oContactoPNatural.ID_USUARIO_REG_C = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_CONTACTO_PNATURAL_LN().prd_add_contacto_pa(oContactoPNatural, XPERSONAJURIDICA);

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
                url = Url.Action("Contacto")
            }, JsonRequestBehavior.AllowGet);
        }

        //VALIDA LOS DATOS DE LA PERSONA NATURAL
        public bool ValidarContactoPNatural(T_GENM_CONTACTO_PNATURAL oContactoPNatural)
        {
            ModelState.Clear();
            //Declaramos las Variables

            string NOMBRES_C = oContactoPNatural.NOMBRES_C;
            string APELLIDO_PATERNO_C = oContactoPNatural.APELLIDO_PATERNO_C;
            string APELLIDO_MATERNO_C = oContactoPNatural.APELLIDO_MATERNO_C;

            string XID_CGENERO = oContactoPNatural.XID_CGENERO;
            string XID_CESTADOCIVIL = oContactoPNatural.XID_CESTADOCIVIL;
            string XID_CTDOCUMENTO = oContactoPNatural.XID_CTDOCUMENTO;
            string NUMERO_DOCUMENTO_C = oContactoPNatural.NUMERO_DOCUMENTO_C;

            string TELEFONO_C = oContactoPNatural.TELEFONO_C;
            string CORREO_C = oContactoPNatural.CORREO_C;
            string DIRECCION_C = oContactoPNatural.DIRECCION_C;
            string XID_CPAIS = oContactoPNatural.XID_CPAIS == null ? " " : CShrapEncryption.DecryptString(oContactoPNatural.XID_CPAIS, VariablesWeb.AuthKey);
            string XID_CNACIONALIDAD = oContactoPNatural.XID_CNACIONALIDAD;
            string FECHA_NACIMIENTO_C = oContactoPNatural.FECHA_NACIMIENTO_C;
            string XID_CDEPARTAMENTO = oContactoPNatural.XID_CDEPARTAMENTO;
            string XID_CPROVINCIA = oContactoPNatural.XID_CPROVINCIA;
            string XID_CDISTRITO = oContactoPNatural.XID_CDISTRITO;

            if (NOMBRES_C == null)
            {
                ModelState.AddModelError("NOMBRES_C", "Debe Ingresar el Nombre");
            }
            if (APELLIDO_PATERNO_C == null)
            {
                ModelState.AddModelError("APELLIDO_PATERNO_C", "Debe Ingresar el Apellido Paterno");
            }
            /*if (APELLIDO_MATERNO == null)
            {
                ModelState.AddModelError("APELLIDO_MATERNO", "Debe Ingresar el Apellido Materno");
            }*/
            if (XID_CGENERO == null)
            {
                ModelState.AddModelError("XID_CGENERO", "Debe Ingresar el Tipo de Genero");
            }
            if (XID_CESTADOCIVIL == null)
            {
                ModelState.AddModelError("XID_CESTADOCIVIL", "Debe seleccionar el estdo Civil");
            }
            if (XID_CTDOCUMENTO == null)
            {
                ModelState.AddModelError("XID_CTDOCUMENTO", "Debe seleccionar el Tipo de Documento");
            }

            if (NUMERO_DOCUMENTO_C == null)
            {
                ModelState.AddModelError("NUMERO_DOCUMENTO_C", "Debe Ingresar el Nro de Documento");
            }
            if (TELEFONO_C == null)
            {
                ModelState.AddModelError("TELEFONO_C", "Debe Ingresar un Nro de Telefono");
            }
            if (CORREO_C == null)
            {
                ModelState.AddModelError("CORREO_C", "Debe ingresar el correo");
            }
            if (DIRECCION_C == null)
            {
                ModelState.AddModelError("DIRECCION_C", "Debe ingresar la Direccion");
            }
            if (FECHA_NACIMIENTO_C == null)
            {
                ModelState.AddModelError("FECHA_NACIMIENTO_C", "Debe ingresar la Fecha de Nacimianto");
            }
            if (XID_CPAIS.Equals(" "))
            {
                ModelState.AddModelError("XID_CPAIS", "Debe seleccionar el Pais");
            }
            /*if (XID_CPAIS.Equals("1")) //PERU
             {
                 if (XID_CDEPARTAMENTO == null)
                 {
                     ModelState.AddModelError("XID_CDEPARTAMENTO", "Debe seleccionar el Departamento");
                 }
                 if (XID_CPROVINCIA == null)
                 {
                     ModelState.AddModelError("XID_CPROVINCIA", "Debe seleccionar la Provincia");
                 }
                 if (XID_CDISTRITO == null)
                 {
                     ModelState.AddModelError("XID_CDISTRITO", "Debe seleccionar el Distrito");
                 }
             }*/
            if (XID_CNACIONALIDAD == null)
            {
                ModelState.AddModelError("XID_CNACIONALIDAD", "Debe seleccionar la Nacionalidad");
            }

            return ModelState.IsValid;
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ConsultarPersona(string Index)
        {
            bool flag = true;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            T_GENM_PERSONA_NATURAL o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL();

            try
            {
                
                o_GenmPersonaNatural.XPERSONANATURAL = Index;
                o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(o_GenmPersonaNatural);

                o_GenmPersonaNatural.T_GENM_PROVINCIA = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GenmPersonaNatural.XDEPARTAMENTO);
                o_GenmPersonaNatural.T_GENM_DISTRITO = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GenmPersonaNatural.XPROVINCIA);

                //o_GenmPersonaNatural.ListaDireccion = new T_GENM_DIRECCION_LN().prd_pagina_Direccion(PersonaNatural);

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
                rpta = flag,
                o_GenmPersonaNatural = o_GenmPersonaNatural
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
