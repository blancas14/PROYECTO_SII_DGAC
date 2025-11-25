using ClosedXML.Excel;
using DocumentFormat.OpenXml.Presentation;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Microsoft.Win32;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics.Eventing.Reader;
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
using UtilFactoria.MyExtensions;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class DiscusionSlotController : baseController
    {
        //
        // GET: /DiscusionSlot/
        bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
        bool isInterno = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
        int Id_Empresa_Extranet = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));


        public ActionResult Index()
        {

            int Id_Persona_Juridica = isInterno == true ? 0 : Id_Empresa_Extranet;

            T_GENM_DISCUSION_SLOT o_Datos = new T_GENM_DISCUSION_SLOT();
            o_Datos.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            o_Datos.l_T_Mae_Empresa = new List<T_GENM_PERSONA_JURIDICA>();
            o_Datos.l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();
            o_Datos.l_T_Mae_Temporada_Slot = new T_MAE_TEMPORADA_SLOT_LN().prd_get_temporada_psa_discus(Id_Persona_Juridica);
            o_Datos.l_T_Mae_Situacion_Slot = new T_MAE_SITUACION_SLOT_LN().prd_select_situacion_slot();
            o_Datos.l_T_Mae_Tipo_Operacion_Slot = new List<T_MAE_TIPO_OPERA_SLOT>();
            o_Datos.l_T_Genm_Numero_Vuelo = new List<T_GENM_DISCUSION_SLOT>();
            

            var primerAno = o_Datos.l_T_Mae_Ano.FirstOrDefault();
            int idAno = primerAno.ID_ANO;

            o_Datos.l_T_Genm_Discusion_Slot = new T_GENM_DISCUSION_SLOT_LN().prd_get_nro_discusion(idAno);

            int anioSeleccionado = 0;
            if (!string.IsNullOrEmpty(primerAno.DESCRIPCION))
            {
                int.TryParse(primerAno.DESCRIPCION, out anioSeleccionado);
            }

            if (anioSeleccionado == 0)
            {
                anioSeleccionado = DateTime.Now.Year;
            }

            return View(o_Datos);
        }

        [HttpPost]
        public JsonResult ListaDiscusion(int Id_Ano = 0, int Id_Numero = 0, int Id_Aerolinea = 0, int Id_Aeropuerto = 0, int Id_Situacion = 0, int Id_Tipo_Operacion = 0, int Id_Temporada = 0, string Nro_Vuelo = "", int page = 0, int pageSize = 10)
        {
            List<T_GENM_DISCUSION_SLOT> l_Lista_Discusion = new List<T_GENM_DISCUSION_SLOT>();

            l_Lista_Discusion = new T_GENM_DISCUSION_SLOT_LN().prd_pag_discusion(Id_Ano, Id_Numero, Id_Aerolinea, Id_Aeropuerto, Id_Situacion, Id_Tipo_Operacion, Id_Temporada, Nro_Vuelo, page, pageSize);

            pageSize = l_Lista_Discusion.Count == 0 ? 0 : l_Lista_Discusion[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Discusion, pageSize = pageSize });
        }

        public ActionResult addDiscusion(string Index = "")
        {

            T_GENM_DISCUSION_SLOT o_Datos = new T_GENM_DISCUSION_SLOT();
            o_Datos.l_T_GEND_DET_DISCUS_SLOT = new List<T_GEND_DET_DISCUS_SLOT>();

            if (Index.Trim().Equals(string.Empty))
            {
                o_Datos.o_T_GEND_DET_DISCUS_SLOT = new T_GEND_DET_DISCUS_SLOT();
                o_Datos.l_T_Mae_Temporada_Slot = new T_MAE_TEMPORADA_SLOT_LN().prd_get_temporada_asig_slot();
                o_Datos.l_T_Mae_Empresa = new List<T_GENM_PERSONA_JURIDICA>();
                o_Datos.l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();
                o_Datos.l_T_Mae_Tipo_Operacion_Slot = new List<T_MAE_TIPO_OPERA_SLOT>();
                o_Datos.l_T_Genm_Numero_Vuelo = new List<T_GENM_DISCUSION_SLOT>();
                o_Datos.l_T_Mae_Situacion_Slot = new T_MAE_SITUACION_SLOT_LN().prd_select_situacion_slot();

            }
            else
            {
                o_Datos = new T_GENM_DISCUSION_SLOT_LN().prd_get_discusion(Index);

                o_Datos.l_T_Mae_Temporada_Slot = new T_MAE_TEMPORADA_SLOT_LN().prd_get_temporada_asig_slot();
                o_Datos.l_T_Mae_Empresa = new T_GENM_PERSONA_JURIDICA_LN().prd_get_empresa_asig_slot(o_Datos.ID_TEMPORADA_SLOT);
                o_Datos.l_T_Mae_Aerodromo = new T_MAE_AERODROMO_LN().prd_get_aeropuerto_asig_slot(o_Datos.ID_TEMPORADA_SLOT, o_Datos.ID_PERSONA_JURIDICA);
                o_Datos.l_T_Mae_Tipo_Operacion_Slot = new T_MAE_TIPO_OPERA_SLOT_LN().prd_get_tipo_opera_asig_slot(o_Datos.ID_TEMPORADA_SLOT, o_Datos.ID_PERSONA_JURIDICA, o_Datos.ID_AERODROMO_OD);
                o_Datos.l_T_Genm_Numero_Vuelo = new T_GENM_DISCUSION_SLOT_LN().prd_get_vuelo_asig_slot(o_Datos.ID_TEMPORADA_SLOT, o_Datos.ID_PERSONA_JURIDICA, o_Datos.ID_AERODROMO_OD, o_Datos.ID_TIPO_OPERA_SLOT);
                o_Datos.l_T_Mae_Situacion_Slot = new T_MAE_SITUACION_SLOT_LN().prd_select_situacion_slot();

                o_Datos.o_T_GEND_DET_DISCUS_SLOT = new T_GEND_DET_DISCUS_SLOT();

            }

            o_Datos.XID_DISCUSION_SLOT = Index;

            return PartialView("addDiscusion", o_Datos);
        }

        [HttpPost]
        public JsonResult SaveDiscusion(string o_Datos_Discusion, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            string Numero = "";
            int Condicion = 0;

            T_GENM_DISCUSION_SLOT o_Discusion = new T_GENM_DISCUSION_SLOT();
            o_Discusion.o_T_GEND_DET_DISCUS_SLOT = new T_GEND_DET_DISCUS_SLOT();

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
                    MissingMemberHandling = MissingMemberHandling.Ignore,
                    Culture = new System.Globalization.CultureInfo("es-ES"),
                    DateFormatString = "dd/MM/yyyy"
                };

                T_GENM_DISCUSION_SLOT o_T_GENM_DISCUSION_SLOT = JsonConvert.DeserializeObject<T_GENM_DISCUSION_SLOT>(o_Datos_Discusion, settings);
                

                o_Discusion.XID_DISCUSION_SLOT = o_T_GENM_DISCUSION_SLOT.XID_DISCUSION_SLOT;
                o_Discusion.ID_TEMPORADA_SLOT = DataUtil.ObjectToIntTryParse(o_T_GENM_DISCUSION_SLOT.ID_TEMPORADA_SLOT);
                o_Discusion.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(o_T_GENM_DISCUSION_SLOT.ID_PERSONA_JURIDICA);
                o_Discusion.ID_AERODROMO_OD = DataUtil.ObjectToIntTryParse(o_T_GENM_DISCUSION_SLOT.ID_AERODROMO_OD);
                o_Discusion.ID_TIPO_OPERA_SLOT = DataUtil.ObjectToIntTryParse(o_T_GENM_DISCUSION_SLOT.ID_TIPO_OPERA_SLOT);
                o_Discusion.OCURRENCIA = DataUtil.ObjectToStringTryParse(o_T_GENM_DISCUSION_SLOT.OCURRENCIA).ToUpper();
                o_Discusion.NRO_VUELO = DataUtil.ObjectToStringTryParse(o_T_GENM_DISCUSION_SLOT.NRO_VUELO).ToUpper();
                o_Discusion.o_T_GEND_DET_DISCUS_SLOT.COMENTARIO = DataUtil.ObjectToStringTryParse(o_T_GENM_DISCUSION_SLOT.COMENTARIO);

                o_Discusion.CORREO = DataUtil.ObjectToStringTryParse(o_T_GENM_DISCUSION_SLOT.CORREO).ToLower();
                o_Discusion.LOGIN = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.LOGIN);


                o_Discusion.ID_SITUACION_SLOT = DataUtil.ObjectToIntTryParse(o_T_GENM_DISCUSION_SLOT.ID_SITUACION_SLOT);

                o_Discusion.FECHA_INICIO_PROG = o_T_GENM_DISCUSION_SLOT.FECHA_INICIO_PROG;
                o_Discusion.FECHA_FIN_PROG = o_T_GENM_DISCUSION_SLOT.FECHA_FIN_PROG;
                
                o_Discusion.FECHA_INICIO_PLAZO = o_T_GENM_DISCUSION_SLOT.FECHA_INICIO_PLAZO;
                o_Discusion.FECHA_FIN_PLAZO = o_T_GENM_DISCUSION_SLOT.FECHA_FIN_PLAZO;

                o_Discusion.FLG_USUARIO = Convert.ToInt16(VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO).ToString();
                
                o_Discusion.FEC_REG = Variables.FechaHoy;
                o_Discusion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Discusion.FEC_ACT = Variables.FechaHoy;
                o_Discusion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Discusion.FLG_ESTADO = true;


                o_Discusion.ID_PERFIL = (int)EnumPerfilFranjaHoraria.Id_Perfil_Extranet;

                string message = "";
                string nombre_archivo = "";
                string ruta = "";

                List<T_GEND_ARCHIVO_DISCUS_SLOT> l_Archivo = new List<T_GEND_ARCHIVO_DISCUS_SLOT>();

                if (Documento != null)
                {
                    foreach (HttpPostedFileBase Archivo in Documento)
                    {

                        message = "";
                        nombre_archivo = "";
                        ruta = "";

                        if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                        {
                            T_GEND_ARCHIVO_DISCUS_SLOT o_Archivo = new T_GEND_ARCHIVO_DISCUS_SLOT ();
                            o_Archivo.DESCRIPCION = nombre_archivo;
                            o_Archivo.ARCHIVO = message;
                            l_Archivo.Add (o_Archivo);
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

                var xDatosArchivo = new XElement("ROW",
                        from emp in l_Archivo
                        select new XElement("T_GEND_ARCHIVO_DISCUS_SLOT",
                                new XElement("DESCRIPCION", emp.DESCRIPCION),
                                new XElement("ARCHIVO", emp.ARCHIVO)
                            )
                        );

               
                result = new T_GENM_DISCUSION_SLOT_LN().prd_insertar_discusion(o_Discusion, xDatosArchivo);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                Numero = DataUtil.ObjectToStringTryParse(result["Numero"]);
                Condicion = DataUtil.ObjectToIntTryParse(result["Condicion"]);
                o_Discusion.ID_DISCUSION_SLOT = DataUtil.ObjectToIntTryParse(result["Id_Discusion"]);
                o_Discusion.NUM_GENERADO = Numero;

                bool esInterno = Convert.ToBoolean(Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO));

                if (flg_correo)
                {
                    CCorreo mail = new CCorreo();
                    o_Discusion.ID_CODIGO = (int)EnumEnvioCorreo.Correo_Discusion;
                    var o_Correo = new T_GENM_DISCUSION_SLOT_LN().prd_get_correo_discusion(o_Discusion);

                    var listaCorreosEmpresa = o_Correo.l_T_Genm_Discusion_Slot;

                    var correosUnicosEmpresa = new HashSet<string>();

                    foreach (var item in listaCorreosEmpresa)
                    {
                        if (!string.IsNullOrEmpty(item.CORREO))
                        {
                            var correos = item.CORREO.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (var correo in correos)
                            {
                                correosUnicosEmpresa.Add(correo.Trim());
                            }
                        }
                    }
                    var resultado_empresa = string.Join(";", correosUnicosEmpresa);


                    var listaCorreosDgac = o_Correo.l_T_GEND_CORREO_PROCESO_MAIN;
                    var correosUnicosDgac = new HashSet<string>();
                    correosUnicosDgac.Add(o_Correo.l_T_GEND_CORREO_PROCESO_MAIN[0].CORREO);

                    listaCorreosDgac = o_Correo.l_T_GEND_CORREO_PROCESO_DGAC;
                    foreach (var item in listaCorreosDgac)
                    {
                        if (!string.IsNullOrEmpty(item.CORREO))
                        {
                            var correos = item.CORREO.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (var correo in correos)
                            {
                                correosUnicosDgac.Add(correo.Trim());
                            }
                        }
                    }
                    var resultado_dgac = string.Join(";", correosUnicosDgac);

                    StringBuilder messageCorreo;

                    int contador = new T_MAE_SITUACION_SLOT_LN().prd_select_situacion_slot().Where(p => p.FLG_FINALIZADO == true && p.ID_SITUACION_SLOT == o_Discusion.ID_SITUACION_SLOT).Count();

                    if (contador > 0)
                    {
                        messageCorreo = GenerarCorreoFinalizado(o_Discusion);
                        result_correo = mail.EnviarCorreoPortal(resultado_dgac, resultado_empresa, "Discusión N° " + Numero, messageCorreo, "", "", "", null);
                    }
                    else
                    {
                        if (esInterno)
                        {
                            if (Condicion == 1)
                            {
                                messageCorreo = GenerarCorreoEnvio(o_Discusion);
                                result_correo = mail.EnviarCorreoPortal(resultado_dgac, resultado_empresa, "Discusión N° " + Numero, messageCorreo, "", "", "", null);
                            }
                            else
                            {
                                messageCorreo = GenerarCorreoRespuestaDGAC(o_Discusion);
                                result_correo = mail.EnviarCorreoPortal(resultado_dgac, resultado_empresa, "Discusión N° " + Numero, messageCorreo, "", "", "", null);
                            }
                            
                        }
                        else
                        {
                            messageCorreo = GenerarCorreoRespuestaPSA(o_Discusion);
                            result_correo = mail.EnviarCorreoPortal(resultado_empresa, resultado_dgac, "Discusión N° Numero" + Numero, messageCorreo, "", "", "", null);
                        }
                    }
                    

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
                dataNumero = Numero,
                dataCondicion = Condicion,
                Message = result["message"],
                url = Url.Action("Index"),
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadAdjuntos(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDiscusionSlot"];

            T_GEND_ARCHIVO_DISCUS_SLOT o_Gend_Archivo = new T_GEND_ARCHIVO_DISCUS_SLOT_LN().prd_det_file_discusion(Index);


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

        public ActionResult IndexUser()
        {
            int Id_Aerolinea = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

            T_GENM_DISCUSION_SLOT o_Datos = new T_GENM_DISCUSION_SLOT();
            o_Datos.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            o_Datos.l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();
            o_Datos.l_T_Mae_Temporada_Slot = new T_MAE_TEMPORADA_SLOT_LN().prd_get_temporada_psa_discus(Id_Aerolinea);
            o_Datos.l_T_Mae_Situacion_Slot = new T_MAE_SITUACION_SLOT_LN().prd_select_situacion_slot();
            o_Datos.l_T_Mae_Tipo_Operacion_Slot = new List<T_MAE_TIPO_OPERA_SLOT>();
            o_Datos.l_T_Genm_Numero_Vuelo = new List<T_GENM_DISCUSION_SLOT>();

            var primerAno = o_Datos.l_T_Mae_Ano.FirstOrDefault();
            int idAno = primerAno.ID_ANO;

            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));

            o_Datos.l_T_Genm_Discusion_Slot = new T_GENM_DISCUSION_SLOT_LN().prd_get_nro_discusion(idAno).Where(p => p.ID_PERSONA_JURIDICA == Id_Empresa).ToList();

            int anioSeleccionado = 0;
            if (!string.IsNullOrEmpty(primerAno.DESCRIPCION))
            {
                int.TryParse(primerAno.DESCRIPCION, out anioSeleccionado);
            }

            if (anioSeleccionado == 0)
            {
                anioSeleccionado = DateTime.Now.Year;
            }

            ViewBag.RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario != null ? DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL) : "";

            return View(o_Datos);
        }

        [HttpPost]
        public JsonResult ListaDiscusionUser(int Id_Ano = 0, int Id_Numero = 0, int Id_Aeropuerto = 0, int Id_Situacion = 0, int Id_Tipo_Operacion = 0, int Id_Temporada = 0, string Nro_Vuelo = "", int page = 0, int pageSize = 10)
        {
            int Id_Aerolinea = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

            List<T_GENM_DISCUSION_SLOT> l_Lista_Discusion = new List<T_GENM_DISCUSION_SLOT>();

            l_Lista_Discusion = new T_GENM_DISCUSION_SLOT_LN().prd_pag_discusion(Id_Ano, Id_Numero, Id_Aerolinea, Id_Aeropuerto, Id_Situacion, Id_Tipo_Operacion, Id_Temporada, Nro_Vuelo, page, pageSize);

            pageSize = l_Lista_Discusion.Count == 0 ? 0 : l_Lista_Discusion[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Discusion, pageSize = pageSize });
        }

        public ActionResult addDiscusionUser(string Index = "")
        {

            T_GENM_DISCUSION_SLOT o_Datos = new T_GENM_DISCUSION_SLOT();
            o_Datos.l_T_GEND_DET_DISCUS_SLOT = new List<T_GEND_DET_DISCUS_SLOT>();

            if (!Index.Trim().Equals(string.Empty))
            {
                o_Datos = new T_GENM_DISCUSION_SLOT_LN().prd_get_discusion(Index);        
                
                o_Datos.DESC_AEROPUERTO_OD = new T_MAE_AERODROMO_LN().prd_select_aeropuerto().Where(P => P.ID_AERODROMO == o_Datos.ID_AERODROMO_OD).FirstOrDefault().DESC_IATA;
                o_Datos.DESC_TEMPORADA = new T_MAE_TEMPORADA_SLOT_LN().prd_select_temporada_slot().Where(P => P.ID_TEMPORADA_SLOT == o_Datos.ID_TEMPORADA_SLOT).FirstOrDefault().ABREVIATURA;
                o_Datos.DESC_EMPRESA = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_portal().Where(P => P.ID_PERSONA_JURIDICA == o_Datos.ID_PERSONA_JURIDICA).FirstOrDefault().RAZON_SOCIAL;
                o_Datos.DESC_TIPO_OPERACION = new T_MAE_TIPO_OPERA_SLOT_LN().prd_select_tipo_opera_slot().Where(P => P.ID_TIPO_OPERA_SLOT == o_Datos.ID_TIPO_OPERA_SLOT).FirstOrDefault().ABREVIATURA;
                
                o_Datos.o_T_GEND_DET_DISCUS_SLOT = new T_GEND_DET_DISCUS_SLOT();
                //o_Datos.o_T_GEND_DET_DISCUS_SLOT.DESC_FECHA_INICIO_PLAZO = o_Datos.l_T_GEND_DET_DISCUS_SLOT.Where(P => P.FLG_ACTIVO == "1").FirstOrDefault().DESC_FECHA_INICIO_PLAZO;
                //o_Datos.o_T_GEND_DET_DISCUS_SLOT.DIA_PLAZO = o_Datos.l_T_GEND_DET_DISCUS_SLOT.Where(P => P.FLG_ACTIVO == "1").FirstOrDefault().DIA_PLAZO;
                //o_Datos.o_T_GEND_DET_DISCUS_SLOT.DESC_FECHA_FIN_PLAZO = o_Datos.l_T_GEND_DET_DISCUS_SLOT.Where(P => P.FLG_ACTIVO == "1").FirstOrDefault().DESC_FECHA_FIN_PLAZO;

                //var turnoActual = o_Datos.l_T_GEND_DET_DISCUS_SLOT.FirstOrDefault(p => p.FLG_ACTIVO == "1");
                //o_Datos.FLG_TURNO = turnoActual != null && VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO != turnoActual.FLG_TURNO;

            }

            o_Datos.XID_DISCUSION_SLOT = Index;

            return PartialView("addDiscusionUser", o_Datos);
        }

        [HttpPost]
        public ActionResult CalcularFechaPlazo(DateTime fechaInicio, int diasPlazo)
        {
            string Fecha_Fin_Plazo = new T_GENM_DISCUSION_SLOT_LN().prd_calcular_fecha_laboral(fechaInicio, diasPlazo);
            
            return Json(new { fechaFin = Fecha_Fin_Plazo });
        }

        [HttpPost]
        public ActionResult GetOcurrenciaFecha(int Id_Temporada = 0, int Id_Aerolinea = 0, int Id_Destino = 0, int Id_Tipo_Operacion = 0, string In_Nro_Vuelo = "")
        {
            T_GENM_DISCUSION_SLOT o_Discusion = new T_GENM_DISCUSION_SLOT();
            o_Discusion = new T_GENM_DISCUSION_SLOT_LN().prd_get_ocurrencia_fecha(Id_Temporada, Id_Aerolinea, Id_Destino, Id_Tipo_Operacion, In_Nro_Vuelo);

            return Json(new { o_Discusion = o_Discusion });
        }

        [HttpPost]
        public ActionResult GetEmpresaDiscusion(int Id_Temporada = 0)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_Datos = new List<T_GENM_PERSONA_JURIDICA>();
                l_Datos = new T_GENM_PERSONA_JURIDICA_LN().prd_get_empresa_discusion(Id_Temporada);

                return Json(new
                {
                    rpta = true,
                    data = l_Datos
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    errores = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult GetAeropuertoDiscusion(int Id_Temporada = 0, int Id_Empresa = 0)
        {
            try
            {
                List<T_MAE_AERODROMO> l_Datos = new List<T_MAE_AERODROMO>();

                Id_Empresa = isInterno == true ? Id_Empresa : Id_Empresa_Extranet;

                l_Datos = new T_MAE_AERODROMO_LN().prd_get_aeropuerto_discusion(Id_Temporada, Id_Empresa);

                return Json(new
                {
                    rpta = true,
                    data = l_Datos
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    errores = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult GetTipoOperacionDiscusion(int Id_Temporada = 0, int Id_Empresa = 0, int Id_Aerodromo_Origen = 0)
        {
            try
            {

                List<T_MAE_TIPO_OPERA_SLOT> l_Datos = new List<T_MAE_TIPO_OPERA_SLOT>();
                
                Id_Empresa = isInterno == true ? Id_Empresa : Id_Empresa_Extranet;

                l_Datos = new T_MAE_TIPO_OPERA_SLOT_LN().prd_get_tipo_opera_discusion(Id_Temporada, Id_Empresa, Id_Aerodromo_Origen);

                return Json(new
                {
                    rpta = true,
                    data = l_Datos
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    errores = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult GetNroVueloDiscusion(int Id_Temporada = 0, int Id_Empresa = 0, int Id_Aerodromo_Origen = 0, int Id_Tipo_Operacion = 0)
        {
            try
            {
                List<T_GENM_DISCUSION_SLOT> l_Datos = new List<T_GENM_DISCUSION_SLOT>();

                Id_Empresa = isInterno == true ? Id_Empresa : Id_Empresa_Extranet;

                l_Datos = new T_GENM_DISCUSION_SLOT_LN().prd_get_vuelo_discusion(Id_Temporada, Id_Empresa, Id_Aerodromo_Origen, Id_Tipo_Operacion);

                return Json(new
                {
                    rpta = true,
                    data = l_Datos
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    errores = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult GetEmpresaAsigSlot(int Id_Temporada = 0)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_Datos = new List<T_GENM_PERSONA_JURIDICA>();
                l_Datos = new T_GENM_PERSONA_JURIDICA_LN().prd_get_empresa_asig_slot(Id_Temporada);

                return Json(new
                {
                    rpta = true,
                    data = l_Datos
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    errores = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult GetAeropuertoAsigSlot(int Id_Temporada = 0, int Id_Empresa = 0)
        {
            try
            {
                List<T_MAE_AERODROMO> l_Datos = new List<T_MAE_AERODROMO>();

                l_Datos = new T_MAE_AERODROMO_LN().prd_get_aeropuerto_asig_slot(Id_Temporada, Id_Empresa);

                return Json(new
                {
                    rpta = true,
                    data = l_Datos
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    errores = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult GetTipoOperacionAsigSlot(int Id_Temporada = 0, int Id_Empresa = 0, int Id_Aerodromo_Origen = 0)
        {
            try
            {

                List<T_MAE_TIPO_OPERA_SLOT> l_Datos = new List<T_MAE_TIPO_OPERA_SLOT>();

                l_Datos = new T_MAE_TIPO_OPERA_SLOT_LN().prd_get_tipo_opera_asig_slot(Id_Temporada, Id_Empresa, Id_Aerodromo_Origen);

                return Json(new
                {
                    rpta = true,
                    data = l_Datos
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    errores = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public ActionResult GetNroVueloAsigSlot(int Id_Temporada = 0, int Id_Empresa = 0, int Id_Aerodromo_Origen = 0, int Id_Tipo_Operacion = 0)
        {
            try
            {
                List<T_GENM_DISCUSION_SLOT> l_Datos = new List<T_GENM_DISCUSION_SLOT>();

                l_Datos = new T_GENM_DISCUSION_SLOT_LN().prd_get_vuelo_asig_slot(Id_Temporada, Id_Empresa, Id_Aerodromo_Origen, Id_Tipo_Operacion);

                return Json(new
                {
                    rpta = true,
                    data = l_Datos
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    errores = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }

        }

        public StringBuilder GenerarCorreoEnvio(T_GENM_DISCUSION_SLOT o_Discusion)
        {
            o_Discusion.FEC_ACT = Variables.FechaHoy;
           
            StringBuilder message = new StringBuilder();
            message.Append("<p>Buen día, estimado(a):<br>");
            message.Append("Por medio del presente, se informa que el día " + o_Discusion.FEC_ACT.ToString() +
                           " se realizó el envío de la discusión con N° " + o_Discusion.NUM_GENERADO +
                           " para su respectiva respuesta.</p>");
            message.Append("<p>Saludos cordiales,<br>DGAC</p>");
            return message;
        }

        public StringBuilder GenerarCorreoRespuestaPSA(T_GENM_DISCUSION_SLOT o_Discusion)
        {
            o_Discusion.FEC_ACT = Variables.FechaHoy;
            o_Discusion.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);

            StringBuilder message = new StringBuilder();
            message.Append("<p>Buen día, estimado(a):<br>");
            message.Append("Por medio del presente, se informa que el día " + o_Discusion.FEC_ACT.ToString() +
                           " se realizó la respuesta de la discusión con N° " + o_Discusion.NUM_GENERADO +
                           " para su respectiva revisión.</p>");
            message.Append("<p>Saludos cordiales,<br>" + o_Discusion.RAZON_SOCIAL + "</p>");
            return message;
        }

        public StringBuilder GenerarCorreoRespuestaDGAC(T_GENM_DISCUSION_SLOT o_Discusion)
        {
            o_Discusion.FEC_ACT = Variables.FechaHoy;
            o_Discusion.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);

            StringBuilder message = new StringBuilder();
            message.Append("<p>Buen día, estimado(a):<br>");
            message.Append("Por medio del presente, se informa que el día " + o_Discusion.FEC_ACT.ToString() +
                           " se realizó la respuesta de la discusión con N° " + o_Discusion.NUM_GENERADO +
                           " para su respectiva revisión.</p>");
            message.Append("<p>Saludos cordiales,<br>DGAC</p>");
            return message;
        }

        public StringBuilder GenerarCorreoFinalizado(T_GENM_DISCUSION_SLOT o_Discusion)
        {
            o_Discusion.FEC_ACT = Variables.FechaHoy;
            StringBuilder message = new StringBuilder();
            message.Append("<p>Buen día, estimado(a):<br>");
            message.Append("Se informa que la discusión con N° " + o_Discusion.NUM_GENERADO +
                           ", ha sido finalizada por la DGAC con fecha " + o_Discusion.FEC_ACT.ToString() +
                           ".</p>");
            message.Append("<p>Saludos cordiales,<br>DGAC</p>");
            return message;
        }

        [HttpPost]
        [AjaxOnly]
        public ContentResult GetNumero(int Id_Ano = 0)
        {
            try
            {
                var numeros = new T_GENM_DISCUSION_SLOT_LN().prd_get_nro_discusion(Id_Ano);

                var json = JsonConvert.SerializeObject(new
                {
                    rpta = true,
                    data = numeros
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

        public ActionResult SaveBajaDiscusion(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_DISCUSION_SLOT o_Datos = new T_GENM_DISCUSION_SLOT();

                o_Datos.FEC_ACT = DateTime.Now;
                o_Datos.FEC_ACT = Variables.FechaHoy;
                o_Datos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Datos.ID_DISCUSION_SLOT = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

                result = new T_GENM_DISCUSION_SLOT_LN().prd_delete_discusion(o_Datos);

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

        public ActionResult ExportarExcel(int Id_Ano = 0, int Id_Numero = 0, int Id_Aerolinea = 0, int Id_Aeropuerto = 0, int Id_Situacion = 0, int Id_Tipo_Operacion = 0, int Id_Temporada = 0, string Nro_Vuelo = "")
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte_DISCUSION";


            try
            {
                bool esInterno = Convert.ToBoolean(Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO));
                int Idx_Aerolinea = esInterno ? Id_Aerolinea : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.ToString(), VariablesWeb.AuthKey));

                List<T_GENM_DISCUSION_SLOT> l_Datos = new List<T_GENM_DISCUSION_SLOT>();
                l_Datos = new T_GENM_DISCUSION_SLOT_LN().prd_rpt_discusion(Id_Ano, Id_Numero, Idx_Aerolinea, Id_Aeropuerto, Id_Situacion, Id_Tipo_Operacion, Id_Temporada, Nro_Vuelo);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("DISCUSION");

                var fila = 4;


                HojaData.Cell("A" + fila).SetValue("BANDEJA DE ACOMPAÑAMIENTO MAL USO DE SLOT")
                                  .Style
                                  .Font.SetBold(true);

                HojaData.Range("A" + fila + ":K" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Font.SetBold(true);


                ++fila;
                ++fila;
                HojaData.Row(fila).Height = 25;

                HojaData.Cell("A" + fila).SetValue("N°").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("B" + fila).SetValue("CÓDIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("C" + fila).SetValue("OCURRENCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("D" + fila).SetValue("TEMPORADA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("E" + fila).SetValue("AEROLÍNEA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("F" + fila).SetValue("DESTINO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("G" + fila).SetValue("TIPO OPERACIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("H" + fila).SetValue("NÚMERO VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("I" + fila).SetValue("SITUACIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("J" + fila).SetValue("F. PROGRAMADA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("K" + fila).SetValue("FECHA PLAZO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                /*HojaData.Cell("I" + fila).SetValue("USUARIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("J" + fila).SetValue("FECHA REGISTRO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);*/

                int contador = 0;
                foreach (var item in l_Datos)
                {
                    ++fila;
                    ++contador;

                    HojaData.Row(fila).Height = 25;

                    HojaData.Cell("A" + fila).SetValue(contador)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("B" + fila).SetValue(item.NUM_GENERADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("C" + fila).SetValue(item.OCURRENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("D" + fila).SetValue(item.DESC_TEMPORADA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("E" + fila).SetValue(item.DESC_EMPRESA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("F" + fila).SetValue(item.DESC_AEROPUERTO_OD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("G" + fila).SetValue(item.DESC_TIPO_OPERACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("H" + fila).SetValue(item.NRO_VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("I" + fila).SetValue(item.DESC_SITUACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("J" + fila).SetValue(item.DESC_FECHA_INICIO_PROG + " - " + item.DESC_FECHA_FIN_PROG)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("K" + fila).SetValue(item.DESC_FECHA_FIN_PLAZO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    /*HojaData.Cell("I" + fila).SetValue(item.LOGIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("J" + fila).SetValue(item.FECHA_REGISTRO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);*/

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

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDiscusionSlot"];

                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;

                //string Ruta_Documento = @"D:\FILE_NOTAM";


                string namefiles = Archivo.FileName;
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

    }
}
