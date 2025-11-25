using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystemAttribute]
    public class ArchivosExtranetController : baseController
    {
        //
        // GET: /ArchivosExtranet/

        string logo = "https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC.png";

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_ARCHIVO_EXTRANET o_Archivo = new T_GENM_ARCHIVO_EXTRANET();
            o_Archivo.T_Genm_Persona_Jurica = new T_GENM_PERSONA_JURIDICA_LN().prd_get_user_pj();
            return View(o_Archivo);
        }

        [UserSystem]
        public ActionResult IndexOut()
        {
            int PruebaExtranet = (int)EnumTipoArchivoDGAC.PruebasExtranet;

            var Id_Empresa = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
            var Id_Usuario = VariablesWeb.oT_Genm_Usuario.XUSUARIO;
            bool flg_confidencialidad = new T_GENM_ARCHIVO_EXTRANET_LN().prd_get_flg_confidencialidad(Id_Empresa,Id_Usuario);


            T_GENM_PERSONA_NATURAL obj_Persona_Natural = new T_GENM_PERSONA_NATURAL();
            obj_Persona_Natural.XPERSONANATURAL = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL.ToString(),VariablesWeb.AuthKey);

            obj_Persona_Natural = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(obj_Persona_Natural);

            ViewData["Nombre_Completo"] = obj_Persona_Natural.NOMBRE + " " + obj_Persona_Natural.APELLIDO_PATERNO + " " + obj_Persona_Natural.APELLIDO_MATERNO;
            ViewData["TIPO_DOCUMENTO"] = obj_Persona_Natural.TIPO_DOCUMENTO;
            ViewData["DNI"] = obj_Persona_Natural.NUMERO_DOCUMENTO;
            ViewData["RAZON_SOCIAL"] = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
            ViewData["TIPO_PRUEBA_EXT"] = CShrapEncryption.EncryptString(PruebaExtranet.ToString(), VariablesWeb.AuthKey);

            ViewBag.ListaTipoArchivo = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_sel_tip_archivo_ext().Where(p => p.ID_ARCHIVO_ORIGEN == (int)EnumTipoArchivoExtranet.ArchivosRecibidos).ToList();
            ViewBag.Lista_Ano = new T_MAE_ANO_LN().prd_cb_Ano();

            int rows = 0;

            if (flg_confidencialidad)
            {
                
                return PartialView("IndexOut");
                
            }else{
                rows = new T_GENM_ARCHIVO_EXTRANET_LN().prd_get_rows_confidencialidad(Id_Empresa, Id_Usuario);

                if(rows == 0)
                {
                    return PartialView("IndexIn");
                }
                else
                {
                    return PartialView("IndexConfindencialidad");
                }
                
            }
            
        }

        [UserSystem]
        public ActionResult NewArchivo()
        {
            T_GENM_ARCHIVO_EXTRANET o_Archivo_Extranet = new T_GENM_ARCHIVO_EXTRANET();

            //o_Archivo_Extranet.T_Genm_Persona_Jurica = new T_GENM_PERSONA_JURIDICA_LN().prd_pj_certi_autorizada();
            o_Archivo_Extranet.T_Genm_Persona_Jurica = new List<T_GENM_PERSONA_JURIDICA>();
            o_Archivo_Extranet.T_Genm_Usuario = new List<T_GENM_USUARIO>();
            o_Archivo_Extranet.l_Mae_Tipo_Archivo = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_sel_tip_archivo_ext().Where(p => p.ID_ARCHIVO_ORIGEN == (int)EnumTipoArchivoExtranet.ArchivosDGAC).ToList();
            o_Archivo_Extranet.l_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            o_Archivo_Extranet.T_Genm_Giro = new T_GENM_GIRO_LN().prd_giro_avsec((int)EnumCoordinacionTecnica.AVSEC);

            return PartialView("NewArchivo",o_Archivo_Extranet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetUsuarioPJ(string Id_Persona_Juridica)
        {
            try
            {

                List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_get_user_avsec_pj(Id_Persona_Juridica);
                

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
        public JsonResult FileDiscrepancia(T_GENM_ARCHIVO_EXTRANET o_T_Genm_Archivo_Extranet, HttpPostedFileBase DOCUMENTO_ADJUNTO)
        {
            o_T_Genm_Archivo_Extranet.FEC_ACT = DateTime.Now;
            o_T_Genm_Archivo_Extranet.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            string Link = "https://siidgac.mtc.gob.pe";

            int size_file = 0;
            var valido = TryUpdateModel<T_GENM_ARCHIVO_EXTRANET>(o_T_Genm_Archivo_Extranet);

            if (DOCUMENTO_ADJUNTO != null)
            {
                size_file = DOCUMENTO_ADJUNTO.ContentLength;
                if (size_file > 5242880) //5MB
                {
                    valido = false;
                    ModelState.AddModelError("ARCHIVO", "El Archivo adjunto no debe superar los 5MB");
                }
                else if (DOCUMENTO_ADJUNTO.ContentType != "application/pdf")
                {
                    valido = false;
                    ModelState.AddModelError("ARCHIVO", "Solo se permite guardar archivos de tipo PDF");
                }
            }

            if (valido)
            {                

                try
                {
                    string message = "";
                    string nombre = "";
                    string ruta = "";

                    string tipo_archivo = o_T_Genm_Archivo_Extranet.TIPO_ARCHIVO;

                    var name_tp_archivo = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_sel_tip_archivo_ext().Where(p => p.XID_TIPO_ARCHIVO_EXTRANET == o_T_Genm_Archivo_Extranet.XID_TIPO_ARCHIVO_EXTRANET).First().DESCRIPCION;
                    string name_archivo = name_tp_archivo.Trim();

                    string anio = "";
                    string Id_Empresa = "";
                    string Id_Usuario = "";

                    if (tipo_archivo == "1")
                    {
                        Id_Empresa = o_T_Genm_Archivo_Extranet.XID_PERSONA_JURIDICA;
                        Id_Usuario = o_T_Genm_Archivo_Extranet.XID_USUARIO;
                    }
                    else
                    {
                        Id_Empresa = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                        Id_Usuario = VariablesWeb.oT_Genm_Usuario.XUSUARIO;
                    }

                    anio = o_T_Genm_Archivo_Extranet.DESCRIPCION_ANO;

                    var empresa = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social().Where(p => p.XPERSONAJURIDICA == Id_Empresa).First().RAZON_SOCIAL;

                    string nombre_empresa = empresa.Replace('"', ' ').Replace(',', ' ').Trim();


                    foreach (var item in Id_Usuario.Split(','))
                    {

                        var name_usuario = new T_GENM_USUARIO_LN().prd_get_usuario_pj(Id_Empresa).Where(p => p.XUSUARIO == item).First().FULLNAME_PERSONA_NATURAL;

                        string nombre_usuario = name_usuario.Trim();

                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, anio, nombre_empresa, nombre_usuario, tipo_archivo, name_archivo, out message, out nombre, out ruta))
                        {

                            o_T_Genm_Archivo_Extranet.XID_PERSONA_JURIDICA = Id_Empresa;
                            o_T_Genm_Archivo_Extranet.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_Archivo_Extranet.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_Archivo_Extranet.XID_USUARIO = item;
                            o_T_Genm_Archivo_Extranet.ID_TIPO_ARCHIVO_ORIGEN = Convert.ToInt32(tipo_archivo);
                            o_T_Genm_Archivo_Extranet.DESCRIPCION = nombre.Split('.')[0];
                            o_T_Genm_Archivo_Extranet.ARCHIVO = nombre;
                            o_T_Genm_Archivo_Extranet.RUTA = ruta;
                            o_T_Genm_Archivo_Extranet.ID_GIRO = 0;

                            result = new T_GENM_ARCHIVO_EXTRANET_LN().prd_inserta_archivo_extranet(o_T_Genm_Archivo_Extranet);
                            //result["Id_Det_Archivo"] = o_T_Genm_Archivo_Extranet.XID_DET_ARCHIVO_EXTRANET;

                            if (!Convert.ToBoolean(result["flag"]))
                            {
                                DeleteArchivoFisico(nombre);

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

                                if (o_T_Genm_Archivo_Extranet.ID_TIPO_ARCHIVO_ORIGEN == (int)EnumTipoArchivoExtranet.ArchivosRecibidos)
                                {


                                    MailBody.Append("<h2><font color='#4B83C8' >Alerta de Archivos AVSEC - DGAC</font></h2>");
                                    MailBody.Append("<p>A continuación se muestra el detalle del proceso:<br><br>");
                                    MailBody.Append("<table>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Empresa</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + nombre_empresa + "</td>");
                                    MailBody.Append("</tr>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Trabajador</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + nombre_usuario + "</td>");
                                    MailBody.Append("</tr>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Año</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + anio + "</td>");
                                    MailBody.Append("</tr>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Tipo de Archivo</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + name_archivo + "</td>");
                                    MailBody.Append("</tr>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Archivo</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + nombre + "</td>");
                                    MailBody.Append("</tr>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Fecha</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + Convert.ToDateTime(o_T_Genm_Archivo_Extranet.FEC_REG).ToString("dd/MM/yyyy") + "</td>");
                                    MailBody.Append("</tr>");


                                    MailBody.Append("</table>");
                                    MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");
                                    MailBody.Append("<br><br><img src='" + logo + "' /><p align='left'><font size='3px'>Coordinación Técnica AVSEC<br /> Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></font> </p>");



                                    T_GENM_ARCHIVO_EXTRANET obj_T_GENM_ARCHIVO_EXTRANET = new T_GENM_ARCHIVO_EXTRANET_LN().prd_mail_archivos_avsec_cc(Convert.ToInt32(EnumCoordinacionTecnica.AVSEC), Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.ID_USUARIO));
                                    CCorreo mail = new CCorreo();
                                    mail.EnviarCorreoCopiaDS(mail.CorreoSerializado(obj_T_GENM_ARCHIVO_EXTRANET.T_Genm_Usuario), "Extranet – Archivos AVSEC " + VariablesWeb.oT_Genm_Usuario.LOGIN, MailBody, "", "", "", obj_T_GENM_ARCHIVO_EXTRANET.T_Genm_Persona_Natural, 1);
                                    
                                    //List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_ARCHIVO_EXTRANET_LN().prd_mail_archivos_avsec(Convert.ToInt32(EnumCoordinacionTecnica.AVSEC));
                                    //CCorreo mail = new CCorreo();
                                    //mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "Extranet – Archivos AVSEC " + VariablesWeb.oT_Genm_Usuario.LOGIN , MailBody, "", "", "");
                                    
                                    if(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Archivo_Extranet.XID_TIPO_ARCHIVO_EXTRANET.Trim(), VariablesWeb.AuthKey)) == (int)EnumTipoArchivoDGAC.PruebasExtranet )
                                    {

                                        T_GEND_OFICIO_PS_EXTRANET o_Oficio_Empresa = new T_GEND_OFICIO_PS_EXTRANET();
                                        o_Oficio_Empresa.ID_OFICIO_INSPECCION_PS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Archivo_Extranet.XID_OFICIO_INSPECCION_PS.Trim(), VariablesWeb.AuthKey));
                                        o_Oficio_Empresa.ID_DET_ARCHIVO_EXTRANET = DataUtil.ObjectToIntTryParse(result["Id_Det_Archivo"]);
                                        o_Oficio_Empresa.ID_TIPO_ARCHIVO_ORIGEN = (int)EnumTipoArchivoExtranet.ArchivosRecibidos;
                                        o_Oficio_Empresa.FEC_REG = Variables.FechaHoy;
                                        o_Oficio_Empresa.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                                        result = new T_GENM_ARCHIVO_EXTRANET_LN().prd_inserta_oficio_empresa(o_Oficio_Empresa);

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
            }


            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListarArchivoExtranet(string Id_Empresa = "")
        {
            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            
            string Id_Usuario = "";

            if (!flg_usuario)
            {
                Id_Empresa = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                Id_Usuario = VariablesWeb.oT_Genm_Usuario.XUSUARIO;
            }

            T_GENM_ARCHIVO_EXTRANET o_Genm_Archivo = new T_GENM_ARCHIVO_EXTRANET_LN().prd_listar_archivo_exranet(Id_Empresa, Id_Usuario, flg_usuario);

            return PartialView(o_Genm_Archivo);
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, string anio, string nombre_empresa, string nombre_usuario, string tipo_archivo, string name_archivo, out string message, out string nombre, out string ruta)
        {
            try
            {
                
                
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoExtranet"];

                string carpeta_tipo_archivo = tipo_archivo == "1" ? "ARCHIVOS DGAC" : "MIS ARCHIVOS";

                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta
                                    + @"\" + nombre_empresa
                                    + @"\" + nombre_usuario
                                    + @"\" + anio
                                    + @"\" + carpeta_tipo_archivo
                                    + @"\" + name_archivo;

                
                string carpetaUsuario = VariablesWeb.oT_Genm_Usuario.ID_USUARIO.ToString();
                string extension = Path.GetExtension(Archivo.FileName).ToLower();

                string FileNamex = Regex.Replace(Path.GetFileName(Archivo.FileName), "[^a-zA-Z0-9.\\s]", "");

                string FileName = FileNamex.Substring(0, FileNamex.Length - 4) + extension;

                string sub_ruta = nombre_empresa
                                    + @"\" + nombre_usuario
                                    + @"\" + anio
                                    + @"\" + carpeta_tipo_archivo
                                    + @"\" + name_archivo;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + FileName;

                Archivo.SaveAs(Ruta_Documento);
                /*
                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Archivo.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    nombre = FileName;
                    ruta = sub_ruta;
                    return false;
                }*/
                
                
                message = "El documento se guardo con exito";
                nombre = FileName;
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

        public ActionResult ObtenerArchivoFisico(string Index, string NOMBRE, string RUTA)
        {
            string ContentType = GetMimeType(Path.GetExtension(NOMBRE));

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoExtranet"];

            string nueva_ruta = CShrapEncryption.DecryptString(RUTA.Trim(), VariablesWeb.AuthKey);

            string Ruta_Documento = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + nueva_ruta
                                    + @"\"
                                    + NOMBRE;


            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = NOMBRE, Inline = false };

                Response.AppendHeader("Content-Disposition", cd.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

        [HttpPost]
        public JsonResult EliminarArchivo(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_ARCHIVO_EXTRANET objArchivo = new T_GEND_ARCHIVO_EXTRANET();

                objArchivo.XID_DET_ARCHIVO_EXTRANET = Index;

                objArchivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objArchivo.FEC_ACT = Variables.FechaHoy;
                result = new T_GEND_ARCHIVO_EXTRANET_LN().prd_update_archivo_extranet(objArchivo);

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

        [HttpPost]
        public JsonResult UpdateConfidencialidad()
        {
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            string Link = "https://siidgac.mtc.gob.pe";
            
            try
            {
                T_GENM_ARCHIVO_EXTRANET o_Genm_Archivo_Extranet = new T_GENM_ARCHIVO_EXTRANET();

                o_Genm_Archivo_Extranet.XID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                o_Genm_Archivo_Extranet.XID_USUARIO = VariablesWeb.oT_Genm_Usuario.XUSUARIO;
                o_Genm_Archivo_Extranet.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Genm_Archivo_Extranet.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_ARCHIVO_EXTRANET_LN().prd_update_arch_confiden(o_Genm_Archivo_Extranet);

                if(!Convert.ToBoolean(result["flag"]))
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
                    StringBuilder MailBody = new StringBuilder();

                    MailBody.Append("<h2><font color='#4B83C8' >Alerta de Compromiso de Confidencialidad - DGAC</font></h2>");
                    MailBody.Append("<p>Compromiso de Confidencialidad:<br><br>");
                    MailBody.Append("<table>");

                    MailBody.Append("<tr>");
                    MailBody.Append("<td><b>Empresa</b></td>");
                    MailBody.Append("<td><b>:</b></td>");
                    MailBody.Append("<td>" + VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL + "</td>");
                    MailBody.Append("</tr>");

                    MailBody.Append("<tr>");
                    MailBody.Append("<td><b>Trabajador</b></td>");
                    MailBody.Append("<td><b>:</b></td>");
                    MailBody.Append("<td>" + VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO + "</td>");
                    MailBody.Append("</tr>");

                    MailBody.Append("<tr>");
                    MailBody.Append("<td><b>Fecha</b></td>");
                    MailBody.Append("<td><b>:</b></td>");
                    MailBody.Append("<td>" + Variables.FechaHoy.ToString("dd/MM/yyyy") + "</td>");
                    MailBody.Append("</tr>");


                    MailBody.Append("</table>");
                    MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");
                    MailBody.Append("<br><br><img src='" + logo + "' /><p align='left'><font size='3px'>Coordinación Técnica AVSEC<br /> Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></font> </p>");


                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_ARCHIVO_EXTRANET_LN().prd_mail_archivos_avsec(Convert.ToInt32(EnumCoordinacionTecnica.AVSEC));
                    CCorreo mail = new CCorreo();
                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "Extranet – Archivos AVSEC " + VariablesWeb.oT_Genm_Usuario.LOGIN , MailBody, "", "", "");
                                    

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
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarEmpresa(string Filtro)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {

                l_Autocomplete = new T_GENM_ARCHIVO_EXTRANET_LN().prd_get_archivo_pj(Filtro);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult getEmpresasArchivos(string Index)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                if (!Index.Trim().Equals(string.Empty))
                {
                    int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim().ToString(), VariablesWeb.AuthKey));

                    if (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion || Id_Giro == (int)EnumGiro.Id_AsosiacionAerodeportiva)
                    {
                        int Id_TipoAutorizacion = (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);
                        l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_giro_pj_auto_avsec(Id_TipoAutorizacion);
                    }
                    else
                    {
                        if (Id_Giro == (int)EnumGiro.Id_ProveedorServiciosNavegacionAeronautica)
                        {
                            l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_giro_pj_nav_avsec();
                        }
                        else
                        {
                            if (Id_Giro == (int)EnumGiro.Id_ExplotadorAereo)
                            {
                                l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_giro_pj_aoc_avsec(Id_Giro);
                            }
                            else
                            {
                                l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_giro_pj_avsec(Id_Giro);
                            }
                        }
                    }
                }
                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Persona_Juridica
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
        public JsonResult FileDiscrepanciaGrupoxx(T_GENM_ARCHIVO_EXTRANET o_T_Genm_Archivo_Extranet, List<HttpPostedFileBase> ADJUNTO)
        {
            o_T_Genm_Archivo_Extranet.FEC_ACT = DateTime.Now;
            o_T_Genm_Archivo_Extranet.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            string Link = "https://siidgac.mtc.gob.pe";
            /*
            int size_file = 0;
            var valido = TryUpdateModel<T_GENM_ARCHIVO_EXTRANET>(o_T_Genm_Archivo_Extranet);

            if (DOCUMENTO_ADJUNTO != null)
            {
                size_file = DOCUMENTO_ADJUNTO.ContentLength;
                if (size_file > 5242880) //5MB
                {
                    valido = false;
                    ModelState.AddModelError("ARCHIVO", "El Archivo adjunto no debe superar los 5MB");
                }
                else if (DOCUMENTO_ADJUNTO.ContentType != "application/pdf")
                {
                    valido = false;
                    ModelState.AddModelError("ARCHIVO", "Solo se permite guardar archivos de tipo PDF");
                }
            }
            */

            

            try
            {
                string message = "";
                string nombre = "";
                string ruta = "";

                string tipo_archivo = o_T_Genm_Archivo_Extranet.TIPO_ARCHIVO;

                var name_tp_archivo = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_sel_tip_archivo_ext().Where(p => p.XID_TIPO_ARCHIVO_EXTRANET == o_T_Genm_Archivo_Extranet.XID_TIPO_ARCHIVO_EXTRANET).First().DESCRIPCION;
                string name_archivo = name_tp_archivo.Trim();

                string anio = "";
                anio = o_T_Genm_Archivo_Extranet.DESCRIPCION_ANO;
                string usuario_empresa = "";
                usuario_empresa = o_T_Genm_Archivo_Extranet.XID_USUARIO;



                foreach (var item in usuario_empresa.Split(','))
                {
                    string Id_Empresa = "";
                    string Id_Usuario = "";

                    Id_Usuario = item.Split('^')[0].ToString();
                    Id_Empresa = item.Split('^')[1].ToString();

                    var name_usuario = new T_GENM_USUARIO_LN().prd_get_usuario_pj(Id_Empresa).Where(p => p.XUSUARIO == Id_Usuario).First().FULLNAME_PERSONA_NATURAL;
                    string nombre_usuario = name_usuario.Trim();

                    string correo_usuario = new T_GENM_USUARIO_LN().prd_get_usuario_pj(Id_Empresa).Where(p => p.XUSUARIO == Id_Usuario).First().CORREO;

                    var empresa = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social().Where(p => p.XPERSONAJURIDICA == Id_Empresa).First().RAZON_SOCIAL;

                    string nombre_empresa = empresa.Replace('"', ' ').Replace(',', ' ').Trim();


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in ADJUNTO)
                    {
                        
                        if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, anio, nombre_empresa, nombre_usuario, tipo_archivo, name_archivo, out message, out nombre, out ruta))
                        {

                            o_T_Genm_Archivo_Extranet.XID_PERSONA_JURIDICA = Id_Empresa;
                            o_T_Genm_Archivo_Extranet.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_Archivo_Extranet.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_Archivo_Extranet.XID_USUARIO = Id_Usuario;
                            o_T_Genm_Archivo_Extranet.ID_TIPO_ARCHIVO_ORIGEN = Convert.ToInt32(tipo_archivo);
                            o_T_Genm_Archivo_Extranet.DESCRIPCION = nombre.Split('.')[0];
                            o_T_Genm_Archivo_Extranet.ARCHIVO = nombre;
                            o_T_Genm_Archivo_Extranet.RUTA = ruta;
                            o_T_Genm_Archivo_Extranet.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Archivo_Extranet.XID_GIRO.Trim().ToString(), VariablesWeb.AuthKey));

                            result = new T_GENM_ARCHIVO_EXTRANET_LN().prd_inserta_archivo_extranet(o_T_Genm_Archivo_Extranet);

                            if (!Convert.ToBoolean(result["flag"]))
                            {
                                DeleteArchivoFisico(nombre);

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
                                MailBody.Append("<td>" + nombre_empresa + "</td>");
                                MailBody.Append("</tr>");

                                MailBody.Append("<tr>");
                                MailBody.Append("<td><b>Trabajador</b></td>");
                                MailBody.Append("<td><b>:</b></td>");
                                MailBody.Append("<td>" + nombre_usuario + "</td>");
                                MailBody.Append("</tr>");

                                MailBody.Append("<tr>");
                                MailBody.Append("<td><b>Año</b></td>");
                                MailBody.Append("<td><b>:</b></td>");
                                MailBody.Append("<td>" + anio + "</td>");
                                MailBody.Append("</tr>");

                                MailBody.Append("<tr>");
                                MailBody.Append("<td><b>Tipo de Archivo</b></td>");
                                MailBody.Append("<td><b>:</b></td>");
                                MailBody.Append("<td>" + name_archivo + "</td>");
                                MailBody.Append("</tr>");

                                MailBody.Append("<tr>");
                                MailBody.Append("<td><b>Archivo</b></td>");
                                MailBody.Append("<td><b>:</b></td>");
                                MailBody.Append("<td>" + nombre + "</td>");
                                MailBody.Append("</tr>");

                                MailBody.Append("<tr>");
                                MailBody.Append("<td><b>Fecha</b></td>");
                                MailBody.Append("<td><b>:</b></td>");
                                MailBody.Append("<td>" + Convert.ToDateTime(o_T_Genm_Archivo_Extranet.FEC_REG).ToString("dd/MM/yyyy") + "</td>");
                                MailBody.Append("</tr>");


                                MailBody.Append("</table>");
                                MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");
                                MailBody.Append("<br><br><img src='" + logo + "' /><p align='left'><font size='3px'>Coordinación Técnica AVSEC<br /> Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></font> </p>");



                                T_GENM_ARCHIVO_EXTRANET obj_T_GENM_ARCHIVO_EXTRANET = new T_GENM_ARCHIVO_EXTRANET_LN().prd_mail_archivos_avsec_cc(Convert.ToInt32(EnumCoordinacionTecnica.AVSEC), Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.ID_USUARIO));

                                CCorreo mail = new CCorreo();
                                mail.EnviarCorreoCopiaDS(correo_usuario, "Extranet – Archivos AVSEC", MailBody, "", "", "", obj_T_GENM_ARCHIVO_EXTRANET.T_Genm_Persona_Natural, 0);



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

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult FileDiscrepanciaGrupo(T_GENM_ARCHIVO_EXTRANET o_T_Genm_Archivo_Extranet)
        {
            o_T_Genm_Archivo_Extranet.FEC_ACT = DateTime.Now;
            o_T_Genm_Archivo_Extranet.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            string Link = "https://siidgac.mtc.gob.pe";

            var valido = ValidarCalendarActividad(o_T_Genm_Archivo_Extranet);

            if (valido)
            {
                try
                {
                    string message = "";
                    string nombre = "";
                    string ruta = "";

                    string tipo_archivo = ((int)EnumTipoArchivoExtranet.ArchivosDGAC).ToString();

                    var name_tp_archivo = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_sel_tip_archivo_ext().Where(p => p.XID_TIPO_ARCHIVO_EXTRANET == o_T_Genm_Archivo_Extranet.XID_TIPO_ARCHIVO_EXTRANET).First().DESCRIPCION;
                    string name_archivo = name_tp_archivo.Trim();

                    string anio = new T_MAE_ANO_LN().prd_cb_Ano().Where(p => p.XANO == o_T_Genm_Archivo_Extranet.XID_ANO).First().DESCRIPCION;
                    
                    string usuario_empresa = "";
                    //usuario_empresa = o_T_Genm_Archivo_Extranet.XID_USUARIO;
                    usuario_empresa = String.Join(",", o_T_Genm_Archivo_Extranet.XUSUARIO.ToArray());



                    foreach (var item in usuario_empresa.Split(','))
                    {
                        string Id_Empresa = "";
                        string Id_Usuario = "";

                        Id_Usuario = item.Split('^')[0].ToString();
                        Id_Empresa = item.Split('^')[1].ToString();

                        var name_usuario = new T_GENM_USUARIO_LN().prd_get_usuario_pj(Id_Empresa).Where(p => p.XUSUARIO == Id_Usuario).First().FULLNAME_PERSONA_NATURAL;
                        string nombre_usuario = name_usuario.Trim();

                        string correo_usuario = new T_GENM_USUARIO_LN().prd_get_usuario_pj(Id_Empresa).Where(p => p.XUSUARIO == Id_Usuario).First().CORREO;

                        var empresa = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social().Where(p => p.XPERSONAJURIDICA == Id_Empresa).First().RAZON_SOCIAL;

                        string nombre_empresa = empresa.Replace('"', ' ').Replace(',', ' ').Trim();


                        foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in o_T_Genm_Archivo_Extranet.file_solicitud)
                        {

                            if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, anio, nombre_empresa, nombre_usuario, tipo_archivo, name_archivo, out message, out nombre, out ruta))
                            {

                                o_T_Genm_Archivo_Extranet.XID_PERSONA_JURIDICA = Id_Empresa;
                                o_T_Genm_Archivo_Extranet.FEC_REG = Variables.FechaHoy;
                                o_T_Genm_Archivo_Extranet.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Genm_Archivo_Extranet.XID_USUARIO = Id_Usuario;
                                o_T_Genm_Archivo_Extranet.ID_TIPO_ARCHIVO_ORIGEN = Convert.ToInt32(tipo_archivo);
                                o_T_Genm_Archivo_Extranet.DESCRIPCION = nombre.Split('.')[0];
                                o_T_Genm_Archivo_Extranet.ARCHIVO = nombre;
                                o_T_Genm_Archivo_Extranet.RUTA = ruta;
                                o_T_Genm_Archivo_Extranet.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Archivo_Extranet.XID_GIRO.Trim().ToString(), VariablesWeb.AuthKey));

                                result = new T_GENM_ARCHIVO_EXTRANET_LN().prd_inserta_archivo_extranet(o_T_Genm_Archivo_Extranet);

                                if (!Convert.ToBoolean(result["flag"]))
                                {
                                    DeleteArchivoFisico(nombre);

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
                                    MailBody.Append("<td>" + nombre_empresa + "</td>");
                                    MailBody.Append("</tr>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Trabajador</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + nombre_usuario + "</td>");
                                    MailBody.Append("</tr>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Año</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + anio + "</td>");
                                    MailBody.Append("</tr>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Tipo de Archivo</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + name_archivo + "</td>");
                                    MailBody.Append("</tr>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Archivo</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + nombre + "</td>");
                                    MailBody.Append("</tr>");

                                    MailBody.Append("<tr>");
                                    MailBody.Append("<td><b>Fecha</b></td>");
                                    MailBody.Append("<td><b>:</b></td>");
                                    MailBody.Append("<td>" + Convert.ToDateTime(o_T_Genm_Archivo_Extranet.FEC_REG).ToString("dd/MM/yyyy") + "</td>");
                                    MailBody.Append("</tr>");


                                    MailBody.Append("</table>");
                                    MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");
                                    MailBody.Append("<br><br><img src='" + logo + "' /><p align='left'><font size='3px'>Coordinación Técnica AVSEC<br /> Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></font> </p>");



                                    T_GENM_ARCHIVO_EXTRANET obj_T_GENM_ARCHIVO_EXTRANET = new T_GENM_ARCHIVO_EXTRANET_LN().prd_mail_archivos_avsec_cc(Convert.ToInt32(EnumCoordinacionTecnica.AVSEC), Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.ID_USUARIO));

                                    CCorreo mail = new CCorreo();
                                    mail.EnviarCorreoCopiaDS(correo_usuario, "Extranet – Archivos AVSEC", MailBody, "", "", "", obj_T_GENM_ARCHIVO_EXTRANET.T_Genm_Persona_Natural, 0);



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
            }, JsonRequestBehavior.AllowGet);
        }

        public bool ValidarCalendarActividad(T_GENM_ARCHIVO_EXTRANET o_T_Genm_Archivo_Extranet)
        {
            ModelState.Clear();

            int conta = 0;

            if (o_T_Genm_Archivo_Extranet.XID_GIRO == null || o_T_Genm_Archivo_Extranet.XID_GIRO == "")
            {
                ModelState.AddModelError("XID_GIRO", "Debe seleccionar un giro");
            }
            if (o_T_Genm_Archivo_Extranet.XPERSONA_JURIDICA == null )
            {
                ModelState.AddModelError("XPERSONA_JURIDICA", "Debe seleccionar una empresa como mínimo");
            }
            if (o_T_Genm_Archivo_Extranet.XUSUARIO == null)
            {
                ModelState.AddModelError("XUSUARIO", "Debe seleccionar una contacto como mínimo");
            }
            if (o_T_Genm_Archivo_Extranet.XID_ANO == null || o_T_Genm_Archivo_Extranet.XID_ANO == "")
            {
                ModelState.AddModelError("XID_ANO", "Debe seleccionar un año");
            }
            if (o_T_Genm_Archivo_Extranet.XID_TIPO_ARCHIVO_EXTRANET == null || o_T_Genm_Archivo_Extranet.XID_TIPO_ARCHIVO_EXTRANET == "")
            {
                ModelState.AddModelError("XID_TIPO_ARCHIVO_EXTRANET", "Debe seleccionar un tipo de archivo");
            }
            if (o_T_Genm_Archivo_Extranet.file_solicitud.Count() == 0)
            {

                ModelState.AddModelError("file_solicitud", "Debe adjuntar al menos un documento");
                
            }
            else
            {
                conta = o_T_Genm_Archivo_Extranet.file_solicitud.Count();

                if (conta > 15)
                {
                    ModelState.AddModelError("file_solicitud", "Debe adjuntar un máximo de 15 archivos");
                }
            } 

            return ModelState.IsValid;
            


        }

        public JsonResult DeleteArcgivosMasivo(List<T_GENM_ARCHIVO_EXTRANET> l_archivos)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultNoti = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (l_archivos != null)
                {
                    List<T_GENM_ARCHIVO_EXTRANET> l_genm_archivo = new List<T_GENM_ARCHIVO_EXTRANET>();



                    foreach (T_GENM_ARCHIVO_EXTRANET oArchivo in l_archivos)
                    {
                        T_GENM_ARCHIVO_EXTRANET objArchivo = new T_GENM_ARCHIVO_EXTRANET();

                        objArchivo.ID_ARCHIVO_EXTRANET = Convert.ToInt32(CShrapEncryption.DecryptString(oArchivo.XID_ARCHIVO_EXTRANET, VariablesWeb.AuthKey));                        
                        objArchivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        l_genm_archivo.Add(objArchivo);
                    }

                    var xEleArchivos = new XElement("ROW",
                           from emp in l_genm_archivo
                           select new XElement("T_GENM_ARCHIVO_EXTRANET",
                               new XElement("ID_ARCHIVO_EXTRANET", emp.ID_ARCHIVO_EXTRANET),
                               new XElement("ID_USUARIO_ACT", emp.ID_USUARIO_ACT)
                             ));

                    result = new T_GENM_ARCHIVO_EXTRANET_LN().prd_eliminar_archivo_masiva(xEleArchivos);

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

        [UserSystemAttribute]        
        public JsonResult ListarOficio(string Id_Ano)
        {
            bool rpta = false;
            string message = "";
            List<T_GENM_OFICIO_INSPECCION_PS> l_Oficios = new List<T_GENM_OFICIO_INSPECCION_PS>();

            try
            {
                int Id_Anio = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Ano,VariablesWeb.AuthKey));
                int Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA,VariablesWeb.AuthKey));

                l_Oficios = new T_GENM_OFICIO_INSPECCION_PS_LN().prd_sel_oficio_ps(Id_Persona_Juridica, Id_Anio);
                rpta = true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Oficios = l_Oficios,
                rpta = rpta
            }, JsonRequestBehavior.AllowGet);

        }

        public ActionResult DescargarArchivo(string Index)
        {
            T_GENM_ARCHIVO_EXTRANET o_Archivo = new T_GENM_ARCHIVO_EXTRANET();
            o_Archivo.ID_DET_ARCHIVO_EXTRANET = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_Archivo = new T_GENM_ARCHIVO_EXTRANET_LN().prd_get_archivo(o_Archivo.ID_DET_ARCHIVO_EXTRANET);

            string ContentType = GetMimeType(Path.GetExtension(o_Archivo.ARCHIVO));

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoExtranet"];

            string Ruta_Documento = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + o_Archivo.RUTA
                                    + @"\"
                                    + o_Archivo.ARCHIVO;


            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = o_Archivo.ARCHIVO, Inline = false };

                Response.AppendHeader("Content-Disposition", cd.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

        [UserSystem]
        public ActionResult IndexGerencial()
        {
            
            return View();

        }

        public ActionResult ListarArchivoGerencial(string Id_Empresa = "")
        {
            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;


            string Id_Usuario = "";

            if (!flg_usuario)
            {
                Id_Empresa = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                Id_Usuario = "";
            }

            T_GENM_ARCHIVO_EXTRANET o_Genm_Archivo = new T_GENM_ARCHIVO_EXTRANET_LN().prd_listar_archivo_exranet(Id_Empresa, Id_Usuario, flg_usuario);

            return PartialView(o_Genm_Archivo);
        }


    }
}
