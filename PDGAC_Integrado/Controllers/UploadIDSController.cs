using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class UploadIDSController : baseController
    {
        //
        // GET: /UploadIDS/
        [UserSystem]
        public ActionResult Index_()
        {
            T_GENM_AERONAVE_IDS o_GENM_AERONAVE_IDS = new T_GENM_AERONAVE_IDS();

            return View(o_GENM_AERONAVE_IDS);
            
        }

        private void ValidarCargaIDS(HttpPostedFileBase TXT_IDS, T_GENM_AERONAVE_IDS o_GENM_AERONAVE_IDS)
        {
            ModelState.Clear();

            if (TXT_IDS == null || TXT_IDS.ContentLength <= 0)
            {
                ModelState.AddModelError("TXT_IDS", "El campo Archivo es obligatorio.");
            }
            if (TXT_IDS.ContentType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" & TXT_IDS.ContentType != "application/vnd.ms-excel")
            {
                ModelState.AddModelError("TXT_IDS", "Solo se permite adjntar archivos .XLSX, .XLS");
            }
        }

        [UserSystem]
        private bool GuardarDocumento_(HttpPostedFileBase Archivo, DateTime FEC_REG, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaIDS"];
                string RutaDocumento = @"\\" + server
                    + @"\" + carpeta;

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

        [UserSystem]
        [HttpPost]
        public ActionResult Index_(HttpPostedFileBase TXT_IDS, T_GENM_AERONAVE_IDS o_GENM_AERONAVE_IDS)
        {
            ValidarCargaIDS(TXT_IDS, o_GENM_AERONAVE_IDS);

            
            Dictionary<string, object> Errores = new Dictionary<string, object>();
            Dictionary<string, object> Excluidos = new Dictionary<string, object>();
            Dictionary<string, object> Mensajes = new Dictionary<string, object>();
            Dictionary<string, object> resultAeronave = new Dictionary<string, object>();
            Dictionary<string, object> resultFalla = new Dictionary<string, object>();
            Dictionary<string, object> resultSuceso = new Dictionary<string, object>();
            Dictionary<string, object> resultCorrectiva = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaExito = new Dictionary<string, object>();

            string RutaDocumento = "";

            if (ModelState.IsValid)
            {
               
                DateTime FEC_REGIS = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Today.Day);
                bool ok = GuardarDocumento(TXT_IDS, FEC_REGIS, out RutaDocumento);

                if (ok)
                {
                    //var l_GENM_HORA = new List<string>();
                    var l_GENM_AERONAVE_IDS = new List<T_GENM_AERONAVE_IDS>();
                    var l_GENM_COMPONENTE_FALLA_IDS = new List<T_GENM_COMPONENTE_FALLA_IDS>();
                    var l_GENM_SUCESO_IDS = new List<T_GENM_SUCESO_AERONAVE_IDS>();
                    var l_GENM_ACCION_CORRECTIVA_IDS = new List<T_GENM_ACCION_CORRECTIVA_IDS>();
                   

                    try
                    {
                        int NumFil = 0;

                        string fileName = RutaDocumento;

                        using (var excelWorkbook = new XLWorkbook(fileName))
                        {
                            var nonEmptyDataRows = excelWorkbook.Worksheet(1).RowsUsed();
                            /*var nonEmptyDataRows = excelWorkbook.Worksheet(1);

                            var x = nonEmptyDataRows.Cell("B10").Value;
                            var xa = nonEmptyDataRows.Cell("B11").Value;
                            var xe = nonEmptyDataRows.Cell("B14").Value;
                            var xv = nonEmptyDataRows.Cell("B17").Value;

                            var ee = "";
                                          */            
                            foreach (var dataRow in nonEmptyDataRows)
                            {
                                ++NumFil;

                                try
                                {
                                    //for row number check
                                    if (dataRow.RowNumber() > 9)
                                    {
                                        T_GENM_AERONAVE_IDS O_IDS = new T_GENM_AERONAVE_IDS();
                                        O_IDS.ITEM = dataRow.Cell("A").Value.ToString();                                        
                                        //O_IDS.XFECHA_REGISTRO = dataRow.Cell("C").Value.ToString();
                                        O_IDS.XFECHA_REGISTRO = dataRow.Cell("B").Value.ToString();
                                        O_IDS.HORA_REGISTRO = dataRow.Cell("D").Value.ToString();
                                        O_IDS.MATRICULA = dataRow.Cell("E").Value.ToString();
                                        O_IDS.XID_FUNCIONAMIENTO_IDS = dataRow.Cell("O").Value.ToString();
                                        O_IDS.NUMERO_EXPEDIENTE = dataRow.Cell("R").Value.ToString();

                                        T_GENM_COMPONENTE_FALLA_IDS O_FALLA_IDS = new T_GENM_COMPONENTE_FALLA_IDS();
                                        O_FALLA_IDS.XID_CODIGO_ATA = dataRow.Cell("L").Value.ToString();
                                        O_FALLA_IDS.XID_SUB_CODIGO_ATA = dataRow.Cell("M").Value.ToString();
                                        O_FALLA_IDS.NOMBRE = dataRow.Cell("K").Value.ToString();
                                        O_FALLA_IDS.ITEM = dataRow.Cell("A").Value.ToString();

                                        T_GENM_SUCESO_AERONAVE_IDS O_SUCESO_IDS = new T_GENM_SUCESO_AERONAVE_IDS();
                                        O_SUCESO_IDS.OBS_SUCESO_1 = dataRow.Cell("J").Value.ToString();
                                        O_SUCESO_IDS.ITEM = dataRow.Cell("A").Value.ToString();

                                        T_GENM_ACCION_CORRECTIVA_IDS O_CORRECTIVA_IDS = new T_GENM_ACCION_CORRECTIVA_IDS();
                                        O_CORRECTIVA_IDS.OBS_CORRECTIVA_1 = dataRow.Cell("Q").Value.ToString();
                                        O_CORRECTIVA_IDS.ITEM = dataRow.Cell("A").Value.ToString();

                                        Dictionary<string, object> result = ValidaRegistroIDS(O_IDS, O_FALLA_IDS);

                                        if(!Convert.ToBoolean(result["flag"]))
                                        {
                                            Errores.Add(NumFil.ToString(), "Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            l_GENM_AERONAVE_IDS.Add(O_IDS);
                                            l_GENM_COMPONENTE_FALLA_IDS.Add(O_FALLA_IDS);
                                            l_GENM_SUCESO_IDS.Add(O_SUCESO_IDS);
                                            l_GENM_ACCION_CORRECTIVA_IDS.Add(O_CORRECTIVA_IDS);
                                        }

                                    }
                                }
                                catch (Exception ex)
                                {
                                    Errores.Add(NumFil.ToString(), "Error fila " + NumFil + ": " + ex.Message);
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
                        BorrarDocumento(RutaDocumento);
                        ViewBag.ErroresCargaIDS = Errores;
                    }
                    else
                    {
                        // insertamos el registro
                        //var NumRow = 0;
                        try
                        {
                            if (l_GENM_AERONAVE_IDS != null)
                            {
                                foreach (var item in l_GENM_AERONAVE_IDS)
                                {
                                    item.FEC_REG = Variables.FechaHoy;
                                    item.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    item.FECH_REGISTRO = Convert.ToDateTime(item.XFECHA_REGISTRO);
                                    item.HORA_REGISTRO = Convert.ToDateTime(item.HORA_REGISTRO).ToString("hh:mm");
                                    item.ID_FUNCIONAMIENTO_IDS = Convert.ToInt32(item.XID_FUNCIONAMIENTO_IDS);
                                    resultAeronave = new T_GENM_AERONAVE_IDS_LN().prd_inserta_archivo_aero_ids(item);

                                    if (!Convert.ToBoolean(resultAeronave["flag"]))
                                    {
                                        BorrarDocumento(RutaDocumento);
                                        listaError.Add("*", resultAeronave["message"].ToString());
                                        ViewBag.Errores = listaError;                                        
                                    }
                                    else
                                    {
                                        foreach (var item1 in l_GENM_COMPONENTE_FALLA_IDS.Where(p => p.ITEM == item.ITEM).ToList())
                                        {
                                            item1.FEC_REG = Variables.FechaHoy;
                                            item1.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            item1.ID_AERONAVE_IDS = Convert.ToInt32(resultAeronave["Id_Aeronave_IDS"].ToString());
                                            item1.ID_COMPONENTE_PARTE_IDS = (int)EnumCompoParteIDS.Id_Otro;
                                            resultFalla = new T_GENM_COMPONENTE_FALLA_IDS_LN().prd_inserta_archivo_falla_ids(item1);

                                            if (!Convert.ToBoolean(resultFalla["flag"]))
                                            {
                                                BorrarDocumento(RutaDocumento);
                                                listaError.Add("*", resultFalla["message"].ToString());
                                                ViewBag.Errores = listaError;
                                            }
                                        }

                                        foreach (var item2 in l_GENM_SUCESO_IDS.Where(p => p.ITEM == item.ITEM).ToList())
                                        {
                                            item2.FEC_REG = Variables.FechaHoy;
                                            item2.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            item2.ID_AERONAVE_IDS = Convert.ToInt32(resultAeronave["Id_Aeronave_IDS"].ToString());
                                            item2.ID_CAUSA_FALLO_IDS = (int)EnumCausaFalloIDS.Id_Otra;
                                            resultSuceso = new T_GENM_SUCESO_AERONAVE_IDS_LN().prd_inserta_archivo_suceso_ids(item2);

                                            if (!Convert.ToBoolean(resultSuceso["flag"]))
                                            {
                                                BorrarDocumento(RutaDocumento);
                                                listaError.Add("*", resultSuceso["message"].ToString());
                                                ViewBag.Errores = listaError;
                                            }
                                        }

                                        foreach(var item3 in l_GENM_ACCION_CORRECTIVA_IDS.Where(p => p.ITEM == item.ITEM).ToList())
                                        {
                                            item3.FEC_REG = Variables.FechaHoy;
                                            item3.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            item3.ID_AERONAVE_IDS = Convert.ToInt32(resultAeronave["Id_Aeronave_IDS"].ToString());
                                            item3.ID_CARGO_IDS = (int)EnumCargoIDS.Id_Otro;
                                            item3.ID_SITUACION_IDS = (int)EnumSituacionIDS.Id_No;
                                            resultCorrectiva = new T_GENM_ACCION_CORRECTIVA_IDS_LN().prd_inserta_archivo_correc_ids(item3);

                                            if (!Convert.ToBoolean(resultCorrectiva["flag"]))
                                            {
                                                BorrarDocumento(RutaDocumento);
                                                listaError.Add("*", resultCorrectiva["message"].ToString());
                                                ViewBag.Errores = listaError;
                                            }
                                        }

                                    }

                                    listaExito.Add(item.ITEM, "El Item Nº " + item.ITEM + " con Matricula " + item.MATRICULA + " se registro con éxito");                                    

                                }
                            }

                            ViewBag.Exito = listaExito;
                            
                        }
                        catch (Exception ex)
                        {
                            BorrarDocumento(RutaDocumento);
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

           
            return View();
        }

        private Dictionary<string, object> ValidaRegistroIDS(T_GENM_AERONAVE_IDS O_IDS, T_GENM_COMPONENTE_FALLA_IDS O_FALLA_IDS)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            result["flag"] = true;
            result["message"] = "";

            if (O_IDS.MATRICULA == "")
            {
                result["flag"] = false;
                result["message"] += "La matricula no es válido";
            }
            if (O_IDS.XID_FUNCIONAMIENTO_IDS == "" || O_IDS.XID_FUNCIONAMIENTO_IDS == "0")
            {
                result["flag"] = false;
                result["message"] += "El código de fase de vuelo no es válido";
            }
            if (O_FALLA_IDS.XID_CODIGO_ATA == "")
            {
                result["flag"] = false;
                result["message"] += "El código ATA no es válido";
            }
            

            return result;
        }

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

            bool flg_empresa = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            int id_persona_juridica = flg_empresa ? o_Suceso.ID_PERSONA_JURIDICA : (DataUtil.ObjectToIntTryParse(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA), VariablesWeb.AuthKey)));
            string flg_condicion = Convert.ToInt16(VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO).ToString();

            if (ModelState.IsValid)
            {
                DateTime FEC_REGIS = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Today.Day);
                bool ok = GuardarDocumento(TXT_NO, FEC_REGIS, out RutaDocumento);

                if (ok)
                {
                    var l_T_GENM_SUCESO_NO = new List<T_GENM_SUCESO_NO>();
                    var l_T_GENM_NOTIFICADOR_NO = new List<T_GENM_NOTIFICADOR_NO>();
                    var l_T_GENM_DATOS_BASICO_NO = new List<T_GENM_DATOS_BASICO_NO>();
                    var l_T_GENM_DATOS_HELICE_NO = new List<T_GENM_DATOS_HELICE_NO>();
                    var l_T_GENM_DATOS_HELICOPTERO_NO = new List<T_GENM_DATOS_HELICOPTERO_NO>();

                    var l_T_GENM_DATOS_AMBIENTALES_NO = new List<T_GENM_DATOS_AMBIENTALES_NO>();

                    var l_Items = new List<int>();

                    try
                    {
                        string fileName = RutaDocumento;

                        using (var excelWorkbook = new XLWorkbook(fileName))
                        {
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
                                        o_Suceso_NO.LOCALIZACION_POSICION = DataUtil.ObjectToStringTryParse(dataRow.Cell("F").Value.ToString());
                                        //o_Suceso_NO.NUMERO_VUELO = DataUtil.ObjectToStringTryParse(dataRow.Cell("G").Value.ToString());
                                        o_Suceso_NO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dataRow.Cell("G").Value.ToString());
                                        //o_Suceso_NO.ID_NATURALEZA_VUELO = DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString());
                                        //o_Suceso_NO.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dataRow.Cell("J").Value.ToString());
                                        o_Suceso_NO.OBS_SUCESO = DataUtil.ObjectToStringTryParse(dataRow.Cell("H").Value.ToString());
                                        o_Suceso_NO.ID_PERSONA_JURIDICA = id_persona_juridica;
                                        o_Suceso_NO.FLG_CONDICION = flg_condicion;

                                        result = ValidaSuceso(o_Suceso_NO);

                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Errores.Add("Hoja: Datos Suceso" + NumFil.ToString(), "Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            l_Items.Add(o_Suceso_NO.ITEM);
                                            l_T_GENM_SUCESO_NO.Add(o_Suceso_NO);
                                            //l_T_GENM_NOTIFICADOR_NO.Add(o_Suceso_NO.o_T_GENM_NOTIFICADOR_NO);
                                            //l_T_GENM_DATOS_BASICO_NO.Add(o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO);
                                            //l_T_GENM_DATOS_AMBIENTALES_NO.Add(o_Suceso_NO.o_T_GENM_DATOS_AMBIENTALES_NO);

                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        Errores.Add(NumFil.ToString(), "Error fila " + NumFil + ": " + ex.Message);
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
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_PROCEDIMIENTO = DataUtil.ObjectToIntTryParse(dataRow.Cell("F").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dataRow.Cell("G").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSN_HORA = ExtraerHora(DataUtil.ObjectToStringTryParse(dataRow.Cell("G").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.HORA_TSN_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSN_MINUTO = ExtraerMin(DataUtil.ObjectToStringTryParse(dataRow.Cell("G").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.HORA_TSN_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSN_CICLO = DataUtil.ObjectToIntTryParse(dataRow.Cell("H").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.HORA_TSLMC_HORA = DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSLMC_HORA = ExtraerHora(DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.HORA_TSLMC_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSLMC_MINUTO = ExtraerMin(DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.HORA_TSLMC_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.TSLMC_CICLO = DataUtil.ObjectToIntTryParse(dataRow.Cell("J").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO.ID_CAUSA_FALLO_IDS = DataUtil.ObjectToIntTryParse(dataRow.Cell("K").Value.ToString());
                                        

                                        result = ValidaAeronave(o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO, id_persona_juridica, flg_condicion);

                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Errores.Add(NumFil.ToString(), "Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            l_T_GENM_DATOS_BASICO_NO.Add(o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO);
                                            
                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        Errores.Add(NumFil.ToString(), "Error fila " + NumFil + ": " + ex.Message);
                                    }

                                }

                            }

                            var DataMotor = excelWorkbook.Worksheet(3).RowsUsed();

                            foreach (var dataRow in DataMotor)
                            {

                                if (dataRow.RowNumber() >= 5)
                                {
                                    var NumFil = dataRow.RowNumber();

                                    //++NumFil;

                                    try
                                    {
                                        //Datos Suceso
                                        T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO = new T_GENM_DATOS_MOTOR_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.ITEM = DataUtil.ObjectToIntTryParse(dataRow.Cell("A").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dataRow.Cell("B").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dataRow.Cell("C").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.TSN_HORA = ExtraerHora(DataUtil.ObjectToStringTryParse(dataRow.Cell("C").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.HORA_TSN_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.TSN_MINUTO = ExtraerMin(DataUtil.ObjectToStringTryParse(dataRow.Cell("D").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.HORA_TSN_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.HORA_TSO_HORA = DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.TSO_HORA = ExtraerHora(DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.HORA_TSO_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.TSO_MINUTO = ExtraerMin(DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.HORA_TSO_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO.MATRICULA = DataUtil.ObjectToStringTryParse(dataRow.Cell("B").Value.ToString());

                                        result = ValidaMotor(o_Suceso_NO.o_T_GENM_DATOS_MOTOR_NO, id_persona_juridica, flg_condicion);

                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Errores.Add(NumFil.ToString(), "Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            l_T_GENM_DATOS_BASICO_NO.Add(o_Suceso_NO.o_T_GENM_DATOS_BASICO_NO);

                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        Errores.Add(NumFil.ToString(), "Error fila " + NumFil + ": " + ex.Message);
                                    }

                                }

                            }
                            
                            //Helice
                            var DataHelice = excelWorkbook.Worksheet(4).RowsUsed();

                            foreach (var dataRow in DataHelice)
                            {

                                if (dataRow.RowNumber() >= 5)
                                {
                                    var NumFil = dataRow.RowNumber();

                                    //++NumFil;

                                    try
                                    {
                                        //Datos Suceso
                                        T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO = new T_GENM_DATOS_HELICE_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.ITEM = DataUtil.ObjectToIntTryParse(dataRow.Cell("A").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dataRow.Cell("B").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dataRow.Cell("C").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.TSN_HORA = ExtraerHora(DataUtil.ObjectToStringTryParse(dataRow.Cell("C").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.HORA_TSN_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.TSN_MINUTO = ExtraerMin(DataUtil.ObjectToStringTryParse(dataRow.Cell("D").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.HORA_TSN_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.HORA_TSO_HORA = DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.TSO_HORA = ExtraerHora(DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.HORA_TSO_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.TSO_MINUTO = ExtraerMin(DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.HORA_TSO_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO.MATRICULA = DataUtil.ObjectToStringTryParse(dataRow.Cell("B").Value.ToString());

                                        result = ValidaHelice(o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO, id_persona_juridica, flg_condicion);

                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Errores.Add(NumFil.ToString(), "Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            l_T_GENM_DATOS_HELICE_NO.Add(o_Suceso_NO.o_T_GENM_DATOS_HELICE_NO);

                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        Errores.Add(NumFil.ToString(), "Error fila " + NumFil + ": " + ex.Message);
                                    }

                                }

                            }

                            //Helicoptero
                            var DataHelicoptero = excelWorkbook.Worksheet(5).RowsUsed();

                            foreach (var dataRow in DataHelicoptero)
                            {

                                if (dataRow.RowNumber() >= 5)
                                {
                                    var NumFil = dataRow.RowNumber();

                                    //++NumFil;

                                    try
                                    {
                                        //Datos Suceso
                                        T_GENM_SUCESO_NO o_Suceso_NO = new T_GENM_SUCESO_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO = new T_GENM_DATOS_HELICOPTERO_NO();
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.ITEM = DataUtil.ObjectToIntTryParse(dataRow.Cell("A").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.NUMERO_SERIE = DataUtil.ObjectToStringTryParse(dataRow.Cell("B").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.HORA_TSN_HORA = DataUtil.ObjectToStringTryParse(dataRow.Cell("C").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.TSN_HORA = ExtraerHora(DataUtil.ObjectToStringTryParse(dataRow.Cell("C").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.HORA_TSN_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.TSN_MINUTO = ExtraerMin(DataUtil.ObjectToStringTryParse(dataRow.Cell("D").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.HORA_TSN_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.HORA_TSO_HORA = DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.TSO_HORA = ExtraerHora(DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.HORA_TSO_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.TSO_MINUTO = ExtraerMin(DataUtil.ObjectToStringTryParse(dataRow.Cell("I").Value.ToString()), o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.HORA_TSO_HORA);
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.TSN_CICLOS = DataUtil.ObjectToIntTryParse(dataRow.Cell("I").Value.ToString());
                                        o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO.MATRICULA = DataUtil.ObjectToStringTryParse(dataRow.Cell("B").Value.ToString());

                                        result = ValidaHelicoptero(o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO, id_persona_juridica, flg_condicion);

                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Errores.Add(NumFil.ToString(), "Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            l_T_GENM_DATOS_HELICOPTERO_NO.Add(o_Suceso_NO.o_T_GENM_DATOS_HELICOPTERO_NO);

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
                                o_Datos_Suceso.ID_USUARIO = o_Suceso.FLG_EMPRESA ? o_Suceso.ID_USUARIO : (VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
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


        [UserSystem]
        public ActionResult DownloadExcel()
        {
            var HojaExcel = new XLWorkbook();

            var name_excel = "Archivo para cargar Formulario IDS";

            try
            {
                foreach (var wsNum in Enumerable.Range(1, 10))
                {
                    var Nombre_Hoja = DataUtil.ObjectToIntTryParse(wsNum) == 1 ? "Datos Suceso" 
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 2 ? "Datos Aeronave" 
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 3 ? "Datos Motor" 
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 4 ? "Datos Helice" 
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 5 ? "Datos Helicoptero" 
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 6 ? "Datos Naturaleza Falla" 
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 7 ? "Datos Accion Correctiva" 
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 8 ? "Datos Componente Parte" 
                        : (DataUtil.ObjectToIntTryParse(wsNum) == 9 ? "Datos Accion Preventiva" : "Tablas"))))))));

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

                HojaAeronave.Cell("F" + fila).SetValue("P. Emergencia \r\nDato Obligatorio \r\nProviene de la tabla TBL_PROCEDIMIENTO \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("F" + fila).RichText.Substring(13, 19).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("G" + fila).SetValue("TSN (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("G" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("H" + fila).SetValue("TSN (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("H" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("I" + fila).SetValue("TSLMC (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("I" + fila).RichText.Substring(13, 20).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("J" + fila).SetValue("TSLMC (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("J" + fila).RichText.Substring(13, 20).SetFontColor(XLColor.Red).SetBold();

                HojaAeronave.Cell("K" + fila).SetValue("CAUSA O FALLA \r\nDato Obligatorio \r\nProviene de la tabla TBL_CAUSA_FALLO_IDS \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaAeronave.Cell("K" + fila).RichText.Substring(13, 20).SetFontColor(XLColor.Red).SetBold();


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
                var HojaMotor = HojaExcel.Worksheets.Worksheet(3);

                fila = 3;

                HojaMotor.Cell("A" + fila).SetValue("DATOS DEL MOTOR DE LA AERONAVE");
                HojaMotor.Range("A" + fila + ":G" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaMotor.Row(fila).Height = 60;

                HojaMotor.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar el codigo \r\ndel suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaMotor.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaMotor.Cell("B" + fila).SetValue("SERIE \r\nDato Obligatorio \r\nIngresar el número \r\nde serie del motor").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaMotor.Cell("B" + fila).RichText.Substring(5, 19).SetFontColor(XLColor.Red).SetBold();

                HojaMotor.Cell("C" + fila).SetValue("TSN (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaMotor.Cell("C" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaMotor.Cell("D" + fila).SetValue("TSN (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaMotor.Cell("D" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaMotor.Cell("E" + fila).SetValue("TSO (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaMotor.Cell("E" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaMotor.Cell("F" + fila).SetValue("TSO (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaMotor.Cell("F" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaMotor.Cell("G" + fila).SetValue("MATRICULA \r\nDato Obligatorio \r\nProviene de la tabla TBL_MATRICULA \r\nIngresar el valor de la columna Matricula").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaMotor.Cell("G" + fila).RichText.Substring(12, 16).SetFontColor(XLColor.Red).SetBold();

                HojaMotor.Column(1).AdjustToContents();
                HojaMotor.Column(2).AdjustToContents();
                HojaMotor.Column(3).AdjustToContents();
                HojaMotor.Column(4).AdjustToContents();
                HojaMotor.Column(5).AdjustToContents();
                HojaMotor.Column(6).AdjustToContents();
                HojaMotor.Column(7).AdjustToContents();

                //Helice
                var HojaHelice = HojaExcel.Worksheets.Worksheet(4);

                fila = 3;

                HojaHelice.Cell("A" + fila).SetValue("DATOS DEL HELICE DE LA AERONAVE");
                HojaHelice.Range("A" + fila + ":G" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaHelice.Row(fila).Height = 60;

                HojaHelice.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar el codigo \r\ndel suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelice.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelice.Cell("B" + fila).SetValue("SERIE \r\nDato Obligatorio \r\nIngresar el número \r\nde serie del motor").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelice.Cell("B" + fila).RichText.Substring(5, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelice.Cell("C" + fila).SetValue("TSN (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelice.Cell("C" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelice.Cell("D" + fila).SetValue("TSN (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelice.Cell("D" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelice.Cell("E" + fila).SetValue("TSO (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelice.Cell("E" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelice.Cell("F" + fila).SetValue("TSO (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelice.Cell("F" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelice.Cell("G" + fila).SetValue("MATRICULA \r\nDato Obligatorio \r\nProviene de la tabla TBL_MATRICULA \r\nIngresar el valor de la columna Matricula").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelice.Cell("G" + fila).RichText.Substring(12, 16).SetFontColor(XLColor.Red).SetBold();

                HojaHelice.Column(1).AdjustToContents();
                HojaHelice.Column(2).AdjustToContents();
                HojaHelice.Column(3).AdjustToContents();
                HojaHelice.Column(4).AdjustToContents();
                HojaHelice.Column(5).AdjustToContents();
                HojaHelice.Column(6).AdjustToContents();
                HojaHelice.Column(7).AdjustToContents();

                //Helicoptero
                var HojaHelicoptero = HojaExcel.Worksheets.Worksheet(5);

                fila = 3;

                HojaHelicoptero.Cell("A" + fila).SetValue("DATOS DEL HELICE DE LA AERONAVE");
                HojaHelicoptero.Range("A" + fila + ":G" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaHelicoptero.Row(fila).Height = 60;

                HojaHelicoptero.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar el codigo \r\ndel suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelicoptero.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelicoptero.Cell("B" + fila).SetValue("SERIE \r\nDato Obligatorio \r\nIngresar el número \r\nde serie del motor").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelicoptero.Cell("B" + fila).RichText.Substring(5, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelicoptero.Cell("C" + fila).SetValue("TSN (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelicoptero.Cell("C" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelicoptero.Cell("D" + fila).SetValue("TSN (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelicoptero.Cell("D" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelicoptero.Cell("E" + fila).SetValue("TSO (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelicoptero.Cell("E" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelicoptero.Cell("F" + fila).SetValue("TSO (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelicoptero.Cell("F" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaHelicoptero.Cell("G" + fila).SetValue("MATRICULA \r\nDato Obligatorio \r\nProviene de la tabla TBL_MATRICULA \r\nIngresar el valor de la columna Matricula").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaHelicoptero.Cell("G" + fila).RichText.Substring(12, 16).SetFontColor(XLColor.Red).SetBold();

                HojaHelicoptero.Column(1).AdjustToContents();
                HojaHelicoptero.Column(2).AdjustToContents();
                HojaHelicoptero.Column(3).AdjustToContents();
                HojaHelicoptero.Column(4).AdjustToContents();
                HojaHelicoptero.Column(5).AdjustToContents();
                HojaHelicoptero.Column(6).AdjustToContents();
                HojaHelicoptero.Column(7).AdjustToContents();

                //Naturaleza
                var HojaNaturaleza = HojaExcel.Worksheets.Worksheet(6);

                fila = 3;
                
                HojaNaturaleza.Cell("A" + fila).SetValue("DATOS NATURALEZA DE FALLA (SISTEMA INVOLUCRADO)");
                HojaNaturaleza.Range("A" + fila + ":N" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                
                ++fila;

                HojaNaturaleza.Row(fila).Height = 60;

                HojaNaturaleza.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar el codigo \r\ndel suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaNaturaleza.Cell("B" + fila).SetValue("CODIGO ATA \r\nDato Obligatorio \r\nProviene de la tabla TBL_ATA \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("B" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaNaturaleza.Cell("C" + fila).SetValue("CODIGO SUBATA \r\nDato Obligatorio \r\nProviene de la tabla TBL_ATA \r\nIngresar el valor de la columna SubCodigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("C" + fila).RichText.Substring(13, 19).SetFontColor(XLColor.Red).SetBold();

                HojaNaturaleza.Cell("D" + fila).SetValue("SISTEMA \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("D" + fila).RichText.Substring(7, 19).SetFontColor(XLColor.Red).SetBold();

                HojaNaturaleza.Cell("E" + fila).SetValue("NOMBRE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("E" + fila).RichText.Substring(6, 19).SetFontColor(XLColor.Red).SetBold();
                
                HojaNaturaleza.Cell("F" + fila).SetValue("FABRICANTE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("F" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();
                
                HojaNaturaleza.Cell("G" + fila).SetValue("MODELO \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("G" + fila).RichText.Substring(6, 19).SetFontColor(XLColor.Red).SetBold();
                
                HojaNaturaleza.Cell("H" + fila).SetValue("SERIE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("H" + fila).RichText.Substring(5, 19).SetFontColor(XLColor.Red).SetBold();
                
                HojaNaturaleza.Cell("I" + fila).SetValue("NUMERO PARTE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("I" + fila).RichText.Substring(12, 19).SetFontColor(XLColor.Red).SetBold();
                
                HojaNaturaleza.Cell("J" + fila).SetValue("TSN (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("J" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaNaturaleza.Cell("K" + fila).SetValue("TSN (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("K" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaNaturaleza.Cell("L" + fila).SetValue("TSO (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("L" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaNaturaleza.Cell("M" + fila).SetValue("TSO (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("M" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaNaturaleza.Cell("N" + fila).SetValue("ESTADO \r\nDato Obligatorio \r\nProviene de la tabla TBL_ESTADO \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaNaturaleza.Cell("N" + fila).RichText.Substring(6, 19).SetFontColor(XLColor.Red).SetBold();
                
                HojaNaturaleza.Column(1).AdjustToContents();
                HojaNaturaleza.Column(2).AdjustToContents();
                HojaNaturaleza.Column(3).AdjustToContents();
                HojaNaturaleza.Column(4).AdjustToContents();
                HojaNaturaleza.Column(5).AdjustToContents();
                HojaNaturaleza.Column(6).AdjustToContents();
                HojaNaturaleza.Column(7).AdjustToContents();
                HojaNaturaleza.Column(8).AdjustToContents();
                HojaNaturaleza.Column(9).AdjustToContents();
                HojaNaturaleza.Column(10).AdjustToContents();
                HojaNaturaleza.Column(11).AdjustToContents();
                HojaNaturaleza.Column(12).AdjustToContents();
                HojaNaturaleza.Column(13).AdjustToContents();
                HojaNaturaleza.Column(14).AdjustToContents();

                //Accion Correctiva
                var HojaCorrectiva = HojaExcel.Worksheets.Worksheet(7);

                fila = 3;

                HojaCorrectiva.Cell("A" + fila).SetValue("DATOS ACCIÓN CORRECTIVA");
                HojaCorrectiva.Range("A" + fila + ":I" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaCorrectiva.Row(fila).Height = 60;

                HojaCorrectiva.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar el codigo \r\ndel suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaCorrectiva.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaCorrectiva.Cell("B" + fila).SetValue("REALIZO CORRECION \r\nDato Obligatorio \r\nProviene de la tabla TBL_LUGAR \r\nIngresar el valor del columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaCorrectiva.Cell("B" + fila).RichText.Substring(17, 19).SetFontColor(XLColor.Red).SetBold();

                HojaCorrectiva.Cell("C" + fila).SetValue("NOMBRE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaCorrectiva.Cell("C" + fila).RichText.Substring(6, 19).SetFontColor(XLColor.Red).SetBold();

                HojaCorrectiva.Cell("D" + fila).SetValue("NRO LICENCIA \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaCorrectiva.Cell("D" + fila).RichText.Substring(12, 19).SetFontColor(XLColor.Red).SetBold();
                
                HojaCorrectiva.Cell("E" + fila).SetValue("EMPRESA \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaCorrectiva.Cell("E" + fila).RichText.Substring(7, 19).SetFontColor(XLColor.Red).SetBold();

                HojaCorrectiva.Cell("F" + fila).SetValue("CERTIFICADO \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaCorrectiva.Cell("F" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaCorrectiva.Cell("G" + fila).SetValue("OBS. CORRECTIVA \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaCorrectiva.Cell("G" + fila).RichText.Substring(15, 19).SetFontColor(XLColor.Red).SetBold();

                HojaCorrectiva.Cell("H" + fila).SetValue("DOC. REFERENCIA \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaCorrectiva.Cell("H" + fila).RichText.Substring(15, 19).SetFontColor(XLColor.Red).SetBold();

                HojaCorrectiva.Cell("I" + fila).SetValue("CAMBIO / INSTALACION \r\nCOMPONENTE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaCorrectiva.Cell("I" + fila).RichText.Substring(33, 19).SetFontColor(XLColor.Red).SetBold();

                HojaCorrectiva.Column(1).AdjustToContents();
                HojaCorrectiva.Column(2).AdjustToContents();
                HojaCorrectiva.Column(3).AdjustToContents();
                HojaCorrectiva.Column(4).AdjustToContents();
                HojaCorrectiva.Column(5).AdjustToContents();
                HojaCorrectiva.Column(6).AdjustToContents();
                HojaCorrectiva.Column(7).AdjustToContents();
                HojaCorrectiva.Column(8).AdjustToContents();
                HojaCorrectiva.Column(9).AdjustToContents();
                
                //COMPONENTE PARTE
                var HojaComponente = HojaExcel.Worksheets.Worksheet(8);

                fila = 3;

                HojaComponente.Cell("A" + fila).SetValue("DATOS NATURALEZA DE FALLA (SISTEMA INVOLUCRADO)");
                HojaComponente.Range("A" + fila + ":K" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                ++fila;

                HojaComponente.Row(fila).Height = 60;

                HojaComponente.Cell("A" + fila).SetValue("COD SUCESO \r\nDato Obligatorio \r\nIngresar el codigo \r\ndel suceso").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("A" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Cell("B" + fila).SetValue("NOMBRE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("B" + fila).RichText.Substring(6, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Cell("C" + fila).SetValue("FABRICANTE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("C" + fila).RichText.Substring(10, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Cell("D" + fila).SetValue("MODELO \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("D" + fila).RichText.Substring(6, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Cell("E" + fila).SetValue("SERIE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("E" + fila).RichText.Substring(5, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Cell("F" + fila).SetValue("NUMERO PARTE \r\nDato Obligatorio").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("F" + fila).RichText.Substring(12, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Cell("G" + fila).SetValue("TSN (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("G" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Cell("H" + fila).SetValue("TSN (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("H" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Cell("I" + fila).SetValue("TSO (HORAS) \r\nDato Obligatorio \r\nFormato de 24 horas 00:00 \r\n(HH:MM)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("I" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Cell("J" + fila).SetValue("TSO (CICLO) \r\nDato Obligatorio \r\nIngresar solo numeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("J" + fila).RichText.Substring(11, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Cell("K" + fila).SetValue("ESTADO \r\nDato Obligatorio \r\nProviene de la tabla TBL_ESTADO \r\nIngresar el valor de la columna Codigo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#A9D08E"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaComponente.Cell("K" + fila).RichText.Substring(6, 19).SetFontColor(XLColor.Red).SetBold();

                HojaComponente.Column(1).AdjustToContents();
                HojaComponente.Column(2).AdjustToContents();
                HojaComponente.Column(3).AdjustToContents();
                HojaComponente.Column(4).AdjustToContents();
                HojaComponente.Column(5).AdjustToContents();
                HojaComponente.Column(6).AdjustToContents();
                HojaComponente.Column(7).AdjustToContents();
                HojaComponente.Column(8).AdjustToContents();
                HojaComponente.Column(9).AdjustToContents();
                HojaComponente.Column(10).AdjustToContents();
                HojaComponente.Column(11).AdjustToContents();

                var HojaData9 = HojaExcel.Worksheets.Worksheet(9);

                var HojaData10 = HojaExcel.Worksheets.Worksheet(10);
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

        [UserSystem]
        [HttpPost]
        public ActionResult IndexAntiguo(HttpPostedFileBase TXT_IDS, T_GENM_AERONAVE_IDS o_GENM_AERONAVE_IDS)
        {
            
            Dictionary<string, object> Errores = new Dictionary<string, object>();
            Dictionary<string, object> Excluidos = new Dictionary<string, object>();

            string RutaDocumento = "";
            
            try
            {
                string filepath = @"D:\cta_victor\ECCAIRS-Aviation-v.4.1.0.6\prueba.xml";

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(filepath);

                string fileName = RutaDocumento;

                //IEnumerable<XElement> libros = xmlDoc.lo.Element("ENTITY").Descendants("ATTRIBUTES");
                
                //foreach(XElement libro in libros) {
                //    var hola = libro.Descendants("ATTRIBUTE");
                //    foreach(XElement h in hola){
                //        var idchau = h.Attribute("ID");
                //        var chau = h.Attribute("DESCRIPTION");
                //    }
                //}

            }
            catch (Exception ex)
            {
                Errores.Add("Error", "Error: " + ex.Message);
            }
            


            return View();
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
            if (o_Aeronave.ID_CAUSA_FALLO_IDS == 0)
            {
                result["flag"] = false;
                result["message"] += "La Fase de Vuelo no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidandoTablas("T_MAE_CAUSA_FALLO_IDS", "ID_CAUSA_FALLO_IDS", o_Aeronave.ID_CAUSA_FALLO_IDS) == false)
                {
                    result["flag"] = false;
                    result["message"] += "El código ingresado en el campo FASE VUELO no está registrado en los controles pendientes. <br/>";
                }
            }

            return result;
        }
        private Dictionary<string, object> ValidaMotor(T_GENM_DATOS_MOTOR_NO o_Motor, int id_persona_juridica, string flg_condicion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            result["flag"] = true;
            result["message"] = "";

            if (o_Motor.ITEM == 0)
            {
                result["flag"] = false;
                result["message"] += "El Item no es válido, esta vacio o su formato no es valido. <br/>";
            }
            if (o_Motor.NUMERO_SERIE == "")
            {
                result["flag"] = false;
                result["message"] += "La Matricula no es válido, esta vacio o su formato no es valido. <br/>";
            }
            if (o_Motor.MATRICULA == "")
            {
                result["flag"] = false;
                result["message"] += "La Matricula no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidaMotorSerie(o_Motor.MATRICULA, o_Motor.NUMERO_SERIE, id_persona_juridica, flg_condicion) == false)
                {
                    result["flag"] = false;
                    result["message"] += "La serie ingresada en el campo Serie no está registrado en el parque aereo de la DGAC. <br/>";
                }
            }

            return result;
        }
        private Dictionary<string, object> ValidaHelice(T_GENM_DATOS_HELICE_NO o_Helice, int id_persona_juridica, string flg_condicion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            result["flag"] = true;
            result["message"] = "";

            if (o_Helice.ITEM == 0)
            {
                result["flag"] = false;
                result["message"] += "El Item no es válido, esta vacio o su formato no es valido. <br/>";
            }
            if (o_Helice.NUMERO_SERIE == "")
            {
                result["flag"] = false;
                result["message"] += "La Matricula no es válido, esta vacio o su formato no es valido. <br/>";
            }
            if (o_Helice.MATRICULA == "")
            {
                result["flag"] = false;
                result["message"] += "La Matricula no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidaHeliceSerie(o_Helice.MATRICULA, o_Helice.NUMERO_SERIE, id_persona_juridica, flg_condicion) == false)
                {
                    result["flag"] = false;
                    result["message"] += "La serie ingresada en el campo Serie no está registrado en el parque aereo de la DGAC. <br/>";
                }
            }

            return result;
        }
        private Dictionary<string, object> ValidaHelicoptero(T_GENM_DATOS_HELICOPTERO_NO o_Helicoptero, int id_persona_juridica, string flg_condicion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            result["flag"] = true;
            result["message"] = "";

            if (o_Helicoptero.ITEM == 0)
            {
                result["flag"] = false;
                result["message"] += "El Item no es válido, esta vacio o su formato no es valido. <br/>";
            }
            if (o_Helicoptero.NUMERO_SERIE == "")
            {
                result["flag"] = false;
                result["message"] += "La Matricula no es válido, esta vacio o su formato no es valido. <br/>";
            }
            if (o_Helicoptero.MATRICULA == "")
            {
                result["flag"] = false;
                result["message"] += "La Matricula no es válido, esta vacio o su formato no es valido. <br/>";
            }
            else
            {
                if (ValidaHelicopteroSerie(o_Helicoptero.MATRICULA, o_Helicoptero.NUMERO_SERIE, id_persona_juridica, flg_condicion) == false)
                {
                    result["flag"] = false;
                    result["message"] += "La serie ingresada en el campo Serie no está registrado en el parque aereo de la DGAC. <br/>";
                }
            }

            return result;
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
        public bool ValidaMotorSerie(string Matricula, string Serie, int Id_PJ, string Flg_Condicion)
        {
            bool flag;
            string message;

            try
            {
                flag = new T_GENM_SUCESO_NO_LN().prd_valida_serie_motor(Matricula, Serie, Id_PJ, Flg_Condicion);
            }
            catch (Exception ex)
            {
                flag = false;
                message = ex.Message;
            }

            return flag;
        }

        [UserSystem]
        public bool ValidaHeliceSerie(string Matricula, string Serie, int Id_PJ, string Flg_Condicion)
        {
            bool flag;
            string message;

            try
            {
                flag = new T_GENM_SUCESO_NO_LN().prd_valid_serie_helice(Matricula, Serie, Id_PJ, Flg_Condicion);
            }
            catch (Exception ex)
            {
                flag = false;
                message = ex.Message;
            }

            return flag;
        }

        [UserSystem]
        public bool ValidaHelicopteroSerie(string Matricula, string Serie, int Id_PJ, string Flg_Condicion)
        {
            bool flag;
            string message;

            try
            {
                flag = new T_GENM_SUCESO_NO_LN().prd_valid_serie_helicop(Matricula, Serie, Id_PJ, Flg_Condicion);
            }
            catch (Exception ex)
            {
                flag = false;
                message = ex.Message;
            }

            return flag;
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
