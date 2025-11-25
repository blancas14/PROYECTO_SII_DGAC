using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.ServiceAgents;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class RegistrarIDEController : baseController
    {
        //
        // GET: /RegistrarIDE/

        string logo = "https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC.png";
        string Link = "https://siidgac.mtc.gob.pe";

        [UserSystem]
        public ActionResult BandejaIDE()
        {
            T_GENM_BANDEJA_IDE o_T_GENM_BANDEJA_IDE = new T_GENM_BANDEJA_IDE();
            return View(o_T_GENM_BANDEJA_IDE);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarPersonaIDE(string nombre_completo = "", int page = 0, int pageSize = 10)
        {
            List<T_GENM_BANDEJA_IDE> l_T_GENM_BANDEJA_IDE = new List<T_GENM_BANDEJA_IDE>();

            l_T_GENM_BANDEJA_IDE = new T_GENM_BANDEJA_IDE_LN().prd_pagina_persona_ide(nombre_completo, page, pageSize);

            pageSize = l_T_GENM_BANDEJA_IDE.Count == 0 ? 0 : l_T_GENM_BANDEJA_IDE[0].TotalVirtual;

            return Json(new { l_T_GENM_BANDEJA_IDE = l_T_GENM_BANDEJA_IDE, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult Index(string Index = "")
        {
            int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));

            List<int> l_Tipo_Documento = new List<int>();
            l_Tipo_Documento.Add((int)EnumTipoDocumentoIdentidad.DNI);
            //l_Tipo_Documento.Add((int)EnumTipoDocumentoIdentidad.PASAPORTE);
            l_Tipo_Documento.Add((int)EnumTipoDocumentoIdentidad.CE);

            BERegistrarUsuarioIDE o_BERegistrarUsuarioIDE = new BERegistrarUsuarioIDE();

            o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL = null;
            
            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100).Where(p => l_Tipo_Documento.Any(td => td == p.ID_TIPO_DOCUMENTO)).ToList();
            ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.XPERSONANATURAL = Index;
            }
            else
            {
                o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.XPERSONANATURAL = Index;
                o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL = new T_GENM_BANDEJA_IDE_LN().prd_detalle_persona_ide(o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL);
            }

            return PartialView(o_BERegistrarUsuarioIDE);
        }               

        [UserSystem]
        public ActionResult SavePersonaIDE(T_GENM_PERSONA_NATURAL objPersonaNatural)
        {
            //var valido = TryUpdateModel<T_GENM_USUARIO>(Usuario);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            if (DataUtil.IsValidEmail(objPersonaNatural.CORREO))
            {                
                try
                {
                    BERegistrarUsuarioIDE o_BERegistrarUsuarioIDE = new BERegistrarUsuarioIDE();
                    //persona natural
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objPersonaNatural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objPersonaNatural.NUMERO_DOCUMENTO);
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.NOMBRE = DataUtil.ObjectToStringTryParse(objPersonaNatural.NOMBRE);
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(objPersonaNatural.APELLIDO_PATERNO);
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(objPersonaNatural.APELLIDO_MATERNO);
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.ID_TIPO_GENERO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objPersonaNatural.XTIPOGENERO, VariablesWeb.AuthKey));
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.ID_TIPO_ESTADO_CIVIL = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objPersonaNatural.XTIPOESTADOCIVIL, VariablesWeb.AuthKey));
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.FECHA_NACIMIENTO = objPersonaNatural.FECHA_NACIMIENTO;                        
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.TELEFONO = DataUtil.ObjectToStringTryParse(objPersonaNatural.TELEFONO);
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.CORREO = DataUtil.ObjectToStringTryParse(objPersonaNatural.CORREO);
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.DIRECCION = DataUtil.ObjectToStringTryParse(objPersonaNatural.DIRECCION);
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.ID_PAIS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objPersonaNatural.XPAIS, VariablesWeb.AuthKey));
                    o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.ID_NACIONALIDAD = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objPersonaNatural.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                    
                    o_BERegistrarUsuarioIDE.FEC_REG = DateTime.Now;
                    o_BERegistrarUsuarioIDE.FEC_REG = Variables.FechaHoy;
                    o_BERegistrarUsuarioIDE.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_BANDEJA_IDE_LN().prd_inserta_persona_ide(o_BERegistrarUsuarioIDE);
                        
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
            else{
                lista.Add("*", "El Email no tiene el formato correcto");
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
        public ActionResult Usuario(string Index = "", string Index2 = "")
        {
            //List<int> l_persona_juridica = new List<int>();
            //l_persona_juridica.Add(261);
            //l_persona_juridica.Add(2);
            //l_persona_juridica.Add(1092);
            //l_persona_juridica.Add(204);
            
            int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));
            int tipo_actividad = (int)EnumTipoActividad.Id_Complementaria;
            int Id_inspector = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
            o_Persona.XPERSONANATURAL = Index;
            o_Persona = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(o_Persona);

            BERegistrarUsuarioIDE o_BERegistrarUsuarioIDE = new BERegistrarUsuarioIDE();
            o_BERegistrarUsuarioIDE.XID_BANDEJA_IDE = Index2;
            //o_BERegistrarUsuarioIDE.l_T_GENM_INSPECTOR = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(coordinacion_tecnica);
            o_BERegistrarUsuarioIDE.l_T_GENM_CARGO = new T_GENM_CARGO_LN().prd_select_cargo();
            o_BERegistrarUsuarioIDE.l_T_GENM_LISTA_VERIFICACION = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_get_lista_verifica_ide(tipo_actividad, coordinacion_tecnica);

            o_BERegistrarUsuarioIDE.o_T_GENM_USUARIO = new T_GENM_USUARIO();
            o_BERegistrarUsuarioIDE.o_T_GENM_USUARIO.XID_PERSONA_NATURAL = Index;
            
            o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
            o_BERegistrarUsuarioIDE.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO = o_Persona.NOMBRE + ' ' + o_Persona.APELLIDO_PATERNO + ' ' + o_Persona.APELLIDO_MATERNO;


            //o_BERegistrarUsuarioIDE.o_T_GENM_USUARIO.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_emp_pj_ds(Id_inspector);
            o_BERegistrarUsuarioIDE.o_T_GENM_USUARIO.T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_listar_empresas_ide((int)EnumGiro.Id_ExplotadorAereo, (int)EnumHabilitacion.Id_Rap_121).ToList();

            o_BERegistrarUsuarioIDE.l_T_MAE_ACCESO_LISTA_IDE = new T_MAE_ACCESO_LISTA_IDE_LN().prd_get_acceso_ide();

            o_BERegistrarUsuarioIDE.l_T_MAE_CARGO_IDE = new T_MAE_CARGO_IDE_LN().prd_select_cargo_ide();
            o_BERegistrarUsuarioIDE.ID_CARGO = (int)EnumCargoTrabajador.Id_Cargo_Explotador;

            return PartialView("DatosUsuario", o_BERegistrarUsuarioIDE);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarUsuarioIDE(string Id_Persona_Natural = "", int page = 0, int pageSize = 10)
        {
            List<T_GEND_INSP_EMPRESA_IDE> l_T_GEND_INSP_EMPRESA_IDE = new List<T_GEND_INSP_EMPRESA_IDE>();

            l_T_GEND_INSP_EMPRESA_IDE = new T_GEND_INSP_EMPRESA_IDE_LN().prd_pagina_usuario_ide(Id_Persona_Natural, page, pageSize);

            pageSize = l_T_GEND_INSP_EMPRESA_IDE.Count == 0 ? 0 : l_T_GEND_INSP_EMPRESA_IDE[0].TotalVirtual;

            return Json(new { l_T_GEND_INSP_EMPRESA_IDE = l_T_GEND_INSP_EMPRESA_IDE, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult EditarUsuario(string Index)
        {
            List<T_GEND_INSP_EMPRESA_IDE> l_CargarUsuarioIde = new T_GEND_INSP_EMPRESA_IDE_LN().prd_detalle_usuario_ide(Index);

            return Json(new { rpta = true, l_CargarUsuarioIde = l_CargarUsuarioIde }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveUsuario(string o_Usuario, string o_Empresa, string lis_Acceso, List<HttpPostedFileBase> Documento)
        {
            var settings = new JsonSerializerSettings
            {
                DateFormatString = "dd/MM/yyyy",
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            };

            
            T_GEND_INSP_EMPRESA_IDE objInspEmpresa = JsonConvert.DeserializeObject<T_GEND_INSP_EMPRESA_IDE>(o_Empresa, settings);
            T_GENM_USUARIO objUsuario = JsonConvert.DeserializeObject<T_GENM_USUARIO>(o_Usuario, settings);
            List<T_MAE_ACCESO_LISTA_IDE> l_Acceso = JsonConvert.DeserializeObject<List<T_MAE_ACCESO_LISTA_IDE>>(lis_Acceso, settings);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            List<T_GEND_USUARIO_PERFIL> objPerfil = new List<T_GEND_USUARIO_PERFIL>();

            if (DataUtil.IsValidLogin(objUsuario.LOGIN.Trim()))
            {
                try
                {

                    if (Documento != null)
                    {
                        int cant = 0;
                        int size_file = 0;


                        foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                        {
                            size_file = DOCUMENTO_ADJUNTO.ContentLength;
                            if (size_file > 5242880) //5MB
                            {
                                cant = cant + 1;

                            }
                        }

                        if (cant > 0)
                        {
                            lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    string Id_Programacion = "";
                    int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));
                    int Id_inspector = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    
                    BERegistrarUsuarioIDE o_BERegistrarUsuarioIDE = new BERegistrarUsuarioIDE();
                    
                    
                    
                    o_BERegistrarUsuarioIDE.ID_CARGO = DataUtil.ObjectToIntTryParse((objUsuario.XCARGO));
                    //o_BERegistrarUsuarioIDE.ID_INSPECTOR = DataUtil.ObjectToIntTryParse((objUsuario.ID_INSPECTOR));
                    o_BERegistrarUsuarioIDE.XID_BANDEJA_IDE = objInspEmpresa.XID_BANDEJA_IDE;
                    //usuario
                    o_BERegistrarUsuarioIDE.o_T_GENM_USUARIO = new T_GENM_USUARIO();
                    o_BERegistrarUsuarioIDE.o_T_GENM_USUARIO.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objUsuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    o_BERegistrarUsuarioIDE.o_T_GENM_USUARIO.LOGIN = DataUtil.ObjectToStringTryParse((objUsuario.LOGIN));
                    o_BERegistrarUsuarioIDE.o_T_GENM_USUARIO.PASSWORD = DataUtil.ObjectToStringTryParse((objUsuario.PASSWORD));
                    o_BERegistrarUsuarioIDE.o_T_GENM_USUARIO.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objUsuario.XID_PERSONA_NATURAL, VariablesWeb.AuthKey));
                    o_BERegistrarUsuarioIDE.o_T_GENM_USUARIO.ID_PERFIL = (int)EnumPerfil.Instructor;

                    o_BERegistrarUsuarioIDE.FEC_REG = DateTime.Now;
                    o_BERegistrarUsuarioIDE.FEC_REG = Variables.FechaHoy;
                    o_BERegistrarUsuarioIDE.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    o_BERegistrarUsuarioIDE.FEC_ACT = DateTime.Now;
                    o_BERegistrarUsuarioIDE.FEC_ACT = Variables.FechaHoy;
                    o_BERegistrarUsuarioIDE.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_BERegistrarUsuarioIDE.XID_INS_EMPRESA_IDE = objInspEmpresa.XID_INS_EMPRESA_IDE;
                    //empresaide
                    o_BERegistrarUsuarioIDE.FLG_CLAVE = DataUtil.ObjectToIntTryParse(objUsuario.ClaveTexto);
                    o_BERegistrarUsuarioIDE.FECHA_CADUCIDAD = objUsuario.FECHA_CADUCIDAD;
                    o_BERegistrarUsuarioIDE.ID_CARGO_IDE = objUsuario.ID_CARGO_IDE;

                    List<T_MAE_ACCESO_LISTA_IDE> l_Acceso_Lista = new List<T_MAE_ACCESO_LISTA_IDE>();

                    if (l_Acceso != null)
                    {
                        foreach (T_MAE_ACCESO_LISTA_IDE objAcceso in l_Acceso)
                        {
                            T_MAE_ACCESO_LISTA_IDE o_Acceso = new T_MAE_ACCESO_LISTA_IDE();

                            o_Acceso.ID_PERMISO_LISTA_IDE = objAcceso.ID_PERMISO_LISTA_IDE;
                            o_Acceso.ID_ACCESO_LISTA_IDE = objAcceso.ID_ACCESO_LISTA_IDE;
                            l_Acceso_Lista.Add(o_Acceso);
                        }
                    }

                    var xEleAcceso = new XElement("ROW",
                                from emp in l_Acceso_Lista
                                select new XElement("T_MAE_ACCESO_LISTA_IDE",
                                               new XElement("ID_PERMISO_LISTA_IDE", emp.ID_PERMISO_LISTA_IDE),
                                               new XElement("ID_ACCESO_LISTA_IDE", emp.ID_ACCESO_LISTA_IDE)
                                           ));

                    if (DataUtil.NullString(objInspEmpresa.XID_INS_EMPRESA_IDE).Trim().Equals(string.Empty))
                    {
                        result = new T_GENM_BANDEJA_IDE_LN().prd_inserta_usuario_ide(o_BERegistrarUsuarioIDE, xEleAcceso);
                        Id_Programacion = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(result["Id_Insp_Eval"]), VariablesWeb.AuthKey);                       
                    }
                    else
                    {                        
                        result = new T_GENM_BANDEJA_IDE_LN().prd_update_usuario_ide(o_BERegistrarUsuarioIDE, xEleAcceso);
                        Id_Programacion = DataUtil.ObjectToStringTryParse(o_BERegistrarUsuarioIDE.XID_INS_EMPRESA_IDE);
                    }

                    if (Convert.ToBoolean(result["flag"]))
                    {
                        string message = "";
                        string nombre_archivo = "";
                        string ruta = "";

                        if (Documento != null)
                        {
                            foreach (HttpPostedFileBase Archivo in Documento)
                            {

                                message = "";
                                nombre_archivo = "";
                                ruta = "";


                                if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                                {
                                    T_GEND_ARCHIVO_USER_IDE o_T_Gend_Archivo = new T_GEND_ARCHIVO_USER_IDE();

                                    o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                    o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_T_Gend_Archivo.FLG_ESTADO = true;
                                    o_T_Gend_Archivo.ARCHIVO = message;
                                    o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                    o_T_Gend_Archivo.XID_INS_EMPRESA_IDE = Id_Programacion;


                                    resultArchivo = new T_GEND_ARCHIVO_USER_IDE_LN().prd_inserta_file_user_ide(o_T_Gend_Archivo);

                                    if (!Convert.ToBoolean(resultArchivo["flag"]))
                                    {
                                        DeleteArchivoFisico(ruta);

                                        lista.Add("*", resultArchivo["message"].ToString());
                                        return Json(new
                                        {
                                            rpta = false,
                                            errores = lista
                                        }, JsonRequestBehavior.AllowGet);
                                    }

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
                        
                        List<T_GEND_INSP_EMPRESA_IDE> l_CargarUsuarioIde = new T_GEND_INSP_EMPRESA_IDE_LN().prd_detalle_usuario_ide(Id_Programacion);

                        StringBuilder MailBody = new StringBuilder();
                        MailBody.Append("<h2><font color='#4B83C8' >Alerta de Creación de Usuario a la Extranet del SII-DGAC</font></h2>");
                        MailBody.Append("<p>Buen dia Estimad@: <b>" + l_CargarUsuarioIde[0].NOMBRE_INSTRUCTOR + "</b>, se le creo su usuario y contraseña para ingresar al sistema SII-DGAC:<br><br>");
                        MailBody.Append("<table>");
                        MailBody.Append("<tr>");

                        MailBody.Append("<td><b>Usuario</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + l_CargarUsuarioIde[0].LOGIN + "</td>");
                        MailBody.Append("</tr>");

                        MailBody.Append("<td><b>Contraseña</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + l_CargarUsuarioIde[0].CONTRASENA + "</td>");
                        MailBody.Append("</tr>");

                        MailBody.Append("</table>");

                        MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");
                        MailBody.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font>");

                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_dsa(Id_inspector, coordinacion_tecnica);

                        CCorreo mail = new CCorreo();

                        mail.EnviarCorreoCopia(l_CargarUsuarioIde[0].CORREO_INSTRUCTOR, "Creacion de Usuarios Extranet - SII-DGAC", MailBody, "", "", "", l_T_Genm_Usuario);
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
            else
            {
                lista.Add("*", "Considerar las recomendaciones. Adicional a ello, el Login debe contener números y letras");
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
        [AjaxOnly]
        public ActionResult Servicios(string NUMERO_DOCUMENTO, string TIPO_DOCUMENTO)
        {
            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_detalle_persona_natural(NUMERO_DOCUMENTO);

            bool valido = true;
            string error = "";
            string errores = "";

            int tipo_documento = Convert.ToInt32(CShrapEncryption.DecryptString(TIPO_DOCUMENTO, VariablesWeb.AuthKey));

            try
            {

                //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                Dictionary<string, object> result = new Dictionary<string, object>();

                T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.RENIEC;
                obj_Consulta.STR_DATO = NUMERO_DOCUMENTO;

                switch (tipo_documento)
                {
                    case (int)EnumTipoDocumentoIdentidad.DNI:
                        var response = new mResponse();
                        o_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out response);
                        error = response.Mensaje;
                        break;
                    case (int)EnumTipoDocumentoIdentidad.CE:
                        o_GENM_PERSONA_NATURAL = wwss_detalle_persona_CE(NUMERO_DOCUMENTO, out error);
                        break;
                    case (int)EnumTipoDocumentoIdentidad.PASAPORTE:
                        error = "El servicio no esta disponible para el Tipo Documento: Pasaporte. Ingrese los datos manualmente";
                        break;
                }

                //o_GENM_PERSONA_NATURAL = wwss_detalle_persona_natural(NUMERO_DOCUMENTO, out error);

                if (o_GENM_PERSONA_NATURAL == null)
                {
                    valido = !valido;
                    errores = error;
                }
                else
                {
                    /*SU ESTADO CIVIL */

                    List<T_MAE_TIPO_ESTADO_CIVIL> L_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

                    if (DataUtil.NullString(o_GENM_PERSONA_NATURAL.ESTADO_CIVIL).Trim().Equals(string.Empty))
                    {
                        o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL = "";
                    }
                    else
                    {
                        if (L_MAE_TIPO_ESTADO_CIVIL.Where(p => p.DESCRIPCION.Trim().ToUpper() == o_GENM_PERSONA_NATURAL.ESTADO_CIVIL.Trim().ToUpper()).Count() > 0)
                        {
                            o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL = L_MAE_TIPO_ESTADO_CIVIL.Where(p => p.DESCRIPCION.Trim().ToUpper() == o_GENM_PERSONA_NATURAL.ESTADO_CIVIL.Trim().ToUpper()).First().XTIPOESTADOCIVIL;
                        }
                        else
                        {
                            o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL = "";
                        }
                            
                    }

                    

                }

                //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                obj_Consulta.STR_ERROR = errores;
                obj_Consulta.FEC_REG = Variables.FechaHoy;
                obj_Consulta.FLG_EXITO = valido;

                result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_ALL(obj_Consulta);

                if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                {
                    valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                    errores = errores + ". " + result["message"].ToString();
                }

            }
            catch (Exception ex)
            {
                return Json(new
                {
                    rpta = !valido,
                    errores = ex.Message.ToString(),
                    url = Url.Action("Index")
                });
            }

            return Json(new
            {
                rpta = valido,
                errores = errores,
                data = o_GENM_PERSONA_NATURAL
            }, JsonRequestBehavior.AllowGet);
        }



        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural(string NUMERO_DOCUMENTO, out string error)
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

                if (response != null)
                {
                    if (response.ListaConsulta.coResultado == "0000")
                    {
                        var datosPersona = response.ListaConsulta.datosPersona;

                        o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                        o_Persona_Natural.NOMBRE = datosPersona.prenombres;
                        o_Persona_Natural.APELLIDO_PATERNO = datosPersona.apPrimer;
                        o_Persona_Natural.APELLIDO_MATERNO = datosPersona.apSegundo;
                        o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                        o_Persona_Natural.UBIGEO = datosPersona.ubigeo;
                        o_Persona_Natural.DIRECCION = datosPersona.direccion;
                        o_Persona_Natural.ESTADO_CIVIL = datosPersona.estadoCivil;
                        o_Persona_Natural.RESTRICCION = datosPersona.restriccion;
                        o_Persona_Natural.FOTO = "data:image/png;base64," + Convert.ToBase64String(datosPersona.foto).ToString();
                    }
                    else
                    {
                        error = "Error al consultar el DNI. " + response.ListaConsulta.deResultado;
                    }
                }
                else
                {
                    error = "No existen datos asociados a su consulta ó el servicio con RENIEC no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }

            }
            catch (Exception ex)
            {
                error = "El servicio con RENIEC no esta operativo." + ex.Message.ToString();
            }

            return o_Persona_Natural;
        }

        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_CE(string NUMERO_DOCUMENTO, out string error)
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
                }
                else
                {
                    error = "Carnet Ext. consultado no válido";
                }
            }
            catch
            {
                error = "El servicio de consulta no esta operativo, por favor continue rellenando lo campos maunalmente";
            }

            return o_Persona_Natural;
        }

        [UserSystem]
        public ActionResult SaveBajaUsuario(string Index, bool In_Tipo = false)
        {           
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            
            try
            {
                BERegistrarUsuarioIDE o_BERegistrarUsuarioIDE = new BERegistrarUsuarioIDE();
                
                o_BERegistrarUsuarioIDE.FEC_ACT = DateTime.Now;
                o_BERegistrarUsuarioIDE.FEC_ACT = Variables.FechaHoy;
                o_BERegistrarUsuarioIDE.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_BERegistrarUsuarioIDE.XID_INS_EMPRESA_IDE = Index;
                o_BERegistrarUsuarioIDE.FLG_ESTADO = In_Tipo;

                result = new T_GENM_BANDEJA_IDE_LN().prd_baja_usuario_ide(o_BERegistrarUsuarioIDE);
                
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
        [HttpPost]
        public JsonResult GetPersonaJuridica(int Id_Inspector)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

            try
            {
                l_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_get_emp_pj_ds(Id_Inspector);

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                data = l_Persona_Juridica
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult GetInspector(int Id_Persona_Juridica)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            
            int Id_inspector = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            List<T_GENM_INSPECTOR> l_Inspector = new List<T_GENM_INSPECTOR>();

            try
            {
                l_Inspector = new T_GENM_INSPECTOR_LN().prd_prog_insp_pj_ds(Id_Persona_Juridica);
                l_Inspector = l_Inspector.Where(p => p.ID_INSPECTOR == Id_inspector).ToList();
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                data = l_Inspector
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult GetGiro(int Id_Inspector, string Id_Persona_Juridica)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_GIRO> l_Giro = new List<T_GENM_GIRO>();

            try
            {
                l_Giro = new T_GENM_GIRO_LN().prd_get_emp_giro_ds(Id_Inspector, Id_Persona_Juridica);

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                data = l_Giro
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult GetHabilitacion(int Id_Inspector, string Id_Persona_Juridica, int Id_Giro)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_HABILITACION> l_Habilitacion = new List<T_GENM_HABILITACION>();

            try
            {
                l_Habilitacion = new T_GENM_HABILITACION_LN().prd_get_emp_habi_ds(Id_Inspector, Id_Persona_Juridica, Id_Giro);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                data = l_Habilitacion
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult GetTipoInspeccionIDE(int In_Lista_Verificacion, int In_Tipo_Actividad = 0)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            In_Tipo_Actividad = (int)EnumTipoActividad.Id_Complementaria;

            List<T_MAE_TIPO_INSPECCION> l_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
            

            try
            {
                l_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION_LN().prd_get_tipo_insp_ide(In_Lista_Verificacion, In_Tipo_Actividad);

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                data = l_Tipo_Inspeccion
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult GetGiroIDE(int In_Lista_Verificacion, int In_Tipo_Inspeccion, int In_Tipo_Actividad = 0)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            In_Tipo_Actividad = (int)EnumTipoActividad.Id_Complementaria;

            List<T_GENM_GIRO> l_Giro = new List<T_GENM_GIRO>();

            try
            {
                l_Giro = new T_GENM_GIRO_LN().prd_get_giro_ide(In_Lista_Verificacion, In_Tipo_Actividad, In_Tipo_Inspeccion);

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                data = l_Giro
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult GetHabilitacionIDE(int In_Lista_Verificacion, int In_Tipo_Inspeccion, int In_Giro, int In_Tipo_Actividad = 0)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            In_Tipo_Actividad = (int)EnumTipoActividad.Id_Complementaria;

            List<T_GENM_HABILITACION> l_Habilitacion = new List<T_GENM_HABILITACION>();

            try
            {
                l_Habilitacion = new T_GENM_HABILITACION_LN().prd_get_habilita_ide(In_Lista_Verificacion, In_Tipo_Actividad, In_Tipo_Inspeccion, In_Giro);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                data = l_Habilitacion
            }, JsonRequestBehavior.AllowGet);

        }
        
        [UserSystem]
        public ActionResult ProgramarIDE(string Index = "")
        {
            int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));
            int tipo_actividad = (int)EnumTipoActividad.Id_Complementaria;
            T_GENM_PROGRAMACION_IDE o_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE();
                       
            o_PROGRAMACION_IDE.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_PROGRAMACION_IDE.l_T_GENM_LISTA_VERIFICACION = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_get_lista_verifica_ide(tipo_actividad, coordinacion_tecnica);
            o_PROGRAMACION_IDE.l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_razon_social_ide(Index);
            o_PROGRAMACION_IDE.l_T_MAE_MES = new T_MAE_MES_LN().prd_select_mes();

            return PartialView("ProgramarIDE", o_PROGRAMACION_IDE);
        }

        [UserSystem]
        public ActionResult SaveProgramacionIDE(T_GENM_PROGRAMACION_IDE objProgramacion, T_GENM_EVALUADOR_LICENCIA objTripulante)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {

                int coordinacion_tecnica = (int)EnumCoordinacionTecnica.Operaciones;
                int tipo_actividad = (int)EnumTipoActividad.Id_Complementaria;

                T_GENM_PROGRAMACION_IDE o_T_GENM_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE();


                objProgramacion.FEC_REG = DateTime.Now;
                objProgramacion.FEC_REG = Variables.FechaHoy;
                objProgramacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objProgramacion.FEC_ACT = DateTime.Now;
                objProgramacion.FEC_ACT = Variables.FechaHoy;
                objProgramacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objProgramacion.ID_COORDINACION_TECNICA = coordinacion_tecnica;
                objProgramacion.ID_TIPO_ACTIVIDAD_DS = tipo_actividad;
                objProgramacion.ID_MES = Convert.ToDateTime(objProgramacion.FECHA_PROGRAMACION).Month;

                objProgramacion.o_T_GENM_EVALUADOR_LICENCIA = new T_GENM_EVALUADOR_LICENCIA();
                
                if (DataUtil.NullString(objTripulante.XID_EVALUADOR_LICENCIA).Trim().Equals(string.Empty))
                {
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_EVALUADOR_LICENCIA = 0;
                }
                else
                {
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_EVALUADOR_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_EVALUADOR_LICENCIA, VariablesWeb.AuthKey));
                }

                if (objProgramacion.ID_TIPO_CHEQUEO == (int)EnumTipoChequeo.Inicial)
                {
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_PERSONAL_AERONAUTICO = 0;
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_LICENCIA = 0;
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_NACIONALIDAD = 0;
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_FUNCION = 0;
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_LICENCIA = 0;
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.NOMBRES_EVAL = DataUtil.ObjectToStringTryParse(objTripulante.NOMBRES_EVAL);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_PATERNO_EVAL = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_PATERNO_EVAL);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_MATERNO_EVAL = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_MATERNO_EVAL);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_NACIONALIDAD = "";
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_FUNCION = "";
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_LICENCIA = "";
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.NRO_LICENCIA = "";
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.XFECHA_APTO_MEDICO = "";
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.FLG_VENCIDO_TRIPULANTE = "";
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objTripulante.NUMERO_DOCUMENTO);

                }
                else
                {
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_LICENCIA, VariablesWeb.AuthKey));
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_NACIONALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_FUNCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_FUNCION, VariablesWeb.AuthKey));
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.NOMBRES_EVAL = DataUtil.ObjectToStringTryParse(objTripulante.NOMBRES_EVAL);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_PATERNO_EVAL = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_PATERNO_EVAL);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_MATERNO_EVAL = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_MATERNO_EVAL);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_NACIONALIDAD = DataUtil.ObjectToStringTryParse(objTripulante.DESC_NACIONALIDAD);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_FUNCION = DataUtil.ObjectToStringTryParse(objTripulante.DESC_TIPO_FUNCION);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(objTripulante.DESC_TIPO_LICENCIA);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(objTripulante.NRO_LICENCIA);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.XFECHA_APTO_MEDICO = DataUtil.ObjectToStringTryParse(objTripulante.XFECHA_APTO_MEDICO);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.FLG_VENCIDO_TRIPULANTE = DataUtil.ObjectToStringTryParse(objTripulante.FLG_VENCIDO_TRIPULANTE);
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.ID_TIPO_DOCUMENTO = 0;
                    objProgramacion.o_T_GENM_EVALUADOR_LICENCIA.NUMERO_DOCUMENTO = "";

                }
                                
                if (DataUtil.NullString(objProgramacion.XID_PROGRAMACION_IDE).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_PROGRAMACION_IDE_LN().prd_inserta_programa_ide(objProgramacion);

                }
                else
                {
                    result = new T_GENM_PROGRAMACION_IDE_LN().prd_actualiza_programa_ide(objProgramacion);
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
                //else
                //{
                //    string Id_Programacion = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(result["Id_Programacion"]), VariablesWeb.AuthKey);

                //    T_GENM_PROGRAMACION_IDE o_Programacion = new T_GENM_PROGRAMACION_IDE();
                //    o_Programacion = new T_GENM_PROGRAMACION_IDE_LN().prd_detalle_programa_ide(Id_Programacion);

                //    StringBuilder MailBody = new StringBuilder();
                //    MailBody.Append("<h2><font color='#4B83C8' >Alerta de Programación de Evaluaciones IDE- DGAC</font></h2>");
                //    MailBody.Append("<p>Buen dia Estimad@: <b>" + o_Programacion.NOMBRE_INSPECTOR + "</b>, a continuación se detalla la programación:<br><br>");
                //    MailBody.Append("<table>");
                //    MailBody.Append("<tr>");

                //    MailBody.Append("<td><b>Empresa</b></td>");
                //    MailBody.Append("<td><b>:</b></td>");
                //    MailBody.Append("<td>" + o_Programacion.DESC_RAZON_SOCIAL + "</td>");
                //    MailBody.Append("</tr>");

                //    MailBody.Append("<td><b>Instructor</b></td>");
                //    MailBody.Append("<td><b>:</b></td>");
                //    MailBody.Append("<td>" + VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO + "</td>");
                //    MailBody.Append("</tr>");

                //    MailBody.Append("<tr>");
                //    MailBody.Append("<td><b>Mes</b></td>");
                //    MailBody.Append("<td><b>:</b></td>");
                //    MailBody.Append("<td>" + o_Programacion.DESC_MES + "</td>");
                //    MailBody.Append("</tr>");

                //    MailBody.Append("<tr>");
                //    MailBody.Append("<td><b>Tipo de Inspeccion</b></td>");
                //    MailBody.Append("<td><b>:</b></td>");
                //    MailBody.Append("<td>" + o_Programacion.DESC_TIPO_INSPECCION + "</td>");
                //    MailBody.Append("</tr>");

                //    MailBody.Append("</table>");

                //    MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");                    
                //    MailBody.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font>");

                //    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_ide(o_Programacion.ID_INSPECTOR);

                //    CCorreo mail = new CCorreo();
                //    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "PROGRAMACION EVALUACIÓN IDE", MailBody, "", "", "");
                //}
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
        [HttpPost]
        public JsonResult ListarProgramacionIDE(int Id_Persona_Natural = 0, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PROGRAMACION_IDE> l_T_GENM_PROGRAMACION_IDE = new List<T_GENM_PROGRAMACION_IDE>();

            l_T_GENM_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE_LN().prd_pagina_programa_ide(Id_Persona_Natural, page, pageSize);

            pageSize = l_T_GENM_PROGRAMACION_IDE.Count == 0 ? 0 : l_T_GENM_PROGRAMACION_IDE[0].TotalVirtual;

            return Json(new { l_T_GENM_PROGRAMACION_IDE = l_T_GENM_PROGRAMACION_IDE, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult EditarPrograma(string Index)
        {
            T_GENM_PROGRAMACION_IDE l_CargarProgramacionIde = new T_GENM_PROGRAMACION_IDE_LN().prd_detalle_programa_ide(Index);

            return Json(new { rpta = true, l_CargarProgramacionIde = l_CargarProgramacionIde }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult SaveEstadoProgramacion(string Index, bool In_Tipo = false)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_PROGRAMACION_IDE o_T_GENM_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE();

                o_T_GENM_PROGRAMACION_IDE.FEC_ACT = DateTime.Now;
                o_T_GENM_PROGRAMACION_IDE.FEC_ACT = Variables.FechaHoy;
                o_T_GENM_PROGRAMACION_IDE.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_PROGRAMACION_IDE.ID_PROGRAMACION_IDE = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                o_T_GENM_PROGRAMACION_IDE.FLG_ESTADO = In_Tipo;

                result = new T_GENM_PROGRAMACION_IDE_LN().prd_estado_programa_ide(o_T_GENM_PROGRAMACION_IDE);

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

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaUserIde"];

                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;

                string namefiles = Archivo.FileName.Split('^')[0];
                string extension = Path.GetExtension(namefiles).ToLower();

                string FileName = Path.GetFileName(namefiles);
                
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
                nombre_archivo = FileName;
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

        [UserSystem]
        public ActionResult DownloadPDF(int Id_Archivo)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaUserIde"];

            
            try
            {

                T_GEND_ARCHIVO_USER_IDE o_Archivo = new T_GEND_ARCHIVO_USER_IDE();
                o_Archivo = new T_GEND_ARCHIVO_USER_IDE_LN().prd_get_file_ide(Id_Archivo);

                string rutaInicial = @"\\" + server
                                + @"\" + carpeta
                                + @"\" + o_Archivo.ARCHIVO;

                return File(rutaInicial, "application/pdf", o_Archivo.DESCRIPCION);

            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarFila(int Id_Archivo)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GEND_ARCHIVO_USER_IDE o_Archivo = new T_GEND_ARCHIVO_USER_IDE();
                o_Archivo.ID_ARCHIVO_USER_IDE = Id_Archivo;
                o_Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Archivo.FEC_ACT = Variables.FechaHoy;

                result = new T_GEND_ARCHIVO_USER_IDE_LN().prd_delete_file_user_ide(o_Archivo);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }


                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);


            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        public ActionResult ReporteUserIDE()
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte_Usuarios_IDE";


            try
            {
                List<T_GENM_BANDEJA_IDE> l_Usuario = new List<T_GENM_BANDEJA_IDE>();
                l_Usuario = new T_GENM_BANDEJA_IDE_LN().prd_rpt_user_ide();

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("USUARIOS");
//                string color = "";
                var fila = 2;

                HojaData.Cell("A" + fila).SetValue("LISTADO TOTAL DE USUARIOS IDE")
                                  .Style
                                  .Font.SetBold(true);

                //HojaData.Range("A" + fila + ":Z" + fila).Merge();

                //
                ++fila;
                ++fila;

                
                HojaData.Cell("A" + fila).SetValue("NOMBRES ADMINISTRADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("B" + fila).SetValue("TIPO DOCUMENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("C" + fila).SetValue("NRO CORRELATIVO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);                
                HojaData.Cell("D" + fila).SetValue("LOGIN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("E" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("F" + fila).SetValue("TIPO IDE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);                
                HojaData.Cell("G" + fila).SetValue("FECHA CADUCIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("H" + fila).SetValue("ESTADO USUARIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in l_Usuario)
                {
                    ++fila;

                    //color = "";


                    HojaData.Cell("A" + fila).SetValue(item.FULLNAME_PERSONA_NATURAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("B" + fila).SetValue(item.TIPO_DOCUMENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("C" + fila).SetValue(item.NRO_CORRELATIVO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);                    
                    HojaData.Cell("D" + fila).SetValue(item.LOGIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("E" + fila).SetValue(item.EMPRESA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("F" + fila).SetValue(item.TIPO_IDE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("G" + fila).SetValue(item.FECHA_VENCIMIENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("H" + fila).SetValue(item.ESTADO_USUARIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);


                }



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


    }
}
