using DocumentFormat.OpenXml.Drawing.Wordprocessing;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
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
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{

    [UserSystem]
    public class PACController : baseController
    {
        //
        // GET: /PAC/
        bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));


        [HttpGet]
        public ActionResult IndexAvsec()
        {
            int Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
            string Razon_Social = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);

            T_GENM_PAC_DS o_Pac = new T_GENM_PAC_DS();
            

            o_Pac = new T_GENM_PAC_DS_LN().prd_get_busqueda_avsec(Id_Persona_Juridica);
            o_Pac.ID_PERSONA_JURIDICA = Id_Persona_Juridica;
            o_Pac.RAZON_SOCIAL = Razon_Social;
            var primerAno = o_Pac.l_T_MAE_ANO.FirstOrDefault();
            int idAno = primerAno.ID_ANO;

            o_Pac.l_T_GENM_OFICIO_INSPECCION = o_Pac.l_T_GENM_OFICIO_INSPECCION.Where(x => x.ID_ANO == idAno).ToList();

            
            return View(o_Pac);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult ListarOficioAvsec(int Id_Ano = 0, int Id_Oficio = 0, int Id_Persona_Juridica = 0, int NumPag = 0, int CantRegxPag = 10)
        {
            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            int Id_Coordinacion_Tecnica = (int)EnumCoordinacionTecnica.AVSEC;

            var lista_oficio = new List<T_GENM_OFICIO_INSPECCION>();

            if (flg_usuario)
            {
                lista_oficio = new T_GENM_OFICIO_INSPECCION_LN().prd_pag_oficio_avsec(Id_Coordinacion_Tecnica, Id_Ano, Id_Oficio, Id_Persona_Juridica, NumPag, CantRegxPag).Where(o => o.ID_PAC_DS != 0).ToList();
            }
            else
            {
                lista_oficio = new T_GENM_OFICIO_INSPECCION_LN().prd_pag_oficio_avsec(Id_Coordinacion_Tecnica, Id_Ano, Id_Oficio, Id_Persona_Juridica, NumPag, CantRegxPag);
            }

            var total = lista_oficio.Count == 0 ? 0 : lista_oficio[0].TotalVirtual;

            return Json(new { Rpta = true, l_Data = lista_oficio, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }
                
        [HttpPost]
        [AjaxOnly]
        public ContentResult GetNroOficio(int Id_Persona_Juridica = 0, int Id_Ano = 0)
        {
            try
            {
                var oficios = new T_GENM_OFICIO_INSPECCION_LN().prd_get_nro_oficio(Id_Persona_Juridica, Id_Ano);

                var json = JsonConvert.SerializeObject(new
                {
                    rpta = true,
                    data = oficios
                });

                return Content(json, "application/json");
            }
            catch (Exception e)
            {
                var json = JsonConvert.SerializeObject(new
                {
                    rpta = false,
                    data = e.Message
                });

                return Content(json, "application/json");
            }
        }

        public ActionResult RegPacAvsec(string Index)
        {
            T_GENM_PAC_DS o_PAC = new T_GENM_PAC_DS();
            o_PAC.ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
            o_PAC.XID_OFICIO_INSPECCION = Index;
            return View(o_PAC);
        }

        public ActionResult MostrarDiscrepancia(string Index = "", int Indice = 0)
        {
            T_GENM_PAC_DS o_PAC = new T_GENM_PAC_DS();
            o_PAC.ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
            o_PAC = new T_GENM_PAC_DS_LN().prd_get_discrepancia_avsec(o_PAC);
            ViewBag.Total = o_PAC.l_Discrepancia.Count;
            o_PAC.l_Discrepancia = o_PAC.l_Discrepancia.Where(p => p.INDICE == Indice).ToList();
            var idDiscrepancia = o_PAC.l_Discrepancia.First().ID_DISCREPANCIA;

            o_PAC.o_T_GEND_DISCREPANCIA_PAC_DS = o_PAC.l_T_GEND_DISCREPANCIA_PAC_DS?
                .FirstOrDefault(p => p.ID_DISCREPANCIA == idDiscrepancia)
                ?? new T_GEND_DISCREPANCIA_PAC_DS();

            o_PAC.l_T_GEND_ARCHIVO_PAC_DS = o_PAC.l_T_GEND_ARCHIVO_PAC_DS.Where(p => p.ID_DISCREPANCIA == idDiscrepancia).ToList();

            o_PAC.o_T_GEND_REVISION_PAC_DS = o_PAC.l_T_GEND_REVISION_PAC_DS?
                .FirstOrDefault(p => p.ID_DISCREPANCIA == idDiscrepancia)
                ?? new T_GEND_REVISION_PAC_DS();

            ViewBag.IndiceActual = Indice;

            return PartialView("_DiscrepanciaPartial", o_PAC);
        }

        [HttpPost]
        public JsonResult SavePacDiscrepancia(string o_Datos_PAC, string o_Datos_Discrepancia_PAC, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            T_GENM_PAC_DS o_Pac = new T_GENM_PAC_DS();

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

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_PAC_DS o_T_GENM_PAC_DS = JsonConvert.DeserializeObject<T_GENM_PAC_DS>(o_Datos_PAC, settings);
                T_GEND_DISCREPANCIA_PAC_DS o_T_GEND_DISCREPANCIA_PAC_DS = JsonConvert.DeserializeObject<T_GEND_DISCREPANCIA_PAC_DS>(o_Datos_Discrepancia_PAC, settings);

                o_Pac.INDICE = o_T_GENM_PAC_DS.INDICE;
                o_Pac.FLG_ENVIAR = o_T_GENM_PAC_DS.FLG_ENVIAR;
                o_Pac.ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_PAC_DS.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey));

                o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS = new T_GEND_DISCREPANCIA_PAC_DS();
                o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.ID_DISCREPANCIA = o_T_GEND_DISCREPANCIA_PAC_DS.ID_DISCREPANCIA;
                o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.ID_INSPECCION = o_T_GEND_DISCREPANCIA_PAC_DS.ID_INSPECCION;
                o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.ID_TIPO_INSPECCION = o_T_GEND_DISCREPANCIA_PAC_DS.ID_TIPO_INSPECCION;
                o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.FECHA_INICIO = o_T_GEND_DISCREPANCIA_PAC_DS.FECHA_INICIO;
                o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.FECHA_FIN = o_T_GEND_DISCREPANCIA_PAC_DS.FECHA_FIN;
                o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.OBSERVACION = o_T_GEND_DISCREPANCIA_PAC_DS.OBSERVACION;

                o_Pac.FEC_REG = Variables.FechaHoy;
                o_Pac.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Pac.FLG_ESTADO = true;

                if (DataUtil.NullString(o_Pac.XID_OFICIO_INSPECCION).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_PAC_DS_LN().prd_insertar_pac_ds(o_Pac);
                    o_Pac.FLG_ENVIAR_CORREO = Convert.ToBoolean(result["envio"]);
                    o_Pac.ID_ESTADO_PAC_DS = DataUtil.ObjectToIntTryParse(result["Id_Estado_Pac"]);
                    o_Pac.NUM_OFICIO = DataUtil.ObjectToStringTryParse(result["Numero_Oficio"]);
                    o_Pac.NUM_PAC = DataUtil.ObjectToStringTryParse(result["Numero_Pac"]);
                }
                //else
                //{
                //    o_Rai.ID_DATOS_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI.Trim(), VariablesWeb.AuthKey));
                //    result = new T_GENM_DATOS_RAI_LN().prd_update_rai(o_Rai, xEleNotificador, xEleDatosBasico);
                //    result["Id_Datos_Rai"] = o_Rai.ID_DATOS_RAI;
                //}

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
                                T_GEND_ARCHIVO_PAC_DS o_T_Gend_Archivo = new T_GEND_ARCHIVO_PAC_DS();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_DISCREPANCIA_PAC_DS = DataUtil.ObjectToIntTryParse(result["Id_Discrepancia_Pac"]);


                                resultArchivo = new T_GEND_ARCHIVO_PAC_DS_LN().prd_inserta_archivo(o_T_Gend_Archivo);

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

                /*if (DataUtil.ObjectToIntTryParse(o_T_GENM_PAC_DS.FLG_ENVIAR) == 1)
                {*/
                    if (o_Pac.FLG_ENVIAR_CORREO)
                    {
                        StringBuilder messageCorreo;
                        string Subject = "PAC ENVIADO";
                        
                        messageCorreo = GenerarCorreoEnvio(o_Pac);

                        int Id_CT = (int)EnumCoordinacionTecnica.AVSEC;

                        var o_Correo = new T_GENM_PAC_DS_LN().prd_get_correo(Id_CT, o_Pac.ID_OFICIO_INSPECCION);


                        string correosUserConcatenados = string.Join(";", o_Correo.l_T_GENM_USUARIO_USER.Select(x => x.CORREO));
                        string correosDGACConcatenados = string.Join(";", o_Correo.l_T_GENM_USUARIO_DGAC.Select(x => x.CORREO));

                        if (flg_correo)
                        {
                            CCorreo mail = new CCorreo();

                            result_correo = mail.EnviarCorreoPAC(correosUserConcatenados, correosDGACConcatenados, Subject, messageCorreo, "", "", "", null);

                            if (!(bool)result_correo["flag"])
                            {
                                lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);

                            }
                        }
                    }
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
                indice = o_Pac.INDICE,
                mensaje = result["message"],
                envio = result["envio"],
                url = Url.Action("Index"),
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult AdminAvsec()
        {
            int Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
            string Razon_Social = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);

            T_GENM_PAC_DS o_Pac = new T_GENM_PAC_DS();

            o_Pac = new T_GENM_PAC_DS_LN().prd_get_busqueda_avsec(Id_Persona_Juridica);
            
            var primerAno = o_Pac.l_T_MAE_ANO.FirstOrDefault();
            int idAno = primerAno.ID_ANO;

            o_Pac.l_T_GENM_OFICIO_INSPECCION = o_Pac.l_T_GENM_OFICIO_INSPECCION.Where(x => x.ID_ANO == idAno).ToList();

            return View(o_Pac);
        }

        public ActionResult ReviPacAvsec(string Index)
        {
            T_GENM_PAC_DS o_PAC = new T_GENM_PAC_DS();
            o_PAC.ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
            o_PAC.XID_OFICIO_INSPECCION = Index;
            return View(o_PAC);
        }

        public ActionResult MostrarRevision(string Index = "", int Indice = 0)
        {
            T_GENM_PAC_DS o_PAC = new T_GENM_PAC_DS();
            o_PAC.ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
            o_PAC = new T_GENM_PAC_DS_LN().prd_get_discrepancia_avsec(o_PAC);
            ViewBag.Total = o_PAC.l_Discrepancia.Count;
            o_PAC.l_Discrepancia = o_PAC.l_Discrepancia.Where(p => p.INDICE == Indice).ToList();
            var idDiscrepancia = o_PAC.l_Discrepancia.First().ID_DISCREPANCIA;

            o_PAC.o_T_GEND_DISCREPANCIA_PAC_DS = o_PAC.l_T_GEND_DISCREPANCIA_PAC_DS?
                .FirstOrDefault(p => p.ID_DISCREPANCIA == idDiscrepancia)
                ?? new T_GEND_DISCREPANCIA_PAC_DS();

            o_PAC.l_T_GEND_ARCHIVO_PAC_DS = o_PAC.l_T_GEND_ARCHIVO_PAC_DS.Where(p => p.ID_DISCREPANCIA == idDiscrepancia).ToList();

            o_PAC.o_T_GEND_REVISION_PAC_DS = o_PAC.l_T_GEND_REVISION_PAC_DS?
                .FirstOrDefault(p => p.ID_DISCREPANCIA == idDiscrepancia)
                ?? new T_GEND_REVISION_PAC_DS();

            ViewBag.IndiceActual = Indice;

            return PartialView("_RevisionPartial", o_PAC);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveRevision(T_GENM_PAC_DS o_T_GENM_PAC_DS, T_GEND_DISCREPANCIA_PAC_DS o_T_GEND_DISCREPANCIA_PAC_DS, T_GEND_REVISION_PAC_DS o_T_GEND_REVISION_PAC_DS)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            byte[] ArrayReport = null;

            try
            {
                o_T_GENM_PAC_DS.ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_PAC_DS.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey));


                o_T_GENM_PAC_DS.FEC_REG = Variables.FechaHoy;
                o_T_GENM_PAC_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_PAC_DS.FEC_ACT = Variables.FechaHoy;
                o_T_GENM_PAC_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_PAC_DS.FLG_ESTADO = true;

                o_T_GENM_PAC_DS.o_T_GEND_DISCREPANCIA_PAC_DS = new T_GEND_DISCREPANCIA_PAC_DS();
                o_T_GENM_PAC_DS.o_T_GEND_DISCREPANCIA_PAC_DS.ID_DISCREPANCIA = o_T_GEND_DISCREPANCIA_PAC_DS.ID_DISCREPANCIA;
                o_T_GENM_PAC_DS.o_T_GEND_DISCREPANCIA_PAC_DS.ID_DISCREPANCIA_PAC_DS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GEND_DISCREPANCIA_PAC_DS.XID_DISCREPANCIA_PAC_DS, VariablesWeb.AuthKey));

                o_T_GENM_PAC_DS.o_T_GEND_REVISION_PAC_DS = new T_GEND_REVISION_PAC_DS();
                o_T_GENM_PAC_DS.o_T_GEND_REVISION_PAC_DS.ID_ESTADO_REV_PAC_DS = o_T_GEND_REVISION_PAC_DS.ID_ESTADO_REV_PAC_DS;
                o_T_GENM_PAC_DS.o_T_GEND_REVISION_PAC_DS.COMENTARIO = o_T_GEND_REVISION_PAC_DS.COMENTARIO;

                result = new T_GEND_REVISION_PAC_DS_LN().prd_insertar_rev_pac_ds(o_T_GENM_PAC_DS);
                o_T_GENM_PAC_DS.FLG_ENVIAR_CORREO = Convert.ToBoolean(result["envio"]);
                o_T_GENM_PAC_DS.ID_ESTADO_PAC_DS = DataUtil.ObjectToIntTryParse(result["Id_Estado_Pac"]);
                o_T_GENM_PAC_DS.NUM_OFICIO = DataUtil.ObjectToStringTryParse(result["Numero_Oficio"]);
                o_T_GENM_PAC_DS.NUM_PAC = DataUtil.ObjectToStringTryParse(result["Numero_Pac"]);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                }

                //if (DataUtil.ObjectToIntTryParse(o_T_GENM_PAC_DS.FLG_ENVIAR) == 1)
                //{
                    if (o_T_GENM_PAC_DS.FLG_ENVIAR_CORREO)
                    {
                        StringBuilder messageCorreo;
                        string Subject = "";


                        if (o_T_GENM_PAC_DS.ID_ESTADO_PAC_DS == (int)EnumEstadoPac.ACEPTADO)
                        {
                            Subject = "PAC APROBADO";
                            messageCorreo = GenerarCorreoAceptado(o_T_GENM_PAC_DS);
                        }
                        else
                        {
                            Subject = "PAC OBSERVADO";
                            messageCorreo = GenerarCorreoCorreccionPAC(o_T_GENM_PAC_DS);
                        }

                        int Id_CT = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                        var o_Correo = new T_GENM_PAC_DS_LN().prd_get_correo(Id_CT, o_T_GENM_PAC_DS.ID_OFICIO_INSPECCION);

                        string Correo_Inspector = VariablesWeb.oT_Genm_Usuario.LOGIN;
                        string correosConcatenados = string.Join(";", o_Correo.l_T_GENM_USUARIO_USER.Select(x => x.CORREO));

                        if (flg_correo)
                        {
                            CCorreo mail = new CCorreo();

                            result_correo = mail.EnviarCorreoPAC(Correo_Inspector, correosConcatenados, Subject, messageCorreo, "", "", "", null);

                            if (!(bool)result_correo["flag"])
                            {
                                lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);

                            }
                        }

                        if (o_T_GENM_PAC_DS.ID_ESTADO_PAC_DS == (int)EnumEstadoPac.ACEPTADO)
                        {
                            ArrayReport = ReportArray(o_T_GENM_PAC_DS.ID_OFICIO_INSPECCION);

                            if (!SaveArchivoPA(ArrayReport, o_T_GENM_PAC_DS))
                            {
                                lista.Add("*", "No se proporciono ningún archivo");
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);

                            }
                        }
                    }

                    
                //}

                


                return Json(new
                {
                    rpta = true,
                    indice = o_T_GENM_PAC_DS.INDICE,
                    mensaje = result["message"],
                    envio = result["envio"],
                    url = Url.Action("Index"),
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
            }

        }

        public bool SaveArchivoPA(byte[] REPORTE, T_GENM_PAC_DS o_T_GENM_PAC_DS)
        {
            string mensaje = "";

            try
            {

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPacPdfDSA"];

                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;

                string nombre_archivo = "";



                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }
                                

                if (REPORTE != null)
                {
                    string baseNombre = Guid.NewGuid().ToString();
                    nombre_archivo = o_T_GENM_PAC_DS.ID_OFICIO_INSPECCION + "_" + o_T_GENM_PAC_DS.NUM_PAC + ".pdf";

                    string rutaCompleta = Path.Combine(Ruta_Documento, nombre_archivo);
                    System.IO.File.WriteAllBytes(rutaCompleta, REPORTE);
                    
                }
                else
                {
                    
                    return false;
                }

                
                return true;
            }
            catch (Exception ex)
            {
                mensaje = ex.Message;
            }
            return false;
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPacDSA"];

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
        public StringBuilder GenerarCorreoEnvio(T_GENM_PAC_DS o_PAC)
        {
            o_PAC.FEC_ACT = Variables.FechaHoy;
            o_PAC.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);

            StringBuilder message = new StringBuilder();
            message.Append("<p>Buen día, estimado(a):<br>");
            message.Append("Por medio del presente, se informa que el día " + o_PAC.FEC_ACT.ToString() +
                           " se realizó el envío del PAC " + o_PAC.NUM_PAC +
                           ", correspondiente al Oficio N° " + o_PAC.NUM_OFICIO +
                           ", a la DGAC para su respectiva revisión.</p>");
            message.Append("<p>Saludos cordiales,<br>" + o_PAC.RAZON_SOCIAL  + "</p>");
            return message;
        }

        public StringBuilder GenerarCorreoCorreccionPAC(T_GENM_PAC_DS o_PAC)
        {
            o_PAC.FEC_ACT = Variables.FechaHoy;

            StringBuilder message = new StringBuilder();
            message.Append("<p>Buen día, estimado(a):<br>");
            message.Append("Por medio del presente, se informa que el día " + o_PAC.FEC_ACT.ToString() +
                           " se ha enviado nuevamente el PAC " + o_PAC.NUM_PAC +
                           ", correspondiente al Oficio N° " + o_PAC.NUM_OFICIO +
                           ", para su revisión y corrección conforme a las observaciones realizadas.</p>");
            message.Append("<p>Saludos cordiales,<br>DGAC</p>");

            return message;
        }

        public StringBuilder GenerarCorreoAceptado(T_GENM_PAC_DS o_PAC)
        {
            o_PAC.FEC_ACT = Variables.FechaHoy;
            StringBuilder message = new StringBuilder();
            message.Append("<p>Buen día, estimado(a):<br>");
            message.Append("Se informa que el PAC " + o_PAC.NUM_PAC +
                           ", correspondiente al Oficio N° " + o_PAC.NUM_OFICIO +
                           ", ha sido aceptado por la DGAC con fecha " + o_PAC.FEC_ACT.ToString() +
                           ".</p>");
            message.Append("<p>Saludos cordiales,<br>DGAC</p>");
            return message;
        }

        private byte[] ReportArray(int Index)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "PAC_DSA/rptPlanAccionDSA.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Oficio_Inspeccion = DataUtil.ObjectToStringTryParse(Index);

                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_OFICIO_INSPECCION", Str_Value = Id_Oficio_Inspeccion });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;
        }

        public ActionResult _DownloadFileMain(string Index)
        {
            var o_Archivo = new T_GENM_PAC_DS_LN().prd_get_pac_ds(Index);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPacPdfDSA"];

            string Ruta_Documento = @"\\" + server + @"\" + archivo;

            string Nombre_Archivo = o_Archivo.ID_OFICIO_INSPECCION + "_" + o_Archivo.NUM_PAC;
            string extension = ".pdf";

            Ruta_Documento = Ruta_Documento + @"\" + Nombre_Archivo + extension;
            string contentType = MimeMapping.GetMimeMapping(Nombre_Archivo + extension);

            Response.AddHeader("Content-Disposition", "inline; filename=" + Nombre_Archivo);

            return File(Ruta_Documento, contentType);
        }

        public ActionResult DownloadAdjuntos(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPacDSA"];

            T_GEND_ARCHIVO_PAC_DS o_Gend_Archivo = new T_GEND_ARCHIVO_PAC_DS_LN().prd_det_file_pac_ds(Index);


            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + o_Gend_Archivo.ARCHIVO;

            string ContentType = GetMimeType(o_Gend_Archivo.ARCHIVO.Split('.')[1]);

            if (System.IO.File.Exists(Ruta_Documento))
            {
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + o_Gend_Archivo.DESCRIPCION.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult BorrarArchivo(T_GEND_ARCHIVO_PAC_DS o_Archivo_PAC)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            try
            {
                o_Archivo_PAC.FEC_REG = Variables.FechaHoy;
                o_Archivo_PAC.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Archivo_PAC.FEC_ACT = Variables.FechaHoy;
                o_Archivo_PAC.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Archivo_PAC.FLG_ESTADO = true;

                
                result = new T_GEND_ARCHIVO_PAC_DS_LN().prd_borrar_archivo(o_Archivo_PAC);
                
                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
                }
                                

                return Json(new
                {
                    rpta = true                    
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { rpta = false, errores = lista }, JsonRequestBehavior.AllowGet);
            }

        }

    }
}
