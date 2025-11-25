using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Microsoft.Reporting.WebForms;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystemAttribute]
    public class ExpedienteController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento();

            return View();
        }

        public JsonResult ListarPersonalAeronautico(string objTipoDocumento, string objNumeroDocumento, string objApellidos, string objNombres, int page = 0, int pagesize = 10)
        {
            List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_sel_pag_personal_aeronautico(objTipoDocumento, objNumeroDocumento, objApellidos, objNombres, page, pagesize);

            pagesize = l_GENM_PERSONAL_AERONAUTICO.Count == 0 ? 0 : l_GENM_PERSONAL_AERONAUTICO[0].TotalVirtual;

            return Json(new { l_GENM_PERSONAL_AERONAUTICO = l_GENM_PERSONAL_AERONAUTICO, pageSize = pagesize });
        }

        //
        // GET: /Expediente/
        public ActionResult IndexExpediente(string XID_PERSONAL_AERONAUTICO)
        {
            T_GENM_EXPEDIENTE_LICENCIA o_TGENM_EXPEDIENTE_LICENCIA = new T_GENM_EXPEDIENTE_LICENCIA();
            T_GENM_PERSONAL_AERONAUTICO T_GENM_PERSONAL = new T_GENM_PERSONAL_AERONAUTICO();
            T_GENM_PERSONAL = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_dato_personal_Aeronautico(XID_PERSONAL_AERONAUTICO);
            o_TGENM_EXPEDIENTE_LICENCIA.TITULO = "Expediente: " + T_GENM_PERSONAL.NOMBRE_COMPLETO + " (CÓDIGO: " + T_GENM_PERSONAL.ID_PERSONAL_AERONAUTICO + ")";

            o_TGENM_EXPEDIENTE_LICENCIA.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            return View(o_TGENM_EXPEDIENTE_LICENCIA);
        }

        public ActionResult Expediente(string Id_Personal_Aeronautico, string Index, string Id_Licencia)
        {
            ViewBag.ListarTipoExpediente = new T_MAE_TIPO_EXPEDIENTE_LIC_LN().prd_select_tipo_expediente_lic();
            T_GENM_EXPEDIENTE_LICENCIA o_TGENM_EXPEDIENTE;

            T_GENM_LICENCIA o_TGENM_LICENCIA = new T_GENM_LICENCIA();
            o_TGENM_LICENCIA.XID_LICENCIA = Id_Licencia;
            o_TGENM_LICENCIA = new T_GENM_LICENCIA_LN().prd_det_Licencia(o_TGENM_LICENCIA);


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TGENM_EXPEDIENTE = new T_GENM_EXPEDIENTE_LICENCIA();
                o_TGENM_EXPEDIENTE.FLG_ESTADO = true;
                o_TGENM_EXPEDIENTE.XID_PERSONAL_AERONAUTICO = Id_Personal_Aeronautico;
                o_TGENM_EXPEDIENTE.NRO_LEGAJO = CShrapEncryption.DecryptString(Id_Personal_Aeronautico, VariablesWeb.AuthKey).PadLeft(8, '0');
                o_TGENM_EXPEDIENTE.TIPO_LICENCIA = o_TGENM_LICENCIA.TIPO_LICENCIA;
                o_TGENM_EXPEDIENTE.XID_TIPO_LICENCIA = o_TGENM_LICENCIA.XID_TIPO_LICENCIA;
                o_TGENM_EXPEDIENTE.XID_LICENCIA = o_TGENM_LICENCIA.XID_LICENCIA;
                return PartialView("NuevoExpediente", o_TGENM_EXPEDIENTE);
                
            }else {
                o_TGENM_EXPEDIENTE = new T_GENM_EXPEDIENTE_LICENCIA();
                return PartialView(o_TGENM_EXPEDIENTE);
            }

        }

        [HttpPost]
        public JsonResult ListarLicencia(string objId_Personal_Aeronautico)
        {
            List<T_GENM_LICENCIA> l_GENM_LICENCIA = new T_GENM_LICENCIA_LN().prd_sel_pag_licencia(objId_Personal_Aeronautico);

            return Json(new { l_GENM_LICENCIA = l_GENM_LICENCIA });
        }

        public JsonResult SaveExpediente(T_GENM_EXPEDIENTE_LICENCIA o_Genm_Expediente, HttpPostedFileBase Documento_Adjunto)
        {
            o_Genm_Expediente.FEC_ACT = DateTime.Now;
            o_Genm_Expediente.FEC_REG = DateTime.Now;

            var valido = TryUpdateModel<T_GENM_EXPEDIENTE_LICENCIA>(o_Genm_Expediente);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Documento_Adjunto == null)
            {
                valido = false;
                ModelState.AddModelError("DOCUMENTO_ADJUNTO", "Debe Adjuntar el documento");
            }/*
            else if (Documento_Adjunto.ContentType != "application/pdf")
            {
                valido = false;
                ModelState.AddModelError("DOCUMENTO_ADJUNTO", "Solo se permite guardar archivos PDF");
            }*/

            if (valido)
            {
                try
                {
                    string message = "";
                    string Nombre_Archivo = "";

                    if (SaveArchivoFisico(Documento_Adjunto, o_Genm_Expediente, out message,out Nombre_Archivo))
                    {
                        if (DataUtil.NullString(o_Genm_Expediente.XID_EXPEDIENTE_LICENCIA).Trim().Equals(string.Empty))
                        {
                            o_Genm_Expediente.FEC_REG = Variables.FechaHoy;
                            o_Genm_Expediente.FLG_ESTADO = true;
                            o_Genm_Expediente.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            //o_Genm_Expediente.RUTA = message;
                            o_Genm_Expediente.NOMBRE_ARCHIVO = Nombre_Archivo;
                            result = new T_GENM_EXPEDIENTE_LICENCIA_LN().prd_inserta_expediente(o_Genm_Expediente);
                        }
                        else
                        {
                            o_Genm_Expediente.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Genm_Expediente.FEC_ACT = Variables.FechaHoy;
                            //result = new T_GENM_DOCUMENTO_LN().prd_actualiza_documento(o_Genm_Documento);
                        }
                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(message);

                            lista.Add("*", result["message"].ToString());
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
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, T_GENM_EXPEDIENTE_LICENCIA o_Genm_Expediente, out string message, out string Nombre_Archivo)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaLicencias"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaExpedientesLic"];

                string extension =  Path.GetExtension(Archivo.FileName).ToLower();

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + carpeta
                    + @"\" + Expediente;

                string FileName = "DGAC$" + CShrapEncryption.DecryptString(o_Genm_Expediente.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey)
                                  + "_" + o_Genm_Expediente.NRO_LEGAJO
                                  + "_" + CShrapEncryption.DecryptString(o_Genm_Expediente.XID_TIPO_LICENCIA, VariablesWeb.AuthKey)
                                  + "_" + CShrapEncryption.DecryptString(o_Genm_Expediente.XID_TIPO_EXPEDIENTE_LIC, VariablesWeb.AuthKey)
                                  + "_" + DateTime.Now.ToString("yyyyMMddhhmmss")
                                  + extension;

                


                /*
                string Nombre_Archivo_Lic = "DGAC/" 
                    + "." + CShrapEncryption.DecryptString(o_Genm_Expediente.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey)
                    + "." + o_Genm_Expediente.NRO_LEGAJO
                    + "." + CShrapEncryption.DecryptString(o_Genm_Expediente.XID_TIPO_LICENCIA, VariablesWeb.AuthKey)
                    + "." + CShrapEncryption.DecryptString(o_Genm_Expediente.XID_TIPO_EXPEDIENTE_LIC, VariablesWeb.AuthKey); */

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

        public bool DeleteArchivoFisico(string fileName)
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

        [HttpPost]
        public JsonResult ListarTipoExpediente(string objId_Licencia)
        {
            List<T_MAE_TIPO_EXPEDIENTE_LIC> l_GENM_TIPO_EXPEDIENTE_LIC = new T_GENM_EXPEDIENTE_LICENCIA_LN().prd_select_expediente_licencia(objId_Licencia);
            return Json(new { l_GENM_TIPO_EXPEDIENTE_LIC = l_GENM_TIPO_EXPEDIENTE_LIC });
        }

        [HttpPost]
        public JsonResult ListarExpediente(string objId_Licencia, string objId_Tipo_Expediente, int page = 0, int pageSize = 10)
        {
            objId_Tipo_Expediente = objId_Tipo_Expediente.Equals("0") == true ? CShrapEncryption.EncryptString("0",VariablesWeb.AuthKey) : objId_Tipo_Expediente;
            List<T_GENM_EXPEDIENTE_LICENCIA> l_GENM_EXPEDIENTE_LICENCIA = new T_GENM_EXPEDIENTE_LICENCIA_LN().prd_sel_pag_Expediente(objId_Licencia, objId_Tipo_Expediente, page, pageSize);

            pageSize = l_GENM_EXPEDIENTE_LICENCIA.Count == 0 ? 0 : l_GENM_EXPEDIENTE_LICENCIA[0].TotalVirtual;

            return Json(new { l_GENM_EXPEDIENTE_LICENCIA = l_GENM_EXPEDIENTE_LICENCIA, pageSize = pageSize });
        }

        public ActionResult DownloadDocumento(string XID_EXPEDIENTE_LICENCIA)
        {
            T_GENM_EXPEDIENTE_LICENCIA o_Expediente = new T_GENM_EXPEDIENTE_LICENCIA();
            o_Expediente = new T_GENM_EXPEDIENTE_LICENCIA_LN().prd_detalle_Expediente(XID_EXPEDIENTE_LICENCIA);



            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaLicencias"];
            string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaExpedientesLic"];

            //string extension = Path.GetExtension(Archivo.FileName).ToLower();

            string Ruta_Documento =
                  @"\\" + server
                + @"\" + carpeta
                + @"\" + Expediente;


            Ruta_Documento = Ruta_Documento + @"\" + o_Expediente.NOMBRE_ARCHIVO;
            string contentType = MimeMapping.GetMimeMapping(o_Expediente.NOMBRE_ARCHIVO);           
            return File(Ruta_Documento, contentType);
        }

        [HttpPost]
        public JsonResult EliminarExpediente(string Id_Expediente)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_EXPEDIENTE_LICENCIA objExpediente = new T_GENM_EXPEDIENTE_LICENCIA();

                objExpediente.XID_EXPEDIENTE_LICENCIA = Id_Expediente;

                objExpediente.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objExpediente.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_EXPEDIENTE_LICENCIA_LN().prd_Eliminar_Expediente(objExpediente);

                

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

        public ActionResult ResumenExpediente(string XID_PERSONAL_AERONAUTICO)
        {
            T_GENM_EXPEDIENTE_LICENCIA o_TGENM_EXPEDIENTE_LICENCIA = new T_GENM_EXPEDIENTE_LICENCIA();
            T_GENM_PERSONAL_AERONAUTICO T_GENM_PERSONAL = new T_GENM_PERSONAL_AERONAUTICO();
            T_GENM_PERSONAL = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_dato_personal_Aeronautico(XID_PERSONAL_AERONAUTICO);
            o_TGENM_EXPEDIENTE_LICENCIA.TITULO = "Expediente: " + T_GENM_PERSONAL.NOMBRE_COMPLETO + " (CÓDIGO: " + T_GENM_PERSONAL.ID_PERSONAL_AERONAUTICO + ")";

            o_TGENM_EXPEDIENTE_LICENCIA.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            return View(o_TGENM_EXPEDIENTE_LICENCIA);
        }
    }
}
