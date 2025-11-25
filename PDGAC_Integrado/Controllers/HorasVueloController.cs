using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LinqToExcel;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class HorasVueloController : baseController
    {
        public ActionResult IndexTecnico()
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

        public ActionResult Index()
        {
            if (!String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_tipo_aeronave_persona_juridica(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA);

                o_GENM_HORA.RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
                o_GENM_HORA.FLAG_USUARIO_INTERNO = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

                return View(o_GENM_HORA);
            }
            else
            {
                return HttpNotFound();
            }
        }

        
        public ActionResult ListaTipoAeronave(int ID_PERSONA_JURIDICA = 0)
        {
            List<T_MAE_TIPO_AERONAVE_MODELO> l_MAE_TIPO_AERONAVE_MODELO = new T_GENM_HORA_LN().prd_tipo_aeronave(ID_PERSONA_JURIDICA);

            return Json(l_MAE_TIPO_AERONAVE_MODELO, JsonRequestBehavior.AllowGet);
        }

        
        public ActionResult ListaTipoTripulacion(int ID_TIPO_AERONAVE_MODELO = 0)
        {
            List<T_MAE_TRIPULACION> l_MAE_TIPO_TRIPULACION = new T_GENM_HORA_LN().prd_tipo_tripulacion(ID_TIPO_AERONAVE_MODELO);

            return Json(l_MAE_TIPO_TRIPULACION, JsonRequestBehavior.AllowGet);
        }

        
        public ActionResult Listahora(int ID_TIPO_AERONAVE_MODELO, int ID_TRIPULACION, int ID_ANO, int ID_MES, string ID_ANO_input)
        {
            int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

            List<T_GENM_HORA> l_GENM_HORA = new T_GENM_HORA_LN().prd_hora(ID_PERSONA_JURIDICA, ID_TIPO_AERONAVE_MODELO, ID_TRIPULACION, ID_ANO, ID_MES);

            ViewBag.CONSULTA_HORAS_VUELO = new
            {
                ID_TIPO_AERONAVE_MODELO = ID_TIPO_AERONAVE_MODELO,
                ID_TRIPULACION = ID_TRIPULACION,
                ID_ANO = ID_ANO,
                ID_MES = ID_MES,
                DESC_ANO = ID_ANO_input
            };

            return PartialView(l_GENM_HORA);
        }

        
        public ActionResult RegistroHorasVuelo(int ID_TIPO_AERONAVE_MODELO, int ID_TRIPULACION, int ID_ANO, int ID_MES, int DESC_ANO)
        {
            int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
            DateTime FEC_REGIS = new DateTime(DESC_ANO, ID_MES, 1);

            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_personal_tripu_periodo(ID_TIPO_AERONAVE_MODELO, ID_PERSONA_JURIDICA, ID_TRIPULACION, FEC_REGIS);
            o_GENM_HORA.ID_TIPO_AERONAVE_MODELO = ID_TIPO_AERONAVE_MODELO;
            o_GENM_HORA.ID_TRIPULACION = ID_TRIPULACION;
            o_GENM_HORA.ID_ANO = ID_ANO;
            o_GENM_HORA.ID_MES = ID_MES;
            o_GENM_HORA.DESC_ANO = DESC_ANO.ToString();
            o_GENM_HORA.ID_PERSONA_JURIDICA = ID_PERSONA_JURIDICA;

            return PartialView(o_GENM_HORA);
        }

        private T_GENM_HORA CargaCombos()
        {
            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
            o_GENM_HORA.l_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano().Where(a => Int32.Parse(a.DESCRIPCION) <= DateTime.Now.Year).OrderByDescending(a => Int32.Parse(a.DESCRIPCION)).ToList();
            o_GENM_HORA.l_MAE_MES = new T_MAE_MES_LN().prd_select_mes();
            o_GENM_HORA.RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
            o_GENM_HORA.FLAG_USUARIO_INTERNO = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            o_GENM_HORA.ID_MES = Variables.FechaHoy.AddMonths(-1).Month;

            return o_GENM_HORA;
        }

        
        public ActionResult CargaHorasVuelo()
        {
            if (!String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                T_GENM_HORA o_GENM_HORA = CargaCombos();

                return View(o_GENM_HORA);
            }
            else
            {
                return HttpNotFound();
            }
        }

        
        public bool BorrarDocumento(string RutaDocumento)
        {
            try
            {
                System.IO.File.Delete(RutaDocumento);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        
        private bool GuardarDocumento(HttpPostedFileBase Archivo, DateTime FEC_REG, out string message)
        {
            try
            {
                string ID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaHorasVuelo"];
                string RutaDocumento = @"\\" + server
                    + @"\" + carpeta
                    + @"\" + ID_PERSONA_JURIDICA;

                if (!System.IO.Directory.Exists(RutaDocumento))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumento);
                }

                string extension = Path.GetExtension(Archivo.FileName);

                RutaDocumento = RutaDocumento + @"\" + FEC_REG.ToString("dd-MM-yyyy") + extension;

                Archivo.SaveAs(RutaDocumento);

                message = RutaDocumento;

                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return false;
        }

        private void ValidarCargaHorasVuelo(HttpPostedFileBase XLS_HORA_EMP, T_GENM_HORA o_GENM_HORA)
         {
            ModelState.Clear();

            if (XLS_HORA_EMP == null || XLS_HORA_EMP.ContentLength <= 0)
            {
                ModelState.AddModelError("XLS_HORA_EMP", "El campo Archivo es obligatorio.");
            }
            if (o_GENM_HORA.ID_ANO == 0)
            {
                ModelState.AddModelError("ID_ANO", "El campo Año es obligatorio.");
            }
            if (o_GENM_HORA.ID_MES == 0)
            {
                ModelState.AddModelError("ID_MES", "El campo Mes es obligatorio.");
            }
        }

        [HttpPost]
        public ActionResult AntiguoCargaHorasVuelo(HttpPostedFileBase XLS_HORA_EMP, T_GENM_HORA o_GENM_HORA, string ID_ANO_input = "")
        {
            ValidarCargaHorasVuelo(XLS_HORA_EMP, o_GENM_HORA);

            int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

            Dictionary<string, object> Errores = new Dictionary<string, object>();
            Dictionary<string, object> Excluidos = new Dictionary<string, object>();
            Dictionary<string, object> Mensajes = new Dictionary<string, object>();

            string RutaDocumento = "";

            if (ModelState.IsValid)
            {
                DateTime FEC_REGIS = new DateTime(Convert.ToInt32(ID_ANO_input), o_GENM_HORA.ID_MES, 1);
                bool ok = GuardarDocumento(XLS_HORA_EMP, FEC_REGIS, out RutaDocumento);

                if (ok)
                {
                    var l_GENM_HORA = new List<T_GENM_HORA>();
                    int TOTALH = 0;
                    int TOTALM = 0;

                    try
                    {
                        var Archivo = new ExcelQueryFactory(RutaDocumento);
                        var Hoja = Archivo.WorksheetNoHeader("REGISTROS");

                        int NumCol = ObtenerNumColWorksheet(Hoja) - 1;
                        int NumFil = 0;

                        foreach (var data in Hoja)
                        {
                            try
                            {
                                TOTALH = ExtraerHora(data[NumCol]);
                                TOTALM = ExtraerMin(data[NumCol]);

                                ++NumFil;

                                if (String.IsNullOrEmpty(data[0]) || Convert.ToInt32(data[0]) == 0)
                                {
                                    Excluidos.Add(NumFil.ToString(), "Fila excluida " + NumFil + ": Personal Aeronautico sin COD_PER."); 
                                    continue;
                                }

                                if (TOTALH + TOTALM == 0)
                                {
                                    Excluidos.Add(NumFil.ToString(), "Fila excluida " + NumFil + ": Total Horas Vuelo 0:00."); 
                                    continue;
                                }

                                T_GENM_HORA o_HORA = new T_GENM_HORA();

                                o_HORA.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(data[0]);
                                o_HORA.FEC_REGIS = Convert.ToDateTime(data[1]);
                                o_HORA.ID_PERSONA_JURIDICA = Convert.ToInt32(data[2]);
                                o_HORA.ID_TIPO_AERONAVE_MODELO = Convert.ToInt32(data[3]);
                                o_HORA.ID_TRIPULACION = Convert.ToInt32(data[4]);
                                o_HORA.HORAH    = ExtraerHora(data[5]);
                                o_HORA.HORAM    = ExtraerMin(data[5]);
                                o_HORA.IFRH     = ExtraerHora(data[6]);
                                o_HORA.IFRM     = ExtraerMin(data[6]);
                                o_HORA.NOCTH    = ExtraerHora(data[7]);
                                o_HORA.NOCTM    = ExtraerMin(data[7]);
                                o_HORA.DIURH    = ExtraerHora(data[8]);
                                o_HORA.DIURM    = ExtraerMin(data[8]);
                                o_HORA.INSTRUH  = ExtraerHora(data[9]);
                                o_HORA.INSTRUM  = ExtraerMin(data[9]);
                                o_HORA.INTERH   = ExtraerHora(data[10]);
                                o_HORA.INTERM   = ExtraerMin(data[10]);
                                o_HORA.REFORH   = (NumCol == 12) ? ExtraerHora(data[11]) : 0;
                                o_HORA.REFORM   = (NumCol == 12) ? ExtraerMin(data[11]) : 0;

                                Dictionary<string, object> result = ValidaRegistroHorasVuelo(o_HORA, FEC_REGIS, ID_PERSONA_JURIDICA);

                                if (!Convert.ToBoolean(result["flag"]))
                                {
                                    Excluidos.Add(NumFil.ToString(), "Error fila " + NumFil + ": " + result["message"].ToString());
                                }
                                else
                                {
                                    l_GENM_HORA.Add(o_HORA);
                                }
                            }
                            catch (ArgumentException)
                            {
                                Errores.Add(NumFil.ToString(), "El Formato del Archivo es Incorrecto.");

                                break;
                            }
                            catch (FormatoHoraException ex)
                            {
                                Excluidos.Add(NumFil.ToString(), "Fila excluida " + NumFil + ": " + ex.Message);
                            }
                            catch (Exception ex)
                            {
                                Errores.Add(NumFil.ToString(), "Error fila " + NumFil + ": " + ex.Message);
                            }
                        }
                    }
                    catch(DataException)
                    {
                        Errores.Add("Error", "El Nombre del Worksheet es Incorrecto.");
                    }
                    catch (NumeroFilasException)
                    {
                        Errores.Add("Error", "El Worksheet esta Vacio.");
                    }
                    catch (NumeroColumnasException)
                    {
                        Errores.Add("Error", "El Nº de Columnas del Worksheet es Incorrecto.");
                    }
                    catch (Exception)
                    {
                        Errores.Add("Error", "El Formato del Archivo es Incorrecto.");
                    }

                    if (Errores.Count > 0)
                    {
                        BorrarDocumento(RutaDocumento);

                        ViewBag.ErroresCargaHorasVuelo = Errores;
                    }
                    else
                    {
                        // insertamos el registro
                        var NumRow = 0;
                        try
                        {

                            foreach (var item in l_GENM_HORA)
                            {
                                ++NumRow;

                                item.FEC_REG = Variables.FechaHoy;
                                item.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                item.FLG_PARTE_MENSUAL = true;

                                Dictionary<string, object> result = new T_GENM_HORA_LN().prd_insertar_hora(item);

                                Mensajes.Add(NumRow.ToString(), NumRow + "*" + result["message"].ToString());
                            }

                            ViewBag.MensajesCargaHorasVuelo = Mensajes;

                            if (Excluidos.Any())
                            {
                                ViewBag.ExcluidosCargaHorasVuelo = Excluidos;
                            }
                        }
                        catch (Exception ex)
                        {
                            BorrarDocumento(RutaDocumento);

                            Errores.Add(NumRow.ToString(), "Error fila " + NumRow + ": " + ex.Message);

                            ViewBag.ErroresCargaHorasVuelo = Errores;
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("Archivo", RutaDocumento);
                }
            }

            var t_GENM_HORA = CargaCombos();
            t_GENM_HORA.ID_MES = o_GENM_HORA.ID_MES;

            return View(t_GENM_HORA);
        }

        
        [HttpPost]
        public ActionResult CargaHorasVuelo(HttpPostedFileBase TXT_HORA_EMP, T_GENM_HORA o_GENM_HORA, string ID_ANO_input = "")
        {
            ValidarCargaHorasVuelo(TXT_HORA_EMP, o_GENM_HORA);

            int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

            Dictionary<string, object> Errores = new Dictionary<string, object>();
            Dictionary<string, object> Excluidos = new Dictionary<string, object>();
            Dictionary<string, object> Mensajes = new Dictionary<string, object>();
            Dictionary<string, object> Registros = new Dictionary<string, object>();

            string RutaDocumento = "";

            if (ModelState.IsValid)
            {
                DateTime FEC_REGIS = new DateTime(Convert.ToInt32(ID_ANO_input), o_GENM_HORA.ID_MES, 1);
                bool ok = GuardarDocumento(TXT_HORA_EMP, FEC_REGIS, out RutaDocumento);

                if (ok)
                {
                    var l_GENM_HORA = new List<T_GENM_HORA>();
                    int TOTALH = 0;
                    int TOTALM = 0;
                    var Fila = "";
                    char[] _delimeter = new char[] { '\t' };
                    int NumFil = 0;

                    try
                    {
                        using (var txtFile = new StreamReader(RutaDocumento, System.Text.Encoding.UTF7))
                        {
                            while ((Fila = txtFile.ReadLine()) != null)
                            {
                                if (Fila.Trim().Count() == 0) break;

                                string[] data = Fila.Split(_delimeter);

                                ++NumFil;

                                try
                                {
                                    if (data.Count() != 16) throw new NumeroColumnasException();

                                    TOTALH = ExtraerHora(data[15]);
                                    TOTALM = ExtraerMin(data[15]);

                                    if (TOTALH + TOTALM == 0)
                                    {
                                        //Excluidos.Add(NumFil.ToString(), "Fila excluida " + NumFil + ": Total Horas Vuelo 0:00.");
                                        continue;
                                    }

                                    T_GENM_HORA o_HORA = new T_GENM_HORA();

                                    o_HORA.ID_PERSONAL_AERONAUTICO = String.IsNullOrEmpty(data[0].Trim()) ? 0 : DataUtil.ObjectToInt32(data[0].Trim());
                                    o_HORA.NOMBRE_COMPLETO = Convert.ToString(data[1].Trim());
                                    o_HORA.FEC_REGIS = Convert.ToDateTime(data[2].Trim());
                                    o_HORA.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(data[3].Trim());
                                    o_HORA.ID_TIPO_AERONAVE_MODELO = DataUtil.ObjectToInt32(data[4].Trim());
                                    o_HORA.DESC_TIPO_AERONAVE_MODELO = Convert.ToString(data[5].Trim());
                                    o_HORA.ID_TRIPULACION = DataUtil.ObjectToInt32(data[6].Trim());
                                    o_HORA.DESC_TIPO_TRIPULACION = Convert.ToString(data[7].Trim());
                                    o_HORA.HORAH = ExtraerHora(data[8].Trim());
                                    o_HORA.HORAM = ExtraerMin(data[8].Trim());
                                    o_HORA.IFRH = ExtraerHora(data[9].Trim());
                                    o_HORA.IFRM = ExtraerMin(data[9].Trim());
                                    o_HORA.NOCTH = ExtraerHora(data[10].Trim());
                                    o_HORA.NOCTM = ExtraerMin(data[10].Trim());
                                    o_HORA.DIURH = ExtraerHora(data[11].Trim());
                                    o_HORA.DIURM = ExtraerMin(data[11].Trim());
                                    o_HORA.INSTRUH = ExtraerHora(data[12].Trim());
                                    o_HORA.INSTRUM = ExtraerMin(data[12].Trim());
                                    o_HORA.INTERH = ExtraerHora(data[13].Trim());
                                    o_HORA.INTERM = ExtraerMin(data[13].Trim());
                                    o_HORA.REFORH = ExtraerHora(data[14].Trim());
                                    o_HORA.REFORM = ExtraerMin(data[14].Trim());

                                    Dictionary<string, object> result = ValidaRegistroHorasVuelo(o_HORA, FEC_REGIS, ID_PERSONA_JURIDICA);

                                    if (!Convert.ToBoolean(result["flag"]))
                                    {
                                        Excluidos.Add(NumFil.ToString(), "Fila " + NumFil + ": <br/>" + o_HORA.NOMBRE_COMPLETO.ToUpper() + " <br/>" + result["message"].ToString());
                                    }
                                    else
                                    {
                                        l_GENM_HORA.Add(o_HORA);
                                    }
                                }
                                catch (ArgumentException)
                                {
                                    Errores.Add(NumFil.ToString(), "El Formato del Archivo es Incorrecto.");

                                    break;
                                }
                                catch (NumeroFilasException)
                                {
                                    Excluidos.Add(NumFil.ToString(), "Nº de Columnas es Incorrecto.");
                                }
                                catch(FormatException)
                                {
                                    Excluidos.Add(NumFil.ToString(), "Fila excluida " + NumFil + ": Formato de Fecha Incorrecto " + data[2].Trim());
                                }
                                catch (FormatoHoraException ex)
                                {
                                    Excluidos.Add(NumFil.ToString(), "Fila excluida " + NumFil + ": " + ex.Message);
                                }
                                catch (Exception ex)
                                {
                                    Errores.Add(NumFil.ToString(), "Error fila " + NumFil + ": " + ex.Message);
                                }
                            }
                        }
                    }
                    catch (DataException)
                    {
                        Errores.Add("Error", "El Nombre del Worksheet es Incorrecto.");
                    }
                    catch (NumeroColumnasException)
                    {
                        Errores.Add("Error", "El Nº de Columnas del Worksheet es Incorrecto.");
                    }
                    catch (Exception)
                    {
                        Errores.Add("Error", "El Formato del Archivo es Incorrecto.");
                    }

                    if (Errores.Count > 0)
                    {
                        BorrarDocumento(RutaDocumento);

                        ViewBag.ErroresCargaHorasVuelo = Errores;
                    }
                    else
                    {
                        // insertamos el registro
                        var NumRowMensajes = 0;
                        var NumRowRegistros = 0;

                        try
                        {

                            foreach (var item in l_GENM_HORA)
                            {
                                

                                item.FEC_REG = Variables.FechaHoy;
                                item.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                item.FLG_PARTE_MENSUAL = true;

                                Dictionary<string, object> result = new T_GENM_HORA_LN().prd_insertar_hora(item);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    ++NumRowMensajes;
                                    Registros.Add(NumRowMensajes.ToString(), NumRowMensajes + "*" + result["message"].ToString());
                                }
                                else
                                {
                                    ++NumRowRegistros;
                                    Mensajes.Add(NumRowRegistros.ToString(), NumRowRegistros + "*" + result["message"].ToString());
                                }
                            }

                            ViewBag.MensajesCargaHorasVuelo = Mensajes;
                            ViewBag.RegistrosCargaHorasVuelo = Registros;

                            if (Excluidos.Any())
                            {
                                ViewBag.ExcluidosCargaHorasVuelo = Excluidos;
                            }
                        }
                        catch (Exception ex)
                        {
                            BorrarDocumento(RutaDocumento);

                            Errores.Add(Guid.NewGuid().ToString(), "Error: " + ex.Message);

                            ViewBag.ErroresCargaHorasVuelo = Errores;
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("Archivo", RutaDocumento);
                }
            }

            var t_GENM_HORA = CargaCombos();
            t_GENM_HORA.ID_MES = o_GENM_HORA.ID_MES;

            return View(t_GENM_HORA);
        }

        private Dictionary<string, object> ValidaRegistroHorasVuelo(T_GENM_HORA o_HORA, DateTime FEC_REGIS, int ID_PERSONA_JURIDICA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            result["flag"] = true;
            result["message"] = "";

            if (o_HORA.ID_PERSONA_JURIDICA != ID_PERSONA_JURIDICA)
            {
                result["flag"] = false;
                result["message"] += "El ID_EMP no es valido, no coincide con los datos de registro. ";
            }

            if (o_HORA.FEC_REGIS.Month != FEC_REGIS.Month || o_HORA.FEC_REGIS.Year != FEC_REGIS.Year)
            {
                result["flag"] = false;
                result["message"] += "El F_REGIS no es valido, no coincide con los datos de registro. ";
            }

            if (o_HORA.ID_PERSONAL_AERONAUTICO == 0)
            {
                result["flag"] = false;
                result["message"] += "El COD_PER no es valido, esta vacio o su formato no es valido. ";
            }

            if (o_HORA.ID_PERSONA_JURIDICA == 0)
            {
                result["flag"] = false;
                result["message"] += "El ID_EMP no es valido, esta vacio o su formato no es valido. ";
            }

            if (o_HORA.ID_TIPO_AERONAVE_MODELO == 0)
            {
                result["flag"] = false;
                result["message"] += "El ID_AERO no es valido, esta vacio o su formato no es valido. ";
            }

            if (o_HORA.ID_TRIPULACION == 0)
            {
                result["flag"] = false;
                result["message"] += "El ID_TRIPU no es valido, esta vacio o su formato no es valido. ";
            }

            if (Convert.ToBoolean(result["flag"]))
            {
                result = new T_GENM_HORA_LN().valida_registro_horas(o_HORA);
            }

            return result;
        }

        private int ExtraerHora(string HORA)
        {
            try
            {
                var cnt = HORA.Split(':').Count();

                if (cnt == 2)
                {
                    return Convert.ToInt32(HORA.Split(':')[0]);
                }

                DateTime FECHA;

                if (DateTime.TryParse(HORA, out FECHA))
                {
                    var dias = (FECHA.Year == 1899) ? 0 : FECHA.Day;

                    return (24 * dias) + FECHA.Hour;
                }

                throw new FormatoHoraException(HORA);
            }
            catch (Exception)
            {
                throw new FormatoHoraException(HORA);
            }
        }

        private int ExtraerMin(string HORA)
        {
            try
            {
                var cnt = HORA.Split(':').Count();

                if (cnt == 2)
                {
                    int MIN = Convert.ToInt32(HORA.Split(':')[1]);

                    if (MIN > 59) throw new FormatoHoraException(HORA);

                    return MIN;
                }

                DateTime FECHA;

                if (DateTime.TryParse(HORA, out FECHA))
                {
                    return FECHA.Minute;
                }

                throw new FormatoHoraException(HORA);
            }
            catch (Exception)
            {
                throw new FormatoHoraException(HORA);
            }
        }

        
        public ActionResult ListaPersonalAeronautico(int ID_TRIPULACION = 0)
        {
            List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO = new T_GENM_HORA_LN().prd_personal_aeronautico(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, ID_TRIPULACION);

            return Json(l_GENM_PERSONAL_AERONAUTICO, JsonRequestBehavior.AllowGet);
        }

        
        public ActionResult EditarHorasVuelo(int ID_HORA)
        {
            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_obtener_hora(ID_HORA);

            return PartialView(o_GENM_HORA);
        }

        
        public ActionResult EditarHorasVueloConvalidacion(int ID_HORA)
        {
            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_obtener_hora_anos_anteriores(ID_HORA);

            return PartialView(o_GENM_HORA);
        }

        
        public ActionResult GuardarHoras(T_GENM_HORA o_GENM_HORA)
        {
            var valido = TryUpdateModel<T_GENM_HORA>(o_GENM_HORA);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (o_GENM_HORA.ID_HORA.ToString() == Variables.ValorFalso)
                    {
                        o_GENM_HORA.FEC_REG = Variables.FechaHoy;
                        o_GENM_HORA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_GENM_HORA.FEC_REGIS = new DateTime(Convert.ToInt32(o_GENM_HORA.DESC_ANO), o_GENM_HORA.ID_MES, 1);

                        result = new T_GENM_HORA_LN().prd_insertar_hora(o_GENM_HORA);
                    }
                    else
                    {
                        o_GENM_HORA.FEC_ACT = Variables.FechaHoy;
                        o_GENM_HORA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_HORA_LN().prd_modifica_hora(o_GENM_HORA);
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

        
        public ActionResult MuestraHora(string ID_TIPO_LICENCIA, string ID_PERSONAL_AERONAUTICO, string ID_LICENCIA = "", int Interno = 0)
        {
            int v_ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(ID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
            int v_ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(ID_TIPO_LICENCIA, VariablesWeb.AuthKey));

            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_consulta_general_HV(v_ID_PERSONAL_AERONAUTICO, v_ID_TIPO_LICENCIA);
            o_GENM_HORA.XID_PERSONAL_AERONAUTICO = ID_PERSONAL_AERONAUTICO;
            o_GENM_HORA.FLAG_USUARIO_INTERNO = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            if (Interno == 0)
            {
                return View(o_GENM_HORA);
            }
            else
            {
                return PartialView("MuestraHorasVuelo", o_GENM_HORA);
            }
        }

        
        public ActionResult MuestraHistoricoHora(string ID_TIPO_LICENCIA, string ID_PERSONAL_AERONAUTICO)
        {
            int v_ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(ID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
            int v_ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(ID_TIPO_LICENCIA, VariablesWeb.AuthKey));

            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_horas_vuelo_historico(v_ID_PERSONAL_AERONAUTICO, v_ID_TIPO_LICENCIA);

            return PartialView(o_GENM_HORA);
        }

        
        public ActionResult ResumenHistoricoHora(string ID_TIPO_LICENCIA, string ID_PERSONAL_AERONAUTICO)
        {
            int v_ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(ID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
            int v_ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(ID_TIPO_LICENCIA, VariablesWeb.AuthKey));

            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_horas_vuelo_historico(v_ID_PERSONAL_AERONAUTICO, v_ID_TIPO_LICENCIA);

            return PartialView(o_GENM_HORA);
        }

        
        public ActionResult AcumuladoHorasVuelo(string ID_TIPO_LICENCIA, string ID_PERSONAL_AERONAUTICO, int ID_ANO)
        {
            int v_ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(ID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
            int v_ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(ID_TIPO_LICENCIA, VariablesWeb.AuthKey));

            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_horas_vuelo_ano(v_ID_PERSONAL_AERONAUTICO, v_ID_TIPO_LICENCIA, ID_ANO);

            return PartialView(o_GENM_HORA);
        }

        
        public ActionResult IndexHorasVuelo(string XID_PERSONAL_AERONAUTICO)
        {
            int ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));

            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_detalle_horas(ID_PERSONAL_AERONAUTICO);

            return View(o_GENM_HORA);
        }

        
        public ActionResult ListahoraInterno(int ID_TIPO_AERONAVE_MODELO, int ID_TRIPULACION, int ID_ANO, int ID_MES, string ID_ANO_input, int ID_PERSONA_JURIDICA, int ID_PERSONAL_AERONAUTICO)
        {
            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_hora_interno(ID_PERSONA_JURIDICA, ID_TIPO_AERONAVE_MODELO, ID_TRIPULACION, ID_ANO, ID_MES, ID_PERSONAL_AERONAUTICO);
            o_GENM_HORA.ID_TRIPULACION = ID_TRIPULACION;
            o_GENM_HORA.ID_ANO = ID_ANO;
            o_GENM_HORA.ID_MES = ID_MES;
            o_GENM_HORA.ID_PERSONAL_AERONAUTICO = ID_PERSONAL_AERONAUTICO;
            o_GENM_HORA.ID_TIPO_AERONAVE_MODELO = ID_TIPO_AERONAVE_MODELO;
            o_GENM_HORA.DESC_ANO = ID_ANO_input;

            return PartialView(o_GENM_HORA);
        }

        //
        //public ActionResult RegistroAnoAnteriores(string XID_PERSONAL_AERONAUTICO)
        //{
        //    T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_detalle_anos_anteriores(XID_PERSONAL_AERONAUTICO);
        //    o_GENM_HORA.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));

        //    return View(o_GENM_HORA);
        //}

        
        public ActionResult ListahoraAnosAnteriores(int ID_TRIPULACION, int ID_ANO, int ID_MES, int ID_PERSONAL_AERONAUTICO, string ID_ANO_input)
        {
            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_hora_anos_anteriores(ID_TRIPULACION, ID_ANO, ID_MES, ID_PERSONAL_AERONAUTICO);
            o_GENM_HORA.ID_TRIPULACION = ID_TRIPULACION;
            o_GENM_HORA.ID_ANO = ID_ANO;
            o_GENM_HORA.ID_MES = ID_MES;
            o_GENM_HORA.ID_PERSONAL_AERONAUTICO = ID_PERSONAL_AERONAUTICO;
            o_GENM_HORA.DESC_ANO = ID_ANO_input;

            return PartialView(o_GENM_HORA);
        }

        private void ValidarHorasAnosAnteriores(T_GENM_HORA o_GENM_HORA)
        {
            ModelState.Clear();

            if (String.IsNullOrEmpty(o_GENM_HORA.DESC_ULT_VUELO))
            {
                ModelState.AddModelError("DESC_ULT_VUELO", "El campo Ultimo Vuelo es obligatorio.");
            }
        }

        
        public ActionResult GuardarHorasAnosAnteriores(T_GENM_HORA o_GENM_HORA)
        {
            ValidarHorasAnosAnteriores(o_GENM_HORA);

            var valido = TryUpdateModel<T_GENM_HORA>(o_GENM_HORA);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (o_GENM_HORA.ID_HORA.ToString() == Variables.ValorFalso)
                    {
                        o_GENM_HORA.FEC_REG = Variables.FechaHoy;
                        o_GENM_HORA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_GENM_HORA.FEC_REGIS = new DateTime(Convert.ToInt32(o_GENM_HORA.DESC_ANO), o_GENM_HORA.ID_MES, 1);

                        result = new T_GENM_HORA_LN().prd_insertar_horas_anos_anteriores(o_GENM_HORA);
                    }
                    else
                    {
                        o_GENM_HORA.FEC_ACT = Variables.FechaHoy;
                        o_GENM_HORA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        
                        result = new T_GENM_HORA_LN().prd_modifica_horas_anos_anteriores(o_GENM_HORA);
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

        
        public ActionResult AcumulaHorasVuelo()
        {
            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
            o_GENM_HORA.l_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano().Where(a => Int32.Parse(a.DESCRIPCION) <= DateTime.Now.Year).OrderByDescending(a => Int32.Parse(a.DESCRIPCION)).ToList();

            return View(o_GENM_HORA);
        }

        
        public ActionResult ProcesarAcumulado(T_GENM_HORA o_GENM_HORA)
        {
            bool valido = (o_GENM_HORA.ID_ANO != 0) ? true : false;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    o_GENM_HORA.FEC_ACT = Variables.FechaHoy;
                    o_GENM_HORA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_HORA_LN().prd_procesar_acumulado(o_GENM_HORA);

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

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        #region Reportes
        
        public ActionResult IndexPersonalAeronautico()
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
            //o_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_FUNCION

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }
        #endregion

        
        public ActionResult ResumenHorasVuelo(string ID_TIPO_LICENCIA, string ID_PERSONAL_AERONAUTICO, string ID_LICENCIA = "", int Interno = 0)
        {
            int v_ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(ID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
            int v_ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(ID_TIPO_LICENCIA, VariablesWeb.AuthKey));

            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_consulta_general_HV(v_ID_PERSONAL_AERONAUTICO, v_ID_TIPO_LICENCIA);
            o_GENM_HORA.XID_PERSONAL_AERONAUTICO = ID_PERSONAL_AERONAUTICO;
            o_GENM_HORA.FLAG_USUARIO_INTERNO = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            if (Interno == 0)
            {
                return View(o_GENM_HORA);
            }
            else
            {
                return PartialView("MuestraHorasVuelo", o_GENM_HORA);
            }
        }

        
        public ActionResult ResumenAcumuladoHorasVuelo(string ID_TIPO_LICENCIA, string ID_PERSONAL_AERONAUTICO, int ID_ANO)
        {
            int v_ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(ID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
            int v_ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(ID_TIPO_LICENCIA, VariablesWeb.AuthKey));

            T_GENM_HORA o_GENM_HORA = new T_GENM_HORA_LN().prd_horas_vuelo_ano(v_ID_PERSONAL_AERONAUTICO, v_ID_TIPO_LICENCIA, ID_ANO);

            return PartialView(o_GENM_HORA);
        }

        
        public JsonResult EliminarHorasVuelo(int ID_HORA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_HORA objHora = new T_GENM_HORA();

                objHora.ID_HORA = ID_HORA;
                objHora.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objHora.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_HORA_LN().prd_eliminar_horas_vuelo(objHora);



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

        /**
         * Fec: 20-03-2022
         * Req: Mantenimiento de los módulos asociados a la Dirección de Certificación y Autorizaciones – DCA
         */
        public ActionResult ReporteInconsistenciasHorasVuelo()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GenerarReporteInconsistenciasHorasVuelo()
        {
            IEnumerable<T_GENM_HORA> l_GENM_HORA = new T_GENM_HORA_LN().prd_reporte_inconsistencias_horas_vuelo();

            return PartialView(l_GENM_HORA);
        }
    }

    public class FormatoHoraException : Exception 
    {
        public FormatoHoraException(string HORA)
            : base("Formato de Hora Incorrecto " + HORA)
        {

        }
    }

    public class NumeroColumnasException : Exception
    {
        public NumeroColumnasException() { }
    }

    public class NumeroFilasException : Exception
    {
        public NumeroFilasException() { }
    }
}
