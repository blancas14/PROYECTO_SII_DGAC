using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.sunat.wwss;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using PDGAC_Integrado.pe.gob.wssunarp.wwss;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.ServiceAgents;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ConsultaPideController : Controller
    {
        //
        // GET: /ConsultaPide/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            string error = "";
            int ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            List<T_GEND_ACCESO_WWSS_SERVICE> L_GEND_ACCESO_WWSS_SERVICE = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(ID_USUARIO);
            ViewBag.FLG_BUSQUEDA = L_GEND_ACCESO_WWSS_SERVICE.Count() > 0 ? true : false;

            List<T_GEND_ACCESO_WWSS_SERVICE> l_Acceso = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
            if (l_Acceso.Where(p => p.ID_WWSS_SERVICE == (int)EnumServiciosPIDE.SUNARP).Count() > 0)
            {
                ViewBag.ListaZonaRegistral = wwss_GetOficinas_SUNARP(out error);
                ViewBag.Error = error;
            }
            

            return View(L_GEND_ACCESO_WWSS_SERVICE);
        }

        //RENIEC
        #region CONSULTA RENIEC
        //CONSULTA RENIEC
        [UserSystemAttribute]
        public ActionResult ListarInformacionReniec(string NUMERO_DOCUMENTO)
        {
            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();

            List<T_GEND_ACCESO_WWSS_SERVICE> l_Acceso = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
            
            bool valido = true;
            mResponse error;
            string errores = "";

            try
            {
                if (l_Acceso.Where(p => p.ID_WWSS_SERVICE == (int)EnumServiciosPIDE.RENIEC).Count()>0)
                {

                    //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                    obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                    obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.RENIEC;
                    obj_Consulta.STR_DATO = NUMERO_DOCUMENTO;

                    o_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out error);

                    if (o_GENM_PERSONA_NATURAL == null)
                    {
                        valido = !valido;
                        errores = error.Mensaje;
                    }

                    //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                    obj_Consulta.STR_ERROR = errores;
                    obj_Consulta.FEC_REG = Variables.FechaHoy;
                    obj_Consulta.FLG_EXITO = valido;

                    result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_SERVICE(obj_Consulta);

                    if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                    {
                        valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                        errores = errores + ". " + result["message"].ToString();
                    }

                }
                else
                {
                    valido = !valido;
                    errores = "No tiene habilitado realizar consultas a este servicio";
                }
            }
            catch (Exception ex)
            {
                valido = !valido;
                errores = ex.Message.ToString();
            }

            ViewBag.valido = valido;
            ViewBag.errores = errores;

            return PartialView("_ListarInformacionReniec", o_GENM_PERSONA_NATURAL);
        }


        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural(string NUMERO_DOCUMENTO, out string error)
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

                if(response!=null)
                {
                    if (response.ListaConsulta.coResultado == "0000")
                    {
                        var datosPersona = response.ListaConsulta.datosPersona;

                        o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                        o_Persona_Natural.NOMBRE = datosPersona.prenombres;
                        o_Persona_Natural.APELLIDO_PATERNO = datosPersona.apPrimer;
                        o_Persona_Natural.APELLIDO_MATERNO = datosPersona.apSegundo;
                        o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                        o_Persona_Natural.UBIGEO = datosPersona.ubigeo;
                        o_Persona_Natural.DIRECCION = datosPersona.direccion;
                        o_Persona_Natural.ESTADO_CIVIL = datosPersona.estadoCivil;
                        o_Persona_Natural.RESTRICCION = datosPersona.restriccion;
                        o_Persona_Natural.FOTO = "data:image/png;base64," + Convert.ToBase64String(datosPersona.foto).ToString();
                    }
                    else
                    {
                        error = "Error al consultar el DNI. " + response.ListaConsulta.deResultado;
                    }
                }
                else
                {
                    error = "No existen datos asociados a su consulta ó el servicio con RENIEC no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }
                
            }
            catch (Exception ex)
            {
                error = "El servicio con RENIEC no esta operativo." + ex.Message.ToString();
            }

            return o_Persona_Natural;
        }

        #endregion

        //CARNET DE EXTRANGERIA
        #region SERVICIO CONSULTA CE
        //CONSULTA MIGRACIONES
        [UserSystemAttribute]
        public ActionResult ListarInformacionCE(string NUMERO_DOCUMENTO_CE)
        {
            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();

            List<T_GEND_ACCESO_WWSS_SERVICE> l_Acceso = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

            bool valido = true;
            string error = "";
            string errores = "";

            try
            {

                if (l_Acceso.Where(p => p.ID_WWSS_SERVICE == (int)EnumServiciosPIDE.MIGRACIONES).Count() > 0)
                {
                    //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                    obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                    obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.MIGRACIONES;
                    obj_Consulta.STR_DATO = NUMERO_DOCUMENTO_CE;


                    o_GENM_PERSONA_NATURAL = wwss_detalle_persona_natural_ce(NUMERO_DOCUMENTO_CE, out error);
                    if (o_GENM_PERSONA_NATURAL == null)
                    {
                        valido = !valido;
                        errores = error;
                    }

                    //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                    obj_Consulta.STR_ERROR = errores;
                    obj_Consulta.FEC_REG = Variables.FechaHoy;
                    obj_Consulta.FLG_EXITO = valido;

                    result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_SERVICE(obj_Consulta);

                    if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                    {
                        valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                        errores = errores + ". " + result["message"].ToString();
                    }
                    
                }
                else
                {
                    valido = !valido;
                    errores = "No tiene habilitado realizar consultas a este servicio";
                }

            }
            catch (Exception ex)
            {
                valido = !valido;
                errores = ex.Message.ToString();
            }

            ViewBag.valido = valido;
            ViewBag.errores = errores;

            return PartialView("_ListarInformacionCE", o_GENM_PERSONA_NATURAL);
        }

        
        //SERVICIO CONSULTA CE
        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural_ce(string NUMERO_DOCUMENTO_CE, out string error)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            ServiciosOngeiMTC wsServiceOngei = new ServiciosOngeiMTC();
            wsServiceOngei.Timeout = 20000;
            wsServiceOngei.Proxy = _webP;
            wsServiceOngei.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {
                CarnetExtranjeria o_CarnetExt = new CarnetExtranjeria();
                o_CarnetExt = wsServiceOngei.MigraciogetCarnetExt(NUMERO_DOCUMENTO_CE, "CE");


                var response = o_CarnetExt.numRespuesta;

                if (response!=null)
                {
                    if (response == "0000")
                    {
                        var datosPersona = o_CarnetExt;

                        o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                        o_Persona_Natural.NOMBRE = datosPersona.nombres;
                        o_Persona_Natural.APELLIDO_PATERNO = datosPersona.primerApellido;
                        o_Persona_Natural.APELLIDO_MATERNO = datosPersona.segundoApellido;
                        o_Persona_Natural.XPERSONANATURAL = datosPersona.calidadMigratoria;
                        o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO_CE;
                    }
                    else
                    {
                        error = "Carnet Ext. consultado no válido";
                    }
                }
                else
                {
                    error = "No existen datos asociados a su consulta ó el servicio con migraciones no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }
                
            }
            catch (Exception ex)
            {
                error = "El servicio con migraciones no esta operativo."+ex.Message.ToString();
            }


            return o_Persona_Natural;
        }

        #endregion

        //SUNARP
        #region CONSULTA SUNARP - RS
        [UserSystemAttribute]
        public ActionResult ListarInformacionSUNARP_RS(string SUNARP_RAZON_SOCIAL)
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();


            List<T_GEND_ACCESO_WWSS_SERVICE> l_Acceso = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

            bool valido = true;
            string error = "";
            string errores = "";

            try
            {

                if (l_Acceso.Where(p => p.ID_WWSS_SERVICE == (int)EnumServiciosPIDE.SUNARP).Count() > 0)
                {

                    //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                    obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                    obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.SUNARP;
                    obj_Consulta.STR_DATO = SUNARP_RAZON_SOCIAL;

                    l_GENM_PERSONA_JURIDICA = wwss_detalle_SUNARP_PJ_RS(SUNARP_RAZON_SOCIAL, out error);

                    if (l_GENM_PERSONA_JURIDICA == null)
                    {
                        valido = !valido;
                        errores = error;
                    }

                    //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                    obj_Consulta.STR_ERROR = errores;
                    obj_Consulta.FEC_REG = Variables.FechaHoy;
                    obj_Consulta.FLG_EXITO = valido;

                    result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_SERVICE(obj_Consulta);

                    if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                    {
                        valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                        errores = errores + ". " + result["message"].ToString();
                    }

                }
                else
                {
                    valido = !valido;
                    errores = "No tiene habilitado realizar consultas a este servicio";
                }


            }
            catch (Exception ex)
            {
                valido = !valido;
                errores = ex.Message.ToString();
            }

            ViewBag.valido = valido;
            ViewBag.errores = errores;

            return PartialView("_ListaInformacionSUNARP", l_GENM_PERSONA_JURIDICA);
        }

        //CONSULATA SUNARP - RAZON SOCIAL
        private List<T_GENM_PERSONA_JURIDICA> wwss_detalle_SUNARP_PJ_RS(string SUNARP_RAZON_SOCIAL, out string error)
        {
            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = null;

            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSPideSunarpHttpService wsServiceSunarp = new WSPideSunarpHttpService();
            wsServiceSunarp.Timeout = 20000;
            wsServiceSunarp.Proxy = _webP;
            wsServiceSunarp.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            try
            {
                var consultaPJ = new buscarPJRazonSocial()
                {
                    razonSocial = SUNARP_RAZON_SOCIAL
                };

                var response = wsServiceSunarp.buscarPJRazonSocial(consultaPJ);

                if(response!=null)
                {
                    l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (var item in response.listaPersonaJuridica)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Natural = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Natural.RAZON_SOCIAL = item.denominacion.Trim();
                        o_Persona_Natural.XTIPO = item.tipo.Trim();
                        o_Persona_Natural.OFICINA = item.oficina.Trim();
                        o_Persona_Natural.ZONA = item.zona;
                        o_Persona_Natural.DESC_DISTRITO = item.partida;
                        l_GENM_PERSONA_JURIDICA.Add(o_Persona_Natural);
                    }
                }
                else
                {
                    error = "No existen datos asociados a su consulta ó el servicio con SUNARP no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }

            }
            catch (Exception ex)
            {
                error = "El servicio con SUNARP no esta operativo."+ex.Message.ToString();
            }

            return l_GENM_PERSONA_JURIDICA;
        }


        #endregion

        #region CONSULTA SUNARP - TITULARIDAD
        [UserSystemAttribute]
        public ActionResult ListarInformacionSUNARP_TITU(string cbxTipoParticipante, string TXT_APELLIDO_PATERNO, string TXT_APELLIDO_MATERNO, string TXT_NOMBRE, string TXT_RAZOM_SOCIAL)
        {
            BETitularidadSunarp o_GENM_PERSONA_JURIDICA = new BETitularidadSunarp();
            List<BETitularidadSunarp> l_GENM_PERSONA_JURIDICA = new List<BETitularidadSunarp>();


            List<T_GEND_ACCESO_WWSS_SERVICE> l_Acceso = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

            bool valido = true;
            string error = "";
            string errores = "";
            string _TIPO_PERSONA = cbxTipoParticipante.Trim().ToUpper();
            
            try
            {

                if (l_Acceso.Where(p => p.ID_WWSS_SERVICE == (int)EnumServiciosPIDE.SUNARP).Count() > 0)
                {

                    //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                    obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                    obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.SUNARP;

                    if (_TIPO_PERSONA.Equals("J"))
                        obj_Consulta.STR_DATO = _TIPO_PERSONA + " - " + TXT_RAZOM_SOCIAL.Trim().ToUpper();
                    else
                        obj_Consulta.STR_DATO = _TIPO_PERSONA + " - " + TXT_APELLIDO_PATERNO.Trim().ToUpper() + " " + TXT_APELLIDO_MATERNO.Trim().ToUpper() + " " + TXT_NOMBRE.Trim().ToUpper();

                    l_GENM_PERSONA_JURIDICA = wwss_detalle_SUNARP_PJ_TITULARIDAD(cbxTipoParticipante, TXT_APELLIDO_PATERNO, TXT_APELLIDO_MATERNO, TXT_NOMBRE, TXT_RAZOM_SOCIAL, out error);

                    if (l_GENM_PERSONA_JURIDICA == null)
                    {
                        valido = !valido;
                        errores = error;
                    }

                    //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                    obj_Consulta.STR_ERROR = errores;
                    obj_Consulta.FEC_REG = Variables.FechaHoy;
                    obj_Consulta.FLG_EXITO = valido;

                    result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_SERVICE(obj_Consulta);

                    if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                    {
                        valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                        errores = errores + ". " + result["message"].ToString();
                    }

                }
                else
                {
                    valido = !valido;
                    errores = "No tiene habilitado realizar consultas a este servicio";
                }


            }
            catch (Exception ex)
            {
                valido = !valido;
                errores = ex.Message.ToString();
            }
            

            ViewBag.valido = valido;
            ViewBag.errores = errores;

            return PartialView("_ListaInformacionSUNARPTitularidad", l_GENM_PERSONA_JURIDICA);
        }

        //CONSULATA SUNARP - RAZON SOCIAL
        private List<BETitularidadSunarp> wwss_detalle_SUNARP_PJ_TITULARIDAD(string cbxTipoParticipante, string TXT_APELLIDO_PATERNO, string TXT_APELLIDO_MATERNO, string TXT_NOMBRE, string TXT_RAZOM_SOCIAL, out string error)
        {
            List<BETitularidadSunarp> l_GENM_PERSONA_JURIDICA = null;

            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSPideSunarpHttpService wsServiceSunarp = new WSPideSunarpHttpService();
            wsServiceSunarp.Timeout = 20000;
            wsServiceSunarp.Proxy = _webP;
            wsServiceSunarp.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            try
            {

                buscarTitularidad o_buscarTitularidad = new buscarTitularidad();
                objbuscarTitularidad obj = new objbuscarTitularidad();

                obj.tipoParticipante = cbxTipoParticipante.Trim().ToUpper();
                obj.apellidoPaterno = DataUtil.NullString(TXT_APELLIDO_PATERNO).Trim().ToUpper();
                obj.apellidoMaterno = DataUtil.NullString(TXT_APELLIDO_MATERNO).Trim().ToUpper();
                obj.nombres = DataUtil.NullString(TXT_NOMBRE).Trim().ToUpper();
                obj.razonSocial = DataUtil.NullString(TXT_RAZOM_SOCIAL).Trim().ToUpper();

                o_buscarTitularidad.buscarTitularidad1 = obj;

                var response = wsServiceSunarp.buscarTitularidad(o_buscarTitularidad);

                if (response!=null)
                {
                    l_GENM_PERSONA_JURIDICA = new List<BETitularidadSunarp>();

                    foreach (var item in response.listaTitularidad)
                    {
                        BETitularidadSunarp o_Persona_Natural = new BETitularidadSunarp();
                        o_Persona_Natural.registro = item.registro.Trim();
                        o_Persona_Natural.libro = item.libro.Trim();
                        o_Persona_Natural.apPaterno = item.apPaterno.Trim();
                        o_Persona_Natural.apMaterno = item.apMaterno;
                        o_Persona_Natural.nombre = item.nombre;
                        o_Persona_Natural.razonSocial = item.razonSocial;
                        o_Persona_Natural.tipoDocumento = item.tipoDocumento;
                        o_Persona_Natural.numeroDocumento = item.numeroDocumento;
                        o_Persona_Natural.numeroPartida = item.numeroPartida;
                        o_Persona_Natural.numeroPlaca = item.numeroPlaca;
                        o_Persona_Natural.estado = item.estado;
                        o_Persona_Natural.zona = item.zona;
                        o_Persona_Natural.oficina = item.oficina;
                        o_Persona_Natural.mensaje = item.mensaje;
                        o_Persona_Natural.direccion = item.direccion;
                        l_GENM_PERSONA_JURIDICA.Add(o_Persona_Natural);
                    }
                }
                else
                {
                    error = "No existen datos asociados a su consulta ó el servicio con SUNARP no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }

                

            }
            catch(Exception ex)
            {
                error = "El servicio con SUNARP no esta operativo. "+ex.Message.ToString();
            }

            return l_GENM_PERSONA_JURIDICA;
        }


        #endregion

        #region CONSULTA SUNARP - NAVE / AERONAVE

        [UserSystemAttribute]
        public ActionResult ListarInformacionSUNARP_NAVE(string TXT_NAVE)
        {
            BENaveAeronaveSunarp o_GENM_PERSONA_JURIDICA = new BENaveAeronaveSunarp();
            List<BENaveAeronaveSunarp> l_GENM_PERSONA_JURIDICA = new List<BENaveAeronaveSunarp>();


            List<T_GEND_ACCESO_WWSS_SERVICE> l_Acceso = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

            bool valido = true;
            string error = "";
            string errores = "";

            try
            {

                if (l_Acceso.Where(p => p.ID_WWSS_SERVICE == (int)EnumServiciosPIDE.SUNARP).Count() > 0)
                {

                    //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                    obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                    obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.SUNARP;
                    obj_Consulta.STR_DATO = TXT_NAVE.Trim().ToUpper();

                    l_GENM_PERSONA_JURIDICA = wwss_detalle_SUNARP_NAVE(TXT_NAVE, out error);

                    if (l_GENM_PERSONA_JURIDICA == null)
                    {
                        valido = !valido;
                        errores = error;
                    }

                    //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                    obj_Consulta.STR_ERROR = errores;
                    obj_Consulta.FEC_REG = Variables.FechaHoy;
                    obj_Consulta.FLG_EXITO = valido;

                    result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_SERVICE(obj_Consulta);

                    if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                    {
                        valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                        errores = errores + ". " + result["message"].ToString();
                    }

                }
                else
                {
                    valido = !valido;
                    errores = "No tiene habilitado realizar consultas a este servicio";
                }


            }
            catch (Exception ex)
            {
                valido = !valido;
                errores = ex.Message.ToString();
            }


            ViewBag.valido = valido;
            ViewBag.errores = errores;

            return PartialView("_ListaInformacionSUNARPNave", l_GENM_PERSONA_JURIDICA);
        }

        //CONSULATA SUNARP - RAZON SOCIAL
        private List<BENaveAeronaveSunarp> wwss_detalle_SUNARP_NAVE(string TXT_NAVE, out string error)
        {
            List<BENaveAeronaveSunarp> l_GENM_PERSONA_JURIDICA = null;

            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSPideSunarpHttpService wsServiceSunarp = new WSPideSunarpHttpService();
            wsServiceSunarp.Timeout = 20000;
            wsServiceSunarp.Proxy = _webP;
            wsServiceSunarp.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            try
            {
                buscarNaveAeronave o_buscarNaveAeronave = new buscarNaveAeronave();
                o_buscarNaveAeronave.numeroMatricula=TXT_NAVE.Trim().ToUpper();

                var response = wsServiceSunarp.buscarNaveAeronave(o_buscarNaveAeronave);

                if (response!=null)
                {
                    l_GENM_PERSONA_JURIDICA = new List<BENaveAeronaveSunarp>();

                    foreach (var item in response.listaNaveAereonave)
                    {
                        BENaveAeronaveSunarp o_Persona_Natural = new BENaveAeronaveSunarp();
                        o_Persona_Natural.matricula = item.matricula.Trim();
                        o_Persona_Natural.oficina = item.oficina.Trim();
                        o_Persona_Natural.numeroPartida = item.numeroPartida.Trim();
                        o_Persona_Natural.registro = item.registro.Trim();
                        o_Persona_Natural.libro = item.libro.Trim();
                        o_Persona_Natural.numeroSerie = item.numeroSerie.Trim();
                        o_Persona_Natural.modelo = item.modelo.Trim();

                        l_GENM_PERSONA_JURIDICA.Add(o_Persona_Natural);
                    }
                }
                else
                {
                    error = "No existen datos asociados a su consulta ó el servicio con SUNARP no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }

               

            }
            catch (Exception ex)
            {
                error = "El servicio con SUNARP no esta operativo. " + ex.Message.ToString();
            }

            return l_GENM_PERSONA_JURIDICA;
        }

        #endregion

        #region CONSULTA VIGENCIA DE PODER - SUNARP

        //consulta de Oficinas
        private List<BEZonaRegistralSUNARP> wwss_GetOficinas_SUNARP(out string error)
        {
            List<BEZonaRegistralSUNARP> l_BEZonaRegistralSUNARP = null;

            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSPideSunarpHttpService wsServiceSunarp = new WSPideSunarpHttpService();
            wsServiceSunarp.Timeout = 20000;
            wsServiceSunarp.Proxy = _webP;
            wsServiceSunarp.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            try
            {

                getOficinas o_Oficina = new getOficinas();

                var response = wsServiceSunarp.getOficinas(o_Oficina);

                if (response!=null)
                {
                    l_BEZonaRegistralSUNARP = new List<BEZonaRegistralSUNARP>();

                    foreach (var item in response.listaOficina)
                    {
                        BEZonaRegistralSUNARP o_BEZonaRegistralSUNARP = new BEZonaRegistralSUNARP();
                        o_BEZonaRegistralSUNARP.COD_ZONA = item.codZona.Trim();
                        o_BEZonaRegistralSUNARP.COD_OFICINA = item.codOficina.Trim();
                        o_BEZonaRegistralSUNARP.DESCRIPCION = item.descripcion.Trim();

                        l_BEZonaRegistralSUNARP.Add(o_BEZonaRegistralSUNARP);
                    }
                }
                else
                {
                    error = "El servicio con SUNARP no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }
            }
            catch (Exception ex)
            {
                error = "El servicio con SUNARP no esta operativo. " + ex.Message.ToString();
            }

            return l_BEZonaRegistralSUNARP;
        }

        //Consulta de Vigencia de Poder
        [UserSystemAttribute]
        public ActionResult ListarInformacionSUNARP_VIGENCIA(string cbxZonaRegistral, string TXT_NRO_PARTIDA, string cbxAreaRegistral)
        {

            BEListaAsientos.PoderAsiento ObjAsiento = new BEListaAsientos.PoderAsiento();

            List<T_GEND_ACCESO_WWSS_SERVICE> l_Acceso = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

            bool valido = true;
            string error = "";
            string errores = "";

            try
            {

                if (l_Acceso.Where(p => p.ID_WWSS_SERVICE == (int)EnumServiciosPIDE.SUNARP).Count() > 0)
                {

                    //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                    obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                    obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.SUNARP;
                    obj_Consulta.STR_DATO = cbxZonaRegistral.Trim() + "-" + TXT_NRO_PARTIDA.Trim() + "-" + cbxAreaRegistral.Trim();

                    ObjAsiento = wwss_detalle_SUNARP_ListaAsiento(cbxZonaRegistral, TXT_NRO_PARTIDA, cbxAreaRegistral, out error);

                    if (ObjAsiento == null)
                    {
                        valido = !valido;
                        errores = error;
                    }

                    //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                    obj_Consulta.STR_ERROR = errores;
                    obj_Consulta.FEC_REG = Variables.FechaHoy;
                    obj_Consulta.FLG_EXITO = valido;

                    result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_SERVICE(obj_Consulta);

                    if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                    {
                        valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                        errores = errores + ". " + result["message"].ToString();
                    }

                }
                else
                {
                    valido = !valido;
                    errores = "No tiene habilitado realizar consultas a este servicio";
                }


            }
            catch (Exception ex)
            {
                valido = !valido;
                errores = ex.Message.ToString();
            }


            ViewBag.valido = valido;
            ViewBag.errores = errores;

            return PartialView("_ListaInformacionSUNARPVigencia", ObjAsiento);
        }

        //LISTAR LOS ASIENTOS
        private BEListaAsientos.PoderAsiento wwss_detalle_SUNARP_ListaAsiento(string cbxZonaRegistral, string TXT_NRO_PARTIDA, string cbxAreaRegistral, out string error)
        {
            BEListaAsientos.PoderAsiento ObjAsiento = null;

            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSPideSunarpHttpService wsServiceSunarp = new WSPideSunarpHttpService();
            wsServiceSunarp.Timeout = 20000;
            wsServiceSunarp.Proxy = _webP;
            wsServiceSunarp.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            try
            {

                ListarAsientos o_listarAsiento = new ListarAsientos();
                objAsiento obj = new objAsiento();
                obj.zona = cbxZonaRegistral.Split('|')[0];
                obj.oficina = cbxZonaRegistral.Split('|')[1];
                obj.partida = TXT_NRO_PARTIDA.Trim();
                obj.registro = cbxAreaRegistral.Trim();
                o_listarAsiento.Asiento = obj;

                var response = wsServiceSunarp.ListarAsientos(o_listarAsiento);

                if (response != null && response.Asientos.transaccion!=0)
                {

                    //Asiento
                    BEListaAsientos.Asiento o_Asiento = null;
                    List<BEListaAsientos.Asiento> l_Asiento = null;

                    //Ficha
                    BEListaAsientos.Ficha o_Ficha = null;
                    List<BEListaAsientos.Ficha> l_Ficha = null;

                    //Folio
                    BEListaAsientos.Folio o_Folio = null;
                    List<BEListaAsientos.Folio> l_Folio = null;

                    ObjAsiento = new BEListaAsientos.PoderAsiento();
                    ObjAsiento.transaccion = response.Asientos.transaccion;
                    ObjAsiento.nroTotalPag = response.Asientos.nroTotalPag;

                    if(response.Asientos.listAsientos!=null)
                    {
                        l_Asiento = new List<BEListaAsientos.Asiento>();
                        foreach (var item_Asiento in response.Asientos.listAsientos)
                        {
                            //Numero de Paginas
                            BEListaAsientos.numeroPaginas o_NroPaginas = null;
                            List<BEListaAsientos.numeroPaginas> l_NroPaginas = null;

                            o_Asiento = new BEListaAsientos.Asiento();
                            o_Asiento.IdImg = item_Asiento.idImgAsiento;
                            o_Asiento.numPag = item_Asiento.numPag;
                            o_Asiento.tipo = item_Asiento.tipo;

                            if (item_Asiento.listPag!= null)
                            {
                                l_NroPaginas = new List<BEListaAsientos.numeroPaginas>();
                                foreach (var item_ListPagina in item_Asiento.listPag)
                                {
                                    o_NroPaginas = new BEListaAsientos.numeroPaginas();
                                    o_NroPaginas.nroPagRef = item_ListPagina.nroPagRef;
                                    o_NroPaginas.pagina = item_ListPagina.pagina;
                                    l_NroPaginas.Add(o_NroPaginas);
                                }
                            }
                            o_Asiento.l_NumeroPaginas = l_NroPaginas;
                            l_Asiento.Add(o_Asiento);
                        }
                    }
                    if (response.Asientos.listFichas != null)
                    {
                        l_Ficha = new List<BEListaAsientos.Ficha>();
                        foreach (var item_Ficha in response.Asientos.listFichas)
                        {
                            //Numero de Paginas
                            BEListaAsientos.numeroPaginas o_NroPaginas = null;
                            List<BEListaAsientos.numeroPaginas> l_NroPaginas = null;

                            o_Ficha = new BEListaAsientos.Ficha();
                            o_Ficha.IdImg = item_Ficha.idImgFicha;
                            o_Ficha.numPag = item_Ficha.numPag;
                            o_Ficha.tipo = item_Ficha.tipo;

                            if (item_Ficha.listPag!=null)
                            {
                                l_NroPaginas = new List<BEListaAsientos.numeroPaginas>();
                                foreach (var item_ListPagina in item_Ficha.listPag)
                                {
                                    o_NroPaginas = new BEListaAsientos.numeroPaginas();
                                    o_NroPaginas.nroPagRef = item_ListPagina.nroPagRef;
                                    o_NroPaginas.pagina = item_ListPagina.pagina;
                                    l_NroPaginas.Add(o_NroPaginas);
                                }
                            }
                            o_Ficha.l_NumeroPaginas = l_NroPaginas;
                            l_Ficha.Add(o_Ficha);

                        }

                    } 
                    if (response.Asientos.listFolios != null)
                    {
                        l_Folio = new List<BEListaAsientos.Folio>();
                        foreach (var item_Folio in response.Asientos.listFolios)
                        {
                            o_Folio = new BEListaAsientos.Folio();
                            o_Folio.IdImg = item_Folio.idImgFolio;
                            o_Folio.numPag = item_Folio.nroPagRef;
                            o_Folio.tipo = item_Folio.tipo;
                            o_Folio.pagina = item_Folio.pagina;
                            l_Folio.Add(o_Folio);
                        }
                    }

                    ObjAsiento.l_Asiento = l_Asiento;
                    ObjAsiento.l_Ficha = l_Ficha;
                    ObjAsiento.l_Folio = l_Folio;

                }
                else
                {
                    error = "No Existe Datos Asociados a su consulta ó el servicio de SUNARP no se encuentra operativo en estos momentos. Vuelva a intentarlo más tarde por favor.";
                }

            }
            catch (Exception ex)
            {
                error = "El servicio con SUNARP no esta operativo. " + ex.Message.ToString();
            }

            return ObjAsiento;
        }

        //VER ASIENTO
        private StringBuilder wwss_detalle_SUNARP_VerAsiento(long Transaccion, long IdImg, string Tipo, string nroTotalPag, string nroPagRef, string pagina, out string error)
        {
            StringBuilder str_Asiento = null;

            error = "";

            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSPideSunarpHttpService wsServiceSunarp = new WSPideSunarpHttpService();
            wsServiceSunarp.Timeout = 40000;
            wsServiceSunarp.Proxy = _webP;
            wsServiceSunarp.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            try
            {

                verAsiento o_verAsiento = new verAsiento();
                objBuscarAsiento o_Busqueda = new objBuscarAsiento();
                o_Busqueda.transaccion = Transaccion;
                o_Busqueda.idImg = IdImg;
                o_Busqueda.tipo = Tipo;
                o_Busqueda.nroTotalPag = nroTotalPag;
                o_Busqueda.nroPagRef = nroPagRef;
                o_Busqueda.pagina = pagina;

                o_verAsiento.buscarAsiento = o_Busqueda;

                var response = wsServiceSunarp.verAsiento(o_verAsiento);

                if(response!=null)
                {
                    str_Asiento = new StringBuilder(Convert.ToBase64String(response.img).ToString());
                }
                else
                {
                    error = "Error al obtener la imagen del asiento.";
                }
            }
            catch (Exception ex)
            {
                error = "El servicio con SUNARP, para ver el asiento, no esta operativo. " + ex.Message.ToString();
            }

            return str_Asiento;
        }

        [UserSystemAttribute]
        public ActionResult VerAsiento(string dataAsiento = "")
        {
            BEListaAsientos.PoderAsiento o_Asiento = null;
            string error = "";
            bool valido = true;

            try
            {
                o_Asiento = new BEListaAsientos.PoderAsiento();

                long Transaccion = (long)Convert.ToInt64(dataAsiento.Split('|')[0]);
                long IdImg = (long)Convert.ToInt64(dataAsiento.Split('|')[1]);
                string Tipo = dataAsiento.Split('|')[2].ToString();
                string nroTotalPag = dataAsiento.Split('|')[3].ToString();
                string nroPagRef = dataAsiento.Split('|')[4].ToString();
                string pagina = dataAsiento.Split('|')[5].ToString();


                //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                Dictionary<string, object> result = new Dictionary<string, object>();

                T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.SUNARP;
                obj_Consulta.STR_DATO = "VER ASIENTO :"+dataAsiento;

                o_Asiento.ImagenAsiento = wwss_detalle_SUNARP_VerAsiento(Transaccion, IdImg, Tipo, nroTotalPag, nroPagRef, pagina, out error);

                if(o_Asiento.ImagenAsiento!=null)
                {
                    valido = true;
                }
                else
                {
                    valido = !valido;
                    ViewBag.MesageResult = error;
                }

                //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                obj_Consulta.STR_ERROR = error;
                obj_Consulta.FEC_REG = Variables.FechaHoy;
                obj_Consulta.FLG_EXITO = valido;

                result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_SERVICE(obj_Consulta);

                if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                {
                    valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                    ViewBag.MesageResult = error + ". " + result["message"].ToString();
                }

            }
            catch (Exception ex)
            {
                valido = !valido;
                ViewBag.MesageResult = ex.ToString();
            }

            ViewBag.FlgResult = valido;

            return PartialView("_VerAsiento", o_Asiento);
        }

        #endregion


        //SUNAT
        #region CONSULTA SUNAT - RS
        [UserSystemAttribute]
        public ActionResult ListarInformacionSUNAT_RS(string SUNAT_RAZON_SOCIAL)
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();


            List<T_GEND_ACCESO_WWSS_SERVICE> l_Acceso = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

            bool valido = true;
            string error = "";
            string errores = "";

            try
            {

                if (l_Acceso.Where(p => p.ID_WWSS_SERVICE == (int)EnumServiciosPIDE.SUNAT).Count() > 0)
                {

                    //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                    obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                    obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.SUNAT;
                    obj_Consulta.STR_DATO = SUNAT_RAZON_SOCIAL;

                    l_GENM_PERSONA_JURIDICA = wwss_detalle_SUNAT_PJ_RS(SUNAT_RAZON_SOCIAL, out error);

                    if (l_GENM_PERSONA_JURIDICA == null)
                    {
                        valido = !valido;
                        errores = error;
                    }

                    //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                    obj_Consulta.STR_ERROR = errores;
                    obj_Consulta.FEC_REG = Variables.FechaHoy;
                    obj_Consulta.FLG_EXITO = valido;

                    result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_SERVICE(obj_Consulta);

                    if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                    {
                        valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                        errores = errores + ". " + result["message"].ToString();
                    }

                }
                else
                {
                    valido = !valido;
                    errores = "No tiene habilitado realizar consultas a este servicio";
                }


            }
            catch (Exception ex)
            {
                valido = !valido;
                errores = ex.Message.ToString();
            }

            ViewBag.valido = valido;
            ViewBag.errores = errores;

            return PartialView("_ListaInformacionSunatRs", l_GENM_PERSONA_JURIDICA);
        }

        //CONSULATA SUNAT - RAZON SOCIAL
        private List<T_GENM_PERSONA_JURIDICA> wwss_detalle_SUNAT_PJ_RS(string SUNAT_RAZON_SOCIAL, out string error)
        {
            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = null;

            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            DatosRucWSFacadeRemoteService wsServiceSUNAT = new DatosRucWSFacadeRemoteService();
            wsServiceSUNAT.Timeout = 20000;
            wsServiceSUNAT.Proxy = _webP;
            wsServiceSUNAT.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            try
            {
                BeanDdp[] l_Razonsocial = wsServiceSUNAT.buscaRazonSocial(SUNAT_RAZON_SOCIAL);

                l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                if (l_Razonsocial!=null)
                {
                    foreach (var item in l_Razonsocial)
                    {
                        T_GENM_PERSONA_JURIDICA o_Persona_Natural = new T_GENM_PERSONA_JURIDICA();
                        o_Persona_Natural.RAZON_SOCIAL = item.ddp_nombre.Trim();
                        o_Persona_Natural.RUC = item.ddp_numruc.Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_Persona_Natural);
                    }
                }
                else
                {
                    error = "No existen datos asociados a su consulta ó el servicio con SUNAT no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }
            }
            catch (Exception ex)
            {
                error = "El servicio con SUNAT no esta operativo."+ex.Message.ToString();
            }

            return l_GENM_PERSONA_JURIDICA;
        }


        #endregion


        #region CONSULTA SUNAT - RUC
        [UserSystemAttribute]
        public ActionResult ListarInformacionDatosRUC(string TXT_NUMERO_RUC)
        {
            BESunatDatosP o_GENM_PERSONA_JURIDICA = null;

            List<T_GEND_ACCESO_WWSS_SERVICE> l_Acceso = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

            bool valido = true;
            string error = "";
            string errores = "";

            try
            {

                if (l_Acceso.Where(p => p.ID_WWSS_SERVICE == (int)EnumServiciosPIDE.SUNAT).Count() > 0)
                {

                    //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                    obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                    obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.SUNAT;
                    obj_Consulta.STR_DATO = TXT_NUMERO_RUC;

                    o_GENM_PERSONA_JURIDICA = wwss_detalle_RUC_SUNAT(TXT_NUMERO_RUC, out error);

                    if (o_GENM_PERSONA_JURIDICA == null)
                    {
                        valido = !valido;
                        errores = error;
                    }

                    //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                    obj_Consulta.STR_ERROR = errores;
                    obj_Consulta.FEC_REG = Variables.FechaHoy;
                    obj_Consulta.FLG_EXITO = valido;

                    result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_SERVICE(obj_Consulta);

                    if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                    {
                        valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                        errores = errores + ". " + result["message"].ToString();
                    }

                }
                else
                {
                    valido = !valido;
                    errores = "No tiene habilitado realizar consultas a este servicio";
                }


            }
            catch (Exception ex)
            {
                valido = !valido;
                errores = ex.Message.ToString();
            }

            ViewBag.valido = valido;
            ViewBag.errores = errores;

            return PartialView("_ListaInformacionSunatRUC", o_GENM_PERSONA_JURIDICA);
        }

        //CONSULATA SUNAT - RAZON SOCIAL
        private BESunatDatosP wwss_detalle_RUC_SUNAT(string TXT_NUMERO_RUC, out string error)
        {
            BESunatDatosP o_GENM_PERSONA_JURIDICA = null;

            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            DatosRucWSFacadeRemoteService wsServiceSUNAT = new DatosRucWSFacadeRemoteService();
            wsServiceSUNAT.Timeout = 20000;
            wsServiceSUNAT.Proxy = _webP;
            wsServiceSUNAT.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            try
            {
                //Datos Principales
                BeanDdp beanDdp = new BeanDdp();
                beanDdp = wsServiceSUNAT.getDatosPrincipales(TXT_NUMERO_RUC);

                //Datos Secundarios
                BeanDds beanDdSec = new BeanDds();
                beanDdSec = wsServiceSUNAT.getDatosSecundarios(TXT_NUMERO_RUC);

                //Domicilio Legal
                string beanDireccionLegal;
                beanDireccionLegal = wsServiceSUNAT.getDomicilioLegal(TXT_NUMERO_RUC);

                //Datos Adicionales
                BeanT362[] BeanT362Adicionales;
                BeanT362Adicionales = wsServiceSUNAT.getDatosT362(TXT_NUMERO_RUC);

                //Representantes Legales
                BeanRso[] beanRepLegales;
                beanRepLegales = wsServiceSUNAT.getRepLegales(TXT_NUMERO_RUC);

                //Establecimientos y anexos
                BeanSpr[] beanEstablecimientos;
                beanEstablecimientos = wsServiceSUNAT.getEstablecimientosAnexos(TXT_NUMERO_RUC);

                

                if (beanDdp != null)
                {
                    //EXISTE DATOS PARA EL RUC INGRESADO
                    o_GENM_PERSONA_JURIDICA = new BESunatDatosP();

                    /***********************/

                    //DATOS PRONCIPALES
                    o_GENM_PERSONA_JURIDICA.TipoIdentidad = DataUtil.NullString(beanDdp.desc_identi).Trim();
                    o_GENM_PERSONA_JURIDICA.Dependencia = DataUtil.NullString(beanDdp.desc_numreg).Trim();
                    o_GENM_PERSONA_JURIDICA.TipoEmpresa = DataUtil.NullString(beanDdp.desc_tpoemp).Trim();
                    o_GENM_PERSONA_JURIDICA.ClaseIndustrial = DataUtil.NullString(beanDdp.desc_ciiu).Trim();
                    o_GENM_PERSONA_JURIDICA.NombreEmpresa = DataUtil.NullString(beanDdp.ddp_nombre).Trim();
                    o_GENM_PERSONA_JURIDICA.ruc = DataUtil.NullString(beanDdp.ddp_numruc).Trim();

                    o_GENM_PERSONA_JURIDICA.FechaAlta = DataUtil.NullString(beanDdp.ddp_fecalt).Trim();
                    o_GENM_PERSONA_JURIDICA.FechaActualizacion = DataUtil.NullString(beanDdp.ddp_fecact).Trim();
                    o_GENM_PERSONA_JURIDICA.FechaBaja = DataUtil.NullString(beanDdp.ddp_fecbaj).Trim();
                    o_GENM_PERSONA_JURIDICA.EstadoActivo = beanDdp.esActivo;
                    o_GENM_PERSONA_JURIDICA.EstadoHabido = beanDdp.esHabido;
                    o_GENM_PERSONA_JURIDICA.Ubigeo = DataUtil.NullString(beanDdp.desc_dep).Trim() + "-" + DataUtil.NullString(beanDdp.desc_prov).Trim() + "-" + DataUtil.NullString(beanDdp.desc_dist).Trim();
                    o_GENM_PERSONA_JURIDICA.TipoVia = DataUtil.NullString(beanDdp.desc_tipvia).Trim();
                    o_GENM_PERSONA_JURIDICA.CodigoVia = DataUtil.NullString(beanDdp.ddp_nomvia).Trim();
                    o_GENM_PERSONA_JURIDICA.Referencia = DataUtil.NullString(beanDdp.ddp_refer1).Trim();

                    //DATOS SECUNDARIOS
                    o_GENM_PERSONA_JURIDICA.FechaInicio = DataUtil.NullString(beanDdSec.declara).Trim();
                    o_GENM_PERSONA_JURIDICA.CarnetPatronal = DataUtil.NullString(beanDdSec.dds_patron).Trim();
                    o_GENM_PERSONA_JURIDICA.Telefonos = DataUtil.NullString(beanDdSec.dds_telef1).Trim() + " / " + DataUtil.NullString(beanDdSec.dds_telef2).Trim() + " / " + DataUtil.NullString(beanDdSec.dds_telef3).Trim();
                    o_GENM_PERSONA_JURIDICA.ComercioExterior = DataUtil.NullString(beanDdSec.desc_comext).Trim();
                    o_GENM_PERSONA_JURIDICA.TipoContabilidad = DataUtil.NullString(beanDdSec.desc_contab).Trim();
                    o_GENM_PERSONA_JURIDICA.TipoFactura = DataUtil.NullString(beanDdSec.desc_factur).Trim();
                    o_GENM_PERSONA_JURIDICA.MotivoBaja = DataUtil.NullString(beanDdSec.desc_motbaj).Trim();
                    o_GENM_PERSONA_JURIDICA.OrigenEntidad = DataUtil.NullString(beanDdSec.desc_orient).Trim();

                    //DOMICILIO LEGAL
                    o_GENM_PERSONA_JURIDICA.DomicilioLegal = DataUtil.NullString(beanDireccionLegal).Trim();


                         List<BERepresentantesRS> l_RepresentantesSunat = null;   
                         List<BEAnexosRS> l_AnexosSunat = null;
                         List<BEAdicionalesRS> l_dicionalesRS = null;

                         //DATOS ADICIONALES
                         if (BeanT362Adicionales != null)
                         {
                             l_dicionalesRS = new List<BEAdicionalesRS>();
                             BEAdicionalesRS o_BEAdicionalesRS = null;
                             for (int f = 0; f < BeanT362Adicionales.Count(); ++f)
                             {
                                 if (BeanT362Adicionales[f] != null)
                                 {
                                     o_BEAdicionalesRS = new BEAdicionalesRS();
                                     o_BEAdicionalesRS.RRPP = DataUtil.NullString(BeanT362Adicionales[f].desc_numreg).Trim();
                                     o_BEAdicionalesRS.Fec_Actualizacion = DataUtil.NullString(BeanT362Adicionales[f].t362_fecact).Trim();
                                     o_BEAdicionalesRS.Fec_Baja = DataUtil.NullString(BeanT362Adicionales[f].t362_fecbaj).Trim();
                                     o_BEAdicionalesRS.Nombre = DataUtil.NullString(BeanT362Adicionales[f].t362_nombre).Trim();
                                     o_BEAdicionalesRS.NumeroRegistro = DataUtil.NullString(BeanT362Adicionales[f].t362_numreg).Trim();
                                     l_dicionalesRS.Add(o_BEAdicionalesRS);
                                 }
                             }

                             o_GENM_PERSONA_JURIDICA.l_dicionalesRS = l_dicionalesRS;
                         }


                        //PARA LOS REPRESENTANTES LEGALES
                        if(beanRepLegales!=null)
                        {
                            l_RepresentantesSunat = new List<BERepresentantesRS>();
                            BERepresentantesRS o_BERepresentantesRS = null;
                            for (int f = 0; f < beanRepLegales.Count(); ++f)
                            {
                                if (beanRepLegales[f] != null)
                                {
                                    o_BERepresentantesRS = new BERepresentantesRS();
                                    o_BERepresentantesRS.ApellidosNombres = DataUtil.NullString(beanRepLegales[f].rso_nombre).Trim();
                                    o_BERepresentantesRS.NroDocumento = DataUtil.NullString(beanRepLegales[f].rso_nrodoc).Trim();
                                    o_BERepresentantesRS.TipDocumento = DataUtil.NullString(beanRepLegales[f].desc_docide).Trim();
                                    o_BERepresentantesRS.FechaOcupaCargo = DataUtil.NullString(beanRepLegales[f].rso_vdesde).Trim();
                                    o_BERepresentantesRS.FechaActualizacion = DataUtil.NullString(beanRepLegales[f].rso_fecact).Trim();
                                    o_BERepresentantesRS.Cargo = DataUtil.NullString(beanRepLegales[f].rso_cargoo).Trim();
                                    l_RepresentantesSunat.Add(o_BERepresentantesRS);
                                }
                            }

                            o_GENM_PERSONA_JURIDICA.l_RepresentantesSunat = l_RepresentantesSunat;
                        }
                        
                        //PARA LOS ESTABLECIMIENTOS Y ANEXOS
                        if (beanEstablecimientos != null)
                        {
                            l_AnexosSunat = new List<BEAnexosRS>();
                            BEAnexosRS o_AnexosSunat = null;
                            for (int f = 0; f < beanEstablecimientos.Count(); ++f)
                            {
                                if (beanEstablecimientos[f] != null)
                                {
                                    o_AnexosSunat = new BEAnexosRS();
                                    o_AnexosSunat.departamento = DataUtil.NullString(beanEstablecimientos[f].desc_dep).Trim();
                                    o_AnexosSunat.distrito = DataUtil.NullString(beanEstablecimientos[f].desc_dist).Trim();
                                    o_AnexosSunat.provincia = DataUtil.NullString(beanEstablecimientos[f].desc_prov).Trim();
                                    o_AnexosSunat.TipoEstablecimiento = DataUtil.NullString(beanEstablecimientos[f].desc_tipest).Trim();
                                    o_AnexosSunat.TipoVia = DataUtil.NullString(beanEstablecimientos[f].desc_tipvia).Trim();
                                    o_AnexosSunat.TipoZona = DataUtil.NullString(beanEstablecimientos[f].desc_tipzon).Trim();
                                    o_AnexosSunat.Direccion = DataUtil.NullString(beanEstablecimientos[f].direccion).Trim();
                                    o_AnexosSunat.FechaActualizacion = DataUtil.NullString(beanEstablecimientos[f].spr_fecact).Trim();
                                    o_AnexosSunat.IntDepLote = DataUtil.NullString(beanEstablecimientos[f].spr_inter1).Trim();
                                    o_AnexosSunat.LicMunicipal = DataUtil.NullString(beanEstablecimientos[f].spr_licenc).Trim();
                                    l_AnexosSunat.Add(o_AnexosSunat);
                                }
                            }

                            o_GENM_PERSONA_JURIDICA.l_AnexosSunat = l_AnexosSunat;
                        }

                   

                        
                        

                }
                else
                {
                    error = "No existen datos asociados a su consulta ó el servicio con SUNAT no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }
            }
            catch (Exception ex)
            {
                error = "El servicio con SUNAT no esta operativo."+ex.Message.ToString();
            }

            return o_GENM_PERSONA_JURIDICA;
        }


        #endregion

        //INPE - ANTECEDENTES PENALES

        #region CONSULTA INPE - ANTECEDENTES PENALES
        [UserSystemAttribute]
        public ActionResult ListarInformacionINPE(string INPE_APELLIDO_PATERNO, string INPE_APELLIDO_MATERNO, string INPE_NOMBRE)
        {

            BEEvent _DetalleAntecedentes = null;            

            List<T_GEND_ACCESO_WWSS_SERVICE> l_Acceso = new T_GEND_ACCESO_WWSS_SERVICE_LN().PRD_MSELECT_ACCESOS(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

            bool valido = true;
            string error = "";
            string errores = "";

            try
            {

                if (l_Acceso.Where(p => p.ID_WWSS_SERVICE == (int)EnumServiciosPIDE.INPE).Count() > 0)
                {

                    //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                    obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                    obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.INPE;
                    obj_Consulta.STR_DATO = INPE_APELLIDO_PATERNO.ToUpper() + " " + INPE_APELLIDO_MATERNO.ToUpper() + " " + INPE_NOMBRE.ToUpper();

                    _DetalleAntecedentes = wwss_detalle_INPE(INPE_APELLIDO_PATERNO, INPE_APELLIDO_MATERNO, INPE_NOMBRE, out error);

                    if (_DetalleAntecedentes == null)
                    {
                        valido = !valido;
                        errores = error;
                    }

                    //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                    obj_Consulta.STR_ERROR = errores;
                    obj_Consulta.FEC_REG = Variables.FechaHoy;
                    obj_Consulta.FLG_EXITO = valido;

                    result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_SERVICE(obj_Consulta);

                    if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                    {
                        valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                        errores = errores + ". " + result["message"].ToString();
                    }

                }
                else
                {
                    valido = !valido;
                    errores = "No tiene habilitado realizar consultas a este servicio";
                }


            }
            catch (Exception ex)
            {
                valido = !valido;
                errores = ex.Message.ToString();
            }

            ViewBag.valido = valido;
            ViewBag.errores = errores;

            return PartialView("_ListaInformacionINPE", _DetalleAntecedentes);
        }

        //CONSULATA SUNARP - RAZON SOCIAL
        private BEEvent wwss_detalle_INPE(string INPE_APELLIDO_PATERNO, string INPE_APELLIDO_MATERNO, string INPE_NOMBRE, out string error)
        {
            BEEvent _DetalleAntecedentes = null;

            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            ServiciosOngeiMTC wsServiceOngeiMTC= new ServiciosOngeiMTC();
            wsServiceOngeiMTC.Timeout = 20000;
            wsServiceOngeiMTC.Proxy = _webP;
            wsServiceOngeiMTC.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            try
            {
                
                var response =  wsServiceOngeiMTC.InpegetAntecedenteJudicial(INPE_APELLIDO_PATERNO.ToUpper(), INPE_APELLIDO_MATERNO.ToUpper(), INPE_NOMBRE.ToUpper());
                if (response!=null)
                {
                    _DetalleAntecedentes = new BEEvent();
                    _DetalleAntecedentes.description = response;
                }
                else
                {
                    error = "No existen datos asociados a su consulta ó el servicio con el INPE no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }
                
            }
            catch (Exception ex)
            {
                error = "El servicio con el INPE no esta operativo."+ex.Message.ToString();
            }

            return _DetalleAntecedentes;
        }


        #endregion
    }
}
