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
    public class UsuarioSSPController : baseController
    {
        //
        // GET: /UsuarioSSP/
        [UserSystemAttribute]
        public ActionResult IndexNav(string Index)
        {
            T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
            o_Persona.o_GENM_USUARIO = new T_GENM_USUARIO();
            
            if (!DataUtil.NullString(Index).Equals(string.Empty))
            {
                string Id_Usuario = DataUtil.ObjectToStringTryParse(Index.Split('^')[0].ToString());
                int Id_PJ = DataUtil.ObjectToIntTryParse(Index.Split('^')[1].ToString());
                o_Persona = new T_GENM_PERSONA_NATURAL_LN().prd_get_user_nav_ssp(Id_Usuario, Id_PJ);
            }

            List<int> l_Id_TipoDoc = new List<int>();
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.DNI);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.CE);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.PASAPORTE);

            o_Persona.l_T_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento().Where(p => l_Id_TipoDoc.Any(cord => cord == p.ID_TIPO_DOCUMENTO)).ToList();
            o_Persona.l_T_MAE_TIPO_GENERO = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            o_Persona.l_T_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
            o_Persona.L_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_cert_auto();
            
            o_Persona.o_GENM_USUARIO.l_T_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
            o_Persona.o_GENM_USUARIO.l_T_MAE_DEPENDENCIA_ATS = new T_MAE_DEPENDENCIA_ATS_LN().prd_lista_dependencia();
            o_Persona.o_GENM_USUARIO.l_T_GENM_CARGO = new T_GENM_CARGO_LN().prd_select_cargo();
            o_Persona.XPERSONANATURAL = Index;
            return View(o_Persona);
        }

        [UserSystem]
        public ActionResult BandejaUserNav()
        {
            var o_Usuario = new T_GENM_USUARIO();

            o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_certi_autorizada();

            o_Usuario.ID_TIPO_SUCESO = (int)EnumNotificacionObligatoria.NO_TIPO_III;
            o_Usuario.ID_PERFIL = (int)EnumPerfilSSP.Perfil_Nav;

            return View(o_Usuario);
        }

        [UserSystemAttribute]
        public ActionResult IndexAga(string Index)
        {
            T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
            o_Persona.o_GENM_USUARIO = new T_GENM_USUARIO();
                        
            if (!DataUtil.NullString(Index).Equals(string.Empty))
            {
                string Id_Usuario = DataUtil.ObjectToStringTryParse(Index.Split('^')[0].ToString());
                int Id_PJ = DataUtil.ObjectToIntTryParse(Index.Split('^')[1].ToString());
                o_Persona = new T_GENM_PERSONA_NATURAL_LN().prd_get_user_ssp(Id_Usuario, Id_PJ);
            }

            List<int> l_Id_TipoDoc = new List<int>();
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.DNI);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.CE);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.PASAPORTE);

            o_Persona.l_T_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento().Where(p => l_Id_TipoDoc.Any(cord => cord == p.ID_TIPO_DOCUMENTO)).ToList();
            o_Persona.l_T_MAE_TIPO_GENERO = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            o_Persona.l_T_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
            o_Persona.L_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_aga();
                        
            o_Persona.o_GENM_USUARIO.l_T_GENM_CARGO = new T_GENM_CARGO_LN().prd_select_cargo();
            o_Persona.XPERSONANATURAL = Index;
            return View(o_Persona);
        }

        [UserSystem]
        public ActionResult BandejaUserAga()
        {
            var o_Usuario = new T_GENM_USUARIO();

            o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_certi_autorizada();

            o_Usuario.ID_TIPO_SUCESO = (int)EnumNotificacionObligatoria.NO_TIPO_IV;
            o_Usuario.ID_PERFIL = (int)EnumPerfilSSP.Perfil_Aga;

            return View(o_Usuario);
        }

        [UserSystemAttribute]
        public ActionResult IndexIds(string Index)
        {
            T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
            o_Persona.o_GENM_USUARIO = new T_GENM_USUARIO();
            
            if (!DataUtil.NullString(Index).Equals(string.Empty))
            {
                string Id_Usuario = DataUtil.ObjectToStringTryParse(Index.Split('^')[0].ToString());
                int Id_PJ = DataUtil.ObjectToIntTryParse(Index.Split('^')[1].ToString());
                o_Persona = new T_GENM_PERSONA_NATURAL_LN().prd_get_user_ssp(Id_Usuario, Id_PJ);
            }

            List<int> l_Id_TipoDoc = new List<int>();
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.DNI);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.CE);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.PASAPORTE);

            o_Persona.l_T_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento().Where(p => l_Id_TipoDoc.Any(cord => cord == p.ID_TIPO_DOCUMENTO)).ToList();
            o_Persona.l_T_MAE_TIPO_GENERO = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            o_Persona.l_T_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
            o_Persona.L_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_cert_auto();

            o_Persona.o_GENM_USUARIO.l_T_GENM_CARGO = new T_GENM_CARGO_LN().prd_select_cargo();
            o_Persona.XPERSONANATURAL = Index;
            return View(o_Persona);
        }

        [UserSystem]
        public ActionResult BandejaUserIds()
        {
            var o_Usuario = new T_GENM_USUARIO();

            o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_certi_autorizada();

            o_Usuario.ID_TIPO_SUCESO = (int)EnumNotificacionObligatoria.NO_TIPO_II;
            o_Usuario.ID_PERFIL = (int)EnumPerfilSSP.Perfil_Ids;

            return View(o_Usuario);
        }
        public ActionResult IndexOps(string Index)
        {
            T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
            o_Persona.o_GENM_USUARIO = new T_GENM_USUARIO();
                        
            if (!DataUtil.NullString(Index).Equals(string.Empty))
            {
                string Id_Usuario = DataUtil.ObjectToStringTryParse(Index.Split('^')[0].ToString());
                int Id_PJ = DataUtil.ObjectToIntTryParse(Index.Split('^')[1].ToString());
                o_Persona = new T_GENM_PERSONA_NATURAL_LN().prd_get_user_ssp(Id_Usuario, Id_PJ);
            }

            List<int> l_Id_TipoDoc = new List<int>();
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.DNI);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.CE);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.PASAPORTE);

            o_Persona.l_T_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento().Where(p => l_Id_TipoDoc.Any(cord => cord == p.ID_TIPO_DOCUMENTO)).ToList();
            o_Persona.l_T_MAE_TIPO_GENERO = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            o_Persona.l_T_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
            o_Persona.L_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_cert_auto();

            o_Persona.o_GENM_USUARIO.l_T_GENM_CARGO = new T_GENM_CARGO_LN().prd_select_cargo();
            o_Persona.XPERSONANATURAL = Index;
            return View(o_Persona);
        }

        [UserSystem]
        public ActionResult BandejaUserOps()
        {
            var o_Usuario = new T_GENM_USUARIO();

            o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_certi_autorizada();

            o_Usuario.ID_TIPO_SUCESO = (int)EnumNotificacionObligatoria.NO_TIPO_I;
            o_Usuario.ID_PERFIL = (int)EnumPerfilSSP.Perfil_Ops;

            return View(o_Usuario);
        }

        [UserSystem]
        public ActionResult BandejaUserIbis()
        {
            var o_Usuario = new T_GENM_USUARIO();

            o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_certi_autorizada();

            o_Usuario.ID_TIPO_SUCESO = (int)EnumNotificacionObligatoria.NO_TIPO_V;
            o_Usuario.ID_PERFIL = (int)EnumPerfilSSP.Perfil_Ibis;

            return View(o_Usuario);
        }

        public ActionResult IndexIbis(string Index)
        {
            T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
            o_Persona.o_GENM_USUARIO = new T_GENM_USUARIO();
            
            if (!DataUtil.NullString(Index).Equals(string.Empty))
            {
                string Id_Usuario = DataUtil.ObjectToStringTryParse(Index.Split('^')[0].ToString());
                int Id_PJ = DataUtil.ObjectToIntTryParse(Index.Split('^')[1].ToString());
                o_Persona = new T_GENM_PERSONA_NATURAL_LN().prd_get_user_ssp(Id_Usuario, Id_PJ);
            }

            List<int> l_Id_TipoDoc = new List<int>();
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.DNI);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.CE);
            l_Id_TipoDoc.Add((int)EnumTipoDocumento.PASAPORTE);

            o_Persona.l_T_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento().Where(p => l_Id_TipoDoc.Any(cord => cord == p.ID_TIPO_DOCUMENTO)).ToList();
            o_Persona.l_T_MAE_TIPO_GENERO = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            o_Persona.l_T_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
            o_Persona.L_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_cert_auto();

            o_Persona.o_GENM_USUARIO.l_T_GENM_CARGO = new T_GENM_CARGO_LN().prd_select_cargo();
            o_Persona.XPERSONANATURAL = Index;
            return View(o_Persona);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetUsuariosNav(string LOGIN = "", string XPERSONAJURIDICA = "")
        {
            int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_III;
            int Id_Perfil = (int)EnumPerfilSSP.Perfil_Nav;

            var Usuarios = new T_GENM_USUARIO_LN().prd_pagina_user_nav_ssp(LOGIN, XPERSONAJURIDICA, Id_Tipo_Suceso, Id_Perfil);

            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetUsuariosAga(string LOGIN = "", string XPERSONAJURIDICA = "")
        {
            int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_IV;
            int Id_Perfil = (int)EnumPerfilSSP.Perfil_Aga;

            var Usuarios = new T_GENM_USUARIO_LN().prd_pagina_user_ssp(LOGIN, XPERSONAJURIDICA, Id_Tipo_Suceso, Id_Perfil);

            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetUsuariosIds(string LOGIN = "", string XPERSONAJURIDICA = "")
        {
            int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_II;
            int Id_Perfil = (int)EnumPerfilSSP.Perfil_Ids;

            var Usuarios = new T_GENM_USUARIO_LN().prd_pagina_user_ssp(LOGIN, XPERSONAJURIDICA, Id_Tipo_Suceso, Id_Perfil);

            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetUsuariosOps(string LOGIN = "", string XPERSONAJURIDICA = "")
        {
            int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_I;
            int Id_Perfil = (int)EnumPerfilSSP.Perfil_Ops;

            var Usuarios = new T_GENM_USUARIO_LN().prd_pagina_user_ssp(LOGIN, XPERSONAJURIDICA, Id_Tipo_Suceso, Id_Perfil);

            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetUsuariosIbis(string LOGIN = "", string XPERSONAJURIDICA = "")
        {
            int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_V;
            int Id_Perfil = (int)EnumPerfilSSP.Perfil_Ibis;

            var Usuarios = new T_GENM_USUARIO_LN().prd_pagina_user_ssp(LOGIN, XPERSONAJURIDICA, Id_Tipo_Suceso, Id_Perfil);

            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveUsuarioNav(T_GENM_PERSONA_NATURAL objPersona, T_GENM_USUARIO objUsuario)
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
                    o_Persona.o_GENM_USUARIO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(objUsuario.ID_AERODROMO);
                    o_Persona.o_GENM_USUARIO.ID_DEPENDENCIA_ATS = DataUtil.ObjectToIntTryParse(objUsuario.ID_DEPENDENCIA_ATS);
                    o_Persona.o_GENM_USUARIO.CODIGO_DEPENDENCIA = DataUtil.ObjectToStringTryParse(objUsuario.CODIGO_DEPENDENCIA).ToUpper();
                    o_Persona.o_GENM_USUARIO.ID_CARGO = DataUtil.ObjectToIntTryParse(objUsuario.ID_CARGO);
                    
                    int Id_Perfil = (int)EnumPerfilSSP.Perfil_Nav;
                    int Id_Tipo_suceso = (int)EnumNotificacionObligatoria.NO_TIPO_III;

                    if (DataUtil.NullString(objPersona.XPERSONANATURAL).Equals(string.Empty))
                    {
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_inserta_persona_usuario(o_Persona, Id_Perfil, Id_Tipo_suceso);
                    }
                    else
                    {
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(objPersona.ID_PERSONA_NATURAL);
                        o_Persona.o_GENM_USUARIO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(objUsuario.ID_CONTACTO);
                        o_Persona.o_GENM_USUARIO.ID_USUARIO_DEPENDENCIA = DataUtil.ObjectToIntTryParse(objUsuario.ID_USUARIO_DEPENDENCIA);

                        result = new T_GENM_PERSONA_NATURAL_LN().prd_update_persona_usuario(o_Persona, Id_Tipo_suceso);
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveUsuarioAga(T_GENM_PERSONA_NATURAL objPersona, T_GENM_USUARIO objUsuario)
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
                    int Id_Perfil = (int)EnumPerfilSSP.Perfil_Aga;
                    int Id_Tipo_suceso = (int)EnumNotificacionObligatoria.NO_TIPO_IV;

                    if (DataUtil.NullString(objPersona.XPERSONANATURAL).Equals(string.Empty))
                    {
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_inserta_usuario_ssp(o_Persona, Id_Perfil, Id_Tipo_suceso);
                    }
                    else
                    {
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(objPersona.ID_PERSONA_NATURAL);
                        o_Persona.o_GENM_USUARIO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(objUsuario.ID_CONTACTO);
                           
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_update_usuario_ssp(o_Persona, Id_Tipo_suceso);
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveUsuarioIds(T_GENM_PERSONA_NATURAL objPersona, T_GENM_USUARIO objUsuario)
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
                    int Id_Perfil = (int)EnumPerfilSSP.Perfil_Ids;
                    int Id_Tipo_suceso = (int)EnumNotificacionObligatoria.NO_TIPO_II;

                    if (DataUtil.NullString(objPersona.XPERSONANATURAL).Equals(string.Empty))
                    {
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_inserta_usuario_ssp(o_Persona, Id_Perfil, Id_Tipo_suceso);
                    }
                    else
                    {
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(objPersona.ID_PERSONA_NATURAL);
                        o_Persona.o_GENM_USUARIO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(objUsuario.ID_CONTACTO);
                        
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_update_usuario_ssp(o_Persona, Id_Tipo_suceso);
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveUsuarioOps(T_GENM_PERSONA_NATURAL objPersona, T_GENM_USUARIO objUsuario)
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
                    int Id_Perfil = (int)EnumPerfilSSP.Perfil_Ops;
                    int Id_Tipo_suceso = (int)EnumNotificacionObligatoria.NO_TIPO_I;

                    if (DataUtil.NullString(objPersona.XPERSONANATURAL).Equals(string.Empty))
                    {
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_inserta_usuario_ssp(o_Persona, Id_Perfil, Id_Tipo_suceso);
                    }
                    else
                    {
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(objPersona.ID_PERSONA_NATURAL);
                        o_Persona.o_GENM_USUARIO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(objUsuario.ID_CONTACTO);
                        
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_update_usuario_ssp(o_Persona, Id_Tipo_suceso);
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveUsuarioIbis(T_GENM_PERSONA_NATURAL objPersona, T_GENM_USUARIO objUsuario)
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
                    int Id_Perfil = (int)EnumPerfilSSP.Perfil_Ibis;
                    int Id_Tipo_suceso = (int)EnumNotificacionObligatoria.NO_TIPO_V;

                    if (DataUtil.NullString(objPersona.XPERSONANATURAL).Equals(string.Empty))
                    {
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_inserta_usuario_ssp(o_Persona, Id_Perfil, Id_Tipo_suceso);
                    }
                    else
                    {
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(objPersona.ID_PERSONA_NATURAL);
                        o_Persona.o_GENM_USUARIO.ID_CONTACTO = DataUtil.ObjectToIntTryParse(objUsuario.ID_CONTACTO);

                        result = new T_GENM_PERSONA_NATURAL_LN().prd_update_usuario_ssp(o_Persona, Id_Tipo_suceso);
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
                o_Usuario = new T_GENM_USUARIO_LN().prd_get_usuario_login(var_usuario);
            }

            
            o_Usuario.XUSUARIO = Id_Usuario;
            o_Usuario.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(Index.Split('^')[1].ToString());
            o_Usuario.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(Index.Split('^')[2].ToString());
                        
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

                    result = new T_GENM_USUARIO_LN().prd_inserta_login_ssp(objUsuario);

                    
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
                        
                        switch (objUsuario.ID_TIPO_SUCESO)
                        {
                            case 1:
                                urlx = "GetUsuariosOps";
                                break;
                            case 2:
                                urlx = "GetUsuariosIds";
                                break;
                            case 3:
                                urlx = "GetUsuariosNav";
                                break;
                            case 4:
                                urlx = "GetUsuariosAga";
                                break;
                            case 5:
                                urlx = "GetUsuariosIbis";
                                break;
                        }
                        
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
                    o_Usuario.ID_TIPO_SUCESO = DataUtil.ObjectToIntTryParse(objUsuario.ID_TIPO_SUCESO);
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

    }
}
