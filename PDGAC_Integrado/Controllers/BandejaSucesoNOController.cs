using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class BandejaSucesoNOController : baseController
    {
        //
        // GET: /BandejaSucesoNO/

        bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            if (flg_usuario)
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa();
            }
            else
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa().Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
                o_Suceso.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                o_Suceso.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            }

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso();

            o_Suceso.FLG_EMPRESA = flg_usuario;

            return View(o_Suceso);
        }

        [UserSystemAttribute]
        public ActionResult IndexAdmin(string Index, int Tipo)
        {
            int trabajador = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey));
            bool flg_administrador = trabajador == 0 ? false : new T_GENM_TRABAJADOR_LN().prd_get_trabajador(trabajador).ID_COORDINACION_TECNICA.Equals((int)EnumCTSOP.CT_SOP);

            switch (Tipo)
            {

                case ((int)EnumNotificacionObligatoria.NO_TIPO_I): return RedirectToAction("IndexOps", "NotificacionObligatoria", new { Index, Flg_Admin = flg_administrador });
                case ((int)EnumNotificacionObligatoria.NO_TIPO_II): return RedirectToAction("IndexIds", "NotificacionObligatoria", new { Index, Flg_Admin = flg_administrador });
                case ((int)EnumNotificacionObligatoria.NO_TIPO_III): return RedirectToAction("IndexNav", "NotificacionObligatoria", new { Index, Flg_Admin = flg_administrador });
                case ((int)EnumNotificacionObligatoria.NO_TIPO_IV): return RedirectToAction("IndexAga", "NotificacionObligatoria", new { Index, Flg_Admin = flg_administrador });
                case ((int)EnumNotificacionObligatoria.NO_TIPO_V): return RedirectToAction("IndexIbis", "NotificacionObligatoria", new { Index, Flg_Admin = flg_administrador });
                default: return View("_AeroNavegavilidad");

            }

        }

        [UserSystemAttribute]
        public ActionResult IndexIDS()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            if (flg_usuario)
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa();
            }
            else
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa().Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
                o_Suceso.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                o_Suceso.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            }

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_II).FirstOrDefault().DESCRIPCION;
            o_Suceso.ID_TIPO_SUCESO_NO = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_II).FirstOrDefault().ID_TIPO_SUCESO_NO;

            o_Suceso.FLG_EMPRESA = flg_usuario;

            return View("IndexIDS", o_Suceso);
        }

        [UserSystemAttribute]
        public ActionResult IndexAga()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            if (flg_usuario)
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa();
            }
            else
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa().Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
                o_Suceso.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                o_Suceso.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            }

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_IV).FirstOrDefault().DESCRIPCION;
            o_Suceso.ID_TIPO_SUCESO_NO = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_IV).FirstOrDefault().ID_TIPO_SUCESO_NO;

            o_Suceso.FLG_EMPRESA = flg_usuario;

            return View("IndexAga", o_Suceso);
        }

        [UserSystemAttribute]
        public ActionResult IndexNav()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            if (flg_usuario)
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa();
            }
            else
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa().Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
                o_Suceso.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                o_Suceso.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            }

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_III).FirstOrDefault().DESCRIPCION;
            o_Suceso.ID_TIPO_SUCESO_NO = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_III).FirstOrDefault().ID_TIPO_SUCESO_NO;

            o_Suceso.FLG_EMPRESA = flg_usuario;

            return View("IndexNav", o_Suceso);
        }

        [UserSystemAttribute]
        public ActionResult IndexOps()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            if (flg_usuario)
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa();
            }
            else
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa().Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
                o_Suceso.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                o_Suceso.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            }

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_I).FirstOrDefault().DESCRIPCION;
            o_Suceso.ID_TIPO_SUCESO_NO = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_I).FirstOrDefault().ID_TIPO_SUCESO_NO;

            o_Suceso.FLG_EMPRESA = flg_usuario;

            return View("IndexOps", o_Suceso);
        }

        [UserSystemAttribute]
        public ActionResult IndexIbis()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            if (flg_usuario)
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa();
            }
            else
            {
                ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa().Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
                o_Suceso.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                o_Suceso.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            }

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_V).FirstOrDefault().DESCRIPCION;
            o_Suceso.ID_TIPO_SUCESO_NO = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_V).FirstOrDefault().ID_TIPO_SUCESO_NO;

            o_Suceso.FLG_EMPRESA = flg_usuario;

            return View("IndexIbis", o_Suceso);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaSucesoNO(int Id_Persona_Juridica = 0, int Id_Tipo_Suceso = 0, string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10)
        {

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            List<T_GENM_SUCESO_NO> l_Lista_Suceso = new List<T_GENM_SUCESO_NO>();

            l_Lista_Suceso = new T_GENM_SUCESO_NO_LN().prd_pag_suceso_no(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, page, pageSize);

            if (!flg_usuario)
            {
                l_Lista_Suceso = l_Lista_Suceso.Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
            }

            pageSize = l_Lista_Suceso.Count == 0 ? 0 : l_Lista_Suceso[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Suceso, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaSucesoAdminNO(int Id_Persona_Juridica = 0, int Id_Tipo_Suceso = 0, string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10)
        {
            List<T_GENM_SUCESO_NO> l_Lista_Suceso = new List<T_GENM_SUCESO_NO>();

            l_Lista_Suceso = new T_GENM_SUCESO_NO_LN().prd_pag_admin_suceso_no(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, page, pageSize);

            pageSize = l_Lista_Suceso.Count == 0 ? 0 : l_Lista_Suceso[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Suceso, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult SaveEnvioNO(T_GENM_SUCESO_NO o_Suceso_NO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            try
            {

                o_Suceso_NO.FEC_ACT = DateTime.Now;
                o_Suceso_NO.FEC_ACT = Variables.FechaHoy;
                o_Suceso_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Suceso_NO.FEC_REG = DateTime.Now;
                o_Suceso_NO.FEC_REG = Variables.FechaHoy;
                o_Suceso_NO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Suceso_NO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Suceso_NO.XID_SUCESO_NO.Trim(), VariablesWeb.AuthKey));
                o_Suceso_NO.FLG_ENVIADO = (int)EnumEnvioSSP.Enviado;

                result = new T_GENM_SUCESO_NO_LN().prd_envio_suceso_no(o_Suceso_NO);


                if (o_Suceso_NO.ID_TIPO_SUCESO_NO == (int)EnumEnvioCorreo.Correo_SSP_IBIS)
                {
                    o_Suceso_NO.ID_PERFIL = (int)EnumPerfil.Notificacion_Ibis_User;
                    result = new T_GENM_SUCESO_NO_LN().prd_bandeja_correo_no(o_Suceso_NO);

                    o_Suceso_NO.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(result["CodigoSuceso"]);
                    o_Suceso_NO.CODIGO_NOTIFICACION = DataUtil.ObjectToStringTryParse(result["CodigoNotificacion"]);
                    o_Suceso_NO.CORREO_USUARIO = DataUtil.ObjectToStringTryParse(result["CorreoUsuario"]);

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

                StringBuilder messageCorreo;

                
                if (o_Suceso_NO.ID_TIPO_SUCESO_NO == (int)EnumEnvioCorreo.Correo_SSP_IBIS)
                {
                    messageCorreo = GenerarCorreoEspecificoIBIS(o_Suceso_NO);
                }
                else
                {
                    messageCorreo = GenerarCorreoGenerico(o_Suceso_NO);
                }


                //StringBuilder messageCorreo = new StringBuilder();
                //messageCorreo.Append("<p>Buen día Estimad@, <br>");
                //messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_Suceso_NO.FEC_ACT) + " se realizó el envió del Suceso " + o_Suceso_NO.DESC_TIPO_SUCESO + " de la empresa " + o_Suceso_NO.RAZON_SOCIAL + " con el código " + o_Suceso_NO.NUMERO_GENERADO + " a la DGAC");

                int codigo = o_Suceso_NO.ID_TIPO_SUCESO_NO == 1 ? (int)EnumEnvioCorreo.Correo_SSP_OPS
                    : (o_Suceso_NO.ID_TIPO_SUCESO_NO == 2 ? (int)EnumEnvioCorreo.Correo_SSP_IDS
                    : (o_Suceso_NO.ID_TIPO_SUCESO_NO == 3 ? (int)EnumEnvioCorreo.Correo_SSP_NAV
                    : (o_Suceso_NO.ID_TIPO_SUCESO_NO == 4 ? (int)EnumEnvioCorreo.Correo_SSP_AGA : (int)EnumEnvioCorreo.Correo_SSP_IBIS)));

                T_GENM_PROCESO_DGAC o_Proceso = new T_GENM_PROCESO_DGAC();
                List<T_GEND_CORREO_PROCESO_DGAC> l_Inspector_Correo = new List<T_GEND_CORREO_PROCESO_DGAC>();

                o_Proceso = new T_GENM_PROCESO_DGAC_LN().prd_proceso_correo(codigo);

                if (codigo == (int)EnumEnvioCorreo.Correo_SSP_OPS || codigo == (int)EnumEnvioCorreo.Correo_SSP_IDS)
                {
                    l_Inspector_Correo = new T_GENM_PROCESO_DGAC_LN().prd_get_inspector_ipm_ipo(o_Suceso_NO);
                }

                if (l_Inspector_Correo.Count() > 0)
                {
                    o_Proceso.l_T_GEND_CORREO_PROCESO_MAIN.AddRange(o_Proceso.l_T_GEND_CORREO_PROCESO_DGAC);

                    foreach (var item in l_Inspector_Correo)
                    {
                        T_GENM_USUARIO o_Usuario = new T_GENM_USUARIO();
                        o_Usuario.XUSUARIO = CShrapEncryption.EncryptString(item.ID_CORREO_PROCESO_DGAC.ToString(), VariablesWeb.AuthKey);
                        o_Usuario.ID_PERSONA_NATURAL = item.ID_PERSONA_NATURAL;
                        o_Usuario.ID_PERFIL = o_Suceso_NO.ID_TIPO_SUCESO_NO == 2 ? (int)EnumPerfil.Bandeja_Lider_SSP_IDS : (int)EnumPerfil.Bandeja_Lider_SSP_OPS;

                        result = new T_GENM_USUARIO_LN().prd_asignar_perfil(o_Usuario);
                    }
                }

                List<string> CorreoUsuarioIbis = new List<string>();
                CorreoUsuarioIbis.Add(o_Suceso_NO.CORREO_USUARIO);
                CorreoUsuarioIbis.Add(o_Proceso.l_T_GEND_CORREO_PROCESO_MAIN[0].CORREO);

                List<string> CorreoUsuarioOpsIds = new List<string>();
                foreach (var item in l_Inspector_Correo)
                {
                    CorreoUsuarioOpsIds.Add(item.CORREO);
                }
                
                if (flg_correo)
                {
                    CCorreo mail = new CCorreo();

                    if (o_Suceso_NO.ID_TIPO_SUCESO_NO == (int)EnumEnvioCorreo.Correo_SSP_IBIS)
                    {
                        result_correo = mail.EnviarCorreoNO(CorreoUsuarioIbis, mail.CorreoSerial(o_Proceso.l_T_GEND_CORREO_PROCESO_DGAC), o_Proceso.DESCRIPCION, messageCorreo, "", "", "", null);
                    }
                    else
                    {
                        if (o_Suceso_NO.ID_TIPO_SUCESO_NO == (int)EnumEnvioCorreo.Correo_SSP_OPS || o_Suceso_NO.ID_TIPO_SUCESO_NO == (int)EnumEnvioCorreo.Correo_SSP_IDS)
                        {
                            result_correo = mail.EnviarCorreoNO(CorreoUsuarioOpsIds, mail.CorreoSerial(o_Proceso.l_T_GEND_CORREO_PROCESO_MAIN), o_Proceso.DESCRIPCION, messageCorreo, "", "", "", null);
                        }
                        else
                        {
                            result_correo = mail.EnviarArchivoAdjunto(o_Proceso.l_T_GEND_CORREO_PROCESO_MAIN[0].CORREO, mail.CorreoSerial(o_Proceso.l_T_GEND_CORREO_PROCESO_DGAC), o_Proceso.DESCRIPCION, messageCorreo, "", "", "", null);
                        }
                        
                    }

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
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

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public StringBuilder GenerarCorreoGenerico(T_GENM_SUCESO_NO o_Suceso_NO)
        {
            StringBuilder message = new StringBuilder();
            message.Append("<p>Buen día Estimad@, <br>");
            message.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_Suceso_NO.FEC_ACT) +
                           " se realizó el envío del Suceso " + o_Suceso_NO.DESC_TIPO_SUCESO +
                           " de la empresa " + o_Suceso_NO.RAZON_SOCIAL +
                           " con el código " + o_Suceso_NO.NUMERO_GENERADO + " a la DGAC.</p>");
            return message;
        }

        private StringBuilder GenerarCorreoEspecificoIBIS(T_GENM_SUCESO_NO o_Suceso_NO)
        {
            StringBuilder message = new StringBuilder();
            message.Append("<p>Estimados Señores:<br><br>");
            message.Append("Nos complace informarles que se ha registrado exitosamente el Reporte N° " +
                           o_Suceso_NO.NUMERO_GENERADO + " correspondiente a una notificación IBIS.<br><br>");
            message.Append("Adicionalmente, les comunicamos que se ha generado la Notificación N° " + o_Suceso_NO.CODIGO_NOTIFICACION + ", la cual está asociada al mencionado reporte. ");
            message.Append("Es importante tener en cuenta que el Reporte N° " + o_Suceso_NO.NUMERO_GENERADO + " hace referencia al incidente registrado, ");
            message.Append("mientras que la Notificación N° " + o_Suceso_NO.CODIGO_NOTIFICACION + " corresponde al proceso de comunicación y seguimiento de dicho incidente.<br><br>");
            message.Append("De acuerdo con los numerales 3.2.2 (G) y 3.4 (d) del Apéndice 10 de la RAP 314 Vol I, ");
            message.Append("les recordamos que tienen un plazo máximo de 20 días calendario, contados a partir del día siguiente de la recepción de esta notificación, ");
            message.Append("para enviar el análisis del incidente, junto con la evaluación de la efectividad de los métodos y técnicas (activas y pasivas) empleadas para el control de fauna en el aeródromo.<br><br>");
            message.Append("Al iniciar sesión en el sistema SII-DGAC, podrán acceder al menú 'Bandeja Plan Acción IBIS', donde se almacenan todas las notificaciones relacionadas con el Reporte N° " +
                           o_Suceso_NO.NUMERO_GENERADO + " y otras notificaciones IBIS.<br><br>");
            message.Append("Si tienen alguna duda o requieren asistencia adicional, no duden en contactarse con el Inspector Milwar Tejada Cáceres (mtejadac@mtc.gob.pe).<br><br>");
            message.Append("Atentamente,<br>");
            message.Append("Coordinación Técnica de Aeródromos</p>");
            return message;
        }

        [UserSystem]
        public ActionResult SaveHabilitarNO(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

                o_Suceso_NO.FEC_ACT = DateTime.Now;
                o_Suceso_NO.FEC_ACT = Variables.FechaHoy;
                o_Suceso_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Suceso_NO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                o_Suceso_NO.FLG_ENVIADO = (int)EnumEnvioSSP.Por_Enviar;

                result = new T_GENM_SUCESO_NO_LN().prd_envio_suceso_no(o_Suceso_NO);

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

        [UserSystem]
        public ActionResult SaveBajaNO(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

                o_Suceso_NO.FEC_ACT = DateTime.Now;
                o_Suceso_NO.FEC_ACT = Variables.FechaHoy;
                o_Suceso_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Suceso_NO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

                result = new T_GENM_SUCESO_NO_LN().prd_baja_suceso_no(o_Suceso_NO);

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

        [UserSystem]
        public ActionResult SaveBajaOps(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

                o_Suceso_NO.FEC_ACT = DateTime.Now;
                o_Suceso_NO.FEC_ACT = Variables.FechaHoy;
                o_Suceso_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Suceso_NO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

                result = new T_GENM_SUCESO_NO_LN().prd_baja_suceso_no(o_Suceso_NO);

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

        [UserSystem]
        public ActionResult SaveBajaIdsNO(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

                o_Suceso_NO.FEC_ACT = DateTime.Now;
                o_Suceso_NO.FEC_ACT = Variables.FechaHoy;
                o_Suceso_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Suceso_NO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

                result = new T_GENM_SUCESO_NO_LN().prd_baja_suceso_ids_no(o_Suceso_NO);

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

        [UserSystem]
        public ActionResult SaveBajaAgaNO(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

                o_Suceso_NO.FEC_ACT = DateTime.Now;
                o_Suceso_NO.FEC_ACT = Variables.FechaHoy;
                o_Suceso_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Suceso_NO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

                result = new T_GENM_SUCESO_NO_LN().prd_baja_suceso_aga_no(o_Suceso_NO);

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

        [UserSystem]
        public ActionResult SaveBajaNavNO(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

                o_Suceso_NO.FEC_ACT = DateTime.Now;
                o_Suceso_NO.FEC_ACT = Variables.FechaHoy;
                o_Suceso_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Suceso_NO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

                result = new T_GENM_SUCESO_NO_LN().prd_baja_suceso_aga_no(o_Suceso_NO);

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

        [UserSystem]
        public ActionResult SaveBajaIbis(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();

                o_Suceso_NO.FEC_ACT = DateTime.Now;
                o_Suceso_NO.FEC_ACT = Variables.FechaHoy;
                o_Suceso_NO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Suceso_NO.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

                result = new T_GENM_SUCESO_NO_LN().prd_baja_suceso_ibis(o_Suceso_NO);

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

        [UserSystem]
        public ActionResult DescargarNotificacionNO(int Id_Persona_Juridica = 0, int Id_Tipo_Suceso = 0, string str_fec_ini = "", string str_fec_fin = "", bool tiporeporte = false)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Notificaciones OPS";

            try
            {
                List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                l_Suceso = new T_GENM_SUCESO_NO_LN().prd_rpt_suceso_no(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, tiporeporte);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("NotificacionesOPS");

                var fila = 3;

                HojaData.Cell("A" + fila).SetValue("DATOS DEL SUCESO");
                HojaData.Range("A" + fila + ":K" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("L" + fila).SetValue("DATOS DE LA AERONAVE");
                HojaData.Range("L" + fila + ":W" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("X" + fila).SetValue("DATOS METEROLOGICOS");
                HojaData.Range("X" + fila + ":AK" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                ++fila;

                HojaData.Row(fila).Height = 60;


                HojaData.Cell("A" + fila).SetValue("NUMERO GENERADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  ;

                HojaData.Cell("B" + fila).SetValue("TIPO DE SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("C" + fila).SetValue("TITULO DEL SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("D" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("E" + fila).SetValue("RAP").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("F" + fila).SetValue("FECHA SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("G" + fila).SetValue("TIPO SERVICIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("H" + fila).SetValue("HORA UTC").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("I" + fila).SetValue("AERODROMO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("J" + fila).SetValue("LOC/POS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("K" + fila).SetValue("OBSERVACION SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //Datos de la Aeronave
                HojaData.Cell("L" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("M" + fila).SetValue("TIPO AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("N" + fila).SetValue("SERIE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("O" + fila).SetValue("LUGAR ORIGEN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("P" + fila).SetValue("LUGAR DESTINO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("Q" + fila).SetValue("FASE VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("R" + fila).SetValue("RUMBO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("S" + fila).SetValue("VELOCIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("T" + fila).SetValue("NIVEL VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("U" + fila).SetValue("IAS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("V" + fila).SetValue("EDTOPS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("W" + fila).SetValue("FIR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //Datos Ambientales
                HojaData.Cell("X" + fila).SetValue("DIRECCION VIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("Y" + fila).SetValue("VELOCIDAD VIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("Z" + fila).SetValue("TIPO NUBE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AA" + fila).SetValue("ALTITUD NUBE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AB" + fila).SetValue("TIPO PRECIPITACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AC" + fila).SetValue("TIPO INTENSIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AD" + fila).SetValue("ESTADO PISTA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AE" + fila).SetValue("TIPO CATEGORIA PISTA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AF" + fila).SetValue("VISIBILIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AG" + fila).SetValue("CONDICION VISIBILIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);



                HojaData.Cell("AH" + fila).SetValue("TIPO NIEBLA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AI" + fila).SetValue("TIPO HELADA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AJ" + fila).SetValue("TIPO TURBULENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AK" + fila).SetValue("TEMPERATURA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in l_Suceso)
                {
                    ++fila;
                    HojaData.Cell("A" + fila).SetValue(item.NUMERO_GENERADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("B" + fila).SetValue(item.DESC_TIPO_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("C" + fila).SetValue(item.DESC_TITULO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("D" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("E" + fila).SetValue(item.DESC_RAP)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("F" + fila).SetValue(item.XFECHA_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("G" + fila).SetValue(item.DESC_TIPO_SERVICIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("H" + fila).SetValue(item.HORA_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("I" + fila).SetValue(item.LUGAR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("J" + fila).SetValue(item.LOCALIZACION_POSICION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("K" + fila).SetValue(item.OBS_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    //DATOS BASICOS

                    HojaData.Cell("L" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("M" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.DESC_MODELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("N" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.NRO_SERIE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("O" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.DESC_AERODROMO_ORIGEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("P" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.DESC_AERODROMO_DESTINO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("Q" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.DESC_FASE_VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("R" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.RUMBO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("S" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.VELOCIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("T" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.NIVEL_VUELO_ALTITUD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("U" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.IAS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("V" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.EDTOPS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("W" + fila).SetValue(item.o_T_GENM_DATOS_BASICO_NO.FIR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    //DATOS AMBIENTALES
                    HojaData.Cell("X" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.DIRECCION_AMB)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("Y" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.VELOCIDAD_AMB)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("Z" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_NUBE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AA" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.ALTITUD_AMB)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AB" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_PREIPITACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AC" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_INTENSIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AD" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_ESTADO_PISTA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AE" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_CATEGORIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AF" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.VISIBILIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AG" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_VISIBILIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AH" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_NIEBLA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AI" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_HELADA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AJ" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.DESC_TIPO_TURBULENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("AK" + fila).SetValue(item.o_T_GENM_DATOS_AMBIENTALES_NO.TEMPERATURA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                }

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();
                HojaData.Column(9).AdjustToContents();
                HojaData.Column(10).AdjustToContents();
                HojaData.Column(11).AdjustToContents();
                HojaData.Column(12).AdjustToContents();
                HojaData.Column(13).AdjustToContents();
                HojaData.Column(14).AdjustToContents();
                HojaData.Column(15).AdjustToContents();
                HojaData.Column(16).AdjustToContents();
                HojaData.Column(17).AdjustToContents();
                HojaData.Column(18).AdjustToContents();
                HojaData.Column(19).AdjustToContents();
                HojaData.Column(20).AdjustToContents();
                HojaData.Column(21).AdjustToContents();
                HojaData.Column(22).AdjustToContents();
                HojaData.Column(23).AdjustToContents();
                HojaData.Column(24).AdjustToContents();
                HojaData.Column(25).AdjustToContents();
                HojaData.Column(26).AdjustToContents();
                HojaData.Column(27).AdjustToContents();
                HojaData.Column(28).AdjustToContents();
                HojaData.Column(29).AdjustToContents();
                HojaData.Column(30).AdjustToContents();
                HojaData.Column(31).AdjustToContents();
                HojaData.Column(32).AdjustToContents();
                HojaData.Column(33).AdjustToContents();
                HojaData.Column(34).AdjustToContents();
                HojaData.Column(35).AdjustToContents();
                HojaData.Column(36).AdjustToContents();
                HojaData.Column(37).AdjustToContents();
                HojaData.Column(38).AdjustToContents();
                HojaData.Column(39).AdjustToContents();

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

        [UserSystem]
        public ActionResult DescargarNotificacionAga(int Id_Persona_Juridica = 0, int Id_Tipo_Suceso = 0, string str_fec_ini = "", string str_fec_fin = "", bool tiporeporte = false)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Notificaciones AGA";

            try
            {
                T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                o_Suceso = new T_GENM_SUCESO_NO_LN().prd_rpt_suceso_aga(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, tiporeporte);

                //PONEMOS EL NOMBRE DE LA HOJA
                foreach (var wsNum in Enumerable.Range(1, 3))
                {

                    var Nombre_Hoja = DataUtil.ObjectToIntTryParse(wsNum) == 1 ? "Datos Suceso"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 2 ? "Datos Aeronave" : "Datos Vehiculo");

                    var ws = HojaExcel.Worksheets.Add(Nombre_Hoja.ToString());
                }

                //Datos Suceso
                var HojaSuceso = HojaExcel.Worksheets.Worksheet(1);
                var fila = 3;


                HojaSuceso.Cell("A" + fila).SetValue("DATOS DEL SUCESO");
                HojaSuceso.Range("A" + fila + ":K" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaSuceso.Row(fila).Height = 60;

                HojaSuceso.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("B" + fila).SetValue("TIPO DE SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("C" + fila).SetValue("TITULO DEL SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("D" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("E" + fila).SetValue("AEROPUERTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("F" + fila).SetValue("NOMBRE DEL EXPLOTADOR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("G" + fila).SetValue("FECHA SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("H" + fila).SetValue("HORA UTC").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("I" + fila).SetValue("UBICACIÓN DEL SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("J" + fila).SetValue("FASE VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("K" + fila).SetValue("OBSERVACION SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in o_Suceso.l_T_GENM_SUCESO_NO)
                {
                    ++fila;
                    HojaSuceso.Cell("A" + fila).SetValue(item.NUMERO_GENERADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("B" + fila).SetValue(item.DESC_TIPO_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("C" + fila).SetValue(item.DESC_TITULO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("D" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("E" + fila).SetValue(item.o_T_GENM_DATOS_AERODROMO_NO.DESC_AEROPUERTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("F" + fila).SetValue(item.o_T_GENM_DATOS_AERODROMO_NO.NOMBRE_EXPLOTADOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("G" + fila).SetValue(item.XFECHA_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("H" + fila).SetValue(item.HORA_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("I" + fila).SetValue(item.DESC_UBICACION_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("J" + fila).SetValue(item.DESC_FASE_VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("K" + fila).SetValue(item.OBS_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaSuceso.Column(1).AdjustToContents();
                HojaSuceso.Column(2).AdjustToContents();
                HojaSuceso.Column(3).AdjustToContents();
                HojaSuceso.Column(4).AdjustToContents();
                HojaSuceso.Column(5).AdjustToContents();
                HojaSuceso.Column(6).AdjustToContents();
                HojaSuceso.Column(7).AdjustToContents();
                HojaSuceso.Column(8).AdjustToContents();
                HojaSuceso.Column(9).AdjustToContents();
                HojaSuceso.Column(10).AdjustToContents();
                HojaSuceso.Column(11).AdjustToContents();

                var HojaAeronave = HojaExcel.Worksheets.Worksheet(2);

                fila = 3;

                HojaAeronave.Cell("A" + fila).SetValue("DATOS DE LA AERONAVE");
                HojaAeronave.Range("A" + fila + ":E" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAeronave.Row(fila).Height = 60;

                HojaAeronave.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("B" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("C" + fila).SetValue("SERIE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("D" + fila).SetValue("MODELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("E" + fila).SetValue("EXPLOTADOR AEREO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_DATOS_BASICO_NO)
                {
                    ++fila;
                    HojaAeronave.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("B" + fila).SetValue(item.MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("C" + fila).SetValue(item.NRO_SERIE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("D" + fila).SetValue(item.DESC_MODELO)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("E" + fila).SetValue(item.DESC_EMPRESA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaAeronave.Column(1).AdjustToContents();
                HojaAeronave.Column(2).AdjustToContents();
                HojaAeronave.Column(3).AdjustToContents();
                HojaAeronave.Column(4).AdjustToContents();
                HojaAeronave.Column(5).AdjustToContents();

                var HojaVehiculo = HojaExcel.Worksheets.Worksheet(3);

                fila = 3;

                HojaVehiculo.Cell("A" + fila).SetValue("DATOS DEL VEHICULO");
                HojaVehiculo.Range("A" + fila + ":E" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaVehiculo.Row(fila).Height = 60;

                HojaVehiculo.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaVehiculo.Cell("B" + fila).SetValue("VEHICULO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaVehiculo.Cell("C" + fila).SetValue("PLACA RODAJE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaVehiculo.Cell("D" + fila).SetValue("CODIGO AD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaVehiculo.Cell("E" + fila).SetValue("PROPIETARIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_DATOS_VEHICULO_NO)
                {
                    ++fila;
                    HojaVehiculo.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaVehiculo.Cell("B" + fila).SetValue(item.VEHICULO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaVehiculo.Cell("C" + fila).SetValue(item.PLACA_RODAJE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaVehiculo.Cell("D" + fila).SetValue(item.CODIGO_AD)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaVehiculo.Cell("E" + fila).SetValue(item.PROPIETARIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaVehiculo.Column(1).AdjustToContents();
                HojaVehiculo.Column(2).AdjustToContents();
                HojaVehiculo.Column(3).AdjustToContents();
                HojaVehiculo.Column(4).AdjustToContents();
                HojaVehiculo.Column(5).AdjustToContents();

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaSuceso.AddPicture(ms_image)
                    .MoveTo(HojaSuceso.Cell("A1").Address)
                    .Scale(0.7);

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

        [UserSystem]
        public ActionResult DescargarNotificacionNav(int Id_Persona_Juridica = 0, int Id_Tipo_Suceso = 0, string str_fec_ini = "", string str_fec_fin = "", bool tiporeporte = false)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Notificaciones NAV";

            try
            {
                T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                o_Suceso = new T_GENM_SUCESO_NO_LN().prd_rpt_suceso_nav(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, tiporeporte);

                //PONEMOS EL NOMBRE DE LA HOJA
                foreach (var wsNum in Enumerable.Range(1, 4))
                {

                    var Nombre_Hoja = DataUtil.ObjectToIntTryParse(wsNum) == 1 ? "Datos Suceso"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 2 ? "Datos Originador del Suceso"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 3 ? "Datos Aeronave - Piloto" : "Datos Adicionales"));

                    var ws = HojaExcel.Worksheets.Add(Nombre_Hoja.ToString());
                }

                //Datos Suceso
                var HojaSuceso = HojaExcel.Worksheets.Worksheet(1);
                var fila = 3;


                HojaSuceso.Cell("A" + fila).SetValue("DATOS DEL SUCESO");
                HojaSuceso.Range("A" + fila + ":G" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaSuceso.Row(fila).Height = 60;

                HojaSuceso.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("B" + fila).SetValue("TIPO SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("C" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("D" + fila).SetValue("COD DEPENDENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("E" + fila).SetValue("FECHA SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("F" + fila).SetValue("HORA UTC").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("G" + fila).SetValue("OBSERVACION SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in o_Suceso.l_T_GENM_SUCESO_NO)
                {
                    ++fila;
                    HojaSuceso.Cell("A" + fila).SetValue(item.NUMERO_GENERADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("B" + fila).SetValue(item.DESC_TIPO_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("C" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("D" + fila).SetValue(item.o_T_GENM_DATOS_AERODROMO_NO.CODIGO_DEPENDENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("E" + fila).SetValue(item.XFECHA_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("F" + fila).SetValue(item.HORA_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("G" + fila).SetValue(item.OBS_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaSuceso.Column(1).AdjustToContents();
                HojaSuceso.Column(2).AdjustToContents();
                HojaSuceso.Column(3).AdjustToContents();
                HojaSuceso.Column(4).AdjustToContents();
                HojaSuceso.Column(5).AdjustToContents();
                HojaSuceso.Column(6).AdjustToContents();
                HojaSuceso.Column(7).AdjustToContents();

                var HojaEvento = HojaExcel.Worksheets.Worksheet(2);

                fila = 3;

                HojaEvento.Cell("A" + fila).SetValue("DATOS ORIGINADOR DEL SUCESO");
                HojaEvento.Range("A" + fila + ":C" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaEvento.Row(fila).Height = 60;

                HojaEvento.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaEvento.Cell("B" + fila).SetValue("EVENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaEvento.Cell("C" + fila).SetValue("ORIGINADOR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_MAE_TITULO_SUCESO_NO)
                {
                    ++fila;
                    HojaEvento.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaEvento.Cell("B" + fila).SetValue(item.DESCRIPCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaEvento.Cell("C" + fila).SetValue(item.OBS_TITULO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaEvento.Column(1).AdjustToContents();
                HojaEvento.Column(2).AdjustToContents();
                HojaEvento.Column(3).AdjustToContents();

                var HojaAeronave = HojaExcel.Worksheets.Worksheet(3);

                fila = 3;

                HojaAeronave.Cell("A" + fila).SetValue("DATOS AERONAVE - PILOTO");
                HojaAeronave.Range("A" + fila + ":L" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAeronave.Row(fila).Height = 60;

                HojaAeronave.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("B" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("C" + fila).SetValue("VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("D" + fila).SetValue("MODELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("E" + fila).SetValue("OPERADOR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("F" + fila).SetValue("ORIGEN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("G" + fila).SetValue("DESTINO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("H" + fila).SetValue("RUTA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("I" + fila).SetValue("NRO PASAJERO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("J" + fila).SetValue("PILOTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("K" + fila).SetValue("NR LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("L" + fila).SetValue("LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_DATOS_BASICO_NAV_NO)
                {
                    ++fila;
                    HojaAeronave.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("B" + fila).SetValue(item.MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("C" + fila).SetValue(item.NRO_VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("D" + fila).SetValue(item.DESC_MODELO)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("E" + fila).SetValue(item.DESC_EMPRESA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("F" + fila).SetValue(item.DESC_ORIGEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("G" + fila).SetValue(item.DESC_DESTINO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("H" + fila).SetValue(item.RUTA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("I" + fila).SetValue(item.NRO_PASAJERO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("J" + fila).SetValue(item.NOMBRE_COMPLETO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("K" + fila).SetValue(item.NRO_LICENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("L" + fila).SetValue(item.DESC_TIPO_LICENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaAeronave.Column(1).AdjustToContents();
                HojaAeronave.Column(2).AdjustToContents();
                HojaAeronave.Column(3).AdjustToContents();
                HojaAeronave.Column(4).AdjustToContents();
                HojaAeronave.Column(5).AdjustToContents();
                HojaAeronave.Column(6).AdjustToContents();
                HojaAeronave.Column(7).AdjustToContents();
                HojaAeronave.Column(8).AdjustToContents();
                HojaAeronave.Column(9).AdjustToContents();
                HojaAeronave.Column(10).AdjustToContents();
                HojaAeronave.Column(11).AdjustToContents();
                HojaAeronave.Column(12).AdjustToContents();

                var HojaAdicional = HojaExcel.Worksheets.Worksheet(4);

                fila = 3;

                HojaAdicional.Cell("A" + fila).SetValue("DATOS ADICIONALES");
                HojaAdicional.Range("A" + fila + ":C" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAdicional.Row(fila).Height = 60;

                HojaAdicional.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAdicional.Cell("B" + fila).SetValue("INFORMACIÓN ADICIONAL").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAdicional.Cell("C" + fila).SetValue("PERSONAL QUE NOTIFICA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_NOTIFICADOR_NO)
                {
                    ++fila;
                    HojaAdicional.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAdicional.Cell("B" + fila).SetValue(item.OBS_ADICIONAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAdicional.Cell("C" + fila).SetValue(item.NOMBRE_SUPERVISOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaAdicional.Column(1).AdjustToContents();
                HojaAdicional.Column(2).AdjustToContents();
                HojaAdicional.Column(3).AdjustToContents();

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaSuceso.AddPicture(ms_image)
                    .MoveTo(HojaSuceso.Cell("A1").Address)
                    .Scale(0.7);

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }
        [UserSystem]
        public ActionResult DescargarNotificacionIDS(int Id_Persona_Juridica = 0, int Id_Tipo_Suceso = 0, string str_fec_ini = "", string str_fec_fin = "", bool tiporeporte = false)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Notificaciones IDS";

            try
            {
                T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                o_Suceso = new T_GENM_SUCESO_NO_LN().prd_rpt_suceso_ids(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, tiporeporte);

                //PONEMOS EL NOMBRE DE LA HOJA
                foreach (var wsNum in Enumerable.Range(1, 10))
                {
                    var Nombre_Hoja = DataUtil.ObjectToIntTryParse(wsNum) == 1 ? "Datos Suceso"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 2 ? "Datos Aeronave"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 3 ? "Datos Motor"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 4 ? "Datos Helice"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 5 ? "Datos Helicoptero"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 6 ? "Datos Naturaleza Falla"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 7 ? "Datos Accion Correctiva"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 8 ? "Datos Componente Parte"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 9 ? "Datos Aeronave Defecto" : "Datos Accion Preventiva"))))))));

                    var ws = HojaExcel.Worksheets.Add(Nombre_Hoja.ToString());
                }

                //Datos Suceso
                var HojaSuceso = HojaExcel.Worksheets.Worksheet(1);
                var fila = 3;


                HojaSuceso.Cell("A" + fila).SetValue("DATOS DEL SUCESO");
                HojaSuceso.Range("A" + fila + ":I" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaSuceso.Row(fila).Height = 60;

                HojaSuceso.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("B" + fila).SetValue("TIPO SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("C" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("D" + fila).SetValue("TITULO DEL SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("E" + fila).SetValue("FECHA SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("F" + fila).SetValue("HORA UTC").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("G" + fila).SetValue("NUMERO VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("H" + fila).SetValue("OBSERVACION SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("I" + fila).SetValue("FASE FUNCIONAMIENTO / MANTENIMIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in o_Suceso.l_T_GENM_SUCESO_NO)
                {
                    ++fila;
                    HojaSuceso.Cell("A" + fila).SetValue(item.NUMERO_GENERADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("B" + fila).SetValue(item.DESC_TIPO_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("C" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("D" + fila).SetValue(item.DESC_TITULO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("E" + fila).SetValue(item.XFECHA_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("F" + fila).SetValue(item.HORA_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("G" + fila).SetValue(item.NUMERO_VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("H" + fila).SetValue(item.OBS_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("I" + fila).SetValue(item.DESC_FASE_VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaSuceso.Column(1).AdjustToContents();
                HojaSuceso.Column(2).AdjustToContents();
                HojaSuceso.Column(3).AdjustToContents();
                HojaSuceso.Column(4).AdjustToContents();
                HojaSuceso.Column(5).AdjustToContents();
                HojaSuceso.Column(6).AdjustToContents();
                HojaSuceso.Column(7).AdjustToContents();
                HojaSuceso.Column(8).AdjustToContents();
                HojaSuceso.Column(9).AdjustToContents();

                var HojaAeronave = HojaExcel.Worksheets.Worksheet(2);

                fila = 3;

                HojaAeronave.Cell("A" + fila).SetValue("DATOS DE LA AERONAVE");
                HojaAeronave.Range("A" + fila + ":N" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAeronave.Row(fila).Height = 60;

                HojaAeronave.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("B" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("C" + fila).SetValue("FABRICANTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("D" + fila).SetValue("TIPO AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("E" + fila).SetValue("SERIE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("F" + fila).SetValue("ORIGEN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("G" + fila).SetValue("DESTINO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("H" + fila).SetValue("MANTENIMIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("I" + fila).SetValue("TSN (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("J" + fila).SetValue("TSN (CICLO)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("K" + fila).SetValue("TSLMC (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("L" + fila).SetValue("TSLMC  (CICLO)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("M" + fila).SetValue("P. EMERGENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("N" + fila).SetValue("DEFECTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_DATOS_BASICO_NO)
                {
                    ++fila;
                    HojaAeronave.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("B" + fila).SetValue(item.MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("C" + fila).SetValue(item.DESC_FABRICANTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("D" + fila).SetValue(item.DESC_MODELO)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("E" + fila).SetValue(item.NRO_SERIE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("F" + fila).SetValue(item.DESC_ORIGEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("G" + fila).SetValue(item.DESC_DESTINO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("H" + fila).SetValue(item.DESC_FASE_MANTENIMIENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("I" + fila).SetValue(item.HORA_TSN_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("J" + fila).SetValue(item.HORA_TSN_CICLO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("K" + fila).SetValue(item.HORA_TSLMC_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("L" + fila).SetValue(item.HORA_TSLMC_CICLO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("M" + fila).SetValue(item.DESC_PROCEDIMIENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("N" + fila).SetValue(item.DESC_CAUSA_FALLO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaAeronave.Column(1).AdjustToContents();
                HojaAeronave.Column(2).AdjustToContents();
                HojaAeronave.Column(3).AdjustToContents();
                HojaAeronave.Column(4).AdjustToContents();
                HojaAeronave.Column(5).AdjustToContents();
                HojaAeronave.Column(6).AdjustToContents();
                HojaAeronave.Column(7).AdjustToContents();
                HojaAeronave.Column(8).AdjustToContents();
                HojaAeronave.Column(9).AdjustToContents();
                HojaAeronave.Column(10).AdjustToContents();
                HojaAeronave.Column(11).AdjustToContents();
                HojaAeronave.Column(12).AdjustToContents();
                HojaAeronave.Column(13).AdjustToContents();
                HojaAeronave.Column(14).AdjustToContents();
                HojaAeronave.Column(15).AdjustToContents();

                var HojaMotor = HojaExcel.Worksheets.Worksheet(3);

                fila = 3;

                HojaMotor.Cell("A" + fila).SetValue("DATOS DEL MOTOR");
                HojaMotor.Range("A" + fila + ":J" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaMotor.Row(fila).Height = 60;

                HojaMotor.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("B" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("C" + fila).SetValue("POSICION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("D" + fila).SetValue("NUMERO SERIE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("E" + fila).SetValue("FABRICANTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("F" + fila).SetValue("MODELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("G" + fila).SetValue("TSN (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("H" + fila).SetValue("TSN (CICLO)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("I" + fila).SetValue("TSO (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("J" + fila).SetValue("TSO (CICLO)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_DATOS_MOTOR_NO)
                {
                    ++fila;
                    HojaMotor.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("B" + fila).SetValue(item.MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("C" + fila).SetValue(item.DESC_POSICION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("D" + fila).SetValue(item.NUMERO_SERIE)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("E" + fila).SetValue(item.DESC_FABRICANTE_MOT)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("F" + fila).SetValue(item.DESC_MODELO_MOT)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("G" + fila).SetValue(item.HORA_TSN_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("H" + fila).SetValue(item.HORA_TSN_CICLO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("I" + fila).SetValue(item.HORA_TSO_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("J" + fila).SetValue(item.HORA_TSO_CICLO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaMotor.Column(1).AdjustToContents();
                HojaMotor.Column(2).AdjustToContents();
                HojaMotor.Column(3).AdjustToContents();
                HojaMotor.Column(4).AdjustToContents();
                HojaMotor.Column(5).AdjustToContents();
                HojaMotor.Column(6).AdjustToContents();
                HojaMotor.Column(7).AdjustToContents();
                HojaMotor.Column(8).AdjustToContents();
                HojaMotor.Column(9).AdjustToContents();
                HojaMotor.Column(10).AdjustToContents();

                var HojaHelice = HojaExcel.Worksheets.Worksheet(4);

                fila = 3;

                HojaHelice.Cell("A" + fila).SetValue("DATOS DEL HELICE");
                HojaHelice.Range("A" + fila + ":J" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaHelice.Row(fila).Height = 60;

                HojaHelice.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelice.Cell("B" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelice.Cell("C" + fila).SetValue("POSICION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelice.Cell("D" + fila).SetValue("NUMERO SERIE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelice.Cell("E" + fila).SetValue("FABRICANTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelice.Cell("F" + fila).SetValue("MODELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelice.Cell("G" + fila).SetValue("TSN (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelice.Cell("H" + fila).SetValue("TSN (CICLO)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelice.Cell("I" + fila).SetValue("TSO (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelice.Cell("J" + fila).SetValue("TSO (CICLO)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_DATOS_HELICE_NO)
                {
                    ++fila;
                    HojaHelice.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelice.Cell("B" + fila).SetValue(item.MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelice.Cell("C" + fila).SetValue(item.DESC_POSICION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelice.Cell("D" + fila).SetValue(item.NUMERO_SERIE)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelice.Cell("E" + fila).SetValue(item.DESC_FABRICANTE_HEL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelice.Cell("F" + fila).SetValue(item.DESC_MODELO_HEL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelice.Cell("G" + fila).SetValue(item.HORA_TSN_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelice.Cell("H" + fila).SetValue(item.HORA_TSN_CICLO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelice.Cell("I" + fila).SetValue(item.HORA_TSO_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelice.Cell("J" + fila).SetValue(item.HORA_TSO_CICLO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaHelice.Column(1).AdjustToContents();
                HojaHelice.Column(2).AdjustToContents();
                HojaHelice.Column(3).AdjustToContents();
                HojaHelice.Column(4).AdjustToContents();
                HojaHelice.Column(5).AdjustToContents();
                HojaHelice.Column(6).AdjustToContents();
                HojaHelice.Column(7).AdjustToContents();
                HojaHelice.Column(8).AdjustToContents();
                HojaHelice.Column(9).AdjustToContents();
                HojaHelice.Column(10).AdjustToContents();

                var HojaHelicoptero = HojaExcel.Worksheets.Worksheet(5);

                fila = 3;

                HojaHelicoptero.Cell("A" + fila).SetValue("DATOS DEL HELICOPTERO");
                HojaHelicoptero.Range("A" + fila + ":J" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaHelicoptero.Row(fila).Height = 60;

                HojaHelicoptero.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelicoptero.Cell("B" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelicoptero.Cell("C" + fila).SetValue("POSICION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelicoptero.Cell("D" + fila).SetValue("NUMERO SERIE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelicoptero.Cell("E" + fila).SetValue("FABRICANTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelicoptero.Cell("F" + fila).SetValue("MODELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelicoptero.Cell("G" + fila).SetValue("TSN (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelicoptero.Cell("H" + fila).SetValue("TSN (CICLO)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelicoptero.Cell("I" + fila).SetValue("TSO (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaHelicoptero.Cell("J" + fila).SetValue("TSO (CICLO)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_DATOS_HELICOPTERO_NO)
                {
                    ++fila;
                    HojaHelicoptero.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelicoptero.Cell("B" + fila).SetValue(item.MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelicoptero.Cell("C" + fila).SetValue(item.DESC_POSICION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelicoptero.Cell("D" + fila).SetValue(item.NUMERO_SERIE)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelicoptero.Cell("E" + fila).SetValue(item.DESC_FABRICANTE_HELICOP)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelicoptero.Cell("F" + fila).SetValue(item.DESC_MODELO_HELICOP)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelicoptero.Cell("G" + fila).SetValue(item.HORA_TSN_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelicoptero.Cell("H" + fila).SetValue(item.HORA_TSN_CICLO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelicoptero.Cell("I" + fila).SetValue(item.HORA_TSO_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaHelicoptero.Cell("J" + fila).SetValue(item.HORA_TSO_CICLO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaHelicoptero.Column(1).AdjustToContents();
                HojaHelicoptero.Column(2).AdjustToContents();
                HojaHelicoptero.Column(3).AdjustToContents();
                HojaHelicoptero.Column(4).AdjustToContents();
                HojaHelicoptero.Column(5).AdjustToContents();
                HojaHelicoptero.Column(6).AdjustToContents();
                HojaHelicoptero.Column(7).AdjustToContents();
                HojaHelicoptero.Column(8).AdjustToContents();
                HojaHelicoptero.Column(9).AdjustToContents();
                HojaHelicoptero.Column(10).AdjustToContents();

                var HojaComponente = HojaExcel.Worksheets.Worksheet(6);

                fila = 3;

                HojaComponente.Cell("A" + fila).SetValue("DATOS NATURALEZA DE LA FALLA - COMPONENTE");
                HojaComponente.Range("A" + fila + ":K" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaComponente.Row(fila).Height = 60;

                HojaComponente.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaComponente.Cell("B" + fila).SetValue("CÓDIGO ATA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaComponente.Cell("C" + fila).SetValue("SISTEMA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaComponente.Cell("D" + fila).SetValue("NOMBRE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaComponente.Cell("E" + fila).SetValue("FABRICANTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaComponente.Cell("F" + fila).SetValue("MODELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaComponente.Cell("G" + fila).SetValue("NÚMERO SERIE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaComponente.Cell("H" + fila).SetValue("NÚMERO PARTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaComponente.Cell("I" + fila).SetValue("TSN (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaComponente.Cell("J" + fila).SetValue("TSO (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaComponente.Cell("K" + fila).SetValue("ESTADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_COMPONENTE_FALLA_NO)
                {
                    ++fila;
                    HojaComponente.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaComponente.Cell("B" + fila).SetValue(item.CODIGO_ATA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaComponente.Cell("C" + fila).SetValue(item.SISTEMA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaComponente.Cell("D" + fila).SetValue(item.NOMBRE)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaComponente.Cell("E" + fila).SetValue(item.FABRICANTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaComponente.Cell("F" + fila).SetValue(item.MODELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaComponente.Cell("G" + fila).SetValue(item.NUMERO_SERIE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaComponente.Cell("H" + fila).SetValue(item.NUMERO_PARTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaComponente.Cell("I" + fila).SetValue(item.HORA_TSN_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaComponente.Cell("J" + fila).SetValue(item.HORA_TSO_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaComponente.Cell("K" + fila).SetValue(item.DESC_PARTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaComponente.Column(1).AdjustToContents();
                HojaComponente.Column(2).AdjustToContents();
                HojaComponente.Column(3).AdjustToContents();
                HojaComponente.Column(4).AdjustToContents();
                HojaComponente.Column(5).AdjustToContents();
                HojaComponente.Column(6).AdjustToContents();
                HojaComponente.Column(7).AdjustToContents();
                HojaComponente.Column(8).AdjustToContents();
                HojaComponente.Column(9).AdjustToContents();
                HojaComponente.Column(10).AdjustToContents();

                var HojaCorrectivo = HojaExcel.Worksheets.Worksheet(7);

                fila = 3;

                HojaCorrectivo.Cell("A" + fila).SetValue("DATOS CORRECTIVO");
                HojaCorrectivo.Range("A" + fila + ":I" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaCorrectivo.Row(fila).Height = 60;

                HojaCorrectivo.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCorrectivo.Cell("B" + fila).SetValue("REALIZO ACCION CORRECTIVA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCorrectivo.Cell("C" + fila).SetValue("NOMBRE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCorrectivo.Cell("D" + fila).SetValue("TIPO LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCorrectivo.Cell("E" + fila).SetValue("NRO LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCorrectivo.Cell("F" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCorrectivo.Cell("G" + fila).SetValue("CERTIFICADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCorrectivo.Cell("H" + fila).SetValue("DOC. REFERENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCorrectivo.Cell("I" + fila).SetValue("OBSERVACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_ACCION_CORRECTIVA_NO)
                {
                    ++fila;
                    HojaCorrectivo.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCorrectivo.Cell("B" + fila).SetValue(item.DESC_CARGO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCorrectivo.Cell("C" + fila).SetValue(item.NOMBRE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCorrectivo.Cell("D" + fila).SetValue(item.DESC_TIPO_LICENCIA)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCorrectivo.Cell("E" + fila).SetValue(item.NRO_LICENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCorrectivo.Cell("F" + fila).SetValue(item.DESC_RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCorrectivo.Cell("G" + fila).SetValue(item.CERTIFICADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCorrectivo.Cell("H" + fila).SetValue(item.DOCUMENTO_REFERENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCorrectivo.Cell("I" + fila).SetValue(item.OBS_CORRECTIVA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                }

                HojaCorrectivo.Column(1).AdjustToContents();
                HojaCorrectivo.Column(2).AdjustToContents();
                HojaCorrectivo.Column(3).AdjustToContents();
                HojaCorrectivo.Column(4).AdjustToContents();
                HojaCorrectivo.Column(5).AdjustToContents();
                HojaCorrectivo.Column(6).AdjustToContents();
                HojaCorrectivo.Column(7).AdjustToContents();
                HojaCorrectivo.Column(8).AdjustToContents();
                HojaCorrectivo.Column(9).AdjustToContents();
                HojaCorrectivo.Column(10).AdjustToContents();

                var HojaCompCorrectivo = HojaExcel.Worksheets.Worksheet(8);

                fila = 3;

                HojaCompCorrectivo.Cell("A" + fila).SetValue("DATOS COMPONENTE CORRECTIVO");
                HojaCompCorrectivo.Range("A" + fila + ":I" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaCompCorrectivo.Row(fila).Height = 60;

                HojaCompCorrectivo.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCompCorrectivo.Cell("B" + fila).SetValue("NOMBRE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCompCorrectivo.Cell("C" + fila).SetValue("FABRICANTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCompCorrectivo.Cell("D" + fila).SetValue("MODELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCompCorrectivo.Cell("E" + fila).SetValue("NÚMERO SERIE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCompCorrectivo.Cell("F" + fila).SetValue("NÚMERO PARTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCompCorrectivo.Cell("G" + fila).SetValue("TSN (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCompCorrectivo.Cell("H" + fila).SetValue("TSO (HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaCompCorrectivo.Cell("I" + fila).SetValue("ESTADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GEND_COMPO_CORRECTIVA_NO)
                {
                    ++fila;
                    HojaCompCorrectivo.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCompCorrectivo.Cell("B" + fila).SetValue(item.NOMBRE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCompCorrectivo.Cell("C" + fila).SetValue(item.FABRICANTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCompCorrectivo.Cell("D" + fila).SetValue(item.MODELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCompCorrectivo.Cell("E" + fila).SetValue(item.NUMERO_SERIE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCompCorrectivo.Cell("F" + fila).SetValue(item.NUMERO_PARTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCompCorrectivo.Cell("G" + fila).SetValue(item.HORA_TSN_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCompCorrectivo.Cell("H" + fila).SetValue(item.HORA_TSO_HORA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaCompCorrectivo.Cell("I" + fila).SetValue(item.DESC_PARTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaCompCorrectivo.Column(1).AdjustToContents();
                HojaCompCorrectivo.Column(2).AdjustToContents();
                HojaCompCorrectivo.Column(3).AdjustToContents();
                HojaCompCorrectivo.Column(4).AdjustToContents();
                HojaCompCorrectivo.Column(5).AdjustToContents();
                HojaCompCorrectivo.Column(6).AdjustToContents();
                HojaCompCorrectivo.Column(7).AdjustToContents();
                HojaCompCorrectivo.Column(8).AdjustToContents();
                HojaCompCorrectivo.Column(9).AdjustToContents();
                HojaCompCorrectivo.Column(10).AdjustToContents();

                var HojaDefecto = HojaExcel.Worksheets.Worksheet(9);

                fila = 3;

                HojaDefecto.Cell("A" + fila).SetValue("DATOS DE LA AERONAVE DESPUES DEL DEFECTO");
                HojaDefecto.Range("A" + fila + ":E" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaDefecto.Row(fila).Height = 60;

                HojaDefecto.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaDefecto.Cell("B" + fila).SetValue("CONDICIÓN DE AERONAVEGABILIDAD AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                HojaDefecto.Cell("C" + fila).SetValue("EL EXPLOTADOR INVESTIGA EL SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaDefecto.Cell("D" + fila).SetValue("SE HA COMUNICADO EL SUCESO AL FABRICANTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaDefecto.Cell("E" + fila).SetValue("	SE HA ENVIADO EL COMPONENTE AL FABRICANTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GEND_CONDICION_AERONAVE_NO)
                {
                    ++fila;
                    HojaDefecto.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaDefecto.Cell("B" + fila).SetValue(item.COND_AERONAVE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaDefecto.Cell("C" + fila).SetValue(item.EXP_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaDefecto.Cell("D" + fila).SetValue(item.SUCESO_FABRICANTE)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaDefecto.Cell("E" + fila).SetValue(item.COMPONENTE_FABRICANTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }
                HojaDefecto.Column(1).AdjustToContents();
                HojaDefecto.Column(2).AdjustToContents();
                HojaDefecto.Column(3).AdjustToContents();
                HojaDefecto.Column(4).AdjustToContents();
                HojaDefecto.Column(5).AdjustToContents();
                HojaDefecto.Column(6).AdjustToContents();

                var HojaPreventivo = HojaExcel.Worksheets.Worksheet(10);

                fila = 3;

                HojaPreventivo.Cell("A" + fila).SetValue("DATOS PREVENTIVO");
                HojaPreventivo.Range("A" + fila + ":H" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaPreventivo.Row(fila).Height = 60;

                HojaPreventivo.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaPreventivo.Cell("B" + fila).SetValue("REALIZO ACCION PREVENTIVA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaPreventivo.Cell("C" + fila).SetValue("NOMBRE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaPreventivo.Cell("D" + fila).SetValue("TIPO LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaPreventivo.Cell("E" + fila).SetValue("NRO LICENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaPreventivo.Cell("F" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaPreventivo.Cell("G" + fila).SetValue("CERTIFICADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaPreventivo.Cell("H" + fila).SetValue("OBSERVACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_ACCION_PREVENTIVA_NO)
                {
                    ++fila;
                    HojaPreventivo.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaPreventivo.Cell("B" + fila).SetValue(item.DESC_CARGO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaPreventivo.Cell("C" + fila).SetValue(item.NOMBRE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaPreventivo.Cell("D" + fila).SetValue(item.DESC_TIPO_LICENCIA)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaPreventivo.Cell("E" + fila).SetValue(item.NRO_LICENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaPreventivo.Cell("F" + fila).SetValue(item.DESC_RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaPreventivo.Cell("G" + fila).SetValue(item.CERTIFICADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaPreventivo.Cell("H" + fila).SetValue(item.OBS_PREVENTIVA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                }

                HojaPreventivo.Column(1).AdjustToContents();
                HojaPreventivo.Column(2).AdjustToContents();
                HojaPreventivo.Column(3).AdjustToContents();
                HojaPreventivo.Column(4).AdjustToContents();
                HojaPreventivo.Column(5).AdjustToContents();
                HojaPreventivo.Column(6).AdjustToContents();
                HojaPreventivo.Column(7).AdjustToContents();
                HojaPreventivo.Column(8).AdjustToContents();
                HojaPreventivo.Column(9).AdjustToContents();

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaSuceso.AddPicture(ms_image)
                    .MoveTo(HojaSuceso.Cell("A1").Address)
                    .Scale(0.7);

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

        [UserSystem]
        public ActionResult DescargarNotificacionIbis(int Id_Persona_Juridica = 0, int Id_Tipo_Suceso = 0, string str_fec_ini = "", string str_fec_fin = "", bool tiporeporte = false)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Notificaciones IBIS";

            try
            {
                T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                o_Suceso = new T_GENM_SUCESO_NO_LN().prd_rpt_suceso_ibis(Id_Persona_Juridica, Id_Tipo_Suceso, str_fec_ini, str_fec_fin, tiporeporte);

                //PONEMOS EL NOMBRE DE LA HOJA
                foreach (var wsNum in Enumerable.Range(1, 8))
                {
                    var Nombre_Hoja = DataUtil.ObjectToIntTryParse(wsNum) == 1 ? "Datos Suceso"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 2 ? "Datos Fauna"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 3 ? "Datos Afectación"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 4 ? "Datos Aeronave"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 5 ? "Datos Motor"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 6 ? "Datos Impacto"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 7 ? "Datos Naturaleza Vuelo" : "Datos Ambientales"))))));

                    var ws = HojaExcel.Worksheets.Add(Nombre_Hoja.ToString());
                }

                //Datos Suceso
                var HojaSuceso = HojaExcel.Worksheets.Worksheet(1);
                var fila = 3;


                HojaSuceso.Cell("A" + fila).SetValue("DATOS DEL SUCESO");
                HojaSuceso.Range("A" + fila + ":H" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaSuceso.Row(fila).Height = 60;

                HojaSuceso.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("B" + fila).SetValue("TIPO SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("C" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("D" + fila).SetValue("FECHA IMPACTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("E" + fila).SetValue("HORA UTC").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("F" + fila).SetValue("AERODROMO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("G" + fila).SetValue("DESCRIPCIÓN SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("H" + fila).SetValue("OBSERVACIÓN ADICIONAL").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in o_Suceso.l_T_GENM_SUCESO_NO)
                {
                    ++fila;
                    HojaSuceso.Cell("A" + fila).SetValue(item.NUMERO_GENERADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("B" + fila).SetValue(item.DESC_TIPO_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("C" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("D" + fila).SetValue(item.XFECHA_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("E" + fila).SetValue(item.HORA_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("F" + fila).SetValue(item.LUGAR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("G" + fila).SetValue(item.OBS_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaSuceso.Cell("H" + fila).SetValue(item.OBS_ADICIONAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaSuceso.Column(1).AdjustToContents();
                HojaSuceso.Column(2).AdjustToContents();
                HojaSuceso.Column(3).AdjustToContents();
                HojaSuceso.Column(4).AdjustToContents();
                HojaSuceso.Column(5).AdjustToContents();
                HojaSuceso.Column(6).AdjustToContents();
                HojaSuceso.Column(7).AdjustToContents();
                HojaSuceso.Column(8).AdjustToContents();
                HojaSuceso.Column(9).AdjustToContents();

                var HojaFauna = HojaExcel.Worksheets.Worksheet(2);

                fila = 3;

                HojaFauna.Cell("A" + fila).SetValue("DATOS RELATIVOS A LA FAUNA");
                HojaFauna.Range("A" + fila + ":E" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaFauna.Row(fila).Height = 60;

                HojaFauna.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaFauna.Cell("B" + fila).SetValue("NOMBRE COMÚN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaFauna.Cell("C" + fila).SetValue("TAMAÑO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaFauna.Cell("D" + fila).SetValue("AVES OBSERVADAS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaFauna.Cell("E" + fila).SetValue("AVES GOLPEADAS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in o_Suceso.l_T_GENM_DATOS_AVES_NO)
                {
                    ++fila;
                    HojaFauna.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaFauna.Cell("B" + fila).SetValue(item.NOMBRE_ESPECIE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaFauna.Cell("C" + fila).SetValue(item.DESC_TAMANO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaFauna.Cell("D" + fila).SetValue(item.DESC_AVE_OBSERVADA)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaFauna.Cell("E" + fila).SetValue(item.DESC_AVE_GOLPEADA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaFauna.Column(1).AdjustToContents();
                HojaFauna.Column(2).AdjustToContents();
                HojaFauna.Column(3).AdjustToContents();
                HojaFauna.Column(4).AdjustToContents();
                HojaFauna.Column(5).AdjustToContents();

                var HojaAfectacion = HojaExcel.Worksheets.Worksheet(3);

                fila = 3;

                HojaAfectacion.Cell("A" + fila).SetValue("DATOS AFECTACIÓN");
                HojaAfectacion.Range("A" + fila + ":D" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAfectacion.Row(fila).Height = 60;

                HojaAfectacion.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAfectacion.Cell("B" + fila).SetValue("PARTE AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAfectacion.Cell("C" + fila).SetValue("TRIPULACIÓN NOTIFICADA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAfectacion.Cell("D" + fila).SetValue("CONSECUENCIA VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in o_Suceso.l_T_GENM_AFECTACION)
                {
                    ++fila;
                    HojaAfectacion.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAfectacion.Cell("B" + fila).SetValue(item.DESC_PARTE_AERONAVE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAfectacion.Cell("C" + fila).SetValue(item.DESC_TRIPULACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAfectacion.Cell("D" + fila).SetValue(item.DESC_CONSENCUENCIA)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaAfectacion.Column(1).AdjustToContents();
                HojaAfectacion.Column(2).AdjustToContents();
                HojaAfectacion.Column(3).AdjustToContents();
                HojaAfectacion.Column(4).AdjustToContents();
                HojaAfectacion.Column(5).AdjustToContents();

                var HojaAeronave = HojaExcel.Worksheets.Worksheet(4);

                fila = 3;

                HojaAeronave.Cell("A" + fila).SetValue("DATOS BÁSICO");
                HojaAeronave.Range("A" + fila + ":G" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAeronave.Row(fila).Height = 60;

                HojaAeronave.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("B" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("C" + fila).SetValue("MARCA AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("D" + fila).SetValue("TIPO AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("E" + fila).SetValue("SERIE AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("F" + fila).SetValue("AERODROMO ORIGEN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("G" + fila).SetValue("AERODROMO ARRIBO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in o_Suceso.l_T_GENM_DATOS_BASICO_NO)
                {
                    ++fila;
                    HojaAeronave.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("B" + fila).SetValue(item.MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("C" + fila).SetValue(item.DESC_FABRICANTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("D" + fila).SetValue(item.DESC_MODELO)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("E" + fila).SetValue(item.NRO_SERIE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("F" + fila).SetValue(item.DESC_AERODROMO_ORIGEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAeronave.Cell("G" + fila).SetValue(item.DESC_AERODROMO_DESTINO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaAeronave.Column(1).AdjustToContents();
                HojaAeronave.Column(2).AdjustToContents();
                HojaAeronave.Column(3).AdjustToContents();
                HojaAeronave.Column(4).AdjustToContents();
                HojaAeronave.Column(5).AdjustToContents();
                HojaAeronave.Column(6).AdjustToContents();
                HojaAeronave.Column(7).AdjustToContents();

                var HojaMotor = HojaExcel.Worksheets.Worksheet(5);

                fila = 3;

                HojaMotor.Cell("A" + fila).SetValue("DATOS MOTOR");
                HojaMotor.Range("A" + fila + ":E" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaMotor.Row(fila).Height = 60;

                HojaMotor.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("B" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                HojaMotor.Cell("C" + fila).SetValue("MARCA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaMotor.Cell("D" + fila).SetValue("MODELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in o_Suceso.l_T_GENM_DATOS_MOTOR_NO)
                {
                    ++fila;
                    HojaMotor.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("B" + fila).SetValue(item.MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                    HojaMotor.Cell("C" + fila).SetValue(item.DESC_FABRICANTE_MOT)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaMotor.Cell("D" + fila).SetValue(item.DESC_MODELO_MOT)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaMotor.Column(1).AdjustToContents();
                HojaMotor.Column(2).AdjustToContents();
                HojaMotor.Column(3).AdjustToContents();
                HojaMotor.Column(4).AdjustToContents();
                HojaMotor.Column(5).AdjustToContents();


                var HojaImpacto = HojaExcel.Worksheets.Worksheet(6);

                fila = 3;

                HojaImpacto.Cell("A" + fila).SetValue("DATOS IMPACTO");
                HojaImpacto.Range("A" + fila + ":F" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaImpacto.Row(fila).Height = 60;

                HojaImpacto.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaImpacto.Cell("B" + fila).SetValue("FASE VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaImpacto.Cell("C" + fila).SetValue("ALTURA AGL").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaImpacto.Cell("D" + fila).SetValue("PISTA UTILIZADA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaImpacto.Cell("E" + fila).SetValue("RUMBO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaImpacto.Cell("F" + fila).SetValue("VELOCIDAD INDICADA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in o_Suceso.l_T_GENM_DATOS_BASICO_NO)
                {
                    ++fila;
                    HojaImpacto.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaImpacto.Cell("B" + fila).SetValue(item.DESC_FASE_VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaImpacto.Cell("C" + fila).SetValue(item.NIVEL_VUELO_ALTITUD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaImpacto.Cell("D" + fila).SetValue(item.PISTA_UTILIZADA)
                                 .Style
                                 .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                 .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                 .Font.SetBold(true)
                                 .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaImpacto.Cell("E" + fila).SetValue(item.RUMBO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaImpacto.Cell("F" + fila).SetValue(item.IAS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaImpacto.Column(1).AdjustToContents();
                HojaImpacto.Column(2).AdjustToContents();
                HojaImpacto.Column(3).AdjustToContents();
                HojaImpacto.Column(4).AdjustToContents();
                HojaImpacto.Column(5).AdjustToContents();
                HojaImpacto.Column(6).AdjustToContents();

                var HojaNaturaleza = HojaExcel.Worksheets.Worksheet(7);

                fila = 4;

                HojaNaturaleza.Cell("A" + fila).SetValue("DATOS NATURALEZA DE LA FALLA");
                HojaNaturaleza.Range("A" + fila + ":D" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaNaturaleza.Row(fila).Height = 60;

                HojaNaturaleza.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaNaturaleza.Cell("B" + fila).SetValue("NATURALEZA VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaNaturaleza.Cell("C" + fila).SetValue("PASAJERO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaNaturaleza.Cell("D" + fila).SetValue("TRIPULANTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in o_Suceso.l_T_GENM_DATOS_BASICO_NO)
                {
                    ++fila;
                    HojaNaturaleza.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaNaturaleza.Cell("B" + fila).SetValue(item.DESC_NATURALEZA_VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaNaturaleza.Cell("C" + fila).SetValue(item.NRO_PASAJERO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaNaturaleza.Cell("D" + fila).SetValue(item.NRO_TRIPULANTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                HojaNaturaleza.Column(1).AdjustToContents();
                HojaNaturaleza.Column(2).AdjustToContents();
                HojaNaturaleza.Column(3).AdjustToContents();
                HojaNaturaleza.Column(4).AdjustToContents();

                var HojaAmbiental = HojaExcel.Worksheets.Worksheet(8);

                fila = 3;

                HojaAmbiental.Cell("A" + fila).SetValue("DATOS AMBIENTALES");
                HojaAmbiental.Range("A" + fila + ":O" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAmbiental.Row(fila).Height = 60;

                HojaAmbiental.Cell("A" + fila).SetValue("COD SUCESO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //Datos Ambientales
                HojaAmbiental.Cell("B" + fila).SetValue("DIRECCION VIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("C" + fila).SetValue("VELOCIDAD VIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("D" + fila).SetValue("TIPO NUBOSIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("E" + fila).SetValue("ALTITUD NUBE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("F" + fila).SetValue("TIPO PRECIPITACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("G" + fila).SetValue("TIPO INTENSIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("H" + fila).SetValue("ESTADO PISTA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("I" + fila).SetValue("VISIBILIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("J" + fila).SetValue("TEMPERATURA EXTERIOR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);



                foreach (var item in o_Suceso.l_T_GENM_DATOS_AMBIENTALES_NO)
                {
                    ++fila;
                    HojaAmbiental.Cell("A" + fila).SetValue(item.COD_SUCESO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAmbiental.Cell("B" + fila).SetValue(item.DIRECCION_AMB)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAmbiental.Cell("C" + fila).SetValue(item.VELOCIDAD_AMB)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAmbiental.Cell("D" + fila).SetValue(item.DESC_TIPO_NUBE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAmbiental.Cell("E" + fila).SetValue(item.ALTITUD_AMB)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAmbiental.Cell("F" + fila).SetValue(item.DESC_TIPO_PREIPITACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAmbiental.Cell("G" + fila).SetValue(item.DESC_TIPO_INTENSIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAmbiental.Cell("H" + fila).SetValue(item.DESC_ESTADO_PISTA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAmbiental.Cell("I" + fila).SetValue(item.VISIBILIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaAmbiental.Cell("J" + fila).SetValue(item.TEMPERATURA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                }

                HojaAmbiental.Column(1).AdjustToContents();
                HojaAmbiental.Column(2).AdjustToContents();
                HojaAmbiental.Column(3).AdjustToContents();
                HojaAmbiental.Column(4).AdjustToContents();
                HojaAmbiental.Column(5).AdjustToContents();
                HojaAmbiental.Column(6).AdjustToContents();
                HojaAmbiental.Column(7).AdjustToContents();
                HojaAmbiental.Column(8).AdjustToContents();
                HojaAmbiental.Column(9).AdjustToContents();
                HojaAmbiental.Column(10).AdjustToContents();
                HojaAmbiental.Column(11).AdjustToContents();
                HojaAmbiental.Column(12).AdjustToContents();
                HojaAmbiental.Column(13).AdjustToContents();
                HojaAmbiental.Column(14).AdjustToContents();
                HojaAmbiental.Column(15).AdjustToContents();
                HojaAmbiental.Column(16).AdjustToContents();

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaSuceso.AddPicture(ms_image)
                    .MoveTo(HojaSuceso.Cell("A1").Address)
                    .Scale(0.7);

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

        [UserSystemAttribute]
        public ActionResult IndexLiderOps()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_I, 1);

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_I).FirstOrDefault().DESCRIPCION;
            o_Suceso.ID_TIPO_SUCESO_NO = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_I).FirstOrDefault().ID_TIPO_SUCESO_NO;


            return View("IndexLiderOps", o_Suceso);
        }

        [UserSystemAttribute]
        public ActionResult IndexLiderAga()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_IV, 1);

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_IV).FirstOrDefault().DESCRIPCION;
            o_Suceso.ID_TIPO_SUCESO_NO = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_IV).FirstOrDefault().ID_TIPO_SUCESO_NO;

            return View("IndexLiderAga", o_Suceso);
        }

        [UserSystemAttribute]
        public ActionResult IndexLiderIDS()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_II, 1);

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_II).FirstOrDefault().DESCRIPCION;
            o_Suceso.ID_TIPO_SUCESO_NO = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_II).FirstOrDefault().ID_TIPO_SUCESO_NO;

            return View("IndexLiderIDS", o_Suceso);
        }

        [UserSystemAttribute]
        public ActionResult IndexLiderIbis()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_V, 1);

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_V).FirstOrDefault().DESCRIPCION;
            o_Suceso.ID_TIPO_SUCESO_NO = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_V).FirstOrDefault().ID_TIPO_SUCESO_NO;

            return View("IndexLiderIbis", o_Suceso);
        }

        [UserSystemAttribute]
        public ActionResult IndexLiderNav()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            ViewBag.PersonaJuridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_III, 1);

            ViewBag.Tipo_Suceso = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_III).FirstOrDefault().DESCRIPCION;
            o_Suceso.ID_TIPO_SUCESO_NO = new T_MAE_TIPO_SUCESO_NO_LN().prd_listar_tipo_suceso().Where(p => p.ID_TIPO_SUCESO_NO == (int)EnumNotificacionObligatoria.NO_TIPO_III).FirstOrDefault().ID_TIPO_SUCESO_NO;

            return View("IndexLiderNav", o_Suceso);
        }

        [UserSystem]
        public ActionResult DownloadDocumento(string Index = "", int In_Tipo_Suceso = 0)
        {
            byte[] ArrayReporte = ReportArray(Index, In_Tipo_Suceso);

            if (ArrayReporte != null)
            {

                Response.Clear();
                MemoryStream ms = new MemoryStream(ArrayReporte);
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=RptSuceso.pdf");
                Response.Buffer = true;
                ms.WriteTo(Response.OutputStream);
                Response.End();

                return new FileStreamResult(Response.OutputStream, "application/pdf");
            }
            else
            {
                return HttpNotFound();
            }

        }

        private byte[] ReportArray(string Index, int In_Tipo_Suceso)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            string namerpt = "";

            switch (In_Tipo_Suceso)
            {
                case (int)EnumNotificacionObligatoria.NO_TIPO_I:
                    namerpt = "SSP/rptSucesoOps.rdl";
                    break;
                case (int)EnumNotificacionObligatoria.NO_TIPO_II:
                    namerpt = "SSP/rptSucesoIds.rdl";
                    break;
                case (int)EnumNotificacionObligatoria.NO_TIPO_III:
                    namerpt = "SSP/rptSucesoNav.rdl";
                    break;
                case (int)EnumNotificacionObligatoria.NO_TIPO_IV:
                    namerpt = "SSP/rptSucesoAga.rdl";
                    break;
                case (int)EnumNotificacionObligatoria.NO_TIPO_V:
                    namerpt = "SSP/rptSucesoibis.rdl";
                    break;
                default:
                    // Manejar un valor no esperado si es necesario
                    break;
            }

            try
            {
                beReporte.NOMBRE_REPORTE = namerpt;
                beReporte.RUTA_REPORTE = "";
                string Id_Index = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SUCESO", Str_Value = Id_Index });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

    }
}
