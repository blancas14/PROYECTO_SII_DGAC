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
    public class UsuarioEController : Controller
    {
        //
        // GET: /UsuarioE/


        [UserSystem]
        public ActionResult Index()
        {
            var o_Usuario = new T_GENM_USUARIO();
            string xid_persona_juridica = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
            o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfilesE(xid_persona_juridica);

            return View(o_Usuario);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetUsuarios(string LOGIN = "", int ID_PERFIL = 0)
        {
            string xid_persona_juridica = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA ;
            int id_usuario = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            var Usuarios = new T_GENM_USUARIO_LN().prd_get_usuariosE(xid_persona_juridica, id_usuario, LOGIN, ID_PERFIL);

            return Json(new { data = Usuarios }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NewUsuario(string Index = "")
        {
            T_GENM_USUARIO o_Usuario = null;
            string xid_persona_juridica = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Usuario = new T_GENM_USUARIO();
                o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfilesE(xid_persona_juridica);
                o_Usuario.T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                o_Usuario.T_GENM_GIRO = new T_GENM_GIRO_LN().prd_lista_giro_pjE(xid_persona_juridica);
                
                o_Usuario.XUSUARIO = Index;
                ViewBag.flg_usuario = false;

            }
            else
            {

                o_Usuario = new T_GENM_USUARIO();
                o_Usuario.XUSUARIO = Index;
                o_Usuario = new T_GENM_USUARIO_LN().prd_get_usuario_general(Index);
                o_Usuario.T_GENM_PERFILES = new T_GENM_USUARIO_LN().prd_get_perfilesE(xid_persona_juridica);
                o_Usuario.XPERFIL = new T_GENM_USUARIO_LN().prd_select_usuario_perfil(Index);

                    int Id_Usuario = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    T_GENM_USUARIO o_t_genmusuario = new T_GENM_USUARIO_LN().prd_get_usuario(Id_Usuario);
                    o_Usuario.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_EmpresasXcontacto(o_t_genmusuario.ID_PERSONA_NATURAL.ToString());
                    o_Usuario.XPERSONAJURIDICA = o_t_genmusuario.XPERSONAJURIDICA;
                    o_Usuario.T_GENM_GIRO = new T_GENM_GIRO_LN().prd_lista_giro_pjE(xid_persona_juridica);
                    o_Usuario.XID_GIRO = new T_GENM_USUARIO_LN().prd_get_usuario_Giro(Index);

                    ViewBag.flg_usuario = true;
            }

            return PartialView("UsuarioGeneral", o_Usuario);
        }

        [UserSystem]
        public ActionResult SearchPersonaNatural(string NOMBRE_COMPLETO = "")
        {
            T_GENM_USUARIO O_GENM_USUARIO = new T_GENM_USUARIO_LN().prd_get_usuario(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
            string xid_PersonaJuridica = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
            List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new T_GENM_USUARIO_LN().prd_get_personasE(NOMBRE_COMPLETO, O_GENM_USUARIO.ID_PERSONA_NATURAL, xid_PersonaJuridica);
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
        public ActionResult SaveUsuarioGeneral(T_GENM_USUARIO Usuario, string objPerfil, List<T_GENM_GIRO> objGiro)
        {
            //var valido = TryUpdateModel<T_GENM_USUARIO>(Usuario);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultUsu = new Dictionary<string, object>();
            Dictionary<string, object> resultDel = new Dictionary<string, object>();
            Dictionary<string, object> resultDelGiro = new Dictionary<string, object>();
            Dictionary<string, object> resultGiro = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if(DataUtil.IsValidLogin(Usuario.LOGIN.Trim()))
            {
                try
                {
                    if (!DataUtil.NullString(Usuario.XUSUARIO).Trim().Equals(string.Empty))
                    {
                        Usuario.FEC_ACT = Variables.FechaHoy;
                        Usuario.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Usuario.ID_USUARIO = Convert.ToInt32(CShrapEncryption.DecryptString(Usuario.XUSUARIO, VariablesWeb.AuthKey));
                        Usuario.XPERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                        Usuario.FLG_ESTADO = Usuario.FLG_ESTADO;
                        result = new T_GENM_USUARIO_LN().prd_update_usuario(Usuario);
                        //Usuario.XUSUARIO = CShrapEncryption.EncryptString(Usuario.ID_USUARIO.ToString(), VariablesWeb.AuthKey);
                    }
                    else
                    {

                        Usuario.FEC_REG = Variables.FechaHoy;
                        Usuario.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Usuario.PASSWORD = Usuario.FLAG_USUARIO_INTERNO ? "" : Usuario.PASSWORD;
                        Usuario.XPERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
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

                        T_GEND_USUARIO_PERFIL o_T_Gend_Usuario_Perfil = new T_GEND_USUARIO_PERFIL();
                        o_T_Gend_Usuario_Perfil.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Usuario_Perfil.FEC_REG = Variables.FechaHoy;
                        o_T_Gend_Usuario_Perfil.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Usuario_Perfil.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Usuario_Perfil.FLG_ESTADO = true;
                        o_T_Gend_Usuario_Perfil.XUSUARIO = Usuario.XUSUARIO;
                        o_T_Gend_Usuario_Perfil.XID_PERFIL = objPerfil;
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
                        else
                        {

                            resultDelGiro = new T_GENM_USUARIO_LN().prd_delete_usu_giro_estado(Usuario);

                            if (objGiro != null)
                            {

                                foreach (T_GENM_GIRO o_GENM_GIRO in objGiro)
                                {
                                    T_GEND_USUARIO_GIRO OBJ = new T_GEND_USUARIO_GIRO();
                                    OBJ.XID_GIRO = o_GENM_GIRO.XGIRO;
                                    OBJ.FEC_REG = Variables.FechaHoy;
                                    OBJ.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    OBJ.FEC_ACT = Variables.FechaHoy;
                                    OBJ.FLG_ESTADO = true;
                                    OBJ.XUSUARIO = Usuario.XUSUARIO;
                                    resultGiro = new T_GEND_USUARIO_GIRO_LN().prd_inserta_usuario_giro(OBJ);
                                }
                                if (!Convert.ToBoolean(resultGiro["flag"]))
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

    }
}
