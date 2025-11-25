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
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class RptAerodromoController : baseController
    {
        //
        // GET: /RptAerodromo/
        [UserSystemAttribute]
        public ActionResult Index()
        {            
            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarReporte()
        {
            List<T_GENM_RPT_AERODROMO> listaOpcion = new T_GENM_RPT_AERODROMO_LN().prd_select_rpt_aerodromo();

            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_GENM_RPT_AERODROMO nodo in listaOpcion)
            {
                BETreeView Nodos = new BETreeView();
                Nodos.id = nodo.XID_RPT_AERODROMO.Trim();
                Nodos.expanded = true;
                Nodos.text = nodo.DESCRIPCION;
                Nodos.hasChildren = true;
                Nodos.selected = false;
                TreeviewNodes.Add(Nodos);
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult Reporte(string Index)
        {
            string Id_Reporte = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);

            BEReporteAerodromo o_Operacion = new BEReporteAerodromo();

            o_Operacion = new T_GENM_RPT_AERODROMO_LN().prd_rpt_filtro();

            return PartialView("_Reporte_" + Id_Reporte, o_Operacion);
        }
                
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAnio(string Id_Tipo_Ambito = "0", int Id_Flg = 0)
        {
            try
            {
                List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();

                l_Ano = new T_GENM_RPT_AERODROMO_LN().prd_get_anio(Id_Tipo_Ambito, Id_Flg);

                return Json(new
                {

                    rpta = true,
                    l_Ano = l_Ano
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetTipoOperacion(string Id_Ano, int Id_Tipo_Ambito)
        {
            try
            {
                List<T_MAE_FORMATO_OPERACION> l_T_MAE_FORMATO_OPERACION = new List<T_MAE_FORMATO_OPERACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_MAE_FORMATO_OPERACION = new T_MAE_FORMATO_OPERACION_LN().prd_get_tipo_operacion(Id_Tipo_Ambito, Id_Ano)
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetOACI(string Id_Ano = "0", int Id_Ambito = 0, int Id_Tipo_Operacion = 0, int Id_Departamento = 0, int Id_Origen = 0)
        {
            try
            {
                List<T_MAE_AERODROMO> l_T_MAE_AERODROMO = new List<T_MAE_AERODROMO>();
                
                l_T_MAE_AERODROMO = new T_GENM_RPT_AERODROMO_LN().prd_get_OACI(Id_Ano, Id_Tipo_Operacion, Id_Departamento, Id_Origen);
                
                return Json(new
                {

                    rpta = true,
                    l_T_MAE_AERODROMO = l_T_MAE_AERODROMO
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
        
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetContinente(string Id_Ano = "0", int Id_Ambito = 0, string Id_Tipo_Operacion = "0")
        {
            try
            {
                List<BEReporteAerodromo> l_Continente = new List<BEReporteAerodromo>();

                if (Id_Ambito == (int)EnumAmbito.Internacional)
                {
                    l_Continente = new T_GENM_RPT_AERODROMO_LN().prd_get_continente(Id_Ano, Id_Tipo_Operacion);
                }
                

                return Json(new
                {

                    rpta = true,
                    l_Continente = l_Continente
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPais(string Id_Ano = "0", int Id_Ambito = 0, string Id_Tipo_Operacion = "0", string Id_Continente = "0")
        {
            try
            {
                List<BEReporteAerodromo> l_Pais = new List<BEReporteAerodromo>();

                //Continente = Continente.Equals(string.Empty) == true ? "0" : DataUtil.ObjectToStringTryParse(Continente).ToUpper();

                if (Id_Ambito == (int)EnumAmbito.Internacional)
                {
                    l_Pais = new T_GENM_RPT_AERODROMO_LN().prd_get_pais(Id_Ano, Id_Tipo_Operacion, Id_Continente);
                }
                

                return Json(new
                {

                    rpta = true,
                    l_Pais = l_Pais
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetDepartamentoNacional(string Id_Ano = "0", string Id_Tipo_Operacion = "0", int Id_Ruta = 0, int Id_Ambito = 0)
        {
            try
            {
                List<BEReporteAerodromo> l_Departamento = new List<BEReporteAerodromo>();

                l_Departamento = new T_GENM_RPT_AERODROMO_LN().prd_get_depart_nac(Id_Ano, Id_Tipo_Operacion, Id_Ruta, Id_Ambito);

                return Json(new
                {

                    rpta = true,
                    l_Departamento = l_Departamento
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
        
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCiudadNacional(string Id_Ano = "0", string Id_Tipo_Operacion = "0", int Id_Ruta = 0, int Id_Ambito = 0, string Id_Departamento = "0")
        {
            try
            {
                List<BEReporteAerodromo> l_Ciudad = new List<BEReporteAerodromo>();

                l_Ciudad = new T_GENM_RPT_AERODROMO_LN().prd_get_ciudad_nac(Id_Ano, Id_Tipo_Operacion, Id_Ruta, Id_Ambito, Id_Departamento);

                return Json(new
                {

                    rpta = true,
                    l_Ciudad = l_Ciudad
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCiudadInternacional(string Id_Ano = "0", string Id_Tipo_Operacion = "0", string Id_Continente = "0", string Id_Pais = "0", int Id_Ruta = 0)
        {
            try
            {
                List<T_GENM_CIUDAD> l_Ciudad = new List<T_GENM_CIUDAD>();

                l_Ciudad = new T_GENM_RPT_AERODROMO_LN().prd_get_ciudad_int(Id_Ano, Id_Tipo_Operacion, Id_Continente, Id_Pais, Id_Ruta);

                return Json(new
                {

                    rpta = true,
                    l_Ciudad = l_Ciudad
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAllCiudad(string Id_Ambito = "0", string Id_Ano = "0", int Id_Origen = 0)
        {
            try
            {
                List<BEReporteAerodromo> l_Ciudad = new List<BEReporteAerodromo>();

                l_Ciudad = new T_GENM_RPT_AERODROMO_LN().prd_select_all_ciudad(Id_Ambito, Id_Ano, Id_Origen);

                return Json(new
                {

                    rpta = true,
                    l_Ciudad = l_Ciudad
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
        public JsonResult GetRpt1(string Id_Ambito = "0", string Id_Ano = "0", int Id_Origen = 0, string Id_Ciudad = "0")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();


            Id_Ambito = Id_Ambito.Equals(string.Empty) == true ? "0" : DataUtil.ObjectToStringTryParse(Id_Ambito).ToUpper();
            Id_Ano = Id_Ano.Equals(string.Empty) == true ? "0" : DataUtil.ObjectToStringTryParse(Id_Ano).ToUpper();
            Id_Ciudad = Id_Ciudad.Equals(string.Empty) == true ? "0" : DataUtil.ObjectToStringTryParse(Id_Ciudad).ToUpper();

            string resultado = "";
            string resultado1 = "";
            string resultado2 = "";

            try
            {
                
                resultado = new T_GENM_RPT_AERODROMO_LN().rptEstadistico(Id_Ambito, Id_Ano, Id_Origen, Id_Ciudad).ToString();

                resultado1 = resultado.Split('^')[0];
                resultado2 = resultado.Split('^')[1];

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    message = "Se produjo un error",
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                resultado1 = resultado1,
                resultado2 = resultado2
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetRpt2(string Id_Ano = "0", int Id_Ambito = 0, string Id_Tipo_Operacion = "0", int Id_Ruta_Nac = 0, string Id_Departamento_Nac = "0", string Id_Ciudad_Nac = "0", string Id_Continente = "0", string Id_Pais = "0", int Id_Ruta_Int = 0, string Id_Ciudad_Int = "0")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<BEReporteAerodromo> l_Reportes = new List<BEReporteAerodromo>();

            try
            {                
                if (Id_Ambito == (int)EnumAmbito.Nacional)
                {
                    l_Reportes = new T_GENM_RPT_AERODROMO_LN().prd_rpt_2(Id_Ano, Id_Tipo_Operacion, Id_Ciudad_Nac, Id_Ruta_Nac, Id_Ambito, Id_Departamento_Nac);
                }
                else
                {
                    l_Reportes = new T_GENM_RPT_AERODROMO_LN().prd_rpt_2_int(Id_Ano, Id_Tipo_Operacion, Id_Continente, Id_Pais, Id_Ruta_Int, Id_Ciudad_Int, Id_Ambito);
                }
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    message = "Se produjo un error",
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_Reportes = l_Reportes
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetRpt3(string Id_Ano = "0", int Id_Ambito = 0, string Id_Tipo_Operacion = "0", int Id_Ruta_Nac = 0, string Id_Departamento_Nac = "0", string Id_Ciudad_Nac = "0", string Id_Continente = "0", string Id_Pais = "0", int Id_Ruta_Int = 0, string Id_Ciudad_Int = "0")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            BEReporteAerodromo Reportes = new BEReporteAerodromo();
            
            if (Id_Ambito == (int)EnumAmbito.Nacional)
            {
                Reportes = new T_GENM_RPT_AERODROMO_LN().prd_rpt_3(Id_Ano, Id_Tipo_Operacion, Id_Ciudad_Nac, Id_Ruta_Nac, Id_Ambito, Id_Departamento_Nac);
            }
            else
            {
                Reportes = new T_GENM_RPT_AERODROMO_LN().prd_rpt_3_int(Id_Ano, Id_Tipo_Operacion, Id_Continente, Id_Pais, Id_Ruta_Int, Id_Ciudad_Int, Id_Ambito);
            }
            

            List<BEReporteAerodromo> l_Data_Reportes = new List<BEReporteAerodromo>();
            
            try
            {
                
                foreach (T_MAE_ANO itemAno in Reportes.l_T_Mae_Ano)
                {
                    string total_pasajero = "";
                    string total_vuelos = "";

                    foreach (T_MAE_MES itemMes in Reportes.l_T_Mae_Mes)
                    {
                        
                        if (Reportes.l_T_Operacion_Vuelo.Where(p => p.ID_ANO == itemAno.ID_ANO
                                                                   && p.ID_MES == itemMes.ID_MES ).Count() > 0)
                        {
                            total_pasajero += Reportes.l_T_Operacion_Vuelo.Where(p => p.ID_ANO == itemAno.ID_ANO
                                                                   && p.ID_MES == itemMes.ID_MES).First().TOT_PASJ.ToString() + ",";

                            total_vuelos += Reportes.l_T_Operacion_Vuelo.Where(p => p.ID_ANO == itemAno.ID_ANO
                                                                   && p.ID_MES == itemMes.ID_MES).First().VUEL_REALI.ToString() + ",";

                        }
                        else
                        {
                            total_pasajero += "null,";
                            total_vuelos += "null,";
                        }
                        
                    }

                    BEReporteAerodromo o_Reportes = new BEReporteAerodromo();

                    o_Reportes.DESC_ANIO = itemAno.DESCRIPCION;
                    o_Reportes.RESULT_PASAJERO = total_pasajero.TrimEnd(',');
                    o_Reportes.RESULT_VUELO = total_vuelos.TrimEnd(',');

                    l_Data_Reportes.Add(o_Reportes);


                }
                

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    message = "Se produjo un error",
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_Reportes = l_Data_Reportes,
                l_ano = Reportes.l_T_Mae_Ano
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetRpt3x(string Id_Ano = "0", int Id_Tipo_Operacion = 0)
        {
            bool flag = true;
            string message = "";

            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<BEReporteAerodromo> l_Reportes = new List<BEReporteAerodromo>();            

            try
            {

                l_Reportes = new T_GENM_RPT_AERODROMO_LN().prd_rpt_5(Id_Ano, Id_Tipo_Operacion);

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    message = "Se produjo un error",
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_Reportes = l_Reportes
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult ExportRpt1(string Id_Ano = "0", int Id_Ambito = 0, string Id_Tipo_Operacion = "0", int Id_Ruta_Nac = 0, string Id_Depart_Nac = "0", string Id_Ciudad_Nac = "0", int Id_Reporte = 0)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte Nacional";
            //string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            //string[] Celda_Excel = new string[100];

            //#region Generamos_Celdas_Alfabeto - EXCEL
            ///*GENERAMOS UN VECTOR PARA PINTAR EN LAS HOJAS DE EXCEL*/

            //int cont_vector = 0;
            //int p = 0;
            //for (int i = 0; i <= Alfabeto.Length; i++)
            //{
            //    if (cont_vector >= Alfabeto.Length)
            //    {
            //        if (i == Alfabeto.Length)
            //        {
            //            i = 0;
            //            Celda_Excel[cont_vector] = Celda_Excel[p].ToString() + Alfabeto.Substring(i, 1);
            //            p++;
            //        }
            //        else
            //            Celda_Excel[cont_vector] = Celda_Excel[p - 1].ToString() + Alfabeto.Substring(i, 1);
            //    }
            //    else
            //        Celda_Excel[cont_vector] = Alfabeto.Substring(i, 1);

            //    if (cont_vector < Celda_Excel.Count() - 1) cont_vector++;
            //    else break;
            //}

            //#endregion

            try
            {
                //Id_Oaci = Id_Oaci.Equals(string.Empty) == true ? "0" : DataUtil.ObjectToStringTryParse(Id_Oaci).ToUpper();
                //Id_Departamento = Id_Departamento.Equals(string.Empty) == true ? "0" : Id_Departamento;
                
                List<BEReporteAerodromo> l_Reportes = new List<BEReporteAerodromo>();
                l_Reportes = new T_GENM_RPT_AERODROMO_LN().prd_export_rpt_1(Id_Ano, Id_Ambito, Id_Tipo_Operacion, Id_Ruta_Nac, Id_Ciudad_Nac, Id_Depart_Nac);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Reporte Nacional");

                var fila = 4;

                HojaData.Cell("A" + fila).SetValue("Reporte Nacional")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    //.Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true);
                //.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Range("A" + fila + ":H" + fila).Merge();

                //

                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("Empresa").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("B" + fila).SetValue("Carga Operación").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("C" + fila).SetValue("Fecha Operación").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("D" + fila).SetValue("Año").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("E" + fila).SetValue("Mes").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("F" + fila).SetValue("Origen").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("G" + fila).SetValue("Departamento Origen").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("H" + fila).SetValue("Destino").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("I" + fila).SetValue("Departamento Destino").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                
                if (Id_Reporte == (int)EnumTipoRptAerodromo.Pasajero) 
                {
                    HojaData.Cell("J" + fila).SetValue("Total Pasajeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                }
                else if (Id_Reporte == (int)EnumTipoRptAerodromo.Carga)
                {
                    HojaData.Cell("J" + fila).SetValue("Total Carga").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                }
                else if (Id_Reporte == (int)EnumTipoRptAerodromo.Correo) 
                {
                    HojaData.Cell("J" + fila).SetValue("Total Correo").Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                      .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                      .Font.SetBold(true)
                                      .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                      .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                }
                else
                {
                    HojaData.Cell("J" + fila).SetValue("Total Vuelos").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                }


                


                foreach (var item in l_Reportes)
                {
                    ++fila;
                    HojaData.Cell("A" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("B" + fila).SetValue(item.DESC_OPERACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("C" + fila).SetValue(item.XFEC_OPERACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("D" + fila).SetValue(item.DESC_ANIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("E" + fila).SetValue(item.DESC_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("F" + fila).SetValue(item.DESC_ORIGEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("G" + fila).SetValue(item.DEPART_UBI_ORIGEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("H" + fila).SetValue(item.DESC_DESTINO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("I" + fila).SetValue(item.DEPART_UBI_DESTINO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    

                    if (Id_Reporte == (int)EnumTipoRptAerodromo.Pasajero)
                    {
                        HojaData.Cell("J" + fila).SetValue(item.TOT_PASJ)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    }
                    else if (Id_Reporte == (int)EnumTipoRptAerodromo.Carga)
                    {
                        HojaData.Cell("J" + fila).SetValue(item.TOT_CARGA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    }
                    else if (Id_Reporte == (int)EnumTipoRptAerodromo.Correo)
                    {
                        HojaData.Cell("J" + fila).SetValue(item.TOT_CORREO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    }
                    else
                    {
                        HojaData.Cell("J" + fila).SetValue(item.VUEL_REALI)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    }
                    
                }
                
                //HojaData.Range("A" + fila + ":" + "H" + fila).Style.Font.FontSize = 12;

                fila = 6;

                HojaData.Range("A" + fila + ":" + "J" + fila).SetAutoFilter();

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
        public ActionResult ExportRpt1Int(string Id_Ano = "0", int Id_Ambito = 0, string Id_Tipo_Operacion = "0", string Id_Continente = "0", string Id_Pais = "0", int Id_Ruta_Int = 0, string Id_Ciudad_Int = "0", int Id_Reporte = 0)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte Internacional";
            //string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            //string[] Celda_Excel = new string[100];

            //#region Generamos_Celdas_Alfabeto - EXCEL
            ///*GENERAMOS UN VECTOR PARA PINTAR EN LAS HOJAS DE EXCEL*/

            //int cont_vector = 0;
            //int p = 0;
            //for (int i = 0; i <= Alfabeto.Length; i++)
            //{
            //    if (cont_vector >= Alfabeto.Length)
            //    {
            //        if (i == Alfabeto.Length)
            //        {
            //            i = 0;
            //            Celda_Excel[cont_vector] = Celda_Excel[p].ToString() + Alfabeto.Substring(i, 1);
            //            p++;
            //        }
            //        else
            //            Celda_Excel[cont_vector] = Celda_Excel[p - 1].ToString() + Alfabeto.Substring(i, 1);
            //    }
            //    else
            //        Celda_Excel[cont_vector] = Alfabeto.Substring(i, 1);

            //    if (cont_vector < Celda_Excel.Count() - 1) cont_vector++;
            //    else break;
            //}

            //#endregion

            try
            {
                //Id_Continente = Id_Continente.Equals(string.Empty) == true ? "0" : DataUtil.ObjectToStringTryParse(Id_Continente).ToUpper();
                //Id_Pais = Id_Pais.Equals(string.Empty) == true ? "0" : Id_Pais;
                //Id_Ciudad = Id_Ciudad.Equals(string.Empty) == true ? "0" : Id_Ciudad;

                List<BEReporteAerodromo> l_Reportes = new List<BEReporteAerodromo>();
                l_Reportes = new T_GENM_RPT_AERODROMO_LN().prd_export_rpt_1_int(Id_Ano, Id_Ambito, Id_Tipo_Operacion, Id_Continente, Id_Pais, Id_Ruta_Int, Id_Ciudad_Int);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Reporte Internacional");

                var fila = 4;

                HojaData.Cell("A" + fila).SetValue("Reporte Internacional")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    //.Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true);
                //.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Range("A" + fila + ":J" + fila).Merge();

                //

                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("Empresa").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("B" + fila).SetValue("Carga Operación").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("C" + fila).SetValue("Fecha Operación").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("D" + fila).SetValue("Año").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("E" + fila).SetValue("Mes").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("F" + fila).SetValue("Continente").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("G" + fila).SetValue("Pais").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("H" + fila).SetValue("Origen").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                HojaData.Cell("I" + fila).SetValue("Destino").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                if (Id_Reporte == (int)EnumTipoRptAerodromo.Pasajero)
                {
                    HojaData.Cell("J" + fila).SetValue("Total Pasajeros").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                }
                else if (Id_Reporte == (int)EnumTipoRptAerodromo.Carga)
                {
                    HojaData.Cell("J" + fila).SetValue("Total Carga").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                }
                else if (Id_Reporte == (int)EnumTipoRptAerodromo.Correo)
                {
                    HojaData.Cell("J" + fila).SetValue("Total Correo").Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                      .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                      .Font.SetBold(true)
                                      .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                      .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                }
                else
                {
                    HojaData.Cell("J" + fila).SetValue("Total Vuelos").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                }





                foreach (var item in l_Reportes)
                {
                    ++fila;
                    HojaData.Cell("A" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("B" + fila).SetValue(item.DESC_OPERACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("C" + fila).SetValue(item.XFEC_OPERACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("D" + fila).SetValue(item.DESC_ANIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("E" + fila).SetValue(item.DESC_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("F" + fila).SetValue(item.CONTINENTE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("G" + fila).SetValue(item.PAIS)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("H" + fila).SetValue(item.ORIGEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("I" + fila).SetValue(item.DESTINO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                                       
                    if (Id_Reporte == (int)EnumTipoRptAerodromo.Pasajero)
                    {
                        HojaData.Cell("J" + fila).SetValue(item.TOT_PASJ)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    }
                    else if (Id_Reporte == (int)EnumTipoRptAerodromo.Carga)
                    {
                        HojaData.Cell("J" + fila).SetValue(item.TOT_CARGA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    }
                    else if (Id_Reporte == (int)EnumTipoRptAerodromo.Correo)
                    {
                        HojaData.Cell("J" + fila).SetValue(item.TOT_CORREO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    }
                    else
                    {
                        HojaData.Cell("J" + fila).SetValue(item.VUEL_REALI)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    }

                }

                //HojaData.Range("A" + fila + ":" + "H" + fila).Style.Font.FontSize = 12;

                fila = 6;

                HojaData.Range("A" + fila + ":" + "J" + fila).SetAutoFilter();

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
        public ActionResult ExportRpt2(int Id_Ano)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte 2";
            //string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            //string[] Celda_Excel = new string[100];

            //#region Generamos_Celdas_Alfabeto - EXCEL
            ///*GENERAMOS UN VECTOR PARA PINTAR EN LAS HOJAS DE EXCEL*/

            //int cont_vector = 0;
            //int p = 0;
            //for (int i = 0; i <= Alfabeto.Length; i++)
            //{
            //    if (cont_vector >= Alfabeto.Length)
            //    {
            //        if (i == Alfabeto.Length)
            //        {
            //            i = 0;
            //            Celda_Excel[cont_vector] = Celda_Excel[p].ToString() + Alfabeto.Substring(i, 1);
            //            p++;
            //        }
            //        else
            //            Celda_Excel[cont_vector] = Celda_Excel[p - 1].ToString() + Alfabeto.Substring(i, 1);
            //    }
            //    else
            //        Celda_Excel[cont_vector] = Alfabeto.Substring(i, 1);

            //    if (cont_vector < Celda_Excel.Count() - 1) cont_vector++;
            //    else break;
            //}

            //#endregion

            try
            {
                List<BEReporteAerodromo> l_Reportes = new List<BEReporteAerodromo>();
                l_Reportes = new T_GENM_RPT_AERODROMO_LN().prd_export_rpt_2(Id_Ano);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Reporte 2");

                var fila = 4;

                HojaData.Cell("A" + fila).SetValue("Listado de Operacion de Vuelo")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    //.Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true);
                //.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Range("A" + fila + ":AE" + fila).Merge();

                //

                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("Empresa").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("B" + fila).SetValue("Carga Operación").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("C" + fila).SetValue("Fecha Operación").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("D" + fila).SetValue("Año").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("E" + fila).SetValue("Mes").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("F" + fila).SetValue("OACI Origen").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("G" + fila).SetValue("OACI Desctino").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("H" + fila).SetValue("PASJ_PAG_DIR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("I" + fila).SetValue("PASJ_CONEX").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("J" + fila).SetValue("PASJ_NO_PAG").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("K" + fila).SetValue("PASJ_TRANSITO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("L" + fila).SetValue("TOT_PASJ").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("M" + fila).SetValue("TOT_INFAN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("N" + fila).SetValue("CARGA_DIR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("O" + fila).SetValue("CARGA_CONEX").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("P" + fila).SetValue("TOT_CARGA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("Q" + fila).SetValue("CORREO_DIR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("R" + fila).SetValue("CORREO_CONEX").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("S" + fila).SetValue("TOT_CORREO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("T" + fila).SetValue("VUEL_REALI").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("U" + fila).SetValue("DISTANCIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("V" + fila).SetValue("CAP_ASIEN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("W" + fila).SetValue("FAC_OCU_PASJ").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("X" + fila).SetValue("CAP_CARGA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("Y" + fila).SetValue("FAC_OCU_CARGA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("Z" + fila).SetValue("NUM_VUELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("AA" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("AB" + fila).SetValue("FAB_AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("AC" + fila).SetValue("MOD_AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("AD" + fila).SetValue("ESTADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                HojaData.Cell("AE" + fila).SetValue("OBSERVACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                foreach (var item in l_Reportes)
                {
                    ++fila;
                    HojaData.Cell("A" + fila).SetValue(item.RAZON_SOCIAL)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("B" + fila).SetValue(item.DESC_OPERACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("C" + fila).SetValue(item.XFEC_OPERACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("D" + fila).SetValue(item.DESC_ANIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("E" + fila).SetValue(item.DESC_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("F" + fila).SetValue(item.OACI_ORIGEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("G" + fila).SetValue(item.OACI_DESTINO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("H" + fila).SetValue(item.PASJ_PAG_DIR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("I" + fila).SetValue(item.PASJ_CONEX)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("J" + fila).SetValue(item.PASJ_NO_PAG)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("K" + fila).SetValue(item.PASJ_TRANSITO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("L" + fila).SetValue(item.TOT_PASJ)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("M" + fila).SetValue(item.TOT_INFAN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("N" + fila).SetValue(item.CARGA_DIR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("O" + fila).SetValue(item.CARGA_CONEX)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("P" + fila).SetValue(item.TOT_CARGA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("Q" + fila).SetValue(item.CORREO_DIR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("R" + fila).SetValue(item.CORREO_CONEX)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("S" + fila).SetValue(item.TOT_CORREO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("T" + fila).SetValue(item.VUEL_REALI)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("U" + fila).SetValue(item.DISTANCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("V" + fila).SetValue(item.CAP_ASIEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("W" + fila).SetValue(item.FAC_OCU_PASJ)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("X" + fila).SetValue(item.CAP_CARGA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("Y" + fila).SetValue(item.FAC_OCU_CARGA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("Z" + fila).SetValue(item.NUM_VUELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("AA" + fila).SetValue(item.MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("AB" + fila).SetValue(item.FAB_AERONAVE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("AC" + fila).SetValue(item.MOD_AERONAVE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("AD" + fila).SetValue(item.ESTADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("AE" + fila).SetValue(item.OBSERVACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    
                }

                //HojaData.Range("A" + fila + ":" + "H" + fila).Style.Font.FontSize = 12;

                fila = 6;

                HojaData.Range("A" + fila + ":" + "AE" + fila).SetAutoFilter();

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
                HojaData.Column(26).AdjustToContents();
                HojaData.Column(27).AdjustToContents();
                HojaData.Column(28).AdjustToContents();
                HojaData.Column(29).AdjustToContents();
                HojaData.Column(30).AdjustToContents();
                HojaData.Column(31).AdjustToContents();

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
        public ActionResult ExportRptEstadistica(string Id_Ambito = "0", string Id_Ano = "0", int Id_Origen = 0, string Id_Ciudad = "0", int Id_Reporte = 0)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = Id_Ambito == "1" ? "Reporte Nacional" : Id_Ambito == "2" ? "Reporte Internacional" : "Reporte Nac - Inter";

            string ciudad = Id_Origen == 1 ? "Origen" : Id_Origen == 2 ? "Destino" : "Origen - Destino";
            
            try
            {
                Id_Ambito = Id_Ambito.Equals(string.Empty) == true ? "0" : DataUtil.ObjectToStringTryParse(Id_Ambito).ToUpper();
                Id_Ano = Id_Ano.Equals(string.Empty) == true ? "0" : DataUtil.ObjectToStringTryParse(Id_Ano).ToUpper();
                Id_Ciudad = Id_Ciudad.Equals(string.Empty) == true ? "0" : DataUtil.ObjectToStringTryParse(Id_Ciudad).ToUpper();

                BEReporteAerodromo o_Reporte_Aerodromo = new T_GENM_RPT_AERODROMO_LN().prd_rpt_1(Id_Ambito, Id_Ano, Id_Origen, Id_Ciudad);

               
                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add(name_excel.ToString());

                var fila = 4;

                HojaData.Cell("A" + fila).SetValue(name_excel.ToString())
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    //.Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true);
                //.Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                

                if (Id_Reporte == (int)EnumTipoRptTiempo.Anual)
                {
                    HojaData.Range("A" + fila + ":C" + fila).Merge();
                }
                else
                {
                    HojaData.Range("A" + fila + ":D" + fila).Merge();
                }

                //

                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("Año").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                if (Id_Reporte == (int)EnumTipoRptTiempo.Anual)
                {

                    HojaData.Cell("B" + fila).SetValue(ciudad).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    
                    HojaData.Cell("C" + fila).SetValue("Vuelos Realizados").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    int tot_vuelo = 0;
                    foreach (var item in o_Reporte_Aerodromo.l_T_Rpt_Ano)
                    {
                        ++fila;
                        HojaData.Cell("A" + fila).SetValue(item.DESC_ANIO)
                                      .Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                      .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                        HojaData.Cell("B" + fila).SetValue(item.CIUDAD)
                                      .Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                      .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                        HojaData.Cell("C" + fila).SetValue(item.VUEL_REALI)
                                      .Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                      .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                        tot_vuelo = tot_vuelo + item.VUEL_REALI;
                    }

                    ++fila;

                    HojaData.Cell("A" + fila).SetValue("Total");

                    HojaData.Range("A" + fila + ":B" + fila).Merge();

                    HojaData.Range("A" + fila + ":B" + fila).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"))
                                  .Font.SetBold(true);
                                        
                    HojaData.Cell("C" + fila).SetValue(tot_vuelo)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"))
                                  .Font.SetBold(true); ;


                }else{

                    HojaData.Cell("B" + fila).SetValue("Mes").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    HojaData.Cell("C" + fila).SetValue(ciudad).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));
                    
                    HojaData.Cell("D" + fila).SetValue("Vuelos Realizados").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Font.SetFontColor(XLColor.FromHtml("#1F497D"))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                    int tot_vuelo_mes = 0;
                    foreach (var item in o_Reporte_Aerodromo.l_T_Rpt_Ano_Mes)
                    {
                        ++fila;
                        HojaData.Cell("A" + fila).SetValue(item.DESC_ANIO)
                                      .Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                      .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                        HojaData.Cell("B" + fila).SetValue(item.DESC_MES)
                                      .Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                      .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                        HojaData.Cell("C" + fila).SetValue(item.CIUDAD)
                                      .Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                      .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                        HojaData.Cell("D" + fila).SetValue(item.VUEL_REALI)
                                      .Style
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                      .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"));

                        tot_vuelo_mes = tot_vuelo_mes + item.VUEL_REALI;
                    }

                    ++fila;

                    HojaData.Cell("A" + fila).SetValue("Total");

                    HojaData.Range("A" + fila + ":C" + fila).Merge();
                    HojaData.Range("A" + fila + ":C" + fila).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"))
                                  .Font.SetBold(true); ;

                    HojaData.Cell("D" + fila).SetValue(tot_vuelo_mes)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium)
                                  .Border.SetOutsideBorderColor(XLColor.FromHtml("#31869B"))
                                  .Font.SetBold(true); ;

                }





                

                //HojaData.Range("A" + fila + ":" + "H" + fila).Style.Font.FontSize = 12;

                fila = 6;

                if (Id_Reporte == (int)EnumTipoRptTiempo.Anual)
                {
                    HojaData.Range("A" + fila + ":" + "C" + fila).SetAutoFilter();
                }
                else
                {
                    HojaData.Range("A" + fila + ":" + "D" + fila).SetAutoFilter();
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
