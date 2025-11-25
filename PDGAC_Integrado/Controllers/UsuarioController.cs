using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    public class UsuarioController : Controller
    {
        [UserSystem]
        public ActionResult Index()
        {
            var o_Usuario = new T_GENM_USUARIO();
            o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfiles();

            return View(o_Usuario);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetUsuarios(string LOGIN = "", int ID_PERFIL = 0)
        {
            var Usuarios = new T_GENM_USUARIO_LN().prd_get_usuarios(LOGIN, ID_PERFIL);

            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewUsuarioAnt()
        {
            var o_Usuario = new T_GENM_USUARIO();
            o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfiles();
            o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_juridica_certificada();
            o_Usuario.T_GENM_GIRO = new List<T_GENM_GIRO>();

            return PartialView(o_Usuario);
        }

        [UserSystem]
        public ActionResult NewUsuario(string Index = "")
        {
            T_GENM_USUARIO o_Usuario = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Usuario = new T_GENM_USUARIO();
                o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfiles();
                o_Usuario.T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                //o_Usuario.T_GENM_GIRO = new List<T_GENM_GIRO>();
                o_Usuario.XUSUARIO = Index;

                ViewBag.flg_usuario = false;

            }else{

                o_Usuario = new T_GENM_USUARIO();
                o_Usuario.XUSUARIO = Index;
                o_Usuario = new T_GENM_USUARIO_LN().prd_get_usuario_general(Index);
                o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfiles();
                o_Usuario.XPERFIL = new T_GENM_USUARIO_LN().prd_select_usuario_perfil(Index);
                
                if(!o_Usuario.FLAG_USUARIO_INTERNO){
                    int Id_Usuario = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    T_GENM_USUARIO o_t_genmusuario = new T_GENM_USUARIO_LN().prd_get_usuario(Id_Usuario);
                    o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_EmpresasXcontacto(o_t_genmusuario.ID_PERSONA_NATURAL.ToString());
                    o_Usuario.XPERSONAJURIDICA = o_t_genmusuario.XPERSONAJURIDICA;
                    //o_Usuario.T_GENM_GIRO = new T_GENM_GIRO_LN().prd_lista_giro_pj(o_Usuario.XPERSONA_JURIDICA);
                    //o_Usuario.XID_GIRO = new T_GENM_USUARIO_LN().prd_select_giro_perfil(Index);
                    ViewData["txtFlgUsuario"] = "0";
                }
                else
                {
                    o_Usuario.T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    ViewData["txtFlgUsuario"] = "1";
                }

                ViewBag.flg_usuario = true;
            }            

            return PartialView("UsuarioGeneral",o_Usuario);
        }

        [UserSystem]
        public ActionResult SearchPersonaNatural(string NOMBRE_COMPLETO = "", bool FLAG_USUARIO_INTERNO = false)
        {
            List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new T_GENM_USUARIO_LN().prd_get_personas(NOMBRE_COMPLETO, FLAG_USUARIO_INTERNO);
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
        public ActionResult SaveUsuario(T_GENM_USUARIO Usuario, List<T_GEND_USUARIO_PERFIL> objPerfil)
        {
            //var valido = TryUpdateModel<T_GENM_USUARIO>(Usuario);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultUsu = new Dictionary<string, object>();
            Dictionary<string, object> resultDel = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            //if (valido)
            //{
                try
                {
                    if (Usuario.ID_USUARIO.ToString() == Variables.ValorFalso)
                    {
                        if (Usuario.FLAG_USUARIO_INTERNO && !ValidDirectory.UserExists(Usuario.LOGIN)) throw new Exception("EL USUARIO DE DOMINIO NO EXISTE");
                        
                        Usuario.FEC_REG = Variables.FechaHoy;
                        Usuario.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Usuario.PASSWORD = Usuario.FLAG_USUARIO_INTERNO ? "" : Usuario.PASSWORD;
                        result = new T_GENM_USUARIO_LN().prd_create_usuario(Usuario);
                        Usuario.XUSUARIO = Convert.ToString(result["Id_Usuario"]);
                    }
                    else
                    {
                        Usuario.FEC_ACT = Variables.FechaHoy;
                        Usuario.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_USUARIO_LN().prd_update_usuario(Usuario);
                        Usuario.XUSUARIO = CShrapEncryption.EncryptString(Usuario.ID_USUARIO.ToString(), VariablesWeb.AuthKey);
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

                        foreach (T_GEND_USUARIO_PERFIL o_T_Gend_Usuario_Perfil in objPerfil)
                        {
                            o_T_Gend_Usuario_Perfil.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Usuario_Perfil.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Usuario_Perfil.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Usuario_Perfil.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Usuario_Perfil.FLG_ESTADO = true;
                            o_T_Gend_Usuario_Perfil.XUSUARIO = Usuario.XUSUARIO;
                            o_T_Gend_Usuario_Perfil.XID_PERFIL = o_T_Gend_Usuario_Perfil.XID_PERFIL;
                            resultUsu = new T_GENM_USUARIO_LN().prd_inserta_usuario_perfil(o_T_Gend_Usuario_Perfil);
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
        public JsonResult DatosMultiselec(string Id_Usuario)
        {
            bool flag = true;
            string message = "";
            string varDatoPerfil = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Id_Usuario = CShrapEncryption.EncryptString(Id_Usuario, VariablesWeb.AuthKey);

            try
            {
                varDatoPerfil= new T_GENM_USUARIO_LN().prd_select_gend_usuario_perfil(Id_Usuario);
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
                varDatoPerfil = varDatoPerfil
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult EmpresaGiro(string Id_Persona_Juridica)
        {
            try
            {

                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_lista_giro_pj(Id_Persona_Juridica);

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Giro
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

        [UserSystem]
        public ActionResult SaveUsuarioGeneral(T_GENM_USUARIO Usuario, List<T_GEND_USUARIO_PERFIL> objPerfil)
        {
            //var valido = TryUpdateModel<T_GENM_USUARIO>(Usuario);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultUsu = new Dictionary<string, object>();
            Dictionary<string, object> resultDel = new Dictionary<string, object>();
            Dictionary<string, object> resultGiro = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();



            if (!Usuario.FLAG_USUARIO_INTERNO && !DataUtil.IsValidLogin(Usuario.LOGIN.Trim()))
            {
                lista.Add("*", "El Login debe contener letras y numeros.<br> <strong>Ejm:</strong> JROJASPLP1");
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                try
                {
                    if (!DataUtil.NullString(Usuario.XUSUARIO).Trim().Equals(string.Empty))
                    {
                        Usuario.FEC_ACT = Variables.FechaHoy;
                        Usuario.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Usuario.ID_USUARIO = Convert.ToInt32(CShrapEncryption.DecryptString(Usuario.XUSUARIO, VariablesWeb.AuthKey));
                        Usuario.FLG_ESTADO = Usuario.FLG_ESTADO;
                        result = new T_GENM_USUARIO_LN().prd_update_usuario(Usuario);
                        //Usuario.XUSUARIO = CShrapEncryption.EncryptString(Usuario.ID_USUARIO.ToString(), VariablesWeb.AuthKey);
                    }
                    else
                    {
                        if (Usuario.FLAG_USUARIO_INTERNO && !ValidDirectory.UserExists(Usuario.LOGIN)) throw new Exception("EL USUARIO DE DOMINIO NO EXISTE");

                        Usuario.FEC_REG = Variables.FechaHoy;
                        Usuario.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Usuario.PASSWORD = Usuario.FLAG_USUARIO_INTERNO ? "" : Usuario.PASSWORD;
                        Usuario.FLG_ESTADO = true;
                        result = new T_GENM_USUARIO_LN().prd_inserta_usuario_general(Usuario);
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

                        foreach (T_GEND_USUARIO_PERFIL o_T_Gend_Usuario_Perfil in objPerfil)
                        {
                            o_T_Gend_Usuario_Perfil.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Usuario_Perfil.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Usuario_Perfil.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Usuario_Perfil.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Usuario_Perfil.FLG_ESTADO = true;
                            o_T_Gend_Usuario_Perfil.XUSUARIO = Usuario.XUSUARIO;
                            o_T_Gend_Usuario_Perfil.XID_PERFIL = o_T_Gend_Usuario_Perfil.XID_PERFIL;
                            resultUsu = new T_GENM_USUARIO_LN().prd_inserta_usuario_perfil(o_T_Gend_Usuario_Perfil);
                        }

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


        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetEmpresasContacto(string Id_Persona)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_EmpresasXcontacto(Id_Persona)
                });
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetEmpresasContactoExtranet(string Id_Persona)
        {
            try
            {
                T_GENM_PERSONA_NATURAL obj_persona = new T_GENM_PERSONA_NATURAL();
                obj_persona.L_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_EmpresasXcontacto(Id_Persona);
                obj_persona.o_GENM_USUARIO = new T_GENM_USUARIO_LN().prd_get_usuario_extranet(CShrapEncryption.EncryptString(Id_Persona, VariablesWeb.AuthKey));

                return Json(new
                {
                    rpta = true,
                    obj_persona = obj_persona
                });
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

        [UserSystem]
        [AjaxOnly]
        public JsonResult GetUsuariosMain(string LOGIN = "", int ID_PERFIL = 0, int page = 0, int pageSize = 10)
        {
            var Usuarios = new T_GENM_USUARIO_LN().prd_pagina_usuario_main(LOGIN, ID_PERFIL, page, pageSize);

            pageSize = Usuarios.Count == 0 ? 0 : Usuarios[0].TotalVirtual;

            return Json(new { Usuarios = Usuarios, pageSize = pageSize });
        }

    }
}
