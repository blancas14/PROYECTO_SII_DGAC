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
    public class UserController : baseController
    {
        //
        // GET: /User/        
        [UserSystem]
        public ActionResult Index()
        {
            var o_Usuario = new T_GENM_USUARIO();

            o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_certi_autorizada();
            //string xid_persona_juridica = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
            //o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfilesE(xid_persona_juridica);

            return View(o_Usuario);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetUsuarios(string LOGIN = "", string XPERSONAJURIDICA = "")
        {
            var Usuarios = new T_GENM_USUARIO_LN().prd_pagina_usuario_ex(LOGIN, XPERSONAJURIDICA);

            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
        }

        
        [UserSystem]
        public ActionResult NewUsuario(string Index = "")
        {
            T_GENM_USUARIO o_Usuario = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                List<string> l_Perfil = new List<string>();
                l_Perfil.Add(CShrapEncryption.EncryptString(((int)EnumPerfil.Archivos_AVSEC).ToString(),VariablesWeb.AuthKey));
                l_Perfil.Add(CShrapEncryption.EncryptString(((int)EnumPerfil.Archivos_Emp_AVSEC).ToString(), VariablesWeb.AuthKey));
                l_Perfil.Add(CShrapEncryption.EncryptString(((int)EnumPerfil.Pasajero_Pertubador_User).ToString(), VariablesWeb.AuthKey));
                l_Perfil.Add(CShrapEncryption.EncryptString(((int)EnumPerfil.Operador_Avsec).ToString(), VariablesWeb.AuthKey));
                l_Perfil.Add(CShrapEncryption.EncryptString(((int)EnumPerfil.Operador_Mp).ToString(), VariablesWeb.AuthKey));
                l_Perfil.Add(CShrapEncryption.EncryptString(((int)EnumPerfil.Operador_Avsec_Mp).ToString(), VariablesWeb.AuthKey));

                o_Usuario = new T_GENM_USUARIO();
                o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfiles();
                //o_Usuario.T_GENM_PERFILES = o_Usuario.T_GENM_PERFILES.Where(p => p.ID_PERFIL == (int)EnumPerfil.Archivos_AVSEC).ToList();
                o_Usuario.T_GENM_PERFILES = o_Usuario.T_GENM_PERFILES.Where(p => l_Perfil.Any( per => per == p.XPERFIL)).ToList();
                //o_Usuario.XPERFIL = l_Perfil;
                o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_certi_autorizada();                
                o_Usuario.XUSUARIO = Index;
                
            }
            else
            {

                o_Usuario = new T_GENM_USUARIO();
                o_Usuario.XUSUARIO = Index;
                o_Usuario = new T_GENM_USUARIO_LN().prd_get_usuario_general(Index);
                o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfiles();
                o_Usuario.XPERFIL = new T_GENM_USUARIO_LN().prd_select_usuario_perfil(Index);
                                
                int Id_Usuario = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                T_GENM_USUARIO o_t_genmusuario = new T_GENM_USUARIO_LN().prd_get_usuario(Id_Usuario);
                o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_EmpresasXcontacto(o_t_genmusuario.ID_PERSONA_NATURAL.ToString());
                o_Usuario.XPERSONAJURIDICA = o_t_genmusuario.XPERSONAJURIDICA;
               
            }

            return PartialView("UsuarioGeneral", o_Usuario);
        }

        [UserSystem]
        public ActionResult SearchPersonaNatural(string NOMBRE_COMPLETO = "")
        {
            List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new T_GENM_USUARIO_LN().prd_pagina_personas_ex(NOMBRE_COMPLETO);
            List<Object> referenceObject = new List<Object>();

            foreach (var item in T_GENM_PERSONA_NATURALES)
            {
                var obj = new
                {
                    ID_PERSONA_NATURAL = item.ID_PERSONA_NATURAL,
                    NOMBRE_COMPLETO = item.NOMBRE_COMPLETO + " - " + item.NUMERO_DOCUMENTO,
                    CORREO = item.CORREO
                };
                referenceObject.Add(obj);
            }

            return Json(new { T_GENM_PERSONA_NATURALES = referenceObject }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult EditUsuario(int ID_USUARIO)
        {
            var o_Usuario = new T_GENM_USUARIO_LN().prd_get_usuario(ID_USUARIO);
            o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfiles();

            return PartialView(o_Usuario);
        }

        [UserSystem]
        public ActionResult SaveUsuarioGeneral(T_GENM_USUARIO Usuario, string objPerfil)
        {
            //var valido = TryUpdateModel<T_GENM_USUARIO>(Usuario);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultUsu = new Dictionary<string, object>();
            Dictionary<string, object> resultDel = new Dictionary<string, object>();
            Dictionary<string, object> resultDelGiro = new Dictionary<string, object>();
            Dictionary<string, object> resultGiro = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (DataUtil.IsValidLogin(Usuario.LOGIN.Trim()))
            {
                try
                {
                    if (!DataUtil.NullString(Usuario.XUSUARIO).Trim().Equals(string.Empty))
                    {
                        Usuario.FEC_ACT = Variables.FechaHoy;
                        Usuario.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Usuario.ID_USUARIO = Convert.ToInt32(CShrapEncryption.DecryptString(Usuario.XUSUARIO, VariablesWeb.AuthKey));                        
                        Usuario.FLG_ESTADO = Usuario.FLG_ESTADO;
                        Usuario.FLG_CLAVE = DataUtil.ObjectToIntTryParse(Usuario.FLG_CLAVE);

                        result = new T_GENM_USUARIO_LN().prd_update_user_general(Usuario);
                        //Usuario.XUSUARIO = CShrapEncryption.EncryptString(Usuario.ID_USUARIO.ToString(), VariablesWeb.AuthKey);
                    }
                    else
                    {

                        Usuario.FEC_REG = Variables.FechaHoy;
                        Usuario.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Usuario.PASSWORD = Usuario.PASSWORD;
                        Usuario.FLG_ESTADO = true;
                        Usuario.FLG_CLAVE = DataUtil.ObjectToIntTryParse(Usuario.FLG_CLAVE);
                        result = new T_GENM_USUARIO_LN().prd_inserta_user_general(Usuario);

                        Usuario.XUSUARIO = Convert.ToString(result["Id_Usuario"]);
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
                    else
                    {

                        resultDel = new T_GENM_USUARIO_LN().prd_delete_usu_perfil_estado(Usuario);

                        foreach(var obj in objPerfil.Split(','))
                        {
                            T_GEND_USUARIO_PERFIL o_T_Gend_Usuario_Perfil = new T_GEND_USUARIO_PERFIL();
                            o_T_Gend_Usuario_Perfil.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Usuario_Perfil.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Usuario_Perfil.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Usuario_Perfil.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Usuario_Perfil.FLG_ESTADO = true;
                            o_T_Gend_Usuario_Perfil.XUSUARIO = Usuario.XUSUARIO;
                            o_T_Gend_Usuario_Perfil.XID_PERFIL = obj;
                            resultUsu = new T_GENM_USUARIO_LN().prd_inserta_usuario_perfil(o_T_Gend_Usuario_Perfil);

                            if (!Convert.ToBoolean(resultUsu["flag"]))
                            {
                                lista.Add("*", resultUsu["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }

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

            //if (valido)
            //{

            //}

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ActualizarCaducidad(string Index)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_USUARIO Usuario = new T_GENM_USUARIO();
                Usuario.FEC_ACT = Variables.FechaHoy;
                Usuario.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Usuario.XUSUARIO = Index;
                result = new T_GENM_USUARIO_LN().prd_update_usuario_fecha(Usuario);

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


    }
}
