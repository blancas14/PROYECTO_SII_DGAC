using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class TramitePVNController : baseController
    {
        //
        // GET: /TramitePVN/

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT();
            o_GENM_PERMISO_VUELO_AUT.l_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Pagina_Situacion_Permiso("",1,999);

            ViewBag.TipoAutorizacion = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey));
            ViewBag.FechaHoy = DateTime.Now.ToString("MMMMM yyyy");
            return View(o_GENM_PERMISO_VUELO_AUT);
        }

        [UserSystem]
        public ActionResult ListarConceptoPagoOnlinePVN(string FECHA_TRAMITE, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, int page = 0, int pageSize = 10)
        {

            FECHA_TRAMITE = DataUtil.StringToDateParseExact(FECHA_TRAMITE, "ddd MMM dd yyyy HH:mm:ss 'GMT'zzz", "yyyyMM");


            //LISTA PERMISO DE VUELO NACIONAL
            List<BETramitePVN> l_GEND_CONCEPTO_PAGO_ONLINE = new T_GENM_AUTORIZACION_LN().prd_pag_concepto_pago_online(FECHA_TRAMITE,TIPO_AUTORIZACION,NRO_TRAMITE,RAZON_SOCIAL,SOLICITANTE,"", page, pageSize, 1);
            //List<BETramitePVN> l_GEND_CONCEPTO_PAGO_ONLINE = new T_GENM_AUTORIZACION_LN().prd_pag_concepto_pago_online(RAZON_SOCIAL,page, pageSize,1);

            pageSize = l_GEND_CONCEPTO_PAGO_ONLINE.Count == 0 ? 0 : l_GEND_CONCEPTO_PAGO_ONLINE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_CONCEPTO_PAGO_ONLINE }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarConceptoPagoOnlinePVI(string FECHA_TRAMITE, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10)
        {
            FECHA_TRAMITE = DataUtil.StringToDateParseExact(FECHA_TRAMITE, "ddd MMM dd yyyy HH:mm:ss 'GMT'zzz", "yyyyMM");
            //LISTA PERMISO DE VUELO INTERNACIONAL
            //List<BETramitePVN> l_GEND_CONCEPTO_PAGO_ONLINE =new List<BETramitePVN>();// new T_GENM_AUTORIZACION_LN().prd_pag_concepto_pago_online(RAZON_SOCIAL, page, pageSize, 2);
            List<BETramitePVN> l_GEND_CONCEPTO_PAGO_ONLINE = new T_GENM_AUTORIZACION_LN().prd_pag_concepto_pago_online(FECHA_TRAMITE, TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, 2);
            pageSize = l_GEND_CONCEPTO_PAGO_ONLINE.Count == 0 ? 0 : l_GEND_CONCEPTO_PAGO_ONLINE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_CONCEPTO_PAGO_ONLINE }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarSolicitudPVI(string FECHA_TRAMITE, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10)
        {
            FECHA_TRAMITE = DataUtil.StringToDateParseExact(FECHA_TRAMITE, "ddd MMM dd yyyy HH:mm:ss 'GMT'zzz", "yyyyMM");
            //LISTA PERMISO DE VUELO INTERNACIONAL
            //List<BETramitePVN> l_GEND_CONCEPTO_PAGO_ONLINE =new List<BETramitePVN>();// new T_GENM_AUTORIZACION_LN().prd_pag_concepto_pago_online(RAZON_SOCIAL, page, pageSize, 2);
            List<BETramitePVN> l_GEND_CONCEPTO_PAGO_ONLINE = new T_GENM_AUTORIZACION_LN().PRD_LISTA_BANDEJA_TRAMITE_PVI(FECHA_TRAMITE, TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, 2);
            pageSize = l_GEND_CONCEPTO_PAGO_ONLINE.Count == 0 ? 0 : l_GEND_CONCEPTO_PAGO_ONLINE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_CONCEPTO_PAGO_ONLINE }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ListarAccionesPV(string XID_PERMISO_VUELO, string XCONT_PERMISO, int page = 0, int pageSize = 10)
        {
            //LISTA PERMISO DE VUELO NACIONAL
            List<T_GENM_PASO_PERMISO_AUT> l_GEND_CONCEPTO_PAGO_ONLINE = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_PAG_ACCIONES_SOLICITUD_AUT(XID_PERMISO_VUELO, XCONT_PERMISO, page, pageSize);

            pageSize = l_GEND_CONCEPTO_PAGO_ONLINE.Count == 0 ? 0 : l_GEND_CONCEPTO_PAGO_ONLINE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_CONCEPTO_PAGO_ONLINE }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult Download_Report(string xid_PermisoVuelo)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "Empresas/RptConstanciaTramitePVN.rdl";
                beReporte.RUTA_REPORTE = "";
                string _id_Pago = CShrapEncryption.DecryptString(xid_PermisoVuelo, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERMISO_VUELO", Str_Value = _id_Pago });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

                return File(beReporte.REPORTE, System.Net.Mime.MediaTypeNames.Application.Pdf, "ConstanciaTramite.pdf");
            }
            catch (Exception ex)
            {
                message = "Error al descargar el reporte." + ex.ToString();
                return HttpNotFound();
            }
        }

        [UserSystem]
        public ActionResult DetalleTramite(string xid = "")
        {
            T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT();
            o_GENM_PERMISO_VUELO_AUT.XCONT_PERMISO = xid;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_MSELECT_PERMISO_VUELO_AUT(o_GENM_PERMISO_VUELO_AUT);

            ViewBag.FLG_TRASLADO_FERRY = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.o_GENM_PERMISO_AMBITO_AUT.XID_TIPO_AUTORIZACION, VariablesWeb.AuthKey)) == (int)EnumAutNac.Traslado_Ferry ? true : false;

            if (Request.IsAjaxRequest())
            {
                return PartialView("_DetalleTramite", o_GENM_PERMISO_VUELO_AUT);
            }
            else
            {
                return View(o_GENM_PERMISO_VUELO_AUT);
            }

        }

        [UserSystem]
        public ActionResult DownloadDocumento(string XID_FILE_PERMISO_AUT)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string path = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFilePermisoVueloAutNac"];
                string Ruta = @"\\" + server + @"\" + path;

                var o_Documento = new T_GEND_FILE_PERMISO_AUT();
                o_Documento.XID_FILE_PERMISO_AUT = XID_FILE_PERMISO_AUT;
                o_Documento = new T_GEND_FILE_PERMISO_AUT_LN().prd_detalle_documento(o_Documento);
                string ContentType = MimeMapping.GetMimeMapping(o_Documento.DESC_FILE);

                Ruta = Ruta + @"\" + o_Documento.DESC_FILE;

                if (System.IO.File.Exists(Ruta))
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(Ruta);
                    return File(Ruta, ContentType, o_Documento.NOMBRE_ARCHIVO);
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception )
            {
                return HttpNotFound();  
            }
            
        }

        [UserSystemAttribute]
        public ActionResult TrazabilidadPV(string XID_PERMISO_VUELO = "", string XCONT_PERMISO = "")
        {
            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
            o_GENM_PERMISO_VUELO_AUT.XCONT_SOLICITUD_PERMISO = XCONT_PERMISO;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);
            
            #region SITUACIONES COMPROMETEDORAS
            //listado de situaciones Conprometedoras 
            List<int> l_acciones_comprometedoras = new List<int>();
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.APROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.DESAPROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.EN_MODIFICACION);

            ViewBag.FLG_CONPROMETIDO = l_acciones_comprometedoras.Contains(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)));
               
            #endregion

            //PERMISO DE VUELO EMITIDO
            ViewBag.FLG_EMITIDO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EMITIDO ? true : false;


            return View(o_GENM_PERMISO_VUELO_AUT);
        }

        [UserSystemAttribute]
        public ActionResult DerivarPVN(string Index = "")
        {
            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT_FINAL = new T_GENM_DERIVACION_PERMISO_AUT();
            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = null;
            o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT_LN().PRD_LISTA_COLABORADOR_DERIVA();

            if (o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT.Count()>0)
            {
                List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;

                foreach (T_MAE_PV_AREA_EVALUACION item_Area in o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT)
                {
                    o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                    o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = item_Area.XID_PV_AREA_EVALUACION;
                    o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = item_Area.DESCRIPCION;

                    l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();
                    foreach (T_GENM_PV_AUTOR_EVALUACION item_Evaluador in item_Area.l_GENM_PV_AUTOR_EVALUACION.Where(p => p.XID_PV_AREA_EVALUACION == item_Area.XID_PV_AREA_EVALUACION))
                    {
                        o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                        o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = item_Evaluador.XID_PV_AUTOR_EVALUACION;
                        o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = item_Evaluador.XID_USUARIO;
                        o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = item_Evaluador.NOMBRE_EVALUADOR;
                        o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = item_Evaluador.XID_PV_AREA_EVALUACION;
                        o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = item_Evaluador.COORDINACION;

                        string foto = "";
                        DirectoryEntry DomainUser = ValidDirectory.UserEntry(item_Evaluador.LOGIN);
                        
                        if(DomainUser!= null)
                        {
                            foto = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                            o_GENM_AUTOR_EVALUACION_AUT.FOTO = item_Evaluador.FOTO + foto.ToString();
                        }
                        else
                        {
                            foto = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                            o_GENM_AUTOR_EVALUACION_AUT.FOTO = item_Evaluador.FOTO + foto.ToString();
                        }

                        

                        l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                    }

                    o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                    l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                }

                o_GENM_DERIVACION_PERMISO_AUT_FINAL.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;
            }

            o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_PERMISO_VUELO = Index;

            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = Index;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);

            ViewBag.STR_EXPEDIENTE_TUPA = o_GENM_PERMISO_VUELO_AUT.STR_EXPEDIENTE_TUPA;
            ViewBag.RAZON_SOCIAL = o_GENM_PERMISO_VUELO_AUT.RAZON_SOCIAL;
            ViewBag.DESC_AMBITO = o_GENM_PERMISO_VUELO_AUT.DESC_AMBITO;
            ViewBag.DESC_TIPO_AUTORIZACION = o_GENM_PERMISO_VUELO_AUT.DESC_AUTORIZACION;
            ViewBag.DESC_ACTIVIDAD = o_GENM_PERMISO_VUELO_AUT.DESC_ACTIVIDAD;

            ViewBag.Fecha_Deriva = Variables.FechaHoy.ToString("dd/MM/yyyy");

            return PartialView("_DerivarPVN", o_GENM_DERIVACION_PERMISO_AUT_FINAL);
        }

        [UserSystemAttribute]
        public ActionResult HDerivarPVN(string XID_PERMISO_VUELO = "", string XID_PASO_PERMISO_AUT = "", string DateDeriva = "")
        {
            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT_FINAL = new T_GENM_DERIVACION_PERMISO_AUT();
            
            
            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = null;
            o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT_LN().PRD_LISTA_COLABORADOR_H_DERIVA(XID_PERMISO_VUELO, DateDeriva);

            if (o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT.Count() > 0)
            {
                List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;

                foreach (T_MAE_PV_AREA_EVALUACION item_Area in o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT)
                {
                    o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                    o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = item_Area.XID_PV_AREA_EVALUACION;
                    o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = item_Area.DESCRIPCION;

                    l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();
                    foreach (T_GENM_PV_AUTOR_EVALUACION item_Evaluador in item_Area.l_GENM_PV_AUTOR_EVALUACION.Where(p => p.XID_PV_AREA_EVALUACION == item_Area.XID_PV_AREA_EVALUACION))
                    {
                        o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                        o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = item_Evaluador.XID_PV_AUTOR_EVALUACION;
                        o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = item_Evaluador.XID_USUARIO;
                        o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = item_Evaluador.NOMBRE_EVALUADOR;
                        o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = item_Evaluador.XID_PV_AREA_EVALUACION;
                        o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = item_Evaluador.COORDINACION;

                        string foto = "";
                        DirectoryEntry DomainUser = ValidDirectory.UserEntry(item_Evaluador.LOGIN);

                        if (DomainUser != null)
                        {
                            foto = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                            o_GENM_AUTOR_EVALUACION_AUT.FOTO = item_Evaluador.FOTO + foto.ToString();
                        }
                        else
                        {
                            foto = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                            o_GENM_AUTOR_EVALUACION_AUT.FOTO = item_Evaluador.FOTO + foto.ToString();
                        }



                        l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                    }

                    o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                    l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                }

                o_GENM_DERIVACION_PERMISO_AUT_FINAL.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;
            }

            o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_PERMISO_VUELO = XID_PERMISO_VUELO;

            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_MSELECT_PASO_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT, XID_PASO_PERMISO_AUT);

            ViewBag.STR_EXPEDIENTE_TUPA = o_GENM_PERMISO_VUELO_AUT.STR_EXPEDIENTE_TUPA;
            ViewBag.RAZON_SOCIAL = o_GENM_PERMISO_VUELO_AUT.RAZON_SOCIAL;
            ViewBag.DESC_AMBITO = o_GENM_PERMISO_VUELO_AUT.DESC_AMBITO;
            ViewBag.DESC_TIPO_AUTORIZACION = o_GENM_PERMISO_VUELO_AUT.DESC_AUTORIZACION;
            ViewBag.DESC_ACTIVIDAD = o_GENM_PERMISO_VUELO_AUT.DESC_ACTIVIDAD;

            ViewBag.Fecha_Deriva = o_GENM_PERMISO_VUELO_AUT.STR_FECHA_DERIVA;
            ViewBag.STR_OBS_DERIVA = o_GENM_PERMISO_VUELO_AUT.STR_OBS_DERIVA;
            
            return PartialView("_HDerivarPVN", o_GENM_DERIVACION_PERMISO_AUT_FINAL);
        }

        public bool ValidaSaveDerivacionPVN(T_GENM_DERIVACION_PERMISO_AUT objDerivacion, List<T_MAE_PV_AREA_EVALUACION> L_Area)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = objDerivacion.OBSERVACION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("OBSERVACION", "Debe Ingresar una Observacion");
            }
            if(L_Area!=null)
            {
                if(L_Area.Count()==0)
                {
                    ModelState.AddModelError("OBSERVACION", "Debe seleccionar por lo menos un área colaboradora");
                }
            }
            else
            {
                ModelState.AddModelError("OBSERVACION", "Debe seleccionar por lo menos un área colaboradora");
            }

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public JsonResult SaveDerivacionPVN(T_GENM_DERIVACION_PERMISO_AUT objDerivacion, List<T_MAE_PV_AREA_EVALUACION> L_Area)
        {
            var valido = ValidaSaveDerivacionPVN(objDerivacion, L_Area);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {

                string L_AreaColaboradora = "";

                try
                {
                    objDerivacion.FEC_REG = DateTime.Now;
                    objDerivacion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objDerivacion.XID_DERIVACION_PERMISO_AUT).Trim().Equals(string.Empty))
                    {
                        objDerivacion.FEC_REG = Variables.FechaHoy;
                        objDerivacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDerivacion.FLG_ESTADO = true;

                        //SERIALIZAMOS LAS AREAS EVALUADORAS
                        foreach (T_MAE_PV_AREA_EVALUACION Area in L_Area)
                        {
                            L_AreaColaboradora = L_AreaColaboradora + CShrapEncryption.DecryptString(Area.XID_PV_AREA_EVALUACION, VariablesWeb.AuthKey)+",";
                        }

                        L_AreaColaboradora = L_AreaColaboradora.Substring(0, L_AreaColaboradora.Length - 1);

                        result = new T_GENM_DERIVACION_PERMISO_AUT_LN().PRD_INSERTA_DERIVACION_ORIGEN(objDerivacion, L_AreaColaboradora);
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
            } 
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        public ActionResult SituacionPVN(string xid = "")
        {


            int cant_areas = 0;
            int area_jefe = 0;
            int cant_aprobaciones_success = 0;

            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT_FINAL = new T_GENM_DERIVACION_PERMISO_AUT();
            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();
            string xid_area_evaluadora = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
            o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT_LN().PRD_SITUACION_SOLICITUD_PVN(xid, xid_area_evaluadora);

            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = xid;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);
            ViewBag.STR_EXPEDIENTE_TUPA = o_GENM_PERMISO_VUELO_AUT.STR_EXPEDIENTE_TUPA;
            ViewBag.RAZON_SOCIAL = o_GENM_PERMISO_VUELO_AUT.RAZON_SOCIAL;
            ViewBag.DESC_AMBITO = o_GENM_PERMISO_VUELO_AUT.DESC_AMBITO;
            ViewBag.DESC_TIPO_AUTORIZACION = o_GENM_PERMISO_VUELO_AUT.DESC_AUTORIZACION;
            ViewBag.DESC_ACTIVIDAD = o_GENM_PERMISO_VUELO_AUT.DESC_ACTIVIDAD;

            /**/

            List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
            T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
            List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
            T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;

            foreach (T_MAE_PV_AREA_EVALUACION item_Area in o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT)
            {
                o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = item_Area.XID_PV_AREA_EVALUACION;
                o_T_MAE_AREA_EVALUACION_AUT.ID_PV_AREA_EVALUACION = item_Area.ID_PV_AREA_EVALUACION;
                o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = item_Area.DESCRIPCION;

                l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();
                foreach (T_GENM_PV_AUTOR_EVALUACION item_Evaluador in item_Area.l_GENM_PV_AUTOR_EVALUACION.Where(p => p.XID_PV_AREA_EVALUACION == item_Area.XID_PV_AREA_EVALUACION))
                {
                    o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                    o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = item_Evaluador.XID_PV_AUTOR_EVALUACION;
                    o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = item_Evaluador.XID_USUARIO;
                    o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = item_Evaluador.NOMBRE_EVALUADOR;
                    o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = item_Evaluador.XID_PV_AREA_EVALUACION;
                    o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = item_Evaluador.COORDINACION;
                    o_GENM_AUTOR_EVALUACION_AUT.FLG_RESPONDIDO = item_Evaluador.FLG_RESPONDIDO;
                    o_GENM_AUTOR_EVALUACION_AUT.XID_HDERIVACION_PERMISO_AUT = item_Evaluador.XID_HDERIVACION_PERMISO_AUT;

                    o_GENM_AUTOR_EVALUACION_AUT.FLG_APROBADO = item_Evaluador.FLG_APROBADO;

                    if (o_GENM_AUTOR_EVALUACION_AUT.FLG_APROBADO)
                        cant_aprobaciones_success++;
                   

                    string foto = "";
                    
                    DirectoryEntry DomainUser = ValidDirectory.UserEntry(item_Evaluador.LOGIN);

                    if (DomainUser != null)
                    {
                        foto = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        o_GENM_AUTOR_EVALUACION_AUT.FOTO = item_Evaluador.FOTO + foto.ToString();
                    }
                    else
                    {
                        foto = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        o_GENM_AUTOR_EVALUACION_AUT.FOTO = item_Evaluador.FOTO + foto.ToString();
                    }

                    l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                }

                o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
            }
            o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_PERMISO_VUELO = xid;
            o_GENM_DERIVACION_PERMISO_AUT_FINAL.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;

            ViewBag.OBSERVACION = DataUtil.NullString(o_GENM_DERIVACION_PERMISO_AUT.OBSERVACION).Length == 0 ? "-" : DataUtil.NullString(o_GENM_DERIVACION_PERMISO_AUT.OBSERVACION);
            ViewBag.Fecha_Deriva = o_GENM_DERIVACION_PERMISO_AUT.FEC_REG.Year == 1 ? "-" : o_GENM_DERIVACION_PERMISO_AUT.FEC_REG.ToString("dd/MM/yyyy hh:mm:ss tt");
            ViewBag.USUARIO_SOLICITA = DataUtil.NullString(o_GENM_DERIVACION_PERMISO_AUT.USUARIO_SOLICITA).Length == 0 ? "-" : DataUtil.NullString(o_GENM_DERIVACION_PERMISO_AUT.USUARIO_SOLICITA);

            /**************************************************/
            /*VERIFICAMOS LA OPCION DE DERIVAR AL DIRECTOR DCA*/
            /**************************************************/

            //Cantidad de cant_areas colaboradoras (excepto el area del jefe)
            cant_areas = o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT.Where(p => p.ID_PV_AREA_EVALUACION != (int)EnumEvaluador.DCA).Count();
            //contar el area del jefe
            area_jefe = o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT.Where(p => p.ID_PV_AREA_EVALUACION == (int)EnumEvaluador.DCA).Count();

            
            if (area_jefe > 0)
            {
                ViewBag.FLG_DERIVA_DIRECTOR = false;
                ViewBag.APROBAR_PVN = true;
                ViewBag.IMPRIMIR_PVN = true;
            }
            else
            {
                if (cant_areas == cant_aprobaciones_success)
                    ViewBag.FLG_DERIVA_DIRECTOR = true;
                else
                    ViewBag.FLG_DERIVA_DIRECTOR = false;

                ViewBag.APROBAR_PVN = false;
                ViewBag.IMPRIMIR_PVN = false;
            }

            //PERMISO DE VUELO COMPROMETIDO
            #region SITUACIONES COMPROMETEDORAS
            //listado de situaciones Conprometedoras 
            List<int> l_acciones_comprometedoras = new List<int>();
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.APROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.DESAPROBADO);
            l_acciones_comprometedoras.Add((int)EnumSituacionPermiso.EN_MODIFICACION);

            ViewBag.FLG_CONPROMETIDO = l_acciones_comprometedoras.Contains(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)));

            #endregion

            //PERMISO DE VUELO APROBADO
            ViewBag.FLG_APROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.APROBADO ? true : false;
            ViewBag.FLG_DESAPROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.DESAPROBADO ? true : false;
            //PERMISO DE VUELO EMITIDO
            ViewBag.FLG_EMITIDO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EMITIDO ? true : false;


            List<T_MAE_PV_SITUACION_PERMISO> l_situacion = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Pagina_Situacion_Permiso("", 1, 999).Where(p => p.XID_PV_SITUACION_PERMISO.Equals(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO)).ToList();
            T_MAE_PV_SITUACION_PERMISO o_MAE_SITUACION_PERMISO_AUT = new T_MAE_PV_SITUACION_PERMISO() { 
                DESCRIPCION_ESP=l_situacion.First().DESCRIPCION_ESP,
                COLOR = l_situacion.First().COLOR,
                XID_PV_SITUACION_PERMISO = l_situacion.First().XID_PV_SITUACION_PERMISO
            };

            o_GENM_DERIVACION_PERMISO_AUT_FINAL.o_MAE_PV_SITUACION_PERMISO = o_MAE_SITUACION_PERMISO_AUT;
            o_GENM_DERIVACION_PERMISO_AUT_FINAL.XCONT_PERMISO = o_GENM_PERMISO_VUELO_AUT.XCONT_SOLICITUD_PERMISO;

            return View(o_GENM_DERIVACION_PERMISO_AUT_FINAL);
        }


        [UserSystemAttribute]
        public ActionResult ViewColaboracion(string xid_hderivacion_permiso_aut = "")
        {
            T_GEND_HDERIVACION_PERMISO_AUT o_GEND_HDERIVACION_PERMISO_AUT = new T_GEND_HDERIVACION_PERMISO_AUT();
            o_GEND_HDERIVACION_PERMISO_AUT.XID_HDERIVACION_PERMISO_AUT = xid_hderivacion_permiso_aut;

            o_GEND_HDERIVACION_PERMISO_AUT = new T_GEND_HDERIVACION_PERMISO_AUT_LN().PRD_MSELECT_COLABORACION_AUT(o_GEND_HDERIVACION_PERMISO_AUT);

            return PartialView("_ViewColaboracion", o_GEND_HDERIVACION_PERMISO_AUT);
        }

        [UserSystemAttribute]
        public ActionResult DownloadDocColaboracion(string XID_ARCHIVO_EVALUACION_AUT, string XID_PERMISO_VUELO)
        {

            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string path = "";
            if(o_GENM_PERMISO_VUELO_AUT.ID_TIPO_AMBITO==1)
                path = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesColaboracionAutNac"];
            else
                path = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesColaboracionAutInt"];
            
            string Ruta = @"\\" + server + @"\" + path;

            var o_Documento = new T_GENM_ARCHIVO_EVALUACION_AUT();
            o_Documento.XID_ARCHIVO_EVALUACION_AUT = XID_ARCHIVO_EVALUACION_AUT;
            o_Documento = new T_GENM_ARCHIVO_EVALUACION_AUT_LN().PRD_DETALLE_DOC_EVALUACION(o_Documento);
            Ruta = Ruta + @"\" + o_Documento.DESC_FILE;
            string extension = Path.GetExtension(o_Documento.NOMBRE_ARCHIVO).ToLower();
            byte[] bytes = System.IO.File.ReadAllBytes(Ruta);
            return File(Ruta, extension, o_Documento.NOMBRE_ARCHIVO);
        }

        [UserSystemAttribute]
        public ActionResult DerivarJefePVN(string XID_PERMISO_VUELO = "")
        {

            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT_FINAL = new T_GENM_DERIVACION_PERMISO_AUT();
            T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = null;

            o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT_LN().PRD_LISTA_COLABORADOR_DERIVA_JEFE();

            if (o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT.Count() > 0)
            {
                List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;

                foreach (T_MAE_PV_AREA_EVALUACION item_Area in o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT)
                {
                    o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                    o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = item_Area.XID_PV_AREA_EVALUACION;
                    o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = item_Area.DESCRIPCION;

                    l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();
                    foreach (T_GENM_PV_AUTOR_EVALUACION item_Evaluador in item_Area.l_GENM_PV_AUTOR_EVALUACION.Where(p => p.XID_PV_AREA_EVALUACION == item_Area.XID_PV_AREA_EVALUACION))
                    {
                        o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                        o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = item_Evaluador.XID_PV_AUTOR_EVALUACION;
                        o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = item_Evaluador.XID_USUARIO;
                        o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = item_Evaluador.NOMBRE_EVALUADOR;
                        o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = item_Evaluador.XID_PV_AREA_EVALUACION;
                        o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = item_Evaluador.COORDINACION;

                        string foto = "";
                        DirectoryEntry DomainUser = ValidDirectory.UserEntry(item_Evaluador.LOGIN);

                        if (DomainUser != null)
                        {
                            foto = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                            o_GENM_AUTOR_EVALUACION_AUT.FOTO = item_Evaluador.FOTO + foto.ToString();
                        }
                        else
                        {
                            foto = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                            o_GENM_AUTOR_EVALUACION_AUT.FOTO = item_Evaluador.FOTO + foto.ToString();
                        }



                        l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                    }

                    o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                    l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                }

                o_GENM_DERIVACION_PERMISO_AUT_FINAL.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;
            }

            o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_PERMISO_VUELO = XID_PERMISO_VUELO;

            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);

            ViewBag.STR_EXPEDIENTE_TUPA = o_GENM_PERMISO_VUELO_AUT.STR_EXPEDIENTE_TUPA;
            ViewBag.RAZON_SOCIAL = o_GENM_PERMISO_VUELO_AUT.RAZON_SOCIAL;
            ViewBag.DESC_AMBITO = o_GENM_PERMISO_VUELO_AUT.DESC_AMBITO;
            ViewBag.DESC_TIPO_AUTORIZACION = o_GENM_PERMISO_VUELO_AUT.DESC_AUTORIZACION;
            ViewBag.DESC_ACTIVIDAD = o_GENM_PERMISO_VUELO_AUT.DESC_ACTIVIDAD;

            ViewBag.Fecha_Deriva = Variables.FechaHoy.ToString("dd/MM/yyyy");

            return PartialView("_DerivarJefePVN", o_GENM_DERIVACION_PERMISO_AUT_FINAL);
        }

        public bool ValidaSaveDerivacion_JefePVN(T_GENM_DERIVACION_PERMISO_AUT objDerivacion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = objDerivacion.OBSERVACION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("OBSERVACION", "Debe Ingresar una Observacion");
            }

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public JsonResult SaveDerivacionJefePVN(T_GENM_DERIVACION_PERMISO_AUT objDerivacion)
        {
            var valido = ValidaSaveDerivacion_JefePVN(objDerivacion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    objDerivacion.FEC_REG = DateTime.Now;
                    objDerivacion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objDerivacion.XID_DERIVACION_PERMISO_AUT).Trim().Equals(string.Empty))
                    {
                        objDerivacion.FEC_REG = Variables.FechaHoy;
                        objDerivacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDerivacion.FLG_ESTADO = true;
                        result = new T_GENM_DERIVACION_PERMISO_AUT_LN().PRD_INSERTA_DERIVACION_JEFE(objDerivacion);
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
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        public ActionResult AprobarPV(string Index = "")
        {
            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = Index;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(((int)EnumSituacionPermiso.APROBADO).ToString(), VariablesWeb.AuthKey);

            return PartialView("_AprobarPV", o_GENM_PERMISO_VUELO_AUT);
        }

        [UserSystemAttribute]
        public ActionResult DesaprobarPV(string Index = "")
        {
            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = Index;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(((int)EnumSituacionPermiso.DESAPROBADO).ToString(), VariablesWeb.AuthKey);

            return PartialView("_DesaprobarPV", o_GENM_PERMISO_VUELO_AUT);
        }

        [UserSystemAttribute]
        public ActionResult ModificaPV(string Index = "")
        {
            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = Index;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(((int)EnumSituacionPermiso.EN_MODIFICACION).ToString(), VariablesWeb.AuthKey);

            //PAGINA EMAI
            ViewBag.L_CorreoSolicitante = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_PAG_EMAIL_SOLICITANTE_AUT(Index);

            return PartialView("_ModificarPV", o_GENM_PERMISO_VUELO_AUT);
        }

        [UserSystemAttribute]
        public JsonResult SaveIndicaPaso(List<BEParameter> l_Observacion, T_GENM_PASO_PERMISO_AUT o_GENM_PASO_PERMISO_AUT, bool Flg_Notificar = false)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            bool valido = true;

            StringBuilder str_message = new StringBuilder();

            ModelState.Clear();
            if (l_Observacion != null)
            {
                foreach (BEParameter Item in l_Observacion)
                {
                    if (DataUtil.NullString(Item.str_Nombre).Length == 0)
                    {
                        ModelState.AddModelError("Observacion", "Se detectó una observación sin ningun texto, favor de verificar");
                        valido = !valido;
                        break;
                    }
                }
            }
            else
            {
                l_Observacion = new List<BEParameter>();
            }
            

            if (valido)
            {

                try
                {
                    o_GENM_PASO_PERMISO_AUT.FEC_REG = DateTime.Now;
                    o_GENM_PASO_PERMISO_AUT.FEC_ACT = DateTime.Now;

                    if (!DataUtil.NullString(o_GENM_PASO_PERMISO_AUT.XID_PASO_PERMISO_AUT).Trim().Equals(string.Empty))
                    {
                        o_GENM_PASO_PERMISO_AUT.FEC_REG = Variables.FechaHoy;
                        o_GENM_PASO_PERMISO_AUT.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_GENM_PASO_PERMISO_AUT.FLG_ESTADO = true;


                         var xEleObservacion = new XElement("ROW",
                               from emp in l_Observacion
                               select new XElement("T_GEND_PASO_PERMISO_AUT",
                                   new XElement("OBSERVACION", emp.str_Nombre)
                                 ));

                        result = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_INSERT_DET_PASO_OBS(o_GENM_PASO_PERMISO_AUT, xEleObservacion);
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
                        //Personalizamos el mensaje
                        //Analizamos la situacion del paso a generar
                        int _situacion = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PASO_PERMISO_AUT.XID_SITUACION_PERMISO_AUT, VariablesWeb.AuthKey));
                        //CONDICION APROBADO
                        if(_situacion == (int)EnumSituacionPermiso.APROBADO)
                        {
                            str_message.Append("<div class='row'><br><div class='col-md-12' align='center'><span class='text-success fa fa-check fa-3x'></span></div></div>");
                            str_message.Append("<div class='row'><div class='col-md-12'><p>Se aprobó satisfactoriamente la solicitud de permiso de vuelo.</p></div></div>");
                        }
                        //CONDICION DESAPROBADO
                        if(_situacion == (int)EnumSituacionPermiso.DESAPROBADO)
                        {
                            str_message.Append("<div class='row'><br><div class='col-md-12' align='center'><span class='text-danger fa fa-trash-o fa-3x'></span></div></div>");
                            str_message.Append("<div class='row'><div class='col-md-12'><p>Se procedió a desaprobar la solicitud de permiso de vuelo.</p></div></div>");
                        }
                        //CONDICION SOLICITUD DE MODIFICACIÓN
                        if(_situacion == (int)EnumSituacionPermiso.EN_MODIFICACION)
                        {
                            str_message.Append("<div class='row'><br><div class='col-md-12' align='center'><span class='text-info fa fa-tachometer fa-3x'></span></div></div>");
                            str_message.Append("<div class='row'><div class='col-md-12'><p>Se procedió a registrar su acción.</p></div></div>");

                            /*
                            if(Flg_Notificar)
                            {
                                string message = "";
                                if (EnviarMensaje_Modificacion(out  message))
                                {
                                    //ENVIAMOS MENSAJE DE MODIFICACION A LOS INVOLUCRADOS

                                }
                                else
                                {
                                    lista.Add("*", message);
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            }
                            */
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
            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index"),
                message = str_message.ToString()
            }, JsonRequestBehavior.AllowGet);

        }

        private bool GetMessageModificacion(List<BEParameter> l_Observacion, T_GENM_PASO_PERMISO_AUT o_GENM_PASO_PERMISO_AUT, bool Flg_Notificar , out string Message)
        {
            bool success = true;
            StringBuilder BodyMessage = null;
            try
            {



                Message = "Se ejecuto con exito";
            }
            catch (Exception ex)
            {
                success = !success;
                Message = ex.Message.ToString();
            }

            


            return success;
        }


        private bool EnviarMensaje_Modificacion(out string message)
        {
            string _message = string.Empty;
            bool flg_modificacion = true;


            message = _message;

            return flg_modificacion;
        }

        [UserSystemAttribute]
        public ActionResult NotificarPV(string index = "")
        {
            BETramitePVN o_BETramitePVN = new BETramitePVN();
            o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = index;

            BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
            o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = o_BETramitePVN.XID_PV_SOLICITUD_PERMISO;
            o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);

            StringBuilder Asunto = new StringBuilder();
            StringBuilder Cuerpo = new StringBuilder();
            string message = "";

            if (Gest_Message_Notification_Aut(index, out  Asunto, out  Cuerpo, out message))
            {
                ViewBag.Asunto = Asunto.ToString();
                ViewBag.Cuerpo = Cuerpo.ToString();
            }
            else
            {
                ViewBag.Asunto = message;
                ViewBag.Cuerpo = message;
            }


            StringBuilder Pie = new StringBuilder();
            Pie.Append("<br><br><img src='" + Variables.LogoMTC_xs + "' /><p align='left'><font size='2px'><strong>Dirección de Certificaciones y Autorizaciones<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");
            ViewBag.Pie = Pie.ToString();

            if (o_BETramitePVN.ID_TIPO_AMBITO == 1)
                ViewBag.Correo = "hcano-prov@mtc.gob.pe";//ConfigurationManager.AppSettings["EmailToPVN"].ToString();
            else
                ViewBag.Correo = "hcano-prov@mtc.gob.pe";//ConfigurationManager.AppSettings["EmailToPVI"].ToString();

            //PAGINA EMAI
            ViewBag.L_CorreoSolicitante = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_PAG_EMAIL_SOLICITANTE_AUT(index);


            //PERMISO DE VUELO APROBADO
            ViewBag.FLG_APROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.APROBADO ? true : false;
            ViewBag.FLG_DESAPROBADO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.DESAPROBADO ? true : false;
            //PERMISO DE VUELO EMITIDO
            ViewBag.FLG_EMITIDO = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EMITIDO ? true : false;
            //PERMISO DE VUELO EN MODIFICACIÓN
            ViewBag.FLG_EN_MODIFICACION = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EN_MODIFICACION ? true : false;

            return PartialView("_NotificarPV", o_BETramitePVN);
        }


        [UserSystemAttribute]
        public ActionResult AddEmail(string table = "")
        {
            T_GENM_SOLICITANTE_PERMISO_AUT o_GENM_SOLICITANTE_PERMISO_AUT = new T_GENM_SOLICITANTE_PERMISO_AUT();
            ViewBag.table = table;
            return PartialView("_AddEmail", o_GENM_SOLICITANTE_PERMISO_AUT);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ValidEmail(List<string> l_correoCC,  string correo = "")
        {
            bool valido = true;
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (!DataUtil.IsValidEmail(correo))
            {
                lista.Add("*", "El correo electrónico no es válido");
                return Json(new
                {
                    rpta = !valido,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            else 
            {
                if (l_correoCC.Count>0)
                if (l_correoCC.Contains(correo))
                {
                    lista.Add("*", "El correo electrónico ya fue incluido");
                    return Json(new
                    {
                        rpta = !valido,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                
            }

            return Json(new
            {
                rpta = valido,
                correo = correo
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveNotificacionPV(T_GENM_NOTIF_PERMISO_AUT o_T_GENM_NOTIF_PERMISO_AUT, List<string> l_Para_Correo, List<string> l_CC_Correo)
        {

            var valido = true;
            string _old_Message = "";
            StringBuilder message_success = new StringBuilder();



            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            StringBuilder _Obs_PV = new StringBuilder();
            
            if (valido)
            {
                try
                {
                    _old_Message = o_T_GENM_NOTIF_PERMISO_AUT.MENSAJE;
                    o_T_GENM_NOTIF_PERMISO_AUT.FEC_REG = Variables.FechaHoy;
                    o_T_GENM_NOTIF_PERMISO_AUT.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_GENM_NOTIF_PERMISO_AUT.FLG_ESTADO = true;
                    
                    //OBTENEMOS CORREO (Para.)
                    foreach (var Para in l_Para_Correo)
                    {
                        o_T_GENM_NOTIF_PERMISO_AUT.CORREO_PARA = o_T_GENM_NOTIF_PERMISO_AUT.CORREO_PARA + Para + ";";
                    }
                    o_T_GENM_NOTIF_PERMISO_AUT.CORREO_PARA = o_T_GENM_NOTIF_PERMISO_AUT.CORREO_PARA.Substring(0, o_T_GENM_NOTIF_PERMISO_AUT.CORREO_PARA.Length - 1);

                    //OBTENEMOS CORREO (Cc.)
                    foreach (var CC in l_CC_Correo)
                    {
                        o_T_GENM_NOTIF_PERMISO_AUT.CORREO_CC = o_T_GENM_NOTIF_PERMISO_AUT.CORREO_CC + CC + ";";
                    }
                    o_T_GENM_NOTIF_PERMISO_AUT.CORREO_CC = o_T_GENM_NOTIF_PERMISO_AUT.CORREO_CC.Substring(0, o_T_GENM_NOTIF_PERMISO_AUT.CORREO_CC.Length - 1);

                    StringBuilder Asunto = new StringBuilder();
                    StringBuilder Cuerpo = new StringBuilder();
                    StringBuilder Cuerpo_mail = new StringBuilder();
                    string message = "";

                    if (Gest_Message_Notification_Aut(o_T_GENM_NOTIF_PERMISO_AUT.XID_PERMISO_VUELO, out  Asunto, out  Cuerpo, out message))
                    {
                        Cuerpo_mail = Cuerpo;
                        o_T_GENM_NOTIF_PERMISO_AUT.ASUNTO = Asunto.ToString();
                        o_T_GENM_NOTIF_PERMISO_AUT.MENSAJE = Cuerpo.ToString();
                        o_T_GENM_NOTIF_PERMISO_AUT.MENSAJE = o_T_GENM_NOTIF_PERMISO_AUT.MENSAJE + "<br>" + _old_Message;
                    }
                    else
                    {
                        o_T_GENM_NOTIF_PERMISO_AUT.ASUNTO = message;
                        o_T_GENM_NOTIF_PERMISO_AUT.MENSAJE = message;
                        o_T_GENM_NOTIF_PERMISO_AUT.MENSAJE = o_T_GENM_NOTIF_PERMISO_AUT.MENSAJE + "<br>" + _old_Message;
                    }


                    if (o_T_GENM_NOTIF_PERMISO_AUT.FLG_INCLUD_COMENTS)
                    {
                        //Obtenemos datos de la cabecera del permiso
                        BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
                        o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = o_T_GENM_NOTIF_PERMISO_AUT.XID_PERMISO_VUELO;
                        o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);

                        //Obtenemos las observaciones incluidas
                        T_GENM_PASO_PERMISO_AUT o_GENM_PASO_PERMISO_AUT = new T_GENM_PASO_PERMISO_AUT();
                        o_GENM_PASO_PERMISO_AUT.XID_PERMISO_VUELO = o_T_GENM_NOTIF_PERMISO_AUT.XID_PERMISO_VUELO;
                        o_GENM_PASO_PERMISO_AUT.XID_SITUACION_PERMISO_AUT = o_GENM_PERMISO_VUELO_AUT.XID_PV_SITUACION_PERMISO;
                        List<T_GEND_PASO_PERMISO_AUT> l_GEND_PASO_PERMISO_AUT = new T_GENM_PASO_PERMISO_AUT_LN().PRD_SEL_OBS_PASO_COMPROMETEDOR(o_GENM_PASO_PERMISO_AUT);

                        if(l_GEND_PASO_PERMISO_AUT.Count>0)
                        {
                            

                            int cont_obs = 0;
                            foreach (T_GEND_PASO_PERMISO_AUT item_Obs in l_GEND_PASO_PERMISO_AUT)
                            {
                                cont_obs++;
                                _Obs_PV.Append("<div class='col-md-12 form-group'>");
                                _Obs_PV.Append("<p>");
                                _Obs_PV.Append("<span><b><u>Observacion N° "+cont_obs.ToString()+"</u></b></span><br>");
                                _Obs_PV.Append("<span>" + DataUtil.NullStringUpper(item_Obs.OBSERVACION) + "</span>");
                                _Obs_PV.Append("</p>");
                                _Obs_PV.Append("</div>");
                            }

                            o_T_GENM_NOTIF_PERMISO_AUT.MENSAJE = o_T_GENM_NOTIF_PERMISO_AUT.MENSAJE + _Obs_PV.ToString();
                        }

                    }


                    result = new T_GENM_NOTIF_PERMISO_AUT_LN().PRD_NOTIF_PERMISO_AUT(o_T_GENM_NOTIF_PERMISO_AUT);
                   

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
                        message_success.Append("<div class='row'>");
                        message_success.Append("<div class='col-md-12' align='center'>");
                        message_success.Append("<span class='fa fa-paper-plane-o fa-3x'></span>");
                        message_success.Append("<div>");
                        message_success.Append("<div class='col-md-12'");
                        message_success.Append("<p><br>" + result["message"].ToString() + "</p>");
                        message_success.Append("<div>");
                        message_success.Append("<div>");


                        //ENVIAMOS EL CORREO
                        byte[] ArrayReport = null;
                        if(o_T_GENM_NOTIF_PERMISO_AUT.FILE_SOLICITUD_ADJUNTO)
                        {
                            ArrayReport = ReportArraySolicitud(result["XCONT_SOLICITUD_PERMISO"].ToString());
                        }

                        CCorreo mail = new CCorreo();

                        StringBuilder Pie = new StringBuilder();
                        Pie.Append("<br><br><img src='" + Variables.LogoMTC_xs + "' /><p align='left'><font size='2px'><strong>Dirección de Certificaciones y Autorizaciones<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                        //EVALUAMOS SI ES UNA NOTIFICACIÓN CON ESTADO => EN ESPERA DE MODIFICACION  

                        BETramitePVN obj_PV = new BETramitePVN();
                        obj_PV.XCONT_SOLICITUD_PERMISO = result["XCONT_SOLICITUD_PERMISO"].ToString();
                        obj_PV = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_SOLICITUD_PV(obj_PV);

                        StringBuilder Str_Acceso_Modificacion = new StringBuilder();
                        string URL = "www.algo.com/";//ConfigurationManager.AppSettings["URL_SIPV"].ToString();

                        if (DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(obj_PV.XID_PV_SITUACION_PERMISO, VariablesWeb.AuthKey)) == (int)EnumSituacionPermiso.EN_MODIFICACION)
                        {
                            Str_Acceso_Modificacion.Append("<p>");
                            Str_Acceso_Modificacion.Append("Para realizar la modificación de su permiso de vuelo, presione ");

                            string _text_encript = "DGAC-PV-" +  CShrapEncryption.DecryptString(obj_PV.XCONT_SOLICITUD_PERMISO, VariablesWeb.AuthKey);

                            Str_Acceso_Modificacion.Append("<a href='" + URL + "ModificaSolicitud/MiTramite?permiso=" + CShrapEncryption.EncryptText(_text_encript).Replace('+', '|') + "'>aquí</a>");
                            Str_Acceso_Modificacion.Append("</p>");
                        }

                        Cuerpo_mail.Append("<br>"+_old_Message);
                        Cuerpo_mail.Append("<br>" + _Obs_PV.ToString());
                        //Agregamos los accesos para la modificacion
                        Cuerpo_mail.Append(Str_Acceso_Modificacion.ToString());

                        Cuerpo_mail.Append(Pie.ToString());

                        //OBTENEMOS LA CABECERA DEL PERMISO DE VUELO
                         BETramitePVN o_GENM_PERMISO = new BETramitePVN();
                        o_GENM_PERMISO.XID_PV_SOLICITUD_PERMISO = o_T_GENM_NOTIF_PERMISO_AUT.XID_PERMISO_VUELO;
                        o_GENM_PERMISO = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO);

                        string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                        string Path = "";
                        string Ruta_Documento = "";
                        T_GEND_FILE_EMISION_PV o_GEND_FILE_AMHS = null;
                        T_GEND_FILE_EMISION_PV o_GEND_FILE_CONSTANCIA_PV = null;

                        if (o_T_GENM_NOTIF_PERMISO_AUT.FLG_AMHS)
                        {
                            #region OBJETO_AMHS
                            //GENERAMOS OBJETO AMHS
                            if (o_GENM_PERMISO.ID_TIPO_AMBITO == 1)
                                Path = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesAMHSPVN"];
                            else
                                Path = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesAMHSPVI"];

                            Ruta_Documento =
                             @"\\" + server
                           + @"\" + Path;

                            o_GEND_FILE_AMHS = new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Mselect_Transmision_AMHS(o_GENM_PERMISO.XCONT_SOLICITUD_PERMISO, 1);
                            Ruta_Documento = Ruta_Documento + @"\" + o_GEND_FILE_AMHS.DESC_FILE;
                            o_GEND_FILE_AMHS.DESC_FILE = Ruta_Documento;

                            #endregion
                        }
                        if (o_T_GENM_NOTIF_PERMISO_AUT.FLG_CONSTANCIA_PV)
                        {
                            #region OBJETO_CONSTANCIA_PV
                            //GENERAMOS OBJETO CONSTANCIA_PV
                            if (o_GENM_PERMISO.ID_TIPO_AMBITO == 1)
                                Path = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVN"];
                            else
                                Path = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVI"];
                            Ruta_Documento =
                             @"\\" + server
                           + @"\" + Path;

                            o_GEND_FILE_CONSTANCIA_PV = new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Mselect_Transmision_AMHS(o_GENM_PERMISO.XCONT_SOLICITUD_PERMISO, 2);
                            Ruta_Documento = Ruta_Documento + @"\" + o_GEND_FILE_CONSTANCIA_PV.DESC_FILE;
                            o_GEND_FILE_CONSTANCIA_PV.DESC_FILE = Ruta_Documento;

                            #endregion
                        }

                        
                        //SEND MAIL
                        result_correo = mail.EnviarArchivoAdjunto_Aut(o_T_GENM_NOTIF_PERMISO_AUT.CORREO_PARA, o_T_GENM_NOTIF_PERMISO_AUT.CORREO_CC, o_T_GENM_NOTIF_PERMISO_AUT.ASUNTO, Cuerpo_mail, "Solicitud.pdf", "", "", ArrayReport, o_T_GENM_NOTIF_PERMISO_AUT.FLG_AMHS, o_GEND_FILE_AMHS, o_T_GENM_NOTIF_PERMISO_AUT.FLG_CONSTANCIA_PV, o_GEND_FILE_CONSTANCIA_PV);

                        if (!(bool)result_correo["flag"])
                        {
                            lista.Add("*", result_correo["message"].ToString());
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
            return Json(new
            {
                rpta = true,
                message = message_success.ToString(),
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        //GET : ASUNTO / CUERPO TO MESSAGE
        private bool Gest_Message_Notification_Aut(string XID_PERMISO_VUELO, out StringBuilder Asunto, out StringBuilder Cuerpo, out string message)
        {
            bool flg_result = true;
            string _mesage = "";
            StringBuilder str_Asunto = new StringBuilder();
            StringBuilder str_Cuerpo = new StringBuilder();

            try 
            {
                BETramitePVN o_BETramitePVN = new BETramitePVN();
                o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
                o_BETramitePVN = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_BETramitePVN);
                //ASUNTO
                str_Asunto.Append("SOLICITUD DE PERMISO DE VUELO " + DataUtil.NullStringUpper(o_BETramitePVN.DESC_AMBITO) + " - DGAC");
                //CUERPO
                str_Cuerpo.Append("Buen día<br>");
                str_Cuerpo.Append("Se informa que su solicitud de permiso de vuelo " + DataUtil.NullString(o_BETramitePVN.DESC_AMBITO).ToLower() + ", <strong>" + DataUtil.NullStringUpper(o_BETramitePVN.DESC_AUTORIZACION) + "</strong>, se encuentra en estado <strong>" + o_BETramitePVN.DESC_SITUACION_ESP + "</strong>");

            }
            catch (Exception ex)
            {
                _mesage = ex.Message.ToString();
                flg_result = !flg_result;
            }

            message = _mesage;
            Asunto = str_Asunto;
            Cuerpo = str_Cuerpo;

            return flg_result;

        }

        //GENERAR CONSTANCIA DE TRAMITE SIMPLE
        [UserSystemAttribute]
        public byte[] ReportArraySolicitud(string XCONT_PERMISO)
        {
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "Permiso_Vuelo_Aut/RptSolicitud.rdl";
                beReporte.RUTA_REPORTE = "";
                string _CONT_PERMISO = CShrapEncryption.DecryptString(XCONT_PERMISO, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_CONT_PERMISO", Str_Value = _CONT_PERMISO });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        [UserSystemAttribute]
        public ActionResult DownloadSolicitudPV(string XCONT_PERMISO)
        {
            T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT();
            o_GENM_PERMISO_VUELO_AUT.XCONT_PERMISO = XCONT_PERMISO;

            return PartialView("_DownloadSolicitudPV", o_GENM_PERMISO_VUELO_AUT);
        }

        [UserSystemAttribute]

        public ActionResult VerSolicitudRpt(string XCONT_PERMISO)
        {
            string message = "";
            BEReporte beReporte = new BEReporte(); 
            
            try
            {

                beReporte.NOMBRE_REPORTE = "Permiso_Vuelo_Aut/RptSolicitud.rdl";
                beReporte.RUTA_REPORTE = "";
                string _CONT_PERMISO = CShrapEncryption.DecryptString(XCONT_PERMISO, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_CONT_PERMISO", Str_Value = _CONT_PERMISO });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE,"PDF");

            }
            catch (Exception ex)
            {
                message = ex.Message;
                beReporte.REPORTE = null;
            }

            if (beReporte.REPORTE==null)
            {
                return HttpNotFound();
            }
            else
            {
                return File(beReporte.REPORTE, "application/pdf");
            }

        }

        [UserSystemAttribute]
        public ActionResult EmitirPVN(string XID_PERMISO_VUELO)
        {
            T_GENM_EMISION_PV o_GENM_EMISION_PV = new T_GENM_EMISION_PV();
            o_GENM_EMISION_PV.XID_PERMISO_VUELO = XID_PERMISO_VUELO;

            ViewBag.l_Ano = new T_MAE_ANO_LN().prd_cb_Ano().OrderByDescending(P=>P.DESCRIPCION);

            return PartialView("_EmitirPV", o_GENM_EMISION_PV);
        }

        [UserSystemAttribute]
        public JsonResult SaveEmitePV(T_GENM_EMISION_PV o_GENM_EMISION_PV, HttpPostedFileBase Documento_Adjunto)
        {
            o_GENM_EMISION_PV.FEC_ACT = DateTime.Now;
            o_GENM_EMISION_PV.FEC_REG = DateTime.Now;

            var valido = TryUpdateModel<T_GENM_EMISION_PV>(o_GENM_EMISION_PV);
            string _XCONT_PERMISO = "";
            T_GEND_PV_FILE_EMISION_PERMISO o_GEND_FILE_EMISION_PV = null;
            Dictionary<string, object> result_emision = new Dictionary<string, object>();
            Dictionary<string, object> result_file = new Dictionary<string, object>();
            Dictionary<string, object> result_file_constancia = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            StringBuilder message_success = new StringBuilder();

            if (Documento_Adjunto == null)
            {
                valido = false;
                ModelState.AddModelError("fileEmision", "Debe adjuntar la transmision AMHS");
            }
            else if (Documento_Adjunto.ContentType != "application/pdf")
            {
                valido = false;
                ModelState.AddModelError("fileEmision", "Solo estan permistidos archivos .PDF");
            }

            if (valido)
            {
                try
                {

                    //OBTENEMOS LA CABECERA DEL PERMISO DE VUELO
                    BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
                    o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = o_GENM_EMISION_PV.XID_PERMISO_VUELO;
                    o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);
                    _XCONT_PERMISO = o_GENM_PERMISO_VUELO_AUT.XCONT_SOLICITUD_PERMISO;
                    string message = "";
                    string Nombre_Archivo = "";

                    if (_SaveArchivoFisico(Documento_Adjunto, o_GENM_EMISION_PV, o_GENM_PERMISO_VUELO_AUT, out message, out Nombre_Archivo))
                    {

                        o_GENM_EMISION_PV.FEC_REG = Variables.FechaHoy;
                        o_GENM_EMISION_PV.FLG_ESTADO = true;
                        o_GENM_EMISION_PV.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_GENM_EMISION_PV.OBS_EMISION = o_GENM_EMISION_PV.OBS_EMISION;
                        o_GENM_EMISION_PV.XCONT_PERMISO = o_GENM_PERMISO_VUELO_AUT.XCONT_SOLICITUD_PERMISO;

                        result_emision = new T_GENM_EMISION_PV_LN().PRD_INSERT_EMISION_PV(o_GENM_EMISION_PV);

                        if (!Convert.ToBoolean(result_emision["flag"]))
                        {
                            //ELIMINAMOS EL ARCHIVO
                            _DeleteArchivoFisicos(message);
                            o_GENM_EMISION_PV.XID_EMISION_PV = CShrapEncryption.EncryptString(result_emision["ID_EMISION_PV"].ToString(), VariablesWeb.AuthKey);
                            //REMOVEMOS LO EMITIDO
                            new T_GENM_EMISION_PV_LN().PRD_REMOVE_EMISION_PV(o_GENM_EMISION_PV);

                            lista.Add("*", result_emision["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            //GENERAMOS EL OBJETO 
                            o_GEND_FILE_EMISION_PV = new T_GEND_PV_FILE_EMISION_PERMISO();
                            o_GEND_FILE_EMISION_PV.XID_EMISION_PERMIS_VUELO_PV = CShrapEncryption.EncryptString(result_emision["ID_EMISION_PV"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_FILE_EMISION_PV.NOMBRE_REFERENCIAL = Nombre_Archivo;
                            o_GEND_FILE_EMISION_PV.NOMBRE_FILE = Documento_Adjunto.FileName;
                            o_GEND_FILE_EMISION_PV.FLG_ESTADO = true;
                            o_GEND_FILE_EMISION_PV.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GEND_FILE_EMISION_PV.FEC_REG = Variables.FechaHoy;
                            //o_GEND_FILE_EMISION_PV.ID_TIPO_FILE_EMISION = 1; //ARCHIVO AMHS

                            result_file = new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Insert_File_Emision_Pv(o_GEND_FILE_EMISION_PV);

                            if (!Convert.ToBoolean(result_file["flag"]))
                            {
                                _DeleteArchivoFisicos(message);

                                o_GENM_EMISION_PV.XID_EMISION_PV = CShrapEncryption.EncryptString(result_emision["ID_EMISION_PV"].ToString(), VariablesWeb.AuthKey);
                                //REMOVEMOS LO EMITIDO
                                new T_GENM_EMISION_PV_LN().PRD_REMOVE_EMISION_PV(o_GENM_EMISION_PV);

                                lista.Add("*", result_file["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }
                            else{

                                /*
                                 GENERAMOS LA CONSTANCIA DEL PV
                                 */
                                BEReporte beReporte = new BEReporte();
                                beReporte.NOMBRE_REPORTE = "Permiso_Vuelo_Aut/RptConstanciaPV.rdl";
                                beReporte.RUTA_REPORTE = "";
                                string _CONT_PERMISO = CShrapEncryption.DecryptString(o_GENM_EMISION_PV.XCONT_PERMISO, VariablesWeb.AuthKey);
                                //Generamos los parametros
                                List<BEParameter> lParameter = new List<BEParameter>();
                                lParameter.Add(new BEParameter() { str_Nombre = "IN_CONT_PERMISO", Str_Value = _CONT_PERMISO });
                                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");


                                string message_Constancia = "";
                                string Nombre_Archivo_Constancia = "";
                                if (_SaveArchivoConstanciaFisico(beReporte.REPORTE, o_GENM_EMISION_PV, o_GENM_PERMISO_VUELO_AUT.ID_TIPO_AMBITO, out message_Constancia, out Nombre_Archivo_Constancia))
                                {
                                    o_GEND_FILE_EMISION_PV.NOMBRE_FILE = Nombre_Archivo_Constancia;
                                    o_GEND_FILE_EMISION_PV.NOMBRE_REFERENCIAL = "DGAC_PV$" + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".pdf"; ;
                                    o_GEND_FILE_EMISION_PV.FLG_ESTADO = true;
                                    o_GEND_FILE_EMISION_PV.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_GEND_FILE_EMISION_PV.FEC_REG = Variables.FechaHoy;
                                   // o_GEND_FILE_EMISION_PV.ID_TIPO_FILE_EMISION = 2; //CONSTANCIA PV

                                    result_file_constancia = new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Insert_File_Emision_Pv(o_GEND_FILE_EMISION_PV);

                                    if (!Convert.ToBoolean(result_file_constancia["flag"]))
                                    {
                                        new T_GENM_EMISION_PV_LN().PRD_REMOVE_EMISION_PV(o_GENM_EMISION_PV);

                                        lista.Add("*", result_file_constancia["message"].ToString());
                                        return Json(new
                                        {
                                            rpta = false,
                                            errores = lista
                                        }, JsonRequestBehavior.AllowGet);
                                    }
                                    else{
                                        message_success.Append("<div class='row'>");
                                        message_success.Append("<div class='col-md-12' align='center'>");
                                        message_success.Append("<span class='fa fa-file-text-o fa-3x'></span><span class='text-success fa fa-check fa-3x'></span>");
                                        message_success.Append("<div>");
                                        message_success.Append("<div class='col-md-12'");
                                        message_success.Append("<p><br>" + result_emision["message"].ToString() + "</p>");
                                        message_success.Append("<div>");
                                        message_success.Append("<div class='col-md-12'");
                                        message_success.Append("<p>¿Desea imprimir la constancia de permiso de vuelo?</p>");
                                        message_success.Append("<div>");
                                        message_success.Append("<div>");
                                    }

                                }
                                else{
                                    new T_GENM_EMISION_PV_LN().PRD_REMOVE_EMISION_PV(o_GENM_EMISION_PV);

                                    lista.Add("*", message_Constancia.ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }
                                
                            }

                        }
                    }
                    else
                    {
                        lista.Add("*", message);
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                message = message_success.ToString(),
                XCONT_PERMISO = _XCONT_PERMISO,
                XID_PERMISO_VUELO = o_GENM_EMISION_PV.XID_PERMISO_VUELO,
                XID_EMISION_PV = o_GEND_FILE_EMISION_PV.XID_EMISION_PERMIS_VUELO_PV

            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool _SaveArchivoFisico(HttpPostedFileBase Archivo, T_GENM_EMISION_PV o_GENM_EMISION_PV, BETramitePVN o_GENM_PERMISO_VUELO_AUT, out string message, out string Nombre_Archivo)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = "";
                if(o_GENM_PERMISO_VUELO_AUT.ID_TIPO_AMBITO == 1)
                    Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesAMHSPVN"];
                if (o_GENM_PERMISO_VUELO_AUT.ID_TIPO_AMBITO == 2)
                    Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesAMHSPVI"];

                string extension = Path.GetExtension(Archivo.FileName).ToLower();

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                string FileName = "AMHS_PV$" + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + extension;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + FileName;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Archivo.SaveAs(Ruta_Documento);

                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    Nombre_Archivo = "";
                    return false;
                }

                message = "El documento se guardo con exito";
                Nombre_Archivo = FileName;//Nombre_Archivo_Lic;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo = "";
            }
            return false;
        }

        [UserSystem]
        public bool _DeleteArchivoFisicos(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        

        [UserSystemAttribute]
        public ActionResult DownloadEmisionPV(string XCONT_PERMISO, string XID_PERMISO_VUELO, string XID_EMISION_PV)
        {
            T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT();
            o_GENM_PERMISO_VUELO_AUT.XCONT_PERMISO = XCONT_PERMISO;
            o_GENM_PERMISO_VUELO_AUT.XID_PERMISO_VUELO = XID_PERMISO_VUELO;
            o_GENM_PERMISO_VUELO_AUT.XID_EMISION_PV = XID_EMISION_PV;

            return PartialView("_DownloadEmisionPV", o_GENM_PERMISO_VUELO_AUT);
        }

        [UserSystemAttribute]
        public ActionResult VerEmisionPVRpt(string XCONT_PERMISO, string XID_PERMISO_VUELO, string XID_EMISION_PV)
        {
            string server = "";
            string ConstanciaPV = "";
            string Ruta_Documento = "";
            try
            {
                //CONFIGURAMOS EL PATH
                BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
                o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
                o_GENM_PERMISO_VUELO_AUT.XCONT_SOLICITUD_PERMISO = XCONT_PERMISO;
                o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);

                server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                if (o_GENM_PERMISO_VUELO_AUT.ID_TIPO_AMBITO == 1)
                    ConstanciaPV = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVN"];
                else
                    ConstanciaPV = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVI"];

                Ruta_Documento =
                  @"\\" + server
                + @"\" + ConstanciaPV;

                //OBTENEMOS DATOS DEL ARCHIVO

                T_GEND_FILE_EMISION_PV o_GEND_FILE_EMISION_PV = new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Mselect_Transmision_AMHS(XCONT_PERMISO, 2);

                Ruta_Documento = Ruta_Documento + @"\" + o_GEND_FILE_EMISION_PV.DESC_FILE;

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
        

        [UserSystemAttribute]
        public ActionResult DownloadAMHS(string XCONT_PERMISO, string XID_PERMISO_VUELO)
        {
            T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT();
            o_GENM_PERMISO_VUELO_AUT.XCONT_PERMISO = XCONT_PERMISO;
            o_GENM_PERMISO_VUELO_AUT.XID_PERMISO_VUELO = XID_PERMISO_VUELO;
            return PartialView("_DownloadAMHS", o_GENM_PERMISO_VUELO_AUT);
        }

        [UserSystemAttribute]

        public ActionResult VerAMHSRpt(string XCONT_PERMISO, string XID_PERMISO_VUELO)
        {
            string server = "";
            string ExpedienteAMHS = ""; 
            string Ruta_Documento = "";
            try
            {
                //CONFIGURAMOS EL PATH
                BETramitePVN o_GENM_PERMISO_VUELO_AUT = new BETramitePVN();
                o_GENM_PERMISO_VUELO_AUT.XID_PV_SOLICITUD_PERMISO = XID_PERMISO_VUELO;
                o_GENM_PERMISO_VUELO_AUT.XCONT_SOLICITUD_PERMISO = XCONT_PERMISO;
                o_GENM_PERMISO_VUELO_AUT = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);

                server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                if(o_GENM_PERMISO_VUELO_AUT.ID_TIPO_AMBITO == 1)
                    ExpedienteAMHS = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesAMHSPVN"];
                else
                    ExpedienteAMHS = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesAMHSPVI"];

                Ruta_Documento =
                  @"\\" + server
                + @"\" + ExpedienteAMHS;

                //OBTENEMOS DATOS DEL ARCHIVO

                T_GEND_FILE_EMISION_PV o_GEND_FILE_EMISION_PV = new T_GEND_PV_FILE_EMISION_PERMISO_LN().Prd_Mselect_Transmision_AMHS(XCONT_PERMISO, 1);

                Ruta_Documento = Ruta_Documento + @"\" + o_GEND_FILE_EMISION_PV.DESC_FILE;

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
        public bool _SaveArchivoConstanciaFisico(byte[] REPORTE, T_GENM_EMISION_PV o_GENM_EMISION_PV, int ID_TIPO_AMBITO, out string message, out string Nombre_Archivo)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string _Constancia = "";
                if (ID_TIPO_AMBITO == 1)
                    _Constancia = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVN"];
                if (ID_TIPO_AMBITO == 2)
                    _Constancia = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesConstanciaPVI"];


                string Ruta_Documento =
                 @"\\" + server
               + @"\" + _Constancia;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                string FileName = "DGAC_PV_" + DataUtil.ObjectToInt32(o_GENM_EMISION_PV.NUMERACION).ToString() + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".pdf";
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

        [UserSystem]
        public JsonResult SaveHistoryPV(T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT)
        {
            var valido = TryUpdateModel<T_GENM_PERMISO_VUELO_AUT>(o_GENM_PERMISO_VUELO_AUT);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    o_GENM_PERMISO_VUELO_AUT.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_PERMISO_VUELO_AUT.FEC_ACT = Variables.FechaHoy;
                    o_GENM_PERMISO_VUELO_AUT.FLG_ESTADO = true;

                    result = new T_GENM_PERMISO_VUELO_AUT_LN().PRD_ARCHIVE_PV(o_GENM_PERMISO_VUELO_AUT);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            valido = !valido,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        valido = !valido,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
       
    }
}
