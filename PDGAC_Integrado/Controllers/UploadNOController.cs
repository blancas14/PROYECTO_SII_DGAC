using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class UploadNOController : baseController
    {
        //
        // GET: /UploadNO/
        //[UserSystem]
        //public ActionResult Index()
        //{
        //    T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();

        //    return View(o_Suceso);
        //}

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
            Dictionary<string, object> Mensajes = new Dictionary<string, object>();
            Dictionary<string, object> MensajesError = new Dictionary<string, object>();

            string RutaDocumento = "";

            o_Suceso.FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            if (ModelState.IsValid)
            {
                DateTime FEC_REGIS = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Today.Day);
                bool ok = GuardarDocumento(TXT_NO, FEC_REGIS, out RutaDocumento);

                if (ok)
                {
                    var l_T_GENM_SUCESO_NO = new List<T_GENM_SUCESO_NO>();
                    var l_T_GENM_NOTIFICADOR_NO = new List<T_GENM_NOTIFICADOR_NO>();
                    var l_T_GENM_DATOS_BASICO_NO = new List<T_GENM_DATOS_BASICO_NO>();
                    var l_T_GENM_DATOS_AMBIENTALES_NO = new List<T_GENM_DATOS_AMBIENTALES_NO>();


                    var l_Items = new List<int>();

                    try
                    {                        
                        string fileName = RutaDocumento;

                        using (var excelWorkbook = new XLWorkbook(fileName))
                        {
                            var nonEmptyDataRows = excelWorkbook.Worksheet(1).RowsUsed();

                            foreach (var dataRow in nonEmptyDataRows)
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
                                        o_Suceso_NO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(dataRow.Cell("F").Value.ToString());
                                        //o_Suceso_NO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dataRow.Cell("G").Value.ToString());
                                        o_Suceso_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dataRow.Cell("G").Value.ToString());
                                        //o_Suceso_NO.ID_NATURALEZA_VUELO = DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString());
                                        //o_Suceso_NO.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dataRow.Cell("J").Value.ToString());
                                        o_Suceso_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dataRow.Cell("H").Value.ToString());
                                        o_Suceso_NO.ID_PERSONA_JURIDICA = o_Suceso.FLG_EMPRESA ? o_Suceso.ID_PERSONA_JURIDICA : (DataUtil.ObjectToIntTryParse(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA), VariablesWeb.AuthKey)));
                                        o_Suceso_NO.FLG_CONDICION = Convert.ToInt16(VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO).ToString();
                                                                               
                                        //Datos Aeronave
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO = new T_GENM_DATOS_BASICO_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.MATRICULA = DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(dataRow.Cell("J").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(dataRow.Cell("K").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dataRow.Cell("L").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.RUMBO = DataUtil.ObjectToStringTryParse(dataRow.Cell("M").Value.ToString()).ToUpper();
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.VELOCIDAD = DataUtil.ObjectToDecimal_RoundPlace(dataRow.Cell("N").Value.ToString(), 2);
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.NIVEL_VUELO_ALTITUD = DataUtil.ObjectToIntTryParse(dataRow.Cell("O").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.IAS = DataUtil.ObjectToStringTryParse(dataRow.Cell("P").Value.ToString()).ToUpper();
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.FLG_EDTOPS = Convert.ToBoolean(Convert.ToInt16(DataUtil.ObjectToIntTryParse(dataRow.Cell("Q").Value.ToString().Trim())));
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.FIR = DataUtil.ObjectToStringTryParse(dataRow.Cell("R").Value.ToString()).ToUpper();
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ITEM = DataUtil.ObjectToIntTryParse(dataRow.Cell("A").Value.ToString());

                                        //Datos Meterologicos
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO = new T_GENM_DATOS_AMBIENTALES_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.DIRECCION_AMB = DataUtil.ObjectToIntTryParse(dataRow.Cell("S").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.VELOCIDAD_AMB = DataUtil.ObjectToDecimal_RoundPlace(dataRow.Cell("T").Value.ToString(), 2);
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_NUBE = DataUtil.ObjectToIntTryParse(dataRow.Cell("U").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ALTITUD_AMB = DataUtil.ObjectToDecimal_RoundPlace(dataRow.Cell("V").Value.ToString(), 2);                                        
                                        //o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.UN_OCTAVO_AMB = DataUtil.ObjectToStringTryParse(dataRow.Cell("W").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_PRECIPITACION = DataUtil.ObjectToIntTryParse(dataRow.Cell("W").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_INTENSIDAD = DataUtil.ObjectToIntTryParse(dataRow.Cell("X").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_ESTADO_PISTA = DataUtil.ObjectToIntTryParse(dataRow.Cell("Y").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_CATEGORIA = DataUtil.ObjectToIntTryParse(dataRow.Cell("Z").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.VISIBILIDAD = DataUtil.ObjectToIntTryParse(dataRow.Cell("AA").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_VISIBILIDAD = DataUtil.ObjectToIntTryParse(dataRow.Cell("AB").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_NIEBLA = DataUtil.ObjectToIntTryParse(dataRow.Cell("AC").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_HELADA = DataUtil.ObjectToIntTryParse(dataRow.Cell("AD").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ID_TIPO_TURBULENCIA = DataUtil.ObjectToIntTryParse(dataRow.Cell("AE").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.TEMPERATURA = DataUtil.ObjectToDecimal_RoundPlace(dataRow.Cell("AF").Value.ToString(), 2);                                        
                                        o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO.ITEM = DataUtil.ObjectToIntTryParse(dataRow.Cell("A").Value.ToString());

                                        result = ValidaRegistroNO(o_Suceso_NO, o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO, o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO, o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO);

                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Errores.Add(NumFil.ToString(), "Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            l_Items.Add(o_Suceso_NO.ITEM);
                                            l_T_GENM_SUCESO_NO.Add(o_Suceso_NO);
                                            l_T_GENM_NOTIFICADOR_NO.Add(o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO);
                                            l_T_GENM_DATOS_BASICO_NO.Add(o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO);
                                            l_T_GENM_DATOS_AMBIENTALES_NO.Add(o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO);

                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        Errores.Add(NumFil.ToString(), "Error fila " + NumFil + ": " + ex.Message);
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
                            var l_Recorrer_Lista = l_Items.Distinct().ToList();

                            foreach (int Item in l_Recorrer_Lista)
                            {
                                T_GENM_SUCESO_NO o_Datos_Suceso = l_T_GENM_SUCESO_NO.Where(p => p.ITEM == Item).FirstOrDefault();
                                o_Datos_Suceso.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.Operaciones;
                                o_Datos_Suceso.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_I;
                                o_Datos_Suceso.ID_PERSONA_JURIDICA = o_Suceso.FLG_EMPRESA ? o_Suceso.ID_PERSONA_JURIDICA : (Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey)));
                                o_Datos_Suceso.HORA_SUCESO = o_Datos_Suceso.HOUR.ToString() + ":" + o_Datos_Suceso.MINUTES.ToString();
                                o_Datos_Suceso.FEC_REG = Variables.FechaHoy;
                                o_Datos_Suceso.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_Datos_Suceso.ID_USUARIO = o_Suceso.FLG_EMPRESA ? o_Suceso.ID_USUARIO : ( VariablesWeb.oT_Genm_Usuario.ID_USUARIO );
                                o_Datos_Suceso.FLG_ESTADO = true;

                                //Datos Basico
                                var xEleDatosBasico = new XElement("ROW",
                                    from emp in l_T_GENM_DATOS_BASICO_NO.Where(p => p.ITEM == Item).ToList()
                                    select new XElement("T_GENM_DATOS_BASICO_NO",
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
                                    from emp in l_T_GENM_DATOS_AMBIENTALES_NO.Where(p => p.ITEM == Item).ToList()
                                    select new XElement("T_GENM_DATOS_AMBIENTALES_NO",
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


                                result = new T_GENM_SUCESO_NO_LN().prd_insertar_datos_ops(o_Datos_Suceso, xEleDatosBasico, xEleDatosAmbientales);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    Mensajes.Add(Item.ToString(), Item.ToString() + "*" + result["listaSuceso"].ToString());
                                }
                                else
                                {
                                    MensajesError.Add(Item.ToString(), "El Item N°" + Item.ToString() + "presento problemas. Por favor intente cargarlo nuevamente, en caso presentar el mismo inconveniente comuniquese con el personal encargado");
                                }

                             
                            }

                            ViewBag.Exito = Mensajes;
                            ViewBag.SinExito = MensajesError;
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

            var o_Sucesos = new T_GENM_SUCESO_NO();
            o_Sucesos.l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pj_ssp();
            o_Sucesos.FLG_EMPRESA = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            return View(o_Sucesos);
        }

        private Dictionary<string, object> ValidaRegistroNO(T_GENM_SUCESO_NO o_Suceso_NO, T_GENM_NOTIFICADOR_NO o_Notificador, T_GENM_DATOS_BASICO_NO o_Datos_Basico, T_GENM_DATOS_AMBIENTALES_NO o_Datos_Ambientales)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            result["flag"] = true;
            result["message"] = "";

            //Suceso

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
                if (ValidandoTablas("T_MAE_TITULO_SUCESO_NO", "ID_TITULO_SUCESO_NO", o_Suceso_NO.ID_TITULO_SUCESO_NO) == false)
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
            
            //Datos Basico
            if (o_Datos_Basico.MATRICULA == "")
            {
                result["flag"] = false;
                result["message"] += "La Matricula no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoMatricula(o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.MATRICULA, o_Suceso_NO.ID_PERSONA_JURIDICA, o_Suceso_NO.FLG_CONDICION) == false)
                {
                    result["flag"] = false;
                    result["message"] += "La matricula ingresada en el campo Matricula no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Basico.ID_AERODROMO_ORIGEN == 0)
            {
                result["flag"] = false;
                result["message"] += "La columna LUGAR ORIGEN no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoTablas("T_MAE_AERODROMO", "ID_AERODROMO", o_Datos_Basico.ID_AERODROMO_ORIGEN) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo LUGAR ORIGEN no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Basico.ID_AERODROMO_DESTINO == 0)
            {
                result["flag"] = false;
                result["message"] += "La columna LUGAR DESTINO no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoTablas("T_MAE_AERODROMO", "ID_AERODROMO", o_Datos_Basico.ID_AERODROMO_DESTINO) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo LUGAR DESTINO no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Basico.ID_FASE_VUELO == 0)
            {
                result["flag"] = false;
                result["message"] += "La Fase de Vuelo no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoTablas("T_MAE_FASE_VUELO", "ID_FASE_VUELO", o_Datos_Basico.ID_FASE_VUELO) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo FASE VUELO no está registrado en los controles pendientes. <br/>";
                }
            }

            //Datos Meterologicos

            if (o_Datos_Ambientales.ID_TIPO_NUBE != 0)
            {
                if (ValidandoTablas("T_MAE_TIPO_NUBE", "ID_TIPO_NUBE", o_Datos_Ambientales.ID_TIPO_NUBE) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo TIPO NUBE no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Ambientales.ID_TIPO_PRECIPITACION != 0)
            {
                if (ValidandoTablas("T_MAE_TIPO_PRECIPITACION", "ID_TIPO_PRECIPITACION", o_Datos_Ambientales.ID_TIPO_PRECIPITACION) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo TIPO PRECIPITACION no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Ambientales.ID_TIPO_INTENSIDAD != 0)
            {
                if (ValidandoTablas("T_MAE_TIPO_INTENSIDAD", "ID_TIPO_INTENSIDAD", o_Datos_Ambientales.ID_TIPO_INTENSIDAD) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo TIPO INTENSIDAD no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Ambientales.ID_ESTADO_PISTA != 0)
            {
                if (ValidandoTablas("T_MAE_ESTADO_PISTA", "ID_ESTADO_PISTA", o_Datos_Ambientales.ID_ESTADO_PISTA) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo ESTADO PISTA no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Ambientales.ID_TIPO_CATEGORIA != 0)
            {
                if (ValidandoTablas("T_MAE_TIPO_CATEGORIA", "ID_TIPO_CATEGORIA", o_Datos_Ambientales.ID_TIPO_CATEGORIA) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo TIPO CATEGORIA PISTA no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Ambientales.ID_TIPO_VISIBILIDAD != 0)
            {
                if (ValidandoTablas("T_MAE_TIPO_VISIBILIDAD", "ID_TIPO_VISIBILIDAD", o_Datos_Ambientales.ID_TIPO_VISIBILIDAD) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo CONDICION VISIBILIDAD no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Ambientales.ID_TIPO_NIEBLA != 0)
            {
                if (ValidandoTablas("T_MAE_TIPO_NIEBLA", "ID_TIPO_NIEBLA", o_Datos_Ambientales.ID_TIPO_NIEBLA) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo TIPO NIEBLA no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Ambientales.ID_TIPO_HELADA != 0)
            {
                if (ValidandoTablas("T_MAE_TIPO_HELADA", "ID_TIPO_HELADA", o_Datos_Ambientales.ID_TIPO_HELADA) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo TIPO HELADA no está registrado en los controles pendientes. <br/>";
                }
            }

            if (o_Datos_Ambientales.ID_TIPO_TURBULENCIA != 0)
            {
                if (ValidandoTablas("T_MAE_TIPO_TURBULENCIA", "ID_TIPO_TURBULENCIA", o_Datos_Ambientales.ID_TIPO_TURBULENCIA) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo TIPO TURBULENCIA no está registrado en los controles pendientes. <br/>";
                }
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
                

                foreach (var wsNum in Enumerable.Range(1, 2))
                {
                    var Nombre_Hoja = DataUtil.ObjectToIntTryParse(wsNum) == 1 ? "Datos a Recibir" : "Tablas";
                    var ws = HojaExcel.Worksheets.Add(Nombre_Hoja.ToString());
                }

                //var HojaData = HojaExcel.Worksheets.Add("Datos a Recibir");
                var HojaData = HojaExcel.Worksheets.Worksheet(1);

                //var worksheet = workbook.Worksheet(1);

                var fila = 3;

                HojaData.Cell("A" + fila).SetValue("DATOS DEL SUCESO");
                HojaData.Range("A" + fila + ":H" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //HojaData.Cell("L" + fila).SetValue("DATOS DEL NOTIFICADOR");
                //HojaData.Range("L" + fila + ":M" + fila).Merge().Style
                //                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                //                  .Fill.SetBackgroundColor(XLColor.FromHtml("#B8CCE4"))
                //                  .Font.SetBold(true)
                //                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("I" + fila).SetValue("DATOS DE LA AERONAVE");
                HojaData.Range("I" + fila + ":R" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("S" + fila).SetValue("DATOS METEROLOGICOS");
                HojaData.Range("S" + fila + ":AF" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                ++fila;

                

                HojaData.Row(fila).Height = 60;
                //HojaData.Column(fila).Width = 30;
                HojaData.Cell("A" + fila).SetValue("ITEM \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  ;
                HojaData.Cell("A" + fila).RichText.Substring(7, 16).SetFontColor(XLColor.Red).SetBold();

                HojaData.Cell("B" + fila).SetValue("TITULO DEL SUCESO \r\nDato Obligatorio \r\nProviene de la tabla TBL_TITULO_SUCESO \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("B" + fila).RichText.Substring(20, 16).SetFontColor(XLColor.Red).SetBold();

                HojaData.Cell("C" + fila).SetValue("RAP \r\nDato Obligatorio \r\nProviene de la tabla TBL_RAP \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("C" + fila).RichText.Substring(6, 16).SetFontColor(XLColor.Red).SetBold();

                //HojaData.Cell("C" + fila).Style.Alignment.WrapText = true;

                HojaData.Cell("D" + fila).SetValue("FECHA SUCESO \r\nDato Obligatorio \r\nFormato de fecha dd/mm/yyyy").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("D" + fila).RichText.Substring(15, 16).SetFontColor(XLColor.Red).SetBold();

                HojaData.Cell("E" + fila).SetValue("HORA SUCESO \r\nDato Obligatorio \r\nFormato de 24 horas 00:00").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("E" + fila).RichText.Substring(14, 16).SetFontColor(XLColor.Red).SetBold();

                HojaData.Cell("F" + fila).SetValue("LOC / POS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //HojaData.Cell("G" + fila).SetValue("NUMERO VUELO").Style
                //                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                //                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                //                  .Font.SetBold(true)
                //                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                //                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("G" + fila).SetValue("LUGAR \r\nDato Obligatorio \r\nProviene de la tabla TBL_LUGAR \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("G" + fila).RichText.Substring(8, 16).SetFontColor(XLColor.Red).SetBold();

                //HojaData.Cell("I" + fila).SetValue("NATURALEZA VUELO \r\nProviene de la tabla TBL_NATURALEZA_VUELO \r\nIngresar el valor del columna Codigo").Style
                //                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                //                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                //                  .Font.SetBold(true)
                //                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                //                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);



                HojaData.Cell("H" + fila).SetValue("OBSERVACION SUCESO \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("H" + fila).RichText.Substring(21, 16).SetFontColor(XLColor.Red).SetBold();

                //Datos del Notificador
                //HojaData.Cell("L" + fila).SetValue("FECHA NOTIFICACION \r\nFormato de fecha dd/mm/yyyy").Style
                //                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                //                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                //                  .Font.SetBold(true)
                //                  .Fill.SetBackgroundColor(XLColor.FromHtml("#B8CCE4"))
                //                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //HojaData.Cell("M" + fila).SetValue("FLG_NOTIFICA").Style
                //                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                //                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                //                  .Font.SetBold(true)
                //                  .Fill.SetBackgroundColor(XLColor.FromHtml("#B8CCE4"))
                //                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //Datos de la Aeronave
                HojaData.Cell("I" + fila).SetValue("MATRICULA \r\nDato Obligatorio \r\nProviene de la tabla TBL_MATRICULA \r\nIngresar el valor del columna Matricula").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("I" + fila).RichText.Substring(12, 16).SetFontColor(XLColor.Red).SetBold();

                HojaData.Cell("J" + fila).SetValue("LUGAR ORIGEN \r\nDato Obligatorio \r\nProviene de la tabla TBL_LUGAR \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("J" + fila).RichText.Substring(15, 16).SetFontColor(XLColor.Red).SetBold();

                HojaData.Cell("K" + fila).SetValue("LUGAR DESTINO \r\nDato Obligatorio \r\nProviene de la tabla TBL_LUGAR \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("K" + fila).RichText.Substring(16, 16).SetFontColor(XLColor.Red).SetBold();

                HojaData.Cell("L" + fila).SetValue("FASE VUELO \r\nDato Obligatorio \r\nProviene de la tabla TBL_FASE_VUELO \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("L" + fila).RichText.Substring(13, 16).SetFontColor(XLColor.Red).SetBold();

                HojaData.Cell("M" + fila).SetValue("RUMBO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("N" + fila).SetValue("VELOCIDAD \r\nIngresar solo número Decimal \r\n(punto decimal la coma)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("O" + fila).SetValue("NIVEL VUELO \r\nIngresar solo número Decimal \r\n(punto decimal la coma)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                
                HojaData.Cell("P" + fila).SetValue("IAS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("Q" + fila).SetValue("EDTOPS \r\nIngresar el valor de 1 si es afirmativo \r\nIngresar el valor de 0 si es negativo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("R" + fila).SetValue("FIR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //Datos Ambientales
                HojaData.Cell("S" + fila).SetValue("DIRECCION VIENTO \r\nIngresar solo número Decimal \r\n(punto decimal la coma)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("T" + fila).SetValue("VELOCIDAD VIENTO \r\nIngresar solo número Decimal \r\n(punto decimal la coma)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("U" + fila).SetValue("TIPO NUBE \r\nProviene de la tabla TBL_TIPO_NUBE \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("V" + fila).SetValue("ALTITUD NUBE \r\nIngresar solo número Decimal \r\n(punto decimal la coma)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                //HojaData.Cell("W" + fila).SetValue("UN_OCTAVO_AMB").Style
                //                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                //                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                //                  .Font.SetBold(true)
                //                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                //                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("W" + fila).SetValue("TIPO PRECIPITACION \r\nProviene de la tabla TBL_TIPO_PRECIPITACION \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("X" + fila).SetValue("TIPO INTENSIDAD \r\nProviene de la tabla TBL_TIPO_INTENSIDAD \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("Y" + fila).SetValue("ESTADO PISTA \r\nProviene de la tabla TBL_ESTADO_PISTA \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("Z" + fila).SetValue("TIPO CATEGORIA PISTA \r\nProviene de la tabla TBL_TIPO_CATEGORIA \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AA" + fila).SetValue("VISIBILIDAD \r\nIngresar solo número Decimal \r\n(punto decimal la coma)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AB" + fila).SetValue("CONDICION VISIBILIDAD \r\nProviene de la tabla TBL_TIPO_VISIBILIDAD \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                

                HojaData.Cell("AC" + fila).SetValue("TIPO NIEBLA \r\nProviene de la tabla TBL_TIPO_NIEBLA \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                                
                HojaData.Cell("AD" + fila).SetValue("TIPO HELADA \r\nProviene de la tabla TBL_TIPO_HELADA \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AE" + fila).SetValue("TIPO TURBULENCIA \r\nProviene de la tabla TBL_TIPO_TURBULENCIA \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("AF" + fila).SetValue("TEMPERATURA \r\nIngresar solo número Decimal \r\n(punto decimal la coma)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#92CDDC"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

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
                HojaData.Column(27).AdjustToContents();
                HojaData.Column(28).AdjustToContents();
                HojaData.Column(29).AdjustToContents();
                HojaData.Column(30).AdjustToContents();
                HojaData.Column(31).AdjustToContents();
                HojaData.Column(32).AdjustToContents();
                HojaData.Column(33).AdjustToContents();
                HojaData.Column(34).AdjustToContents();
                HojaData.Column(35).AdjustToContents();
                HojaData.Column(36).AdjustToContents();
                HojaData.Column(37).AdjustToContents();
                HojaData.Column(38).AdjustToContents();
                HojaData.Column(39).AdjustToContents();

                //HojaData.Cell("C" + fila).Style.Alignment.WrapText = true;
                //HojaData.Cell("C" + fila) = true;

                var HojaData2 = HojaExcel.Worksheets.Worksheet(2);

                int Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA), VariablesWeb.AuthKey));
                int Id_Tipo_Suceso = (int)EnumNotificacionObligatoria.NO_TIPO_I;

                var o_Suceso = new T_GENM_SUCESO_NO_LN().prd_get_data_archivo(Id_Persona_Juridica, Id_Tipo_Suceso);

                fila = 3;

                HojaData2.Cell("B" + fila).SetValue("TBL_TITULO_SUCESO:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TITULO_SUCESO_NO item in o_Suceso.l_T_MAE_TITULO_SUCESO_NO)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_TITULO_SUCESO_NO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;
                
                HojaData2.Cell("B" + fila).SetValue("TBL_RAP:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach(T_GENM_HABILITACION item in o_Suceso.l_T_GENM_HABILITACION)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_HABILITACION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)                                  
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_LUGAR:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true); 
 
                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                
                ++fila;

                foreach (T_MAE_AERODROMO item in o_Suceso.l_T_MAE_AERODROMO)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_AERODROMO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)                                  
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)                                  
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_MATRICULA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_GENM_AERONAVE_PA item in o_Suceso.o_T_GENM_DATOS_BASICO_NO.T_GENM_AERONAVE_PA)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.MATRICULA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData2.Cell("D" + fila).SetValue(item.RAZON_SOCIAL).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_FASE_VUELO:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_FASE_VUELO item in o_Suceso.o_T_GENM_DATOS_BASICO_NO.l_T_MAE_FASE_VUELO)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_FASE_VUELO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_TIPO_NUBE:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_NUBE item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.l_T_MAE_TIPO_NUBE)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_TIPO_NUBE).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_TIPO_PRECIPITACION:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_PRECIPITACION item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_PRECIPITACION)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_TIPO_PRECIPITACION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_TIPO_INTENSIDAD:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_INTENSIDAD item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_INTENSIDAD)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_TIPO_INTENSIDAD).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_ESTADO_PISTA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_ESTADO_PISTA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_ESTADO_PISTA)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_ESTADO_PISTA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_TIPO_CATEGORIA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_CATEGORIA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_CATEGORIA)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_TIPO_CATEGORIA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_TIPO_VISIBILIDAD:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_VISIBILIDAD item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_VISIBILIDAD)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_TIPO_VISIBILIDAD).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_TIPO_NIEBLA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_NIEBLA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_NIEBLA)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_TIPO_NIEBLA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_TIPO_HELADA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_HELADA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_HELADA)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_TIPO_HELADA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                ++fila;
                ++fila;

                HojaData2.Cell("B" + fila).SetValue("TBL_TIPO_TURBULENCIA:").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                HojaData2.Cell("C" + fila).SetValue("CODIGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData2.Cell("D" + fila).SetValue("DESCRIPCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                foreach (T_MAE_TIPO_TURBULENCIA item in o_Suceso.o_T_GENM_DATOS_AMBIENTALES_NO.T_MAE_TIPO_TURBULENCIA)
                {
                    HojaData2.Cell("C" + fila).SetValue(item.ID_TIPO_TURBULENCIA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .NumberFormat.SetNumberFormatId(1);

                    HojaData2.Cell("D" + fila).SetValue(item.DESCRIPCION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    ++fila;
                }

                HojaData2.Column(1).AdjustToContents();
                HojaData2.Column(2).AdjustToContents();
                HojaData2.Column(3).AdjustToContents();
                HojaData2.Column(4).AdjustToContents();
                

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
