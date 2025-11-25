using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using PDGAC_Integrado.pe.gob.ongei.wwss;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using System.Configuration;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using System.Net;
using PDGAC_Integrado.ServiceAgents;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PersonalAeronauticoController : baseController
    {
        public ActionResult IndexTecnico()
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_buscar_personal_aeronautico();

            if (VariablesWeb.oT_Genm_Personal != null)
            {
                o_GENM_PERSONAL_AERONAUTICO.APELLIDOS = VariablesWeb.oT_Genm_Personal.APELLIDOS;
                o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = VariablesWeb.oT_Genm_Personal.NOMBRE_COMPLETO;
                o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.NUMERO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.ID_TIPO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Personal.ID_PERSONA_JURIDICA;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_FUNCION = VariablesWeb.oT_Genm_Personal.ID_TIPO_FUNCION;
                o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = VariablesWeb.oT_Genm_Personal.ID_PERSONAL_AERONAUTICO;
            }

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        
        public ActionResult Index()
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_buscar_personal_aeronautico();

            if (VariablesWeb.oT_Genm_Personal != null)
            {
                o_GENM_PERSONAL_AERONAUTICO.APELLIDOS = VariablesWeb.oT_Genm_Personal.APELLIDOS;
                o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = VariablesWeb.oT_Genm_Personal.NOMBRE_COMPLETO;
                o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.NUMERO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.ID_TIPO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Personal.ID_PERSONA_JURIDICA;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_FUNCION = VariablesWeb.oT_Genm_Personal.ID_TIPO_FUNCION;
                o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = VariablesWeb.oT_Genm_Personal.ID_PERSONAL_AERONAUTICO;
            }

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        
        public ActionResult IndexResumen()
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_buscar_personal_aeronautico();

            if (VariablesWeb.oT_Genm_Personal != null)
            {
                o_GENM_PERSONAL_AERONAUTICO.APELLIDOS = VariablesWeb.oT_Genm_Personal.APELLIDOS;
                o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = VariablesWeb.oT_Genm_Personal.NOMBRE_COMPLETO;
                o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.NUMERO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.ID_TIPO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Personal.ID_PERSONA_JURIDICA;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_FUNCION = VariablesWeb.oT_Genm_Personal.ID_TIPO_FUNCION;
                o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = VariablesWeb.oT_Genm_Personal.ID_PERSONAL_AERONAUTICO;
            }

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        
        public ActionResult ListarPersonalAeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO, int page = 0, int pageSize = 10)
        {
            Session["oT_Genm_Personal"] = o_GENM_PERSONAL_AERONAUTICO;

            List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_pagina_personal_aeronautico(o_GENM_PERSONAL_AERONAUTICO, page, pageSize);

            pageSize = l_GENM_PERSONAL_AERONAUTICO.Count == 0 ? 0 : l_GENM_PERSONAL_AERONAUTICO[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_PERSONAL_AERONAUTICO }, JsonRequestBehavior.AllowGet);
        }

        
        [AjaxOnly]
        public ActionResult ListarProvincia(string XDEPARTAMENTO)
        {
            List<T_GENM_PROVINCIA> l_GENM_PROVINCIA = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XDEPARTAMENTO);

            return Json(l_GENM_PROVINCIA, JsonRequestBehavior.AllowGet);
        }

        
        [AjaxOnly]
        public ActionResult ListarDistrito(string XPROVINCIA)
        {
            List<T_GENM_DISTRITO> l_GENM_DISTRITO = new T_GENM_DISTRITO_LN().prd_select_distrito(XPROVINCIA);

            return Json(l_GENM_DISTRITO, JsonRequestBehavior.AllowGet);
        }

        
        public ActionResult NuevoPersonal() 
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_nuevo_personal_aeronautico();

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        
        public ActionResult EditarPersonal(string XID_PERSONAL_AERONAUTICO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_editar_personal_aeronautico(XID_PERSONAL_AERONAUTICO);

            // L.E => D.N.I
            if (o_GENM_PERSONAL_AERONAUTICO.ID_OLD_TIPO_DOCUMENTO == 5003)
            {
                o_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_DOCUMENTO = o_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_DOCUMENTO.Where(e => e.ID_OLD == 5003 || e.ID_OLD == 5001).ToList();
            }

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        public double CalcularIMC(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO)
        {
            return o_GENM_PERSONAL_AERONAUTICO.PESO / (o_GENM_PERSONAL_AERONAUTICO.ESTATURA * o_GENM_PERSONAL_AERONAUTICO.ESTATURA);
        }

        
        
        //public ActionResult GuadarPersonal(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO, HttpPostedFileBase Documento_Adjunto)
        public JsonResult SavePersonal(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO, HttpPostedFileBase Foto_Adjunto, HttpPostedFileBase Firma_Adjunto)
        {
            var valido = TryUpdateModel<T_GENM_PERSONAL_AERONAUTICO>(o_GENM_PERSONAL_AERONAUTICO);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
                        
            string Nombre_Archivo_Foto = "";
            string message = "";
            string Nombre_Archivo_Firma = "";
            string Ruta_Foto = "";
            string Ruta_Firma = "";
            

            if (valido)
            {
                try
                {
                    if (SaveArchivoFisico(Foto_Adjunto, Firma_Adjunto, out Nombre_Archivo_Foto, out Nombre_Archivo_Firma, out Ruta_Foto, out Ruta_Firma, out message))
                    {
                        if (o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO.ToString() == Variables.ValorFalso)
                        {
                            o_GENM_PERSONAL_AERONAUTICO.FEC_REG = Variables.FechaHoy;
                            o_GENM_PERSONAL_AERONAUTICO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_PERSONAL_AERONAUTICO.MASA_CORPORAL = CalcularIMC(o_GENM_PERSONAL_AERONAUTICO);
                            o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FOTO = Nombre_Archivo_Foto;
                            o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FIRMA = Nombre_Archivo_Firma;

                            if (o_GENM_PERSONAL_AERONAUTICO.ID_PAIS != 1)
                            {
                                o_GENM_PERSONAL_AERONAUTICO.FLG_EXTRANJERO = true;
                            }
                            result = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_insertar_personal_aeronautico(o_GENM_PERSONAL_AERONAUTICO);
                        }
                        else
                        {
                            o_GENM_PERSONAL_AERONAUTICO.FEC_ACT = Variables.FechaHoy;
                            o_GENM_PERSONAL_AERONAUTICO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_PERSONAL_AERONAUTICO.MASA_CORPORAL = CalcularIMC(o_GENM_PERSONAL_AERONAUTICO);
                            o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FOTO = Nombre_Archivo_Foto;
                            o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FIRMA = Nombre_Archivo_Firma;

                            result = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_modificar_personal_aeronautico(o_GENM_PERSONAL_AERONAUTICO);
                        }

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(Ruta_Foto);
                            DeleteArchivoFisico(Ruta_Firma);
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
                    DeleteArchivoFisico(Ruta_Foto);
                    DeleteArchivoFisico(Ruta_Firma);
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

        
        
        [AjaxOnly]
        public ActionResult ServicioReniec(string NUMERO_DOCUMENTO) 
        {
            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_detalle_persona_natural(NUMERO_DOCUMENTO);

            bool valido = true;

            if (o_GENM_PERSONA_NATURAL == null)
            {
                mResponse error;

                o_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out error);

                if (o_GENM_PERSONA_NATURAL == null)
                {
                    return Json(new
                    {
                        rpta = !valido,
                        errores = error.Mensaje,
                        url = Url.Action("Index")
                    }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new 
            { 
                rpta = valido, 
                data = o_GENM_PERSONA_NATURAL 
            }, JsonRequestBehavior.AllowGet);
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
                    usuario = "47395359",
                    password = "87654321",
                    nuDniConsulta = (NUMERO_DOCUMENTO ?? "")
                };
                var response = wsReniecConsultaDNI.ReniecConsultDni(new ReniecConsultDni() { consultaDNI = consultaDNI });

                if (response.ListaConsulta.coResultado == "0000")
                {
                    var datosPersona = response.ListaConsulta.datosPersona;

                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = datosPersona.prenombres;
                    o_Persona_Natural.APELLIDO_PATERNO = datosPersona.apPrimer;
                    o_Persona_Natural.APELLIDO_MATERNO = datosPersona.apSegundo;
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                }
                else
                {
                    error = "DNI consultado no válido";
                }
            }
            catch
            {
                error = "El servicio con la reniec no esta levantado, por favor continue rellenando lo campos manualmente";
            }

            return o_Persona_Natural;
        }
        

        
        public ActionResult CambiarNacionalidad(string XID_PERSONAL_AERONAUTICO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_editar_personal_aeronautico(XID_PERSONAL_AERONAUTICO);

            return PartialView(o_GENM_PERSONAL_AERONAUTICO);
        }

        private bool ValidarNacionalidad(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO)
        {
            ModelState.Clear();

            if (String.IsNullOrEmpty(o_GENM_PERSONAL_AERONAUTICO.NRO_DOCUMENTO))
            {
                ModelState.AddModelError("NUMERO_DOCUMENTO", "El campo Nº de Documento es obligatorio.");
            }

            return ModelState.IsValid;
        }

        
        public ActionResult GuardarNacionalidad(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO)
        {
            var valido = ValidarNacionalidad(o_GENM_PERSONAL_AERONAUTICO);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    o_GENM_PERSONAL_AERONAUTICO.FEC_REG = Variables.FechaHoy;
                    o_GENM_PERSONAL_AERONAUTICO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    
                    result = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_cambiar_nacionalidad(o_GENM_PERSONAL_AERONAUTICO);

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

        
        public ActionResult NacionalidadExtranjera(string XID_PERSONAL_AERONAUTICO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_nacionalidad_extranjera(XID_PERSONAL_AERONAUTICO);

            return PartialView(o_GENM_PERSONAL_AERONAUTICO);
        }

        
        public ActionResult ResumenPersonal(string XID_PERSONAL_AERONAUTICO, string XNUMERO_DOCUMENTO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_sel_rpt_licencia_hab(XID_PERSONAL_AERONAUTICO);
            o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            o_GENM_PERSONAL_AERONAUTICO.XNUMERO_DOCUMENTO = XNUMERO_DOCUMENTO;

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        public ActionResult ResumenPersonalTecnico(string XID_PERSONAL_AERONAUTICO, string XNUMERO_DOCUMENTO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_sel_rpt_licencia_hab(XID_PERSONAL_AERONAUTICO);
            o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            o_GENM_PERSONAL_AERONAUTICO.XNUMERO_DOCUMENTO = XNUMERO_DOCUMENTO;

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        public ActionResult ConsultaLicenciasHabilitaciones(string XID_PERSONAL_AERONAUTICO, string XNUMERO_DOCUMENTO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_sel_rpt_licencia_hab(XID_PERSONAL_AERONAUTICO);
            o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            o_GENM_PERSONAL_AERONAUTICO.XNUMERO_DOCUMENTO = XNUMERO_DOCUMENTO;

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        
        public ActionResult DatosPersonal(string XID_PERSONAL_AERONAUTICO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_editar_personal_aeronautico(XID_PERSONAL_AERONAUTICO);

            return PartialView(o_GENM_PERSONAL_AERONAUTICO);
        }

        
        public bool SaveArchivoFisico(HttpPostedFileBase Foto_Adjunto, HttpPostedFileBase Firma_Adjunto, out string Nombre_Archivo_Foto, out string Nombre_Archivo_Firma, out string Ruta_Foto, out string Ruta_Firma, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_fotos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFotosPersonalAeronautico"];
                string carpeta_firmas = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFirmasPersonalAeronautico"];

                if(Foto_Adjunto == null){
                    Nombre_Archivo_Foto = "";
                    Ruta_Foto = "";
                }
                else{
                    string Ruta_Documento_Foto =   @"\\" + server    + @"\" + carpeta_fotos;

                    string extension_Foto = Path.GetExtension(Foto_Adjunto.FileName);
                    string NombreArchivoFoto = DateTime.Now.ToString("yyyyMMddhhmmss") + extension_Foto;

                    if (!System.IO.Directory.Exists(Ruta_Documento_Foto))
                    {
                        System.IO.Directory.CreateDirectory(Ruta_Documento_Foto);
                    }

                    Ruta_Documento_Foto = Ruta_Documento_Foto + @"\" + NombreArchivoFoto;

                    if (!System.IO.File.Exists(Ruta_Documento_Foto))
                    {
                        Foto_Adjunto.SaveAs(Ruta_Documento_Foto);
                    }
                    else
                    {
                        message = "Ya existe Foto con el mismo nombre.";
                        Nombre_Archivo_Foto = "";
                        Nombre_Archivo_Firma = "";
                        Ruta_Foto = "";
                        Ruta_Firma = "";
                        return false;
                    }

                    Ruta_Foto = Ruta_Documento_Foto;
                    Nombre_Archivo_Foto = NombreArchivoFoto;
                }


                if (Firma_Adjunto == null)
                {
                    Nombre_Archivo_Firma = "";
                    Ruta_Firma = "";
                }
                else
                {
                    string Ruta_Documento_Firma =
                      @"\\" + server
                    + @"\" + carpeta_firmas;

                    string extension_Firma = Path.GetExtension(Firma_Adjunto.FileName);
                    string NombreArchivoFirma = DateTime.Now.ToString("yyyyMMddhhmmss") + extension_Firma;

                    if (!System.IO.Directory.Exists(Ruta_Documento_Firma))
                    {
                        System.IO.Directory.CreateDirectory(Ruta_Documento_Firma);
                    }

                    Ruta_Documento_Firma = Ruta_Documento_Firma + @"\" + NombreArchivoFirma;
                    
                    if (!System.IO.File.Exists(Ruta_Documento_Firma))
                    {
                        Firma_Adjunto.SaveAs(Ruta_Documento_Firma);
                    }
                    else
                    {
                        message = "Ya existe un documento con el mismo nombre.";
                        Nombre_Archivo_Foto = "";
                        Nombre_Archivo_Firma = "";
                        Ruta_Foto = "";
                        Ruta_Firma = "";
                        return false;
                    }
                    
                    Nombre_Archivo_Firma = NombreArchivoFirma;
                    Ruta_Firma = Ruta_Documento_Firma;

                }       
                
                message = "Correcto";     
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo_Foto = "";
                Nombre_Archivo_Firma = "";
                Ruta_Foto = "";
                Ruta_Firma = "";
            }
            return false;
        }

        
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

        
        public ActionResult ConstanciaLicencia(string ID_LICENCIA) 
        {
            int Id_Licencia = Convert.ToInt32(CShrapEncryption.DecryptString(ID_LICENCIA, VariablesWeb.AuthKey));

            var T_Genm_Licencia = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_constancia_licencia(Id_Licencia);

            return PartialView(T_Genm_Licencia);
        }

        
        public ActionResult rptConstanciaLicencia(T_GENM_LICENCIA o_Genm_Licencia, string IN_CUR_HABILITACION_LIC, string IN_CUR_EVALUACION_HAB, int ID_FORMATO_REP, bool IN_TABULAR_HV = false) 
        {
            BEReporte beReporte = new BEReporte();

            if (ID_FORMATO_REP == 1)
            {
                if (IN_TABULAR_HV)
                {
                    beReporte.NOMBRE_REPORTE = "Licencias/rptLicenciaCertificadoTabla.rdl";
                }
                else
                {
                    beReporte.NOMBRE_REPORTE = "Licencias/rptLicenciaCertificado.rdl";
                }
            }
            else
            {
                if (o_Genm_Licencia.FLG_PER_TIERRA)
                {
                    beReporte.NOMBRE_REPORTE = "Licencias/rptLicenciaCertificadoPerTierra.rdl";
                }
                else
                {
                    beReporte.NOMBRE_REPORTE = "Licencias/rptLicenciaCertificadoHorasVuelo.rdl";
                }
            }
            

            List<BEParameter> lParameter = new List<BEParameter>();

            var IN_IDIOMA = o_Genm_Licencia.INGLES ? "2" : "1";
            var IN_INTERESADO = o_Genm_Licencia.EL_INTERESADO ? "1" : "0";

            if (String.IsNullOrEmpty(IN_CUR_EVALUACION_HAB)) IN_CUR_EVALUACION_HAB = ",";

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_LICENCIA", Str_Value = o_Genm_Licencia.ID_LICENCIA.ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = o_Genm_Licencia.ID_PERSONA_JURIDICA.ToString() });
            if (ID_FORMATO_REP == 1)
            {
                lParameter.Add(new BEParameter() { str_Nombre = "IN_IDIOMA", Str_Value = IN_IDIOMA });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_CLASE", Str_Value = o_Genm_Licencia.ID_TIPO_CLASE.ToString() });
            }
            lParameter.Add(new BEParameter() { str_Nombre = "IN_INTERESADO", Str_Value = IN_INTERESADO });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_CUR_HABILITACION_LIC", Str_Value = IN_CUR_HABILITACION_LIC });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_CUR_EVALUACION_HAB", Str_Value = IN_CUR_EVALUACION_HAB });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        
        public ActionResult ReportePersonalAeronautico()
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_sel_rpt_personal();

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=ReportePersonalAeronautico.xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Reporte</x:Name>");
            Response.Write("<x:WorksheetOptions>");
            Response.Write("<x:Print>");
            Response.Write("<x:ValidPrinterInfo/>");
            Response.Write("</x:Print>");
            Response.Write("</x:WorksheetOptions>");
            Response.Write("</x:ExcelWorksheet>");
            Response.Write("</x:ExcelWorksheets>");
            Response.Write("</x:ExcelWorkbook>");
            Response.Write("</xml>");
            Response.Write("<![endif]--> ");

            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();

            strTable.Append("<table border='1'>");

            strTableHeader.Append("<thead>");

            strTableHeader.Append("<tr>");

            strTableHeader.Append("<th>CODIGO</th>");
            strTableHeader.Append("<th>PERSONAL AERONAUTICO</th>");
            strTableHeader.Append("<th>Nº LEG</th>");
            strTableHeader.Append("<th>Nº LICENCIA</th>");
            strTableHeader.Append("<th>LICENCIA</th>");

            strTableHeader.Append("</tr>");

            strTableHeader.Append("</thead>");

            strTable.Append(strTableHeader.ToString());

            strTableBody.Append("<tbody>");

            foreach (var PersonlAeronautico in o_GENM_PERSONAL_AERONAUTICO.l_PERSONAL_AERONAUTICO)
            {
                var Licencias = o_GENM_PERSONAL_AERONAUTICO.l_GENM_LICENCIA.Where(x => x.ID_PERSONAL_AERONAUTICO == PersonlAeronautico.ID_PERSONAL_AERONAUTICO);

                bool siguientePersonal = true;

                foreach (var Licencia in Licencias)
                {
                    strTableBody.Append("<tr>");

                    if (siguientePersonal)
                    {
                        strTableBody.Append("<td rowspan='" + Licencias.Count() + "'>");
                        strTableBody.Append(PersonlAeronautico.ID_PERSONAL_AERONAUTICO);
                        strTableBody.Append("</td>");

                        strTableBody.Append("<td rowspan='" + Licencias.Count() + "'>");
                        strTableBody.Append(PersonlAeronautico.NOMBRE_COMPLETO);
                        strTableBody.Append("</td>");
                    }

                    siguientePersonal = false;

                    strTableBody.Append("<td>");
                    strTableBody.Append(Licencia.NRO_LEGAJO);
                    strTableBody.Append("</td>");

                    strTableBody.Append("<td>");
                    strTableBody.Append(Licencia.NRO_LICENCIA);
                    strTableBody.Append("</td>");

                    strTableBody.Append("<td>");
                    strTableBody.Append(Licencia.TIPO_LICENCIA);
                    strTableBody.Append("</td>");

                    strTableBody.Append("</tr>");
                }
            }

            strTableBody.Append("</tbody>");

            strTableFoot.Append("</table>");

            strTable.Append(strTableBody.ToString());
            strTable.Append(strTableFoot.ToString());

            ViewBag.file = strTable.ToString();

            return View();
        }
    }
}
