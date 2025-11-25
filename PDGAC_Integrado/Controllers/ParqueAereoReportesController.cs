using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ParqueAereoReportesController : Controller
    {
        //
        // GET: /ParqueAereoReportes/

        [UserSystem]
        [HttpGet]
        public ActionResult Index()
        {
            BEReporteParqueAereo o_BEParqueAereo = new BEReporteParqueAereo();
            o_BEParqueAereo = new T_GENM_BANDEJA_LN().prd_select_prepara_reporte_pa();

            // o_BEParqueAereo.T_Genm_Persona_Juridica = T_GENM_BANDEJA.T_Genm_Persona_Juridica;


            return View(o_BEParqueAereo);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcel(string Id_Persona_Juridica)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Parque_Aereo.xls");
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

            /*int Id_Plan_Vigilancia_DS = 1101;
            string Id_Persona_Juridica = "2,3,4,5,6,7,186,241";
            int Id_Estado_Plan_Vigilancia_DS = 881;*/

            ViewBag.file = new T_GENM_BANDEJA_LN().rptParqueAereo(Id_Persona_Juridica).ToString();
            return View();
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexAdmin()
        {
            BEReporteParqueAereo o_BEParqueAereo = new BEReporteParqueAereo();
            o_BEParqueAereo = new T_GENM_BANDEJA_LN().prd_sel_prepara_rpt_pa_admin();

            //SOlo Listamos las Ciudades del Peru
            string _pais = CShrapEncryption.EncryptString(((int)EnumPaises.Peru).ToString(), VariablesWeb.AuthKey);

            ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_sel_pag_ciudad("", _pais, 1, 9999);

            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);
            //ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
            //ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

            List<T_MAE_ANO> Lmae_ano = new List<T_MAE_ANO>();
            var mes_pa = DateTime.Now.Month.ToString();
            Lmae_ano = new T_MAE_ANO_LN().prd_pagina_Ano("");

            o_BEParqueAereo.XANO = o_BEParqueAereo.T_Mae_Ano.First().ID_ANO.ToString();
            o_BEParqueAereo.XMES = mes_pa.ToString();

            //lista Aerodromo
            //ViewBag.ListaAerodromo = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();

            ViewBag.ListaRap = new T_GENM_RAP_LN().PRD_RAP_AERONAVE_PA(o_BEParqueAereo.XANO, mes_pa);

            return View(o_BEParqueAereo);
        }


        [UserSystem]
        [HttpGet]
        public ActionResult IndexPA()
        {
            BEReporteParqueAereo o_BEParqueAereo = new BEReporteParqueAereo();
            o_BEParqueAereo = new T_GENM_BANDEJA_LN().prd_sel_prepara_rpt_pa_admin();

            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);
            ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
            ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
            return View(o_BEParqueAereo);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RptParqueAereoAdmin(string matricula = "", string persona_juridica = "", string tipo_aeronave = "", string tipo_servicio = "", string estado_aeronave = "", string tipo_reporte = "", string ano = "", string mes = "")
        {
            bool flag = true;
            string message = "";

            string Var_matricula = matricula.Equals(string.Empty) == true ? "0" : matricula.ToString().Trim();

            BEReporte beReporte = new BEReporte();

            try
            {
                if (Convert.ToInt32(tipo_reporte) == (int)EnumRptParqueAereo.Tipo_Clas_Gen)
                {
                    beReporte.NOMBRE_REPORTE = "Parqueaereo/rpt_Consolidado.rdl";

                    List<BEParameter> lParameter = new List<BEParameter>();

                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANO", Str_Value = ano });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = mes });

                    beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);
                }
                else
                {

                    if (Convert.ToInt32(tipo_reporte) == (int)EnumRptParqueAereo.Tipo_Mat_Int || Convert.ToInt32(tipo_reporte) == (int)EnumRptParqueAereo.Tipo_Mat_Nac)
                    {
                        beReporte.NOMBRE_REPORTE = "Parqueaereo/rpt_Situacion.rdl";
                    }
                    else if (Convert.ToInt32(tipo_reporte) == (int)EnumRptParqueAereo.Tipo_Clas_Aero)
                    {
                        beReporte.NOMBRE_REPORTE = "Parqueaereo/rpt_Clase.rdl";
                    }
                    else if (Convert.ToInt32(tipo_reporte) == (int)EnumRptParqueAereo.Tipo_Compa_Nacional || Convert.ToInt32(tipo_reporte) == (int)EnumRptParqueAereo.Tipo_Mat_Nac)
                    {
                        beReporte.NOMBRE_REPORTE = "Parqueaereo/rptEmpresas.rdl";
                    }
                    else if (Convert.ToInt32(tipo_reporte) == (int)EnumRptParqueAereo.Tipo_Orden_Int || Convert.ToInt32(tipo_reporte) == (int)EnumRptParqueAereo.Tipo_Orden_Nac)
                    {
                        beReporte.NOMBRE_REPORTE = "Parqueaereo/rpt_AeroNacInt.rdl";
                    }

                    List<BEParameter> lParameter = new List<BEParameter>();

                    lParameter.Add(new BEParameter() { str_Nombre = "IN_MATRICULA", Str_Value = Var_matricula });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = persona_juridica });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_AERONAVE", Str_Value = tipo_aeronave });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_SERVICIO", Str_Value = tipo_servicio });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ESTADO_AERONAVE", Str_Value = estado_aeronave });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_REPORTE", Str_Value = tipo_reporte });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANO", Str_Value = ano });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = mes });

                    beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);
                }

            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RptParqueAereoAdmin2(string xciudad = "", string XID_AERODROMO = "", string ano = "", string mes = "")
        {
            bool flag = true;
            string message = "";

            string Var_departamento = xciudad.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(xciudad.Trim(), VariablesWeb.AuthKey);
            string Var_Aerodromo = "0";
            string Var_mes = "12";
            

            if(XID_AERODROMO.Trim().Length>0)
            {
                if(XID_AERODROMO.Trim().Length==1)
                    Var_Aerodromo = XID_AERODROMO.Trim();
                else
                {
                    var Split_aerodromo = XID_AERODROMO.Split(',');
                    Var_Aerodromo = "";
                    foreach (var item in Split_aerodromo)
                    {
                        Var_Aerodromo = Var_Aerodromo +
                                    CShrapEncryption.DecryptString(item.Trim(), VariablesWeb.AuthKey) +
                                    ",";
                    }
                    
                    Var_Aerodromo = Var_Aerodromo.Substring(0, Var_Aerodromo.Trim().Length-1);
                }
                    
            }

            if (mes.Trim().Length > 0)
            {
                Var_mes = mes.Trim();
            }

            BEReporte beReporte = new BEReporte();

            try
            {
                    beReporte.NOMBRE_REPORTE = "Parqueaereo/rptUbigeo.rdl";

                    List<BEParameter> lParameter = new List<BEParameter>();

                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CIUDAD", Str_Value = Var_departamento });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_AERODROMO", Str_Value = Var_Aerodromo });
                    //lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PROVINCIA", Str_Value = Var_provincia });
                    //lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_DISTRITO", Str_Value = Var_distrito });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANO", Str_Value = ano });
                    lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = Var_mes });

                    beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);
                

            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RptParqueAereoAdmin3(string t_origen = "", string ano = "", string mes = "")
        {
            bool flag = true;
            string message = "";

            if (mes.Trim().Length == 0)
            {
                mes = "0";
            }

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Parqueaereo/rptAeronavesAnio.rdl";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ORIGEN", Str_Value = t_origen });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANO", Str_Value = ano });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = mes });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RptParqueAereoAdmin4(string ano = "", string mes = "", string estado_aeronave="")
        {
            bool flag = true;
            string message = "";

            if (estado_aeronave.Trim().Length==0)
            {
                estado_aeronave = "0";
            }

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Parqueaereo/rptVencimientoCertificado.rdl";

                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANO", Str_Value = ano });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = mes });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SITUACION", Str_Value = estado_aeronave });

                beReporte.FLG_EXPORT = 0;
                beReporte.FLG_PRINT = 1;

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RptParqueAereoAdmin5(string ano = "", string mes = "")
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Parqueaereo/rptAereonavesAccidentadas.rdl";

                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANO", Str_Value = ano });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = mes });

                beReporte.FLG_EXPORT = 0;
                beReporte.FLG_PRINT = 1;

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RptParqueAereoAdmin6(string ano = "", string mes = "")
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Parqueaereo/rptAeronavesInutilizacion.rdl";

                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANO", Str_Value = ano });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = mes });

                beReporte.FLG_EXPORT = 0;
                beReporte.FLG_PRINT = 1;

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RptParqueAereoAdmin7(string ano = "", string mes = "", string flg_nacionalidad = "")
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Parqueaereo/rptAeronavesCanceladas.rdl";

                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANO", Str_Value = ano });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = mes });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_FLG_NACIONAL", Str_Value = flg_nacionalidad });

                beReporte.FLG_EXPORT = 0;
                beReporte.FLG_PRINT = 1;

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        /*Obtiene un listado de aerodromos segun su departamento*/
        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAerodromoDep(string XID_DEPARTAMENTO)
        {
            try
            {
                List<T_MAE_AERODROMO> l_TMAE_AERODROMO = new List<T_MAE_AERODROMO>();

                return Json(new
                {

                    rpta = true,
                    l_TMAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromoDep(XID_DEPARTAMENTO)
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        /*Obtiene un listado de aerodromos segun ciudad*/
        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAerodromoCiudad(string XCIUDAD)
        {
            try
            {
                List<T_MAE_AERODROMO> l_TMAE_AERODROMO = new List<T_MAE_AERODROMO>();

                return Json(new
                {

                    rpta = true,
                    l_TMAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromoCiudad(XCIUDAD)
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAerodromoRAP(string XRAP, string In_Id_Anio, string In_Id_Mes)
        {
            try
            {
                List<T_MAE_AERODROMO> l_TMAE_AERODROMO = new List<T_MAE_AERODROMO>();

                return Json(new
                {

                    rpta = true,
                    l_TMAE_AERODROMO = new T_MAE_AERODROMO_LN().PRD_RPT_BASE_OPERACION_X_RAP(XRAP, In_Id_Anio, In_Id_Mes)
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult RptParqueAereoAdmin8(string rap = "", string base_operacion = "", string ano = "", string mes = "")
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Parqueaereo/Rpt_RAP_BaseOperacion_PA.rdl";

                rap = DataUtil.NullString(rap).Length == 0 ? "0" : rap;
                base_operacion = DataUtil.NullString(base_operacion).Length == 0 ? "0" : base_operacion;

                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_RAP", Str_Value = rap });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_AERODROMO", Str_Value = base_operacion });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANIO", Str_Value = ano });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = mes });

                beReporte.FLG_EXPORT = 0;
                beReporte.FLG_PRINT = 1;

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarContactos()
        {

            string resultado = new T_GENM_CONTACTO_LN().prd_rpt_contacto_pa().ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        public ActionResult ReporteExcelContacto()
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte_Contactos_PA";


            try
            {
                List<T_GENM_CONTACTO> l_Contacto = new List<T_GENM_CONTACTO>();
                l_Contacto = new T_GENM_CONTACTO_LN().prd_lista_contacto_pa();

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("CONTACTOS");
                string color = "";
                var fila = 3;

                HojaData.Cell("A" + fila).SetValue("LISTADO DE CONTACTOS DEL PARQUE AÉREO")
                                  .Style
                                  .Font.SetBold(true);

                HojaData.Range("A" + fila + ":G" + fila).Merge().Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Font.SetBold(true);

                //
                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("ITEM").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("B" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("C" + fila).SetValue("DIRECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("D" + fila).SetValue("REPRESENATNTE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("E" + fila).SetValue("CARGO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("F" + fila).SetValue("CELULAR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("G" + fila).SetValue("CORREO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                int contador = 0;
                foreach (var item in l_Contacto)
                {
                    ++fila;

                    color = "";
                    contador = contador + 1;

                    HojaData.Cell("A" + fila).SetValue(contador)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("B" + fila).SetValue(item.XPERSONA_NATURAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("C" + fila).SetValue(item.DIRECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("D" + fila).SetValue(item.NOMBRE_COMPLETO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("E" + fila).SetValue(item.CARGO_DESCRIPCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("F" + fila).SetValue(item.TELEFONO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("G" + fila).SetValue(item.CORREO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                }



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

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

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

    }
}
