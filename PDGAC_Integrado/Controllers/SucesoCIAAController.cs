using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class SucesoCIAAController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelClasificacionSuceso = new T_MAE_CLASIFICACION_SUCESO_LN().prd_select_clasificacion_suceso();
            ViewBag.SelFaseVueloSuceso = new T_MAE_FASE_VUELO_SUCESO_LN().prd_select_fase_vuelo_suceso();          
            ViewBag.SelTipoOperacionSuceso = new T_MAE_TIPO_OPERACION_SUCESO_LN().prd_select_tipo_operacion_suceso();
            ViewBag.SelMatriculaSuceso = new T_GEND_AERONAVE_SUCESO_AEREO_LN().prd_select_matricula_suceso();
            ViewBag.SelPropietarioAeronaveSuceso = new T_GEND_AERONAVE_SUCESO_AEREO_LN().prd_select_propietario_aeronave_suceso();
            ViewBag.SelFabricanteSuceso = new T_GEND_AERONAVE_SUCESO_AEREO_LN().prd_select_fabricante_suceso();
            ViewBag.SelModeloSuceso = new T_GEND_AERONAVE_SUCESO_AEREO_LN().prd_select_modelo_suceso();
            ViewBag.SelFechaSuceso = new T_GENM_SUCESO_AEREO_LN().prd_select_fecha_suceso();
            ViewBag.SelUbicacionSuceso = new T_GENM_SUCESO_AEREO_LN().prd_select_ubicacion_suceso();
            ViewBag.SelFatalidadesSuceso = new T_GENM_SUCESO_AEREO_LN().prd_select_fatalidades_suceso();
            ViewBag.SelEstadoSuceso = new T_MAE_ESTADO_SUCESO_LN().prd_select_estado_suceso();

            return View();
        }

        [HttpGet]
        public ActionResult Registrar(string Index = "")
        {
            ViewBag.SelClasificacionSuceso = new T_MAE_CLASIFICACION_SUCESO_LN().prd_select_clasificacion_suceso();
            ViewBag.SelEstadoSuceso = new T_MAE_ESTADO_SUCESO_LN().prd_select_estado_suceso();
            ViewBag.SelFaseVueloSuceso = new T_MAE_FASE_VUELO_SUCESO_LN().prd_select_fase_vuelo_suceso();
            ViewBag.SelCategoriaSuceso = new T_MAE_TAXONOMIA_SUCESO_LN().prd_select_taxonomia_suceso();
            ViewBag.SelTipoOperacionSuceso = new T_MAE_TIPO_OPERACION_SUCESO_LN().prd_select_tipo_operacion_suceso();
            ViewBag.SelPersonaJuridica = new T_GEND_AERONAVE_SUCESO_AEREO_LN().prd_select_persona_juridica();
            ViewBag.SelDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
            ViewBag.SelNacionalidad = new T_GEND_PILOTO_SUCESO_AEREO_LN().prd_select_nacionalidad();
            ViewBag.SelAerodromo = new T_GENM_SUCESO_AEREO_LN().prd_select_aerodromo();
            ViewBag.SelCargoOperador = new T_MAE_CARGO_OPERADOR_LN().prd_select_cargo_operador();
            ViewBag.SelInvestigadorCiaa = new T_GENM_INVESTIGADOR_CIAA_LN().prd_select_investigador_ciaa();
            var oGenmDireccionMtc = new T_GENM_SUCESO_AEREO_LN().prd_get_autoridad_remitente();
            ViewBag.AutoridadRemitente = oGenmDireccionMtc;
            var model = new T_GENM_SUCESO_AEREO();

            if (Index != "")
            {
                model.ID_SUCESO_AEREO = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                model = new T_GENM_SUCESO_AEREO_LN().Prd_Get_Datos(model.ID_SUCESO_AEREO);
            }
            else
            {
                model.FECHA_AUTORIDAD_REMITENTE = Variables.FechaHoy.ToString("dd/MM/yyyy");
                model.XID_AUTORIDAD_REMITENTE = oGenmDireccionMtc.XID_DIRECCION_MTC;
            }     

            return View(model);
        } 

        [AjaxOnly]
        public ActionResult AjaxGetAeronave(string MATRICULA)
        {
            var oGendAeronaveSuceso = new T_GEND_AERONAVE_SUCESO_AEREO_LN().prd_get_aeronave_suceso(MATRICULA);

            return Json(new { Rpta = (oGendAeronaveSuceso != null), Aeronave = oGendAeronaveSuceso }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        public ActionResult AjaxGetProvincias(string XID_DEPARTAMENTO)
        {
            var lGenmProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XID_DEPARTAMENTO);

            return Json(new { Rpta = true, Provincias = lGenmProvincia }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        public ActionResult AjaxGetDistritos(string XID_PROVINCIA)
        {
            var lGenmDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(XID_PROVINCIA);

            return Json(new { Rpta = true, Distritos = lGenmDistrito }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        public ActionResult AjaxGetNroLicencia(string NRO_LICENCIA)
        {
            var lGendPilotoSucesoAereo = new T_GEND_PILOTO_SUCESO_AEREO_LN().prd_autocomplete_nro_licencia(NRO_LICENCIA);

            return Json(new { Rpta = true, NroLicencias = lGendPilotoSucesoAereo }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        public ActionResult AjaxGetInfoLicencia(string XID_LICENCIA)
        {
            try
            {
                var oGendPilotoSucesoAereo = new T_GEND_PILOTO_SUCESO_AEREO_LN().prd_get_piloto_suceso(XID_LICENCIA);

                return Json(new { Rpta = (oGendPilotoSucesoAereo != null), PilotoSuceso = oGendPilotoSucesoAereo }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { Rpta = false }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxGetInfoInvestigadorCiaa(string XID_INVESTIGADOR_CIAA)
        {
            try
            {
                var oGenmInvestigadorCiaa = new T_GENM_INVESTIGADOR_CIAA_LN().prd_get_investigador_ciaa(XID_INVESTIGADOR_CIAA);

                return Json(new { Rpta = (oGenmInvestigadorCiaa != null), Investigador = oGenmInvestigadorCiaa }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { Rpta = false }, JsonRequestBehavior.AllowGet);
            }
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult AjaxSaveSucesoAereo(T_GENM_SUCESO_AEREO oGenmSucesoAereo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_GENM_SUCESO_AEREO>(oGenmSucesoAereo);

                if (valido)
                {
                    if (string.IsNullOrEmpty(oGenmSucesoAereo.XID_SUCESO_AEREO))
                    {
                        oGenmSucesoAereo.FEC_REG = Variables.FechaHoy;
                        oGenmSucesoAereo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_SUCESO_AEREO_LN().prd_insert_suceso_aereo(oGenmSucesoAereo);
                    }
                    else
                    {
                        oGenmSucesoAereo.FEC_ACT = Variables.FechaHoy;
                        oGenmSucesoAereo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_SUCESO_AEREO_LN().prd_update_suceso_aereo(oGenmSucesoAereo);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = valido, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }
    
        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchSucesoAereo(string CODIGO_CIAA = "", string MATRICULA = "", string PROPIETARIO_AERONAVE = "", string FABRICANTE = "", string MODELO = "", string FECHA_LOCAL = "", string UBICACION = "", string XID_CLASIFICACION_SUCESO = "", string FATALIDADES = "", string XID_ESTADO_SUCESO = "", string XID_FASE_VUELO_SUCESO = "", string XID_TIPO_OPERACION_SUCESO ="", int NumPag = 0, int CantRegxPag = 10)
        {
            var lGenmSucesoAereo = new T_GENM_SUCESO_AEREO_LN().prd_search_suceso_aereo(
                CODIGO_CIAA,
                MATRICULA,
                PROPIETARIO_AERONAVE, 
                FABRICANTE, 
                MODELO, 
                FECHA_LOCAL, 
                UBICACION,
                XID_CLASIFICACION_SUCESO,
                FATALIDADES,
                XID_ESTADO_SUCESO,
                XID_FASE_VUELO_SUCESO,
                XID_TIPO_OPERACION_SUCESO,
                NumPag,
                CantRegxPag);

            var total = lGenmSucesoAereo.Count == 0 ? 0 : lGenmSucesoAereo[0].TotalVirtual;

            return Json(new { Rpta = true, SucesoAereos = lGenmSucesoAereo, TotalVirtual = total }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ExportToExcel()
        {
            string fileName = "Master_Accidentes_e_Incidentes_Graves" + DateTime.Now.ToString("yyyyMMddTHHmmss") + ".xlsx";

            using (var workbook = new XLWorkbook())
            {
                ListtoDataTableConverter converter = new ListtoDataTableConverter();
                DataTable dt = converter.ToDataTable(new T_GENM_SUCESO_AEREO_LN().prd_select_suceso_aereo());
                IXLWorksheet worksheet = workbook.AddWorksheet("MASTER ACCID-INCID CIAA");
                
                int row = 1;
                string cellColor = "#4F81BD";

                worksheet.Range("A" + row + ":AM" + (row + 3)).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(cellColor))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.White)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
   
                worksheet.Cell("A" + row).SetValue("LISTADO DE ACCIDENTES E INCIDENTES OCURRIDOS");
                worksheet.Range("A" + row + ":AM" + row).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                row++;
                worksheet.Range("A" + row + ":A" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("B" + row + ":B" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("C" + row + ":C" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("D" + row + ":D" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("E" + row + ":E" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("F" + row + ":F" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("G" + row + ":G" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("H" + row + ":H" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("I" + row + ":I" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("J" + row + ":J" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("K" + row + ":K" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                worksheet.Cell("L" + row).SetValue("ORIGEN");
                worksheet.Range("L" + row + ":M" + (row + 1)).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                worksheet.Cell("N" + row).SetValue("DESTINO");
                worksheet.Range("N" + row + ":O" + (row + 1)).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                worksheet.Cell("P" + row).SetValue("LUGAR DE OCURRENCIA");
                worksheet.Range("P" + row + ":R" + row).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                worksheet.Range("S" + row + ":S" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("T" + row + ":T" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("U" + row + ":U" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("V" + row + ":V" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("W" + row + ":W" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                worksheet.Cell("X" + row).SetValue("LESIONES DE PERSONAS");
                worksheet.Range("X" + row + ":AL" + row).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                worksheet.Range("AM" + row + ":AM" + (row + 2)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                row++;
                worksheet.Range("P" + row + ":P" + (row + 1)).Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                worksheet.Cell("Q" + row).SetValue("COORDENADAS");
                worksheet.Range("Q" + row + ":R" + row).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                worksheet.Cell("X" + row).SetValue("TRIPULACIÓN");
                worksheet.Range("X" + row + ":AB" + row).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                worksheet.Cell("AC" + row).SetValue("PASAJEROS");
                worksheet.Range("AC" + row + ":AG" + row).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                worksheet.Cell("AH" + row).SetValue("OTROS");
                worksheet.Range("AH" + row + ":AL" + row).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                row++;
                worksheet.Range("L" + row + ":O" + row).Style.Border.SetInsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("Q" + row + ":R" + row).Style.Border.SetInsideBorder(XLBorderStyleValues.Medium);
                worksheet.Range("X" + row + ":AL" + row).Style.Border.SetInsideBorder(XLBorderStyleValues.Medium);

                worksheet.Cell(row, 1).InsertTable(dt);

                for (int i = 1; i <= 39; i++)
                    worksheet.Column(i).AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Flush();

                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    
        [AjaxOnly]
        [HttpGet]
        public ActionResult AjaxSendSucesoAereo(string XID_SUCESO_AEREO)
        {
            try
            {
                var lGendRecepcionSucesoAereo = new T_GEND_RECEPCION_SUCESO_AEREO_LN().prd_sel_recepcion_suceso_aereo(XID_SUCESO_AEREO);

                CCorreo mail = new CCorreo();

                foreach (var operador in lGendRecepcionSucesoAereo)
                {
                    StringBuilder MailBody = new StringBuilder();
                    MailBody.Append("");
                    mail.EnviarArchivoAdjunto(operador.EMAIL, "", "FORMULARIO de REGISTRO de SUCESO AEREO PARA EVALUACIÓN DE INVESTIGACION", MailBody, "", "", "", null);
                }

                return Json(new { Rpta = true, Message = "Enviado exitosamente." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { Rpta = false, Message = "Ocurrió un error, intentelo más tarde." }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult RptSucesoAereo(string XID_SUCESO_AEREO)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "CIAA/RptRegistroSucesoAereo.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SUCESO_AEREO", Str_Value = CShrapEncryption.DecryptString(XID_SUCESO_AEREO, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

            return PartialView(beReporte);
        }

        public ActionResult RptNotificacionAccidenteIncidente(string XID_SUCESO_AEREO)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "CIAA/RptNotificacionAccidenteIncidente.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SUCESO_AEREO", Str_Value = CShrapEncryption.DecryptString(XID_SUCESO_AEREO, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

            return PartialView(beReporte);
        }
        public ActionResult RptNotificacionFormalizacion(string XID_SUCESO_AEREO)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "CIAA/RptNotificacionFormalizacionSucesoAereo.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SUCESO_AEREO", Str_Value = CShrapEncryption.DecryptString(XID_SUCESO_AEREO, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

            return PartialView(beReporte);
        }

        public ActionResult RptNotificacionNoFormalizacion(string XID_SUCESO_AEREO)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "CIAA/RptNotificacionNoFormalizacionSucesoAereo.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SUCESO_AEREO", Str_Value = CShrapEncryption.DecryptString(XID_SUCESO_AEREO, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

            return PartialView(beReporte);
        }

        public ActionResult DownloadReporte(string UUID_SUCESO_AEREO)
        {
            try
            {
                var oGenmSucesoAereo = new T_GENM_SUCESO_AEREO_LN().prd_get_suceso_aereo(UUID_SUCESO_AEREO);

                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "CIAA/RptRegistroSucesoAereo.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SUCESO_AEREO", Str_Value = CShrapEncryption.DecryptString(oGenmSucesoAereo.XID_SUCESO_AEREO, VariablesWeb.AuthKey) });

                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

                return File(beReporte.REPORTE, "application/pdf", "RptRegistroSucesoAereo.PDF");
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }
    }
}
