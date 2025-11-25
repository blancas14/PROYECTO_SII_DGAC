using ClosedXML.Excel;
using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ProcesoCertiController : baseController
    {
        //
        // GET: /ProcesoCerti/

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_CERTIFICACION o_GENM_CERTIFICACION = new T_GENM_CERTIFICACION();
            o_GENM_CERTIFICACION.l_GENM_FASE_CERTIFICACION = new T_MAE_FASE_CERTIFICACION_LN().prd_Lista_FaseCertificacion();
            return View(o_GENM_CERTIFICACION);
        }

        [UserSystem]
        public ActionResult HistoricoReunion(string xid_certificacion)
        {
            T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
            o_GEND_PROCESO_CERTIFICACION.XID_CETIFICACION = xid_certificacion;
            o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Certificacion(o_GEND_PROCESO_CERTIFICACION);           
            return View(o_GEND_PROCESO_CERTIFICACION);
        }

        [UserSystem]
        public ActionResult SubsanacionAdjuntos(string xid_certificacion)
        {
            T_GENM_CERTIFICACION o_GENM_CERTIFICACION = new T_GENM_CERTIFICACION();
            o_GENM_CERTIFICACION.l_GENM_FASE_CERTIFICACION = new T_MAE_FASE_CERTIFICACION_LN().prd_Lista_FaseCertificacion();
            return View(o_GENM_CERTIFICACION);
        }

        [UserSystem]
        public ActionResult IndexRepo(string xid_certificacion)
        {
            T_GENM_CERTIFICACION o_GENM_CERTIFICACION = new T_GENM_CERTIFICACION();
            o_GENM_CERTIFICACION.l_GENM_FASE_CERTIFICACION = new T_MAE_FASE_CERTIFICACION_LN().prd_Lista_FaseCertificacion();
            return View(o_GENM_CERTIFICACION);
        }

        [UserSystem]
        public ActionResult HistoricoReunionSubsanacion(string xid_certificacion)
        {
            T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
            o_GEND_PROCESO_CERTIFICACION.XID_CETIFICACION = xid_certificacion;
            o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Certificacion(o_GEND_PROCESO_CERTIFICACION);

            return View(o_GEND_PROCESO_CERTIFICACION);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarHActividades(string xid_certificacion,string xid_Fase, int page = 0, int pageSize = 10)
        {
            List<T_GENM_CERTIF_REUNIONES> l_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES_LN().prd_sel_pag_Hactividades(xid_certificacion, xid_Fase, page, pageSize);

            pageSize = l_GENM_CERTIF_REUNIONES.Count == 0 ? 0 : l_GENM_CERTIF_REUNIONES[0].TotalVirtual;

            return Json(new { l_GENM_CERTIF_REUNIONES = l_GENM_CERTIF_REUNIONES, pageSize = pageSize });
        }
        [UserSystem]
        [HttpGet]
        public ActionResult ExportarProceso(string Id_Certificacion)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Proceso_Certificación.xls");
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

            T_GEND_PROCESO_CERTIFICACION o_prd_DetalleCab_Certificacion = new T_GEND_PROCESO_CERTIFICACION();
            o_prd_DetalleCab_Certificacion.XID_CETIFICACION = Id_Certificacion;
            ViewBag.file = new T_GEND_PROCESO_CERTIFICACION_LN().prd_Get_Report_Export(o_prd_DetalleCab_Certificacion).ToString();

            return View();
        }

        [UserSystem]
        public ActionResult AsignaContacto(string XPERSONA_JURIDICA = "", string XCERTIFICACION = "")
        {
            T_GENM_CONTACTO_CERTIFICACION o_GENM_CONTACTO_CERTIFICACION = new T_GENM_CONTACTO_CERTIFICACION();
            o_GENM_CONTACTO_CERTIFICACION.XPERSONA_JURIDICA = XPERSONA_JURIDICA;
            o_GENM_CONTACTO_CERTIFICACION.XCERTIFICACION = XPERSONA_JURIDICA;

            return PartialView("_AsignaContacto", o_GENM_CONTACTO_CERTIFICACION);
        }

        //ACTUALIZACION DE CONTACTOS DEL PROCESO DE CERTIFICACION
        public JsonResult SaveContactos(List<T_GENM_CONTACTO_CERTIFICACION> l_Contactos, string XID_CERTIFICACION = "")
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {

                    if (l_Contactos!=null)
                    {
                        List<T_GENM_CONTACTO_CERTIFICACION> l_GENM_CONTACTO_CERTIFICACION = new  List<T_GENM_CONTACTO_CERTIFICACION>();

                        foreach (T_GENM_CONTACTO_CERTIFICACION o_Contacto in l_Contactos)
                        {
                            o_Contacto.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Contacto.FEC_REG = Variables.FechaHoy;
                            o_Contacto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Contacto.FEC_ACT = Variables.FechaHoy;
                            o_Contacto.FLG_ESTADO = true;
                            o_Contacto.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(o_Contacto.XPERSONAJURIDICA, VariablesWeb.AuthKey));
                            o_Contacto.ID_CONTACTO_CERTIFICACION = Convert.ToInt32(CShrapEncryption.DecryptString(o_Contacto.XID_CONTACTO, VariablesWeb.AuthKey));
                            o_Contacto.ID_CERTIFICACION = Convert.ToInt32(CShrapEncryption.DecryptString(XID_CERTIFICACION,VariablesWeb.AuthKey));
                            o_Contacto.ID_CARGO = Convert.ToInt32(CShrapEncryption.DecryptString(o_Contacto.XCARGO, VariablesWeb.AuthKey));


                            l_GENM_CONTACTO_CERTIFICACION.Add(o_Contacto);
                        }

                            var xEleContacto = new XElement("ROW",
                               from emp in l_GENM_CONTACTO_CERTIFICACION
                               select new XElement("T_GENM_CONTACTO_CERTIFICACION",
                                   new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                   new XElement("ID_CONTACTO_CERTIFICACION", emp.ID_CONTACTO_CERTIFICACION),
                                   new XElement("ID_CERTIFICACION", emp.ID_CERTIFICACION),
                                   new XElement("ID_CARGO", emp.ID_CARGO)
                                 ));

                            result = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_Update_contacto_ProcesoCertificacion(xEleContacto, l_GENM_CONTACTO_CERTIFICACION.First().ID_USUARIO_REG, l_GENM_CONTACTO_CERTIFICACION.First().ID_PERSONA_JURIDICA, l_GENM_CONTACTO_CERTIFICACION.First().ID_CERTIFICACION);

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
        public ActionResult LineaTiempoProceso(string XID_CERTIDICACION)
        {
            List<T_GEND_PROCESO_CERTIFICACION> l_Proceso = new  List<T_GEND_PROCESO_CERTIFICACION>();
            l_Proceso = new T_GEND_PROCESO_CERTIFICACION_LN().prd_sel_pag_TimeLine(XID_CERTIDICACION);


            return PartialView("_LineaTiempoProceso", l_Proceso);
        }

        [UserSystem]
        [HttpPost]
        public ActionResult ExportToExcel(string objOrdenFase, string objRazonSocial)
        {
            string fileName = "PROCESO_DE_CERTIFICACION_" + DateTime.Now.ToString("yyyyMMddTHHmmss") + ".xlsx";
            
            using (var workbook = new XLWorkbook())
            {
                ListtoDataTableConverter converter = new ListtoDataTableConverter();
                DataTable dt = converter.ToDataTable(new T_GEND_PROCESO_CERTIFICACION_LN().prd_get_all_ProcesoEmpresa(objOrdenFase, objRazonSocial));

                workbook.Worksheets.Add(dt, "PROCESO_DE_CERTIFICACION");

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Flush();
                    Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [UserSystem]
        [HttpGet]
        public ActionResult Repositorio(string xIdCertificacion = "", bool repo = false)
        {
            if (string.IsNullOrWhiteSpace(xIdCertificacion))
            {
                return HttpNotFound();
            }

            T_GEND_PROCESO_CERTIFICACION oGendProcesoCertificacion = new T_GEND_PROCESO_CERTIFICACION();
            oGendProcesoCertificacion.XID_CETIFICACION = xIdCertificacion;
            oGendProcesoCertificacion = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Certificacion(oGendProcesoCertificacion);
            ViewBag.soloRepo = repo;

            return View(oGendProcesoCertificacion);
        }

        [UserSystem]
        [HttpPost]
        public ActionResult TreeListAdjuntoCertif(string xIdCertificacion = "")
        {
            List<T_MAE_FASE_CERTIFICACION> ListMaeFaseCertificacion = new T_MAE_FASE_CERTIFICACION_LN().prd_Lista_FaseCertificacion();
            List<T_GENM_ADJUNTO_CERTIF> ListGenmAdjuntoCertif = new T_GEND_PROCESO_CERTIFICACION_LN().prd_TreeList_AdjuntoCertif(xIdCertificacion);
            List<T_GEND_HADJUNTO_ITEM_CERTIF> ListGendHAdjuntoItemCertif = new T_GEND_PROCESO_CERTIFICACION_LN().prd_TreeList_HAdjItemCertif(xIdCertificacion);

            List<BETreeView> ListBETreeView = new List<BETreeView>();

            foreach (var oMaeFaseCertificacion in ListMaeFaseCertificacion)
            {
                BETreeView oBETreeView = new BETreeView();
                oBETreeView.id = oMaeFaseCertificacion.XID_FASE_CERTIFICACION;
                oBETreeView.text = string.Format("{0}: {1}", oMaeFaseCertificacion.DESCRIPCION_CORTA, oMaeFaseCertificacion.DESCRIPCION);
                oBETreeView.expanded = true;
                oBETreeView.spriteCssClass = "folder";
                oBETreeView.items = new List<BETreeView>();

                foreach (var oGenmAdjuntoCertif in ListGenmAdjuntoCertif.Where(i => i.XID_FASE_CERTIFICACION == oMaeFaseCertificacion.XID_FASE_CERTIFICACION))
                {
                    BETreeView item = new BETreeView();
                    item.id = oGenmAdjuntoCertif.XID_ADJUNTO_CERTIF;
                    item.esItemEvaluacion = false;
                    item.text = oGenmAdjuntoCertif.DESC_ADJUNTO;
                    item.spriteCssClass = Path.GetExtension(oGenmAdjuntoCertif.NOM_FILE) == ".pdf"
                        ? "pdf"
                        : "file";

                    oBETreeView.hasChildren = true;
                    oBETreeView.items.Add(item);
                }

                if (Convert.ToInt16(CShrapEncryption.DecryptString(oMaeFaseCertificacion.XID_FASE_CERTIFICACION.Trim(), VariablesWeb.AuthKey)) >= 2 && Convert.ToInt16(CShrapEncryption.DecryptString(oMaeFaseCertificacion.XID_FASE_CERTIFICACION.Trim(), VariablesWeb.AuthKey)) <=4)
                {
                    BETreeView seccionItemEvaluacion = new BETreeView();
                    seccionItemEvaluacion.id = oMaeFaseCertificacion.XID_FASE_CERTIFICACION;
                    seccionItemEvaluacion.text = string.Format("ITEMS DE EVALUACIÓN ADJUNTADOS EN {0}: {1}", oMaeFaseCertificacion.DESCRIPCION_CORTA, oMaeFaseCertificacion.DESCRIPCION);
                    seccionItemEvaluacion.expanded = true;
                    seccionItemEvaluacion.spriteCssClass = "folder";
                    seccionItemEvaluacion.items = new List<BETreeView>();
                    oBETreeView.items.Add(seccionItemEvaluacion);

                    foreach (var oGenmAdjuntoCertif in ListGendHAdjuntoItemCertif.Where(i => i.XID_FASE_CERTIFICACION == oMaeFaseCertificacion.XID_FASE_CERTIFICACION))
                    {
                        BETreeView itemEvaluacion = new BETreeView();
                        itemEvaluacion.id = oGenmAdjuntoCertif.XID_HADJUNTO_ITEM;
                        itemEvaluacion.esItemEvaluacion = true;
                        itemEvaluacion.text = oGenmAdjuntoCertif.DESC_ADJUNTO;
                        itemEvaluacion.spriteCssClass = Path.GetExtension(oGenmAdjuntoCertif.NOM_FILE) == ".pdf"
                            ? "pdf"
                            : "file";

                        seccionItemEvaluacion.hasChildren = true;
                        seccionItemEvaluacion.items.Add(itemEvaluacion);
                    }
                }

                ListBETreeView.Add(oBETreeView);
            }

            return Json(ListBETreeView, JsonRequestBehavior.AllowGet);
        }

        [UserSystem] 
        public ActionResult DownloadAdjuntoCertif(string xIdAdjuntoCertif = "")
        {
            if (string.IsNullOrWhiteSpace(xIdAdjuntoCertif)) return HttpNotFound();

            T_GENM_ADJUNTO_CERTIF oGenmAdjuntoCertif = new T_GENM_ADJUNTO_CERTIF();
            oGenmAdjuntoCertif.XID_ADJUNTO_CERTIF = xIdAdjuntoCertif;

            oGenmAdjuntoCertif = new T_GENM_ADJUNTO_CERTIF_LN().prd_detalle_documento(oGenmAdjuntoCertif);

            if (oGenmAdjuntoCertif == null) return HttpNotFound();

            string Server = ConfigurationManager.AppSettings["ServidorArchivos"].ToString();
            string Folder = ConfigurationManager.AppSettings["CarpetaAdjuntoCertificaciones"].ToString();
            string Ruta = @"\\"
                + Server + @"\"
                + Folder + @"\"
                + oGenmAdjuntoCertif.NOM_FILE;
            string Extension = Path.GetExtension(oGenmAdjuntoCertif.NOM_FILE);

            if (!System.IO.File.Exists(Ruta)) return HttpNotFound();

            Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
            return File(Ruta, GetMimeType(Extension), oGenmAdjuntoCertif.NOM_FILE);
        }

        [UserSystem] 
        public ActionResult DownloadHAdjuntoItemCertif(string xIdHAdjuntoItemCertif = "")
        {
            if (string.IsNullOrWhiteSpace(xIdHAdjuntoItemCertif)) return HttpNotFound();

            T_GEND_HADJUNTO_ITEM_CERTIF oGendHAdjuntoItemCertif = new T_GEND_HADJUNTO_ITEM_CERTIF();
            oGendHAdjuntoItemCertif.XID_HADJUNTO_ITEM = xIdHAdjuntoItemCertif;

            oGendHAdjuntoItemCertif = new T_GEND_HADJUNTO_ITEM_CERTIF_LN().prd_detalle_documento(oGendHAdjuntoItemCertif);

            if (oGendHAdjuntoItemCertif == null) return HttpNotFound();

            string Server = ConfigurationManager.AppSettings["ServidorArchivos"].ToString();
            string Folder = ConfigurationManager.AppSettings["CarpetaAdjuntoCertificaciones"].ToString();
            string Ruta = @"\\"
                + Server + @"\"
                + Folder + @"\"
                + oGendHAdjuntoItemCertif.NOM_FILE;
            string Extension = Path.GetExtension(oGendHAdjuntoItemCertif.NOM_FILE);

            if (!System.IO.File.Exists(Ruta)) return HttpNotFound();

            Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
            return File(Ruta, GetMimeType(Extension), oGendHAdjuntoItemCertif.NOM_FILE);
        }

        [UserSystem]
        public ActionResult AdjuntarFile(string xid_certif_reuniones, string xid_proceso_certificacion)
        {
            //EVALUAMOS LA FASE DE CERTIFICACION 
            T_GEND_PROCESO_CERTIFICACION obj_Proceso = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Corta(xid_proceso_certificacion);
            T_GENM_ADJUNTO_CERTIF o_TGENM_ADJUNTO_CERTIF = null;

            o_TGENM_ADJUNTO_CERTIF = new T_GENM_ADJUNTO_CERTIF_LN().prd_det_respuesta(xid_certif_reuniones);

            if (o_TGENM_ADJUNTO_CERTIF != null)
            {
                o_TGENM_ADJUNTO_CERTIF.XID_CERTIF_REUNION = xid_certif_reuniones;
                ViewBag.Documento = o_TGENM_ADJUNTO_CERTIF.DESC_TRAMITE;
                ViewBag.Fecha_Documento = o_TGENM_ADJUNTO_CERTIF.STR__FEC_OFICIO;
                ViewBag.Observacion = o_TGENM_ADJUNTO_CERTIF.RESUMEN_RESPUESTA;
                o_TGENM_ADJUNTO_CERTIF.TIENE_RESPUESTA = true;
            }
            else
            {
                o_TGENM_ADJUNTO_CERTIF = new T_GENM_ADJUNTO_CERTIF();
                o_TGENM_ADJUNTO_CERTIF.XID_CERTIF_REUNION = xid_certif_reuniones;
                o_TGENM_ADJUNTO_CERTIF.TIENE_RESPUESTA = false;
                ViewBag.Documento = "No Aplica";
                ViewBag.Fecha_Documento = "No Aplica";
                ViewBag.Observacion = "No se ha respondido aún a esta actividad";
            }

            o_TGENM_ADJUNTO_CERTIF.ORDEN = obj_Proceso.ORDEN_FASE;
            o_TGENM_ADJUNTO_CERTIF.FASE_CERTIFICACION_ACTUAL = obj_Proceso.FASE_CERTIFICACION_ACTUAL;
            o_TGENM_ADJUNTO_CERTIF.NRO_CERTIFICADO = obj_Proceso.NRO_CERTIFICADO;

            return PartialView("_AdjuntarFile", o_TGENM_ADJUNTO_CERTIF);
        }

        [UserSystemAttribute]
        public ActionResult AdjuntarHFile(string xid_hdesignacion_reunion, string xid_orden)
        {
            string xid_respuesta_reunion = "";
            T_GEND_HADJUNTO_ITEM_CERTIF o_TGEND_HADJUNTO_ITEM_CERTIF = new T_GEND_HADJUNTO_ITEM_CERTIF();

            o_TGEND_HADJUNTO_ITEM_CERTIF.XID_HDESIGNACION_RESPUESTA = xid_hdesignacion_reunion;
            o_TGEND_HADJUNTO_ITEM_CERTIF.XID_ORDEN = xid_orden;
            o_TGEND_HADJUNTO_ITEM_CERTIF.ORDEN = CShrapEncryption.DecryptString(o_TGEND_HADJUNTO_ITEM_CERTIF.XID_ORDEN.Trim(), VariablesWeb.AuthKey);
            T_GENM_RESPUESTA_REUNION o_TGEM_RESPUESTA_REUNION = new T_GENM_RESPUESTA_REUNION_LN().prd_select_fase_actual_cert(xid_respuesta_reunion, xid_hdesignacion_reunion);
            o_TGEND_HADJUNTO_ITEM_CERTIF.FASE_CERTIFICACION_ACTUAL = o_TGEM_RESPUESTA_REUNION.ORDEN;
            o_TGEND_HADJUNTO_ITEM_CERTIF.NRO_CERTIFICADO = o_TGEM_RESPUESTA_REUNION.NRO_CERTIFICADO;

            return PartialView("_AdjuntarHFile", o_TGEND_HADJUNTO_ITEM_CERTIF);

        }

        [UserSystemAttribute]
        public ActionResult HRespuestasXItem(string xid_certif_reuniones, string xid_proceso_certificacion)
        {
            //EVALUAMOS LA FASE DE CERTIFICACION 
            T_GEND_PROCESO_CERTIFICACION obj_Proceso = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Corta(xid_proceso_certificacion);
            T_GEND_HDESIGNACION_RESPUESTA o_GEND_HDR_ID_DESIGNACION_REUNION = new T_GEND_HDESIGNACION_RESPUESTA_LN().prd_Get_IdDesignacionReunion(xid_certif_reuniones);
            T_GEND_HDESIGNACION_RESPUESTA o_GEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA();

            if (o_GEND_HDR_ID_DESIGNACION_REUNION.XID_DESIGNACION_REUNION != null)
            {
                o_GEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA_LN().prd_Cab_HDesignacion(o_GEND_HDR_ID_DESIGNACION_REUNION.XID_DESIGNACION_REUNION);
                o_GEND_HDESIGNACION_RESPUESTA.XID_ORDEN = CShrapEncryption.EncryptString(o_GEND_HDESIGNACION_RESPUESTA.ORDEN_FASE.ToString().Trim(), VariablesWeb.AuthKey);
            }
            else
            {
                List<BEAutocomplete> l_Versiones = new List<BEAutocomplete>();
                o_GEND_HDESIGNACION_RESPUESTA.RUC = obj_Proceso.RUC;
                o_GEND_HDESIGNACION_RESPUESTA.RAZON_SOCIAL = obj_Proceso.RAZON_SOCIAL;
                o_GEND_HDESIGNACION_RESPUESTA.DESC_PROCESO = obj_Proceso.DESC_PROCESO;
                o_GEND_HDESIGNACION_RESPUESTA.ORDEN_FASE = obj_Proceso.ORDEN_FASE;
                o_GEND_HDESIGNACION_RESPUESTA.l_Autocomplete = l_Versiones;
            }
            
            return PartialView("_HRespuestasXItem", o_GEND_HDESIGNACION_RESPUESTA);
        }

        [UserSystem]
        public JsonResult RemoveAdjunto(string xid_adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_ADJUNTO_CERTIF objAdjunto = new T_GENM_ADJUNTO_CERTIF();

                objAdjunto.XID_ADJUNTO_CERTIF = xid_adjunto;
                objAdjunto.FEC_ACT = DateTime.Now;
                objAdjunto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                result = new T_GENM_ADJUNTO_CERTIF_LN().prd_elimina_Adjunto(objAdjunto);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public JsonResult RemoveHAdjunto(string xid_adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_HADJUNTO_ITEM_CERTIF objAdjunto = new T_GEND_HADJUNTO_ITEM_CERTIF();

                objAdjunto.XID_HADJUNTO_ITEM = xid_adjunto;
                objAdjunto.FEC_ACT = DateTime.Now;
                objAdjunto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                result = new T_GEND_HADJUNTO_ITEM_CERTIF_LN().prd_elimina_HAdjunto(objAdjunto);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
