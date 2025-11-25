using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class NotificacionAvsecController : baseController
    {
        //
        // GET: /NotificacionAvsec/
        string Link = Variables.UrlSoft;
        //string logo = Variables.LogoMTC;

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_ARCHIVO_EXTRANET o_Archivo_Extranet = new T_GENM_ARCHIVO_EXTRANET();
            o_Archivo_Extranet.T_Genm_Persona_Jurica = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_user_avsec();
            o_Archivo_Extranet.T_Genm_Usuario = new List<T_GENM_USUARIO>();

            return View(o_Archivo_Extranet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetUsuarioExtranet(string Id_Persona_Juridica)
        {
            try
            {

                List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_user_avsec(Id_Persona_Juridica, (int)EnumPerfil.Archivos_AVSEC);


                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Usuario.OrderBy(p => p.FULLNAME_PERSONA_NATURAL)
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
        [HttpPost]
        [AjaxOnly]
        public JsonResult RptLogeoAvsec(string Id_Persona_Juridica, string Id_Usuario, int Id_Tipo_Reporte = 0)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                int Id_Perfil = (int)EnumPerfil.Archivos_AVSEC;
                                
                rpta = true;
                Str = new T_GENM_USUARIO_LN().rptUsuarioAvsec(Id_Persona_Juridica, Id_Usuario, Id_Perfil, Id_Tipo_Reporte);
                    
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult NotificacionAvsec()
        {
            T_GENM_NOTIFICACION_AVSEC_DSA o_Notificacion = new T_GENM_NOTIFICACION_AVSEC_DSA();
            o_Notificacion.T_Genm_Giro = new T_GENM_GIRO_LN().prd_giro_avsec((int)EnumCoordinacionTecnica.AVSEC);
            o_Notificacion.T_Genm_Persona_Jurica = new List<T_GENM_PERSONA_JURIDICA>();

            return View(o_Notificacion);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult getEmpresasxGiro(string Index)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                List<T_GENM_PERSONA_JURIDICA> l_Empresas = new List<T_GENM_PERSONA_JURIDICA>();
                List<T_GENM_PERSONA_JURIDICA> l_Empresa_Total = new List<T_GENM_PERSONA_JURIDICA>();


                if (!Index.Trim().Equals(string.Empty))
                {
                    foreach (var item in Index.Split(','))
                    {
                        int Id_Giro = DataUtil.ObjectToIntTryParse(item);

                        if (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion || Id_Giro == (int)EnumGiro.Id_AsosiacionAerodeportiva)
                        {
                            int Id_TipoAutorizacion = (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);
                            l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_giro_pj_auto_avsec_noti(Id_TipoAutorizacion);
                        }
                        else
                        {
                            if (Id_Giro == (int)EnumGiro.Id_ProveedorServiciosNavegacionAeronautica)
                            {
                                l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_giro_pj_nav_avsec_noti();
                            }
                            else
                            {
                                if (Id_Giro == (int)EnumGiro.Id_ExplotadorAereo)
                                {
                                    l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_giro_pj_aoc_avsec_noti(Id_Giro);
                                }
                                else
                                {
                                    l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_giro_pj_avsec_noti(Id_Giro);
                                }
                            }
                        }

                        l_Empresas.AddRange(l_T_Genm_Persona_Juridica);
                    }

                    l_Empresa_Total = l_Empresas.GroupBy(o => new { o.ID_PERSONA_JURIDICA, o.RAZON_SOCIAL }).Select(o => o.FirstOrDefault()).ToList();

                    
                    
                }
                return Json(new
                {
                    rpta = true,
                    data = l_Empresa_Total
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
        [HttpPost]
        [AjaxOnly]
        public JsonResult RptNotificacionAvsec(string Id_Giro, List<T_GENM_PERSONA_JURIDICA> lEmpresas)
        {
            bool rpta = false;
            string message = string.Empty;
            string Id_Persona_Juridica = ""/*String.Join(",", lEmpresas.ToArray())*/;
            StringBuilder Str = new StringBuilder();

            foreach (T_GENM_PERSONA_JURIDICA objEmpresa in lEmpresas)
            {
                Id_Persona_Juridica = Id_Persona_Juridica + objEmpresa.ID_PERSONA_JURIDICA + ",";
            }

            Id_Persona_Juridica.TrimEnd(',');

            try
            {                
                rpta = true;
                Str = new T_GENM_USUARIO_LN().rptNotificacionAvsec(Id_Giro, Id_Persona_Juridica);
            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveNotificacionAvsec(List<T_GENM_NOTIFICACION_AVSEC_DSA> l_notificacion, List<T_GENM_PERSONA_JURIDICA> lEmpresas, int FLG_EMPRESA = 0)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultNoti = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_ARCHIVO_EXTRANET_LN().prd_mail_noti_avsec(Convert.ToInt32(EnumCoordinacionTecnica.AVSEC));

                T_MAE_TIPO_NOTIFICACION_DSA o_mae_tipo_notificacion = new T_MAE_TIPO_NOTIFICACION_DSA_LN().prd_sel_tipo_notificacion((int)EnumTipoNotificacionDSA.Alta);

                if (lEmpresas != null)
                {
                    foreach (T_GENM_PERSONA_JURIDICA objEmpresa in lEmpresas)
                    {
                        if (l_notificacion.Where(p => p.ID_PERSONA_JURIDICA == objEmpresa.ID_PERSONA_JURIDICA).Count() > 0)
                        {
                            string correo = "";
                            foreach (T_GENM_NOTIFICACION_AVSEC_DSA objNotificacion in l_notificacion.Where(p => p.ID_PERSONA_JURIDICA == objEmpresa.ID_PERSONA_JURIDICA).ToList())
                            {
                                objNotificacion.ID_PERSONA_JURIDICA = objEmpresa.ID_PERSONA_JURIDICA;

                                correo = correo + objNotificacion.CORREO + ";";

                                T_GENM_NOTIFICACION_AVSEC_DSA o_Notificacion = new T_GENM_NOTIFICACION_AVSEC_DSA();
                                o_Notificacion.ID_TIPO_NOTIFICACION_DSA = (int)EnumTipoNotificacionDSA.Alta;
                                o_Notificacion.ID_GIRO = objNotificacion.ID_GIRO;
                                o_Notificacion.ID_PERSONA_JURIDICA = objNotificacion.ID_PERSONA_JURIDICA;
                                o_Notificacion.ID_USUARIO = objNotificacion.ID_USUARIO;
                                o_Notificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_Notificacion.FEC_REG = Variables.FechaHoy;
                                o_Notificacion.CORREO = objNotificacion.CORREO;
                                result = new T_GENM_NOTIFICACION_AVSEC_DSA_LN().prd_inserta_notifi_avsec_dsa(o_Notificacion);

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

                            StringBuilder MailBody = new StringBuilder();

                            MailBody.Append(o_mae_tipo_notificacion.COMENTARIO);
                            //MailBody.Append("<br><br><img src='" + logo + "' /><p align='left'><font size='3px'>Coordinación Técnica AVSEC<br /> Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></font> </p>");


                            CCorreo mail = new CCorreo();

                            mail.EnviarCorreoCopia(correo.ToString().TrimEnd(';'), o_mae_tipo_notificacion.DESCRIPCION + " - " + objEmpresa.RAZON_SOCIAL, MailBody, "", "", "", l_T_Genm_Usuario);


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


            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
