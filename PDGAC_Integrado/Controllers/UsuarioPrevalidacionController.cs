using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.ServiceAgents;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class UsuarioPrevalidacionController : baseController
    {
        [UserSystemAttribute]
        public ActionResult IndexPrevalidacion(string Index)
        {
            T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
            o_Persona.o_GENM_USUARIO = new T_GENM_USUARIO();
                        
            if (!DataUtil.NullString(Index).Equals(string.Empty))
            {
                string Id_Usuario = DataUtil.ObjectToStringTryParse(Index.Split('^')[0].ToString());
                int Id_PJ = DataUtil.ObjectToIntTryParse(Index.Split('^')[1].ToString());
                o_Persona = new T_GENM_PERSONA_NATURAL_LN().prd_get_user_prevalidacion(Id_Usuario, Id_PJ);
            }
     
            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
            List<int> l_Id_TipoDoc = new List<int>();
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.DNI);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.CE);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.PASAPORTE);

            o_Persona.l_T_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento().Where(p => l_Id_TipoDoc.Any(cord => cord == p.ID_TIPO_DOCUMENTO)).ToList();
            o_Persona.l_T_MAE_TIPO_GENERO = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            o_Persona.l_T_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
            o_Persona.L_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_prevalidacion();                       
            o_Persona.o_GENM_USUARIO.l_T_GENM_CARGO = new T_GENM_CARGO_LN().prd_select_cargo();
            o_Persona.XPERSONANATURAL = Index;
            return View(o_Persona);
        }

        [UserSystem]
        public ActionResult BandejaUserPrevalidacion()
        {
            var o_Usuario = new T_GENM_USUARIO();
            o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_prevalidacion();
            o_Usuario.ID_PERFIL = (int)EnumPerfilPermisoPv.OperadorPrevalidacionPv;
            return View(o_Usuario);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetUsuariosPrevalidacion(string LOGIN = "", string XPERSONAJURIDICA = "")
        {
            int Id_Perfil = (int)EnumPerfilPermisoPv.OperadorPrevalidacionPv;
            var Usuarios = new T_GENM_USUARIO_LN().prd_pagina_user_prevalidacion(LOGIN, XPERSONAJURIDICA, Id_Perfil);
            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveUsuarioPrevalidacion(T_GENM_PERSONA_NATURAL objPersona, T_GENM_USUARIO objUsuario)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (DataUtil.IsValidEmail(objPersona.CORREO.Trim()))
            {
                
                try
                {
                    T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
                    o_Persona.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objPersona.XID_TIPO_DOCUMENTO.Trim(), VariablesWeb.AuthKey));
                    o_Persona.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objPersona.NUMERO_DOCUMENTO).ToUpper();
                    o_Persona.NOMBRE = DataUtil.ObjectToStringTryParse(objPersona.NOMBRE).ToUpper();
                    o_Persona.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(objPersona.APELLIDO_PATERNO).ToUpper();
                    o_Persona.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(objPersona.APELLIDO_MATERNO).ToUpper();
                    o_Persona.ID_PAIS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objPersona.XPAIS.Trim(), VariablesWeb.AuthKey));
                    o_Persona.ID_NACIONALIDAD = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objPersona.XID_NACIONALIDAD.Trim(), VariablesWeb.AuthKey));
                    o_Persona.FECHA_NACIMIENTO = objPersona.FECHA_NACIMIENTO;
                    o_Persona.ID_TIPO_GENERO = DataUtil.ObjectToIntTryParse(objPersona.ID_TIPO_GENERO);
                    o_Persona.ID_TIPO_ESTADO_CIVIL = DataUtil.ObjectToIntTryParse(objPersona.ID_TIPO_ESTADO_CIVIL);
                    o_Persona.DIRECCION = DataUtil.ObjectToStringTryParse(objPersona.DIRECCION).ToUpper();
                    o_Persona.NUM_CELULAR = DataUtil.ObjectToStringTryParse(objPersona.NUM_CELULAR);
                    o_Persona.CORREO = DataUtil.ObjectToStringTryParse(objPersona.CORREO);
                    o_Persona.FLG_ESTADO = true;
                    o_Persona.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Persona.FEC_REG = Variables.FechaHoy;
                    o_Persona.o_GENM_USUARIO = new T_GENM_USUARIO();
                    o_Persona.o_GENM_USUARIO.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(objUsuario.ID_PERSONA_JURIDICA);
                    o_Persona.o_GENM_USUARIO.ID_CARGO = DataUtil.ObjectToIntTryParse(objUsuario.ID_CARGO);

                    if (DataUtil.NullString(objPersona.XPERSONANATURAL).Equals(string.Empty))
                    {
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_inserta_usuario_prevalidacion(o_Persona);
                    }
                    else
                    {
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(objPersona.ID_PERSONA_NATURAL);
                        o_Persona.o_GENM_USUARIO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(objUsuario.ID_CONTACTO);                  
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_update_usuario_prevalidacion(o_Persona);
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
            else
            {
                lista.Add("*", "El correo ingresado no es valido");
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        public ActionResult NewUsuario(string Index)
        {
            string Id_Usuario = DataUtil.ObjectToStringTryParse(Index.Split('^')[0].ToString());           
            T_GENM_USUARIO o_Usuario = new T_GENM_USUARIO();

            if (!DataUtil.NullString(Id_Usuario).Equals(string.Empty))
            {
                int var_usuario = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Usuario, VariablesWeb.AuthKey));
                o_Usuario = new T_GENM_USUARIO_LN().prd_get_usuario_login_prevalidacion(var_usuario);
            }
      
            o_Usuario.XUSUARIO = Id_Usuario;
            o_Usuario.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(Index.Split('^')[1].ToString());
            o_Usuario.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(Index.Split('^')[2].ToString());
            ViewBag.ListaIdioma = new T_MAE_PV_IDIOMA_PREVALIDACION_LN().Prd_Select_Idioma_Prevalidacion_Pv();
            return PartialView("Login", o_Usuario);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveLogin(T_GENM_USUARIO objUsuario)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string urlx = "";
            
            if (DataUtil.IsValidLogin(objUsuario.LOGIN.Trim()))
            {
                try
                {   
                    objUsuario.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objUsuario.FEC_REG = Variables.FechaHoy;
                    objUsuario.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(objUsuario.ID_PERSONA_JURIDICA);
                    objUsuario.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(objUsuario.ID_PERSONA_NATURAL);
                    objUsuario.LOGIN = DataUtil.ObjectToStringTryParse(objUsuario.LOGIN).ToUpper();
                    objUsuario.PASSWORD = DataUtil.ObjectToStringTryParse(objUsuario.PASSWORD);
                    objUsuario.FLG_CLAVE = DataUtil.ObjectToIntTryParse(objUsuario.FLG_CLAVE);
                    
                    result = new T_GENM_USUARIO_LN().prd_inserta_login_prevalidacion(objUsuario);
                    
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
                        urlx = "GetUsuariosPrevalidacion";   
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
                    url = urlx
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                lista.Add("*", "Considerar las recomendaciones. Adicional a ello, el Login debe contener números y letras");
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }                
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePerfil(T_GENM_USUARIO objUsuario)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            T_GENM_USUARIO o_Usuario = new T_GENM_USUARIO();
            o_Usuario.XUSUARIO = DataUtil.ObjectToStringTryParse(objUsuario.XUSUARIO.Split('^')[0].ToString());
            o_Usuario.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(objUsuario.XUSUARIO.Split('^')[1].ToString());

            if (!DataUtil.NullString(o_Usuario.XUSUARIO).Equals(string.Empty))
            {
                try
                {
                    o_Usuario.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Usuario.FEC_REG = Variables.FechaHoy;
                    o_Usuario.ID_PERFIL = DataUtil.ObjectToIntTryParse(objUsuario.ID_PERFIL);                   
                    result = new T_GENM_USUARIO_LN().prd_asignar_perfil(o_Usuario);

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
            else
            {
                lista.Add("*", "Debe registrar su usuario para despues asignarle el perfil");
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
        }

        //GET DATOS DEL REPRESENTANTE
        [UserSystemAttribute]
        [HttpGet]
        public JsonResult GetDatosRepresentante(string XID_TIPO_DOCUMENTO, string NUMERO_DOCUMENTO, string XPAIS)
        {
            bool valido = true;
            string error = "";
            bool flg_conexion = true;
            int t_document = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
            int id_pais = XPAIS.Equals(string.Empty) == true ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XPAIS, VariablesWeb.AuthKey));
            T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();

            try
            {
                o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_lista_persona_prevalidacion(t_document, NUMERO_DOCUMENTO, id_pais);

                if (o_T_GENM_PERSONA_NATURAL == null)
                {
                    switch (t_document)
                    {
                        case (int)EnumTipoDocumentoIdentidad.DNI:
                            var response = new mResponse();
                            o_T_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out response);
                            error = response.Mensaje;
                            break;
                        case (int)EnumTipoDocumentoIdentidad.CE:
                            o_T_GENM_PERSONA_NATURAL = wwss_detalle_persona_CE(NUMERO_DOCUMENTO, out error, out flg_conexion);
                            break;
                        case (int)EnumTipoDocumentoIdentidad.PASAPORTE:
                            error = "El servicio no esta disponible para el Tipo Documento: Pasaporte. Ingrese los datos manualmente";
                            flg_conexion = false;
                            break;
                    }

                    if (o_T_GENM_PERSONA_NATURAL == null)
                    {
                        return Json(new
                        {
                            rpta = !valido,
                            errores = error,
                            flg_conexion = flg_conexion
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception)
            {
                o_T_GENM_PERSONA_NATURAL = null;
            }
            return Json(new
            {
                rpta = valido,
                dato = o_T_GENM_PERSONA_NATURAL,
                flg_conexion = flg_conexion
            }, JsonRequestBehavior.AllowGet);
        }

        #region CONSULTA CE
        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_CE(string NUMERO_DOCUMENTO, out string error, out bool flg_conexion)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();
            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            ServiciosOngeiMTC wsServiceOngei = new ServiciosOngeiMTC();
            wsServiceOngei.Timeout = 20000;
            wsServiceOngei.Proxy = _webP;
            wsServiceOngei.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;
            error = "";
            flg_conexion = true;

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {
                CarnetExtranjeria o_CarnetExt = new CarnetExtranjeria();
                o_CarnetExt = wsServiceOngei.MigraciogetCarnetExt(NUMERO_DOCUMENTO, "CE");
                var response = o_CarnetExt.numRespuesta;

                if (response == "0000")
                {
                    var datosPersona = o_CarnetExt;
                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = datosPersona.nombres;
                    o_Persona_Natural.APELLIDO_PATERNO = datosPersona.primerApellido;
                    o_Persona_Natural.APELLIDO_MATERNO = datosPersona.segundoApellido;
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                }
                else
                {
                    error = "Carnet Ext. consultado no válido";
                }
            }
            catch
            {
                error = "El servicio de consulta no esta operativo, por favor continue rellenando lo campos maunalmente";
                flg_conexion = false;
            }
            return o_Persona_Natural;
        }
        #endregion
    }
}
