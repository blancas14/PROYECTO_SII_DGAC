using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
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

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class NotificacionFOController : baseController
    {
        //
        // GET: /NotificacionFO/

        bool flg_envio_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_V;
            ViewBag.ListaEmpresa = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_V, 1);
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_cb_Ano();
            return View();
        }

        [HttpGet]
        public ActionResult IndexUser()
        {
            ViewBag.Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_V;
            ViewBag.Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
            ViewBag.Razon_Social = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_cb_Ano();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult ListarNotificacion(int Id_Persona_Juridica = 0, int Id_Tipo_Suceso = 0, string Id_Numero = "", int Id_Anio = 0, int NumPag = 0, int CantRegxPag = 10)
        {            
            var lNotificacion = new T_GENM_NOTIFICACION_FO_LN().prd_pag_notificacion_fo(Id_Persona_Juridica, Id_Tipo_Suceso, Id_Numero, Id_Anio, NumPag, CantRegxPag);

            var total = lNotificacion.Count == 0 ? 0 : lNotificacion[0].TotalVirtual;

            return Json(new { Rpta = true, l_Data = lNotificacion, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }
                
        public ActionResult addNotificacion()
        {
            T_GENM_NOTIFICACION_FO o_Notificacion = new T_GENM_NOTIFICACION_FO();
            o_Notificacion.o_T_GENM_SUCESO_NO = new T_GENM_SUCESO_NO();
            o_Notificacion.l_T_Genm_Persona_Juridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_V, 1);
            o_Notificacion.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            o_Notificacion.l_T_Mae_Situacion_FO = new T_MAE_SITUACION_FO_LN().prd_select_situacion_fo().Where(p => p.ID_SITUACION_FO == 1 || p.ID_SITUACION_FO == 4).ToList();

            return PartialView("addNotificacion", o_Notificacion);
        }

        public ActionResult addNotificacionOps()
        {
            T_GENM_NOTIFICACION_FO o_Notificacion = new T_GENM_NOTIFICACION_FO();

            o_Notificacion.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_I;
            o_Notificacion.o_T_GENM_SUCESO_NO = new T_GENM_SUCESO_NO();
            o_Notificacion.l_T_Genm_Persona_Juridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_I, 1);
            o_Notificacion.l_T_Mae_Situacion_FO = new T_MAE_SITUACION_FO_LN().prd_select_situacion_fo().Where(p => p.ID_SITUACION_FO == 1 || p.ID_SITUACION_FO == 4).ToList();

            return PartialView("addNotificacionOps", o_Notificacion);
        }

        public ActionResult addNotificacionIds()
        {
            T_GENM_NOTIFICACION_FO o_Notificacion = new T_GENM_NOTIFICACION_FO();
            o_Notificacion.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_II;
            o_Notificacion.o_T_GENM_SUCESO_NO = new T_GENM_SUCESO_NO();
            o_Notificacion.l_T_Genm_Persona_Juridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_II, 1);
            o_Notificacion.l_T_Mae_Situacion_FO = new T_MAE_SITUACION_FO_LN().prd_select_situacion_fo().Where(p => p.ID_SITUACION_FO == 1 || p.ID_SITUACION_FO == 4).ToList();

            return PartialView("addNotificacionIds", o_Notificacion);
        }

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCodigoIbis(int Id_Persona_Juridica, int Id_Anio)
        {
            try
            {
                int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_V;
                List<T_GENM_SUCESO_NO> l_T_Genm_Suceso = new List<T_GENM_SUCESO_NO>();

                l_T_Genm_Suceso = new T_GENM_SUCESO_NO_LN().prd_get_codigo_suceso(Id_Persona_Juridica, Id_Tipo_Suceso, Id_Anio);


                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Suceso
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

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCodigoOps(int Id_Persona_Juridica, int Id_Anio)
        {
            try
            {
                int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_I;
                List<T_GENM_SUCESO_NO> l_T_Genm_Suceso = new List<T_GENM_SUCESO_NO>();

                l_T_Genm_Suceso = new T_GENM_SUCESO_NO_LN().prd_get_codigo_suceso(Id_Persona_Juridica, Id_Tipo_Suceso, Id_Anio);


                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Suceso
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

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCodigoIds(int Id_Persona_Juridica, int Id_Anio)
        {
            try
            {
                int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_II;
                List<T_GENM_SUCESO_NO> l_T_Genm_Suceso = new List<T_GENM_SUCESO_NO>();

                l_T_Genm_Suceso = new T_GENM_SUCESO_NO_LN().prd_get_codigo_suceso(Id_Persona_Juridica, Id_Tipo_Suceso, Id_Anio);


                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Suceso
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

        [HttpPost]
        public ActionResult SaveNotificacion(T_GENM_BANDEJA_FO objBandeja)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPlanAccion"];

            try
            {
                List<T_GEND_FILE_NOTIFICA_FO> l_Archivo = new List<T_GEND_FILE_NOTIFICA_FO>();
                string message = "";
                string nombre = "";
                string ruta = "";

                if (objBandeja.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in objBandeja.file_solicitud)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, carpeta, null, out message, out nombre, out ruta))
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

                objBandeja.ID_NOTIFICACION_FO = DataUtil.NullString(objBandeja.XID_BANDEJA_FO).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objBandeja.XID_NOTIFICACION_FO, VariablesWeb.AuthKey));
                objBandeja.FEC_REG = Variables.FechaHoy;
                objBandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FEC_ACT = Variables.FechaHoy;
                objBandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FLG_ESTADO = true;
                objBandeja.LOGIN_I = VariablesWeb.oT_Genm_Usuario.LOGIN;


                result = new T_GENM_BANDEJA_FO_LN().prd_inserta_mensaje_fo(objBandeja, xEleArchivo);
                 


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
                    if (flg_envio_correo)
                    {
                        int Id_CT = (int)EnumCoordinacionTecnica.Aerodromos;
                        int Id_Notificacion = DataUtil.ObjectToIntTryParse(result["IdNotificacion"]);
                        string CorreoMain = objBandeja.LOGIN_I.ToLower() + "@mtc.gob.pe";
                        string CorreoCC = new T_GENM_BANDEJA_FO_LN().prd_get_email(Id_Notificacion, Id_CT);
                        string UrlSoftware = "https://siidgac.mtc.gob.pe";
                        CCorreo mail = new CCorreo();
                        StringBuilder MailBody = new StringBuilder();

                        MailBody.Append("Buen Día Estimad@<br/><br/>");
                        MailBody.Append(objBandeja.DESCRIPCION + "<br/><br/>");
                        MailBody.Append("El código de notificación es: <b>" + DataUtil.ObjectToStringTryParse(result["codigoNotificacion"]) + "</b>.<br/><br/>");
                        MailBody.Append("Por favor ingrese al siguiente <a href='" + UrlSoftware + "'>enlace</a> y seleccione la opción <b>Extranet</b>. Ingrese su usuario y contraseña.<br/><br/>");
                        MailBody.Append("Saludos.");

                        mail.EnviarArchivoAdjuntoCiaa(CorreoMain, CorreoCC, "Plan de Acción IBIS", MailBody, "", "", "", null, objBandeja.file_solicitud);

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

        
        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, string carpeta, byte[] REPORTE, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {

                string nameFile = Archivo.FileName;
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Ruta_Documento = @"\\" + server + @"\" + carpeta;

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
                nombre_archivo = nameFile;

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
        public ActionResult IndexAga()
        {
            ViewBag.Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_IV;
            ViewBag.ListaEmpresa = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_IV, 1);
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_cb_Ano();
            return View();
        }

        public ActionResult addNotificacionAga()
        {
            T_GENM_NOTIFICACION_FO o_Notificacion = new T_GENM_NOTIFICACION_FO();
            o_Notificacion.o_T_GENM_SUCESO_NO = new T_GENM_SUCESO_NO();
            o_Notificacion.l_T_Genm_Persona_Juridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_IV, 1);
            o_Notificacion.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            o_Notificacion.l_T_Mae_Situacion_FO = new T_MAE_SITUACION_FO_LN().prd_select_situacion_fo().Where(p => p.ID_SITUACION_FO == 1 || p.ID_SITUACION_FO == 4).ToList();
            o_Notificacion.l_T_Mae_Titulo_Suceso = new T_MAE_TITULO_SUCESO_NO_LN().prd_get_grupo_aga();
            return PartialView("addNotificacionAga", o_Notificacion);
        }

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCodigoAga(int Id_Persona_Juridica = 0, int Id_Anio = 0, int Id_Titulo_Suceso = 0)
        {
            try
            {
                int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_IV;
                List<T_GENM_SUCESO_NO> l_T_Genm_Suceso = new List<T_GENM_SUCESO_NO>();

                l_T_Genm_Suceso = new T_GENM_SUCESO_NO_LN().prd_get_codigo_suceso_aga(Id_Persona_Juridica, Id_Tipo_Suceso, Id_Anio, Id_Titulo_Suceso);


                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Suceso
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

        [HttpPost]
        public ActionResult SaveNotificacionAga(T_GENM_BANDEJA_FO objBandeja)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            string Id_Informe = "";
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPlanAccion"];

            try
            {
                List<T_GEND_FILE_NOTIFICA_FO> l_Archivo = new List<T_GEND_FILE_NOTIFICA_FO>();
                string message = "";
                string nombre = "";
                string ruta = "";

                if (objBandeja.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in objBandeja.file_solicitud)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, carpeta, null, out message, out nombre, out ruta))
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

                List<T_GEND_NOTI_FO_SUCESO> l_Suceso = new List<T_GEND_NOTI_FO_SUCESO>();
                foreach(var item in objBandeja.ID_CODIGO_SUCESO_l.Split(','))
                {
                    T_GEND_NOTI_FO_SUCESO o_Suceso = new T_GEND_NOTI_FO_SUCESO();
                    o_Suceso.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(item);
                    l_Suceso.Add(o_Suceso);
                }

                var xEleSuceso = new XElement("ROW",
                        from emp in l_Suceso
                        select new XElement("T_GEND_NOTI_FO_SUCESO",
                                        new XElement("ID_SUCESO_NO", emp.ID_SUCESO_NO)
                                    ));

                objBandeja.ID_NOTIFICACION_FO = DataUtil.NullString(objBandeja.XID_BANDEJA_FO).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objBandeja.XID_NOTIFICACION_FO, VariablesWeb.AuthKey));
                objBandeja.FEC_REG = Variables.FechaHoy;
                objBandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FEC_ACT = Variables.FechaHoy;
                objBandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FLG_ESTADO = true;
                objBandeja.LOGIN_I = VariablesWeb.oT_Genm_Usuario.LOGIN;

                result = new T_GENM_BANDEJA_FO_LN().prd_inserta_grupo_aga_fo(objBandeja, xEleArchivo, xEleSuceso);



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
                    if (flg_envio_correo)
                    {
                        string CodigoNumero = DataUtil.ObjectToStringTryParse(result["codigoNumero"]);

                        foreach (var item in CodigoNumero.Split(','))
                        {
                            int Id_CT = (int)EnumCoordinacionTecnica.Aerodromos;
                            int Id_Notificacion = DataUtil.ObjectToIntTryParse(item.Split('^')[0]);
                            string CorreoMain = objBandeja.LOGIN_I.ToLower() + "@mtc.gob.pe";
                            string CorreoCC = new T_GENM_BANDEJA_FO_LN().prd_get_email(Id_Notificacion, Id_CT);
                            string UrlSoftware = "https://siidgac.mtc.gob.pe";
                            CCorreo mail = new CCorreo();
                            StringBuilder MailBody = new StringBuilder();

                            MailBody.Append("Buen Día Estimad@<br/><br/>");
                            MailBody.Append(objBandeja.DESCRIPCION + "<br/><br/>");
                            MailBody.Append("El código de notificación es: <b>" + DataUtil.ObjectToStringTryParse(item.Split('^')[1]) + "</b>.<br/><br/>");
                            MailBody.Append("Por favor ingrese al siguiente <a href='" + UrlSoftware + "'>enlace</a> y seleccione la opción <b>Extranet</b>. Ingrese su usuario y contraseña.<br/><br/>");
                            MailBody.Append("Saludos.");

                            mail.EnviarArchivoAdjuntoCiaa(CorreoMain, CorreoCC, "Plan de Acción AGA", MailBody, "", "", "", null, objBandeja.file_solicitud);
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
                Id_Informe = Id_Informe,
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult IndexUserAga()
        {
            ViewBag.Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_IV;
            ViewBag.Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
            ViewBag.Razon_Social = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_cb_Ano();

            return View();
        }

        public ActionResult VerNotificacion(string Index)
        {
            T_GENM_NOTIFICACION_FO o_Notificacion = new T_GENM_NOTIFICACION_FO();
            o_Notificacion = new T_GENM_NOTIFICACION_FO_LN().prd_detalle_notificacion_fo(Index);

            return PartialView("VerNotificacion", o_Notificacion);
        }

        public ActionResult VerNotificacionAga(string Index)
        {
            T_GENM_NOTIFICACION_FO o_Notificacion = new T_GENM_NOTIFICACION_FO();
            o_Notificacion = new T_GENM_NOTIFICACION_FO_LN().prd_detalle_notificacion_fo(Index);

            return PartialView("VerNotificacionAga", o_Notificacion);
        }

        [HttpGet]
        public ActionResult IndexIds()
        {
            ViewBag.Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_II;
            ViewBag.ListaEmpresa = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_V, 1);
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_cb_Ano();
            return View();
        }

        [HttpGet]
        public ActionResult IndexOps()
        {
            ViewBag.Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_I;
            ViewBag.ListaEmpresa = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_lider((int)EnumNotificacionObligatoria.NO_TIPO_V, 1);
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_cb_Ano();
            return View();
        }

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAnioSuceso(int Id_Persona_Juridica, int In_Id_Tipo_Suceso)
        {
            try
            {
                List<T_MAE_ANO> l_T_Ano_Suceso = new List<T_MAE_ANO>();

                l_T_Ano_Suceso = new T_GENM_SUCESO_NO_LN().prd_listar_ano_suceso(Id_Persona_Juridica, In_Id_Tipo_Suceso);


                return Json(new
                {
                    rpta = true,
                    data = l_T_Ano_Suceso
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

        [HttpPost]
        public ActionResult SaveNotificacionOps(T_GENM_BANDEJA_FO objBandeja)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPlanAccion"];

            try
            {
                List<T_GEND_FILE_NOTIFICA_FO> l_Archivo = new List<T_GEND_FILE_NOTIFICA_FO>();
                string message = "";
                string nombre = "";
                string ruta = "";

                if (objBandeja.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in objBandeja.file_solicitud)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, carpeta, null, out message, out nombre, out ruta))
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

                objBandeja.ID_NOTIFICACION_FO = DataUtil.NullString(objBandeja.XID_BANDEJA_FO).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objBandeja.XID_NOTIFICACION_FO, VariablesWeb.AuthKey));
                objBandeja.FEC_REG = Variables.FechaHoy;
                objBandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FEC_ACT = Variables.FechaHoy;
                objBandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FLG_ESTADO = true;
                objBandeja.LOGIN_I = VariablesWeb.oT_Genm_Usuario.LOGIN;


                result = new T_GENM_BANDEJA_FO_LN().prd_inserta_mensaje_fo(objBandeja, xEleArchivo);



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
                    if (flg_envio_correo)
                    {
                        int Id_CT = (int)EnumCoordinacionTecnica.Operaciones;
                        int Id_Notificacion = DataUtil.ObjectToIntTryParse(result["IdNotificacion"]);
                        string CorreoMain = objBandeja.LOGIN_I.ToLower() + "@mtc.gob.pe";
                        string CorreoCC = new T_GENM_BANDEJA_FO_LN().prd_get_email(Id_Notificacion, Id_CT);
                        string UrlSoftware = "https://siidgac.mtc.gob.pe";
                        CCorreo mail = new CCorreo();
                        StringBuilder MailBody = new StringBuilder();

                        MailBody.Append("Buen Día Estimad@<br/><br/>");
                        MailBody.Append(objBandeja.DESCRIPCION + "<br/><br/>");
                        MailBody.Append("El código de notificación es: <b>" + DataUtil.ObjectToStringTryParse(result["codigoNotificacion"]) + "</b>.<br/><br/>");
                        MailBody.Append("Por favor ingrese al siguiente <a href='" + UrlSoftware + "'>enlace</a> y seleccione la opción <b>Extranet</b>. Ingrese su usuario y contraseña.<br/><br/>");
                        MailBody.Append("Saludos.");

                        mail.EnviarArchivoAdjuntoCiaa(CorreoMain, CorreoCC, "Plan de Acción OPS", MailBody, "", "", "", null, objBandeja.file_solicitud);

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

        [HttpGet]
        public ActionResult IndexUserOps()
        {
            ViewBag.Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_I;
            ViewBag.Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
            ViewBag.Razon_Social = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_cb_Ano();

            return View();
        }

        [HttpPost]
        public ActionResult SaveNotificacionIds(T_GENM_BANDEJA_FO objBandeja)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPlanAccion"];

            try
            {
                List<T_GEND_FILE_NOTIFICA_FO> l_Archivo = new List<T_GEND_FILE_NOTIFICA_FO>();
                string message = "";
                string nombre = "";
                string ruta = "";

                if (objBandeja.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in objBandeja.file_solicitud)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, carpeta, null, out message, out nombre, out ruta))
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

                objBandeja.ID_NOTIFICACION_FO = DataUtil.NullString(objBandeja.XID_BANDEJA_FO).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objBandeja.XID_NOTIFICACION_FO, VariablesWeb.AuthKey));
                objBandeja.FEC_REG = Variables.FechaHoy;
                objBandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FEC_ACT = Variables.FechaHoy;
                objBandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FLG_ESTADO = true;
                objBandeja.LOGIN_I = VariablesWeb.oT_Genm_Usuario.LOGIN;


                result = new T_GENM_BANDEJA_FO_LN().prd_inserta_mensaje_fo(objBandeja, xEleArchivo);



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
                    if (flg_envio_correo)
                    {
                        int Id_CT = (int)EnumCoordinacionTecnica.Aeronavegavilidad;
                        int Id_Notificacion = DataUtil.ObjectToIntTryParse(result["IdNotificacion"]);
                        string CorreoMain = objBandeja.LOGIN_I.ToLower() + "@mtc.gob.pe";
                        string CorreoCC = new T_GENM_BANDEJA_FO_LN().prd_get_email(Id_Notificacion, Id_CT);
                        string UrlSoftware = "https://siidgac.mtc.gob.pe";
                        CCorreo mail = new CCorreo();
                        StringBuilder MailBody = new StringBuilder();

                        MailBody.Append("Buen Día Estimad@<br/><br/>");
                        MailBody.Append(objBandeja.DESCRIPCION + "<br/><br/>");
                        MailBody.Append("El código de notificación es: <b>" + DataUtil.ObjectToStringTryParse(result["codigoNotificacion"]) + "</b>.<br/><br/>");
                        MailBody.Append("Por favor ingrese al siguiente <a href='" + UrlSoftware + "'>enlace</a> y seleccione la opción <b>Extranet</b>. Ingrese su usuario y contraseña.<br/><br/>");
                        MailBody.Append("Saludos.");

                        mail.EnviarArchivoAdjuntoCiaa(CorreoMain, CorreoCC, "Plan de Acción AIR", MailBody, "", "", "", null, objBandeja.file_solicitud);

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

        [HttpGet]
        public ActionResult IndexUserIds()
        {
            ViewBag.Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_II;
            ViewBag.Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
            ViewBag.Razon_Social = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_cb_Ano();

            return View();
        }

        [HttpGet]
        public ActionResult IndexRai()
        {
            ViewBag.Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_III;
            ViewBag.ListaEmpresa = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_rai();
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_cb_Ano();
            return View();
        }

        public ActionResult addNotificacionRai()
        {
            T_GENM_NOTIFICACION_RAI o_Notificacion = new T_GENM_NOTIFICACION_RAI();
            o_Notificacion.o_T_GENM_SUCESO_NO = new T_GENM_SUCESO_NO();
            o_Notificacion.l_T_Genm_Persona_Juridica = new T_GENM_SUCESO_NO_LN().prd_listar_empresa_rai();
            o_Notificacion.l_T_Mae_Ano = new List<T_MAE_ANO>();
            o_Notificacion.l_T_Mae_Situacion_FO = new T_MAE_SITUACION_FO_LN().prd_select_situacion_fo().Where(p => p.ID_SITUACION_FO == 1 || p.ID_SITUACION_FO == 4).ToList();
            o_Notificacion.l_T_MAE_TAXONOMIA_SUCESO = new List<T_MAE_TAXONOMIA_SUCESO>();
            return PartialView("addNotificacionRai", o_Notificacion);
        }

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetTaxonomiaRai(int Id_Persona_Juridica = 0, int Id_Ano = 0)
        {
            try
            {
                List<T_MAE_TAXONOMIA_SUCESO> l_Taxanomia = new List<T_MAE_TAXONOMIA_SUCESO>();

                l_Taxanomia = new T_MAE_TAXONOMIA_SUCESO_LN().prd_get_grupo_adrep(Id_Persona_Juridica, Id_Ano);


                return Json(new
                {
                    rpta = true,
                    data = l_Taxanomia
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

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAnioRai(int Id_Persona_Juridica)
        {
            try
            {
                List<T_MAE_ANO> l_T_Ano_Suceso = new List<T_MAE_ANO>();

                l_T_Ano_Suceso = new T_GENM_SUCESO_NO_LN().prd_get_anio_rai(Id_Persona_Juridica);

                List<T_GENM_USUARIO> l_Correo = new List<T_GENM_USUARIO>();

                l_Correo = new T_GENM_NOTIFICACION_RAI_LN().prd_get_correo_rai(Id_Persona_Juridica);


                return Json(new
                {
                    rpta = true,
                    data = l_T_Ano_Suceso,
                    datacorreo = l_Correo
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

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCodigoRai(int Id_Persona_Juridica = 0, int Id_Ano = 0, string Id_Taxanomia = "")
        {
            try
            {
                List<T_GENM_SUCESO_NO> l_Taxanomia = new List<T_GENM_SUCESO_NO>();

                l_Taxanomia = new T_GENM_SUCESO_NO_LN().prd_get_codigo_rai(Id_Persona_Juridica, Id_Ano, Id_Taxanomia);


                return Json(new
                {
                    rpta = true,
                    data = l_Taxanomia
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

        [HttpPost]
        public ActionResult SaveNotificacionRai(T_GEND_ENVIOS_RAI objBandeja)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            string Id_Informe = "";
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaACRai"];

            try
            {
                List<T_GEND_FILE_NOTIFICA_RAI> l_Archivo = new List<T_GEND_FILE_NOTIFICA_RAI>();
                string message = "";
                string nombre = "";
                string ruta = "";

                if (objBandeja.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in objBandeja.file_solicitud)
                    {

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, carpeta, null, out message, out nombre, out ruta))
                        {
                            T_GEND_FILE_NOTIFICA_RAI o_Archivo = new T_GEND_FILE_NOTIFICA_RAI();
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
                        select new XElement("T_GEND_FILE_NOTIFICA_RAI",
                                        new XElement("ARCHIVO", emp.ARCHIVO),
                                        new XElement("DESCRIPCION", emp.DESCRIPCION)
                                    ));

                
                objBandeja.ID_NOTIFICACION_RAI = DataUtil.NullString(objBandeja.XID_NOTIFICACION_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objBandeja.XID_NOTIFICACION_RAI, VariablesWeb.AuthKey));
                objBandeja.ID_ENVIOS_RAI = DataUtil.NullString(objBandeja.XID_ENVIOS_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objBandeja.XID_ENVIOS_RAI, VariablesWeb.AuthKey));
                objBandeja.FEC_REG = Variables.FechaHoy;
                objBandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FEC_ACT = Variables.FechaHoy;
                objBandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objBandeja.FLG_ESTADO = true;
                objBandeja.LOGIN_I = VariablesWeb.oT_Genm_Usuario.LOGIN;
                objBandeja.ID_PERFIL = (int)EnumPerfil.Bandeja_Plan_Accion_Rai_User;

                result = new T_GEND_ENVIOS_RAI_LN().prd_inserta_notificacion_rai(objBandeja, xEleArchivo);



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
                    if (flg_envio_correo)
                    {
                        string CodigoNumero = DataUtil.ObjectToStringTryParse(result["codigoNumero"]);

                        foreach (var item in CodigoNumero.Split(','))
                        {
                            int Id_CT = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                            int Id_Notificacion = DataUtil.ObjectToIntTryParse(item.Split('^')[0]);
                            string CorreoMain = objBandeja.LOGIN_I.ToLower() + "@mtc.gob.pe";
                            string CorreoCC = new T_GEND_ENVIOS_RAI_LN().prd_get_email_rai(Id_Notificacion, Id_CT);
                            string UrlSoftware = "https://siidgac.mtc.gob.pe";
                            CCorreo mail = new CCorreo();
                            StringBuilder MailBody = new StringBuilder();

                            MailBody.Append("Buen Día Estimad@<br/><br/>");
                            MailBody.Append(objBandeja.DESCRIPCION + "<br/><br/>");
                            MailBody.Append("El código de notificación es: <b>" + DataUtil.ObjectToStringTryParse(item.Split('^')[1]) + "</b>.<br/><br/>");
                            MailBody.Append("Por favor ingrese al siguiente <a href='" + UrlSoftware + "'>enlace</a> y seleccione la opción <b>Extranet</b>. Ingrese su usuario y contraseña.<br/><br/>");
                            MailBody.Append("Saludos.");

                            mail.EnviarArchivoAdjuntoCiaa(CorreoMain, CorreoCC, "Plan de Acción RAI", MailBody, "", "", "", null, objBandeja.file_solicitud);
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
                Id_Informe = Id_Informe,
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult ListarNotificacionRai(int Id_Persona_Juridica = 0, string Id_Numero = "", int Id_Anio = 0, int NumPag = 0, int CantRegxPag = 10)
        {
            var lNotificacion = new T_GENM_NOTIFICACION_RAI_LN().prd_pag_notificacion_rai(Id_Persona_Juridica, Id_Numero, Id_Anio, NumPag, CantRegxPag);

            var total = lNotificacion.Count == 0 ? 0 : lNotificacion[0].TotalVirtual;

            return Json(new { Rpta = true, l_Data = lNotificacion, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult VerNotificacionRai(string Index)
        {
            T_GENM_NOTIFICACION_RAI o_Notificacion = new T_GENM_NOTIFICACION_RAI();
            o_Notificacion = new T_GENM_NOTIFICACION_RAI_LN().prd_detalle_notificacion_rai(Index);

            return PartialView("VerNotificacionRai", o_Notificacion);
        }

        [HttpGet]
        public ActionResult IndexUserRai()
        {
            ViewBag.Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_III;
            ViewBag.Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
            ViewBag.Razon_Social = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_cb_Ano();

            return View();
        }

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCorreoRai(int Id_Persona_Juridica = 0)
        {
            try
            {
                List<T_GENM_USUARIO> l_Correo = new List<T_GENM_USUARIO>();

                l_Correo = new T_GENM_NOTIFICACION_RAI_LN().prd_get_correo_rai(Id_Persona_Juridica);


                return Json(new
                {
                    rpta = true,
                    data = l_Correo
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

        [HttpGet]
        public ActionResult ViewNotificacion()
        {
            int Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

            T_GENM_NOTIFICACION_RAI o_Notificacion = new T_GENM_NOTIFICACION_RAI();
            o_Notificacion.l_T_Genm_Notificacion_Rai = new T_GENM_NOTIFICACION_RAI_LN().prd_get_notificacion_rai(Id_Persona_Juridica);

            if (o_Notificacion.l_T_Genm_Notificacion_Rai.Count == 0)
            {
                return RedirectToAction("IndexUserRai");
            }

            return View(o_Notificacion);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveExpediente(T_GENM_NOTIFICACION_RAI o_Notificacion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                
                o_Notificacion.FEC_ACT = DateTime.Now;
                o_Notificacion.FEC_ACT = Variables.FechaHoy;
                o_Notificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Notificacion.ID_NOTIFICACION_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Notificacion.XID_NOTIFICACION_RAI.Trim(), VariablesWeb.AuthKey));
                o_Notificacion.FLG_EXPEDIENTE = true;

                result = new T_GENM_NOTIFICACION_RAI_LN().prd_update_expediente_rai(o_Notificacion);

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
