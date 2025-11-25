using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class UploadOpsController : baseController
    {
        //
        // GET: /UploadOps/

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

            o_Suceso.l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_ssp();
            o_Suceso.FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            return View(o_Suceso);
        }
        private void ValidarCargaNO(HttpPostedFileBase TXT_NO, T_GENM_SUCESO_NO o_Suceso)
        {
            ModelState.Clear();

            if (TXT_NO == null || TXT_NO.ContentLength <= 0)
            {
                ModelState.AddModelError("TXT_NO", "El campo Archivo es obligatorio.");
            }
            if (TXT_NO.ContentType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" & TXT_NO.ContentType != "application/vnd.ms-excel")
            {
                ModelState.AddModelError("TXT_NO", "Solo se permite adjntar archivos .XLSX, .XLS");
            }
        }

        [UserSystem]
        [HttpPost]
        public ActionResult Index(HttpPostedFileBase TXT_NO, T_GENM_SUCESO_NO o_Suceso)
        {
            ValidarCargaNO(TXT_NO, o_Suceso);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> Errores = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            /*Dictionary<string, object> Mensajes = new Dictionary<string, object>();
            Dictionary<string, object> MensajesError = new Dictionary<string, object>();
            */
            string RutaDocumento = "";

            bool flg_empresa = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            int id_persona_juridica = flg_empresa ? o_Suceso.ID_PERSONA_JURIDICA : (DataUtil.ObjectToIntTryParse(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA), VariablesWeb.AuthKey)));
            string flg_condicion = Convert.ToInt16(VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO).ToString();
            
            var o_Sucesos = new T_GENM_SUCESO_NO();

            if (ModelState.IsValid)
            {
                DateTime FEC_REGIS = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Today.Day);
                bool ok = GuardarDocumento(TXT_NO, FEC_REGIS, out RutaDocumento);

                if (ok)
                {
                    var l_T_GENM_SUCESO_NO = new List<T_GENM_SUCESO_NO>();
                    var l_T_GENM_DATOS_BASICO_NO = new List<T_GENM_DATOS_BASICO_NO>();                    
                    var l_T_GENM_DATOS_AMBIENTALES_NO = new List<T_GENM_DATOS_AMBIENTALES_NO>();

                    try
                    {
                        string fileName = RutaDocumento;

                        using (var excelWorkbook = new XLWorkbook(fileName))
                        {
                            
                            string nombreSuceso = excelWorkbook.Worksheet(1).Name;
                            string nombreAeronave = excelWorkbook.Worksheet(2).Name;
                            string nombreAmbientales = excelWorkbook.Worksheet(3).Name;

                            if (nombreSuceso != "Datos Suceso")
                            {
                                Errores.Add("Error Archivo", "El archivo adjuntado no corresponde con el formato de Excel en la Hoja 1 Datos Suceso. Por favor descargue el formato correcto");
                                ViewBag.ErroresCargaNO = Errores;
                                o_Sucesos = new T_GENM_SUCESO_NO();
                                o_Sucesos.l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_ssp();
                                o_Sucesos.FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

                                return View(o_Sucesos);
                            }

                            if (nombreAeronave != "Datos Aeronave")
                            {
                                Errores.Add("Error Archivo", "El archivo adjuntado no corresponde con el formato de Excel en la Hoja 2 Datos Aeronave. Por favor descargue el formato correcto");
                                ViewBag.ErroresCargaNO = Errores;
                                o_Sucesos = new T_GENM_SUCESO_NO();
                                o_Sucesos.l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_ssp();
                                o_Sucesos.FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

                                return View(o_Sucesos);
                            }

                            if (nombreAmbientales != "Datos Meterologicos")
                            {
                                Errores.Add("Error Archivo", "El archivo adjuntado no corresponde con el formato de Excel en la Hoja 3 Datos Meterologicos. Por favor descargue el formato correcto");
                                ViewBag.ErroresCargaNO = Errores;
                                o_Sucesos = new T_GENM_SUCESO_NO();
                                o_Sucesos.l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_ssp();
                                o_Sucesos.FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

                                return View(o_Sucesos);
                            }

                            var DataSuceso = excelWorkbook.Worksheet(1).RowsUsed();
                            foreach (var dataRow in DataSuceso)
                            {

                                if (dataRow.RowNumber() >= 5)
                                {
                                    var NumFil = dataRow.RowNumber();

                                    //++NumFil;

                                    try
                                    {
                                        //Datos Suceso
                                        T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                                        o_Suceso_NO.ITEM = DataUtil.ObjectToIntTryParse(dataRow.Cell("A").Value.ToString());
                                        o_Suceso_NO.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dataRow.Cell("B").Value.ToString());
                                        o_Suceso_NO.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dataRow.Cell("C").Value.ToString());
                                        o_Suceso_NO.FECHA_SUCESO = Convert.ToDateTime(dataRow.Cell("D").Value.ToString().Trim());
                                        o_Suceso_NO.HORA_SUCESO = DataUtil.ObjectToStringTryParse(dataRow.Cell("E").Value.ToString());
                                        o_Suceso_NO.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(dataRow.Cell("E").Value.ToString()), o_Suceso_NO.HORA_SUCESO);
                                        o_Suceso_NO.MINUTES = string.Format("{0:00}",ExtraerMin(DataUtil.ObjectToStringTryParse(dataRow.Cell("E").Value.ToString()), o_Suceso_NO.HORA_SUCESO));
                                        o_Suceso_NO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(dataRow.Cell("F").Value.ToString()).ToUpper();
                                        o_Suceso_NO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(o_Suceso_NO.NUMERO_VUELO);
                                        o_Suceso_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dataRow.Cell("G").Value.ToString());
                                        //o_Suceso_NO.ID_NATURALEZA_VUELO = DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString());
                                        //o_Suceso_NO.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dataRow.Cell("J").Value.ToString());
                                        o_Suceso_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dataRow.Cell("H").Value.ToString());
                                        o_Suceso_NO.ID_PERSONA_JURIDICA = id_persona_juridica;
                                        o_Suceso_NO.FLG_CONDICION = flg_condicion;

                                        result = ValidaSuceso(o_Suceso_NO);

                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Errores.Add(NumFil.ToString(), "Hoja: Datos Suceso en la Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            o_Suceso_NO.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.Operaciones;
                                            o_Suceso_NO.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_I;
                                            o_Suceso_NO.ID_PERSONA_JURIDICA = o_Suceso.FLG_EMPRESA ? o_Suceso.ID_PERSONA_JURIDICA : (Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey)));
                                            o_Suceso_NO.HORA_SUCESO = o_Suceso_NO.HOUR.ToString() + ":" + o_Suceso_NO.MINUTES.ToString();
                                            o_Suceso_NO.FEC_REG = Variables.FechaHoy;
                                            o_Suceso_NO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            o_Suceso_NO.ID_USUARIO = o_Suceso.FLG_EMPRESA ? o_Suceso.ID_USUARIO : (VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
                                            o_Suceso_NO.FLG_ESTADO = true;

                                            l_T_GENM_SUCESO_NO.Add(o_Suceso_NO);
                                            
                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        Errores.Add(NumFil.ToString(), "Hoja: Datos Suceso. Error en la fila " + NumFil + ": " + ex.Message);
                                    }

                                }

                            }

                            var DataAeronave = excelWorkbook.Worksheet(2).RowsUsed();

                            foreach (var dataRow in DataAeronave)
                            {

                                if (dataRow.RowNumber() >= 5)
                                {
                                    var NumFil = dataRow.RowNumber();

                                    //++NumFil;

                                    try
                                    {
                                        //Datos Suceso
                                        T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ITEM = DataUtil.ObjectToIntTryParse(dataRow.Cell("A").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.MATRICULA = DataUtil.ObjectToStringTryParse(dataRow.Cell("B").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(dataRow.Cell("C").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(dataRow.Cell("D").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dataRow.Cell("E").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.RUMBO = DataUtil.ObjectToStringTryParse(dataRow.Cell("F").Value.ToString()).ToUpper();
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.VELOCIDAD = DataUtil.ObjectToDecimal_RoundPlace(dataRow.Cell("G").Value.ToString(), 2);
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.NIVEL_VUELO_ALTITUD = DataUtil.ObjectToIntTryParse(dataRow.Cell("O").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.IAS = DataUtil.ObjectToStringTryParse(dataRow.Cell("H").Value.ToString()).ToUpper();
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.FLG_EDTOPS = Convert.ToBoolean(Convert.ToInt16(DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString().Trim())));
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.FIR = DataUtil.ObjectToStringTryParse(dataRow.Cell("J").Value.ToString()).ToUpper();
                                        
                                        result = ValidaAeronave(o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO, id_persona_juridica, flg_condicion);

                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Errores.Add(NumFil.ToString(), "Hoja: Datos Aeronave en la Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                                                                        
                                            l_T_GENM_DATOS_BASICO_NO.Add(o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO);

                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        Errores.Add(NumFil.ToString(), "Hoja: Datos Aeronave. Error en la fila " + NumFil + ": " + ex.Message);
                                    }

                                }

                            }

                            var DataAmbiental = excelWorkbook.Worksheet(3).RowsUsed();

                            foreach (var dataRow in DataAmbiental)
                            {

                                if (dataRow.RowNumber() >= 5)
                                {
                                    var NumFil = dataRow.RowNumber();

                                    //++NumFil;

                                    try
                                    {
                                        //Datos Ambientales
                                        T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO = new T_GENM_DATOS_AMBIENTALES_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ITEM = DataUtil.ObjectToIntTryParse(dataRow.Cell("A").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.DIRECCION_AMB = DataUtil.ObjectToIntTryParse(dataRow.Cell("B").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.VELOCIDAD_AMB = DataUtil.ObjectToDecimal_RoundPlace(dataRow.Cell("C").Value.ToString(), 2);
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_NUBE = DataUtil.ObjectToIntTryParse(dataRow.Cell("D").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ALTITUD_AMB = DataUtil.ObjectToDecimal_RoundPlace(dataRow.Cell("E").Value.ToString(), 2);
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.UN_OCTAVO_AMB = DataUtil.ObjectToStringTryParse(o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.UN_OCTAVO_AMB);
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_PRECIPITACION = DataUtil.ObjectToIntTryParse(dataRow.Cell("F").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_INTENSIDAD = DataUtil.ObjectToIntTryParse(dataRow.Cell("G").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_ESTADO_PISTA = DataUtil.ObjectToIntTryParse(dataRow.Cell("H").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_CATEGORIA = DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.VISIBILIDAD = DataUtil.ObjectToIntTryParse(dataRow.Cell("J").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_VISIBILIDAD = DataUtil.ObjectToIntTryParse(dataRow.Cell("K").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_NIEBLA = DataUtil.ObjectToIntTryParse(dataRow.Cell("L").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_HELADA = DataUtil.ObjectToIntTryParse(dataRow.Cell("M").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_TURBULENCIA = DataUtil.ObjectToIntTryParse(dataRow.Cell("N").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.TEMPERATURA = DataUtil.ObjectToDecimal_RoundPlace(dataRow.Cell("O").Value.ToString(), 2);

                                        result = ValidaAmbiental(o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO);

                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Errores.Add(NumFil.ToString(), "Hoja: Datos Ambientales en la Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            l_T_GENM_DATOS_AMBIENTALES_NO.Add(o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO);

                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        Errores.Add(NumFil.ToString(), "Hoja: Datos Ambientales. Error en la fila " + NumFil + ": " + ex.Message);
                                    }

                                }

                            }
                            
                        }
                    }
                    catch (Exception)
                    {
                        Errores.Add("Error", "El Formato del Archivo es Incorrecto.");
                    }

                    if (Errores.Count > 0)
                    {
                        ViewBag.ErroresCargaNO = Errores;
                    }
                    else
                    {
                        try
                        {
                            //Datos Suceso
                            var xEleDatosSuceso = new XElement("ROW",
                                from emp in l_T_GENM_SUCESO_NO
                                select new XElement("T_GENM_SUCESO_NO",
                                       new XElement("ITEM", emp.ITEM),
                                       new XElement("ID_TIPO_SUCESO_NO", emp.ID_TIPO_SUCESO_NO),
                                       new XElement("ID_COORDINACION_TECNICA", emp.ID_COORDINACION_TECNICA),
                                       new XElement("ID_TITULO_SUCESO_NO", emp.ID_TITULO_SUCESO_NO),
                                       new XElement("FECHA_SUCESO", emp.FECHA_SUCESO),
                                       new XElement("HORA_SUCESO", emp.HORA_SUCESO),
                                       new XElement("ID_AERODROMO", emp.ID_AERODROMO),
                                       new XElement("ID_HABILITACION", emp.ID_HABILITACION),
                                       new XElement("LOCALIZACION_POSICION", emp.LOCALIZACION_POSICION),
                                       new XElement("NUMERO_VUELO", emp.NUMERO_VUELO),
                                       new XElement("OBS_SUCESO", emp.OBS_SUCESO),
                                       new XElement("ID_NATURALEZA_VUELO", emp.ID_NATURALEZA_VUELO),
                                       new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                       new XElement("ID_USUARIO_REG", emp.ID_USUARIO_REG),
                                       new XElement("ID_USUARIO", emp.ID_USUARIO)
                                   ));

                            //Datos Basico
                            var xEleDatosBasico = new XElement("ROW",
                                from emp in l_T_GENM_DATOS_BASICO_NO
                                select new XElement("T_GENM_DATOS_BASICO_NO",
                                       new XElement("ITEM", emp.ITEM),
                                       new XElement("MATRICULA", emp.MATRICULA),
                                       new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                       new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                       new XElement("RUMBO", emp.RUMBO),
                                       new XElement("VELOCIDAD", emp.VELOCIDAD),
                                       new XElement("NIVEL_VUELO_ALTITUD", emp.NIVEL_VUELO_ALTITUD),
                                       new XElement("IAS", emp.IAS),
                                       new XElement("FLG_EDTOPS", emp.FLG_EDTOPS),
                                       new XElement("FIR", emp.FIR),
                                       new XElement("ID_FASE_VUELO", emp.ID_FASE_VUELO)
                                   ));

                            //Datos Ambientales
                            var xEleDatosAmbientales = new XElement("ROW",
                                from emp in l_T_GENM_DATOS_AMBIENTALES_NO
                                select new XElement("T_GENM_DATOS_AMBIENTALES_NO",
                                       new XElement("ITEM", emp.ITEM),
                                       new XElement("DIRECCION_AMB", emp.DIRECCION_AMB),
                                       new XElement("VELOCIDAD_AMB", emp.VELOCIDAD_AMB),
                                       new XElement("ID_TIPO_NUBE", emp.ID_TIPO_NUBE),
                                       new XElement("ALTITUD_AMB", emp.ALTITUD_AMB),
                                       new XElement("UN_OCTAVO_AMB", emp.UN_OCTAVO_AMB),
                                       new XElement("ID_TIPO_PRECIPITACION", emp.ID_TIPO_PRECIPITACION),
                                       new XElement("ID_TIPO_INTENSIDAD", emp.ID_TIPO_INTENSIDAD),
                                       new XElement("ID_ESTADO_PISTA", emp.ID_ESTADO_PISTA),
                                       new XElement("ID_TIPO_CATEGORIA", emp.ID_TIPO_CATEGORIA),
                                       new XElement("VISIBILIDAD", emp.VISIBILIDAD),
                                       new XElement("ID_TIPO_VISIBILIDAD", emp.ID_TIPO_VISIBILIDAD),
                                       new XElement("ID_TIPO_NIEBLA", emp.ID_TIPO_NIEBLA),
                                       new XElement("ID_TIPO_HELADA", emp.ID_TIPO_HELADA),
                                       new XElement("ID_TIPO_TURBULENCIA", emp.ID_TIPO_TURBULENCIA),
                                       new XElement("TEMPERATURA", emp.TEMPERATURA)
                                   ));

                            result = new T_GENM_SUCESO_NO_LN().prd_insertar_masivo_ops(xEleDatosSuceso, xEleDatosBasico, xEleDatosAmbientales);

                            if (Convert.ToBoolean(result["flag"]))
                            {
                                ViewBag.Exito = true;
                                ViewBag.Mensaje = result["listaSuceso"].ToString();
                            }
                            else
                            {
                                ViewBag.Exito = false;
                                ViewBag.Mensaje = "La carga de archivos presento problemas. Por favor intente cargarlo nuevamente, en caso presentar el mismo inconveniente comuniquese con el personal encargado";
                            }
                            /*
                            ViewBag.Exito = Mensajes;
                            ViewBag.SinExito = MensajesError;
                             * */
                        }
                        catch (Exception ex)
                        {
                            listaError.Add("Error", "Error: " + ex.Message);
                            ViewBag.Errores = listaError;
                        }
                    }

                }
                else
                {
                    ModelState.AddModelError("Archivo", RutaDocumento);
                }
            }

            o_Sucesos = new T_GENM_SUCESO_NO();
            o_Sucesos.l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_ssp();
            o_Sucesos.FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            return View(o_Sucesos);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetContactoPJ(int Id_Persona_Juridica)
        {
            try
            {
                List<T_GENM_USUARIO> l_T_GENM_USUARIO = new List<T_GENM_USUARIO>();
                l_T_GENM_USUARIO = new T_GENM_USUARIO_LN().prd_listar_usuario_no(Id_Persona_Juridica);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_USUARIO = l_T_GENM_USUARIO
                });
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

        [UserSystem]
        private bool GuardarDocumento(HttpPostedFileBase Archivo, DateTime FEC_REG, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaNO"];
                string RutaDocumento = @"\\" + server
                    + @"\" + carpeta;

                if (!System.IO.Directory.Exists(RutaDocumento))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumento);
                }

                string extension = Path.GetExtension(Archivo.FileName);
                string new_codigo = Guid.NewGuid() + extension;

                RutaDocumento = RutaDocumento + @"\" + FEC_REG.ToString("dd-MM-yyyy") + "_" + new_codigo;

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

        [UserSystem]
        public ActionResult DownloadExcel()
        {
            var HojaExcel = new XLWorkbook();

            var name_excel = "Archivo para cargar Formulario OPS";

            try
            {
                foreach (var wsNum in Enumerable.Range(1, 4))
                {
                    var Nombre_Hoja = DataUtil.ObjectToIntTryParse(wsNum) == 1 ? "Datos Suceso"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 2 ? "Datos Aeronave"
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 3 ? "Datos Ambientales" : "Tablas"));

                    var ws = HojaExcel.Worksheets.Add(Nombre_Hoja.ToString());
                }
                //Datos Suceso
                var HojaSuceso = HojaExcel.Worksheets.Worksheet(1);

                var fila = 3;

                HojaSuceso.Cell("A" + fila).SetValue("DATOS DEL SUCESO");
                HojaSuceso.Range("A" + fila + ":H" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaSuceso.Row(fila).Height = 60;

                HojaSuceso.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar un codigo \r\nunico por cada suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("B" + fila).SetValue("TITULO DEL SUCESO \r\nDato Obligatorio \r\nProviene de la tabla TBL_TITULO_SUCESO \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("B" + fila).RichText.Substring(20, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("C" + fila).SetValue("RAP \r\nDato Obligatorio \r\nProviene de la tabla TBL_RAP \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("C" + fila).RichText.Substring(6, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("D" + fila).SetValue("FECHA SUCESO \r\nDato Obligatorio \r\nFormato de fecha dd/mm/yyyy").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("D" + fila).RichText.Substring(15, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("E" + fila).SetValue("HORA SUCESO \r\nDato Obligatorio \r\nFormato de 24 horas 00:00").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("E" + fila).RichText.Substring(14, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("F" + fila).SetValue("LOC / POS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaSuceso.Cell("G" + fila).SetValue("LUGAR \r\nDato Obligatorio \r\nProviene de la tabla TBL_LUGAR \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("G" + fila).RichText.Substring(8, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Cell("H" + fila).SetValue("OBSERVACION SUCESO \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaSuceso.Cell("H" + fila).RichText.Substring(21, 16).SetFontColor(XLColor.Red).SetBold();

                HojaSuceso.Column(1).AdjustToContents();
                HojaSuceso.Column(2).AdjustToContents();
                HojaSuceso.Column(3).AdjustToContents();
                HojaSuceso.Column(4).AdjustToContents();
                HojaSuceso.Column(5).AdjustToContents();
                HojaSuceso.Column(6).AdjustToContents();
                HojaSuceso.Column(7).AdjustToContents();
                HojaSuceso.Column(8).AdjustToContents();

                //Aeronave
                var HojaAeronave = HojaExcel.Worksheets.Worksheet(2);

                fila = 3;

                HojaAeronave.Cell("A" + fila).SetValue("DATOS DE LA AERONAVE");
                HojaAeronave.Range("A" + fila + ":K" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAeronave.Row(fila).Height = 60;

                HojaAeronave.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar el codigo \r\ndel suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("B" + fila).SetValue("MATRICULA \r\nDato Obligatorio \r\nProviene de la tabla TBL_MATRICULA \r\nIngresar el valor de la columna Matricula").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("B" + fila).RichText.Substring(12, 16).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("C" + fila).SetValue("LUGAR ORIGEN \r\nDato Obligatorio \r\nProviene de la tabla TBL_LUGAR \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("C" + fila).RichText.Substring(15, 16).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("D" + fila).SetValue("LUGAR DESTINO \r\nDato Obligatorio \r\nProviene de la tabla TBL_LUGAR \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("D" + fila).RichText.Substring(16, 16).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("E" + fila).SetValue("FASE VUELO \r\nDato Obligatorio \r\nProviene de la tabla TBL_FASE_VUELO \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("E" + fila).RichText.Substring(13, 16).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("F" + fila).SetValue("RUMBO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("G" + fila).SetValue("VELOCIDAD \r\nIngresar solo número Decimal \r\npunto decimal la coma (0,00)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("H" + fila).SetValue("NIVEL VUELO \r\nIngresar solo número Decimal \r\npunto decimal la coma (0,00)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("I" + fila).SetValue("IAS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("J" + fila).SetValue("EDTOPS \r\nIngresar el valor de 1 si es afirmativo \r\nIngresar el valor de 0 si es negativo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAeronave.Cell("K" + fila).SetValue("FIR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                HojaAeronave.Column(1).AdjustToContents();
                HojaAeronave.Column(2).AdjustToContents();
                HojaAeronave.Column(3).AdjustToContents();
                HojaAeronave.Column(4).AdjustToContents();
                HojaAeronave.Column(5).AdjustToContents();
                HojaAeronave.Column(6).AdjustToContents();
                HojaAeronave.Column(7).AdjustToContents();
                HojaAeronave.Column(8).AdjustToContents();
                HojaAeronave.Column(9).AdjustToContents();
                HojaAeronave.Column(10).AdjustToContents();
                HojaAeronave.Column(11).AdjustToContents();

                //Motor
                var HojaAmbiental = HojaExcel.Worksheets.Worksheet(3);

                fila = 3;

                HojaAmbiental.Cell("A" + fila).SetValue("DATOS AMBIENTALES");
                HojaAmbiental.Range("A" + fila + ":O" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaAmbiental.Row(fila).Height = 60;

                HojaAmbiental.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar el codigo \r\ndel suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAmbiental.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaAmbiental.Cell("B" + fila).SetValue("DIRECCION VIENTO \r\nIngresar solo número Decimal \r\npunto decimal la coma (0,00)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("C" + fila).SetValue("VELOCIDAD VIENTO \r\nIngresar solo número Decimal \r\npunto decimal la coma (0,00)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("D" + fila).SetValue("TIPO NUBE \r\nProviene de la tabla TBL_TIPO_NUBE \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("E" + fila).SetValue("ALTITUD NUBE \r\nIngresar solo número Decimal \r\npunto decimal la coma (0,00)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("F" + fila).SetValue("TIPO PRECIPITACION \r\nProviene de la tabla TBL_TIPO_PRECIPITACION \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("G" + fila).SetValue("TIPO INTENSIDAD \r\nProviene de la tabla TBL_TIPO_INTENSIDAD \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("H" + fila).SetValue("ESTADO PISTA \r\nProviene de la tabla TBL_ESTADO_PISTA \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("I" + fila).SetValue("TIPO CATEGORIA PISTA \r\nProviene de la tabla TBL_TIPO_CATEGORIA \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("J" + fila).SetValue("VISIBILIDAD \r\nIngresar solo número Decimal \r\npunto decimal la coma (0,00)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("K" + fila).SetValue("CONDICION VISIBILIDAD \r\nProviene de la tabla TBL_TIPO_VISIBILIDAD \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("L" + fila).SetValue("TIPO NIEBLA \r\nProviene de la tabla TBL_TIPO_NIEBLA \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("M" + fila).SetValue("TIPO HELADA \r\nProviene de la tabla TBL_TIPO_HELADA \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("N" + fila).SetValue("TIPO TURBULENCIA \r\nProviene de la tabla TBL_TIPO_TURBULENCIA \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaAmbiental.Cell("O" + fila).SetValue("TEMPERATURA \r\nIngresar solo número Decimal \r\npunto decimal la coma (0,00)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                HojaAmbiental.Column(1).AdjustToContents();
                HojaAmbiental.Column(2).AdjustToContents();
                HojaAmbiental.Column(3).AdjustToContents();
                HojaAmbiental.Column(4).AdjustToContents();
                HojaAmbiental.Column(5).AdjustToContents();
                HojaAmbiental.Column(6).AdjustToContents();
                HojaAmbiental.Column(7).AdjustToContents();
                HojaAmbiental.Column(8).AdjustToContents();
                HojaAmbiental.Column(9).AdjustToContents();
                HojaAmbiental.Column(10).AdjustToContents();
                HojaAmbiental.Column(11).AdjustToContents();
                HojaAmbiental.Column(12).AdjustToContents();
                HojaAmbiental.Column(13).AdjustToContents();
                HojaAmbiental.Column(14).AdjustToContents();
                HojaAmbiental.Column(15).AdjustToContents();

                //Tablas
                var HojaTablas = HojaExcel.Worksheets.Worksheet(4);

                int Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA), VariablesWeb.AuthKey));
                int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_I;

                var o_Suceso = new T_GENM_SUCESO_NO_LN().prd_get_data_archivo(Id_Persona_Juridica, Id_Tipo_Suceso);

                fila = 3;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TITULO_SUCESO:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TITULO_SUCESO_NO item in o_Suceso.l_T_MAE_TITULO_SUCESO_NO)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TITULO_SUCESO_NO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_RAP:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_GENM_HABILITACION item in o_Suceso.l_T_GENM_HABILITACION)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_HABILITACION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_LUGAR:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_AERODROMO item in o_Suceso.l_T_MAE_AERODROMO)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_AERODROMO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_MATRICULA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_GENM_AERONAVE_PA item in o_Suceso.o_T_GENM_DATOS_BASICO_NO.T_GENM_AERONAVE_PA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.MATRICULA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaTablas.Cell("D" + fila).SetValue(item.RAZON_SOCIAL).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_FASE_VUELO:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_FASE_VUELO item in o_Suceso.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_VUELO)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_FASE_VUELO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_NUBE:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_NUBE item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.l_T_MAE_TIPO_NUBE)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_NUBE).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_PRECIPITACION:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_PRECIPITACION item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_PRECIPITACION)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_PRECIPITACION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_INTENSIDAD:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_INTENSIDAD item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_INTENSIDAD)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_INTENSIDAD).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_ESTADO_PISTA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_ESTADO_PISTA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_ESTADO_PISTA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_ESTADO_PISTA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_CATEGORIA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_CATEGORIA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_CATEGORIA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_CATEGORIA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_VISIBILIDAD:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_VISIBILIDAD item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_VISIBILIDAD)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_VISIBILIDAD).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_NIEBLA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_NIEBLA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_NIEBLA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_NIEBLA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_HELADA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_HELADA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_HELADA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_HELADA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaTablas.Cell("B" + fila).SetValue("TBL_TIPO_TURBULENCIA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaTablas.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaTablas.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_TURBULENCIA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_TURBULENCIA)
                {
                    HojaTablas.Cell("C" + fila).SetValue(item.ID_TIPO_TURBULENCIA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaTablas.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                HojaTablas.Column(1).AdjustToContents();
                HojaTablas.Column(2).AdjustToContents();
                HojaTablas.Column(3).AdjustToContents();
                HojaTablas.Column(4).AdjustToContents();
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
        private Dictionary<string, object> ValidaSuceso(T_GENM_SUCESO_NO o_Suceso_NO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            result["flag"] = true;
            result["message"] = "";

            if (o_Suceso_NO.ITEM == 0)
            {
                result["flag"] = false;
                result["message"] += "El Item no es válido, esta vacio o su formato no es valido. <br/>";
            }
            if (o_Suceso_NO.ID_TITULO_SUCESO_NO == 0)
            {
                result["flag"] = false;
                result["message"] += "El Titulo de Suceso no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoTitulo("T_MAE_TITULO_SUCESO_NO", "ID_TITULO_SUCESO_NO", o_Suceso_NO.ID_TITULO_SUCESO_NO) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código del Titulo de Suceso ingresado no está registrado en los controles pendientes. <br/>";
                }
            }
            if (o_Suceso_NO.ID_HABILITACION == 0)
            {
                result["flag"] = false;
                result["message"] += "La RAP no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoTablas("T_GENM_HABILITACION", "ID_HABILITACION", o_Suceso_NO.ID_HABILITACION) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código de RAP ingresado no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Suceso_NO.ID_AERODROMO == 0)
            {
                result["flag"] = false;
                result["message"] += "El Lugar no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoTablas("T_MAE_AERODROMO", "ID_AERODROMO", o_Suceso_NO.ID_AERODROMO) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código de Lugar ingresado no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Suceso_NO.OBS_SUCESO == "")
            {
                result["flag"] = false;
                result["message"] += "La Observación de Suceso no es válido, esta vacio o su formato no es valido. <br/>";
            }

            return result;
        }

        private Dictionary<string, object> ValidaAeronave(T_GENM_DATOS_BASICO_NO o_Aeronave, int id_persona_juridica, string flg_condicion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            result["flag"] = true;
            result["message"] = "";

            if (o_Aeronave.ITEM == 0)
            {
                result["flag"] = false;
                result["message"] += "El Item no es válido, esta vacio o su formato no es valido. <br/>";
            }
            if (o_Aeronave.MATRICULA == "")
            {
                result["flag"] = false;
                result["message"] += "La Matricula no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoMatricula(o_Aeronave.MATRICULA, id_persona_juridica, flg_condicion) == false)
                {
                    result["flag"] = false;
                    result["message"] += "La matricula ingresada en el campo Matricula no está registrado en el parque aereo de la DGAC. <br/>";
                }
            }
            if (o_Aeronave.ID_AERODROMO_ORIGEN == 0)
            {
                result["flag"] = false;
                result["message"] += "La columna LUGAR ORIGEN no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoTablas("T_MAE_AERODROMO", "ID_AERODROMO", o_Aeronave.ID_AERODROMO_ORIGEN) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo LUGAR ORIGEN no está registrado en los controles pendientes. <br/>";
                }
            }
            if (o_Aeronave.ID_AERODROMO_DESTINO == 0)
            {
                result["flag"] = false;
                result["message"] += "La columna LUGAR DESTINO no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoTablas("T_MAE_AERODROMO", "ID_AERODROMO", o_Aeronave.ID_AERODROMO_DESTINO) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo LUGAR DESTINO no está registrado en los controles pendientes. <br/>";
                }
            }
            if (o_Aeronave.ID_FASE_VUELO == 0)
            {
                result["flag"] = false;
                result["message"] += "La Fase de Vuelo no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoTablas("T_MAE_FASE_VUELO", "ID_FASE_VUELO", o_Aeronave.ID_FASE_VUELO) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo FASE VUELO no está registrado en los controles pendientes. <br/>";
                }
            }

            return result;
        }
        private Dictionary<string, object> ValidaAmbiental(T_GENM_DATOS_AMBIENTALES_NO o_Ambiental)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            result["flag"] = true;
            result["message"] = "";

            if (o_Ambiental.ITEM == 0)
            {
                result["flag"] = false;
                result["message"] += "El Item no es válido, esta vacio o su formato no es valido. <br/>";
            }

            return result;
        }

        [UserSystem]
        public bool ValidandoTablas(string NOMBRE_TABLA, string NOMBRE_CAMPO, int VALOR)
        {
            bool flag;
            string message;

            try
            {
                flag = new T_GENM_SUCESO_NO_LN().prd_validando_tablas(NOMBRE_TABLA, NOMBRE_CAMPO, VALOR);
            }
            catch (Exception ex)
            {
                flag = false;
                message = ex.Message;
            }

            return flag;
        }

        [UserSystem]
        public bool ValidandoTitulo(string NOMBRE_TABLA, string NOMBRE_CAMPO, int VALOR)
        {
            bool flag;
            string message;

            try
            {
                flag = new T_GENM_SUCESO_NO_LN().prd_validando_titulo(NOMBRE_TABLA, NOMBRE_CAMPO, VALOR);
            }
            catch (Exception ex)
            {
                flag = false;
                message = ex.Message;
            }

            return flag;
        }

        [UserSystem]
        public bool ValidandoMatricula(string Matricula, int Id_PJ, string Flg_Condicion)
        {
            bool flag;
            string message;

            try
            {
                flag = new T_GENM_SUCESO_NO_LN().prd_valida_matricula(Matricula, Id_PJ, Flg_Condicion);
            }
            catch (Exception ex)
            {
                flag = false;
                message = ex.Message;
            }

            return flag;
        }
        private int ExtraerHora(string HORA, string HORA_SUCESO)
        {
            try
            {
                if (HORA_SUCESO != "")
                {
                    var result = Convert.ToDateTime(HORA);
                    string test = result.ToString("HH:mm");

                    var cnt = test.Split(':').Count();

                    if (cnt == 2)
                    {

                        int HOUR = Convert.ToInt32(test.Trim().Split(':')[0]);

                        if (HOUR > 25) throw new FormatoHoraNOException(HORA_SUCESO);

                        return HOUR;
                    }

                    //DateTime FECHA;

                    //if (DateTime.TryParse(HORA, out FECHA))
                    //{
                    //    var dias = (FECHA.Year == 1899) ? 0 : FECHA.Day;

                    //    return (24 * dias) + FECHA.Hour;
                    //}

                    throw new FormatoHoraNOException(HORA_SUCESO);
                }
                else
                {
                    throw new FormatoHoraNOException(HORA_SUCESO);
                }


            }
            catch (Exception)
            {
                throw new FormatoHoraNOException(HORA);
            }
        }
        private int ExtraerMin(string HORA, string HORA_SUCESO)
        {
            try
            {
                if (HORA_SUCESO != "")
                {
                    var result = Convert.ToDateTime(HORA);
                    string test = result.ToString("HH:mm");

                    var cnt = test.Split(':').Count();

                    if (cnt == 2)
                    {
                        int MIN = Convert.ToInt32(test.Trim().Split(':')[1]);

                        if (MIN > 59) throw new FormatoHoraNOException(HORA_SUCESO);

                        return MIN;
                    }

                    //DateTime FECHA;

                    //if (DateTime.TryParse(HORA, out FECHA))
                    //{
                    //    return FECHA.Minute;
                    //}

                    throw new FormatoHoraNOException(HORA_SUCESO);
                }
                else
                {
                    throw new FormatoHoraNOException(HORA_SUCESO);
                }

            }
            catch (Exception)
            {
                throw new FormatoHoraNOException(HORA_SUCESO);
            }
        }
        public class FormatoHoraNOException : Exception
        {
            public FormatoHoraNOException(string HORA)
                : base("Formato de Hora debe ser de 24 horas. Por favor corrija la hora ingresada: " + HORA)
            {

            }
        }

    }
}
