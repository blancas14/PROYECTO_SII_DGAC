using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class BandejaOnlineRPASController : baseController
    {
        string _ASUNTO_NOTIF = "SOLICITUD DE REGISTRO RPAS - DGAC";
        //
        // GET: /BandejaOnlineRPAS/
        [UserSystem]
        public ActionResult Index()
        {
            List<int> lTipoDoc = new List<int>();
            lTipoDoc.Add((int)EnumTipoDocumento.RUC);
            lTipoDoc.Add((int)EnumTipoDocumento.DNI);
            lTipoDoc.Add((int)EnumTipoDocumento.CE);
            lTipoDoc.Add((int)EnumTipoDocumento.PASAPORTE);

            ViewBag.LTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("",1,999).Where(x=>lTipoDoc.Contains(x.ID_TIPO_DOCUMENTO)).ToList();

            List<BEEvent> LTipoPractica = new List<BEEvent>();
            LTipoPractica.Add(new BEEvent(){
                id = (int)EnumTipoPracticaRPAS.AERODEPORTIVA,
                title = "Práctica Aerodeportiva o Recreativa"
            });
            LTipoPractica.Add(new BEEvent(){
                id = (int)EnumTipoPracticaRPAS.OTRO,
                title = "Otro distinto a la practica aerodeportiva o recreativa"
            });

            ViewBag.LTipoPractica = LTipoPractica;

            return View();
        }
        [UserSystem]
        public ActionResult ListarSolicitudOnline(T_GEND_SOLICITUD_RPAS solicitud, int page = 0, int pageSize = 10)
        {
            List<T_GEND_SOLICITUD_RPAS> l_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS_LN().PRD_PAGINA_SOLICITUD_RPAS(solicitud,page, pageSize);

            pageSize = l_GEND_SOLICITUD_RPAS.Count == 0 ? 0 : l_GEND_SOLICITUD_RPAS[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_SOLICITUD_RPAS }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult IndexCalendario()
        {
            T_GEND_SOLICITUD_RPAS objSolicitud = new T_GEND_SOLICITUD_RPAS();

            return PartialView(objSolicitud);
        }
        [UserSystem]
        public ActionResult CalendarioSolicitud(string FEC_REG = "")
        {
            T_GEND_SOLICITUD_RPAS o_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS();
            o_GEND_SOLICITUD_RPAS.FEC_SOLICITUD = Variables.FechaHoy;
            o_GEND_SOLICITUD_RPAS.DESC_ANO = Variables.FechaHoy.ToString("yyyy");
            o_GEND_SOLICITUD_RPAS.ID_MES =Variables.FechaHoy.ToString("MM");
            return PartialView(o_GEND_SOLICITUD_RPAS);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetSolicitudes(string XFEC_REG = "")
        {
            string _ano = Convert.ToDateTime(XFEC_REG).Year.ToString();
            string _mes = Convert.ToDateTime(XFEC_REG).Month.ToString();

            List<T_GEND_SOLICITUD_RPAS> lSolicitud = new T_GEND_SOLICITUD_RPAS_LN().PRD_SELECT_SOLICITUD_POR_MES(_ano, _mes);
            return Json(lSolicitud, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult DetalleSolicitud(string XCONT_SOLICITUD)
        {
            T_GEND_SOLICITUD_RPAS o_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS_LN().PRD_MSOLICITUD_RPAS(XCONT_SOLICITUD);

            return Json(new {DATA = o_GEND_SOLICITUD_RPAS }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult Solicitud(string XCONT_SOLICITUD)
        {
            T_GEND_SOLICITUD_RPAS o_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS();
            o_GEND_SOLICITUD_RPAS.XCONT_SOLICITUD = XCONT_SOLICITUD;
            o_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS_LN().PRD_MSOLICITUD_RPAS(o_GEND_SOLICITUD_RPAS.XCONT_SOLICITUD);
            return View(o_GEND_SOLICITUD_RPAS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerSolicitudRpt(string XCONT_SOLICITUD)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Tramite_Online/RptSolicitudRPAS.rdl";
                beReporte.RUTA_REPORTE = "";
                string _CONT_SOLICITUD = CShrapEncryption.DecryptString(XCONT_SOLICITUD, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_CONT_SOLICITUD", Str_Value = _CONT_SOLICITUD });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");

            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = Convert.ToBase64String(beReporte.REPORTE),
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerHSolicitudRpt(string XID_SOLICITUD_RPAS)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Tramite_Online/RpthSolicitudRPAS.rdl";
                beReporte.RUTA_REPORTE = "";
                string _CONT_SOLICITUD = CShrapEncryption.DecryptString(XID_SOLICITUD_RPAS, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_SOLICITUD", Str_Value = _CONT_SOLICITUD });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");

            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = Convert.ToBase64String(beReporte.REPORTE),
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult Notificar(string XCONT_SOLICITUD)
        {
            T_GENM_NOTIF_SOL_RPAS objNotificacion = new T_GENM_NOTIF_SOL_RPAS();

            T_GEND_SOLICITUD_RPAS o_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS_LN().PRD_MSOLICITUD_RPAS(XCONT_SOLICITUD);
            List<T_GENM_PERSONA_NATURAL> L_SOLICITANTE = new List<T_GENM_PERSONA_NATURAL>();
            L_SOLICITANTE.Add(new T_GENM_PERSONA_NATURAL(){
            CORREO = o_GEND_SOLICITUD_RPAS.CORREO
            });
            ViewBag.L_CorreoSolicitante = L_SOLICITANTE;
            ViewBag.Correo = WebConfigurationManager.AppSettings["CorreoCopiaRPAS"];
            ViewBag.Asunto = _ASUNTO_NOTIF;

            //ESTADO DE LA SOLICITUD COMPROMETIDA
            List<int> _estado_list = new List<int>();
            _estado_list.Add((int)EnumNotificacionRPAS.APROBADO);
            _estado_list.Add((int)EnumNotificacionRPAS.DESAPROBADO);
            

            //ESTADO DE LA SOLICITUD NO COMPROMETIDA
            List<int> _estado_com = new List<int>();
            _estado_com.Add((int)EnumNotificacionRPAS.DESAPROBADO);
            _estado_com.Add((int)EnumNotificacionRPAS.SOLICITAR_MODIFICACION);

            List<T_MAE_ESTADO_SOLICITUD_RPAS> l_estado = new T_MAE_ESTADO_SOLICITUD_RPAS_LN().PRD_PAG_ESTADO_RPAS("", 1, 99);

            if(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GEND_SOLICITUD_RPAS.XID_ESTADO_SOLICITUD, VariablesWeb.AuthKey)) == (int)EnumNotificacionRPAS.DESAPROBADO){
                ViewBag.l_Estado = l_estado.Where(x => x.ID_ESTADO_SOLICITUD_RPAS == (int)EnumNotificacionRPAS.DESAPROBADO);
            }
            else
            {
                if (o_GEND_SOLICITUD_RPAS.ID_INFORME_LISTA_EVA_RPAS == 0)
                    ViewBag.l_Estado = l_estado.Where(x => _estado_com.Contains(x.ID_ESTADO_SOLICITUD_RPAS));
                else
                {
                    _estado_com.Add(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GEND_SOLICITUD_RPAS.XID_ESTADO_SOLICITUD, VariablesWeb.AuthKey)));
                    ViewBag.l_Estado = l_estado.Where(x => _estado_com.Contains(x.ID_ESTADO_SOLICITUD_RPAS));
                }
            }

            //SI EL OFICIO ESTA EMITIDO
            if (o_GEND_SOLICITUD_RPAS.XID_ESTADO_SOLICITUD.Equals(CShrapEncryption.EncryptString(((int)EnumNotificacionRPAS.OFICIO_EMITIDO).ToString(), VariablesWeb.AuthKey)))
                ViewBag.Flg_Oficio_Emitido = true;
            else
                ViewBag.Flg_Oficio_Emitido = false;


            objNotificacion.XCONT_SOLICITUD = o_GEND_SOLICITUD_RPAS.XCONT_SOLICITUD;
            objNotificacion.XID_SOLICITUD_RPAS = o_GEND_SOLICITUD_RPAS.XID_SOLICITUD_RPAS;
            objNotificacion.XID_ESTADO_SOLICITUD = o_GEND_SOLICITUD_RPAS.XID_ESTADO_SOLICITUD;
            //objNotificacion.XID_SOLICITUD_RPAS_INI = o_GEND_SOLICITUD_RPAS.XID_SOLICITUD_RPAS_INI;

            return PartialView("_Notificar", objNotificacion);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetNotificaciones(string XCONT_SOLICITUD)
        {
            var Notificaciones = new T_GENM_NOTIF_SOL_RPAS_LN().PRD_SELECT_NOTIFICACION_RPAS(XCONT_SOLICITUD);

            return Json(new { data = Notificaciones }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult HNotificacion(string XCONT_SOLICITUD)
        {
            T_GEND_SOLICITUD_RPAS obj = new T_GEND_SOLICITUD_RPAS();
            obj.XCONT_SOLICITUD = XCONT_SOLICITUD;

            List<T_MAE_ESTADO_SOLICITUD_RPAS> l_estado = new T_MAE_ESTADO_SOLICITUD_RPAS_LN().PRD_PAG_ESTADO_RPAS("", 1, 99);
            obj.l_estado = l_estado;
            return PartialView("_HNotificacion",obj);
        }

        [UserSystem]
        public ActionResult DNotificacion(string XCONT_SOLICITUD, string XID_NOTIF_SOL_RPAS)
        {
            T_GEND_SOLICITUD_RPAS obj = new T_GEND_SOLICITUD_RPAS();
            obj.XCONT_SOLICITUD = XCONT_SOLICITUD;

            obj.objNotificacion = new T_GENM_NOTIF_SOL_RPAS_LN().PRD_MSELECT_NOTIFICACION_RPAS(XID_NOTIF_SOL_RPAS);

            List<T_MAE_ESTADO_SOLICITUD_RPAS> l_estado = new T_MAE_ESTADO_SOLICITUD_RPAS_LN().PRD_PAG_ESTADO_RPAS("", 1, 99);
            obj.l_estado = l_estado;
            return PartialView("_DNotificacion", obj);
        }

        [UserSystem]
        public ActionResult Documento(string XID_SOLICITUD_RPAS)
        {
            List<T_GENM_DOCUMENTACION_RPAS> L_Documentacion = new T_GENM_DOCUMENTACION_RPAS_LN().PRD_HSELEC_DOCUMENTACION(XID_SOLICITUD_RPAS);
            T_GEND_SOLICITUD_RPAS obj_Solicitud = new T_GEND_SOLICITUD_RPAS();
            obj_Solicitud.L_Documentacion = L_Documentacion;
            return PartialView("_Documento", obj_Solicitud);
        }

        [UserSystem]
        public ActionResult DownloadDoc(string DESC_FILE)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDocumentosRPAS"];

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + carpeta;

                Ruta_Documento = Ruta_Documento + @"\" + DESC_FILE;
                string contentType = MimeMapping.GetMimeMapping(DESC_FILE);
                return File(Ruta_Documento, contentType);
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
            
        }


        private bool ValidaSendNotificacion(HttpPostedFileBase File)
        {
            ModelState.Clear();

            //if (DataUtil.ObjectToInt32(o_T_GENM_NOTIF_SOL_RPAS.XID_ESTADO_SOLICITUD_RPAS) == (int)EnumNotificacionRPAS.DESAPROBADO)
            if (File != null)
            {
                if (!File.ContentType.Equals("application/pdf")) ModelState.AddModelError("FileAdjunto", "Solo estan permitidos archivos con formato .pdf");
                if (File.ContentLength > 375000) ModelState.AddModelError("FileAdjunto", "solo debe adjuntar archivos menores a 3 MB");
            }
            
            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SendNotification(T_GENM_NOTIF_SOL_RPAS o_T_GENM_NOTIF_SOL_RPAS, List<string> l_Para_Correo, List<string> l_CC_Correo, HttpPostedFileBase File)
        {
            StringBuilder message_success = new StringBuilder();

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            StringBuilder _Obs_RPAS = new StringBuilder();

            StringBuilder Cuerpo_URL = new StringBuilder();

            try
            {
                string message_informe = string.Empty;
                string ruta_informe = string.Empty;
                string nombre_informe = string.Empty;

                if (ValidaSendNotificacion(File))
                {
                    //DETALLE DE LA SOLICITUD
                    T_GEND_SOLICITUD_RPAS o_GEND_SOLICITUD_RPAS = new T_GEND_SOLICITUD_RPAS_LN().PRD_MSOLICITUD_RPAS(o_T_GENM_NOTIF_SOL_RPAS.XCONT_SOLICITUD);

                    if (o_GEND_SOLICITUD_RPAS.ID_INFORME_LISTA_EVA_RPAS == 0 && DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GEND_SOLICITUD_RPAS.XID_ESTADO_SOLICITUD, VariablesWeb.AuthKey)) == (int)EnumNotificacionRPAS.APROBADO)
                    {
                        message_success.Append("<div class='row'>");
                        message_success.Append("<div class='col-md-12' align='center'>");
                        message_success.Append("<span class='fa fa-info-circle fa-3x'></span>");
                        message_success.Append("<div>");
                        message_success.Append("<div class='col-md-12'");
                        message_success.Append("<p><br>No podemos aprobar la solicitud, porque aún no se tiene asociado una lista de verificación. Genere su  lista de verificación</p>");
                        message_success.Append("<div>");
                        message_success.Append("<div>");
                    }
                    else
                    {

                        //agregamos El archivo adjunto en caso de estado DESAPROBADO
                        if (DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_GENM_NOTIF_SOL_RPAS.XID_ESTADO_SOLICITUD, VariablesWeb.AuthKey)) == (int)EnumNotificacionRPAS.DESAPROBADO && File!=null)
                            if(_SaveInformeObservacion(File,out message_informe,out nombre_informe, out ruta_informe))
                            {
                                o_T_GENM_NOTIF_SOL_RPAS.FLG_ADJUNTO_INF = true;
                                o_T_GENM_NOTIF_SOL_RPAS.NOM_INFORME = File.FileName;
                                o_T_GENM_NOTIF_SOL_RPAS.NOM_FILE_INFORME = nombre_informe;
                            }
                            else
                            {
                                lista.Add("*", message_informe);
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }



                        string _URL_ACTION = ConfigurationManager.AppSettings["URL_RPAS"].ToString();
                        _URL_ACTION = _URL_ACTION + "/Solicitud/ResolverRPAS?token=" + DataUtil.NullString(o_GEND_SOLICITUD_RPAS.TOKEN).Replace('+', '|');

                        Cuerpo_URL.Append("<p>");
                        Cuerpo_URL.Append("<u><b>Inportante:</b></u><br>");
                        Cuerpo_URL.Append("Para realizar la modificacion solicitada por la autoridad aeronautica, acceda desde <a style='font-weight:600;' href='" + _URL_ACTION + "'>aqui</a>; si tiene inconvenientes para acceder, puede copiar el siguiente enlace en una nueva pestaña de su navegador :<br>" + _URL_ACTION);
                        Cuerpo_URL.Append("</p>");

                        o_T_GENM_NOTIF_SOL_RPAS.XID_HESTADO_SOLICITUD_RPAS = o_GEND_SOLICITUD_RPAS.XID_ESTADO_SOLICITUD;
                        o_T_GENM_NOTIF_SOL_RPAS.FEC_NOTIFICA = Variables.FechaHoy;
                        o_T_GENM_NOTIF_SOL_RPAS.ASUNTO_NOTIF = _ASUNTO_NOTIF;
                        o_T_GENM_NOTIF_SOL_RPAS.FEC_REG = Variables.FechaHoy;
                        o_T_GENM_NOTIF_SOL_RPAS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_GENM_NOTIF_SOL_RPAS.FEC_ACT = Variables.FechaHoy;
                        o_T_GENM_NOTIF_SOL_RPAS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_GENM_NOTIF_SOL_RPAS.ID_USUARIO_NOTIFICA = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_GENM_NOTIF_SOL_RPAS.FLG_ESTADO = true;

                        o_T_GENM_NOTIF_SOL_RPAS.DETALLE_NOTIF = HttpUtility.HtmlDecode(o_T_GENM_NOTIF_SOL_RPAS.DETALLE_NOTIF);

                        if (DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_GENM_NOTIF_SOL_RPAS.XID_ESTADO_SOLICITUD, VariablesWeb.AuthKey)) == (int)EnumNotificacionRPAS.SOLICITAR_MODIFICACION)
                        {
                            o_T_GENM_NOTIF_SOL_RPAS.DETALLE_NOTIF = o_T_GENM_NOTIF_SOL_RPAS.DETALLE_NOTIF.Trim() + Cuerpo_URL.ToString().Trim();
                        }


                        //o_T_GENM_NOTIF_SOL_RPAS.NEW_TOKEN = CShrapEncryption.EncryptText(Variables.FechaHoy.ToString("yyyyMMddhhmmssfff"));

                        //OBTENEMOS CORREO (Para.)
                        foreach (var Para in l_Para_Correo)
                        {
                            o_T_GENM_NOTIF_SOL_RPAS.CORREO_PARA = o_T_GENM_NOTIF_SOL_RPAS.CORREO_PARA + Para + ";";
                        }
                        o_T_GENM_NOTIF_SOL_RPAS.CORREO_PARA = o_T_GENM_NOTIF_SOL_RPAS.CORREO_PARA.Substring(0, o_T_GENM_NOTIF_SOL_RPAS.CORREO_PARA.Length - 1);

                        //OBTENEMOS CORREO (Cc.)
                        foreach (var CC in l_CC_Correo)
                        {
                            o_T_GENM_NOTIF_SOL_RPAS.CORREO_CC = o_T_GENM_NOTIF_SOL_RPAS.CORREO_CC + CC + ";";
                        }
                        o_T_GENM_NOTIF_SOL_RPAS.CORREO_CC = o_T_GENM_NOTIF_SOL_RPAS.CORREO_CC.Substring(0, o_T_GENM_NOTIF_SOL_RPAS.CORREO_CC.Length - 1);

                        //INGRESA NOTIFICACION EN BASE DE DATOS
                        result = new T_GENM_NOTIF_SOL_RPAS_LN().PRD_INSERTA_NOTIF_RPAS(o_T_GENM_NOTIF_SOL_RPAS);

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
                            //ENVIAMOS EL CORREO
                            byte[] ArrayReport = null;
                            byte[] ArrayReportOficio = null;
                            byte[] ArrayReportTarjetaRPAS = null;

                            if (o_T_GENM_NOTIF_SOL_RPAS.FLG_ADJUNTO_NOTIF)
                            {
                                ArrayReport = ReportArraySolicitud_RPAS(o_T_GENM_NOTIF_SOL_RPAS.XCONT_SOLICITUD);
                            }
                            if (o_T_GENM_NOTIF_SOL_RPAS.FLG_ADJUNTO_OFICIO)
                            {
                                ArrayReportOficio = ReportArrayOficio_RPAS(o_T_GENM_NOTIF_SOL_RPAS.XID_SOLICITUD_RPAS_INI);
                            }
                            if(o_T_GENM_NOTIF_SOL_RPAS.FLG_ADJUNTO_RPAS_DIGITAL)
                            {
                                ArrayReportTarjetaRPAS = ReportArrayTarjeta_RPAS(o_T_GENM_NOTIF_SOL_RPAS.XID_SOLICITUD_RPAS_INI);
                            }


                            StringBuilder Asunto = new StringBuilder();
                            StringBuilder Cuerpo = new StringBuilder();

                            CCorreo mail = new CCorreo();

                            StringBuilder Pie = new StringBuilder();
                            Pie.Append("<br><br><img src='" + Variables.LogoMTC_xs + "' /><p align='left'><font size='2px'><strong>Dirección de Certificaciones y Autorizaciones<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                            Cuerpo.Append("<div>");
                            Cuerpo.Append(o_T_GENM_NOTIF_SOL_RPAS.DETALLE_NOTIF.Trim());

                            //if (DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_GENM_NOTIF_SOL_RPAS.XID_ESTADO_SOLICITUD_RPAS, VariablesWeb.AuthKey)) == (int)EnumNotificacionRPAS.SOLICITAR_MODIFICACION)
                            //{
                            //    Cuerpo.Append(Cuerpo_URL.ToString());
                            //}

                            Cuerpo.Append(Pie.ToString());
                            Cuerpo.Append("</div>");

                            Asunto.Append(_ASUNTO_NOTIF);

                            result_correo = mail.EnviarArchivoAdjuntoRPAS(o_T_GENM_NOTIF_SOL_RPAS.CORREO_PARA, o_T_GENM_NOTIF_SOL_RPAS.CORREO_CC, Asunto.ToString(), Cuerpo, "Solicitud.pdf", "", "PDF", ArrayReport, ArrayReportOficio, ArrayReportTarjetaRPAS);

                            if (!(bool)result_correo["flag"])
                            {
                                lista.Add("*", result_correo["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                message_success.Append("<div class='row'>");
                                message_success.Append("<div class='col-md-12' align='center'>");
                                message_success.Append("<span class='fa fa-paper-plane-o fa-3x'></span>");
                                message_success.Append("<div>");
                                message_success.Append("<div class='col-md-12'");
                                message_success.Append("<p><br>" + result["message"].ToString() + "</p>");
                                message_success.Append("<div>");
                                message_success.Append("<div>");
                            }

                        }
                    }
                }
                else
                {
                    return Json(new
                    {
                        rpta = false,
                        errores = Utiles.GetErrorsFromModelState(ModelState),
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
                message = message_success.ToString(),
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystem]
        public bool _SaveInformeObservacion(HttpPostedFileBase File, out string message, out string Nombre_Archivo, out string Ruta)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string _Constancia = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficioRPAS"];

                string Ruta_Documento =
                 @"\\" + server
               + @"\" + _Constancia;

                string _extension = Path.GetExtension(File.FileName);
                string FileName = "DGAC_INF_" + DateTime.Now.ToString("yyyyMMddhhmmss") + _extension;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + FileName;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    File.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un archivo con el mismo nombre.";
                    Nombre_Archivo = "";
                    Ruta = "";
                    return false;
                }

                Nombre_Archivo = FileName;
                Ruta = Ruta_Documento;
                message = "Se guardo el archivo correctamente";

                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo = "";
                Ruta = "";
                return false;
            }
        }

        [UserSystemAttribute]
        public byte[] ReportArraySolicitud_RPAS(string XCONT_SOLICITUD)
        {
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "Tramite_Online/RptSolicitudRPAS.rdl";
                beReporte.RUTA_REPORTE = "";
                string _id_Contador = CShrapEncryption.DecryptString(XCONT_SOLICITUD, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_CONT_SOLICITUD", Str_Value = _id_Contador });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        [UserSystemAttribute]
        public byte[] ReportArrayOficio_RPAS(string XID_SOLICITUD_RPAS_INI)
        {
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                T_GEND_SOLICITUD_RPAS objSolicitud = new T_GEND_SOLICITUD_RPAS_LN().PRD_DETALLE_SOLICITUD_RPAS(XID_SOLICITUD_RPAS_INI);

                beReporte.NOMBRE_REPORTE = "Tramite_Online/RptOficioRPAS.rdl";
                beReporte.RUTA_REPORTE = "";
                string _XID_OFICIO_RPAS = DataUtil.ObjectToInt32(objSolicitud.ID_OFICIO_EVA_RPAS).ToString();
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_OFICIO_EVA_RPAS", Str_Value = _XID_OFICIO_RPAS });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");

            }
            catch (Exception ex)
            {
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        
        [UserSystemAttribute]
        public byte[] ReportArrayTarjeta_RPAS(string XID_SOLICITUD_RPAS_INI)
        {
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                T_GEND_SOLICITUD_RPAS objSolicitud = new T_GEND_SOLICITUD_RPAS_LN().PRD_DETALLE_SOLICITUD_RPAS(XID_SOLICITUD_RPAS_INI);
                string dato = CShrapEncryption.DecryptString(XID_SOLICITUD_RPAS_INI, VariablesWeb.AuthKey);
                beReporte.NOMBRE_REPORTE = "Tramite_Online/RptDigitalRPAS.rdl";
                beReporte.RUTA_REPORTE = "";
                string _XID_OFICIO_RPAS = DataUtil.ObjectToInt32(objSolicitud.ID_OFICIO_EVA_RPAS).ToString();
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SOLICITUD_RPAS", Str_Value = dato });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");

            }
            catch (Exception ex)
            {
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        [UserSystem]
        public ActionResult MakeListRPAS(string XID_SOLICITUD_RPAS = "")
        {
            T_GEND_SOLICITUD_RPAS obj_solicitud = new T_GEND_SOLICITUD_RPAS();
            obj_solicitud = new T_GEND_SOLICITUD_RPAS_LN().PRD_DETALLE_SOLICITUD_RPAS(XID_SOLICITUD_RPAS);

            //Verificamos si existe un informe asociado a la lista de verificación
            if(DataUtil.ObjectToInt32(obj_solicitud.ID_INFORME_LISTA_EVA_RPAS)>0)
            {
                T_GENM_INFORME_LISTA_EVA_RPAS objInforme = new T_GEND_SOLICITUD_RPAS_LN().PRD_SELECT_LISTA_EVA_RPAS(obj_solicitud.XID_SOLICITUD_RPAS, obj_solicitud.ID_INFORME_LISTA_EVA_RPAS);
                obj_solicitud.o_INFORME_LISTA_EVA_RPAS = objInforme;
            }
            if(DataUtil.ObjectToInt32(obj_solicitud.ID_OFICIO_EVA_RPAS)>0)
            {
                T_GENM_OFICIO_EVA_RPAS  objOficio = new T_GENM_OFICIO_EVA_RPAS();
                objOficio.XID_INFORME_LISTA_EVA_RPAS = CShrapEncryption.EncryptString(obj_solicitud.ID_INFORME_LISTA_EVA_RPAS.ToString(), VariablesWeb.AuthKey);
                objOficio = new T_GENM_OFICIO_EVA_RPAS_LN().PRD_SELECT_OFICIO_RPAS(objOficio);
                obj_solicitud.o_OFICIO_EVA_RPAS = objOficio;
            }

            return PartialView("_InfoSolicitudVersion", obj_solicitud);
        }

        
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GeneraLista(string XID_SOLICITUD_RPAS, string XCONT_SOLICITUD, string NUM_VERSION)
        {
            bool valido = true;
            StringBuilder message = new StringBuilder();
            Dictionary<string,object> result = new Dictionary<string,object>();

            try
            {
                T_GENM_TRABAJADOR obj_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR);

                T_GEND_SOLICITUD_RPAS obj_solicitud = new T_GEND_SOLICITUD_RPAS_LN().PRD_DETALLE_SOLICITUD_RPAS(XID_SOLICITUD_RPAS);
            
                if( DataUtil.ObjectToInt32( NUM_VERSION ) != obj_solicitud.lVersiones.Count() )
                {
                    valido = !valido;
                    message.Append("No es posible generar la lista de verificacion, porque se detectó que esta versión no es la última.");
                }
                else if (!((DataUtil.ObjectToInt32(obj_Trabajador.ID_INSPECTOR) != 0) && (DataUtil.ObjectToInt32(obj_Trabajador.ID_DIRECCION_MTC_RRHH) == (int)EnumDireccionMTC.DCA) && (DataUtil.ObjectToInt32(obj_Trabajador.ID_COORDINACION_TECNICA_RRHH) == (int)EnumCoordinacionMTC.CERT)) )
                {
                    valido = !valido;
                    message.Append("La Lista de Verificación debe ser inicializada por un Inspector de Certificaciones");
                }
                else{
                    T_GEND_SOLICITUD_RPAS obj = new T_GEND_SOLICITUD_RPAS() { 
                        XID_SOLICITUD_RPAS = XID_SOLICITUD_RPAS,
                        XCONT_SOLICITUD = XCONT_SOLICITUD,
                        XID_TRABAJADOR = CShrapEncryption.EncryptString( obj_Trabajador.ID_TRABAJADOR.ToString(), VariablesWeb.AuthKey),
                        ID_INFORME_LISTA_EVA_RPAS = obj_solicitud.ID_INFORME_LISTA_EVA_RPAS
                    };
                    result = new T_GEND_SOLICITUD_RPAS_LN().PRD_CREATE_LISTA_EVA_RPAS(obj);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        valido = false;
                        message.Append(result["message"].ToString());
                    }
                    else
                    {
                        message.Append("La lista de verificación se inicializó correctamente, a partir de ahora continue su evaluación");
                    }

                }
            }
            catch (Exception ex)
            {
                valido = !valido;
                message.Append(ex.Message.ToString());
            }

            

            return Json(new
            {
                rpta = valido,
                message = message.ToString(),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveChangueCheckList(List<T_GEND_LISTA_EVA_RPAS> l_Item, string XID_INFORME_LISTA_EVA_RPAS)
        {
            var valido = true;
            var message = "";
            var _inspector = "";
            var _fecha = "";

            Dictionary<string,object> result = new Dictionary<string,object>();
            Dictionary<string, object> lista_Error = new Dictionary<string, object>();

            try
            {
                if(l_Item!=null || l_Item.Count()>0)
                {

                    T_GENM_INFORME_LISTA_EVA_RPAS objInforme = new T_GENM_INFORME_LISTA_EVA_RPAS();
                    objInforme.XID_INFORME_LISTA_EVA_RPAS = XID_INFORME_LISTA_EVA_RPAS;
                    objInforme.FLG_ESTADO = true;
                    objInforme.FLG_ACTIVO = true;
                    objInforme.FLG_APROBADO_LISTA = false;
                    objInforme.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objInforme.FEC_REG = Variables.FechaHoy;
                    objInforme.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objInforme.FEC_ACT = Variables.FechaHoy;
                    objInforme.XID_TRABAJADOR_MODIFICA = VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR;

                    List<T_GEND_LISTA_EVA_RPAS> Lista_Evaluacion = new List<T_GEND_LISTA_EVA_RPAS>();
                    T_GEND_LISTA_EVA_RPAS o_Item = null;
                    foreach (var item in l_Item)
                    {
                        o_Item = new T_GEND_LISTA_EVA_RPAS();
                        o_Item.ID_ITEM_LISTA_EVA_RPAS = DataUtil.ObjectToInt32( CShrapEncryption.DecryptString(item.XID_ITEM_LISTA_EVA_RPAS, VariablesWeb.AuthKey) );
                        o_Item.FLG_SI = item.FLG_SI;
                        o_Item.FLG_NO = item.FLG_NO;
                        o_Item.FLG_NA = item.FLG_NA;
                        Lista_Evaluacion.Add(o_Item);
                    }

                    var xEleItem = new XElement("ROW",
                                   from emp in Lista_Evaluacion
                                   select new XElement("T_GEND_LISTA_EVA_RPAS",
                                       new XElement("ID_ITEM_LISTA_EVA_RPAS", emp.ID_ITEM_LISTA_EVA_RPAS),
                                       new XElement("FLG_SI", Convert.ToInt16(emp.FLG_SI)),
                                       new XElement("FLG_NO", Convert.ToInt16(emp.FLG_NO)),
                                       new XElement("FLG_NA", Convert.ToInt16(emp.FLG_NA))
                                     ));

                    result = new T_GEND_SOLICITUD_RPAS_LN().PRD_SAVE_CHANGUE_CHECK_LIST(xEleItem, objInforme);

                    if(!Convert.ToBoolean(result["flag"]))
                    {
                        lista_Error.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = valido,
                            errores = lista_Error
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        message = result["message"].ToString();
                        _inspector = result["NOM_INSPECTOR_MOD"].ToString();
                        _fecha = result["FEC_MOD"].ToString();
                    }
                }
                else
                {
                    valido = false;
                    lista_Error.Add("*", "Debe realizar por lo menos la evaluación de un Item");
                }
            }
            catch (Exception ex)
            {
                lista_Error.Add("*", ex.Message.ToString());
                valido = false;
            }

            return Json(new
            {
                rpta = valido,
                message = message,
                str_nombre = _inspector,
                str_fecha = _fecha,
                errores = lista_Error
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult EmiteInforme(string XID_SOLICITUD_RPAS, string XID_INFORME_LISTA_EVA_RPAS)
        {
            T_GENM_INFORME_LISTA_EVA_RPAS obj = new T_GENM_INFORME_LISTA_EVA_RPAS();

            obj.XID_SOLICITUD_RPAS = XID_SOLICITUD_RPAS;
            obj.XID_INFORME_LISTA_EVA_RPAS = XID_INFORME_LISTA_EVA_RPAS;

            T_GENM_TRABAJADOR obj_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR);
            T_GEND_SOLICITUD_RPAS obj_solicitud = new T_GEND_SOLICITUD_RPAS_LN().PRD_DETALLE_SOLICITUD_RPAS(XID_SOLICITUD_RPAS);

            //Pagina TIpo de Documento
            var myTipoDocumento = new int[] {(int)EnumTipoDocumento.DNI, (int)EnumTipoDocumento.CE, (int)EnumTipoDocumento.PASAPORTE };
            List<T_MAE_TIPO_DOCUMENTO> lDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 99).Where(x => myTipoDocumento.Contains(x.ID_TIPO_DOCUMENTO)).ToList();
            ViewBag.LDocumento = lDocumento;

            var flg_Empresa = false;

            if (obj_solicitud.ID_TIPO_DOCUMENTO == (int)EnumTipoDocumento.RUC)
                flg_Empresa = true;

            if (!((DataUtil.ObjectToInt32(obj_Trabajador.ID_INSPECTOR) != 0) && (DataUtil.ObjectToInt32(obj_Trabajador.ID_DIRECCION_MTC_RRHH) == (int)EnumDireccionMTC.DCA) && (DataUtil.ObjectToInt32(obj_Trabajador.ID_COORDINACION_TECNICA_RRHH) == (int)EnumCoordinacionMTC.CERT)))
            {
                ViewBag.NombreInspector = "-";   
            }
            else
            {
                ViewBag.NombreInspector = obj_Trabajador.FULLNAME_PERSONA_NATURAL;
            }

            ViewBag.anio = new T_MAE_ANO_LN().prd_cb_Ano().OrderByDescending(X=>Convert.ToInt32(X.DESCRIPCION)).Take(5).ToList();
            ViewBag.flgEmpresa = flg_Empresa;

            return PartialView("_EmiteInforme", obj);
        }

        private bool Validate_Generate_CheckList(T_GENM_INFORME_LISTA_EVA_RPAS obj)
        {
            ModelState.Clear();

            if (DataUtil.NullString(obj.DESC_INFORME).Length == 0) ModelState.AddModelError("DESC_INFORME","Debe Ingresar el número de informe");
            if (DataUtil.NullString(obj.XANO).Length == 0) ModelState.AddModelError("XANO", "Debe Seleccionar el año del informe");

            T_GEND_SOLICITUD_RPAS obj_solicitud = new T_GEND_SOLICITUD_RPAS_LN().PRD_DETALLE_SOLICITUD_RPAS(obj.XID_SOLICITUD_RPAS);

            if(obj_solicitud.ID_TIPO_DOCUMENTO == (int)EnumTipoDocumento.RUC)
            {
                if (DataUtil.NullString(obj.XTIPODOCUMENTO).Length == 0) ModelState.AddModelError("XTIPODOCUMENTO", "Debe Seleccionar el tipo de documento");
                if (DataUtil.NullString(obj.NUMERO_DOCUMENTO).Length == 0) ModelState.AddModelError("NUMERO_DOCUMENTO", "Debe ingresar el número de documento");
                if (DataUtil.NullString(obj.NOMBRE_REPRESENTANTE).Length == 0) ModelState.AddModelError("NOMBRE_REPRESENTANTE", "Debe ingresar el nombre del repsentante");
                if (DataUtil.NullString(obj.APATERNO_REPRESENTANTE).Length == 0) ModelState.AddModelError("APATERNO_REPRESENTANTE", "Debe ingresar el apellido paterno del representante");
                if (DataUtil.NullString(obj.AMATERNO_REPRESENTANTE).Length == 0) ModelState.AddModelError("AMATERNO_REPRESENTANTE", "Debe ingresar el apellido materno del representante");
            }

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult GenerateCheckList(T_GENM_INFORME_LISTA_EVA_RPAS obj, List<string> str_Item)
        {
            var valido = true;

            Dictionary<string, object> result_save_avance = new Dictionary<string, object>();
            Dictionary<string, object> result_generate_CheckList = new Dictionary<string, object>();

            StringBuilder message = new StringBuilder();
            ModelState.Clear();
            try
            {
                valido = Validate_Generate_CheckList(obj);
                if(valido)
                {
                    //T_GEND_LISTA_EVA_RPAS
                    //Deserializamos el JSON (Item)
                    List<T_GEND_LISTA_EVA_RPAS> l_GEND_LISTA_EVA_RPAS = new List<T_GEND_LISTA_EVA_RPAS>();
                    foreach (string item in str_Item)
                    {
                        T_GEND_LISTA_EVA_RPAS o_genm_Item = JsonConvert.DeserializeObject<T_GEND_LISTA_EVA_RPAS>(item);
                        o_genm_Item.ID_ITEM_LISTA_EVA_RPAS = DataUtil.ObjectToInt32(CShrapEncryption.DecryptText(o_genm_Item.XID_ITEM_LISTA_EVA_RPAS));
                        o_genm_Item.FLG_SI = Convert.ToBoolean(o_genm_Item.FLG_SI);
                        o_genm_Item.FLG_NO = Convert.ToBoolean(o_genm_Item.FLG_NO);
                        o_genm_Item.FLG_NA = Convert.ToBoolean(o_genm_Item.FLG_NA);
                        o_genm_Item.FLG_RESPONDIO = o_genm_Item.FLG_SI || o_genm_Item.FLG_NO || o_genm_Item.FLG_NA;
                        l_GEND_LISTA_EVA_RPAS.Add(o_genm_Item);
                    }
                    ModelState.Clear();
                    if (l_GEND_LISTA_EVA_RPAS.Count() == 0)
                    {
                        ModelState.AddModelError("XID_SOLICITUD_RPAS", "No es posible generar el informe, si la lista de Verificación es incorrecta");
                        valido = false;
                    }
                    else if (l_GEND_LISTA_EVA_RPAS.Count() != l_GEND_LISTA_EVA_RPAS.Where(p => p.FLG_RESPONDIO == true).Count())
                    {
                        ModelState.AddModelError("XID_SOLICITUD_RPAS", "No Es posible generar el informe, si aún existen Items por validar");
                        valido = false;
                    }
                    else
                    {
                        T_GENM_INFORME_LISTA_EVA_RPAS objInforme = new T_GENM_INFORME_LISTA_EVA_RPAS();
                        objInforme.XID_INFORME_LISTA_EVA_RPAS = obj.XID_INFORME_LISTA_EVA_RPAS;
                        objInforme.FLG_ESTADO = true;
                        objInforme.FLG_ACTIVO = true;
                        objInforme.FLG_APROBADO_LISTA = false;
                        objInforme.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objInforme.FEC_REG = Variables.FechaHoy;
                        objInforme.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objInforme.FEC_ACT = Variables.FechaHoy;
                        objInforme.XID_TRABAJADOR_MODIFICA = VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR;

                        List<T_GEND_LISTA_EVA_RPAS> Lista_Evaluacion = new List<T_GEND_LISTA_EVA_RPAS>();
                        T_GEND_LISTA_EVA_RPAS o_Item = null;
                        foreach (var item in l_GEND_LISTA_EVA_RPAS)
                        {
                            o_Item = new T_GEND_LISTA_EVA_RPAS();
                            o_Item.ID_ITEM_LISTA_EVA_RPAS = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(item.XID_ITEM_LISTA_EVA_RPAS, VariablesWeb.AuthKey));
                            o_Item.FLG_SI = item.FLG_SI;
                            o_Item.FLG_NO = item.FLG_NO;
                            o_Item.FLG_NA = item.FLG_NA;
                            Lista_Evaluacion.Add(o_Item);
                        }

                        var xEleItem = new XElement("ROW",
                                       from emp in Lista_Evaluacion
                                       select new XElement("T_GEND_LISTA_EVA_RPAS",
                                           new XElement("ID_ITEM_LISTA_EVA_RPAS", emp.ID_ITEM_LISTA_EVA_RPAS),
                                           new XElement("FLG_SI", Convert.ToInt16(emp.FLG_SI)),
                                           new XElement("FLG_NO", Convert.ToInt16(emp.FLG_NO)),
                                           new XElement("FLG_NA", Convert.ToInt16(emp.FLG_NA))
                                         ));

                        result_save_avance = new T_GEND_SOLICITUD_RPAS_LN().PRD_SAVE_CHANGUE_CHECK_LIST(xEleItem, objInforme);

                        if (!Convert.ToBoolean(result_save_avance["flag"]))
                        {
                            ModelState.AddModelError("XID_SOLICITUD_RPAS", result_save_avance["message"].ToString());
                            valido = false;
                        }
                        else
                        {
                            objInforme.XID_SOLICITUD_RPAS = obj.XID_SOLICITUD_RPAS;
                            objInforme.DESC_INFORME = DataUtil.NullString(obj.DESC_INFORME);
                            objInforme.XANO = obj.XANO;
                            objInforme.XTIPODOCUMENTO = obj.XTIPODOCUMENTO;
                            objInforme.NUMERO_DOCUMENTO = DataUtil.NullString(obj.NUMERO_DOCUMENTO);
                            objInforme.NOMBRE_REPRESENTANTE = DataUtil.NullString(obj.NOMBRE_REPRESENTANTE);
                            objInforme.APATERNO_REPRESENTANTE = DataUtil.NullString(obj.APATERNO_REPRESENTANTE);
                            objInforme.AMATERNO_REPRESENTANTE = DataUtil.NullString(obj.AMATERNO_REPRESENTANTE);
                            objInforme.DIRECCION_REPRESENTANTE = DataUtil.NullString(obj.DIRECCION_REPRESENTANTE);
                            objInforme.OBS_INFORME = DataUtil.NullString(obj.OBS_INFORME);
                            objInforme.FLG_SATISFACTORIO = obj.FLG_SATISFACTORIO;

                            result_generate_CheckList = new T_GEND_SOLICITUD_RPAS_LN().PRD_EMITE_INFORME_RPAS(objInforme);

                            if (!Convert.ToBoolean(result_generate_CheckList["flag"]))
                            {
                                ModelState.AddModelError("XID_SOLICITUD_RPAS", result_generate_CheckList["message"].ToString());
                                valido = false;
                            }
                            else
                            {
                                #region MESSAGE
                                message.Append("<div class='row'>");
                                message.Append("<div class='col-md-12' align='center'>");
                                message.Append("<span class='fa fa-check-circle fa-3x text-success'></span>");
                                message.Append("</div>");
                                message.Append("<div class='col-md-12'>");
                                message.Append("<p><br></p>");
                                message.Append("</div>");
                                message.Append("<div class='col-md-12' align='center'>");
                                message.Append("<p>SE HA GENERADO SATISFACTORIAMENTE EL INFORME : <strong>" + DataUtil.NullString(obj.DESC_INFORME) + "</strong></p>");
                                message.Append("</div>");
                                message.Append("</div>");
                                #endregion
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("XID_SOLICITUD_RPAS", ex.Message.ToString());
                valido = false;
            }

            return Json(new
            {
                rpta = valido,
                message = message.ToString(),
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);
        }
        [UserSystem]
        [AjaxOnly]
        public ActionResult ServiciosDoc(string XID_TIPO_DOCUMENTO, string NUMERO_DOCUMENTO)
        {
            bool valido = true;
            Dictionary<string, object> lista = new Dictionary<string, object>();
            T_GENM_PERSONA_NATURAL o_PersonaNatural = new T_GENM_PERSONA_NATURAL();

            string error = "";
            bool flg_consulta = true;
            int t_document = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));

            switch (t_document)
            {
                case (int)EnumTipoDocumento.DNI:
                    o_PersonaNatural = wwss_detalle_persona_natural(NUMERO_DOCUMENTO, out flg_consulta, out error);
                    break;
                case (int)EnumTipoDocumento.CE:
                    o_PersonaNatural = wwss_detalle_persona_CE(NUMERO_DOCUMENTO, out flg_consulta, out error);
                    break;
            }

            lista.Add("*", error);

            if (o_PersonaNatural == null)
            {
                return Json(new
                {
                    flg_consulta = flg_consulta,
                    rpta = !valido,
                    errores = lista,
                    url = Url.Action("Index")
                }, JsonRequestBehavior.AllowGet);
            }


            return Json(new
            {
                flg_consulta = flg_consulta,
                rpta = valido,
                data = o_PersonaNatural
            }, JsonRequestBehavior.AllowGet);
        }

        #region CONSLTA RENIEC

        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural(string NUMERO_DOCUMENTO, out bool flg_consulta, out string error)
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
                    usuario = Variables.usuario_RENIEC,
                    password = Variables.password_RENIEC,
                    nuDniConsulta = (NUMERO_DOCUMENTO ?? "")
                };
                var response = wsReniecConsultaDNI.ReniecConsultDni(new ReniecConsultDni() { consultaDNI = consultaDNI });


                if (response.ListaConsulta.coResultado == "0000")
                {
                    flg_consulta = true;
                    var datosPersona = response.ListaConsulta.datosPersona;

                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = DataUtil.NullString(datosPersona.prenombres);
                    o_Persona_Natural.APELLIDO_PATERNO = DataUtil.NullString(datosPersona.apPrimer);
                    o_Persona_Natural.APELLIDO_MATERNO = DataUtil.NullString(datosPersona.apSegundo);
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                    o_Persona_Natural.DIRECCION = DataUtil.NullString(datosPersona.direccion);
                }
                else if (response.ListaConsulta.coResultado == "0999" || response.ListaConsulta.coResultado == "0001")
                {
                    flg_consulta = false;
                    error = DataUtil.NullString(response.ListaConsulta.deResultado);
                }
                else
                {
                    flg_consulta = true;
                    error = DataUtil.NullString(response.ListaConsulta.deResultado);
                }
            }
            catch (Exception ex)
            {
                flg_consulta = true;
                error = "El servicio con la RENIEC no esta operativo, por favor continue rellenando los campos manualmente." + ex.Message.ToString();
            }

            return o_Persona_Natural;
        }
        #endregion

        #region CONSULTA CARNET EXTRANJERIA

        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_CE(string NUMERO_DOCUMENTO, out bool flg_consulta, out string error)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            ServiciosOngeiMTC wsServiceOngei = new ServiciosOngeiMTC();
            wsServiceOngei.Timeout = 20000;
            wsServiceOngei.Proxy = _webP;
            wsServiceOngei.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";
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
                    flg_consulta = true;
                }
                else
                {
                    flg_consulta = false;
                    error = "Carnet Ext. consultado no válido";
                }

            }
            catch (Exception ex)
            {
                flg_consulta = true;
                error = "El servicio de consulta no esta operativo, por favor continue rellenando lo campos maunalmente" + ex.Message.ToString();
            }

            return o_Persona_Natural;
        }
        #endregion

        [UserSystem]
        public ActionResult VerInforme(string XID_SOLICITUD_RPAS, string XID_INFORME_LISTA_EVA_RPAS)
        {
            T_GEND_SOLICITUD_RPAS objSolicitud = null;

            objSolicitud = new T_GEND_SOLICITUD_RPAS_LN().PRD_DETALLE_SOLICITUD_RPAS(XID_SOLICITUD_RPAS);

            //Verificamos si existe un informe asociado a la lista de verificación
            if (DataUtil.ObjectToInt32(objSolicitud.ID_INFORME_LISTA_EVA_RPAS) > 0)
            {
                T_GENM_INFORME_LISTA_EVA_RPAS objInforme = new T_GEND_SOLICITUD_RPAS_LN().PRD_SELECT_LISTA_EVA_RPAS(objSolicitud.XID_SOLICITUD_RPAS, objSolicitud.ID_INFORME_LISTA_EVA_RPAS);
                objSolicitud.o_INFORME_LISTA_EVA_RPAS = objInforme;
            }

            return PartialView("_VerInforme",objSolicitud);
        }

        [UserSystem]
        public ActionResult EmiteOficio(string XID_SOLICITUD_RPAS, string XID_INFORME_LISTA_EVA_RPAS)
        {
            T_GENM_OFICIO_EVA_RPAS obj = new T_GENM_OFICIO_EVA_RPAS();

            obj.XID_SOLICITUD_RPAS = XID_SOLICITUD_RPAS;
            obj.XID_INFORME_LISTA_EVA_RPAS = XID_INFORME_LISTA_EVA_RPAS;

            var _x_Unidad_Organica = CShrapEncryption.EncryptString(((int)EnumJefeArea.DCA).ToString(), VariablesWeb.AuthKey);
            var result = new T_GENM_FIRMA_RESPONSABLE_DGAC_LN().PRD_MSELECT_JEFATURA_DGAC(_x_Unidad_Organica);
            var nombre_Representante = "[sin definir]";
            var flg_jefatura_definido = false;

            if(result!=null)
            {
                obj.XID_FIRMA_RESPONSABLE_DGAC = result.XID_FIRMA_RESPONSABLE_DGAC;
                nombre_Representante = ViewBag.NombreRepresentante = result.FULL_NAME_PERSONA_NATURAL;
                flg_jefatura_definido = true;
            }

            ViewBag.anio = new T_MAE_ANO_LN().prd_cb_Ano().OrderByDescending(X => Convert.ToInt32(X.DESCRIPCION)).Take(5).ToList();
            ViewBag.Flg_Jefatura_Definido = flg_jefatura_definido;
            ViewBag.NombreRepresentante = nombre_Representante;

            obj.XJEFATURA = _x_Unidad_Organica;

            return PartialView("_EmiteOficio",obj);
        }

        private bool Validate_Generate_Oficio(T_GENM_OFICIO_EVA_RPAS obj)
        {
            ModelState.Clear();

            if (DataUtil.NullString(obj.DESC_OFICIO).Length == 0) ModelState.AddModelError("DESC_OFICIO", "Debe Ingresar el número del Oficio");
            if (DataUtil.NullString(obj.XANO).Length == 0) ModelState.AddModelError("XANO", "Debe Seleccionar el año del informe");
            if (DataUtil.NullString(obj.NRO_RPAS).Length == 0) ModelState.AddModelError("NRO_RPAS", "Debe asignar el Nro. de la tarjeta de Registro");

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult GenerateOficio(T_GENM_OFICIO_EVA_RPAS obj, List<string> str_Item)
        {
            var valido = true;
            var _XID_OFICIO_EVA_RPAS = "";
            StringBuilder message_success = new StringBuilder();

            Dictionary<string, object> result_oficio = new Dictionary<string, object>();
            Dictionary<string, object> result_update = new Dictionary<string, object>();

            try
            {
                valido = Validate_Generate_Oficio(obj);
                if(valido)
                {
                    obj.FLG_ESTADO = true;
                    obj.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj.FEC_REG = Variables.FechaHoy;
                    obj.FEC_EMISION = Variables.FechaHoy;
                    //EMITIMOS EL OFICIO
                    result_oficio = new T_GENM_OFICIO_EVA_RPAS_LN().PRD_INSERT_OFICIO_RPAS(obj);



                    if(!Convert.ToBoolean(result_oficio["flag"]))
                    {
                        ModelState.Clear();
                        valido = false;
                        var Etiqueta_Error = DataUtil.NullString(result_oficio["XETIQUETA_ERROR"]).Length == 0 ? "XID_SOLICITUD_RPAS" : DataUtil.NullString(result_oficio["XETIQUETA_ERROR"]);
                        ModelState.AddModelError(Etiqueta_Error, result_oficio["message"].ToString());
                    }
                    else
                    {

                        obj.XID_OFICIO_EVA_RPAS = result_oficio["XID_OFICIO_EVA_RPAS"].ToString();
                        _XID_OFICIO_EVA_RPAS = obj.XID_OFICIO_EVA_RPAS;

                        //GENERAMOS EL OFICIO EN FORMATO .PDF

                        BEReporte beReporte = new BEReporte();
                        beReporte.NOMBRE_REPORTE = "Tramite_Online/RptOficioRPAS.rdl";
                        beReporte.RUTA_REPORTE = "";
                        string _XID_OFICIO_RPAS = CShrapEncryption.DecryptString(result_oficio["XID_OFICIO_EVA_RPAS"].ToString(), VariablesWeb.AuthKey);
                        //Generamos los parametros
                        List<BEParameter> lParameter = new List<BEParameter>();
                        lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_OFICIO_EVA_RPAS", Str_Value = _XID_OFICIO_RPAS });
                        beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");


                        string message_Constancia = "";
                        string Nombre_Archivo_Constancia = "";

                        if(_SaveArchivoRRSSToPDF(beReporte.REPORTE,obj,out message_Constancia,out Nombre_Archivo_Constancia))
                        {
                            obj.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            obj.FEC_ACT = Variables.FechaHoy;
                            obj.DESC_FILE_OFICIO = Nombre_Archivo_Constancia;
                            //ACTUALIZAMOS EL NOMBRE DEL ARCHIVO PDF
                            result_update = new T_GENM_OFICIO_EVA_RPAS_LN().PRD_UPDATE_NOM_OFICIO(obj);

                            if(!Convert.ToBoolean(result_update["flag"]))
                            {
                                new T_GENM_OFICIO_EVA_RPAS_LN().PRD_REMOVE_OFICIO(obj);

                                ModelState.Clear();
                                valido = false;
                                ModelState.AddModelError("DESC_OFICIO", result_update["message"].ToString());
                            }
                            else
                            {
                                message_success.Append("<div class='row'>");
                                message_success.Append("<div class='col-md-12' align='center'>");
                                message_success.Append("<span class='fa fa-file-text-o fa-3x'></span><span class='text-success fa fa-check fa-3x'></span>");
                                message_success.Append("<div>");
                                message_success.Append("<div class='col-md-12'");
                                message_success.Append("<p><br>" + result_oficio["message"].ToString() + "</p>");
                                message_success.Append("<div>");
                                message_success.Append("<div class='col-md-12'");
                                message_success.Append("<p>¿Desea imprimir el Oficio generado?</p>");
                                message_success.Append("<div>");
                                message_success.Append("<div>");
                            }

                        }
                        else
                        {
                            new T_GENM_OFICIO_EVA_RPAS_LN().PRD_REMOVE_OFICIO(obj);

                            ModelState.Clear();
                            valido = false;
                            ModelState.AddModelError("DESC_OFICIO", message_Constancia.ToString());
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                new T_GENM_OFICIO_EVA_RPAS_LN().PRD_REMOVE_OFICIO(obj);
                ModelState.Clear();
                valido = false;
                ModelState.AddModelError("DESC_OFICIO", ex.Message.ToString());
            }
            
            return Json(new
            {
                rpta = valido,
                message = message_success.ToString(),
                XID_OFICIO_EVA_RPAS = _XID_OFICIO_EVA_RPAS.ToString(),
                XID_SOLICITUD_RPAS = obj.XID_SOLICITUD_RPAS,
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// GUARDAR REPORTE (.rdl) EN SERVIDOR DE ARCHIVOS
        /// </summary>
        /// <param name="REPORTE"></param>
        /// <param name="obj_Oficio"></param>
        /// <param name="message"></param>
        /// <param name="Nombre_Archivo"></param>
        /// <returns></returns>
        [UserSystem]
        public bool _SaveArchivoRRSSToPDF(byte[] REPORTE,T_GENM_OFICIO_EVA_RPAS obj_Oficio, out string message, out string Nombre_Archivo)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string _Constancia = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficioRPAS"];

                string Ruta_Documento =
                 @"\\" + server
               + @"\" + _Constancia;

                string _DESC_ANIO = new T_MAE_ANO_LN().prd_detalle_Ano(new T_MAE_ANO() { XANO = obj_Oficio.XANO}).DESCRIPCION;

                string FileName = "DGAC_RPAS_" + DataUtil.ObjectToInt32(obj_Oficio.DESC_OFICIO).ToString() +"_"+_DESC_ANIO+ "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";
                Ruta_Documento = Ruta_Documento + @"\" + FileName;

                MemoryStream theMemStream = new MemoryStream(REPORTE);
                theMemStream.Write(REPORTE, 0, REPORTE.Length);

                FileStream file = new FileStream(Ruta_Documento, FileMode.Create, FileAccess.Write);
                theMemStream.WriteTo(file);
                file.Close();
                theMemStream.Close();

                message = "El documento se guardo con exito";
                Nombre_Archivo = FileName;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo = "";
            }
            return false;
        }

        [UserSystemAttribute]
        public ActionResult DownloadOficioRPAS(string XID_OFICIO_EVA_RPAS, string XID_SOLICITUD_RPAS)
        {
            T_GENM_OFICIO_EVA_RPAS o_GENM_OFICIO_EVA_RPAS = new T_GENM_OFICIO_EVA_RPAS();
            o_GENM_OFICIO_EVA_RPAS.XID_OFICIO_EVA_RPAS = XID_OFICIO_EVA_RPAS;
            o_GENM_OFICIO_EVA_RPAS.XID_SOLICITUD_RPAS = XID_SOLICITUD_RPAS;

            return PartialView("_DownloadOficioRPAS", o_GENM_OFICIO_EVA_RPAS);
        }

        [UserSystemAttribute]
        public ActionResult VerOficioRPAS(string XID_OFICIO_EVA_RPAS, string XID_SOLICITUD_RPAS)
        {
            string server = "";
            string OficioRPAS = "";
            string Ruta_Documento = "";
            try
            {
                //CONFIGURAMOS EL PATH
                T_GENM_OFICIO_EVA_RPAS o_GENM_OFICIO_EVA_RPAS = new T_GENM_OFICIO_EVA_RPAS();
                o_GENM_OFICIO_EVA_RPAS.XID_OFICIO_EVA_RPAS = XID_OFICIO_EVA_RPAS;
                o_GENM_OFICIO_EVA_RPAS.XID_SOLICITUD_RPAS = XID_SOLICITUD_RPAS;
                
                server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                OficioRPAS = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficioRPAS"];

                Ruta_Documento =
                  @"\\" + server
                + @"\" + OficioRPAS;

                //OBTENEMOS DATOS DEL ARCHIVO
                o_GENM_OFICIO_EVA_RPAS = new T_GENM_OFICIO_EVA_RPAS_LN().PRD_MSELECT_OFICIO_EVA_RPAS(o_GENM_OFICIO_EVA_RPAS);

                Ruta_Documento = Ruta_Documento + @"\" + o_GENM_OFICIO_EVA_RPAS.DESC_FILE_OFICIO;

            }
            catch (Exception)
            {
                return HttpNotFound();
            }

            if (System.IO.File.Exists(Ruta_Documento))
            {
                return File(Ruta_Documento, "application/pdf");
            }
            else
            {
                return HttpNotFound();
            }

        }


        [UserSystem]
        public ActionResult DownloadSolRPAS(string XID_SOLICITUD_RPAS)
        {
            try
            {
                BEReporte beReporte = new BEReporte();
                beReporte.NOMBRE_REPORTE = "Tramite_Online/RpthSolicitudRPAS.rdl";
                beReporte.RUTA_REPORTE = "";
                string _CONT_SOLICITUD = CShrapEncryption.DecryptString(XID_SOLICITUD_RPAS, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_SOLICITUD", Str_Value = _CONT_SOLICITUD });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");

                return File(beReporte.REPORTE, "application/pdf", "Solicitud_RPAS.pdf");
            }
            catch (Exception)
            {
                return HttpNotFound();
            }

        }

        [UserSystem]
        public ActionResult DownloadOficioRPASIni(string XID_SOLICITUD_RPAS)
        {
            try
            {

                T_GEND_SOLICITUD_RPAS objSolicitud = new T_GEND_SOLICITUD_RPAS_LN().PRD_DETALLE_SOLICITUD_RPAS(XID_SOLICITUD_RPAS);

                BEReporte beReporte = new BEReporte();
                beReporte.NOMBRE_REPORTE = "Tramite_Online/RptOficioRPAS.rdl";
                beReporte.RUTA_REPORTE = "";
                string _XID_OFICIO_RPAS = DataUtil.ObjectToInt32(objSolicitud.ID_OFICIO_EVA_RPAS).ToString();
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_OFICIO_EVA_RPAS", Str_Value = _XID_OFICIO_RPAS });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");

                return File(beReporte.REPORTE, "application/pdf", "Oficio_RPAS.pdf");
            }
            catch (Exception)
            {
                return HttpNotFound();
            }

        }


        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelRPT(string In_Solicitante, string In_Expediente, string Id_TipoDocumento, string In_NumDoc, string Id_TipoPractica)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=HistorialSolicitudesRPAS.xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Report Data</x:Name>");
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

            T_GEND_SOLICITUD_RPAS objSolicitud = new T_GEND_SOLICITUD_RPAS();
            objSolicitud.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt32(Id_TipoDocumento);
            objSolicitud.NUMERO_DOC = DataUtil.NullString(In_NumDoc);
            objSolicitud.NOM_SOLICITANTE = DataUtil.NullString(In_Solicitante);
            objSolicitud.STR_TIPO_ACTIVIDAD = DataUtil.NullString(Id_TipoPractica);
            objSolicitud.STR_EXPEDIENTE = DataUtil.NullString(In_Expediente);

            ViewBag.file = new T_GEND_SOLICITUD_RPAS_LN().PRD_PAGINA_XLS_SOLICITUD_RPAS(objSolicitud).ToString();
            return View();
        }


        [UserSystem]
        public JsonResult EvaluaTipoEstado(string XID_ESTADO_SOLICITUD)
        {
            var flg_result = false;
            var _message = string.Empty;
            try{
                var _estado = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_ESTADO_SOLICITUD, VariablesWeb.AuthKey));
                if(_estado == (int)EnumNotificacionRPAS.DESAPROBADO)
                {
                    flg_result = !flg_result;
                }
            }
            catch (Exception ex)
            {
                _message = ex.Message.ToString();
                ModelState.Clear();
                flg_result = false;
                ModelState.AddModelError("XID_ESTADO_SOLICITUD", ex.Message.ToString());
            }
            
            return Json(new
            {
                rpta = flg_result,
                message = _message,
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult DownloadInformeRPAS(string NOM_FILE_INFORME, string NOM_INFORME)
        {
            string server = "";
            string OficioRPAS = "";
            string Ruta_Documento = "";

            T_GENM_NOTIF_SOL_RPAS o_GENM_NOTIF_SOL = null;

            try
            {
                //CONFIGURAMOS EL PATH
                o_GENM_NOTIF_SOL = new T_GENM_NOTIF_SOL_RPAS();
                o_GENM_NOTIF_SOL.NOM_FILE_INFORME = NOM_FILE_INFORME;
                o_GENM_NOTIF_SOL.NOM_INFORME = NOM_INFORME;

                server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                OficioRPAS = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficioRPAS"];

                Ruta_Documento =
                  @"\\" + server
                + @"\" + OficioRPAS;

                Ruta_Documento = Ruta_Documento + @"\" + o_GENM_NOTIF_SOL.NOM_FILE_INFORME;

            }
            catch (Exception)
            {
                return HttpNotFound();
            }

            if (System.IO.File.Exists(Ruta_Documento))
            {
                return File(Ruta_Documento, "application/pdf", o_GENM_NOTIF_SOL.NOM_INFORME);
            }
            else
            {
                return HttpNotFound();
            }

        }


        #region TARJETA DIGITAL RPAS

        [UserSystemAttribute]
        public ActionResult DownloadTarjetaRPAS(string XID_OFICIO_EVA_RPAS, string XID_SOLICITUD_RPAS)
        {
            T_GENM_OFICIO_EVA_RPAS o_GENM_OFICIO_EVA_RPAS = new T_GENM_OFICIO_EVA_RPAS();
            o_GENM_OFICIO_EVA_RPAS.XID_OFICIO_EVA_RPAS = XID_OFICIO_EVA_RPAS;
            o_GENM_OFICIO_EVA_RPAS.XID_SOLICITUD_RPAS = XID_SOLICITUD_RPAS;

            return PartialView("_DownloadTarjetaRPAS", o_GENM_OFICIO_EVA_RPAS);
        }

        [UserSystemAttribute]
        public ActionResult VerTarjetaRPAS(string XID_OFICIO_EVA_RPAS, string XID_SOLICITUD_RPAS)
        {

            try
            {
                T_GENM_OFICIO_EVA_RPAS o_GENM_OFICIO_EVA_RPAS = new T_GENM_OFICIO_EVA_RPAS();
                o_GENM_OFICIO_EVA_RPAS.XID_OFICIO_EVA_RPAS = XID_OFICIO_EVA_RPAS;
                o_GENM_OFICIO_EVA_RPAS.XID_SOLICITUD_RPAS = XID_SOLICITUD_RPAS;

                //OBTENEMOS DATOS DEL OFICIO
                //o_GENM_OFICIO_EVA_RPAS = new T_GENM_OFICIO_EVA_RPAS_LN().PRD_MSELECT_OFICIO_EVA_RPAS(o_GENM_OFICIO_EVA_RPAS);

                BEReporte beReporte = new BEReporte();
                beReporte.NOMBRE_REPORTE = "Tramite_Online/RptDigitalRPAS.rdl";
                beReporte.RUTA_REPORTE = "";
                string _XID_SOLICITUD_RPAS = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_OFICIO_EVA_RPAS.XID_SOLICITUD_RPAS, VariablesWeb.AuthKey)).ToString();
                //string _XID_OFICIO_RPAS = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_OFICIO_EVA_RPAS.XID_OFICIO_EVA_RPAS, VariablesWeb.AuthKey)).ToString();
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SOLICITUD_RPAS", Str_Value = _XID_SOLICITUD_RPAS });
                //lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_OFICIO", Str_Value = _XID_OFICIO_RPAS });

                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");

                return File(beReporte.REPORTE, "application/pdf");
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
            

        }
        #endregion

    }
}
