using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class BandejaPanelController : baseController
    {
        //
        // GET: /BandejaPanel/
        [UserSystem]
        public ActionResult Index()
        {
            Llenar_Maestras();
            return View();
        }

        [UserSystem]
        public ActionResult ListarMensajeServicios(T_GENM_RECLAMO_SERVICIO o_GENM_RECLAMO_SERVICIO, int page = 0, int pageSize = 10)
        {
            List<T_GENM_RECLAMO_SERVICIO> l_GENM_RECLAMO_SERVICIO = new T_GENM_RECLAMO_SERVICIO_LN().PRD_PAG_MENSAJES_SERVICIOS(page, pageSize, o_GENM_RECLAMO_SERVICIO);

            pageSize = l_GENM_RECLAMO_SERVICIO.Count == 0 ? 0 : l_GENM_RECLAMO_SERVICIO[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_RECLAMO_SERVICIO }, JsonRequestBehavior.AllowGet);
        }

        public void Llenar_Maestras()
        {
            ViewBag.L_T_MAE_PANEL_SERVICIO = new T_MAE_PANEL_SERVICIO_LN().prd_pag_Servicios(1, 999, "").Where(p => p.FLG_ESTADO == true).OrderBy(p => p.TITULO_ESPANOL);
            ViewBag.L_T_MAE_TIPO_REGISTRO_SERVICIO = new T_MAE_TIPO_REGISTRO_SERVICIO_LN().PRD_PAGINA_TIPO_REG_SERVICIO("", 1, 999).OrderBy(p => p.DESCRIPCION);
        }

        [UserSystemAttribute]
        public ActionResult Detalle(string XID_RECLAMO_SERVICIO = "")
        {
            T_GENM_RECLAMO_SERVICIO o_GENM_RECLAMO_SERVICIO = new T_GENM_RECLAMO_SERVICIO();
            o_GENM_RECLAMO_SERVICIO.XID_RECLAMO_SERVICIO = XID_RECLAMO_SERVICIO;
            o_GENM_RECLAMO_SERVICIO.L_GENM_RESPONSABLE_SERVICIO = new T_GENM_RESPONSABLE_SERVICIO_LN().PRD_SEL_PAG_NOTIFICADOS(XID_RECLAMO_SERVICIO);

            return PartialView("_Detalle", o_GENM_RECLAMO_SERVICIO);
        }


        private byte[] ReportArray(string xid_ReclamoServicio)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "PortalServiciosDGAC/rpt_ConstanciaReclamo.rdl";
                beReporte.RUTA_REPORTE = "";
                string _id_Reclamo = CShrapEncryption.DecryptString(xid_ReclamoServicio, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_RECLAMO_SERVICIO", Str_Value = _id_Reclamo });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        [UserSystemAttribute]
        public ActionResult _DownloadReclamo(string XID_RECLAMO_SERVICIO)
        {
            try
            {

                byte[] ArrayReporte = ReportArray(XID_RECLAMO_SERVICIO);

                if (ArrayReporte != null)
                {

                    Response.Clear();
                    MemoryStream ms = new MemoryStream(ArrayReporte);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=ConstanciaNotificacion.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);

                    return new FileStreamResult(Response.OutputStream, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }

        }

    }
}
