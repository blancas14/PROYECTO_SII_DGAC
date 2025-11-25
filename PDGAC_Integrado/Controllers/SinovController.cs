using Entidades.Helpers;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;
using System.Xml.Linq;
using PDGAC_Integrado.Helper;
using UtilesMVC;
using ClosedXML.Excel;
using System.IO;
using System.Net;
using System.Text;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class SinovController : baseController
    {
        //
        // GET: /Sinov/
        bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
        int Id_Coordinacion_Tecnica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
        public ActionResult Index()
        {
            T_GENM_SINOV_DGAC o_Suceso = new T_GENM_SINOV_DGAC();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            return View(o_Suceso);
        }

        [HttpPost]
        public JsonResult ListaSinov(string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10)
        {

            List<T_GENM_SINOV_DGAC> l_Lista_Suceso = new List<T_GENM_SINOV_DGAC>();

            l_Lista_Suceso = new T_GENM_SINOV_DGAC_LN().prd_pag_suceso_sinov(str_fec_ini, str_fec_fin, Id_Coordinacion_Tecnica, page, pageSize);

            //List<T_GENM_SINOV_DGAC> l_Lista_Atendidos = new T_GEND_REGISTRO_SINOV_LN().prd_lista_data_sinov().Where(p => p.ID_COORDINACION_TECNICA == Id_Coordinacion_Tecnica).ToList();

            //foreach (var suceso in l_Lista_Suceso)
            //{
            //    bool esAtendido = l_Lista_Atendidos.Any(atendido =>
            //        atendido.ID_SINOV_DGAC == suceso.ID_SINOV_DGAC);
            //    suceso.ID_ESTADO_ATENCION = esAtendido ? 1 : 0;
            //}

            pageSize = l_Lista_Suceso.Count == 0 ? 0 : l_Lista_Suceso[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Suceso, pageSize = pageSize });
        }

        public ActionResult Registro(T_GENM_SINOV_DGAC o_Datos)
        {
            
            
            o_Datos.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
            o_Datos.ID_SINOV_DGAC = Convert.ToInt32(CShrapEncryption.DecryptString(o_Datos.XID_SINOV_DGAC, VariablesWeb.AuthKey));

            o_Datos = new T_GEND_REGISTRO_SINOV_LN().prd_select_data_sinov(o_Datos);

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                o_Datos.l_T_GENM_USUARIO_INSPECTOR = new T_GEND_REGISTRO_SINOV_LN().prd_get_inspector_sinov(Id_Coordinacion_Tecnica).Where(p => p.ID_USUARIO != VariablesWeb.oT_Genm_Usuario.ID_USUARIO).ToList();
            }
            else
            {
                o_Datos.l_T_GENM_USUARIO_INSPECTOR = new T_GEND_REGISTRO_SINOV_LN().prd_get_otro_inspector_sinov(Id_Coordinacion_Tecnica).Where(p => p.ID_USUARIO != VariablesWeb.oT_Genm_Usuario.ID_USUARIO).ToList(); ;
            }


            ViewBag.Inspectores = o_Datos.l_T_GENM_USUARIO_INSPECTOR;

            if (o_Datos.o_T_GEND_REGISTRO_SINOV == null)
            {
                o_Datos.FLG_BOTON = false;

            }
            else
            {
                o_Datos.FLG_BOTON = true;
            }



            return PartialView("Registro", o_Datos);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveRegistro(T_GEND_REGISTRO_SINOV o_Datos)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();


            try
            {
                o_Datos.FEC_ACT = DateTime.Now;
                o_Datos.FEC_ACT = Variables.FechaHoy;
                o_Datos.FEC_REG = DateTime.Now;
                o_Datos.FEC_REG = Variables.FechaHoy;
                o_Datos.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Datos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Datos.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Datos.ID_SINOV_DGAC = Convert.ToInt32(CShrapEncryption.DecryptString(o_Datos.XID_SINOV_DGAC, VariablesWeb.AuthKey));
                o_Datos.LOGIN_I = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.LOGIN);

                result = new T_GEND_REGISTRO_SINOV_LN().prd_inserta_data_sinov(o_Datos);

                o_Datos.NUMEROGENERADO = DataUtil.ObjectToStringTryParse(result["numero"].ToString());
                o_Datos.CORREO_DESTINATARIO = DataUtil.ObjectToStringTryParse(result["correo"].ToString());

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    StringBuilder messageCorreo;
                    CCorreo mail = new CCorreo();
                    List<string> l_Correo_Main = new List<string>();
                    l_Correo_Main.Add(o_Datos.CORREO_DESTINATARIO + "@mtc.gob.pe");

                    string CorreoCC = VariablesWeb.oT_Genm_Usuario.LOGIN.ToLower() + "@mtc.gob.pe";
                    messageCorreo = GenerarCorreo(o_Datos);
                    result_correo = mail.EnviarCorreoNO(l_Correo_Main, CorreoCC, "Reporte SINOV", messageCorreo, "", "", "", null);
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

        public ActionResult IndexAdmin()
        {
            T_GENM_SINOV_DGAC o_Suceso = new T_GENM_SINOV_DGAC();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            return View(o_Suceso);
        }

        [HttpPost]
        public JsonResult ListaSinovAdmin(string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10)
        {

            var todasCoordinaciones = Enum.GetValues(typeof(EnumRaiCT)).Cast<EnumRaiCT>().Select(c => (int)c).ToList();

            List<T_GENM_SINOV_DGAC> l_Lista_Suceso = new List<T_GENM_SINOV_DGAC>();

            l_Lista_Suceso = new T_GENM_SINOV_DGAC_LN().prd_pag_suceso_admin_sinov(str_fec_ini, str_fec_fin, page, pageSize);

            List<T_GENM_SINOV_DGAC> l_Lista_Atendidos = new T_GEND_REGISTRO_SINOV_LN().prd_lista_data_sinov();


            foreach (var suceso in l_Lista_Suceso)
            {
                var coordinacionesAtendidas = l_Lista_Atendidos
                    .Where(a => a.ID_SINOV_DGAC == suceso.ID_SINOV_DGAC)
                    .Select(a => a.ID_COORDINACION_TECNICA)
                    .Distinct()
                    .ToList();

                int totalCoordinaciones = todasCoordinaciones.Count;
                int totalRespondieron = coordinacionesAtendidas.Count;
                double porcentajeAtencion = ((double)totalRespondieron / totalCoordinaciones) * 100;

                suceso.PORCENTAJE_ESTADO = porcentajeAtencion.ToString("0.00") + "%";
            }

            pageSize = l_Lista_Suceso.Count == 0 ? 0 : l_Lista_Suceso[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Suceso, pageSize = pageSize });
        }

        public ActionResult RegistroAdmin(T_GENM_SINOV_DGAC o_Datos)
        {

            int Id_Sinov = Convert.ToInt32(CShrapEncryption.DecryptString(o_Datos.XID_SINOV_DGAC, VariablesWeb.AuthKey));

            o_Datos.o_T_GEND_REGISTRO_SINOV = new T_GEND_REGISTRO_SINOV_LN().prd_get_data_total_sinov(Id_Sinov);
            


            return PartialView("RegistroAdmin", o_Datos);
        }

        public ActionResult ExportarExcel(string str_fec_ini = "", string str_fec_fin = "")
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte_SINOV";


            try
            {
                var todasCoordinaciones = Enum.GetValues(typeof(EnumRaiCT)).Cast<EnumRaiCT>().Select(c => (int)c).ToList();

                List<T_GENM_SINOV_DGAC> l_Datos = new List<T_GENM_SINOV_DGAC>();
                l_Datos = new T_GENM_SINOV_DGAC_LN().prd_rpt_sinov(str_fec_ini, str_fec_fin);

                List<T_GENM_SINOV_DGAC> l_Lista_Atendidos = new T_GEND_REGISTRO_SINOV_LN().prd_lista_data_sinov();


                foreach (var suceso in l_Datos)
                {
                    var coordinacionesAtendidas = l_Lista_Atendidos
                        .Where(a => a.ID_SINOV_DGAC == suceso.ID_SINOV_DGAC)
                        .Select(a => a.ID_COORDINACION_TECNICA)
                        .Distinct()
                        .ToList();

                    int totalCoordinaciones = todasCoordinaciones.Count;
                    int totalRespondieron = coordinacionesAtendidas.Count;
                    double porcentajeAtencion = ((double)totalRespondieron / totalCoordinaciones) * 100;

                    suceso.PORCENTAJE_ESTADO = porcentajeAtencion.ToString("0.00") + "%";
                    suceso.PORCENTAJE_AVSEC = coordinacionesAtendidas.Contains((int)EnumRaiCT.AVSEC) ? "SI" : "NO";
                    suceso.PORCENTAJE_AIR = coordinacionesAtendidas.Contains((int)EnumRaiCT.Aeronavegavilidad) ? "SI" : "NO";
                    suceso.PORCENTAJE_NAV = coordinacionesAtendidas.Contains((int)EnumRaiCT.NavegacionAerea) ? "SI" : "NO";
                    suceso.PORCENTAJE_AGA = coordinacionesAtendidas.Contains((int)EnumRaiCT.Aerodromos) ? "SI" : "NO";
                    suceso.PORCENTAJE_OPS = coordinacionesAtendidas.Contains((int)EnumRaiCT.Operaciones) ? "SI" : "NO";
                }

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("SINOV");

                var fila = 4;
                HojaData.Row(fila).Height = 25;
                HojaData.Cell("A" + fila).SetValue("DATOS DE LA NOTIFICACIÓN");
                HojaData.Range("A" + fila + ":G" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("H" + fila).SetValue("DETALLE DE LA ATENCIÓN");
                HojaData.Range("H" + fila + ":M" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                ++fila;
                HojaData.Row(fila).Height = 25;

                HojaData.Cell("A" + fila).SetValue("Notificador").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("B" + fila).SetValue("Fecha").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("C" + fila).SetValue("Hora").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("D" + fila).SetValue("Aeródromo").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("E" + fila).SetValue("Ciudad").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("F" + fila).SetValue("Descripción").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("G" + fila).SetValue("Código").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("H" + fila).SetValue("AIR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("I" + fila).SetValue("OPS").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("J" + fila).SetValue("NAV").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("K" + fila).SetValue("AGA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("L" + fila).SetValue("AVSEC").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("M" + fila).SetValue("AVANCE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#FDE9D9"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in l_Datos)
                {
                    ++fila;

                    HojaData.Row(fila).Height = 25;

                    HojaData.Cell("A" + fila).SetValue(item.DESC_NOTIFICADOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("B" + fila).SetValue(item.DESC_FECHA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("C" + fila).SetValue(item.HORA_OCURRENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("D" + fila).SetValue(item.DESC_AERODROMO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("E" + fila).SetValue(item.DESC_CIUDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("F" + fila).SetValue(item.OBSERVACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("G" + fila).SetValue(item.NUM_GENERADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("H" + fila).SetValue(item.PORCENTAJE_AIR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("I" + fila).SetValue(item.PORCENTAJE_OPS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("J" + fila).SetValue(item.PORCENTAJE_NAV)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("K" + fila).SetValue(item.PORCENTAJE_AGA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("L" + fila).SetValue(item.PORCENTAJE_AVSEC)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("M" + fila).SetValue(item.PORCENTAJE_ESTADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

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

        public ActionResult IndexSeguimiento()
        {
            T_GENM_SINOV_DGAC o_Suceso = new T_GENM_SINOV_DGAC();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            return View(o_Suceso);
        }

        [HttpPost]
        public JsonResult ListaDataSinov(string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10)
        {

            List<T_GENM_SINOV_DGAC> l_Lista_Suceso = new List<T_GENM_SINOV_DGAC>();

            l_Lista_Suceso = new T_GENM_SINOV_DGAC_LN().prd_pag_envios_sinov(str_fec_ini, str_fec_fin, Id_Coordinacion_Tecnica, page, pageSize);

            pageSize = l_Lista_Suceso.Count == 0 ? 0 : l_Lista_Suceso[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Suceso, pageSize = pageSize });
        }

        public ActionResult DataRegistro(T_GENM_SINOV_DGAC o_Datos)
        {

            bool flg_recepcion = false;

            o_Datos.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
            o_Datos.ID_SINOV_DGAC = Convert.ToInt32(CShrapEncryption.DecryptString(o_Datos.XID_SINOV_DGAC, VariablesWeb.AuthKey));

            o_Datos = new T_GEND_REGISTRO_SINOV_LN().prd_get_data_sinov(o_Datos);
            
            o_Datos.l_T_MAE_TAXONOMIA_SUCESO = new T_GENM_SINOV_DGAC_LN().prd_get_taxonomia_sinov();
            o_Datos.l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social();

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                o_Datos.l_T_GENM_USUARIO_INSPECTOR = new T_GEND_REGISTRO_SINOV_LN().prd_get_inspector_sinov(Id_Coordinacion_Tecnica).Where(p => p.ID_USUARIO != VariablesWeb.oT_Genm_Usuario.ID_USUARIO).ToList();
            }
            else
            {
                o_Datos.l_T_GENM_USUARIO_INSPECTOR = new T_GEND_REGISTRO_SINOV_LN().prd_get_otro_inspector_sinov(Id_Coordinacion_Tecnica).Where(p => p.ID_USUARIO != VariablesWeb.oT_Genm_Usuario.ID_USUARIO).ToList(); ;
            }

            ViewBag.Inspectores = o_Datos.l_T_GENM_USUARIO_INSPECTOR;

            int Id_Usuario = new T_GEND_REGISTRO_SINOV_LN().prd_get_usuario_sinov(o_Datos);
            o_Datos.FLG_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO == Id_Usuario ? true : false;

            if (o_Datos.FLG_USUARIO)
            {
                flg_recepcion = new T_GEND_REGISTRO_SINOV_LN().prd_actualiza_recepcion_sinov(o_Datos);
            }

            if (o_Datos.o_T_GEND_REGISTRO_SINOV == null)
            {
                o_Datos.FLG_BOTON = false;

            }
            else
            {
                o_Datos.FLG_BOTON = true;
            }

            return PartialView("DataRegistro", o_Datos);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveDerivacion(T_GEND_REGISTRO_SINOV o_Datos)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();


            try
            {
                o_Datos.FEC_ACT = DateTime.Now;
                o_Datos.FEC_ACT = Variables.FechaHoy;
                o_Datos.FEC_REG = DateTime.Now;
                o_Datos.FEC_REG = Variables.FechaHoy;
                o_Datos.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Datos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Datos.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Datos.ID_SINOV_DGAC = Convert.ToInt32(CShrapEncryption.DecryptString(o_Datos.XID_SINOV_DGAC, VariablesWeb.AuthKey));
                o_Datos.LOGIN_I = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.LOGIN);
                o_Datos.ID_PERFIL = (int)EnumSinov.DERIVACION_SINOV;


                result = new T_GEND_REGISTRO_SINOV_LN().prd_derivar_data_sinov(o_Datos);

                o_Datos.NUMEROGENERADO = DataUtil.ObjectToStringTryParse(result["numero"].ToString());
                o_Datos.CORREO_DESTINATARIO = DataUtil.ObjectToStringTryParse(result["correo"].ToString());


                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    StringBuilder messageCorreo;
                    CCorreo mail = new CCorreo();
                    List<string> l_Correo_Main = new List<string>();
                    l_Correo_Main.Add(o_Datos.CORREO_DESTINATARIO + "@mtc.gob.pe");

                    string CorreoCC = VariablesWeb.oT_Genm_Usuario.LOGIN.ToLower() + "@mtc.gob.pe";
                    messageCorreo = GenerarCorreo(o_Datos);
                    result_correo = mail.EnviarCorreoNO(l_Correo_Main, CorreoCC, "Reporte SINOV", messageCorreo, "", "", "", null);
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

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveRegSinov(T_GEND_REGISTRO_SINOV o_Datos)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                o_Datos.FEC_ACT = DateTime.Now;
                o_Datos.FEC_ACT = Variables.FechaHoy;
                o_Datos.FEC_REG = DateTime.Now;
                o_Datos.FEC_REG = Variables.FechaHoy;
                o_Datos.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Datos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Datos.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Datos.ID_SINOV_DGAC = Convert.ToInt32(CShrapEncryption.DecryptString(o_Datos.XID_SINOV_DGAC, VariablesWeb.AuthKey));
                o_Datos.LOGIN_I = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.LOGIN);
                o_Datos.ID_TAXONOMIA_SUCESO = DataUtil.ObjectToIntTryParse(o_Datos.ID_TAXONOMIA_SUCESO_l);

                result = new T_GEND_REGISTRO_SINOV_LN().prd_finalizar_data_sinov(o_Datos);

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

        public ActionResult Seguimiento(T_GENM_SINOV_DGAC o_Datos)
        {
           return PartialView("Seguimiento", o_Datos);
        }

        [HttpPost]
        public JsonResult ListarBandeja(string Index)
        {
            List<T_GEND_ENVIOS_SINOV> l_Bandeja = new List<T_GEND_ENVIOS_SINOV>();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_Bandeja = new T_GEND_ENVIOS_SINOV_LN().prd_select_bandeja_sinov(Index, Id_Coordinacion_Tecnica);

            }

            return Json(new { l_Observacion = l_Bandeja });
        }

        public StringBuilder GenerarCorreo(T_GEND_REGISTRO_SINOV o_Datos)
        {
            string UrlSoftware = "https://siidgac.mtc.gob.pe";

            StringBuilder message = new StringBuilder();
            message.Append("<p>Buen día Estimad@, <br>");
            message.Append("El presente correo es para hacerle llegar el reporte SINOV correspondiente a la notificación: " + o_Datos.NUMEROGENERADO + ", con el fin de que pueda tomar las acciones necesarias." + "<br/><br/>");

            message.Append("<br/><br/>");
            message.Append("Por favor, no dude en ingresar al sistema a través del siguiente <a href='" + UrlSoftware + "'>enlace</a> para más detalles.<br/><br/>");
            message.Append("Quedamos atentos a cualquier consulta.<br/><br/>");
            message.Append("Saludos cordiales.<br/><br/>");

            return message;
        }

    }
}
