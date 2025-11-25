using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LinqToExcel.Extensions;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using UtilFactoria.Log;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class BandejaSIPLAPController : baseController
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(BandejaSIPLAPController));

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchSIPLAP(T_GEND_SIPLAP p_Gend_Siplap, int NumPag = 0, int CantRegxPag = 10)
        {
           var l_Genm_Siplap = new T_GEND_SIPLAP_LN().prd_Search_SIPLAP(p_Gend_Siplap, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Siplap);
        }
        
        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult SIPLAP(string XID_SIPLAP = "")
        {
            T_GEND_SIPLAP o_Gend_Siplap = null;

            if (string.IsNullOrEmpty(XID_SIPLAP))
            {
                o_Gend_Siplap = new T_GEND_SIPLAP();
            }
            else
            {
                o_Gend_Siplap = new T_GEND_SIPLAP_LN().prd_Get_SIPLAP(XID_SIPLAP);
            }

            ViewBag.SelPersonalAeronautico = new T_GEND_SIPLAP_LN().prd_Get_Personal_Aeronautico_LAP();

            return PartialView("_SIPLAP", o_Gend_Siplap);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveSIPLAP(T_GEND_SIPLAP o_Gend_Siplap)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Gend_Siplap.XID_SIPLAP))
                    {
                        o_Gend_Siplap.FEC_REG = Variables.FechaHoy;
                        o_Gend_Siplap.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_SIPLAP_LN().prd_Insert_SIPLAP(o_Gend_Siplap);
                    }
                    else
                    {
                        o_Gend_Siplap.FEC_ACT = Variables.FechaHoy;
                        o_Gend_Siplap.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_SIPLAP_LN().prd_Update_SIPLAP(o_Gend_Siplap);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult ReporteSIPLAP()
        {
            ViewBag.SelAno = new T_MAE_ANO_LN().prd_cb_Ano();
            ViewBag.SelMes = new T_MAE_MES_LN().prd_select_mes();

            return View();
        }

        [HttpGet]
        public ActionResult DownloadHoraSIPLAP(string XID_ANO = "", string XID_MES = "")
        {
            if (string.IsNullOrEmpty(XID_ANO) || string.IsNullOrEmpty(XID_MES))
            {
                return HttpNotFound();
            }

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("REGISTROS");

                var l_Genm_Record_Hora = new T_GEND_SIPLAP_LN().prd_Select_Hora_SIPLAP(XID_ANO, XID_MES);

                DataTable dataTable = new ListtoDataTableConverter().ToDataTable(l_Genm_Record_Hora);

                if (l_Genm_Record_Hora.Any())
                {
                    ws.Cell("A1").SetValue("COD.").Style.Font.SetBold(true);
                    ws.Cell("B1").SetValue("EMPRESA").Style.Font.SetBold(true);
                    ws.Cell("C1").SetValue("MES").Style.Font.SetBold(true);
                    ws.Cell("D1").SetValue("AÑO").Style.Font.SetBold(true);

                    var o_Genm_Record_Hora = l_Genm_Record_Hora.First();

                    ws.Cell("A2").SetValue(o_Genm_Record_Hora.XID_PERSONA_JURIDICA);
                    ws.Cell("B2").SetValue(o_Genm_Record_Hora.RAZON_SOCIAL);
                    ws.Cell("C2").SetValue(o_Genm_Record_Hora.DESC_MES);
                    ws.Cell("D2").SetValue(o_Genm_Record_Hora.DESC_ANO);

                    ws.Cell(4, 1).InsertTable(dataTable.AsEnumerable());
                }
                else
                {
                    ws.Cell("A1").SetValue("No existen datos registrados.").Style.Font.SetBold(true);
                }

                using (var memoryStream = new System.IO.MemoryStream())
                {
                    ws.Columns().AdjustToContents();

                    workbook.SaveAs(memoryStream);
                    memoryStream.Flush();

                    Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ReporteSIPLAP.xlsx");
                }
            }
        }
    }
}
