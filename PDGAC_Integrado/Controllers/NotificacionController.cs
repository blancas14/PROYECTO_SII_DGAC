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
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class NotificacionController : Controller
    {
        //
        // GET: /Notificacion/
        [UserSystemAttribute]
        public ActionResult ReportesRai(string XID_TIPO_NOTIFICACION)
        {

            T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            return View(o_Rai);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarReportesRai(string objDesde, string objHasta, int page = 0, int pageSize = 20)
        {
            int Id_Ct = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            int Id_Usuario = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

            List<T_GENM_DATOS_RAI> l_data = new T_GENM_DATOS_RAI_LN().prd_sel_pag_band_rai(Id_Usuario, Id_Ct, objDesde, objHasta, page, pageSize);
            pageSize = l_data.Count == 0 ? 0 : l_data[0].TotalVirtual;
            return Json(new { l_data = l_data, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult DownloadDocumento(string Index = "", string Identificador = "")
        {
            byte[] ArrayReporte = ReportArray(Index, Identificador);

            if (ArrayReporte != null)
            {

                Response.Clear();
                MemoryStream ms = new MemoryStream(ArrayReporte);
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=RptSuceso.pdf");
                Response.Buffer = true;
                ms.WriteTo(Response.OutputStream);
                Response.End();

                return new FileStreamResult(Response.OutputStream, "application/pdf");
            }
            else
            {
                return HttpNotFound();
            }

        }

        private byte[] ReportArray(string Index, string Identificador)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            string namerpt = "RAI/rptRai.rdl";

            try
            {
                beReporte.NOMBRE_REPORTE = namerpt;
                beReporte.RUTA_REPORTE = "";
                string Id_Index = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_DATOS_RAI", Str_Value = Id_Index });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_IDENTIFICADOR", Str_Value = Identificador });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }




    }
}
