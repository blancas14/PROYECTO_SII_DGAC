using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using static System.Net.WebRequestMethods;

namespace PDGAC_Integrado.Controllers
{
    public class PlanAccionIbisController : baseController
    {
        //
        // GET: /PlanAccionIbis/

        public ActionResult Index(string Index)
        {
            T_GENM_NOTIFICACION_FO o_Notificacion = new T_GENM_NOTIFICACION_FO();
            o_Notificacion.XID_NOTIFICACION_FO = Index;
            o_Notificacion.o_T_GENM_SUCESO_NO = new T_GENM_SUCESO_NO_LN().prd_get_suceso_ibis_aga(Index);
            return View(o_Notificacion);
        }
        public ActionResult IndexUser(string Index)
        {
            bool flg = new T_GENM_BANDEJA_FO_LN().prd_recepcion_plan_accion(Index);

            T_GENM_NOTIFICACION_FO o_Notificacion = new T_GENM_NOTIFICACION_FO();
            o_Notificacion.XID_NOTIFICACION_FO = Index;
            o_Notificacion.o_T_GENM_SUCESO_NO = new T_GENM_SUCESO_NO_LN().prd_get_suceso_ibis_aga(Index);
            return View(o_Notificacion);
        }

        [HttpPost]
        public ActionResult SavePlanIbisFO(T_GENM_PLAN_ACCION_FO cabecera, List<T_GEND_PLAN_ACCION_FO> detalle, Dictionary<string, List<HttpPostedFileBase>> archivos)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultFile = new Dictionary<string, object>();

            string message = "";
            string nombre_archivo = "";
            string ruta = "";
            string Id_Plan_Accion = "";
            string Codigo = "";
            byte[] ArrayReport = null;


            try
            {
                cabecera.FIRMA = Convert.FromBase64String(cabecera.CADENA_FIRMA);
                cabecera.FECHA_PLAN_ACCION = Convert.ToDateTime(cabecera.FECHA_PLAN_ACCION).Date;
                cabecera.FEC_REG = Variables.FechaHoy;
                cabecera.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                cabecera.FLG_ESTADO = true;

                List<T_GEND_ARCHIVO_PLAN_ACCION_FO> l_Archivo = new List<T_GEND_ARCHIVO_PLAN_ACCION_FO>();
                foreach (var det in detalle)
                {
                    
                    foreach (var par in archivos)
                    {
                        string identificador = par.Key;
                        List<HttpPostedFileBase> archivosLista = par.Value;

                        if (det.IDENTIFICADOR ==  Convert.ToInt32(identificador))
                        {
                            foreach (var archivo in archivosLista)
                            {
                                if (SaveArchivoFisico(archivo, out message, out nombre_archivo, out ruta))
                                {
                                    T_GEND_ARCHIVO_PLAN_ACCION_FO o_Archivo = new T_GEND_ARCHIVO_PLAN_ACCION_FO();
                                    o_Archivo.DESCRIPCION = archivo.FileName;
                                    o_Archivo.IDENTIFICADOR = det.IDENTIFICADOR;
                                    o_Archivo.ARCHIVO = message;
                                    l_Archivo.Add(o_Archivo);
                                }
                                else
                                {
                                    lista.Add("*", "Error al subir el archivo");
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

                var xEleDetalle = new XElement("ROW",
                            from emp in detalle
                            select new XElement("T_GEND_PLAN_ACCION_FO",
                                           new XElement("ID_DET_PLAN_ACCION", emp.ID_DET_PLAN_ACCION),
                                           new XElement("IDENTIFICADOR", emp.IDENTIFICADOR),
                                           new XElement("MEDIDAS", DataUtil.ObjectToStringTryParse(emp.MEDIDAS)),
                                           new XElement("CAUSAS", DataUtil.ObjectToStringTryParse(emp.CAUSAS)),
                                           new XElement("FECHA_INICIO", Convert.ToDateTime(emp.FECHA_INICIO).ToString("dd/MM/yyyy")),
                                           new XElement("FECHA_TERMINO", Convert.ToDateTime(emp.FECHA_TERMINO).ToString("dd/MM/yyyy")),
                                           new XElement("RESPONSABLE", DataUtil.ObjectToStringTryParse(emp.RESPONSABLE))
                                       ));

                var xEleArchivo = new XElement("ROW",
                            from emp in l_Archivo
                            select new XElement("T_GEND_ARCHIVO_PLAN_ACCION_FO",
                                           new XElement("ID_ARCHIVO_PLAN_ACCION_FO", emp.ID_ARCHIVO_PLAN_ACCION_FO),
                                           new XElement("IDENTIFICADOR", emp.IDENTIFICADOR),
                                           new XElement("DESCRIPCION", emp.DESCRIPCION),
                                           new XElement("ARCHIVO", emp.ARCHIVO)
                                       ));

                if (DataUtil.NullString(cabecera.XID_PLAN_ACCION_FO).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_PLAN_ACCION_FO_LN().prd_insertar_plan_accion_ibis(cabecera, xEleDetalle, xEleArchivo);
                    
                }

                if (Convert.ToBoolean(result["flag"]))
                {
                    Id_Plan_Accion = DataUtil.ObjectToStringTryParse(result["Id_Plan_Accion"].ToString());
                    Codigo = DataUtil.ObjectToStringTryParse(result["Codigo"].ToString());

                    ArrayReport = ReportArray(Id_Plan_Accion);

                    if (SaveArchivoPA(ArrayReport, out message, out nombre_archivo, out ruta))
                    {
                        T_GEND_FILE_PLAN_ACCION_FO o_File = new T_GEND_FILE_PLAN_ACCION_FO();
                        o_File.DESCRIPCION = "Plan Accion " + Codigo;
                        o_File.ARCHIVO = nombre_archivo;
                        o_File.ID_PLAN_ACCION_FO = DataUtil.ObjectToIntTryParse(Id_Plan_Accion);
                        resultFile = new T_GEND_FILE_PLAN_ACCION_FO_LN().prd_insertar_file_plan(o_File);

                        if (!Convert.ToBoolean(resultFile["flag"]))
                        {
                            lista.Add("*", resultFile["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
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
                else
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
                url = Url.Action("Index"),
            }, JsonRequestBehavior.AllowGet);

            

            
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPlanAccion"];


                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;



                string namefiles = Archivo.FileName;
                string extension = Path.GetExtension(namefiles).ToLower();

                string FileNamex = Path.GetFileName(namefiles);
                

                string NombreArchivopdf = Guid.NewGuid()
                                            + extension;


                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;

                Archivo.SaveAs(Ruta_Documento);

                message = NombreArchivopdf;
                ruta = Ruta_Documento;
                nombre_archivo = namefiles;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombre_archivo = "";
                ruta = "";
            }
            return false;
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult ListarPlanAccion(string Index = "", int NumPag = 0, int CantRegxPag = 10)
        {
            
            var lPlanAccion = new T_GENM_PLAN_ACCION_FO_LN().prd_pag_plan_accion_fo(Index, NumPag, CantRegxPag);

            var total = lPlanAccion.Count == 0 ? 0 : lPlanAccion[0].TotalVirtual;

            return Json(new { Rpta = true, l_Data = lPlanAccion, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ListarBandeja(string Index)
        {
            List<T_GENM_BANDEJA_FO> l_Bandeja = new List<T_GENM_BANDEJA_FO>();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_Bandeja = new T_GENM_BANDEJA_FO_LN().prd_select_bandeja_fo(Index);

            }

            return Json(new { l_Observacion = l_Bandeja });
        }

        public ActionResult addRespuesta()
        {
            T_GENM_BANDEJA_FO o_Respuesta = new T_GENM_BANDEJA_FO();
            

            return PartialView("addRespuesta", o_Respuesta);

        }
                
        private byte[] ReportArray(string Index)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "PlanAccionSSP/rptPlanAccion.rdl";
                beReporte.RUTA_REPORTE = "";
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PLAN_ACCION", Str_Value = Index });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al generar el Plan de Acción" + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        public bool SaveArchivoPA(byte[] REPORTE, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {
                
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPlanAccion"];


                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;


                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                if (REPORTE != null)
                {
                    nombre_archivo = GuardarReportePdf(REPORTE, Ruta_Documento);                    
                }
                else
                {
                    message = "No se proporcionó ni Archivo";
                    ruta = "";                    
                    nombre_archivo = "";
                    return false;
                }

                message = nombre_archivo;
                ruta = Path.Combine(Ruta_Documento, nombre_archivo);
                
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombre_archivo = "";
                ruta = "";
            }
            return false;
        }

        private string GuardarReportePdf(byte[] REPORTE, string ruta)
        {
            string nombreArchivo = Guid.NewGuid() + ".pdf";
            System.IO.File.WriteAllBytes(Path.Combine(ruta, nombreArchivo), REPORTE);
            return nombreArchivo;
        }

        [HttpPost]
        public ActionResult SaveRespuesta(T_GENM_BANDEJA_FO objBandeja)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                objBandeja.FEC_REG = Variables.FechaHoy;
                objBandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FEC_ACT = Variables.FechaHoy;
                objBandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.LOGIN_F = VariablesWeb.oT_Genm_Usuario.LOGIN;


                result = new T_GENM_BANDEJA_FO_LN().prd_update_plan_accion_ibis(objBandeja);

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
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult addMensaje()
        {
            T_GENM_BANDEJA_FO o_Mensaje = new T_GENM_BANDEJA_FO();
            o_Mensaje.l_T_MAE_SITUACION_FO = new T_MAE_SITUACION_FO_LN().prd_select_situacion_fo();

            return PartialView("addMensaje", o_Mensaje);

        }

        [HttpPost]
        public ActionResult SaveMensaje(T_GENM_BANDEJA_FO o_T_Genm_Bandeja)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPlanAccion"];

            try
            {
                List<T_GEND_FILE_NOTIFICA_FO> l_Archivo = new List<T_GEND_FILE_NOTIFICA_FO>();

                string message = "";
                string nombre = "";
                string ruta = "";



                if (o_T_Genm_Bandeja.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in o_T_Genm_Bandeja.file_solicitud)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, out message, out nombre, out ruta))
                        {
                            T_GEND_FILE_NOTIFICA_FO o_Archivo = new T_GEND_FILE_NOTIFICA_FO();
                            o_Archivo.ARCHIVO = message;
                            o_Archivo.DESCRIPCION = nombre;
                            l_Archivo.Add(o_Archivo);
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
                }

                var xEleArchivo = new XElement("ROW",
                        from emp in l_Archivo
                        select new XElement("T_GEND_FILE_NOTIFICA_FO",
                                        new XElement("ARCHIVO", emp.ARCHIVO),
                                        new XElement("DESCRIPCION", emp.DESCRIPCION)
                                    ));

                o_T_Genm_Bandeja.FEC_ACT = DateTime.Now;
                o_T_Genm_Bandeja.FEC_REG = DateTime.Now;
                o_T_Genm_Bandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.LOGIN_I = VariablesWeb.oT_Genm_Usuario.LOGIN;

                result = new T_GENM_BANDEJA_FO_LN().prd_registrar_mensaje_pa(o_T_Genm_Bandeja, xEleArchivo);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                //else
                //{
                //    string CorreoCia = ConfigurationManager.AppSettings["CorreoCIAA"].ToString();
                //    string CorreoPSA = new T_GENM_OBSERVACION_CIAA_LN().prd_get_email(o_T_Genm_Archivo.XID_SUCESO_AEREO);
                //    CCorreo mail = new CCorreo();
                //    StringBuilder MailBody = new StringBuilder();
                //    MailBody.Append("Buen Día Estimad@<br/><br/>");
                //    MailBody.Append(o_T_Genm_Archivo.RESPUESTA + "<br/><br/>");
                //    MailBody.Append("El código del suceso es: <b>" + DataUtil.ObjectToStringTryParse(o_T_Genm_Archivo.CODIGO_CIAA) + "</b>.<br/><br/>");
                //    MailBody.Append("Saludos.");
                //    mail.EnviarArchivoAdjuntoCiaa(CorreoCia, CorreoPSA, "Respuesta del Accidente Ocurrido", MailBody, "Formato de Formalizacion", "", "", ArrayReport, o_T_Genm_Archivo.file_solicitud);

                //}
                return Json(new
                {
                    rpta = true,
                    errores = "Enviado exitosamente."
                }, JsonRequestBehavior.AllowGet);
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


    }
}
