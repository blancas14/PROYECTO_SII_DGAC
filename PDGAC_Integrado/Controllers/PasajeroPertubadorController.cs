using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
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
    public class PasajeroPertubadorController : baseController
    {
        //
        // GET: /PasajeroPertubador/

        [UserSystemAttribute]
        public ActionResult Main()
        {
            List<T_MAE_TIPIFICACION> l_Tipificacion = new List<T_MAE_TIPIFICACION>();

            l_Tipificacion = new T_MAE_TIPIFICACION_LN().prd_select_tipificacion();


            return View(l_Tipificacion);
        }

        [UserSystemAttribute]
        public ActionResult Index(string Index = "")
        {
            T_GENM_VUELO_PERTUBADOR o_Vuelo = new T_GENM_VUELO_PERTUBADOR();

            o_Vuelo = new T_GENM_VUELO_PERTUBADOR_LN().prd_get_vuelo_pertubador(Index);

            o_Vuelo.FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            o_Vuelo.XID_TIPIFICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse((int)EnumTipifiacion.Orden), VariablesWeb.AuthKey);

            o_Vuelo.OTRO_CAMPO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse((int)EnumOtroCampo.Otro), VariablesWeb.AuthKey);
            return View(o_Vuelo);
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult GetDatosPersona(string XID_TIPO_DOCUMENTO, string NUMERO_DOCUMENTO)
        {
            bool valido = true;
            string error = "";
            bool flg_conexion = true;
            int t_document = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));

            T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();

            try
            {
                o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_lista_persona_dni(t_document, NUMERO_DOCUMENTO);

                if (o_T_GENM_PERSONA_NATURAL == null)
                {
                    switch (t_document)
                    {
                        case (int)EnumTipoDocumentoIdentidad.DNI:
                            var response = new mResponse();
                            o_T_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out response);
                            error = response.Mensaje;
                            break;
                        case (int)EnumTipoDocumentoIdentidad.CE:
                            o_T_GENM_PERSONA_NATURAL = wwss_detalle_persona_CE(NUMERO_DOCUMENTO, out error, out flg_conexion);
                            break;
                        case (int)EnumTipoDocumentoIdentidad.PASAPORTE:
                            error = "El servicio no esta disponible para el Tipo Documento: Pasaporte. Ingrese los datos manualmente";
                            flg_conexion = false;
                            break;
                    }

                    if (o_T_GENM_PERSONA_NATURAL == null)
                    {
                        return Json(new
                        {
                            rpta = !valido,
                            errores = error,
                            flg_conexion = flg_conexion
                        }, JsonRequestBehavior.AllowGet);
                    }

                }



            }
            catch (Exception)
            {
                o_T_GENM_PERSONA_NATURAL = null;
            }
            return Json(new
            {
                rpta = valido,
                dato = o_T_GENM_PERSONA_NATURAL,
                flg_conexion = flg_conexion
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveVuelo(string oVuelo, string lPasajero, string lTipificacion, string lAccion, List<HttpPostedFileBase> Documento_Declaracion, List<HttpPostedFileBase> Documento_Evento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();
            
            bool FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
                
            try
            {
                T_GENM_VUELO_PERTUBADOR objVuelo = JsonConvert.DeserializeObject<T_GENM_VUELO_PERTUBADOR>(oVuelo);
                List<T_GENM_PASAJERO_PERTUBADOR> list_Pasajero = JsonConvert.DeserializeObject<List<T_GENM_PASAJERO_PERTUBADOR>>(lPasajero);
                List<T_GEND_TIPIFICACION_VUELO> list_Tipificacion = JsonConvert.DeserializeObject<List<T_GEND_TIPIFICACION_VUELO>>(lTipificacion);
                List<T_GEND_ACCION_VUELO> list_Accion = JsonConvert.DeserializeObject<List<T_GEND_ACCION_VUELO>>(lAccion);
            
                
                T_GENM_VUELO_PERTUBADOR o_Vuelo = new T_GENM_VUELO_PERTUBADOR();
                //Datos del Suceso
                o_Vuelo.ID_PERSONA_JURIDICA = objVuelo.XID_PERSONA_JURIDICA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objVuelo.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                o_Vuelo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(objVuelo.RAZON_SOCIAL).ToUpper();
                o_Vuelo.FECHA_INCIDENTE = objVuelo.FECHA_INCIDENTE;
                o_Vuelo.NRO_VUELO = DataUtil.ObjectToStringTryParse(objVuelo.NRO_VUELO).ToUpper();
                o_Vuelo.ID_CIUDAD_ORIGEN = DataUtil.ObjectToIntTryParse(objVuelo.ID_CIUDAD_ORIGEN);
                o_Vuelo.ID_CIUDAD_DESTINO = DataUtil.ObjectToIntTryParse(objVuelo.ID_CIUDAD_DESTINO);
                o_Vuelo.OBS_INCIDENTE = DataUtil.ObjectToStringTryParse(objVuelo.OBS_INCIDENTE);
                o_Vuelo.OBS_TRIPULACION = DataUtil.ObjectToStringTryParse(objVuelo.OBS_TRIPULACION);
                o_Vuelo.FEC_REG = Variables.FechaHoy;
                o_Vuelo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Vuelo.FEC_ACT = Variables.FechaHoy;
                o_Vuelo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Vuelo.FLG_ESTADO = true;
                o_Vuelo.ANIO_GEN = DataUtil.ObjectToStringTryParse(objVuelo.ANIO_GEN);
                o_Vuelo.NUMERO_GEN = DataUtil.ObjectToStringTryParse(objVuelo.NUMERO_GEN);
                                
                //Datos del Pasajero
                List<T_GENM_PASAJERO_PERTUBADOR> l_Pasajero = new List<T_GENM_PASAJERO_PERTUBADOR>();
                if (list_Pasajero != null)
                {
                    foreach (T_GENM_PASAJERO_PERTUBADOR objPasajero in list_Pasajero)
                    {
                        T_GENM_PASAJERO_PERTUBADOR o_Pasajero = new T_GENM_PASAJERO_PERTUBADOR();

                        if (DataUtil.NullString(objPasajero.XID_PASAJERO_PERTUBADOR).Trim().Equals(string.Empty))
                        {
                            o_Pasajero.ID_PASAJERO_PERTUBADOR = 0;
                        }
                        else
                        {
                            o_Pasajero.ID_PASAJERO_PERTUBADOR = Convert.ToInt32(CShrapEncryption.DecryptString(objPasajero.XID_PASAJERO_PERTUBADOR, VariablesWeb.AuthKey));
                        }

                        o_Pasajero.ID_TIPO_DOCUMENTO = objPasajero.XID_TIPO_DOCUMENTO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objPasajero.XID_TIPO_DOCUMENTO.Trim(), VariablesWeb.AuthKey));
                        o_Pasajero.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objPasajero.NUMERO_DOCUMENTO).ToUpper();
                        o_Pasajero.NOMBRES = DataUtil.ObjectToStringTryParse(objPasajero.NOMBRES).ToUpper();
                        o_Pasajero.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(objPasajero.APELLIDO_PATERNO).ToUpper();
                        o_Pasajero.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(objPasajero.APELLIDO_MATERNO).ToUpper();
                        o_Pasajero.ID_NACIONALIDAD = DataUtil.ObjectToIntTryParse(objPasajero.ID_NACIONALIDAD);
                        o_Pasajero.ID_TIPO_GENERO = DataUtil.ObjectToIntTryParse(objPasajero.ID_TIPO_GENERO);
                        o_Pasajero.XFECHA_NACIMIENTO = objPasajero.XFECHA_NACIMIENTO;
                        l_Pasajero.Add(o_Pasajero);
                    }
                }

                var xElePasajero = new XElement("ROW",
                            from emp in l_Pasajero
                            select new XElement("T_GENM_PASAJERO_PERTUBADOR",
                                           new XElement("ID_PASAJERO_PERTUBADOR", emp.ID_PASAJERO_PERTUBADOR),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("NOMBRES", emp.NOMBRES),
                                           new XElement("APELLIDO_PATERNO", emp.APELLIDO_PATERNO),
                                           new XElement("APELLIDO_MATERNO", emp.APELLIDO_MATERNO),
                                           new XElement("ID_NACIONALIDAD", emp.ID_NACIONALIDAD),
                                           new XElement("ID_TIPO_GENERO", emp.ID_TIPO_GENERO),
                                           new XElement("FECHA_NACIMIENTO", emp.XFECHA_NACIMIENTO)
                                       ));

                //Tipificaciones
                List<T_GEND_TIPIFICACION_VUELO> l_Tipificacion = new List<T_GEND_TIPIFICACION_VUELO>();
                if (list_Tipificacion != null)
                {
                    foreach (T_GEND_TIPIFICACION_VUELO objTipificacion in list_Tipificacion)
                    {
                        T_GEND_TIPIFICACION_VUELO o_Tipificacion = new T_GEND_TIPIFICACION_VUELO();

                        if (DataUtil.NullString(objTipificacion.XID_TIPIFICACION_VUELO).Trim().Equals(string.Empty))
                        {
                            o_Tipificacion.ID_TIPIFICACION_VUELO = 0;
                        }
                        else
                        {
                            o_Tipificacion.ID_TIPIFICACION_VUELO = Convert.ToInt32(CShrapEncryption.DecryptString(objTipificacion.XID_TIPIFICACION_VUELO, VariablesWeb.AuthKey));
                        }
                        o_Tipificacion.ID_TIPIFICACION = (objTipificacion.XID_TIPIFICACION == null || objTipificacion.XID_TIPIFICACION.Equals(string.Empty) == true) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objTipificacion.XID_TIPIFICACION, VariablesWeb.AuthKey));
                        o_Tipificacion.OBSERVACION = objTipificacion.OBSERVACION;
                        l_Tipificacion.Add(o_Tipificacion);
                    }
                }

                var xEleTipificacion = new XElement("ROW",
                            from emp in l_Tipificacion
                            select new XElement("T_GEND_TIPIFICACION_VUELO",
                                           new XElement("ID_TIPIFICACION_VUELO", emp.ID_TIPIFICACION_VUELO),
                                           new XElement("ID_TIPIFICACION", emp.ID_TIPIFICACION),
                                           new XElement("OBSERVACION", emp.OBSERVACION)
                                       ));

                //Acciones
                List<T_GEND_ACCION_VUELO> l_Accion = new List<T_GEND_ACCION_VUELO>();
                if (list_Accion != null) 
                {
                    foreach (T_GEND_ACCION_VUELO objAccion in list_Accion)
                    {
                        T_GEND_ACCION_VUELO o_Accion = new T_GEND_ACCION_VUELO();

                        if (DataUtil.NullString(objAccion.XID_ACCION_VUELO).Trim().Equals(string.Empty))
                        {
                            o_Accion.ID_ACCION_VUELO = 0;
                        }
                        else
                        {
                            o_Accion.ID_ACCION_VUELO = Convert.ToInt32(CShrapEncryption.DecryptString(objAccion.XID_ACCION_VUELO, VariablesWeb.AuthKey));
                        }
                        o_Accion.ID_ACCION = (objAccion.XID_ACCION == null || objAccion.XID_ACCION.Equals(string.Empty) == true) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAccion.XID_ACCION, VariablesWeb.AuthKey));
                        o_Accion.OBSERVACION = objAccion.OBSERVACION;
                        l_Accion.Add(o_Accion);
                    }
                }

                var xEleAccion = new XElement("ROW",
                            from emp in l_Accion
                            select new XElement("T_GEND_ACCION_VUELO",
                                           new XElement("ID_ACCION_VUELO", emp.ID_ACCION_VUELO),
                                           new XElement("ID_ACCION", emp.ID_ACCION),
                                           new XElement("OBSERVACION", emp.OBSERVACION)
                                       ));

                if (DataUtil.NullString(objVuelo.XID_VUELO_PERTUBADOR).Trim().Equals(string.Empty))
                {
                    o_Vuelo.ID_ESTADO_REGISTRO = (int)EnumRegistroVuelo.Por_Completar;
                    result = new T_GENM_VUELO_PERTUBADOR_LN().prd_insertar_vuelo(o_Vuelo, xElePasajero, xEleTipificacion, xEleAccion);
                }
                else
                {
                    o_Vuelo.ID_ESTADO_REGISTRO = (int)EnumRegistroVuelo.Completo;
                    o_Vuelo.ID_VUELO_PERTUBADOR = Convert.ToInt32(CShrapEncryption.DecryptString(objVuelo.XID_VUELO_PERTUBADOR.Trim(), VariablesWeb.AuthKey));
                    result = new T_GENM_VUELO_PERTUBADOR_LN().prd_update_vuelo(o_Vuelo, xElePasajero, xEleTipificacion, xEleAccion);
                    result["Id_Vuelo"] = o_Vuelo.ID_VUELO_PERTUBADOR;
                    
                }

                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento_Declaracion != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento_Declaracion)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_VUELO o_T_Gend_Archivo = new T_GEND_ARCHIVO_VUELO();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ID_TIPO_ARCHIVO = (int)EnumArchivoVuelo.Declaracion;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_VUELO_PERTUBADOR = DataUtil.ObjectToIntTryParse(result["Id_Vuelo"]);


                                resultArchivo = new T_GEND_ARCHIVO_VUELO_LN().prd_inserta_file_vuelo(o_T_Gend_Archivo);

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

                    if (Documento_Evento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento_Evento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_VUELO o_T_Gend_Archivo = new T_GEND_ARCHIVO_VUELO();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ID_TIPO_ARCHIVO = (int)EnumArchivoVuelo.Evento;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_VUELO_PERTUBADOR = DataUtil.ObjectToIntTryParse(result["Id_Vuelo"]);


                                resultArchivo = new T_GEND_ARCHIVO_VUELO_LN().prd_inserta_file_vuelo(o_T_Gend_Archivo);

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

                    if (o_Vuelo.ID_ESTADO_REGISTRO == (int)EnumRegistroVuelo.Completo)
                    {
                        string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                        string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPasajero"];

                        int Id_Vuelo = DataUtil.ObjectToIntTryParse(result["Id_Vuelo"]);

                        string Ruta_Documento = @"\\" + server
                                + @"\" + carpeta
                                + @"\" + o_Vuelo.ANIO_GEN;

                        if (!System.IO.Directory.Exists(Ruta_Documento))
                        {
                            System.IO.Directory.CreateDirectory(Ruta_Documento);
                        }

                        Ruta_Documento = Ruta_Documento + @"\" + o_Vuelo.NUMERO_GEN + ".pdf";

                        byte[] ArrayReporte = ReportArray(Id_Vuelo);
                        if (ArrayReporte != null)
                        {
                            System.IO.File.WriteAllBytes(Ruta_Documento, ArrayReporte);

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
                url = FLG_EMPRESA,
            }, JsonRequestBehavior.AllowGet);
        }

        private byte[] ReportArray(int Id_Vuelo)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "PlanVigilancia/rptPasajero.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Eval = DataUtil.ObjectToStringTryParse(Id_Vuelo);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_VUELO", Str_Value = Id_Eval });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        [UserSystem]
        public ActionResult DownloadDocumento(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPasajero"];

            T_GENM_VUELO_PERTUBADOR o_Vuelo = new T_GENM_VUELO_PERTUBADOR_LN().prd_rpt_vuelos(Index);

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + o_Vuelo.ANIO_GEN
                + @"\" + o_Vuelo.NUMERO_GEN + ".pdf";
                
            string ContentType = "application/pdf";

            if (System.IO.File.Exists(Ruta_Documento))
            {
                //var cd = new System.Net.Mime.ContentDisposition { FileName = o_Genm_Documento.ARCHIVO.Split('.')[0], Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + o_Vuelo.NUMERO_GEN.ToString() + ".pdf");

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPasajero"];


                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;



                string namefiles = Archivo.FileName.Split('^')[0];
                string extension = Path.GetExtension(namefiles).ToLower();

                string FileName = Path.GetFileName(namefiles);
                //string FileName = FileNamex.Substring(0, FileNamex.Length - 4) + extension;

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
        public ActionResult DownloadArchivo(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPasajero"];

            T_GEND_ARCHIVO_VUELO o_Gend_Archivo = new T_GEND_ARCHIVO_VUELO_LN().prd_det_files_vuelo(Index);

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + o_Gend_Archivo.ARCHIVO;

            string ContentType = GetMimeType(o_Gend_Archivo.ARCHIVO.Split('.')[1]);

            if (System.IO.File.Exists(Ruta_Documento))
            {
                //var cd = new System.Net.Mime.ContentDisposition { FileName = o_Genm_Documento.ARCHIVO.Split('.')[0], Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + o_Gend_Archivo.DESCRIPCION.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }

        [UserSystemAttribute]
        public ActionResult BandejaVuelo()
        {
            T_GENM_VUELO_PERTUBADOR o_Pasajero = new T_GENM_VUELO_PERTUBADOR();

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            if (flg_usuario)
            {
                ViewBag.PersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_listar_empresa_vuelo();
            }
            else
            {
                ViewBag.PersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_listar_empresa_vuelo().Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
                o_Pasajero.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                o_Pasajero.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            }

            o_Pasajero.FLG_EMPRESA = flg_usuario;

            return View(o_Pasajero);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaPasajero(int Id_Persona_Juridica = 0, string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10)
        {

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            List<T_GENM_VUELO_PERTUBADOR> l_Lista_Suceso = new List<T_GENM_VUELO_PERTUBADOR>();

            l_Lista_Suceso = new T_GENM_VUELO_PERTUBADOR_LN().prd_pag_vuelo(Id_Persona_Juridica, str_fec_ini, str_fec_fin, page, pageSize);

            if (!flg_usuario)
            {
                l_Lista_Suceso = l_Lista_Suceso.Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
            }

            pageSize = l_Lista_Suceso.Count == 0 ? 0 : l_Lista_Suceso[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Suceso, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarPasajero(string Index)
        {
            List<T_GENM_PASAJERO_PERTUBADOR> l_PASAJERO = new List<T_GENM_PASAJERO_PERTUBADOR>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_PASAJERO = new T_GENM_PASAJERO_PERTUBADOR_LN().prd_lista_pasajero(Index);
            }

            return Json(new { l_PASAJERO = l_PASAJERO });
        }

        [UserSystemAttribute]
        public ActionResult EnviarNotificacion(string Index = "")
        {
            T_GENM_VUELO_PERTUBADOR o_Vuelo = new T_GENM_VUELO_PERTUBADOR();

            o_Vuelo = new T_GENM_VUELO_PERTUBADOR_LN().prd_rpt_vuelos(Index);

            return PartialView(o_Vuelo);
        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult SaveCorreo(T_GENM_VUELO_PERTUBADOR objRegistro)
        {
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                objRegistro.FEC_REG = Variables.FechaHoy;
                objRegistro.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objRegistro.FEC_ACT = Variables.FechaHoy;
                objRegistro.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPasajero"];

                string Ruta = @"\\" + server
                + @"\" + carpeta
                + @"\" + objRegistro.ANIO_GEN
                + @"\";

                List<string> l_Archivos = new List<string>();
                l_Archivos.Add(objRegistro.NUMERO_GEN + ".pdf");

                T_MAE_TIPO_NOTIFICACION_DSA o_mae_tipo_notificacion = new T_MAE_TIPO_NOTIFICACION_DSA_LN().prd_sel_tipo_notificacion((int)EnumTipoNotificacionDSA.Alta);

                StringBuilder MailBody = new StringBuilder();
                MailBody.Append(o_mae_tipo_notificacion.COMENTARIO);

                CCorreo mail = new CCorreo();
                result = mail.EnviarAdjunto("isoto-prov@mtc.gob.pe", "", "Envio de Archivo", MailBody, Ruta, l_Archivos);

                if (!(bool)result["flag"])
                {
                    //lista.Add("*", "Se detectó un error al enviar el correo." + result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = "Se detectó un error al enviar el correo."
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

        [UserSystem]
        public ActionResult DescargarVuelos(int Id_Persona_Juridica = 0, string str_fec_ini = "", string str_fec_fin = "")
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte de Pasajero Pertubador";

            try
            {
                List<T_GENM_VUELO_PERTUBADOR> l_Vuelo = new List<T_GENM_VUELO_PERTUBADOR>();
                l_Vuelo = new T_GENM_VUELO_PERTUBADOR_LN().prd_rpt_vuelo(Id_Persona_Juridica, str_fec_ini, str_fec_fin);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Pasajero");

                var fila = 3;

                HojaData.Cell("A" + fila).SetValue("DATOS DEL VUELO");
                HojaData.Range("A" + fila + ":F" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("G" + fila).SetValue("DATOS DEL PASAJERO");
                HojaData.Range("G" + fila + ":M" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("N" + fila).SetValue("CLASIFICACIÓN DEL EVENTO");
                HojaData.Range("N" + fila + ":O" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("P" + fila).SetValue("DATOS DEL EVENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("Q" + fila).SetValue("ACCIONES ADOPTADAS POR EL EXPLOTADOR AÉREO");
                HojaData.Range("Q" + fila + ":R" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaData.Row(fila).Height = 30;


                HojaData.Cell("A" + fila).SetValue("NÚMERO GENERADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  ;

                HojaData.Cell("B" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("C" + fila).SetValue("FECHA DEL INCIDENTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("D" + fila).SetValue("NÚMERO DE VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("E" + fila).SetValue("CIUDAD ORIGEN - CIUDAD DESTINO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("F" + fila).SetValue("NOMBRES DE LA TRIPULACIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //Datos del Pasajero

                HojaData.Cell("G" + fila).SetValue("NOMBRES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("H" + fila).SetValue("APELLIDOS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("I" + fila).SetValue("TIPO DE DOCUMENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("J" + fila).SetValue("NÚMERO DE DOCUMENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("K" + fila).SetValue("NACIONALIDAD").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("L" + fila).SetValue("SEXO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                                
                HojaData.Cell("M" + fila).SetValue("FECHA NACIMIENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                
                //Clasificacion Evento
                HojaData.Cell("N" + fila).SetValue("EVENTO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("O" + fila).SetValue("OTROS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //Datos del Evento
                HojaData.Cell("P" + fila).SetValue("DESCRIPCIÓN DEL INCIDENTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //Acciones
                HojaData.Cell("Q" + fila).SetValue("ACCIONES ADOPTADAS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("R" + fila).SetValue("OTROS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                
                foreach (var item in l_Vuelo)
                {
                    ++fila;
                    HojaData.Cell("A" + fila).SetValue(item.NUMERO_GEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("B" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("C" + fila).SetValue(item.XFECHA_INCIDENTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("D" + fila).SetValue(item.NRO_VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("E" + fila).SetValue(item.DESC_CIUDAD_ORIGEN + " - " + item.DESC_CIUDAD_DESTINO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("F" + fila).SetValue(item.OBS_TRIPULACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("G" + fila).SetValue(item.o_T_GENM_PASAJERO_PERTUBADOR.NOMBRES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("H" + fila).SetValue(item.o_T_GENM_PASAJERO_PERTUBADOR.APELLIDO_PATERNO + " " + item.o_T_GENM_PASAJERO_PERTUBADOR.APELLIDO_MATERNO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("I" + fila).SetValue(item.o_T_GENM_PASAJERO_PERTUBADOR.DESC_TIPO_DOCUMENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("J" + fila).SetValue(item.o_T_GENM_PASAJERO_PERTUBADOR.NUMERO_DOCUMENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("K" + fila).SetValue(item.o_T_GENM_PASAJERO_PERTUBADOR.DESC_NACIONALIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("L" + fila).SetValue(item.o_T_GENM_PASAJERO_PERTUBADOR.DESC_GENERO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("M" + fila).SetValue(item.o_T_GENM_PASAJERO_PERTUBADOR.XFECHA_NACIMIENTO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    
                    HojaData.Cell("N" + fila).SetValue(item.DESC_TIPIFICACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("O" + fila).SetValue(item.OTRA_TIPIFICACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("P" + fila).SetValue(item.OBS_INCIDENTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("Q" + fila).SetValue(item.DESC_ACCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("R" + fila).SetValue(item.OTRA_ACCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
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

        #region CONSULTA RENIEC
        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural(string NUMERO_DOCUMENTO, out string error, out bool flg_conexion)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSReniecConsultaDNIHttpService wsReniecConsultaDNI = new WSReniecConsultaDNIHttpService();
            wsReniecConsultaDNI.Timeout = 20000;
            wsReniecConsultaDNI.Proxy = _webP;
            wsReniecConsultaDNI.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";
            flg_conexion = true;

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
                    var datosPersona = response.ListaConsulta.datosPersona;

                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = datosPersona.prenombres;
                    o_Persona_Natural.APELLIDO_PATERNO = datosPersona.apPrimer;
                    o_Persona_Natural.APELLIDO_MATERNO = datosPersona.apSegundo;
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                }
                else if (response.ListaConsulta.coResultado == "1002")
                {
                    error = "La contraseña para consultar el servicio del DNI está caducada. Por favor ingrese los datos manualmente.";
                    flg_conexion = false;
                }
                else
                {
                    error = "DNI consultado no válido";
                }
            }
            catch
            {
                error = "El servicio con la reniec no esta operativo, por favor continue rellenando lo campos maunalmente";
                flg_conexion = false;
            }

            return o_Persona_Natural;
        }

        #endregion

        #region CONSULTA CE
        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_CE(string NUMERO_DOCUMENTO, out string error, out bool flg_conexion)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            ServiciosOngeiMTC wsServiceOngei = new ServiciosOngeiMTC();
            wsServiceOngei.Timeout = 20000;
            wsServiceOngei.Proxy = _webP;
            wsServiceOngei.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";
            flg_conexion = true;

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
                flg_conexion = false;
            }

            return o_Persona_Natural;
        }

        #endregion

    }
}
