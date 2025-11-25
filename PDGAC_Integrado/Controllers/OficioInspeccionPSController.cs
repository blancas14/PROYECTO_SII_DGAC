using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Novacode;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class OficioInspeccionPSController : baseController
    {
        
        public int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));
        string logo = "https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC.png";
        string Link = "https://siidgac.mtc.gob.pe";
        //
        // GET: /OficioInspeccionPS/
        [UserSystemAttribute]
        public ActionResult Index(string Index = "")
        {            
            T_GENM_INSPECCION_PS o_Inspeccion = new T_GENM_INSPECCION_PS();
            o_Inspeccion.XID_INSPECCION_PS = Index;
            o_Inspeccion = new T_GENM_INSPECCION_PS_LN().prd_sel_inspeccion_ps(o_Inspeccion.XID_INSPECCION_PS);

            T_GENM_OFICIO_INSPECCION_PS o_Oficio_PS = new T_GENM_OFICIO_INSPECCION_PS();
            o_Oficio_PS.XID_INSPECCION_PS = o_Inspeccion.XID_INSPECCION_PS;
            o_Oficio_PS.XID_PLAN_ANUAL_PS = o_Inspeccion.XID_PLAN_ANUAL_PS;
            o_Oficio_PS.ID_PERSONA_JURIDICA = o_Inspeccion.ID_PERSONA_JURIDICA;
            o_Oficio_PS.DIRECCION = o_Inspeccion.DIRECCION;
            o_Oficio_PS.SIGLAS_OFICIO = "-MTC/12.04-AVS";
            o_Oficio_PS.l_T_MAE_ACRONIMO =  new T_MAE_ACRONIMO_LN().prd_select_acronimo();
            o_Oficio_PS.l_T_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_firma_oficio_ps(coordinacion_tecnica,(int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
            o_Oficio_PS.l_T_GENM_CARGO = new T_GENM_CARGO_LN().prd_cargo_oficio_ps((int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
            o_Oficio_PS.l_T_GENM_PERSONA_NATURAL = new T_GENM_CONTACTO_LN().prd_select_contacto_oficio(o_Inspeccion.XID_PERSONA_JURIDICA);
            o_Oficio_PS.OBS_CUERPO = "Tengo el agrado de dirigirme a usted para informarle que el día " + o_Inspeccion.DIA_FECHA + " del presente, aproximadamente a las " + o_Inspeccion.HORA_PRUEBA + " horas, se realizó una prueba de seguridad con la finalidad de verificar las medidas de seguridad aplicadas para el control de acceso a la zona de seguridad restringida de " + o_Inspeccion.RAZON_SOCIAL ;
            o_Oficio_PS.OBS_ACCION = "En atención a lo antes descrito, se solicita a su representada el envío de las acciones correctivas, dentro de los diez (10) días hábiles siguientes contados a partir del día hábil siguiente a la recepción del presente oficio, describiendo la(s) acción(es) correctiva(s) a ser implementada(s), incluyendo el nombre del responsable y el plazo propuesto o en su defecto, adjuntar la evidencia de la acción ya implementada.";

            return View(o_Oficio_PS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult SaveOficioPS(T_GENM_OFICIO_INSPECCION_PS objOficioPS)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string error_mensaje = "";
            string message = "";
            string Id_Oficio_PS = "";

            try
            {
                //Datos Oficio

                objOficioPS.ID_COORDINACION_TECNICA = coordinacion_tecnica;
                objOficioPS.FEC_REG = Variables.FechaHoy;
                objOficioPS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;


                if (DataUtil.NullString(objOficioPS.XID_OFICIO_INSPECCION_PS).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_OFICIO_INSPECCION_PS_LN().prd_inserta_oficio_ps(objOficioPS);
                    Id_Oficio_PS = CShrapEncryption.EncryptString(result["Id_Oficio_PS"].ToString(), VariablesWeb.AuthKey);
                }
                else
                {
                    result = new T_GENM_OFICIO_INSPECCION_PS_LN().prd_update_oficio_ps(objOficioPS);
                    Id_Oficio_PS = objOficioPS.XID_OFICIO_INSPECCION_PS;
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
                    if (SaveWordOficioPS(Id_Oficio_PS, out message))
                    {
                        error_mensaje = "Exito al generar el Ofico";
                    }
                    else
                    {
                        error_mensaje = "Se genero el Oficio sin el Word " + message;
                        lista.Add("*", error_mensaje);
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
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarOficios(string objInspeccion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_OFICIO_INSPECCION_PS> l_T_GENM_VER_OFICIOS = new List<T_GENM_OFICIO_INSPECCION_PS>();

            if (!objInspeccion.Trim().Equals(string.Empty))
            {

                l_T_GENM_VER_OFICIOS = new T_GENM_OFICIO_INSPECCION_PS_LN().prd_det_oficio_insp_ps(objInspeccion);
                
            }

            pageSize = l_T_GENM_VER_OFICIOS.Count == 0 ? 0 : 10;
            return Json(new { l_T_GENM_VER_OFICIOS = l_T_GENM_VER_OFICIOS, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult EditarOficio(string Index)
        {
            T_GENM_OFICIO_INSPECCION_PS Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION_PS();
            Oficio_Inspeccion.XID_OFICIO_INSPECCION_PS = Index;
            Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION_PS_LN().prd_det_oficio_ps(Oficio_Inspeccion);

            return Json(new { rpta = true, l_Oficio = Oficio_Inspeccion }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool SaveWordOficioPS(string Id_Oficio_PS, out string message)
        {
            try
            {
                string fileName = "";
                string Tipo_Letra = "Frutiger-Light";

                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosPS"];
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];


                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosAirOpe1"];

                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta
                    ;



                T_GENM_OFICIO_INSPECCION_PS oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_PS_LN().prd_rpt_oficio_ps(Id_Oficio_PS);
                
                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta + @"\" + oficio_inspeccion.DESC_ANIO_PS;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\PlantillaOficioPS.docx";


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESC_ACRONIMO));
                    document.AddCustomProperty(new CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_REPRESENTANTE));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESC_CARGO_CONTACTO));
                    document.AddCustomProperty(new CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION));                    
                    document.AddCustomProperty(new CustomProperty("_CUERPO", oficio_inspeccion.OBS_CUERPO));
                    //document.AddCustomProperty(new CustomProperty("_OBS_PRUEBA", oficio_inspeccion.OBS_PRUEBA));


                    document.AddCustomProperty(new CustomProperty("_OBS_CORRECTIVA", oficio_inspeccion.OBS_ACCION));
                    document.AddCustomProperty(new CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.NOMBRE_INSPECTOR));
                    document.AddCustomProperty(new CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.DESC_CARGO_INSPECTOR));
                                        
                    Paragraph p = document.InsertParagraph();                    

                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + Id_Oficio_Inspeccion;                    
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                    //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    p.InsertPicture(pic1, 0); // Insert picture into paragraph.


                    var headerFormat = new Formatting();
                    headerFormat.FontFamily = new FontFamily(Tipo_Letra);
                    headerFormat.Size = 11;

                    int indice = 14;
                    
                    foreach (var obj in oficio_inspeccion.OBS_PRUEBA.Split('\n'))
                    {
                        p = document.Paragraphs[indice];
                        p.InsertParagraphAfterSelf(obj, false, headerFormat);
                        p.Alignment = Alignment.both;

                        indice++;
                    }

                    fileName = Regex.Replace(oficio_inspeccion.SIGLAS_OFICIO + "_" + oficio_inspeccion.ID_OFICIO_INSPECCION_PS, @"[^\w\s.!@$%^&*()\-\/]+", "");
                    fileName = fileName.Replace("/", ""); 

                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", fileName));


                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystemAttribute]
        public ActionResult DescargarOficio(string Index = "")
        {
            string fileName = "";
            string Ruta_Documento = "";
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosPS"];
                        
            string type = "docx";
            string ContentType = GetMimeType(type);


            T_GENM_OFICIO_INSPECCION_PS oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_PS_LN().prd_rpt_oficio_ps(Index);

            fileName = Regex.Replace(oficio_inspeccion.SIGLAS_OFICIO + "_" + oficio_inspeccion.ID_OFICIO_INSPECCION_PS, @"[^\w\s.!@$%^&*()\-\/]+", "");
            fileName = fileName.Replace("/", ""); 

            Ruta_Documento = @"\\" + server + @"\" + carpeta + @"\" + oficio_inspeccion.DESC_ANIO_PS
                            + @"\" + fileName + "." + type;
                        
            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = oficio_inspeccion.SIGLAS_OFICIO + "_" + oficio_inspeccion.RAZON_SOCIAL, Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + cd.FileName.ToString() + ".docx");

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EnviarExtranet(string Index)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string message = "";
            string nombre = "";
            string ruta = "";

            try
            {
                //Datos Oficio

                List<T_GENM_OFICIO_INSPECCION_PS> l_lista_contacto = new T_GENM_OFICIO_INSPECCION_PS_LN().prd_get_contacto_oficio(Index);

                foreach (var item in l_lista_contacto)
                {
                    
                    
                    T_GENM_ARCHIVO_EXTRANET o_Archivos = new T_GENM_ARCHIVO_EXTRANET();
                    o_Archivos.NOMBRE_TIPO_ARCHIVO = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_sel_tip_archivo_ext().Where(p => p.ID_TIPO_ARCHIVO_EXTRANET == (int)EnumTipoArchivoDGAC.Pruebas).First().DESCRIPCION;
                    o_Archivos.NOMBRE_EMPRESA = item.RAZON_SOCIAL.Replace('"', ' ').Replace(',', ' ').Trim();
                    o_Archivos.NOMBRE_USUARIO = item.NOMBRE_REPRESENTANTE.Replace('"', ' ').Replace(',', ' ').Trim();
                    o_Archivos.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(item.ID_PERSONA_JURIDICA.ToString(), VariablesWeb.AuthKey);
                    o_Archivos.FEC_REG = Variables.FechaHoy;
                    o_Archivos.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Archivos.XID_USUARIO = CShrapEncryption.EncryptString(item.ID_USUARIO.ToString(), VariablesWeb.AuthKey);
                    o_Archivos.ID_TIPO_ARCHIVO_ORIGEN = (int)EnumTipoArchivoExtranet.ArchivosDGAC;
                    o_Archivos.XID_TIPO_ARCHIVO_EXTRANET = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse((int)EnumTipoArchivoDGAC.Pruebas), VariablesWeb.AuthKey);
                    o_Archivos.DESCRIPCION_ANO = item.DESC_ANIO;
                    o_Archivos.XID_ANO = CShrapEncryption.EncryptString(item.ID_ANO.ToString(), VariablesWeb.AuthKey);

                    if (SaveArchivoFisico(o_Archivos, Index, out message, out nombre, out ruta))
                    {
                        o_Archivos.DESCRIPCION = nombre.Split('.')[0];
                        o_Archivos.ARCHIVO = nombre;
                        o_Archivos.RUTA = ruta;
                        o_Archivos.ID_GIRO = 0;


                        result = new T_GENM_ARCHIVO_EXTRANET_LN().prd_inserta_oficio_extranet(o_Archivos, Index);

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(ruta + nombre);

                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            StringBuilder MailBody = new StringBuilder();

                            MailBody.Append("<h2><font color='#4B83C8' >Alerta de Archivos AVSEC - DGAC</font></h2>");
                            MailBody.Append("<p>La Coordinación Técnica de AVSEC ha compartido un archivo con usted. A continuación se muestra el detalle del proceso:<br><br>");
                            MailBody.Append("<table>");

                            MailBody.Append("<tr>");
                            MailBody.Append("<td><b>Empresa</b></td>");
                            MailBody.Append("<td><b>:</b></td>");
                            MailBody.Append("<td>" + o_Archivos.NOMBRE_EMPRESA + "</td>");
                            MailBody.Append("</tr>");

                            MailBody.Append("<tr>");
                            MailBody.Append("<td><b>Trabajador</b></td>");
                            MailBody.Append("<td><b>:</b></td>");
                            MailBody.Append("<td>" + o_Archivos.NOMBRE_USUARIO + "</td>");
                            MailBody.Append("</tr>");

                            MailBody.Append("<tr>");
                            MailBody.Append("<td><b>Año</b></td>");
                            MailBody.Append("<td><b>:</b></td>");
                            MailBody.Append("<td>" + o_Archivos.DESCRIPCION_ANO + "</td>");
                            MailBody.Append("</tr>");

                            MailBody.Append("<tr>");
                            MailBody.Append("<td><b>Tipo de Archivo</b></td>");
                            MailBody.Append("<td><b>:</b></td>");
                            MailBody.Append("<td>" + o_Archivos.NOMBRE_TIPO_ARCHIVO + "</td>");
                            MailBody.Append("</tr>");

                            MailBody.Append("<tr>");
                            MailBody.Append("<td><b>Archivo</b></td>");
                            MailBody.Append("<td><b>:</b></td>");
                            MailBody.Append("<td>" + nombre + "</td>");
                            MailBody.Append("</tr>");

                            MailBody.Append("<tr>");
                            MailBody.Append("<td><b>Fecha</b></td>");
                            MailBody.Append("<td><b>:</b></td>");
                            MailBody.Append("<td>" + Convert.ToDateTime(o_Archivos.FEC_REG).ToString("dd/MM/yyyy") + "</td>");
                            MailBody.Append("</tr>");


                            MailBody.Append("</table>");
                            MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");
                            MailBody.Append("<br><br><img src='" + logo + "' /><p align='left'><font size='3px'>Coordinación Técnica AVSEC<br /> Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></font> </p>");

                            T_GENM_ARCHIVO_EXTRANET obj_T_GENM_ARCHIVO_EXTRANET = new T_GENM_ARCHIVO_EXTRANET_LN().prd_mail_archivos_avsec_cc(Convert.ToInt32(EnumCoordinacionTecnica.AVSEC), Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.ID_USUARIO));

                            CCorreo mail = new CCorreo();
                            mail.EnviarCorreoCopiaDS(item.CORREO, "Extranet – Archivos AVSEC", MailBody, "", "", "", obj_T_GENM_ARCHIVO_EXTRANET.T_Genm_Persona_Natural, 0);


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

        public bool SaveArchivoFisico(T_GENM_ARCHIVO_EXTRANET o_Archivos, string Index, out string message, out string nombre, out string ruta)
        {
            try
            {
                string fileName = "";
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoExtranet"];

                string carpeta_tipo_archivo = o_Archivos.ID_TIPO_ARCHIVO_ORIGEN == 1 ? "ARCHIVOS DGAC" : "MIS ARCHIVOS";

                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta
                                    + @"\" + o_Archivos.NOMBRE_EMPRESA
                                    + @"\" + o_Archivos.NOMBRE_USUARIO
                                    + @"\" + o_Archivos.DESCRIPCION_ANO
                                    + @"\" + carpeta_tipo_archivo
                                    + @"\" + o_Archivos.NOMBRE_TIPO_ARCHIVO;


                string sourceFile = "";
                string destinationFile = "";
                string carpeta2 = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosPS"];

                string type = "docx";
                string ContentType = GetMimeType(type);

                T_GENM_OFICIO_INSPECCION_PS oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_PS_LN().prd_rpt_oficio_ps(Index);

                fileName = Regex.Replace(oficio_inspeccion.SIGLAS_OFICIO + "_" + oficio_inspeccion.ID_OFICIO_INSPECCION_PS, @"[^\w\s.!@$%^&*()\-\/]+", "");
                fileName = fileName.Replace("/", ""); 

                sourceFile = @"\\" + server + @"\" + carpeta2 + @"\" + oficio_inspeccion.DESC_ANIO_PS
                                + @"\" + fileName + "." + type;

                destinationFile = Ruta_Documento + @"\" + fileName + "." + type;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                if (System.IO.File.Exists(destinationFile))
                {
                    DeleteArchivoFisico(destinationFile);
                }
                System.IO.File.Copy(sourceFile, destinationFile);


                //string FileName = oficio_inspeccion.SIGLAS_OFICIO + "_" + oficio_inspeccion.ID_OFICIO_INSPECCION_PS + "." + type;

                string sub_ruta = o_Archivos.NOMBRE_EMPRESA
                                    + @"\" + o_Archivos.NOMBRE_USUARIO
                                    + @"\" + o_Archivos.DESCRIPCION_ANO
                                    + @"\" + carpeta_tipo_archivo
                                    + @"\" + o_Archivos.NOMBRE_TIPO_ARCHIVO;

                message = "El documento se guardo con exito";
                nombre = fileName + "." + type;
                ruta = sub_ruta;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombre = "";
                ruta = "";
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

    }
}
