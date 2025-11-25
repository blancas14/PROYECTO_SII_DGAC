using Entidades;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using System;
using System.Configuration;
using System.Net;
using UtilFactoria;
using UtilFactoria.Log;

namespace PDGAC_Integrado.ServiceAgents
{
    public class ReniecSvcAgent
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(ReniecSvcAgent));

        public T_GENM_PERSONA_NATURAL ConsultarPorNumeroDeDocumento(string numeroDocumento, out mResponse response)
        {
            response = new mResponse();

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {
                string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
                string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

                WSReniecConsultaDNIHttpService wsReniecConsultaDNI = new WSReniecConsultaDNIHttpService();

                wsReniecConsultaDNI.Timeout = 20000;
                wsReniecConsultaDNI.Proxy = new WebProxy(proxy, Convert.ToInt32(nproxy));
                wsReniecConsultaDNI.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

                string usuarioReniec = ConfigurationManager.AppSettings["UsuarioReniec"].ToString();
                string passwordReniec = ConfigurationManager.AppSettings["PasswordReniec"].ToString();

                var consultaDNI = new objConsultaDNI()
                {
                    usuario = usuarioReniec,
                    password = passwordReniec,
                    nuDniConsulta = (numeroDocumento ?? "")
                };

                var objReniecConsultaDNI = wsReniecConsultaDNI.ReniecConsultDni(new ReniecConsultDni() { consultaDNI = consultaDNI });

                if (objReniecConsultaDNI != null)
                {
                    if (objReniecConsultaDNI.ListaConsulta.coResultado == "0000")
                    {
                        var datosPersona = objReniecConsultaDNI.ListaConsulta.datosPersona;

                        o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                        o_Persona_Natural.NOMBRE = datosPersona.prenombres;
                        o_Persona_Natural.APELLIDO_PATERNO = datosPersona.apPrimer;
                        o_Persona_Natural.APELLIDO_MATERNO = datosPersona.apSegundo;
                        o_Persona_Natural.NUMERO_DOCUMENTO = numeroDocumento;
                        o_Persona_Natural.UBIGEO = datosPersona.ubigeo;
                        o_Persona_Natural.DIRECCION = datosPersona.direccion;
                        o_Persona_Natural.ESTADO_CIVIL = datosPersona.estadoCivil;
                        o_Persona_Natural.RESTRICCION = datosPersona.restriccion;
                        o_Persona_Natural.FOTO_RENIEC = datosPersona.foto;
                        o_Persona_Natural.FOTO = "data:image/png;base64," + Convert.ToBase64String(datosPersona.foto).ToString();

                        response.CodError = "OK";
                        response.Mensaje = "Consulta de RENIEC exitosa";
                    }
                    else if (objReniecConsultaDNI.ListaConsulta.coResultado == "1002")
                    {
                        response.CodError = "1002";
                        response.Mensaje = "La contraseña para consultar el servicio del DNI está caducada. Por favor ingrese los datos manualmente.";

                        _logger.Error(response.Mensaje);
                    }
                    else
                    {
                        response.CodError = "1003";
                        response.Mensaje = "Error al consultar el DNI. " + objReniecConsultaDNI.ListaConsulta.deResultado;

                        _logger.Error(response.Mensaje);
                    }
                }
                else
                {
                    response.CodError = "1003";
                    response.Mensaje = "No existen datos asociados a su consulta ó el servicio con RENIEC no esta operativo en estos momentos, vuelva a intentarlo más tarde.";

                    _logger.Error(response.Mensaje);
                }
            }
            catch (Exception ex)
            {
                response.CodError = "1001";
                response.Mensaje = "El servicio con RENIEC no esta operativo." + ex.Message.ToString();

                _logger.Error(response.Mensaje, ex);
            }

            return o_Persona_Natural;
        }
    }

    public class mResponse
    {
        public string CodError { get; set; }
        public string Mensaje { get; set; }
    }
}