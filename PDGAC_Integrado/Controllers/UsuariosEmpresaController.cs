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
    public class UsuariosEmpresaController : Controller
    {
        //
        // GET: /UsuariosEmpresa/
        [UserSystem]
        public ActionResult Index()
        {
            var o_Usuario = new T_GENM_USUARIO();
            //o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfiles();
            o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_EmpresasContactoPJ();
            return View(o_Usuario);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetUsuarios(string LOGIN = "", string XPERSONAJURIDICA = "")
        {
            var Usuarios = new T_GENM_USUARIO_LN().prd_get_usuariosPJ(LOGIN, XPERSONAJURIDICA);

            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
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
            }
            else
            {

                o_Usuario = new T_GENM_USUARIO();
                o_Usuario.XUSUARIO = Index;
                o_Usuario = new T_GENM_USUARIO_LN().prd_get_usuario_general(Index);
                //o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfiles();
                o_Usuario.XPERFIL = new T_GENM_USUARIO_LN().prd_select_usuario_perfil(Index);

                if (!o_Usuario.FLAG_USUARIO_INTERNO)
                {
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

            return PartialView("UsuarioGeneral", o_Usuario);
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
        public ActionResult SaveUsuarioGeneral(T_GENM_USUARIO Usuario)
        {
            //var valido = TryUpdateModel<T_GENM_USUARIO>(Usuario);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultUsu = new Dictionary<string, object>();
            Dictionary<string, object> resultDel = new Dictionary<string, object>();
            Dictionary<string, object> resultGiro = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            List<T_GEND_USUARIO_PERFIL> objPerfil = new List<T_GEND_USUARIO_PERFIL>();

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
                        result = new T_GENM_USUARIO_LN().prd_update_usuarioPJ(Usuario);
                        //Usuario.XUSUARIO = CShrapEncryption.EncryptString(Usuario.ID_USUARIO.ToString(), VariablesWeb.AuthKey);
                    }
                    else
                    {

                        Usuario.FEC_REG = Variables.FechaHoy;
                        Usuario.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Usuario.PASSWORD = Usuario.PASSWORD;
                        Usuario.FLG_ESTADO = true;
                        result = new T_GENM_USUARIO_LN().prd_inserta_usuario_generalPJ(Usuario);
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
                        //id de Administrrador de Empresas
                        string xid_perfil = "2043";
                        T_GEND_USUARIO_PERFIL obj = new T_GEND_USUARIO_PERFIL();
                        obj.XID_PERFIL = CShrapEncryption.EncryptString(xid_perfil.Trim(), VariablesWeb.AuthKey);
                        objPerfil.Add(obj);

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


        [UserSystem]
        public ActionResult GrupoUsuarios(string Index = "")
        {
            T_GENM_USUARIO o_Usuario = new T_GENM_USUARIO();
            o_Usuario.XUSUARIO = Index;

            return PartialView("GrupoUsuarios", o_Usuario);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetGrupoUsuarios(string LOGIN = "")
        {
            var Usuarios = new T_GENM_USUARIO_LN().prd_get_GrupousuariosPJ(LOGIN);

            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
        }

    }
}
