using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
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
    [UserSystem]
    public class CargaReportesRaiController : Controller
    {
        //
        // GET: /CargaReportesRai/

        public ActionResult Index()
        {
            return View();
        }


        //[UserSystem]
        //[HttpPost]
        public JsonResult FileDataOld(HttpPostedFileBase DOCUMENTO_ADJUNTO)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultDestinatario = new Dictionary<string, object>();


            try
            {
                string messagearchivo = "";
                string nombre_archivo = "";
                if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, out messagearchivo, out nombre_archivo))
                {
                    string Linea_Blanco;
                    string repositorio_texto;
                    string fileName = messagearchivo;
                    FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                    StreamReader streamReader = new StreamReader(stream, System.Text.Encoding.UTF7);

                    T_GENM_REPORTE_RAI O_T_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();

                    O_T_GENM_REPORTE_RAI.NOMBRE_ARCHIVO = nombre_archivo;
                    Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.HORA_EXPORTACION = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    Linea_Blanco = streamReader.ReadLine();
                    Linea_Blanco = streamReader.ReadLine();

                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.HORA_REGISTRO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.UBICACION_REGISTRO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.CODIGO_ERROR = Convert.ToInt32(repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, 2).Trim());
                    Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.IPM = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.REMITENTE = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    Linea_Blanco = streamReader.ReadLine();

                    //string[] destinatarios = new string[13];
                    string[] destinatarios = new string[100];

                    for (int i = 0; i < 100; i++)
                    {
                        string Destinatario_Primario = streamReader.ReadLine().ToString();
                        if (Destinatario_Primario.IndexOf("$") == -1)
                            break;
                        destinatarios[i] = Destinatario_Primario;
                    }

                    //Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.PRI = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.FT = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();

                    if (repositorio_texto.Substring(0, 3).Equals("1.-"))
                    {
                        O_T_GENM_REPORTE_RAI.OPERADOR_AERONAVE = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();

                        if (O_T_GENM_REPORTE_RAI.OPERADOR_AERONAVE.Equals(string.Empty))
                        {
                            repositorio_texto = streamReader.ReadLine();
                            O_T_GENM_REPORTE_RAI.OPERADOR_AERONAVE = DataUtil.ObjectToStringTryParse(repositorio_texto);
                        }
                    }
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.TIPO_AERONAVE = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.MATRICULA = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.NUMERO_VUELO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.PILOTO_MANDO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.PERSONAS_BORDO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.RUTA = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();


                    string indice_while = "";
                    int cont = 0;
                    while (indice_while != "9.-")
                    {

                        repositorio_texto = streamReader.ReadLine();
                        if (repositorio_texto.Substring(0, 3).Equals("9.-"))
                        {
                            indice_while = "9.-";
                        }
                        else
                        {

                            if (cont == 0)
                            {
                                O_T_GENM_REPORTE_RAI.DESCRIPCION_EVENTO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                                cont = cont + 1;
                            }
                            else
                            {
                                O_T_GENM_REPORTE_RAI.DESCRIPCION_EVENTO = O_T_GENM_REPORTE_RAI.DESCRIPCION_EVENTO + " " + repositorio_texto.Trim();
                            }

                        }

                    }

                    indice_while = "";
                    cont = 0;
                    while (indice_while != "10.-")
                    {

                        if (cont != 0)
                            repositorio_texto = streamReader.ReadLine();

                        if (repositorio_texto.Substring(0, 4).Equals("10.-"))
                        {
                            indice_while = "10.-";
                        }
                        else
                        {

                            if (cont == 0)
                            {
                                O_T_GENM_REPORTE_RAI.INFORMACION_ADICIONAL = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                                cont = cont + 1;
                            }
                            else
                            {
                                O_T_GENM_REPORTE_RAI.INFORMACION_ADICIONAL = O_T_GENM_REPORTE_RAI.INFORMACION_ADICIONAL + " " + repositorio_texto.Trim();
                            }

                        }

                    }

                    O_T_GENM_REPORTE_RAI.HORA_FECHA_EVENTO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();

                    Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.NOMBRE_APELLIDO_MENSAJE = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();

                    repositorio_texto = streamReader.ReadLine();

                    if (repositorio_texto.Substring(0, 4).Equals("12.-"))
                    {
                        repositorio_texto = streamReader.ReadLine();
                        O_T_GENM_REPORTE_RAI.NOMBRE_APELLIDO_EVENTO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                        repositorio_texto = streamReader.ReadLine();
                        O_T_GENM_REPORTE_RAI.TIPO_SUPERVISOR = repositorio_texto.Substring(4, repositorio_texto.IndexOf(":") - 4).Trim();
                        O_T_GENM_REPORTE_RAI.NOMBRE_SUPERVISOR = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    }
                    else
                    {
                        O_T_GENM_REPORTE_RAI.TIPO_SUPERVISOR = repositorio_texto.Substring(0, repositorio_texto.IndexOf(":")).Trim();
                        O_T_GENM_REPORTE_RAI.NOMBRE_SUPERVISOR = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    }

                    O_T_GENM_REPORTE_RAI.FEC_REG = Variables.FechaHoy;
                    O_T_GENM_REPORTE_RAI.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    O_T_GENM_REPORTE_RAI.FLG_ESTADO = true;

                    result = new T_GENM_REPORTE_RAI_LN().prd_inserta_Reporte_Rai(O_T_GENM_REPORTE_RAI);

                    O_T_GENM_REPORTE_RAI.ID_REPORTE_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(Convert.ToString(result["Id_Reporte_Rai"]), VariablesWeb.AuthKey));

                    T_GEND_REPORTE_RAI_DESTI O_T_GEND_REPORTE_RAI_DESTINATARIOS = new T_GEND_REPORTE_RAI_DESTI();
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.ID_REPORTE_RAI = O_T_GENM_REPORTE_RAI.ID_REPORTE_RAI;
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.FEC_REG = Variables.FechaHoy;
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.FLG_ESTADO = true;


                    for (int i = 0; i < destinatarios.Length; i++)
                    {
                        if (string.IsNullOrEmpty(destinatarios[i]))
                            break;
                        O_T_GEND_REPORTE_RAI_DESTINATARIOS.DESTINATARIO = destinatarios[i];
                        resultDestinatario = new T_GENM_REPORTE_RAI_LN().prd_inserta_Reporte_Rai_Destinatario(O_T_GEND_REPORTE_RAI_DESTINATARIOS);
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
                else
                {
                    lista.Add("*", messagearchivo);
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
                //rpta = rpta,
                Str = "".ToString().Trim()
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaReporteRai"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta
                    ;

                //string Ruta_Documento = @"\\100600-0011\d$\DOCUMENTO_CENTROMEDICO";


                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + Archivo.FileName;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Archivo.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    nombre_archivo = "";
                    return false;
                }

                message = Ruta_Documento;
                nombre_archivo = Archivo.FileName;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombre_archivo = "";
            }
            return false;
        }


        public string ObtenerFechaTime(string fecha)
        {
            string fechaobt;
            fecha = fecha.Trim().Replace(".", "/");
            fechaobt = fecha.Replace("-", " ");

            return fechaobt;
        }


        //[UserSystemAttribute]
        public ActionResult VerReporteRai(string Index)
        {
            T_GENM_REPORTE_RAI o_GENM_REPORTE_RAI = null;

            o_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();
            o_GENM_REPORTE_RAI.XID_REPORTE_RAI = Index;
            o_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI_LN().prd_det_Reporte_Rai(o_GENM_REPORTE_RAI);

            LlenarMaestras();

            return View("ReporteRai", o_GENM_REPORTE_RAI);
        }

        public void LlenarMaestras()
        {
            ViewBag.l_T_Mae_AereaRestrictiva_Rai = new T_MAE_AREA_RESTRICTIVA_RAI_LN().prd_sel_pag_AreaRestrictiva("", 1, 500);
            ViewBag.l_T_Mae_Precategorizacion_Rai = new T_MAE_PRECATEGORIZACION_RAI_LN().prd_sel_pag_Precategorizacion("", 1, 500);
            ViewBag.l_T_Mae_TipoOcurrencia_Rai = new T_MAE_TIPO_OCURRENCIA_RAI_LN().prd_sel_pag_TipoOcurrecia("", 1, 500);
            ViewBag.l_T_Mae_FaseVuelo_Rai = new T_MAE_FASE_VUELO_RAI_LN().prd_sel_pag_FaseVuelo("", 1, 500);
        }


        public ActionResult ListarReportesRai(int page = 0, int pageSize = 10)
        {

            List<T_GENM_REPORTE_RAI> l_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI_LN().prd_pagina_reporte_rai(page, pageSize);

            pageSize = l_GENM_REPORTE_RAI.Count == 0 ? 0 : l_GENM_REPORTE_RAI[0].TotalVirtual;

            return Json(new { pageSize = pageSize, DATA = l_GENM_REPORTE_RAI }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult ListarReportesRaiDestinatario(int Id_Reporte_Rai, int page = 0, int pageSize = 10)
        {

            List<T_GEND_REPORTE_RAI_DESTI> l_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI_LN().prd_pagina_reporte_rai_Destinatario(page, pageSize, Id_Reporte_Rai);

            pageSize = l_GENM_REPORTE_RAI.Count == 0 ? 0 : l_GENM_REPORTE_RAI[0].TotalVirtual;

            return Json(new { pageSize = pageSize, DATA = l_GENM_REPORTE_RAI }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarReporte(string Str_Matricula)
        {
            string resultado = new T_GENM_AERONAVE_PA_LN().rpt_ConsultaInformacionAeronave(Str_Matricula).ToString();
            return Json(new { resultado = resultado });
        }

        [UserSystemAttribute]
        public ActionResult DatosMatricula(string xmatricula = "")
        {
            T_GENM_AERONAVE_PA o_TGENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();

            o_TGENM_AERONAVE_PA.MATRICULA = xmatricula;

            return PartialView("_DatosMatricula", o_TGENM_AERONAVE_PA);
        }

        [UserSystemAttribute]
        public ActionResult DatosEmpresa(string xpersona_juridica = "")
        {
            T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();

            o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = xpersona_juridica;

            o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridica(o_TGENM_PERSONA_JURIDICA);

            return PartialView("_DatosEmpresa", o_TGENM_PERSONA_JURIDICA);
        }


        public ActionResult ListarInspectores(string objPersonaJuridica)
        {

            List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_REPORTE_RAI_LN().prd_pagina_Inspectores(objPersonaJuridica);

            return Json(new { l_GENM_TIPO_INSPECTOR_EMP_DS = l_GENM_TIPO_INSPECTOR_EMP_DS }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListaMatricula(string Filtro)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_GENM_REPORTE_RAI_LN().prd_BuscaMatriculaRAI(Filtro);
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarReporteEmpresa(string XPERSONA_JURIDICA)
        {
            string resultado = new T_GENM_REPORTE_RAI_LN().rpt_ConsultaInformacionEmpresa(XPERSONA_JURIDICA).ToString();
            return Json(new { resultado = resultado });
        }

        public JsonResult SaveNotificacion(T_GEND_REPORTE_RAI_AERONAVE_PA objReporteRai, List<T_GEND_REPORTE_INSPECTOR_RAI> lReporteInspector)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultNoti = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (objReporteRai != null && lReporteInspector != null)
                {
                    List<T_GEND_REPORTE_INSPECTOR_RAI> LGEND_REPORTE_INSPECTOR_RAI = new List<T_GEND_REPORTE_INSPECTOR_RAI>();

                    objReporteRai.FEC_REG = Variables.FechaHoy;
                    objReporteRai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objReporteRai.FLG_ESTADO = true;

                    foreach (T_GEND_REPORTE_INSPECTOR_RAI oReporteInspector in lReporteInspector)
                    {
                        T_GEND_REPORTE_INSPECTOR_RAI objReporteInspector = new T_GEND_REPORTE_INSPECTOR_RAI();

                        objReporteInspector.ID_GIRO = Convert.ToInt32(oReporteInspector.ID_GIRO);
                        objReporteInspector.ID_HABILITACION = Convert.ToInt32(oReporteInspector.ID_HABILITACION);
                        objReporteInspector.ID_PERSONA_JURIDICA = Convert.ToInt32(oReporteInspector.ID_PERSONA_JURIDICA);
                        objReporteInspector.ID_INSPECTOR = Convert.ToInt32(CShrapEncryption.DecryptString(oReporteInspector.XID_INSPECTOR, VariablesWeb.AuthKey));
                        objReporteInspector.ID_TIPO_INSPECTOR = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(oReporteInspector.XID_TIPO_INSPECTOR, VariablesWeb.AuthKey));
                        objReporteInspector.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        LGEND_REPORTE_INSPECTOR_RAI.Add(objReporteInspector);
                    }

                    var xEleInspectorRai = new XElement("ROW",
                           from emp in LGEND_REPORTE_INSPECTOR_RAI
                           select new XElement("T_GEND_REPORTE_INSPECTOR_RAI",
                               new XElement("ID_GIRO", emp.ID_GIRO),
                               new XElement("ID_HABILITACION", emp.ID_HABILITACION),
                               new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                               new XElement("ID_INSPECTOR", emp.ID_INSPECTOR),
                               new XElement("ID_TIPO_INSPECTOR", emp.ID_TIPO_INSPECTOR),
                               new XElement("ID_USUARIO_REG", emp.ID_USUARIO_REG)
                             ));


                    result = new T_GEND_REPORTE_RAI_AERONAVE_PA_LN().prd_Inserta_Notificacion_Rai(objReporteRai, xEleInspectorRai);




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
        public ActionResult VerDetailRai(string Index = "")
        {

            T_GENM_REPORTE_RAI o_TGENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();

            o_TGENM_REPORTE_RAI.XID_REPORTE_RAI = Index;
            o_TGENM_REPORTE_RAI = new T_GENM_REPORTE_RAI_LN().prd_detail_Reporte_Rai(o_TGENM_REPORTE_RAI);
            return PartialView("_DetailRai", o_TGENM_REPORTE_RAI);
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarNotificaciones(string In_Id_Usuario)
        {
            string resultado = "";
            if (In_Id_Usuario.ToString().Trim().Length == 0 || Session["AuthAccount"] == null)
            {
                Session["oT_Genm_Personal"] = null;
                Session["AuthAccount"] = null;
                resultado = "<li><a href='#'>Sin Notificaciones</a></li>||||false";
                RedirectToAction("Index", "Login");
            }
            else
            {
                resultado = new T_GENM_REPORTE_RAI_LN().rpt_ConsultaNotificaciones(In_Id_Usuario).ToString();
            }


            return Json(new { resultado = resultado });
        }

        [UserSystemAttribute]
        public ActionResult DetailReporteRai(string xid_reporte_Rai = "", string xid_notificacion = "")
        {
            T_GENM_REPORTE_RAI o_TGENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();
            T_GENM_NOTIFICACION_SIIDGAC o_T_GENM_NOTIFICACION_SIIDGAC = new T_GENM_NOTIFICACION_SIIDGAC();

            o_T_GENM_NOTIFICACION_SIIDGAC.XID_DEPENDENCIA = xid_reporte_Rai;
            o_T_GENM_NOTIFICACION_SIIDGAC.ID_USUARIO_NOTIFICACION = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            o_T_GENM_NOTIFICACION_SIIDGAC = new T_GENM_NOTIFICACION_SIIDGAC_LN().prd_det_notificacion(o_T_GENM_NOTIFICACION_SIIDGAC);

            o_TGENM_REPORTE_RAI.XID_REPORTE_RAI = xid_reporte_Rai;
            o_TGENM_REPORTE_RAI = new T_GENM_REPORTE_RAI_LN().prd_detail_Reporte_Rai(o_TGENM_REPORTE_RAI);
            o_TGENM_REPORTE_RAI.XID_NOTIFICACION = xid_notificacion;
            o_TGENM_REPORTE_RAI.FLG_RECEPCION = o_T_GENM_NOTIFICACION_SIIDGAC.FLG_RECEPCION;

            o_TGENM_REPORTE_RAI.l_GENM_CONTACTO = new T_GENM_CONTACTO_LN().prd_pagina_Contacto(o_TGENM_REPORTE_RAI.XID_PERSONA_JURIDICA, "", "", 1, 9999);

            if (o_TGENM_REPORTE_RAI.XID_AERONAVE_PA.ToString().Trim().Length > 0)
            {
                o_TGENM_REPORTE_RAI.o_BEConsultaInfoAeronavePA = new T_GENM_AERONAVE_PA_LN().prdConsultaHInformacionAeronave(o_TGENM_REPORTE_RAI.XID_AERONAVE_PA);
            }

            return View("DetailReportesRai", o_TGENM_REPORTE_RAI);
        }

        public JsonResult RecepcionarNotificacion(T_GENM_NOTIFICACION_SIIDGAC obj_Notificacion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                obj_Notificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj_Notificacion.FEC_ACT = DateTime.Now;
                obj_Notificacion.FEC_RECEPCION = DateTime.Now;

                result = new T_GENM_REPORTE_RAI_LN().prd_Recepciona_Rai(obj_Notificacion);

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


        [UserSystemAttribute]
        public ActionResult DownloadRai(string xid_reporte_rai)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta_notificacion = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaReporteRai"];

            var o_Documento = new T_GENM_REPORTE_RAI();
            o_Documento.XID_REPORTE_RAI = xid_reporte_rai;
            o_Documento = new T_GENM_REPORTE_RAI_LN().prd_det_Reporte_Rai(o_Documento);

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta_notificacion
                + @"\" + o_Documento.NOMBRE_ARCHIVO;

            byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=" + o_Documento.NOMBRE_ARCHIVO);

            return File(Ruta_Documento, "text/plain");

        }

        public JsonResult FileDataOld2(HttpPostedFileBase DOCUMENTO_ADJUNTO)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultDestinatario = new Dictionary<string, object>();


            try
            {
                string messagearchivo = "";
                string nombre_archivo = "";
                if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, out messagearchivo, out nombre_archivo))
                {
                    string Linea_Blanco;
                    string repositorio_texto;
                    string fileName = messagearchivo;
                    FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                    StreamReader streamReader = new StreamReader(stream, System.Text.Encoding.UTF7);

                    T_GENM_REPORTE_RAI O_T_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();

                    O_T_GENM_REPORTE_RAI.NOMBRE_ARCHIVO = nombre_archivo;
                    Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.HORA_EXPORTACION = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    Linea_Blanco = streamReader.ReadLine();
                    Linea_Blanco = streamReader.ReadLine();

                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.HORA_REGISTRO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.UBICACION_REGISTRO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.CODIGO_ERROR = Convert.ToInt32(repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, 2).Trim());
                    Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.IPM = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.REMITENTE = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    Linea_Blanco = streamReader.ReadLine();

                    //string[] destinatarios = new string[13];
                    string[] destinatarios = new string[100];

                    for (int i = 0; i < 100; i++)
                    {
                        string Destinatario_Primario = streamReader.ReadLine().ToString();
                        if (Destinatario_Primario.IndexOf("$") == -1)
                            break;
                        destinatarios[i] = Destinatario_Primario;
                    }

                    //Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.PRI = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.FT = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    Linea_Blanco = streamReader.ReadLine();

                    ParseRemainingFields(streamReader, O_T_GENM_REPORTE_RAI);



                    O_T_GENM_REPORTE_RAI.FEC_REG = Variables.FechaHoy;
                    O_T_GENM_REPORTE_RAI.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    O_T_GENM_REPORTE_RAI.FLG_ESTADO = true;

                    result = new T_GENM_REPORTE_RAI_LN().prd_inserta_Reporte_Rai(O_T_GENM_REPORTE_RAI);

                    O_T_GENM_REPORTE_RAI.ID_REPORTE_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(Convert.ToString(result["Id_Reporte_Rai"]), VariablesWeb.AuthKey));

                    T_GEND_REPORTE_RAI_DESTI O_T_GEND_REPORTE_RAI_DESTINATARIOS = new T_GEND_REPORTE_RAI_DESTI();
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.ID_REPORTE_RAI = O_T_GENM_REPORTE_RAI.ID_REPORTE_RAI;
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.FEC_REG = Variables.FechaHoy;
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.FLG_ESTADO = true;


                    for (int i = 0; i < destinatarios.Length; i++)
                    {
                        if (string.IsNullOrEmpty(destinatarios[i]))
                            break;
                        O_T_GEND_REPORTE_RAI_DESTINATARIOS.DESTINATARIO = destinatarios[i];
                        resultDestinatario = new T_GENM_REPORTE_RAI_LN().prd_inserta_Reporte_Rai_Destinatario(O_T_GEND_REPORTE_RAI_DESTINATARIOS);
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
                else
                {
                    lista.Add("*", messagearchivo);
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
                //rpta = rpta,
                Str = "".ToString().Trim()
            }, JsonRequestBehavior.AllowGet);
        }

        private void ParseRemainingFields(StreamReader streamReader, T_GENM_REPORTE_RAI reporte)
        {
            StringBuilder sec_operador = new StringBuilder();
            StringBuilder sec_tipo_aeronave = new StringBuilder();
            StringBuilder sec_matricula = new StringBuilder();
            StringBuilder sec_numero_vuelo = new StringBuilder();
            StringBuilder sec_piloto_mando = new StringBuilder();
            StringBuilder sec_personas_bordo = new StringBuilder();
            StringBuilder sec_ruta = new StringBuilder();
            StringBuilder sec_descripcion_evento = new StringBuilder();
            StringBuilder sec_informacion_adicional = new StringBuilder();
            StringBuilder sec_hora_fecha_evento = new StringBuilder();
            string currentSection = "";

            string line;
            while ((line = streamReader.ReadLine()) != null)
            {
                if (line.StartsWith("1.-"))
                {
                    currentSection = "OPERADOR";
                    reporte.OPERADOR_AERONAVE = ParseLineValue(line);
                }
                else if (line.StartsWith("2.-"))
                {
                    currentSection = "TIPO_AERONAVE";
                    reporte.TIPO_AERONAVE = ParseLineValue(line);
                }
                else if (line.StartsWith("3.-"))
                {
                    currentSection = "MATRICULA";
                    reporte.MATRICULA = ParseLineValue(line);
                }
                else if (line.StartsWith("4.-"))
                {
                    currentSection = "NUMERO_VUELO";
                    reporte.NUMERO_VUELO = ParseLineValue(line);
                }
                else if (line.StartsWith("5.-"))
                {
                    currentSection = "PILOTO_MANDO";
                    reporte.PILOTO_MANDO = ParseLineValue(line);
                }
                else if (line.StartsWith("6.-"))
                {
                    currentSection = "PERSONAS_BORDO";
                    reporte.PERSONAS_BORDO = ParseLineValue(line);
                }
                else if (line.StartsWith("7.-"))
                {
                    currentSection = "PROCEDENCIA_RUTA";
                    reporte.RUTA = ParseLineValue(line);
                }
                else if (line.StartsWith("8.-"))
                {
                    currentSection = "DESCRIPCION_EVENTO";
                    reporte.DESCRIPCION_EVENTO = ParseLineValue(line);
                }
                else if (line.StartsWith("9.-"))
                {
                    currentSection = "INFORMACION_ADICIONAL";
                    reporte.INFORMACION_ADICIONAL = ParseLineValue(line);
                }
                else if (line.StartsWith("10.-"))
                {
                    currentSection = "HORA_FECHA_EVENTO";
                    reporte.HORA_FECHA_EVENTO = ParseLineValue(line);
                }
                else if (line.StartsWith("11.-"))
                {
                    currentSection = "NOMBRE_APELLIDO_MENSAJE";

                    if (line.Contains(":"))
                    {
                        reporte.NOMBRE_APELLIDO_MENSAJE = ParseLineValue(line);
                    }

                }
                else if (line.StartsWith("12.-"))
                {
                    currentSection = "NOMBRE_APELLIDO_EVENTO";

                    if (line.Contains(":"))
                    {
                        reporte.NOMBRE_APELLIDO_EVENTO = ParseLineValue(line);
                    }
                }
                else if (line.StartsWith("13.-"))
                {
                    currentSection = "NOMBRE_SUPERVISOR";

                    if (line.Contains(":"))
                    {
                        reporte.NOMBRE_SUPERVISOR = ParseLineValue(line);
                    }
                }
                else
                {
                    if (currentSection == "OPERADOR")
                    {
                        sec_operador.Append(" " + line.Trim());
                    }
                    else if (currentSection == "TIPO_AERONAVE")
                    {
                        sec_tipo_aeronave.Append(" " + line.Trim());
                    }
                    else if (currentSection == "MATRICULA")
                    {
                        sec_matricula.Append(" " + line.Trim());
                    }
                    else if (currentSection == "NUMERO_VUELO")
                    {
                        sec_numero_vuelo.Append(" " + line.Trim());
                    }
                    else if (currentSection == "PILOTO_MANDO")
                    {
                        sec_piloto_mando.Append(" " + line.Trim());
                    }
                    else if (currentSection == "PERSONAS_BORDO")
                    {
                        sec_personas_bordo.Append(" " + line.Trim());
                    }
                    else if (currentSection == "PROCEDENCIA_RUTA")
                    {
                        sec_ruta.Append(" " + line.Trim());
                    }
                    else if (currentSection == "DESCRIPCION_EVENTO")
                    {
                        reporte.DESCRIPCION_EVENTO += " " + line.Trim();
                    }
                    else if (currentSection == "INFORMACION_ADICIONAL")
                    {
                        sec_informacion_adicional.Append(" " + line.Trim());
                    }
                    else if (currentSection == "HORA_FECHA_EVENTO")
                    {
                        sec_hora_fecha_evento.Append(" " + line.Trim());
                    }
                    else if (currentSection == "NOMBRE_APELLIDO_MENSAJE")
                    {
                        if (line.Contains(":"))
                        {
                            reporte.NOMBRE_APELLIDO_MENSAJE = ParseLineValue(line);
                        }

                    }
                    else if (currentSection == "NOMBRE_APELLIDO_EVENTO")
                    {
                        if (line.Contains(":"))
                        {
                            reporte.NOMBRE_APELLIDO_EVENTO = ParseLineValue(line);
                        }

                    }
                    else if (currentSection == "NOMBRE_SUPERVISOR")
                    {
                        if (line.Contains(":"))
                        {
                            reporte.NOMBRE_SUPERVISOR = ParseLineValue(line);
                        }
                        else
                        {
                            reporte.NOMBRE_SUPERVISOR = line.Trim();
                        }
                    }
                }
            }

            // Asignación de valores acumulados a las propiedades del objeto T_GENM_REPORTE_RAI
            reporte.OPERADOR_AERONAVE = sec_operador.ToString().Trim().Equals(string.Empty) ? reporte.OPERADOR_AERONAVE : sec_operador.ToString().Trim();
            reporte.TIPO_AERONAVE = sec_tipo_aeronave.ToString().Trim().Equals(string.Empty) ? reporte.TIPO_AERONAVE : sec_tipo_aeronave.ToString().Trim();
            reporte.MATRICULA = sec_matricula.ToString().Trim().Equals(string.Empty) ? reporte.MATRICULA : sec_matricula.ToString().Trim();
            reporte.NUMERO_VUELO = sec_numero_vuelo.ToString().Trim().Equals(string.Empty) ? reporte.NUMERO_VUELO : sec_numero_vuelo.ToString().Trim();
            reporte.PILOTO_MANDO = sec_piloto_mando.ToString().Trim().Equals(string.Empty) ? reporte.PILOTO_MANDO : sec_piloto_mando.ToString().Trim();
            reporte.PERSONAS_BORDO = sec_personas_bordo.ToString().Trim().Equals(string.Empty) ? reporte.PERSONAS_BORDO : sec_personas_bordo.ToString().Trim();
            reporte.RUTA = sec_ruta.ToString().Trim().Equals(string.Empty) ? reporte.RUTA : sec_ruta.ToString().Trim();
            reporte.DESCRIPCION_EVENTO = sec_descripcion_evento.ToString().Trim().Equals(string.Empty) ? reporte.DESCRIPCION_EVENTO : sec_descripcion_evento.ToString().Trim();
            reporte.INFORMACION_ADICIONAL = sec_informacion_adicional.ToString().Trim().Equals(string.Empty) ? reporte.INFORMACION_ADICIONAL : sec_informacion_adicional.ToString().Trim();
            reporte.HORA_FECHA_EVENTO = sec_hora_fecha_evento.ToString().Trim().Equals(string.Empty) ? reporte.HORA_FECHA_EVENTO : sec_hora_fecha_evento.ToString().Trim();

        }

        private string ParseLineValue(string line)
        {
            // Esta función obtiene el valor después de los dos puntos (:) en la línea
            // y lo devuelve sin espacios adicionales al inicio o al final.
            int index = line.IndexOf(":");
            if (index != -1)
            {
                return line.Substring(index + 1).Trim();
            }
            return "";
        }

        public JsonResult FileData(HttpPostedFileBase DOCUMENTO_ADJUNTO)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultDestinatario = new Dictionary<string, object>();
            Dictionary<string, string> errores = new Dictionary<string, string>();


            try
            {
                string messagearchivo = "";
                string nombre_archivo = "";
                if (SaveArchivoFisico(DOCUMENTO_ADJUNTO, out messagearchivo, out nombre_archivo))
                {
                    string Linea_Blanco;
                    string repositorio_texto;
                    string fileName = messagearchivo;
                    FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                    StreamReader streamReader = new StreamReader(stream, System.Text.Encoding.UTF7);

                    T_GENM_REPORTE_RAI O_T_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();

                    O_T_GENM_REPORTE_RAI.NOMBRE_ARCHIVO = nombre_archivo;
                    Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.HORA_EXPORTACION = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    Linea_Blanco = streamReader.ReadLine();
                    Linea_Blanco = streamReader.ReadLine();

                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.HORA_REGISTRO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.UBICACION_REGISTRO = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.CODIGO_ERROR = Convert.ToInt32(repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, 2).Trim());
                    Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.IPM = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.REMITENTE = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    Linea_Blanco = streamReader.ReadLine();

                    //string[] destinatarios = new string[13];
                    string[] destinatarios = new string[100];

                    for (int i = 0; i < 100; i++)
                    {
                        string Destinatario_Primario = streamReader.ReadLine().ToString();
                        if (Destinatario_Primario.IndexOf("$") == -1)
                            break;
                        destinatarios[i] = Destinatario_Primario;
                    }

                    //Linea_Blanco = streamReader.ReadLine();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.PRI = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    repositorio_texto = streamReader.ReadLine();
                    O_T_GENM_REPORTE_RAI.FT = repositorio_texto.Substring(repositorio_texto.IndexOf(":") + 1, repositorio_texto.Length - repositorio_texto.IndexOf(":") - 1).Trim();
                    Linea_Blanco = streamReader.ReadLine();

                    ParseRemainingFields(streamReader, O_T_GENM_REPORTE_RAI);

                    ValidadorFormatoRAI validador = new ValidadorFormatoRAI();




                    // Validar cada campo extraído de O_T_GENM_REPORTE_RAI
                    if (!validador.ValidarOperador(O_T_GENM_REPORTE_RAI.OPERADOR_AERONAVE))
                    {
                        errores.Add("OPERADOR_AERONAVE", "Formato incorrecto para el Operador. ^(" + O_T_GENM_REPORTE_RAI.OPERADOR_AERONAVE + ")^");
                    }
                    if (!validador.ValidarTipoAeronave(O_T_GENM_REPORTE_RAI.TIPO_AERONAVE))
                    {
                        errores.Add("TIPO_AERONAVE", "Formato incorrecto para el Tipo de Aeronave. ^(" + O_T_GENM_REPORTE_RAI.TIPO_AERONAVE + ")^");
                    }
                    if (!validador.ValidarMatricula(O_T_GENM_REPORTE_RAI.MATRICULA))
                    {
                        errores.Add("MATRICULA", "Formato incorrecto para la Matrícula. ^(" + O_T_GENM_REPORTE_RAI.MATRICULA + ")^");
                    }
                    if (!validador.ValidarNumeroVuelo(O_T_GENM_REPORTE_RAI.NUMERO_VUELO))
                    {
                        errores.Add("NUMERO_VUELO", "Formato incorrecto para el Número de Vuelo. ^(" + O_T_GENM_REPORTE_RAI.NUMERO_VUELO + ")^");
                    }
                    if (!validador.ValidarPiloto(O_T_GENM_REPORTE_RAI.PILOTO_MANDO))
                    {
                        errores.Add("PILOTO_MANDO", "Formato incorrecto para el Piloto al Mando. ^(" + O_T_GENM_REPORTE_RAI.PILOTO_MANDO + ")^");
                    }
                    if (!validador.ValidarPersonasABordo(O_T_GENM_REPORTE_RAI.PERSONAS_BORDO))
                    {
                        errores.Add("PERSONAS_BORDO", "Formato incorrecto para la cantidad de Personas a Bordo. ^(" + O_T_GENM_REPORTE_RAI.PERSONAS_BORDO + ")^");
                    }
                    if (!validador.ValidarProcedenciaRutaDestino(O_T_GENM_REPORTE_RAI.RUTA))
                    {
                        errores.Add("RUTA", "Formato incorrecto para Procedencia/Ruta/Destino. ^(" + O_T_GENM_REPORTE_RAI.RUTA + ")^");
                    }
                    if (!validador.ValidarDescripcionEvento(O_T_GENM_REPORTE_RAI.DESCRIPCION_EVENTO))
                    {
                        errores.Add("DESCRIPCION_EVENTO", "La Descripción del Evento excede los 500 caracteres. ^(" + O_T_GENM_REPORTE_RAI.DESCRIPCION_EVENTO + ")^");
                    }
                    if (!validador.ValidarInformacionAdicional(O_T_GENM_REPORTE_RAI.INFORMACION_ADICIONAL))
                    {
                        errores.Add("INFORMACION_ADICIONAL", "La Información Adicional excede los 500 caracteres. ^(" + O_T_GENM_REPORTE_RAI.INFORMACION_ADICIONAL + ")^");
                    }
                    if (!validador.ValidarHoraYFechaEvento(O_T_GENM_REPORTE_RAI.HORA_FECHA_EVENTO))
                    {
                        errores.Add("HORA_FECHA_EVENTO", "Formato incorrecto para la Hora y Fecha del Evento. ^(" + O_T_GENM_REPORTE_RAI.HORA_FECHA_EVENTO + ")^");
                    }
                    if (!validador.ValidarPersonal(O_T_GENM_REPORTE_RAI.NOMBRE_APELLIDO_MENSAJE))
                    {
                        errores.Add("NOMBRE_APELLIDO_MENSAJE", "Formato incorrecto para el Personal ATS. ^(" + O_T_GENM_REPORTE_RAI.NOMBRE_APELLIDO_MENSAJE + ")^");
                    }
                    if (!validador.ValidarPersonal(O_T_GENM_REPORTE_RAI.NOMBRE_APELLIDO_EVENTO))
                    {
                        errores.Add("NOMBRE_APELLIDO_EVENTO", "Formato incorrecto para el Personal ATS que ocupaba posición donde ocurrió el evento. ^(" + O_T_GENM_REPORTE_RAI.NOMBRE_APELLIDO_EVENTO + ")^");
                    }
                    if (!validador.ValidarPersonal(O_T_GENM_REPORTE_RAI.NOMBRE_SUPERVISOR))
                    {
                        errores.Add("NOMBRE_SUPERVISOR", "Formato incorrecto para el Supervisor / Jefe de turno. ^(" + O_T_GENM_REPORTE_RAI.NOMBRE_SUPERVISOR + ")^");
                    }


                    O_T_GENM_REPORTE_RAI.FEC_REG = Variables.FechaHoy;
                    O_T_GENM_REPORTE_RAI.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    O_T_GENM_REPORTE_RAI.FLG_ESTADO = true;

                    result = new T_GENM_REPORTE_RAI_LN().prd_inserta_Reporte_Rai(O_T_GENM_REPORTE_RAI);

                    O_T_GENM_REPORTE_RAI.ID_REPORTE_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(Convert.ToString(result["Id_Reporte_Rai"]), VariablesWeb.AuthKey));

                    T_GEND_REPORTE_RAI_DESTI O_T_GEND_REPORTE_RAI_DESTINATARIOS = new T_GEND_REPORTE_RAI_DESTI();
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.ID_REPORTE_RAI = O_T_GENM_REPORTE_RAI.ID_REPORTE_RAI;
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.FEC_REG = Variables.FechaHoy;
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    O_T_GEND_REPORTE_RAI_DESTINATARIOS.FLG_ESTADO = true;


                    for (int i = 0; i < destinatarios.Length; i++)
                    {
                        if (string.IsNullOrEmpty(destinatarios[i]))
                            break;
                        O_T_GEND_REPORTE_RAI_DESTINATARIOS.DESTINATARIO = destinatarios[i];
                        resultDestinatario = new T_GENM_REPORTE_RAI_LN().prd_inserta_Reporte_Rai_Destinatario(O_T_GEND_REPORTE_RAI_DESTINATARIOS);
                    }

                    if (errores.Count > 0)
                    {

                        foreach (var error in errores)
                        {
                            T_GEND_MENSAJE_ERROR_RAI o_Data = new T_GEND_MENSAJE_ERROR_RAI();
                            o_Data.ID_REPORTE_RAI = O_T_GENM_REPORTE_RAI.ID_REPORTE_RAI;
                            o_Data.CAMPO = error.Key;
                            o_Data.MENSAJE_ERROR = error.Value.Replace("^", "");
                            o_Data.FEC_REG = Variables.FechaHoy;
                            o_Data.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Data.FLG_ESTADO = true;

                            result = new T_GEND_MENSAJE_ERROR_RAI_LN().prd_inserta_mensaje_error_rai(o_Data);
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


                }
                else
                {
                    lista.Add("*", messagearchivo);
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

            lista.Add("*", errores);
            return Json(new
            {
                rpta = true,
                errores = lista
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult IndexTrasladar()
        {
            return View();
        }

        public ActionResult ListarTrasladarRai(int page = 0, int pageSize = 10)
        {

            int Id_CT = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<T_GENM_REPORTE_RAI> l_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI_LN().sp_pagina_traslado_rai(Id_CT, page, pageSize);

            pageSize = l_GENM_REPORTE_RAI.Count == 0 ? 0 : l_GENM_REPORTE_RAI[0].TotalVirtual;

            return Json(new { pageSize = pageSize, DATA = l_GENM_REPORTE_RAI }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SeguimientoRai(string Index)
        {
            T_GEND_TRASLADAR_RAI o_Data = new T_GEND_TRASLADAR_RAI();
            o_Data.XID_REPORTE_RAI = Index;

            return PartialView("SeguimientoRai", o_Data);
        }

        public ActionResult SeguimientoReportesRai(string Index)
        {
            int Id_Reporte_Rai = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

            List<T_GEND_TRASLADAR_RAI> l_GEND_TRASLADAR_RAI = new T_GEND_TRASLADAR_RAI_LN().prd_get_pasos_rai(Id_Reporte_Rai);

            int pageSize = l_GEND_TRASLADAR_RAI.Count == 0 ? 0 : l_GEND_TRASLADAR_RAI.Count;

            return Json(new { pageSize = pageSize, DATA = l_GEND_TRASLADAR_RAI }, JsonRequestBehavior.AllowGet);
        }



    }
}
