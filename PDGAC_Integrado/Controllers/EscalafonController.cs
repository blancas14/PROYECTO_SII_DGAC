using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.ServiceAgents;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystemAttribute]
    public class EscalafonController : Controller
    {

        //********************
        // Variables Globales
        string Photo_Default = "https://via.placeholder.com/150";
        //Cantidad de meses para la próxima consulta
        int Add_Mont_Reniec = 3;
        //********************

        //
        // GET: /Escalafon/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            ViewBag.lDireccionMTC = new T_GENM_TRABAJADOR_LN().prd_get_direcciones_mtc();
            ViewBag.lCondicionLaboral = new T_GENM_CONDICION_LABORAL_LN().PRD_PAG_CONDICION_CONTRATO("", 1, 999);
            ViewBag.lEstadoTrabajador = new T_GENM_ESTADO_TRABAJADOR_LN().PRD_PAG_ESTADO_TRABAJADOR("", 1, 999);
            return View();
        }
        [UserSystemAttribute]
        public ActionResult ListarTrabajador(string NOMBRE_COMPLETO, string ESTADO_TRABAJADOR, string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA, string XID_CONDICION_LABORAL, string XID_TIPO_CONTRATO, int page = 0, int pageSize = 10)
        {
            string Var_NewTipoContrato = "0";

            if (!(XID_TIPO_CONTRATO.Equals("0")) && XID_TIPO_CONTRATO.Trim().Length > 0)
            {
                var split_contrato = XID_TIPO_CONTRATO.Split(',');
                foreach (var item in split_contrato)
                {
                    Var_NewTipoContrato = Var_NewTipoContrato + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                }
                Var_NewTipoContrato = Var_NewTipoContrato.Substring(0, Var_NewTipoContrato.Trim().Length - 1);
            }
            else
            {
                Var_NewTipoContrato = "0";
            }
            
            List<T_GENM_TRABAJADOR> l_T_GENM_TRABAJADOR = new List<T_GENM_TRABAJADOR>();

            l_T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR_LN().PRD_PAGINA_TRABAJADOR_RRHH(NOMBRE_COMPLETO, ESTADO_TRABAJADOR, XID_DIRECCION_MTC, XID_COORDINACION_TECNICA, XID_CONDICION_LABORAL, Var_NewTipoContrato, page, pageSize);

            pageSize = l_T_GENM_TRABAJADOR.Count == 0 ? 0 : l_T_GENM_TRABAJADOR[0].TotalVirtual;

            return Json(new { DATA = l_T_GENM_TRABAJADOR, TOTAL = pageSize }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult General(string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "")
        {
            Session["obj_Personal_RENIEC"] = null;

            T_GENM_PERSONA_NATURAL o_GenmPersonaNatural = null;


            ViewBag.TipoCodigo = "OACI";

            if (XID_PERSONA_NATURAL.Trim().Equals(string.Empty))
            {
                o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL();
                o_GenmPersonaNatural.XPERSONANATURAL = XID_PERSONA_NATURAL;
                o_GenmPersonaNatural.FLG_ESTADO = true;

                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

                o_GenmPersonaNatural.ListaDireccion = new List<T_GENM_DIRECCION>();

                List<int> l_tipo_docu = new List<int>();
                l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.DNI);
                l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.PASAPORTE);
                l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.CE);
                ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100).Where(p => l_tipo_docu.Any(td => td == p.ID_TIPO_DOCUMENTO)).ToList();

                ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
                ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);
                ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
                ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
                ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);

                ViewBag.ListaProvincia_Reniec = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito_Reniec = new List<T_GENM_DISTRITO>();

                ViewBag.ListaProvincia_Nac = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito_Nac = new List<T_GENM_DISTRITO>();

                ViewBag.ListaNivelEducativo = new T_MAE_NIVEL_EDUCATIVO_LN().PRD_SEL_PAG_NIVEL_EDUCATIVO("", 1, 100);

                ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
                ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

                var genero = (int)EnumGenero.MASCULINO;
                var estado_civil = (int)EnumEstadoCivil.Soltero;
                var pais = (int)EnumPais.Peru;
                var nacionalidad = (int)EnumNacionalidad.Peruano;
                var tipodoc = (int)EnumTipoDocumentoIdentidad.DNI;


                o_GenmPersonaNatural.XTIPOGENERO = CShrapEncryption.EncryptString(genero.ToString(), VariablesWeb.AuthKey);
                o_GenmPersonaNatural.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(estado_civil.ToString(), VariablesWeb.AuthKey);
                o_GenmPersonaNatural.XPAIS = CShrapEncryption.EncryptString(pais.ToString(), VariablesWeb.AuthKey);
                o_GenmPersonaNatural.XID_NACIONALIDAD = CShrapEncryption.EncryptString(nacionalidad.ToString(), VariablesWeb.AuthKey);
                o_GenmPersonaNatural.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(tipodoc.ToString(), VariablesWeb.AuthKey);
                o_GenmPersonaNatural.DIRECCION = "";
                o_GenmPersonaNatural.FECHA_NACIMIENTO = "";
                o_GenmPersonaNatural.TELEFONO = "";
                o_GenmPersonaNatural.CORREO_INSTITUCIONAL = "";
                o_GenmPersonaNatural.XID_USUARIO = "";
            }
            else
            {
                o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL();
                o_GenmPersonaNatural.XPERSONANATURAL = XID_PERSONA_NATURAL;
                //o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(o_GenmPersonaNatural);

                o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL_LN().PRD_MSELECT_PN_ESCALAFON(o_GenmPersonaNatural);

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GenmPersonaNatural.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GenmPersonaNatural.XPROVINCIA);

                ViewBag.ListaProvincia_Reniec = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GenmPersonaNatural.XDEPARTAMENTO_RENIEC);
                ViewBag.ListaDistrito_Reniec = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GenmPersonaNatural.XPROVINCIA_RENIEC);

                ViewBag.ListaProvincia_Nac = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GenmPersonaNatural.XDEPARTAMENTO_NAC);
                ViewBag.ListaDistrito_Nac = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GenmPersonaNatural.XPROVINCIA_NAC);

                o_GenmPersonaNatural.ListaDireccion = new T_GENM_DIRECCION_LN().prd_pagina_Direccion(XID_PERSONA_NATURAL);

                T_GENM_TRABAJADOR O__GENM_TRABAJADOR = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(XID_TRABAJADOR);

                o_GenmPersonaNatural.CORREO_INSTITUCIONAL = DataUtil.NullString( O__GENM_TRABAJADOR.LOGIN).Length>0 ? O__GENM_TRABAJADOR.LOGIN.ToUpper() : "";
                o_GenmPersonaNatural.XID_USUARIO = O__GENM_TRABAJADOR.XID_USUARIO;
                o_GenmPersonaNatural.XID_TRABAJADOR = XID_TRABAJADOR;

                LlenarMaestras();
            }

            return View(o_GenmPersonaNatural);
        }


        /// <summary>
        /// GET INFO BETWEEN APP AND RENIEC
        /// </summary>
        /// <param name="XID_TIPO_DOCUMENTO"></param>
        /// <param name="NUMERO_DOCUMENTO"></param>
        /// <param name="success"></param>
        /// <param name="consulto_wwss"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        [UserSystemAttribute]
        private T_GENM_PERSONA_NATURAL GetInfoDocumentBeetween_App_And_RENIEC(string XID_TIPO_DOCUMENTO, string NUMERO_DOCUMENTO , out bool success,out bool consulto_wwss, out string message)
        {
            bool flg_consulta_wwss = true;
            bool valido = true;
            string mensage = "";
            T_GENM_PERSONA_NATURAL o_PersonaNatural = null;
            try
            {

                if (Session["obj_Personal_RENIEC"] == null || DataUtil.NullString(Session["DNI_Consulta"]) != DataUtil.NullString(NUMERO_DOCUMENTO))
                {
                    o_PersonaNatural = new T_GENM_PERSONA_NATURAL();
                    o_PersonaNatural.XID_TIPO_DOCUMENTO = XID_TIPO_DOCUMENTO;
                    o_PersonaNatural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;

                    //OBTIENE INFORMACION DEL SISTEMA
                    o_PersonaNatural = new T_GENM_PERSONA_NATURAL_LN().prd_pagina_persona_natural(o_PersonaNatural);

                    if (o_PersonaNatural == null)
                    {
                        #region CONSULTA WWSS RENIEC
                        //CONSULTA INFORMACION DESDE RENIEC
                        T_GENM_PERSONA_NATURAL objReniec = null;

                        //Consultamos informacion desde RENIEC
                        mResponse error;
                        bool flg_consulta = true;
                        int t_document = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));

                        error = new mResponse();

                        switch (t_document)
                        {
                            case (int)EnumTipoDocumento.DNI:
                                objReniec = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out error);
                                break;
                        }

                        if (objReniec == null)
                        {
                            flg_consulta_wwss = flg_consulta;
                            valido = !valido;
                            mensage = error.Mensaje;
                        }
                        else
                        {
                            o_PersonaNatural = new T_GENM_PERSONA_NATURAL();
                            o_PersonaNatural.XID_TIPO_DOCUMENTO = XID_TIPO_DOCUMENTO;
                            o_PersonaNatural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                            o_PersonaNatural.NOMBRE = objReniec.NOMBRE;
                            o_PersonaNatural.APELLIDO_PATERNO = objReniec.APELLIDO_PATERNO;
                            o_PersonaNatural.APELLIDO_MATERNO = objReniec.APELLIDO_MATERNO;
                            o_PersonaNatural.DIRECCION_RENIEC = objReniec.DIRECCION;
                            o_PersonaNatural.XTIPOESTADOCIVIL = objReniec.ESTADO_CIVIL;
                            o_PersonaNatural.RESTRICCION = objReniec.RESTRICCION;
                            o_PersonaNatural.UBIGEO = objReniec.UBIGEO;
                            o_PersonaNatural.FOTO_RENIEC = objReniec.FOTO_RENIEC;
                            o_PersonaNatural.FEC_CONSULTA_RENIEC = Variables.FechaHoy;
                            o_PersonaNatural.FEC_PROX_CONSULTA_RENIEC = Variables.FechaHoy.AddMonths(Add_Mont_Reniec);

                        }
                        #endregion
                    }
                    else
                    {
                        //VERIFICAMOS LA FECHA DE CONSULTA A RENIEC
                        if (o_PersonaNatural.FEC_CONSULTA_RENIEC == null || o_PersonaNatural.FEC_PROX_CONSULTA_RENIEC < Variables.FechaHoy)
                        {
                            #region CONSULTA WWSS RENIEC
                            //CONSULTAMOS DATOS DE RENIEC
                            //CONSULTA INFORMACION DESDE RENIEC
                            T_GENM_PERSONA_NATURAL objReniec = null;

                            //Consultamos informacion desde RENIEC
                            mResponse error;
                            bool flg_consulta = true;
                            int t_document = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));

                            error = new mResponse();

                            switch (t_document)
                            {
                                case (int)EnumTipoDocumento.DNI:
                                    objReniec = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out error);
                                    break;
                            }

                            if (objReniec == null)
                            {
                                flg_consulta_wwss = flg_consulta;
                                valido = !valido;
                                mensage = error.Mensaje;
                            }
                            else
                            {
                                o_PersonaNatural = new T_GENM_PERSONA_NATURAL();
                                o_PersonaNatural.XID_TIPO_DOCUMENTO = XID_TIPO_DOCUMENTO;
                                o_PersonaNatural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                                o_PersonaNatural.NOMBRE = objReniec.NOMBRE;
                                o_PersonaNatural.APELLIDO_PATERNO = objReniec.APELLIDO_PATERNO;
                                o_PersonaNatural.APELLIDO_MATERNO = objReniec.APELLIDO_MATERNO;
                                o_PersonaNatural.DIRECCION_RENIEC = objReniec.DIRECCION;
                                o_PersonaNatural.XTIPOESTADOCIVIL = objReniec.ESTADO_CIVIL;
                                o_PersonaNatural.RESTRICCION = objReniec.RESTRICCION;
                                o_PersonaNatural.UBIGEO = objReniec.UBIGEO;
                                o_PersonaNatural.FOTO_RENIEC = objReniec.FOTO_RENIEC;

                                o_PersonaNatural.FEC_CONSULTA_RENIEC = Variables.FechaHoy;
                                o_PersonaNatural.FEC_PROX_CONSULTA_RENIEC = Variables.FechaHoy.AddMonths(Add_Mont_Reniec);

                            }
                            #endregion
                        }
                    }

                    Session["obj_Personal_RENIEC"] = o_PersonaNatural;
                }
                else
                {
                    o_PersonaNatural = (T_GENM_PERSONA_NATURAL)Session["obj_Personal_RENIEC"];
                }

                if (o_PersonaNatural != null)
                    Session["DNI_Consulta"] = DataUtil.NullString(o_PersonaNatural.NUMERO_DOCUMENTO);
            }
            catch (Exception ex)
            {
                flg_consulta_wwss = false;
                success = false;
                message = ex.Message.ToString();
            }

            consulto_wwss = flg_consulta_wwss;
            success = valido;
            message = mensage;

            return o_PersonaNatural;
        }
         


        /// <summary>
        /// CONSULTA MAESTRA DE TIPO DE DOCUMENTO (DNI - CARNET. EXTRANJERIA)
        /// </summary>
        /// <param name="XID_TIPO_DOCUMENTO"></param>
        /// <param name="NUMERO_DOCUMENTO"></param>
        /// <param name="XPERSONANATURAL"></param>
        /// <returns></returns>
        [UserSystemAttribute]
        [AjaxOnly]
        public ActionResult ServiciosDoc(string XID_TIPO_DOCUMENTO, string NUMERO_DOCUMENTO, string XPERSONANATURAL)
        {

            bool success = true;
            bool consulto_wwss = true;
            string message = "";

            T_GENM_PERSONA_NATURAL o_PersonaNatural = null;

            try
            {

                if (DataUtil.NullString(Session["DNI_Consulta"]).Length == 0 || DataUtil.NullString(Session["DNI_Consulta"]) != DataUtil.NullString(NUMERO_DOCUMENTO))
                {
                    Session["obj_Personal_RENIEC"] = null;
                }
                o_PersonaNatural = GetInfoDocumentBeetween_App_And_RENIEC(XID_TIPO_DOCUMENTO, NUMERO_DOCUMENTO, out success, out consulto_wwss, out message);

                if (o_PersonaNatural==null)
                {
                    return Json(new
                    {
                        flg_consulta = consulto_wwss,
                        rpta = success,
                        errores = message,
                        data = o_PersonaNatural
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                    o_PersonaNatural.FOTO = "data:image/png;base64," + Convert.ToBase64String(o_PersonaNatural.FOTO_RENIEC).ToString();
            }
            catch (Exception ex)
            {
                success = !success;
                consulto_wwss = !consulto_wwss;
                message = ex.Message.ToString();
            }

            return Json(new
            {
                flg_consulta = consulto_wwss,
                rpta = success,
                errores = message,
                data = o_PersonaNatural
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [AjaxOnly]
        public ActionResult EvaluaTipoDoc(string XID_TIPO_DOCUMENTO)
        {
            bool valido = true;
            string min_caracter = "";
            string max_caracter = "";
            string data_valid = "";
            int t_document = XID_TIPO_DOCUMENTO.Length>0 ? DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey)) : 0;

            switch (t_document)
            {
                case (int)EnumTipoDocumento.DNI:
                    valido = false;
                    min_caracter = ((int)EnumDNI.min_length).ToString();
                    max_caracter = ((int)EnumDNI.max_length).ToString();
                    data_valid = "num";
                    break;
                case (int)EnumTipoDocumento.RUC:
                    valido = false;
                    min_caracter = ((int)EnumRUC.min_length).ToString();
                    max_caracter = ((int)EnumRUC.max_length).ToString();
                    data_valid = "num";
                    break;
                case (int)EnumTipoDocumento.CE:
                    valido = false;
                    min_caracter = ((int)EnumCE.min_length).ToString();
                    max_caracter = ((int)EnumCE.max_length).ToString();
                    data_valid = "";
                    break;
                case (int)EnumTipoDocumento.PASAPORTE:
                    valido = true;
                    min_caracter = ((int)EnumPASAPORTE.min_length).ToString();
                    max_caracter = ((int)EnumPASAPORTE.max_length).ToString();
                    data_valid = "";
                    break;
                case (int)EnumTipoDocumento.OTRO:
                    valido = true;
                    min_caracter = ((int)EnumTipoDocumento.OTRO).ToString();
                    max_caracter = ((int)EnumTipoDocumento.OTRO).ToString();
                    data_valid = "none";
                    break;
            }

            return Json(new
            {
                rpta = valido,
                min_caracter = min_caracter,
                max_caracter = max_caracter,
                data_valid = data_valid

            }, JsonRequestBehavior.AllowGet);
        }

        #region CONSLTA RENIEC
        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural(string NUMERO_DOCUMENTO, out bool flg_consulta, out string error)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSReniecConsultaDNIHttpService wsReniecConsultaDNI = new WSReniecConsultaDNIHttpService();
            wsReniecConsultaDNI.Timeout = 20000;
            wsReniecConsultaDNI.Proxy = _webP;
            wsReniecConsultaDNI.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {
                var consultaDNI = new objConsultaDNI()
                {
                    usuario = Variables.usuario_RENIEC,
                    password = Variables.password_RENIEC,
                    nuDniConsulta = (NUMERO_DOCUMENTO ?? "")
                };
                var response = wsReniecConsultaDNI.ReniecConsultDni(new ReniecConsultDni() { consultaDNI = consultaDNI });

                if (response.ListaConsulta.coResultado == "0000")
                {
                    flg_consulta = true;
                    var datosPersona = response.ListaConsulta.datosPersona;

                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = DataUtil.NullString(datosPersona.prenombres);
                    o_Persona_Natural.APELLIDO_PATERNO = DataUtil.NullString(datosPersona.apPrimer);
                    o_Persona_Natural.APELLIDO_MATERNO = DataUtil.NullString(datosPersona.apSegundo);
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                    o_Persona_Natural.DIRECCION = DataUtil.NullString(datosPersona.direccion);
                    o_Persona_Natural.FOTO_RENIEC = datosPersona.foto;
                    o_Persona_Natural.ESTADO_CIVIL = DataUtil.NullString(datosPersona.estadoCivil);
                    o_Persona_Natural.RESTRICCION = DataUtil.NullString(datosPersona.restriccion);
                    o_Persona_Natural.UBIGEO = DataUtil.NullString(datosPersona.ubigeo);
                }
                else if (response.ListaConsulta.coResultado == "0999" || response.ListaConsulta.coResultado == "0001")
                {
                    flg_consulta = false;
                    error = DataUtil.NullString(response.ListaConsulta.deResultado);
                }
                else
                {
                    flg_consulta = true;
                    error = DataUtil.NullString(response.ListaConsulta.deResultado);
                }
            }
            catch (Exception ex)
            {
                flg_consulta = true;
                error = "El servicio con la RENIEC no esta operativo, por favor continue rellenando los campos manualmente." + ex.Message.ToString();
            }

            return o_Persona_Natural;
        }
        #endregion

        private void LlenarMaestras()
        {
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
            ViewBag.ListaNivelEducativo = new T_MAE_NIVEL_EDUCATIVO_LN().PRD_SEL_PAG_NIVEL_EDUCATIVO("", 1, 100);
            ViewBag.ListaTipoParentesco = new T_MAE_TIPO_PARENTESCO_LN().PRD_PAGINA_TIPO_PARENTESCO("", 1, 100);
        }

        private bool ValidaPersonaNatural(T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL){

            ModelState.Clear();
            //declaramos las variables

            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.NOMBRE).Length == 0) ModelState.AddModelError("NOMBRE", "Debe Ingresar un Nombre");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.APELLIDO_PATERNO).Length == 0) ModelState.AddModelError("APELLIDO_PATERNO", "Debe Ingresar el apellido paterno");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.CORREO).Length == 0) ModelState.AddModelError("CORREO", "Debe Ingresar el correo personal");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.CORREO_INSTITUCIONAL).Length == 0) ModelState.AddModelError("CORREO_INSTITUCIONAL", "Debe completar el correo institucional");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XID_TIPO_DOCUMENTO).Length == 0) ModelState.AddModelError("XID_TIPO_DOCUMENTO", "Debe seleccionar el tipo de documento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO).Length == 0) ModelState.AddModelError("NUMERO_DOCUMENTO", "Debe ingresar el numero de documento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.DIRECCION_RENIEC).Length == 0) ModelState.AddModelError("DIRECCION_RENIEC", "Debe ingresar la direccion reclarada en el documento personal");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XDEPARTAMENTO_RENIEC).Length == 0) ModelState.AddModelError("XDEPARTAMENTO_RENIEC", "Debe seleccionar el departamento declarado en el documento personal");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XPROVINCIA_RENIEC).Length == 0) ModelState.AddModelError("XPROVINCIA_RENIEC", "Debe seleccionar la provincia declarada en el documento personal");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XDISTRITO_RENIEC).Length == 0) ModelState.AddModelError("XDISTRITO_RENIEC", "Debe seleccionar el distrito declarado en el documento personal");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.TELEFONO).Length == 0) ModelState.AddModelError("TELEFONO", "Debe Ingresar el número de teléfono");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.CELULAR).Length == 0) ModelState.AddModelError("CELULAR", "Debe ingresar el número de celular");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.RUC).Length == 0) ModelState.AddModelError("RUC", "Debe ingresar el RUC");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.DIRECCION).Length == 0) ModelState.AddModelError("DIRECCION", "Debe ingresar la direccion");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XDEPARTAMENTO).Length == 0) ModelState.AddModelError("XDEPARTAMENTO", "Debe seleccionar el departamento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XPROVINCIA).Length == 0) ModelState.AddModelError("XPROVINCIA", "Debe seleccionar la provincia");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XDISTRITO).Length == 0) ModelState.AddModelError("XDISTRITO", "Debe seleccionar el distrito");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.TELEFONO_ADICIONAL).Length == 0) ModelState.AddModelError("TELEFONO_ADICIONAL", "Debe ingresar el nuemero de teléfono adicional");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.FECHA_NACIMIENTO).Length == 0) ModelState.AddModelError("FECHA_NACIMIENTO", "Debe ingresar la fecha de nacimiento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XPAIS).Length == 0) ModelState.AddModelError("XPAIS", "Debe seleccionar el pais");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XDEPARTAMENTO_NAC).Length == 0) ModelState.AddModelError("XDEPARTAMENTO_NAC", "Debe seleccionar el departamento de nacimiento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XPROVINCIA_NAC).Length == 0) ModelState.AddModelError("XPROVINCIA_NAC", "Debe seleccionar la provincia de nacimiento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XDISTRITO_NAC).Length == 0) ModelState.AddModelError("XDISTRITO_NAC", "Debe seleccionar el distrito de nacimiento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XID_NACIONALIDAD).Length == 0) ModelState.AddModelError("XID_NACIONALIDAD", "Debe seleccionar la nacionalidad");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.GRUPO_SANGUINEO).Length == 0) ModelState.AddModelError("GRUPO_SANGUINEO", "Debe ingresar el grupo sanguineo");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XID_NIVEL_EDUCATIVO).Length == 0) ModelState.AddModelError("XID_NIVEL_EDUCATIVO", "Debe seleccionar el nivel educativo");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL).Length == 0) ModelState.AddModelError("XTIPOESTADOCIVIL", "Debe seleccionar el estado civil");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XTIPOGENERO).Length == 0) ModelState.AddModelError("XTIPOGENERO", "Debe seleccionar el genero");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SavePersonal(T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL)
        {
            bool valido = ValidaPersonaNatural(o_GENM_PERSONA_NATURAL);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    bool success = true;
                    bool consulto_wwss = true;
                    string message = "";

                    T_GENM_PERSONA_NATURAL o_PersonaNatural = null;
                    int _id_Tipo_Documento = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERSONA_NATURAL.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                    if(_id_Tipo_Documento == (int)EnumTipoDocumento.DNI)
                    {
                        if (Session["obj_Personal_RENIEC"] == null || DataUtil.NullString(Session["DNI_Consulta"]) != DataUtil.NullString(o_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO))
                            o_PersonaNatural = GetInfoDocumentBeetween_App_And_RENIEC(o_GENM_PERSONA_NATURAL.XID_TIPO_DOCUMENTO, o_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO, out success, out consulto_wwss, out message);
                        
                        else
                            o_PersonaNatural = (T_GENM_PERSONA_NATURAL)Session["obj_Personal_RENIEC"];
                        
                        
                        
                        if (o_PersonaNatural == null)
                        {
                            lista.Add("*", "Se detectó un inconveniente al realizar la consulta del DNI. "+message);
                            return Json(new
                            {
                                rpta = !success,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            o_GENM_PERSONA_NATURAL.NOMBRE = o_PersonaNatural.NOMBRE;
                            o_GENM_PERSONA_NATURAL.APELLIDO_PATERNO = o_PersonaNatural.APELLIDO_PATERNO;
                            o_GENM_PERSONA_NATURAL.APELLIDO_MATERNO = o_PersonaNatural.APELLIDO_MATERNO;
                            o_GENM_PERSONA_NATURAL.DIRECCION_RENIEC = o_PersonaNatural.DIRECCION_RENIEC;

                            o_GENM_PERSONA_NATURAL.ESTADO_CIVIL = o_PersonaNatural.XTIPOESTADOCIVIL;
                            o_GENM_PERSONA_NATURAL.RESTRICCION = o_PersonaNatural.RESTRICCION;
                            o_GENM_PERSONA_NATURAL.DESC_UBIGEO_RENIEC = o_PersonaNatural.UBIGEO;
                            o_GENM_PERSONA_NATURAL.FOTO_RENIEC = o_PersonaNatural.FOTO_RENIEC;
                            o_GENM_PERSONA_NATURAL.FEC_CONSULTA_RENIEC = o_PersonaNatural.FEC_CONSULTA_RENIEC;
                            o_GENM_PERSONA_NATURAL.FEC_PROX_CONSULTA_RENIEC = o_PersonaNatural.FEC_PROX_CONSULTA_RENIEC;
                        }
                    }

                    o_GENM_PERSONA_NATURAL.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_PERSONA_NATURAL.FEC_REG = Variables.FechaHoy;
                    o_GENM_PERSONA_NATURAL.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_PERSONA_NATURAL.FEC_ACT = Variables.FechaHoy;

                    result = new T_GENM_PERSONA_NATURAL_LN().prd_insertar_PN_Escalafon(o_GENM_PERSONA_NATURAL);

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
                        rpta = !valido,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json(new
                {
                    rpta = false,
                    errores = Utiles.GetErrorsFromModelState(ModelState),
                }, JsonRequestBehavior.AllowGet);
            }
            

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("General", new { XID_PERSONA_NATURAL = result["XPERSONA_NATURAL"].ToString(), XID_TRABAJADOR = result["XID_TRABAJADOR"].ToString(), success = Convert.ToInt16(true).ToString()  })
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult Laboral(string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "")
        {
            T_GENM_PERSONA_NATURAL OBJ = new T_GENM_PERSONA_NATURAL();
            T_GENM_TRABAJADOR o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();

            OBJ.XPERSONANATURAL = XID_PERSONA_NATURAL;
            OBJ = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(OBJ);

            var result = new T_GENM_CONTRATO_TRABAJADOR_LN().PRD_SELECT_CONTRATOS(XID_TRABAJADOR);

            /*Llenado de tablas Maestras*/
            Llena_Tablas_Maestras_Laboral();

            if(result.Count()>0)
            {
                string _xid_contrato_trabajador = result.OrderByDescending(p => p.DESC_FECHA_CONTRATO).First().XID_CONTRATO_TRABAJADOR;
                o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR_LN().prd_get_DatosContrato(_xid_contrato_trabajador);
                ViewBag.FlgContrato = true;

                //Tipo de contrato
                if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_CONDICION_LABORAL).Length > 0) ViewBag.LTIpoContrato = new T_MAE_TIPO_CONTRATO_LN().PRD_GET_CONTRATO_BY_CLABORAL(o_GENM_TRABAJADOR.XID_CONDICION_LABORAL);

                //Segun Contrato
                if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_SEDE).Length>0) ViewBag.LDirecciones = new T_GENM_DIRECCION_MTC_LN().PRD_PAG_DIRECCION_BY_SEDE(o_GENM_TRABAJADOR.XID_SEDE);
                if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_DIRECCION_MTC).Length > 0) ViewBag.LCordinaciones = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_TRABAJADOR.XID_DIRECCION_MTC.Trim(), VariablesWeb.AuthKey)));

                //Ubicación física
                if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_SEDE_RRHH).Length > 0) ViewBag.LDirecciones_RRHH = new T_GENM_DIRECCION_MTC_LN().PRD_PAG_DIRECCION_BY_SEDE(o_GENM_TRABAJADOR.XID_SEDE_RRHH);
                if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_DIRECCION_MTC_RRHH).Length > 0) ViewBag.LCordinaciones_RRHH = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_TRABAJADOR.XID_DIRECCION_MTC_RRHH.Trim(), VariablesWeb.AuthKey)));

            }
            else
            {
                ViewBag.FlgContrato = false;
                o_GENM_TRABAJADOR.XID_PERSONA_NATURAL = XID_PERSONA_NATURAL;
                o_GENM_TRABAJADOR.XID_TRABAJADOR = XID_TRABAJADOR;
            }

            ViewBag.NombrePersonal = DataUtil.NullString(OBJ.NOMBRE) + " " + DataUtil.NullString(OBJ.APELLIDO_PATERNO) + " " + DataUtil.NullString(OBJ.APELLIDO_MATERNO);            

            

            return View(o_GENM_TRABAJADOR);
        }

        public void Llena_Tablas_Maestras_Laboral()
        {
            ViewBag.LTIpoContrato = new List<T_MAE_TIPO_CONTRATO>();

            ViewBag.LDirecciones = new List<T_GENM_DIRECCION_MTC>();
            ViewBag.LCordinaciones = new List<T_GENM_COORDINACION_TECNICA>();

            ViewBag.LDirecciones_RRHH = new List<T_GENM_DIRECCION_MTC>();
            ViewBag.LCordinaciones_RRHH = new List<T_GENM_COORDINACION_TECNICA>();

            ViewBag.LEstado_Trabajador = new T_GENM_ESTADO_TRABAJADOR_LN().PRD_PAG_ESTADO_TRABAJADOR("", 1, 999);
            ViewBag.LCondicionLaboral = new T_GENM_CONDICION_LABORAL_LN().PRD_PAG_CONDICION_CONTRATO("", 1, 999);
            ViewBag.LProfesion = new  T_GENM_PROFESION_LN().PRD_PAG_PROFESION_CONTRATO("", 1, 9999);
            ViewBag.LSede = new T_GENM_SEDE_LN().PRD_PAG_SEDE_CONTRATO("", 1, 99);
            ViewBag.LEstidadBancaria = new T_GENM_ENTIDAD_FINANCIERA_LN().PRD_PAGINA_ENTIDAD_FINANZA("", 1, 999);
            ViewBag.l_Cargo = new T_MAE_CARGO_DGAC_LN().PRD_SEL_CARGO_DGAC();
            ViewBag.LTipoCuenta = new T_GENM_TIPO_CUENTA_LN().PRD_PAG_TIPO_CUENTA_BANCO("", 1, 99);
            ViewBag.LTipoNivel= new T_GENM_NIVEL_TRABAJADOR_LN().PRD_PAG_TIPO_NIVEL_TRABAJADOR("", 1, 999);
            ViewBag.LTipoComision = new T_GENM_TIPO_COMISION_SEGURO_LN().PRD_PAG_TIPO_COMISION_SEGURO("", 1, 999);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarTipoContrato(string XID_CONDICION_LABORAL)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_TIPO_CONTRATO> l_T_MAE_TIPO_CONTRATO = new List<T_MAE_TIPO_CONTRATO>();

            try
            {
                l_T_MAE_TIPO_CONTRATO = new T_MAE_TIPO_CONTRATO_LN().PRD_GET_CONTRATO_BY_CLABORAL(XID_CONDICION_LABORAL);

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
                l_T_MAE_TIPO_CONTRATO = l_T_MAE_TIPO_CONTRATO
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarDireccionMTC(string XID_SEDE)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_DIRECCION_MTC> l_T_GENM_DIRECCION_MTC = new List<T_GENM_DIRECCION_MTC>();

            try
            {
                l_T_GENM_DIRECCION_MTC = new T_GENM_DIRECCION_MTC_LN().PRD_PAG_DIRECCION_BY_SEDE(XID_SEDE);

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
                l_T_GENM_DIRECCION_MTC = l_T_GENM_DIRECCION_MTC
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarCoordinacionTecnica(string XID_DIRECCION)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_COORDINACION_TECNICA> l_T_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();

            try
            {
                l_T_GENM_COORDINACION_TECNICA = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_DIRECCION.Trim(), VariablesWeb.AuthKey)));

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
                l_T_GENM_COORDINACION_TECNICA = l_T_GENM_COORDINACION_TECNICA
            }, JsonRequestBehavior.AllowGet);
        }

        private bool ValidaDatosLaborales(T_GENM_TRABAJADOR o_GENM_TRABAJADOR)
        {
            ModelState.Clear();

            /*CONDICION LABORAL*/
            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_ESTADO_TRABAJADOR).Length == 0) ModelState.AddModelError("*", "Debe seleccionar el estado del trabajaor");
            //if (DataUtil.NullString(o_GENM_TRABAJADOR.DESC_RESOLUCION).Length == 0) ModelState.AddModelError("DESC_RESOLUCION", "Debe ingresar la fecha de la resolución");
            //if (DataUtil.NullString(o_GENM_TRABAJADOR.FEC_RESOLUCION).Length == 0) ModelState.AddModelError("FEC_RESOLUCION", "Debe ingresar la fecha de la resolución");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_CARGO_DGAC).Length == 0) ModelState.AddModelError("XID_CARGO_DGAC", "Debe ingresar el cargo");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.NRO_PLAZA).Length == 0) ModelState.AddModelError("NRO_PLAZA", "Debe ingresar el numnero de plaza");

            if (DataUtil.NullString(o_GENM_TRABAJADOR.FEC_CONTRATO).Length == 0) ModelState.AddModelError("FEC_CONTRATO", "Debe ingresar la fecha de Inicio de COntrato");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.FEC_FIN).Length == 0) ModelState.AddModelError("FEC_FIN", "Debe ingresar la fecha de Fin del Contrato");


            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_CONDICION_LABORAL).Length == 0) ModelState.AddModelError("XID_CONDICION_LABORAL", "Debe seleccionar la condicion laboral");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_TIPO_CONTRATO).Length == 0) ModelState.AddModelError("XID_TIPO_CONTRATO", "Debe seleccionar el tipo de contrato");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_PROFESION).Length == 0) ModelState.AddModelError("XID_PROFESION", "Debe seleccionar la profesion del instructor");

            /*UBICACION */

            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_SEDE).Length == 0) ModelState.AddModelError("XID_SEDE_CON", "Debe seleccionar la sede - Ubicacion según contrato");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_DIRECCION_MTC).Length == 0) ModelState.AddModelError("CBX_CON_XID_DIRECCION_MTC", "Debe seleccionar la dirección - Ubicacion según contrato");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_COORDINACION_TECNICA).Length == 0) ModelState.AddModelError("CBX_CON_XID_COORDINACION_TECNICA", "Debe seleccionar la coordinacion tecnica - Ubicacion según contrato");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_COORDINACION_TECNICA).Length == 0) ModelState.AddModelError("CBX_CON_XID_COORDINACION_TECNICA", "Debe seleccionar la coordinacion tecnica - Ubicacion según contrato");
            //if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_NIVEL_TRABAJADOR_CONTRATO).Length == 0) ModelState.AddModelError("XID_NIVEL_TRABAJADOR_CONTRATO", "Debe indicar el nivel del trabajador - Ubicacion según contrato");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_NIVEL_TRABAJADOR).Length == 0) ModelState.AddModelError("XID_NIVEL_TRABAJADOR", "Debe indicar el nivel del trabajador - Ubicacion según contrato");

            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_SEDE_RRHH).Length == 0) ModelState.AddModelError("XID_SEDE_RRHH", "Debe seleccionar la Sede - Ubicación Física");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_DIRECCION_MTC_RRHH).Length == 0) ModelState.AddModelError("CBX_RRHH_XID_DIRECCION_MTC", "Debe seleccionar la dirección - Ubicación Física");
            if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_COORDINACION_TECNICA_RRHH).Length == 0) ModelState.AddModelError("CBX_RRHH_XID_COORDINACION_TECNICA", "Debe seleccionar la coordinación Técnica - Ubicación Fisica");
            //if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_NIVEL_TRABAJADOR_FISICO).Length == 0) ModelState.AddModelError("XID_NIVEL_TRABAJADOR_FISICO", "Debe indicar el nivel del trabajador - Ubicación física");

            /*CUENTAS ASOCIADAS*/
            /*************************/
            /*No son Datos Oblitorios*/
            /*************************/

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDatosLaroles(T_GENM_TRABAJADOR o_GENM_TRABAJADOR)
        {
            bool valido = ValidaDatosLaborales(o_GENM_TRABAJADOR);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    //bool success = true;
                    //bool consulto_wwss = true;
                    //string message = "";

                    o_GENM_TRABAJADOR.FEC_REG = Variables.FechaHoy;
                    o_GENM_TRABAJADOR.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_TRABAJADOR.FEC_ACT = Variables.FechaHoy;
                    o_GENM_TRABAJADOR.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA = new T_GEND_TRABAJADOR_INFO_FINANZA();

                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.FLG_BANCO_SUELDO = o_GENM_TRABAJADOR.FLG_BANCO_SUELDO;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.XID_HPJ_BANCO_SUELDO = o_GENM_TRABAJADOR.XID_HPJ_BANCO_SUELDO;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.XID_TIPO_CUENTA_BANCO_SUELDO = o_GENM_TRABAJADOR.XID_TIPO_CUENTA_BANCO_SUELDO;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_CTA_BANCO_SUELDO = o_GENM_TRABAJADOR.NRO_CTA_BANCO_SUELDO;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_CTA_CCI_BANCO_SUELDO = o_GENM_TRABAJADOR.NRO_CTA_CCI_BANCO_SUELDO;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.FLG_BANCO_AFP = o_GENM_TRABAJADOR.FLG_BANCO_AFP;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.XID_HPJ_BANCO_AFP = o_GENM_TRABAJADOR.XID_HPJ_BANCO_AFP;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.CUSS_AFP = o_GENM_TRABAJADOR.CUSSPP_AFP;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.FEC_AFILIACION_AFP = DataUtil.ObjectToDateTime(o_GENM_TRABAJADOR.FEC_AFILIACION_AFP);
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.XID_TIPO_COMISION_SEGURO = o_GENM_TRABAJADOR.XID_TIPO_COMISION_SEGURO;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.XID_HPJ_BANCO_CTS = o_GENM_TRABAJADOR.XID_HPJ_BANCO_CTS;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_CUENTA_BANCO_CTS = o_GENM_TRABAJADOR.NRO_CTA_BANCO_CTS;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.MONEDA_BANCO_CTS = o_GENM_TRABAJADOR.MONEDA_BANCO_CTS;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.REG_LABORAL = o_GENM_TRABAJADOR.REG_LABORAL;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.REG_PENSION = o_GENM_TRABAJADOR.REG_PENSION;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.NRO_ESSALUD = o_GENM_TRABAJADOR.NRO_ESSALUD;
                    o_GENM_TRABAJADOR.o_GEND_TRABAJADOR_INFO_FINANZA.IMEI_CELULAR = o_GENM_TRABAJADOR.IMEI_CELULAR;

                    if (DataUtil.NullString(o_GENM_TRABAJADOR.XID_CONTRATO_TRABAJADOR).Length == 0)
                    {                        
                        result = new T_GENM_TRABAJADOR_LN().PRD_INSERT_LABORAL_TRABAJADOR(o_GENM_TRABAJADOR);
                    }
                    else
                    {
                        result = new T_GENM_TRABAJADOR_LN().PRD_UPDATE_LAB_TRABAJADOR(o_GENM_TRABAJADOR);
                        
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
                            result = new T_GENM_TRABAJADOR_LN().prd_valida_vacacion(o_GENM_TRABAJADOR);                            
                        }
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
                        rpta = !valido,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json(new
                {
                    rpta = false,
                    errores = Utiles.GetErrorsFromModelState(ModelState),
                }, JsonRequestBehavior.AllowGet);
            }


            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Laboral", new { XID_PERSONA_NATURAL = result["XPERSONA_NATURAL"].ToString(), XID_TRABAJADOR = result["XID_TRABAJADOR"].ToString(), success = Convert.ToInt16(true).ToString() })
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public ActionResult FrmCese(string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "", bool FLG_CESE = false, string XID_CONTRATO_TRABAJADOR = "")
        {
            T_GENM_TRABAJADOR obj = new T_GENM_TRABAJADOR();
            obj.XID_TRABAJADOR = XID_TRABAJADOR;
            obj.XID_PERSONA_NATURAL = XID_PERSONA_NATURAL;
            obj.XID_CONTRATO_TRABAJADOR = XID_CONTRATO_TRABAJADOR;

            obj.o_GENM_CONTRATO_TRABAJADOR = new T_GENM_CONTRATO_TRABAJADOR();

            if(FLG_CESE)
            {
                obj.o_GENM_CONTRATO_TRABAJADOR = new T_GENM_CONTRATO_TRABAJADOR_LN().PRD_MSELEC_CESE(obj);
                obj.o_GENM_CONTRATO_TRABAJADOR.FLG_CESE_CONTRATO = FLG_CESE;
            }
            else
            {
                obj.o_GENM_CONTRATO_TRABAJADOR.FLG_CESE_CONTRATO = false;
            }

            return PartialView("_FrmCese",obj);
        }

        public ActionResult Formacion(string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "")
        {
            T_GENM_TRABAJADOR obj_Trabajador = new T_GENM_TRABAJADOR();

            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
            o_GENM_PERSONA_NATURAL.XPERSONANATURAL = XID_PERSONA_NATURAL;
            o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(o_GENM_PERSONA_NATURAL);
            o_GENM_PERSONA_NATURAL.XID_TRABAJADOR = XID_TRABAJADOR;

            ViewBag.NombrePersonal = DataUtil.NullString(o_GENM_PERSONA_NATURAL.NOMBRE) + " " + DataUtil.NullString(o_GENM_PERSONA_NATURAL.APELLIDO_PATERNO) + " " + DataUtil.NullString(o_GENM_PERSONA_NATURAL.APELLIDO_MATERNO);

            obj_Trabajador.XID_PERSONA_NATURAL = XID_PERSONA_NATURAL;
            obj_Trabajador.XID_TRABAJADOR = XID_TRABAJADOR;

            obj_Trabajador.l_T_GENM_TRABAJADOR_EXPERIENCIA = new T_GENM_TRABAJADOR_EXPERIENCIA_LN().PRD_PAG_EXPERIENCIA(XID_TRABAJADOR);
            obj_Trabajador.l_T_GENM_CONTRATO_TRABAJADOR = new T_GENM_TRABAJADOR_EXPERIENCIA_LN().PRD_PAG_SERVICIO_DGAC(XID_TRABAJADOR);

            return View(obj_Trabajador);
        }

        public ActionResult Academica(string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "")
        {
            T_GENM_TRABAJADOR o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
            T_GENM_PERSONA_NATURAL obj_PersonaNatural = new T_GENM_PERSONA_NATURAL();
            obj_PersonaNatural.XPERSONANATURAL = XID_PERSONA_NATURAL;
            o_GENM_TRABAJADOR.XID_PERSONA_NATURAL = XID_PERSONA_NATURAL;
            obj_PersonaNatural = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(obj_PersonaNatural);
            o_GENM_TRABAJADOR.XID_TRABAJADOR = XID_TRABAJADOR;
            o_GENM_TRABAJADOR.XID_PERSONA_NATURAL = XID_PERSONA_NATURAL;

            ViewBag.NombrePersonal = DataUtil.NullString(obj_PersonaNatural.NOMBRE) + " " + DataUtil.NullString(obj_PersonaNatural.APELLIDO_PATERNO) + " " + DataUtil.NullString(obj_PersonaNatural.APELLIDO_MATERNO);

            o_GENM_TRABAJADOR.l_GENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL_LN().prd_lista_cursos_personal(o_GENM_TRABAJADOR.XID_TRABAJADOR);

            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
            o_Conocimiento.XID_TRABAJADOR = o_GENM_TRABAJADOR.XID_TRABAJADOR;

            o_GENM_TRABAJADOR.l_GENM_TRABAJADOR_CONOCIMIENTO = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_PAG_CONOCIMIENTO(o_Conocimiento);

            return View(o_GENM_TRABAJADOR);
        }

        public ActionResult Instruccion(string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "")
        {
            T_GENM_TRABAJADOR o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
            T_GENM_PERSONA_NATURAL obj_PersonaNatural = new T_GENM_PERSONA_NATURAL();
            obj_PersonaNatural.XPERSONANATURAL = XID_PERSONA_NATURAL;
            o_GENM_TRABAJADOR.XID_PERSONA_NATURAL = XID_PERSONA_NATURAL;
            obj_PersonaNatural = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(obj_PersonaNatural);
            o_GENM_TRABAJADOR.XID_TRABAJADOR = XID_TRABAJADOR;
            o_GENM_TRABAJADOR.XID_PERSONA_NATURAL = XID_PERSONA_NATURAL;

            ViewBag.NombrePersonal = DataUtil.NullString(obj_PersonaNatural.NOMBRE) + " " + DataUtil.NullString(obj_PersonaNatural.APELLIDO_PATERNO) + " " + DataUtil.NullString(obj_PersonaNatural.APELLIDO_MATERNO);

            o_GENM_TRABAJADOR.l_GENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL_LN().prd_lista_cursos_personal(o_GENM_TRABAJADOR.XID_TRABAJADOR);

            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
            o_Conocimiento.XID_TRABAJADOR = o_GENM_TRABAJADOR.XID_TRABAJADOR;

            o_GENM_TRABAJADOR.l_GENM_TRABAJADOR_CONOCIMIENTO = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_PAG_CONOCIMIENTO(o_Conocimiento);

            #region DATA_CAPACITACION
            T_GENM_CAPACITACION_PERSONAL o_Capacitacion = new T_GENM_CAPACITACION_PERSONAL();
            o_Capacitacion.XID_TRABAJADOR = XID_TRABAJADOR;

            var o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(XID_TRABAJADOR);
            string Desc_Especialidad = "-";
            if (DataUtil.ObjectToInt32(o_Trabajador.ID_ESPECIALIDAD) > 0)
                Desc_Especialidad = new T_MAE_ESPECIALIDAD_LN().prd_lista_especialidad().Where(p => p.ID_ESPECIALIDAD == DataUtil.ObjectToInt32(o_Trabajador.ID_ESPECIALIDAD)).First().DESCRIPCION.ToString();

            ViewBag.HtmlCategorias = new T_MAE_CATEGORIA_CAPACITACION_LN().PRD_SELECT_HTML_CATEGORIAS();
            ViewBag.NombreTrabajador = o_Trabajador.FULLNAME_PERSONA_NATURAL;
            ViewBag.Especialidad = Desc_Especialidad;

            ViewBag.FLG_INSPECTOR = o_Trabajador.ID_INSPECTOR > 0 ? true : false;
            #endregion

            return View(o_GENM_TRABAJADOR);
        }

        public ActionResult Informatica(string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "")
        {
            T_GENM_TRABAJADOR o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
            T_GENM_PERSONA_NATURAL obj_PersonaNatural = new T_GENM_PERSONA_NATURAL();
            obj_PersonaNatural.XPERSONANATURAL = XID_PERSONA_NATURAL;
            o_GENM_TRABAJADOR.XID_PERSONA_NATURAL = XID_PERSONA_NATURAL;
            obj_PersonaNatural = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(obj_PersonaNatural);
            o_GENM_TRABAJADOR.XID_TRABAJADOR = XID_TRABAJADOR;
            o_GENM_TRABAJADOR.XID_PERSONA_NATURAL = XID_PERSONA_NATURAL;

            ViewBag.NombrePersonal = DataUtil.NullString(obj_PersonaNatural.NOMBRE) + " " + DataUtil.NullString(obj_PersonaNatural.APELLIDO_PATERNO) + " " + DataUtil.NullString(obj_PersonaNatural.APELLIDO_MATERNO);

            o_GENM_TRABAJADOR.l_GENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL_LN().prd_lista_cursos_personal(o_GENM_TRABAJADOR.XID_TRABAJADOR);

            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
            o_Conocimiento.XID_TRABAJADOR = o_GENM_TRABAJADOR.XID_TRABAJADOR;

            o_GENM_TRABAJADOR.l_GENM_TRABAJADOR_CONOCIMIENTO = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_PAG_CONOCIMIENTO(o_Conocimiento);

            return View(o_GENM_TRABAJADOR);
        }

        public ActionResult Familia(string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "")
        {
            Session["obj_Personal_RENIEC"] = null;

            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
            o_GENM_PERSONA_NATURAL.XPERSONANATURAL = XID_PERSONA_NATURAL;
            o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(o_GENM_PERSONA_NATURAL);
            o_GENM_PERSONA_NATURAL.XID_TRABAJADOR = XID_TRABAJADOR;

            ViewBag.NombrePersonal = DataUtil.NullString(o_GENM_PERSONA_NATURAL.NOMBRE) + " " + DataUtil.NullString(o_GENM_PERSONA_NATURAL.APELLIDO_PATERNO) + " " + DataUtil.NullString(o_GENM_PERSONA_NATURAL.APELLIDO_MATERNO);

            
            return View(o_GENM_PERSONA_NATURAL);
        }

        private bool ValidaDatosFamilia(T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL)
        {
            ModelState.Clear();
            //declaramos las variables

            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.NOMBRE).Length == 0) ModelState.AddModelError("NOMBRES", "Debe Ingresar un Nombre");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.APELLIDO_PATERNO).Length == 0) ModelState.AddModelError("APELLIDO_PATERNO", "Debe Ingresar el apellido paterno");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.CORREO).Length == 0) ModelState.AddModelError("CORREO", "Debe Ingresar el correo personal");
            //if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.CORREO_INSTITUCIONAL).Length == 0) ModelState.AddModelError("CORREO_INSTITUCIONAL", "Debe completar el correo institucional");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XID_TIPO_DOCUMENTO).Length == 0) ModelState.AddModelError("XID_TIPO_DOCUMENTO", "Debe seleccionar el tipo de documento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO).Length == 0) ModelState.AddModelError("NUMERO_DOCUMENTO", "Debe ingresar el numero de documento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.TELEFONO).Length == 0) ModelState.AddModelError("TELEFONO", "Debe Ingresar el número de teléfono");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.DIRECCION).Length == 0) ModelState.AddModelError("DIRECCION", "Debe ingresar la direccion");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XDEPARTAMENTO).Length == 0) ModelState.AddModelError("XDEPARTAMENTO", "Debe seleccionar el departamento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XPROVINCIA).Length == 0) ModelState.AddModelError("XPROVINCIA", "Debe seleccionar la provincia");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XDISTRITO).Length == 0) ModelState.AddModelError("XDISTRITO", "Debe seleccionar el distrito");
            //if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.TELEFONO_ADICIONAL).Length == 0) ModelState.AddModelError("TELEFONO_ADICIONAL", "Debe ingresar el nuemero de teléfono adicional");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.FECHA_NACIMIENTO).Length == 0) ModelState.AddModelError("FECHA_NACIMIENTO", "Debe ingresar la fecha de nacimiento");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XPAIS).Length == 0) ModelState.AddModelError("XPAIS", "Debe seleccionar el pais");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XID_NACIONALIDAD).Length == 0) ModelState.AddModelError("XID_NACIONALIDAD", "Debe seleccionar la nacionalidad");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL).Length == 0) ModelState.AddModelError("XTIPOESTADOCIVIL", "Debe seleccionar el estado civil");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XTIPOGENERO).Length == 0) ModelState.AddModelError("XTIPOGENERO", "Debe seleccionar el genero");
            if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.XID_TIPO_PARENTESCO).Length == 0) ModelState.AddModelError("XID_TIPO_PARENTESCO", "Debe Seleccion el parentesco");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SaveFamiliar(T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL)
        {
            bool valido = ValidaDatosFamilia(o_GENM_PERSONA_NATURAL);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    bool success = true;
                    bool consulto_wwss = true;
                    string message = "";

                    T_GENM_PERSONA_NATURAL o_PersonaNatural = null;
                    int _id_Tipo_Documento = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERSONA_NATURAL.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                    if (_id_Tipo_Documento == (int)EnumTipoDocumento.DNI)
                    {
                        if (Session["obj_Personal_RENIEC"] == null || DataUtil.NullString(Session["DNI_Consulta"]) != DataUtil.NullString(o_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO))
                        {
                            o_PersonaNatural = GetInfoDocumentBeetween_App_And_RENIEC(o_GENM_PERSONA_NATURAL.XID_TIPO_DOCUMENTO, o_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO, out success, out consulto_wwss, out message);
                        }
                        else
                        {
                            o_PersonaNatural = (T_GENM_PERSONA_NATURAL)Session["obj_Personal_RENIEC"];
                        }

                        if (o_PersonaNatural == null)
                        {
                            lista.Add("*", "Se detectó un inconveniente con el DNI al realizar la consulta con RENIEC. " + message);
                            return Json(new
                            {
                                rpta = !success,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            o_GENM_PERSONA_NATURAL.ESTADO_CIVIL = o_PersonaNatural.XTIPOESTADOCIVIL;
                            o_GENM_PERSONA_NATURAL.RESTRICCION = o_PersonaNatural.RESTRICCION;
                            o_GENM_PERSONA_NATURAL.DESC_UBIGEO_RENIEC = o_PersonaNatural.UBIGEO;
                            o_GENM_PERSONA_NATURAL.FOTO_RENIEC = o_PersonaNatural.FOTO_RENIEC;
                            o_GENM_PERSONA_NATURAL.FEC_CONSULTA_RENIEC = o_PersonaNatural.FEC_CONSULTA_RENIEC;
                            o_GENM_PERSONA_NATURAL.FEC_PROX_CONSULTA_RENIEC = o_PersonaNatural.FEC_PROX_CONSULTA_RENIEC;
                        }
                    }

                    o_GENM_PERSONA_NATURAL.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_PERSONA_NATURAL.FEC_REG = Variables.FechaHoy;
                    o_GENM_PERSONA_NATURAL.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_PERSONA_NATURAL.FEC_ACT = Variables.FechaHoy;


                    result = new T_GENM_PERSONA_NATURAL_LN().prd_insertar_PN_Escalafon_Familiar(o_GENM_PERSONA_NATURAL);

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
                        rpta = !valido,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }


            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Familia", new { XID_PERSONA_NATURAL = o_GENM_PERSONA_NATURAL.XPERSONANATURAL, XID_TRABAJADOR = o_GENM_PERSONA_NATURAL.XID_TRABAJADOR, success = Convert.ToInt16(true).ToString() })
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public ActionResult ParentescoFamilia(string XID_PERSONA_PARENTESCO = "", string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "", string XID_CONOCIDO_PARENTESCO = "")
        {
            T_GENM_PERSONA_PARENTESCO o_GENM_PERSONA_PARENTESCO = null;
            T_GENM_PERSONA_NATURAL _GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();


            _GENM_PERSONA_NATURAL.XPERSONANATURAL = XID_PERSONA_NATURAL;
            _GENM_PERSONA_NATURAL.XID_TRABAJADOR = XID_TRABAJADOR;

            if (DataUtil.NullString(XID_PERSONA_PARENTESCO).Trim().Equals(string.Empty))
            {
                o_GENM_PERSONA_PARENTESCO = new T_GENM_PERSONA_PARENTESCO();
                o_GENM_PERSONA_PARENTESCO.XID_PERSONA_PARENTESCO = XID_PERSONA_PARENTESCO;
                o_GENM_PERSONA_PARENTESCO.XPERSONANATURAL = XID_PERSONA_NATURAL;
                o_GENM_PERSONA_PARENTESCO.XID_CONOCIDO_PARENTESCO = XID_CONOCIDO_PARENTESCO;
                o_GENM_PERSONA_PARENTESCO.FLG_ESTADO = true;

                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

                o_GENM_PERSONA_PARENTESCO.o_GENM_PERSONA_NATURAL = _GENM_PERSONA_NATURAL;
            }
            else
            {
                o_GENM_PERSONA_PARENTESCO = new T_GENM_PERSONA_PARENTESCO();

                o_GENM_PERSONA_PARENTESCO.XID_PERSONA_PARENTESCO = XID_PERSONA_PARENTESCO;
                o_GENM_PERSONA_PARENTESCO.XPERSONANATURAL = XID_PERSONA_NATURAL;
                o_GENM_PERSONA_PARENTESCO.XID_CONOCIDO_PARENTESCO = XID_CONOCIDO_PARENTESCO;
                o_GENM_PERSONA_PARENTESCO.XID_TRABAJADOR = XID_TRABAJADOR;
                o_GENM_PERSONA_PARENTESCO.FLG_ESTADO = true;

                T_GENM_PERSONA_NATURAL OBJ = new T_GENM_PERSONA_PARENTESCO_LN().PRD_MSELECT_FAMILIAR_PN(XID_PERSONA_PARENTESCO);
                o_GENM_PERSONA_PARENTESCO.o_GENM_PERSONA_NATURAL = OBJ;

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(OBJ.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(OBJ.XPROVINCIA);


                ViewData["Id_Pasaporte"] = (int)EnumTipoDocumento.PASAPORTE;

            }

            
            LlenarMaestras();
            ViewBag.FLG_DNI = true;

            return PartialView("_AddParentesco", o_GENM_PERSONA_PARENTESCO);
        }

        public ActionResult Otros(string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "")
        {
            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
            o_GENM_PERSONA_NATURAL.XPERSONANATURAL = XID_PERSONA_NATURAL;
            o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(o_GENM_PERSONA_NATURAL);
            o_GENM_PERSONA_NATURAL.XID_TRABAJADOR = XID_TRABAJADOR;

            ViewBag.NombrePersonal = DataUtil.NullString(o_GENM_PERSONA_NATURAL.NOMBRE) + " " + DataUtil.NullString(o_GENM_PERSONA_NATURAL.APELLIDO_PATERNO) + " " + DataUtil.NullString(o_GENM_PERSONA_NATURAL.APELLIDO_MATERNO);


            return View(o_GENM_PERSONA_NATURAL);
        }

        public ActionResult Proyectos(string XID_PERSONA_NATURAL = "", string XID_TRABAJADOR = "")
        {
            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
            o_GENM_PERSONA_NATURAL.XPERSONANATURAL = XID_PERSONA_NATURAL;
            o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(o_GENM_PERSONA_NATURAL);
            o_GENM_PERSONA_NATURAL.XID_TRABAJADOR = XID_TRABAJADOR;

            ViewBag.NombrePersonal = DataUtil.NullString(o_GENM_PERSONA_NATURAL.NOMBRE) + " " + DataUtil.NullString(o_GENM_PERSONA_NATURAL.APELLIDO_PATERNO) + " " + DataUtil.NullString(o_GENM_PERSONA_NATURAL.APELLIDO_MATERNO);


            return View(o_GENM_PERSONA_NATURAL);
        }

        [UserSystemAttribute]
        public ActionResult ListarFamiliar(T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL)
        {

            List<T_GENM_PERSONA_PARENTESCO> l_T_GENM_PERSONA_PARENTESCO = new List<T_GENM_PERSONA_PARENTESCO>();

            l_T_GENM_PERSONA_PARENTESCO = new T_GENM_PERSONA_PARENTESCO_LN().PRD_PAGINA_FAMILIAR_PN(o_GENM_PERSONA_NATURAL.XPERSONANATURAL,o_GENM_PERSONA_NATURAL.XID_TRABAJADOR);

            return Json(new { DATA = l_T_GENM_PERSONA_PARENTESCO, TOTAL = l_T_GENM_PERSONA_PARENTESCO.Count() }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewContratos(string XID_TRABAJADOR = "", string XID_PERSONA_NATURAL = "")
        {
            T_GENM_TRABAJADOR obj_Trabajador = new T_GENM_TRABAJADOR();
            obj_Trabajador.XID_TRABAJADOR = XID_TRABAJADOR;

            var l_contratos = new T_GENM_CONTRATO_TRABAJADOR_LN().PRD_SELECT_CONTRATOS(XID_TRABAJADOR);

            obj_Trabajador.TREE_VIEW_CONTRATOS = new StringBuilder();
            if(l_contratos.Count()>0)
            {
                foreach (var item in l_contratos.GroupBy(p=>p.DESC_ANIO).Select(g=>g.First()).OrderByDescending(r=>r.DESC_ANIO).ToList())
                {
                    obj_Trabajador.TREE_VIEW_CONTRATOS.Append("<li data-expanded='true'>");
                    obj_Trabajador.TREE_VIEW_CONTRATOS.Append("<span class='k-sprite folder'></span>"+item.DESC_ANIO);
                    obj_Trabajador.TREE_VIEW_CONTRATOS.Append("<ul>");
                    foreach (var item_contrato in l_contratos.Where(p=>p.DESC_ANIO == item.DESC_ANIO).OrderByDescending(p=>p.ID_MES))
                    {
                        obj_Trabajador.TREE_VIEW_CONTRATOS.Append("<li data-contrato = '" + item_contrato.XID_CONTRATO_TRABAJADOR + "'>");
                        obj_Trabajador.TREE_VIEW_CONTRATOS.Append("<span class='k-sprite pdf'></span>");
                        obj_Trabajador.TREE_VIEW_CONTRATOS.Append(item_contrato.DESC_FECHA_CONTRATO);
                        obj_Trabajador.TREE_VIEW_CONTRATOS.Append("</li>");
                    }
                    obj_Trabajador.TREE_VIEW_CONTRATOS.Append("</ul>");
                    obj_Trabajador.TREE_VIEW_CONTRATOS.Append("</li>");
                }
            }

            Llena_Tablas_Maestras_Laboral();

            T_GENM_PERSONA_NATURAL obj = new T_GENM_PERSONA_NATURAL();
            obj.XPERSONANATURAL = XID_PERSONA_NATURAL;
            obj = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(obj);

            ViewBag.NombrePersonal = DataUtil.NullString(obj.NOMBRE) + " " + DataUtil.NullString(obj.APELLIDO_PATERNO) + " " + DataUtil.NullString(obj.APELLIDO_MATERNO);   

            return PartialView("_ViewContratos", obj_Trabajador);
        }

        [UserSystemAttribute]
        public ActionResult ListarContrato(string XID_CONTRATO_TRABAJADOR = "")
        {
            T_GENM_TRABAJADOR obj_Trabajador = new T_GENM_TRABAJADOR();
            obj_Trabajador.XID_CONTRATO_TRABAJADOR = XID_CONTRATO_TRABAJADOR;
            obj_Trabajador = new T_GENM_TRABAJADOR_LN().prd_get_DatosContrato(obj_Trabajador.XID_CONTRATO_TRABAJADOR);
            //Llena_Tablas_Maestras_Laboral();
            return PartialView("_ViewDatosLaborales", obj_Trabajador);
        }

        private bool ValidaSaveCese(T_GENM_TRABAJADOR objTrabajador)
        {
            ModelState.Clear();

            if (DataUtil.NullString(objTrabajador.FEC_CESE).Length == 0) ModelState.AddModelError("FEC_CESE", "Debe Ingresar un Fecha correcta");
            if (DataUtil.NullString(objTrabajador.OBSERVACION).Length == 0) ModelState.AddModelError("OBSERVACION", "Debe asignar una observación");

            return ModelState.IsValid;
        }

        public JsonResult SaveCeseContrato( T_GENM_TRABAJADOR objTrabajador)
        {
            var valido = ValidaSaveCese(objTrabajador);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objTrabajador.FEC_REG = DateTime.Now;
                    objTrabajador.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTrabajador.FLG_ESTADO = true;
                    result = new T_GENM_TRABAJADOR_LN().PRD_INSERT_CESE_CONTRATO(objTrabajador);


                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = !valido,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {

                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = !valido,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }

            }
            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Laboral", new { XID_PERSONA_NATURAL = objTrabajador.XID_PERSONA_NATURAL, XID_TRABAJADOR = objTrabajador.XID_TRABAJADOR, success = Convert.ToInt16(true).ToString() })
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult Experiencia(string XID_TRABAJADOR = "", string XID_TRABAJADOR_EXPERIENCIA="")
        {
            T_GENM_TRABAJADOR_EXPERIENCIA o_Experiencia = null;


            if (DataUtil.NullString(XID_TRABAJADOR_EXPERIENCIA).Trim().Equals(string.Empty))
            {
                o_Experiencia = new T_GENM_TRABAJADOR_EXPERIENCIA();
                o_Experiencia.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Experiencia.XID_TRABAJADOR_EXPERIENCIA = XID_TRABAJADOR_EXPERIENCIA;
            }
            else
            {
                o_Experiencia = new T_GENM_TRABAJADOR_EXPERIENCIA();
                o_Experiencia.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Experiencia.XID_TRABAJADOR_EXPERIENCIA = XID_TRABAJADOR_EXPERIENCIA;
                o_Experiencia = new T_GENM_TRABAJADOR_EXPERIENCIA_LN().PRD_MSELEC_EXPERIENCIA(o_Experiencia);

            }

            return PartialView("_Experiencia", o_Experiencia);
        }

        [UserSystem]
        public JsonResult SaveExperiencia(T_GENM_TRABAJADOR_EXPERIENCIA o_Experiencia , HttpPostedFileBase Constancia_Adjunto)
        {
            string Nombre_Archivo = "";
            string Ruta = "";
            string message = "";

            bool valido = TryUpdateModel<T_GENM_TRABAJADOR_EXPERIENCIA>(o_Experiencia);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Constancia_Adjunto!= null)
            if (!Constancia_Adjunto.ContentType.Equals("application/pdf"))
            {
                valido = false;
                ModelState.AddModelError("file_constancia", "Solo estan permitidos los archivos con extención .pdf");
            }


            if(valido)
            {
                try
                {
                    if (SaveArchivoFisico(Constancia_Adjunto, out Nombre_Archivo, out Ruta, out message))
                    {
                        o_Experiencia.FLG_ESTADO = true;
                        o_Experiencia.NOMBRE_ARCHIVO = Nombre_Archivo;
                        o_Experiencia.NOMBRE_FILE = Constancia_Adjunto==null ? "" : Constancia_Adjunto.FileName.ToString();

                        if(DataUtil.NullString(o_Experiencia.XID_TRABAJADOR_EXPERIENCIA).Length == 0)
                        {
                            o_Experiencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Experiencia.FEC_REG = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_EXPERIENCIA_LN().PRD_INSERT_EXPERIENCIA(o_Experiencia);
                        }
                        else
                        {
                            o_Experiencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Experiencia.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_EXPERIENCIA_LN().PRD_UPDATE_EXPERIENCIA(o_Experiencia);
                        }

                        if(!Convert.ToBoolean(result["flag"]))
                        {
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
                    DeleteArchivoFisico(Ruta);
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
        public bool SaveArchivoFisico(HttpPostedFileBase Constancia_Adjunto, out string Nombre_Archivo, out string Ruta, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesExperiencia"];

                if (Constancia_Adjunto == null)
                {
                    Nombre_Archivo = "";
                    Ruta = "";
                }
                else
                {
                    string Ruta_Documento = @"\\" + server + @"\" + carpeta;

                    string extension = Path.GetExtension(Constancia_Adjunto.FileName);
                    string NombreArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                    {
                        System.IO.Directory.CreateDirectory(Ruta_Documento);
                    }

                    Ruta_Documento = Ruta_Documento + @"\" + NombreArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                    {
                        Constancia_Adjunto.SaveAs(Ruta_Documento);
                    }
                    else
                    {
                        message = "Ya existe una constancia con el mismo nombre.";
                        Nombre_Archivo = "";
                        Ruta = "";
                        return false;
                    }

                    Ruta = Ruta_Documento;
                    Nombre_Archivo= NombreArchivo;
                }

                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo = "";
                Ruta = "";
            }
            return false;
        }

        [UserSystemAttribute]
        public ActionResult DownloadExperiencia(string XID_TRABAJADOR_FILE_EXP = "")
        {
            T_GENM_TR_FILE_EXPERIENCIA o_File_Experiencia = new T_GENM_TR_FILE_EXPERIENCIA();
            o_File_Experiencia.XID_TRABAJADOR_FILE_EXP = XID_TRABAJADOR_FILE_EXP;
            o_File_Experiencia = new T_GENM_TRABAJADOR_EXPERIENCIA_LN().PRD_MSELECT_FILE_EXP(o_File_Experiencia);
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesExperiencia"];

            //string extension = Path.GetExtension(Archivo.FileName).ToLower();

            string Ruta_Documento =
                  @"\\" + server
                + @"\" + Expediente;

            Ruta_Documento = Ruta_Documento + @"\" + o_File_Experiencia.NOMBRE_ARCHIVO;
            string contentType = MimeMapping.GetMimeMapping(o_File_Experiencia.NOMBRE_ARCHIVO);
            return File(Ruta_Documento, contentType);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RemoveExperiencia(string XID_TRABAJADOR_EXPERIENCIA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_TRABAJADOR_EXPERIENCIA objeXPERIENCIA = new T_GENM_TRABAJADOR_EXPERIENCIA();

                objeXPERIENCIA.XID_TRABAJADOR_EXPERIENCIA = XID_TRABAJADOR_EXPERIENCIA;
                objeXPERIENCIA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objeXPERIENCIA.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_TRABAJADOR_EXPERIENCIA_LN().PRD_REMOVE_EXPERIENCIA_TR(objeXPERIENCIA);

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
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        /*TIPO DE CONOCIMIENTO*/

        [UserSystem]
        public ActionResult Universitario(string XID_TRABAJADOR = "", string XID_TRABAJADOR_CONOCIMIENTO = "", string XID_TIPO_CONOCIMIENTO = "")
        {
            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = null;

            ViewBag.l_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_SEL_PAG_TIPO_MODALIDAD("", 1, 999);
            ViewBag.l_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_SEL_PAG_TITULO_PROFESIONAL("", 1, 999);
            ViewBag.l_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_SEL_PAG_TIPO_PARTICIPACION("", 1, 999);

            if (DataUtil.NullString(XID_TRABAJADOR_CONOCIMIENTO).Trim().Equals(string.Empty))
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
            }
            else
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_MSELECT_CONOCIMIENTO(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO);
            }

            return PartialView("_Universitario", o_Conocimiento);
        }

        private bool ValidaDatosUniversitarios(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            ModelState.Clear();

            if (DataUtil.NullString(o_Conocimiento.GRADO_INSTRUCCION).Length == 0) ModelState.AddModelError("GRADO_INSTRUCCION", "Debe seleccionar el grado de instrucción");
            if (DataUtil.NullString(o_Conocimiento.XID_TITULO_PROFESIONAL).Length == 0) ModelState.AddModelError("XID_TITULO_PROFESIONAL", "Debe seleccionar la carrera profesional");
            if (DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO).Length == 0) ModelState.AddModelError("ENTIDAD_CONOCIMIENTO", "Debe indicar el nombre de la institución");
            if (DataUtil.NullString(o_Conocimiento.FECHA_INICIO).Length == 0) ModelState.AddModelError("FECHA_INICIO", "Debe Indicar un fecha de incio valida");
            if (DataUtil.NullString(o_Conocimiento.FECHA_FIN).Length == 0) ModelState.AddModelError("FECHA_FIN", "Debe Indicar un fecha de fin valida");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SaveUniversitario(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento, HttpPostedFileBase Constancia_Adjunto)
        {
            string Nombre_Archivo = "";
            string Ruta = "";
            string message = "";

            bool valido = ValidaDatosUniversitarios(o_Conocimiento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Constancia_Adjunto != null)
                if (!Constancia_Adjunto.ContentType.Equals("application/pdf"))
                {
                    valido = false;
                    ModelState.AddModelError("file_constancia", "Solo estan permitidos los archivos con extención .pdf");
                }


            if (valido)
            {
                try
                {
                    if (SaveArchivoFisicoConocimiento(Constancia_Adjunto, out Nombre_Archivo, out Ruta, out message))
                    {
                        o_Conocimiento.FLG_ESTADO = true;
                        o_Conocimiento.NOMBRE_ARCHIVO = Nombre_Archivo;
                        o_Conocimiento.NOMBRE_FILE = Constancia_Adjunto == null ? "" : Constancia_Adjunto.FileName.ToString();

                        if (DataUtil.NullString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO).Length == 0)
                        {
                            o_Conocimiento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_REG = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_INSERT_KNOW_UNI(o_Conocimiento);
                        }
                        else
                        {
                            o_Conocimiento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_UPDATE_KNOW_UNI(o_Conocimiento);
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
                    DeleteArchivoFisicoConocimiento(Ruta);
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
        public bool DeleteArchivoFisicoConocimiento(string fileName)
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
        public bool SaveArchivoFisicoConocimiento(HttpPostedFileBase Constancia_Adjunto, out string Nombre_Archivo, out string Ruta, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConocimiento"];

                if (Constancia_Adjunto == null)
                {
                    Nombre_Archivo = "";
                    Ruta = "";
                }
                else
                {
                    string Ruta_Documento = @"\\" + server + @"\" + carpeta;

                    string extension = Path.GetExtension(Constancia_Adjunto.FileName);
                    string NombreArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                    {
                        System.IO.Directory.CreateDirectory(Ruta_Documento);
                    }

                    Ruta_Documento = Ruta_Documento + @"\" + NombreArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                    {
                        Constancia_Adjunto.SaveAs(Ruta_Documento);
                    }
                    else
                    {
                        message = "Ya existe una constancia con el mismo nombre.";
                        Nombre_Archivo = "";
                        Ruta = "";
                        return false;
                    }

                    Ruta = Ruta_Documento;
                    Nombre_Archivo = NombreArchivo;
                }

                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo = "";
                Ruta = "";
            }
            return false;
        }

        [UserSystemAttribute]
        public ActionResult DownloadKnow(string XID_TRABAJADOR_FILE_KNOW = "")
        {
            T_GENM_TR_FILE_EXPERIENCIA o_File_Experiencia = new T_GENM_TR_FILE_EXPERIENCIA();
            o_File_Experiencia.XID_TRABAJADOR_FILE_EXP = XID_TRABAJADOR_FILE_KNOW;
            o_File_Experiencia = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_MSELECT_FILE_KNOW(o_File_Experiencia);
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConocimiento"];

            //string extension = Path.GetExtension(Archivo.FileName).ToLower();

            string Ruta_Documento =
                  @"\\" + server
                + @"\" + Expediente;

            Ruta_Documento = Ruta_Documento + @"\" + o_File_Experiencia.NOMBRE_ARCHIVO;
            string contentType = MimeMapping.GetMimeMapping(o_File_Experiencia.NOMBRE_ARCHIVO);
            return File(Ruta_Documento, contentType);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RemoveConocimiento(string XID_TRABAJADOR_CONOCIMIENTO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_TRABAJADOR_CONOCIMIENTO objeConocimiento= new T_GENM_TRABAJADOR_CONOCIMIENTO();

                objeConocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                objeConocimiento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objeConocimiento.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_REMOVE_CONOCIMIENTO_TR(objeConocimiento);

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
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NoUniversitario(string XID_TRABAJADOR = "", string XID_TRABAJADOR_CONOCIMIENTO = "", string XID_TIPO_CONOCIMIENTO = "")
        {
            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = null;

            ViewBag.l_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_SEL_PAG_TIPO_MODALIDAD("", 1, 999);
            ViewBag.l_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_SEL_PAG_TITULO_PROFESIONAL("", 1, 999);
            ViewBag.l_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_SEL_PAG_TIPO_PARTICIPACION("", 1, 999);

            if (DataUtil.NullString(XID_TRABAJADOR_CONOCIMIENTO).Trim().Equals(string.Empty))
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
            }
            else
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_MSELECT_CONOCIMIENTO(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO);
            }

            return PartialView("_NoUniversitario", o_Conocimiento);
        }

        private bool ValidaDatosNoUniversitarios(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            ModelState.Clear();

            if (DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO).Length == 0) ModelState.AddModelError("ENTIDAD_CONOCIMIENTO", "Debe indicar la institución");
            if (DataUtil.NullString(o_Conocimiento.NOMBRE_CARRERA).Length == 0) ModelState.AddModelError("NOMBRE_CARRERA", "Debe indicar el nombre de la Carrera Técnica");
            if (DataUtil.NullString(o_Conocimiento.FECHA_INICIO).Length == 0) ModelState.AddModelError("FECHA_INICIO", "Debe Indicar un fecha de incio valida");
            if (DataUtil.NullString(o_Conocimiento.FECHA_FIN).Length == 0) ModelState.AddModelError("FECHA_FIN", "Debe Indicar un fecha de fin valida");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SaveNoUniversitario(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento, HttpPostedFileBase Constancia_Adjunto)
        {
            string Nombre_Archivo = "";
            string Ruta = "";
            string message = "";

            bool valido = ValidaDatosNoUniversitarios(o_Conocimiento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Constancia_Adjunto != null)
                if (!Constancia_Adjunto.ContentType.Equals("application/pdf"))
                {
                    valido = false;
                    ModelState.AddModelError("file_constancia", "Solo estan permitidos los archivos con extención .pdf");
                }


            if (valido)
            {
                try
                {
                    if (SaveArchivoFisicoConocimiento(Constancia_Adjunto, out Nombre_Archivo, out Ruta, out message))
                    {
                        o_Conocimiento.FLG_ESTADO = true;
                        o_Conocimiento.NOMBRE_ARCHIVO = Nombre_Archivo;
                        o_Conocimiento.NOMBRE_FILE = Constancia_Adjunto == null ? "" : Constancia_Adjunto.FileName.ToString();

                        if (DataUtil.NullString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO).Length == 0)
                        {
                            o_Conocimiento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_REG = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_INSERT_KNOW_NO_UNI(o_Conocimiento);
                        }
                        else
                        {
                            o_Conocimiento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_UPDATE_KNOW_NO_UNI(o_Conocimiento);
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
                    DeleteArchivoFisicoConocimiento(Ruta);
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
        public ActionResult Escolares(string XID_TRABAJADOR = "", string XID_TRABAJADOR_CONOCIMIENTO = "", string XID_TIPO_CONOCIMIENTO = "")
        {
            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = null;

            ViewBag.l_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_SEL_PAG_TIPO_MODALIDAD("", 1, 999);
            ViewBag.l_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_SEL_PAG_TITULO_PROFESIONAL("", 1, 999);
            ViewBag.l_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_SEL_PAG_TIPO_PARTICIPACION("", 1, 999);

            if (DataUtil.NullString(XID_TRABAJADOR_CONOCIMIENTO).Trim().Equals(string.Empty))
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
            }
            else
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_MSELECT_CONOCIMIENTO(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO);
            }

            return PartialView("_Escolares", o_Conocimiento);
        }

        private bool ValidaDatosEscolares(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            ModelState.Clear();

            if (DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO).Length == 0) ModelState.AddModelError("ENTIDAD_CONOCIMIENTO", "Debe indicar la institución");
            if (DataUtil.NullString(o_Conocimiento.GRADO_INSTRUCCION).Length == 0) ModelState.AddModelError("GRADO_INSTRUCCION", "Debe indicar el Grado de Instrucción");
            if (DataUtil.NullString(o_Conocimiento.FECHA_INICIO).Length == 0) ModelState.AddModelError("FECHA_INICIO", "Debe Indicar un fecha de incio valida");
            if (DataUtil.NullString(o_Conocimiento.FECHA_FIN).Length == 0) ModelState.AddModelError("FECHA_FIN", "Debe Indicar un fecha de fin valida");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SaveEscolares(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento, HttpPostedFileBase Constancia_Adjunto)
        {
            string Nombre_Archivo = "";
            string Ruta = "";
            string message = "";

            bool valido = ValidaDatosEscolares(o_Conocimiento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Constancia_Adjunto != null)
                if (!Constancia_Adjunto.ContentType.Equals("application/pdf"))
                {
                    valido = false;
                    ModelState.AddModelError("file_constancia", "Solo estan permitidos los archivos con extención .pdf");
                }


            if (valido)
            {
                try
                {
                    if (SaveArchivoFisicoConocimiento(Constancia_Adjunto, out Nombre_Archivo, out Ruta, out message))
                    {
                        o_Conocimiento.FLG_ESTADO = true;
                        o_Conocimiento.NOMBRE_ARCHIVO = Nombre_Archivo;
                        o_Conocimiento.NOMBRE_FILE = Constancia_Adjunto == null ? "" : Constancia_Adjunto.FileName.ToString();

                        if (DataUtil.NullString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO).Length == 0)
                        {
                            o_Conocimiento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_REG = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_INSERT_ESCOLARES(o_Conocimiento);
                        }
                        else
                        {
                            o_Conocimiento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_UPDATE_ESCOLARES(o_Conocimiento);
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
                    DeleteArchivoFisicoConocimiento(Ruta);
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
        public ActionResult Especializacion(string XID_TRABAJADOR = "", string XID_TRABAJADOR_CONOCIMIENTO = "", string XID_TIPO_CONOCIMIENTO = "")
        {
            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = null;

            ViewBag.l_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_SEL_PAG_TIPO_MODALIDAD("", 1, 999);
            ViewBag.l_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_SEL_PAG_TITULO_PROFESIONAL("", 1, 999);
            ViewBag.l_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_SEL_PAG_TIPO_PARTICIPACION("", 1, 999);

            if (DataUtil.NullString(XID_TRABAJADOR_CONOCIMIENTO).Trim().Equals(string.Empty))
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
            }
            else
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_MSELECT_CONOCIMIENTO(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO);
            }

            return PartialView("_Especializaciones", o_Conocimiento);
        }

        private bool ValidaDatosEspecializacion(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            ModelState.Clear();

            if (DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO).Length == 0) ModelState.AddModelError("ENTIDAD_CONOCIMIENTO", "Debe indicar la institución");
            if (DataUtil.NullString(o_Conocimiento.NOMBRE_CARRERA).Length == 0) ModelState.AddModelError("NOMBRE_CARRERA", "Debe indicar el nombre de la Especialidad");
            if (DataUtil.NullString(o_Conocimiento.FECHA_INICIO).Length == 0) ModelState.AddModelError("FECHA_INICIO", "Debe Indicar un fecha de incio valida");
            if (DataUtil.NullString(o_Conocimiento.FECHA_FIN).Length == 0) ModelState.AddModelError("FECHA_FIN", "Debe Indicar un fecha de fin valida");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SaveEspecializacion(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento, HttpPostedFileBase Constancia_Adjunto)
        {
            string Nombre_Archivo = "";
            string Ruta = "";
            string message = "";

            bool valido = ValidaDatosEspecializacion(o_Conocimiento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Constancia_Adjunto != null)
                if (!Constancia_Adjunto.ContentType.Equals("application/pdf"))
                {
                    valido = false;
                    ModelState.AddModelError("file_constancia", "Solo estan permitidos los archivos con extención .pdf");
                }


            if (valido)
            {
                try
                {
                    if (SaveArchivoFisicoConocimiento(Constancia_Adjunto, out Nombre_Archivo, out Ruta, out message))
                    {
                        o_Conocimiento.FLG_ESTADO = true;
                        o_Conocimiento.NOMBRE_ARCHIVO = Nombre_Archivo;
                        o_Conocimiento.NOMBRE_FILE = Constancia_Adjunto == null ? "" : Constancia_Adjunto.FileName.ToString();

                        if (DataUtil.NullString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO).Length == 0)
                        {
                            o_Conocimiento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_REG = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_INSERT_ESPECIALIZACION(o_Conocimiento);
                        }
                        else
                        {
                            o_Conocimiento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_UPDATE_ESPECIALIZACION(o_Conocimiento);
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
                    DeleteArchivoFisicoConocimiento(Ruta);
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
        public ActionResult Seminario(string XID_TRABAJADOR = "", string XID_TRABAJADOR_CONOCIMIENTO = "", string XID_TIPO_CONOCIMIENTO = "")
        {
            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = null;

            ViewBag.l_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_SEL_PAG_TIPO_MODALIDAD("", 1, 999);
            ViewBag.l_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_SEL_PAG_TITULO_PROFESIONAL("", 1, 999);
            ViewBag.l_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_SEL_PAG_TIPO_PARTICIPACION("", 1, 999);

            if (DataUtil.NullString(XID_TRABAJADOR_CONOCIMIENTO).Trim().Equals(string.Empty))
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
            }
            else
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_MSELECT_CONOCIMIENTO(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO);
            }

            return PartialView("_Seminario", o_Conocimiento);
        }

        private bool ValidaDatosSeminario(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            ModelState.Clear();

            if (DataUtil.NullString(o_Conocimiento.XID_TIPO_PARTICIPACION).Length == 0) ModelState.AddModelError("XID_TIPO_PARTICIPACION", "Debe indicar el tipo de participación");
            if (DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO).Length == 0) ModelState.AddModelError("ENTIDAD_CONOCIMIENTO", "Debe indicar la institución");
            if (DataUtil.NullString(o_Conocimiento.NOMBRE_CARRERA).Length == 0) ModelState.AddModelError("NOMBRE_CARRERA", "Debe indicar el nombre de la Especialidad");
            if (DataUtil.NullString(o_Conocimiento.FECHA_INICIO).Length == 0) ModelState.AddModelError("FECHA_INICIO", "Debe Indicar un fecha de incio valida");
            if (DataUtil.NullString(o_Conocimiento.FECHA_FIN).Length == 0) ModelState.AddModelError("FECHA_FIN", "Debe Indicar un fecha de fin valida");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SaveSeminario(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento, HttpPostedFileBase Constancia_Adjunto)
        {
            string Nombre_Archivo = "";
            string Ruta = "";
            string message = "";

            bool valido = ValidaDatosSeminario(o_Conocimiento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Constancia_Adjunto != null)
                if (!Constancia_Adjunto.ContentType.Equals("application/pdf"))
                {
                    valido = false;
                    ModelState.AddModelError("file_constancia", "Solo estan permitidos los archivos con extención .pdf");
                }


            if (valido)
            {
                try
                {
                    if (SaveArchivoFisicoConocimiento(Constancia_Adjunto, out Nombre_Archivo, out Ruta, out message))
                    {
                        o_Conocimiento.FLG_ESTADO = true;
                        o_Conocimiento.NOMBRE_ARCHIVO = Nombre_Archivo;
                        o_Conocimiento.NOMBRE_FILE = Constancia_Adjunto == null ? "" : Constancia_Adjunto.FileName.ToString();

                        if (DataUtil.NullString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO).Length == 0)
                        {
                            o_Conocimiento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_REG = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_INSERT_SEMINARIO(o_Conocimiento);
                        }
                        else
                        {
                            o_Conocimiento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_UPDATE_SEMINARIO(o_Conocimiento);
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
                    DeleteArchivoFisicoConocimiento(Ruta);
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
        public ActionResult Publicacion(string XID_TRABAJADOR = "", string XID_TRABAJADOR_CONOCIMIENTO = "", string XID_TIPO_CONOCIMIENTO = "")
        {
            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = null;

            ViewBag.l_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_SEL_PAG_TIPO_MODALIDAD("", 1, 999);
            ViewBag.l_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_SEL_PAG_TITULO_PROFESIONAL("", 1, 999);
            ViewBag.l_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_SEL_PAG_TIPO_PARTICIPACION("", 1, 999);

            if (DataUtil.NullString(XID_TRABAJADOR_CONOCIMIENTO).Trim().Equals(string.Empty))
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
            }
            else
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_MSELECT_CONOCIMIENTO(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO);
            }

            return PartialView("_Publicacion", o_Conocimiento);
        }

        private bool ValidaDatosPublicacion(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            ModelState.Clear();

            if (DataUtil.NullString(o_Conocimiento.NOMBRE_CARRERA).Length == 0) ModelState.AddModelError("NOMBRE_CARRERA", "Debe indicar el titulo de la publicación");
            if (DataUtil.NullString(o_Conocimiento.FECHA_INICIO).Length == 0) ModelState.AddModelError("FECHA_INICIO", "Debe Indicar un fecha de publicación válida");
            if (DataUtil.NullString(o_Conocimiento.DESC_MODALIDAD).Length == 0) ModelState.AddModelError("DESC_MODALIDAD", "Debe indicar el medio de publicacion");
            if (DataUtil.NullString(o_Conocimiento.REG_TITULO).Length == 0) ModelState.AddModelError("REG_TITULO", "Debe inbdicar la descripción del registro");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SavePublicacion(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento, HttpPostedFileBase Constancia_Adjunto)
        {
            string Nombre_Archivo = "";
            string Ruta = "";
            string message = "";

            bool valido = ValidaDatosPublicacion(o_Conocimiento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Constancia_Adjunto != null)
                if (!Constancia_Adjunto.ContentType.Equals("application/pdf"))
                {
                    valido = false;
                    ModelState.AddModelError("file_constancia", "Solo estan permitidos los archivos con extención .pdf");
                }


            if (valido)
            {
                try
                {
                    if (SaveArchivoFisicoConocimiento(Constancia_Adjunto, out Nombre_Archivo, out Ruta, out message))
                    {
                        o_Conocimiento.FLG_ESTADO = true;
                        o_Conocimiento.NOMBRE_ARCHIVO = Nombre_Archivo;
                        o_Conocimiento.NOMBRE_FILE = Constancia_Adjunto == null ? "" : Constancia_Adjunto.FileName.ToString();

                        if (DataUtil.NullString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO).Length == 0)
                        {
                            o_Conocimiento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_REG = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_INSERT_PUBLICACION(o_Conocimiento);
                        }
                        else
                        {
                            o_Conocimiento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_UPDATE_PUBLICACION(o_Conocimiento);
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
                    DeleteArchivoFisicoConocimiento(Ruta);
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
        public ActionResult Tecnologia(string XID_TRABAJADOR = "", string XID_TRABAJADOR_CONOCIMIENTO = "", string XID_TIPO_CONOCIMIENTO = "")
        {
            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = null;

            ViewBag.l_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_SEL_PAG_TIPO_MODALIDAD("", 1, 999);
            ViewBag.l_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_SEL_PAG_TITULO_PROFESIONAL("", 1, 999);
            ViewBag.l_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_SEL_PAG_TIPO_PARTICIPACION("", 1, 999);

            if (DataUtil.NullString(XID_TRABAJADOR_CONOCIMIENTO).Trim().Equals(string.Empty))
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
            }
            else
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_MSELECT_CONOCIMIENTO(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO);
            }

            return PartialView("_Tecnologia", o_Conocimiento);
        }

        private bool ValidaDatosInformatica(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            ModelState.Clear();

            if (DataUtil.NullString(o_Conocimiento.DESC_MODALIDAD).Length == 0) ModelState.AddModelError("DESC_MODALIDAD", "Debe Indicar el tipo de Conocimiento");
            if (DataUtil.NullString(o_Conocimiento.NOMBRE_CARRERA).Length == 0) ModelState.AddModelError("NOMBRE_CARRERA", "Debe Indicar el producto o herramienta");
            if (DataUtil.NullString(o_Conocimiento.GRADO_INSTRUCCION).Length == 0) ModelState.AddModelError("GRADO_INSTRUCCION", "Debe indicar el nivel de conocimiento");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SaveInformatica(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento, HttpPostedFileBase Constancia_Adjunto)
        {
            string Nombre_Archivo = "";
            string Ruta = "";
            string message = "";

            bool valido = ValidaDatosInformatica(o_Conocimiento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Constancia_Adjunto != null)
                if (!Constancia_Adjunto.ContentType.Equals("application/pdf"))
                {
                    valido = false;
                    ModelState.AddModelError("file_constancia", "Solo estan permitidos los archivos con extención .pdf");
                }


            if (valido)
            {
                try
                {
                    if (SaveArchivoFisicoConocimiento(Constancia_Adjunto, out Nombre_Archivo, out Ruta, out message))
                    {
                        o_Conocimiento.FLG_ESTADO = true;
                        o_Conocimiento.NOMBRE_ARCHIVO = Nombre_Archivo;
                        o_Conocimiento.NOMBRE_FILE = Constancia_Adjunto == null ? "" : Constancia_Adjunto.FileName.ToString();

                        if (DataUtil.NullString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO).Length == 0)
                        {
                            o_Conocimiento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_REG = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_INSERT_INFORMATICA(o_Conocimiento);
                        }
                        else
                        {
                            o_Conocimiento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_UPDATE_INFORMATICA(o_Conocimiento);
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
                    DeleteArchivoFisicoConocimiento(Ruta);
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
        public ActionResult Idioma(string XID_TRABAJADOR = "", string XID_TRABAJADOR_CONOCIMIENTO = "", string XID_TIPO_CONOCIMIENTO = "")
        {
            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = null;

            ViewBag.l_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_SEL_PAG_TIPO_MODALIDAD("", 1, 999);
            ViewBag.l_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_SEL_PAG_TITULO_PROFESIONAL("", 1, 999);
            ViewBag.l_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_SEL_PAG_TIPO_PARTICIPACION("", 1, 999);

            if (DataUtil.NullString(XID_TRABAJADOR_CONOCIMIENTO).Trim().Equals(string.Empty))
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
            }
            else
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_MSELECT_CONOCIMIENTO(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO);
            }

            return PartialView("_Idioma", o_Conocimiento);
        }

        private bool ValidaDatosIdioma(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            ModelState.Clear();

            if (DataUtil.NullString(o_Conocimiento.NOMBRE_CARRERA).Length == 0) ModelState.AddModelError("NOMBRE_CARRERA", "Debe Indicar el Idioma");
            if (DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO).Length == 0) ModelState.AddModelError("ENTIDAD_CONOCIMIENTO", "Debe Indicar el Centro de Estudios");
            if (DataUtil.NullString(o_Conocimiento.GRADO_INSTRUCCION).Length == 0) ModelState.AddModelError("GRADO_INSTRUCCION", "Debe indicar el nivel de conocimiento");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SaveIdioma(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento, HttpPostedFileBase Constancia_Adjunto)
        {
            string Nombre_Archivo = "";
            string Ruta = "";
            string message = "";

            bool valido = ValidaDatosIdioma(o_Conocimiento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Constancia_Adjunto != null)
                if (!Constancia_Adjunto.ContentType.Equals("application/pdf"))
                {
                    valido = false;
                    ModelState.AddModelError("file_constancia", "Solo estan permitidos los archivos con extención .pdf");
                }


            if (valido)
            {
                try
                {
                    if (SaveArchivoFisicoConocimiento(Constancia_Adjunto, out Nombre_Archivo, out Ruta, out message))
                    {
                        o_Conocimiento.FLG_ESTADO = true;
                        o_Conocimiento.NOMBRE_ARCHIVO = Nombre_Archivo;
                        o_Conocimiento.NOMBRE_FILE = Constancia_Adjunto == null ? "" : Constancia_Adjunto.FileName.ToString();

                        if (DataUtil.NullString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO).Length == 0)
                        {
                            o_Conocimiento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_REG = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_INSERT_IDIOMA(o_Conocimiento);
                        }
                        else
                        {
                            o_Conocimiento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_UPDATE_IDIOMA(o_Conocimiento);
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
                    DeleteArchivoFisicoConocimiento(Ruta);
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
        public ActionResult Asociacion(string XID_TRABAJADOR = "", string XID_TRABAJADOR_CONOCIMIENTO = "", string XID_TIPO_CONOCIMIENTO = "")
        {
            T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento = null;

            ViewBag.l_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_SEL_PAG_TIPO_MODALIDAD("", 1, 999);
            ViewBag.l_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL_LN().PRD_SEL_PAG_TITULO_PROFESIONAL("", 1, 999);
            ViewBag.l_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_SEL_PAG_TIPO_PARTICIPACION("", 1, 999);

            if (DataUtil.NullString(XID_TRABAJADOR_CONOCIMIENTO).Trim().Equals(string.Empty))
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
            }
            else
            {
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO();
                o_Conocimiento.XID_TRABAJADOR = XID_TRABAJADOR;
                o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO = XID_TRABAJADOR_CONOCIMIENTO;
                o_Conocimiento.XID_TIPO_CONOCIMIENTO = XID_TIPO_CONOCIMIENTO;
                o_Conocimiento = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_MSELECT_CONOCIMIENTO(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO);
            }

            return PartialView("_Asociaciones", o_Conocimiento);
        }

        private bool ValidaDatosAsociacion(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento)
        {
            ModelState.Clear();

            if (DataUtil.NullString(o_Conocimiento.ENTIDAD_CONOCIMIENTO).Length == 0) ModelState.AddModelError("ENTIDAD_CONOCIMIENTO", "Debe Indicar el nombre de la Instituciòn");
            if (DataUtil.NullString(o_Conocimiento.NOMBRE_CARRERA).Length == 0) ModelState.AddModelError("NOMBRE_CARRERA", "Debe Indicar el tipo de participacion");
            if (DataUtil.NullString(o_Conocimiento.REG_TITULO).Length == 0) ModelState.AddModelError("REG_TITULO", "Debe idicar el registro");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SaveAsociacion(T_GENM_TRABAJADOR_CONOCIMIENTO o_Conocimiento, HttpPostedFileBase Constancia_Adjunto)
        {
            string Nombre_Archivo = "";
            string Ruta = "";
            string message = "";

            bool valido = ValidaDatosAsociacion(o_Conocimiento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Constancia_Adjunto != null)
                if (!Constancia_Adjunto.ContentType.Equals("application/pdf"))
                {
                    valido = false;
                    ModelState.AddModelError("file_constancia", "Solo estan permitidos los archivos con extención .pdf");
                }


            if (valido)
            {
                try
                {
                    if (SaveArchivoFisicoConocimiento(Constancia_Adjunto, out Nombre_Archivo, out Ruta, out message))
                    {
                        o_Conocimiento.FLG_ESTADO = true;
                        o_Conocimiento.NOMBRE_ARCHIVO = Nombre_Archivo;
                        o_Conocimiento.NOMBRE_FILE = Constancia_Adjunto == null ? "" : Constancia_Adjunto.FileName.ToString();

                        if (DataUtil.NullString(o_Conocimiento.XID_TRABAJADOR_CONOCIMIENTO).Length == 0)
                        {
                            o_Conocimiento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_REG = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_INSERT_ASOCIACION(o_Conocimiento);
                        }
                        else
                        {
                            o_Conocimiento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Conocimiento.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_TRABAJADOR_CONOCIMIENTO_LN().PRD_UPDATE_ASOCIACION(o_Conocimiento);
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
                    DeleteArchivoFisicoConocimiento(Ruta);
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

        [UserSystemAttribute]
        public ActionResult DownloadEscalafon(string XID_TRABAJADOR)
        {
            T_GENM_TRABAJADOR o_T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
            o_T_GENM_TRABAJADOR.XID_TRABAJADOR = XID_TRABAJADOR;

            return PartialView("_DownloadEscalafon", o_T_GENM_TRABAJADOR);
        }

        [UserSystemAttribute]

        public ActionResult VerEscalafonRpt(string XID_TRABAJADOR)
        {
            string message = "";
            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "RRHH_DGAC/Rpt_Escalafon_CV.rdl";
                beReporte.RUTA_REPORTE = "";
                string _ID_TRABAJADOR = CShrapEncryption.DecryptString(XID_TRABAJADOR, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TRABAJADOR", Str_Value = _ID_TRABAJADOR });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");

            }
            catch (Exception ex)
            {
                message = ex.Message;
                beReporte.REPORTE = null;
            }

            if (beReporte.REPORTE == null)
            {
                return HttpNotFound();
            }
            else
            {
                return File(beReporte.REPORTE, "application/pdf");
            }

        }

    }
}
