using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class AlertaNotificacionAereoController : Controller
    {
        //
        // GET: /AlertaNotificacionAereo/

        public ActionResult Index()
        {

            T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();

            List<T_MAE_ANO> Lmae_ano = new List<T_MAE_ANO>();
            var mes_pa = DateTime.Now.Month.ToString();


            Lmae_ano = new T_MAE_ANO_LN().prd_pagina_Ano("");
            o_GENM_VENCERT_AERONAVE_PA.L_Mae_Ano = Lmae_ano.Where(p => Convert.ToInt32(p.DESCRIPCION) <= Convert.ToInt32(DateTime.Now.Year)).OrderByDescending(p=>Convert.ToInt32(p.DESCRIPCION)).ToList();
            o_GENM_VENCERT_AERONAVE_PA.L_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();


            o_GENM_VENCERT_AERONAVE_PA.XID_ANO = o_GENM_VENCERT_AERONAVE_PA.L_Mae_Ano.First().XANO;
            o_GENM_VENCERT_AERONAVE_PA.XID_MES = CShrapEncryption.EncryptString(mes_pa.ToString(), VariablesWeb.AuthKey);

            return View(o_GENM_VENCERT_AERONAVE_PA);
        }

        [UserSystem]
        public ActionResult CalendarVencimiento(string XID_ANO = "", string XID_MES = "")
        {
            T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();

            T_MAE_ANO o_TMae_ano=new T_MAE_ANO();
            o_TMae_ano.XANO = XID_ANO;
            o_TMae_ano=new T_MAE_ANO_LN().prd_detalle_Ano(o_TMae_ano);

            o_GENM_VENCERT_AERONAVE_PA.XID_ANO = XID_ANO;
            o_GENM_VENCERT_AERONAVE_PA.XID_MES = XID_MES;
            o_GENM_VENCERT_AERONAVE_PA.ID_MES = CShrapEncryption.DecryptString(XID_MES.ToString().Trim(), VariablesWeb.AuthKey);
            o_GENM_VENCERT_AERONAVE_PA.DESC_ANO = o_TMae_ano.DESCRIPCION;

            return PartialView(o_GENM_VENCERT_AERONAVE_PA);

        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetVencimientos(string XID_ANO = "", string XID_MES = "")
        {

            List<T_GENM_VENCERT_AERONAVE_PA> Actividades = new T_GENM_VENCERT_AERONAVE_PA_LN().prd_sel_Notifif_Vencert(XID_ANO, XID_MES);
            Actividades = Actividades.Where(p => p.FLG_ESTADO ==true).ToList();

            return Json(Actividades, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult getCantidad(string XID_ANO = "", string XID_MES = "")
        {
            int total = 0;
            total = new T_GENM_VENCERT_AERONAVE_PA_LN().prd_VenCert_cont(XID_ANO, XID_MES);

            return Json(new { total = total }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult RptNotificacion(string XID_VENCERT_AERONAVE_PA = "")
        {
            T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA = null;

            o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();
            o_GENM_VENCERT_AERONAVE_PA.XID_VENCERT_AERONAVE_PA = XID_VENCERT_AERONAVE_PA;
            o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA_LN().prd_det_Notificacion(o_GENM_VENCERT_AERONAVE_PA);

            return PartialView("_NotificacionAereo", o_GENM_VENCERT_AERONAVE_PA);
        }

        [UserSystemAttribute]
        public ActionResult SelectVencimientos(string XID_ANO = "", string XID_MES = "")
        {
            T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA = null;

            int mes=0;
            mes=Convert.ToInt32(CShrapEncryption.DecryptString(XID_MES.ToString().Trim(), VariablesWeb.AuthKey));

            T_MAE_ANO o_TMAE_ANO = new T_MAE_ANO();
            List<T_MAE_MES> L_TMAE_MES = new List<T_MAE_MES>();

            o_TMAE_ANO.XANO=XID_ANO;

            o_TMAE_ANO = new T_MAE_ANO_LN().prd_detalle_Ano(o_TMAE_ANO);
            L_TMAE_MES = new T_MAE_MES_LN().prd_select_mes();

            o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();
            o_GENM_VENCERT_AERONAVE_PA.DESC_ANO = o_TMAE_ANO.DESCRIPCION.ToString();
            o_GENM_VENCERT_AERONAVE_PA.DESC_MES = L_TMAE_MES.Where(p => p.ID_MES == mes).First().DESCRIPCION.ToString().Trim();
            o_GENM_VENCERT_AERONAVE_PA.XID_ANO = XID_ANO;
            o_GENM_VENCERT_AERONAVE_PA.XID_MES = XID_MES;

            return PartialView("_ListadoVencimientos", o_GENM_VENCERT_AERONAVE_PA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarNotificaciones(string objano, string objmes, int page = 0, int pageSize = 10)
        {
            List<T_GENM_VENCERT_AERONAVE_PA> l_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA_LN().prd_sel_pag_NotificacionVenCert(objano, objmes, page, pageSize);

            pageSize = l_GENM_VENCERT_AERONAVE_PA.Count == 0 ? 0 : l_GENM_VENCERT_AERONAVE_PA[0].TotalVirtual;

            return Json(new { l_MAE_LIST_VENCERT = l_GENM_VENCERT_AERONAVE_PA, pageSize = pageSize });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportReport(string Id_Ano, string Id_Mes)
        {

            T_MAE_ANO o_TMAE_ANO = new T_MAE_ANO();
            o_TMAE_ANO.XANO=Id_Ano;
            o_TMAE_ANO = new T_MAE_ANO_LN().prd_detalle_Ano(o_TMAE_ANO);

            List<T_MAE_MES> l_TMAE_MES = new List<T_MAE_MES>();
            l_TMAE_MES = new T_MAE_MES_LN().prd_select_mes();

            string str_mes = l_TMAE_MES.Where(p => p.XMES == Id_Mes).First().DESCRIPCION.ToString();
            string str_ano = o_TMAE_ANO.DESCRIPCION.ToString();

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte de Vencimiento de Certificado " + str_mes + " - " + str_ano + ".xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Report Data</x:Name>");
            Response.Write("<x:WorksheetOptions>");
            Response.Write("<x:Print>");
            Response.Write("<x:ValidPrinterInfo/>");
            Response.Write("</x:Print>");
            Response.Write("</x:WorksheetOptions>");
            Response.Write("</x:ExcelWorksheet>");
            Response.Write("</x:ExcelWorksheets>");
            Response.Write("</x:ExcelWorkbook>");
            Response.Write("</xml>");
            Response.Write("<![endif]--> ");

            ViewBag.file = new T_GENM_VENCERT_AERONAVE_PA_LN().prd_Export_VenCert(Id_Ano, Id_Mes, str_ano,str_mes).ToString();

            return View();
        }


    }
}
