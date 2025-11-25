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
    public class RptCapacitacionPersonalController : baseController
    {
        //
        // GET: /RptCapacitacionPersonal/
        [UserSystem]
        public ActionResult Index()
        {
            BEReporteCapacitacionPersonal o_BECapacitacion = new BEReporteCapacitacionPersonal();

            o_BECapacitacion = new T_GENM_CAPACITACION_PERSONAL_LN().prd_select_reporte_personal();

            ViewBag.DireccionMTC = new T_GENM_TRABAJADOR_LN().prd_get_direcciones_mtc();

            return View(o_BECapacitacion);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult PersonalDGAC(string Id_Nombre, string Id_Coordinacion_Tecnica, string Id_Anio, string Id_Mes, string Id_Curso, string Id_Esfera, string Id_Institucion, string Id_Pais)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            StringBuilder Strbase = new StringBuilder();
            try
            {
                //Curso
                string Str_New_Id_Curso = "";
                if (DataUtil.NullString(Id_Curso).Length > 0)
                {
                    var Var_Curso = Id_Curso.Split(',');
                    foreach (var item in Var_Curso)
                    {
                        Str_New_Id_Curso = Str_New_Id_Curso + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                    }
                    Str_New_Id_Curso = Str_New_Id_Curso.Substring(0, Str_New_Id_Curso.Length - 1);
                }
                else
                    Str_New_Id_Curso = "";

                //Anio
                string Str_New_Id_Anio = "";
                if (DataUtil.NullString(Id_Anio).Length > 0)
                {
                    var Var_Anio = Id_Anio.Split(',');
                    foreach (var item in Var_Anio)
                    {
                        Str_New_Id_Anio = Str_New_Id_Anio + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                    }
                    Str_New_Id_Anio = Str_New_Id_Anio.Substring(0, Str_New_Id_Anio.Length - 1);
                }
                else
                    Str_New_Id_Anio = "";

                //Esfera
                string Str_New_Id_Esfera = "";
                if (DataUtil.NullString(Id_Esfera).Length > 0)
                {
                    var Var_Esfera = Id_Esfera.Split(',');
                    foreach (var item in Var_Esfera)
                    {
                        Str_New_Id_Esfera = Str_New_Id_Esfera + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                    }
                    Str_New_Id_Esfera = Str_New_Id_Esfera.Substring(0, Str_New_Id_Esfera.Length - 1);
                }
                else
                    Str_New_Id_Esfera = "";

                //Institución
                string Str_New_Id_Institucion = "";
                if (DataUtil.NullString(Id_Institucion).Length > 0)
                {
                    var Var_Institucion = Id_Institucion.Split(',');
                    foreach (var item in Var_Institucion)
                    {
                        Str_New_Id_Institucion = Str_New_Id_Institucion + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                    }
                    Str_New_Id_Institucion = Str_New_Id_Institucion.Substring(0, Str_New_Id_Institucion.Length - 1);
                }
                else
                    Str_New_Id_Institucion = "";

                //Pais
                string Str_New_Id_Pais = "";
                if (DataUtil.NullString(Id_Pais).Length > 0)
                {
                    var Var_Pais = Id_Pais.Split(',');
                    foreach (var item in Var_Pais)
                    {
                        Str_New_Id_Pais = Str_New_Id_Pais + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                    }
                    Str_New_Id_Pais = Str_New_Id_Pais.Substring(0, Str_New_Id_Pais.Length - 1);
                }
                else
                    Str_New_Id_Pais = "";


                rpta = true;
                Str = new T_GENM_CAPACITACION_PERSONAL_LN().rptPersonalDGAC(Id_Nombre, Id_Coordinacion_Tecnica, Str_New_Id_Anio, Id_Mes, Str_New_Id_Curso, Str_New_Id_Esfera, Str_New_Id_Institucion, Str_New_Id_Pais);

            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelPersonal(string Id_Nombre, string Id_Coordinacion_Tecnica, string Id_Anio, string Id_Mes, string Id_Curso, string Id_Esfera, string Id_Institucion, string Id_Pais)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Personal_DGAC.xls");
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

            //Curso
            string Str_New_Id_Curso = "";
            if (DataUtil.NullString(Id_Curso).Length > 0)
            {
                var Var_Curso = Id_Curso.Split(',');
                foreach (var item in Var_Curso)
                {
                    Str_New_Id_Curso = Str_New_Id_Curso + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                }
                Str_New_Id_Curso = Str_New_Id_Curso.Substring(0, Str_New_Id_Curso.Length - 1);
            }
            else
                Str_New_Id_Curso = "";

            //Anio
            string Str_New_Id_Anio = "";
            if (DataUtil.NullString(Id_Anio).Length > 0)
            {
                var Var_Anio = Id_Anio.Split(',');
                foreach (var item in Var_Anio)
                {
                    Str_New_Id_Anio = Str_New_Id_Anio + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                }
                Str_New_Id_Anio = Str_New_Id_Anio.Substring(0, Str_New_Id_Anio.Length - 1);
            }
            else
                Str_New_Id_Anio = "";

            //Esfera
            string Str_New_Id_Esfera = "";
            if (DataUtil.NullString(Id_Esfera).Length > 0)
            {
                var Var_Esfera = Id_Esfera.Split(',');
                foreach (var item in Var_Esfera)
                {
                    Str_New_Id_Esfera = Str_New_Id_Esfera + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                }
                Str_New_Id_Esfera = Str_New_Id_Esfera.Substring(0, Str_New_Id_Esfera.Length - 1);
            }
            else
                Str_New_Id_Esfera = "";

            //Institución
            string Str_New_Id_Institucion = "";
            if (DataUtil.NullString(Id_Institucion).Length > 0)
            {
                var Var_Institucion = Id_Institucion.Split(',');
                foreach (var item in Var_Institucion)
                {
                    Str_New_Id_Institucion = Str_New_Id_Institucion + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                }
                Str_New_Id_Institucion = Str_New_Id_Institucion.Substring(0, Str_New_Id_Institucion.Length - 1);
            }
            else
                Str_New_Id_Institucion = "";

            //Pais
            string Str_New_Id_Pais = "";
            if (DataUtil.NullString(Id_Pais).Length > 0)
            {
                var Var_Pais = Id_Pais.Split(',');
                foreach (var item in Var_Pais)
                {
                    Str_New_Id_Pais = Str_New_Id_Pais + CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey) + ",";
                }
                Str_New_Id_Pais = Str_New_Id_Pais.Substring(0, Str_New_Id_Pais.Length - 1);
            }
            else
                Str_New_Id_Pais = "";

            ViewBag.file = new T_GENM_CAPACITACION_PERSONAL_LN().rptPersonalDGACExport(Id_Nombre, Id_Coordinacion_Tecnica, Str_New_Id_Anio, Id_Mes, Str_New_Id_Curso, Str_New_Id_Esfera, Str_New_Id_Institucion, Str_New_Id_Pais);

            return View();

        }


        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ControlCapacitacion(string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            StringBuilder Strbase = new StringBuilder();
            try
            {
                /*
                rpta = true;
                Str = new T_GENM_CAPACITACION_PERSONAL_LN().rptControlCapacitacionDGAC(XID_DIRECCION_MTC,XID_COORDINACION_TECNICA);
                 */
                rpta = true;
                Str = new T_GENM_CAPACITACION_PERSONAL_LN().ConsolidadoCapacitacionEspecializacion(CShrapEncryption.EncryptString(XID_DIRECCION_MTC, VariablesWeb.AuthKey), CShrapEncryption.EncryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
            }
            catch (Exception ex)
            {
                rpta = false;
                message = ex.Message.ToString();
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult RptConsolidadoCapacitacion(string XID_DIRECCION_MTC_RRHH, string XID_COORDINACION_TECNICA_RRHH)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            StringBuilder Strbase = new StringBuilder();
            try
            {
                rpta = true;
                Str = new T_GENM_CAPACITACION_PERSONAL_LN().ConsolidadoCapacitacionEspecializacion(XID_DIRECCION_MTC_RRHH, XID_COORDINACION_TECNICA_RRHH);
            }
            catch (Exception ex)
            {
                rpta = false;
                message = ex.Message.ToString();
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportControlCapacitacion(string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Control_Capacitacion_DGAC.xls");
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

            ViewBag.file = new T_GENM_CAPACITACION_PERSONAL_LN().rptControlCapacitacionDGAC2(XID_DIRECCION_MTC, XID_COORDINACION_TECNICA);

            return View();
        }

        [UserSystemAttribute]
        public ActionResult ReporteProgramaEspecializacion(string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            var libroTrabajo = new XLWorkbook();
            var fechaActual = Variables.FechaHoy;
            int puntero_linea_inicio = 5;

            var name_excel = "";
            string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string[] Celda_Excel = new string[100];

            #region Generamos_Celdas_Alfabeto - EXCEL
            /*GENERAMOS UN VECTOR PARA PINTAR EN LAS HOJAS DE EXCEL*/

            int cont_vector = 0;
            int p = 0;
            for (int i = 0; i <= Alfabeto.Length ; i++ )
            {
                if (cont_vector >= Alfabeto.Length)
                {
                    if (i == Alfabeto.Length)
                    {
                        i = 0;
                        Celda_Excel[cont_vector] = Celda_Excel[p].ToString() + Alfabeto.Substring(i, 1);
                        p++;
                    }
                    else
                        Celda_Excel[cont_vector] = Celda_Excel[p-1].ToString() + Alfabeto.Substring(i, 1);       
                }
                else
                    Celda_Excel[cont_vector] = Alfabeto.Substring(i, 1);

                if (cont_vector < Celda_Excel.Count()-1) cont_vector++;
                else break;
            }

            #endregion

                try
                {
                    List<T_GEND_DIRECCION_COORDINACION> l_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION_LN().PRD_PAG_DIREC_COORDINACION_MTC(XID_DIRECCION_MTC, XID_COORDINACION_TECNICA, 1, 10);
                    name_excel = DataUtil.NullString(l_GEND_DIRECCION_COORDINACION.First().DES_DIRECCION) + " / " + DataUtil.NullString(l_GEND_DIRECCION_COORDINACION.First().DES_COORDINACION);

                    T_GEND_DIRECCION_COORDINACION o_GEND_DIRECCION_COORDINACION = new T_GENM_CAPACITACION_PERSONAL_LN().PRD_EXPORT_PROG_ESPECIALIZACION(CShrapEncryption.EncryptString(XID_DIRECCION_MTC, VariablesWeb.AuthKey), CShrapEncryption.EncryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));

                    int cont_area = 0;
                    string Nombre_Hoja = "";
                    // Generamos las Hojas de Trabajo

                    if (o_GEND_DIRECCION_COORDINACION.l_GEND_DIRECCION_COORDINACION.Count() > 0)
                    {

                    

                            foreach (T_GEND_DIRECCION_COORDINACION Area_Coordinacion in o_GEND_DIRECCION_COORDINACION.l_GEND_DIRECCION_COORDINACION)
                            {
                                int puntero_y = puntero_linea_inicio;
                                int puntero_alfabeth = 0;

                                cont_area++;
                                #region Obtenemos el nombre de la Hoja
                                try
                                {
                                    if (DataUtil.NullString(Area_Coordinacion.DES_COORDINACION).Length <= 31) libroTrabajo.Worksheets.Add(Area_Coordinacion.DES_COORDINACION);
                                    else
                                    {
                                        var nombre_array = Area_Coordinacion.DES_COORDINACION.Split('-');
                                        if (nombre_array.Count() == 2) Nombre_Hoja = nombre_array[1].ToString();
                                        if (nombre_array.Count() == 3) Nombre_Hoja = nombre_array[1].ToString() + "-" + nombre_array[2].ToString();
                                        if (nombre_array.Count() == 4) Nombre_Hoja = nombre_array[1].ToString() + "-" + nombre_array[2].ToString() + "-" + nombre_array[3].ToString();
                                    }
                                }
                                catch (Exception)
                                {
                                    Nombre_Hoja = "Area Detectada" + cont_area.ToString();
                                }
                                #endregion
                                //SETEAMOS EL NOMBRE DE LA HOJA
                                var HojaData = libroTrabajo.Worksheets.Add(Nombre_Hoja.ToString());

                                //OBTENEMOS LOS CURSOS SEGÚN EL PROGRAMA DE ESPECIALIZACION DEL INSPECTOR
                                T_GEND_DIRECCION_COORDINACION o_Cursos_Especialidad = new T_GENM_CAPACITACION_PERSONAL_LN().PRD_RPT_CONSOLIDADO_CURSOS_ESPECIALIDAD(Area_Coordinacion.XID_DIRECCION_MTC, Area_Coordinacion.XID_COORDINACION_TECNICA);

                                //THEAD

                                /*Imagen*/
                                WebClient wc = new WebClient();
                                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                                MemoryStream ms_image = new MemoryStream(bytes);

                                HojaData.AddPicture(ms_image)
                                    .MoveTo(HojaData.Cell("A1").Address)
                                    .Scale(0.7);
                                
                                /*Fila 1*/
                                HojaData.Cell(Celda_Excel[puntero_alfabeth] + puntero_y.ToString()).SetValue("")
                                    .Style
                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                    .Fill.SetBackgroundColor(XLColor.Silver)
                                    .Font.SetBold(true)
                                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                                HojaData.Cell(Celda_Excel[puntero_alfabeth + 1] + puntero_y.ToString()).SetValue("CURSOS DE ESPECIALIDAD");
                                HojaData.Range(Celda_Excel[puntero_alfabeth + 1] + puntero_y.ToString()+":"+ Celda_Excel[puntero_alfabeth + o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.Count()*2] + puntero_y.ToString()).Row(1).Merge()
                                    .Style
                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                    .Fill.SetBackgroundColor(XLColor.Silver)
                                    .Font.SetBold(true)
                                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                                /*Fila 2*/
                                puntero_alfabeth = 0;
                                puntero_y ++;

                                HojaData.Cell(Celda_Excel[puntero_alfabeth] + puntero_y.ToString()).SetValue("NOMBRE")
                                    .Style
                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                    .Fill.SetBackgroundColor(XLColor.Silver)
                                    .Font.SetBold(true)
                                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                                int recorrido_derecha = 0;
                                foreach (T_GEND_PROGRAMA_ESPECIALIDAD Item_Curso in o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(m => m.NOMBRE_ESPECIALIDAD))
                                {
                                    HojaData.Cell(Celda_Excel[recorrido_derecha*2 + 1] + puntero_y.ToString()).SetValue(Item_Curso.NOMBRE_ESPECIALIDAD.ToString());
                                    HojaData.Range(Celda_Excel[recorrido_derecha * 2 + 1] + puntero_y.ToString() + ":" + Celda_Excel[recorrido_derecha * 2 + 2] + puntero_y.ToString()).Row(1).Merge()
                                    .Style
                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                    .Fill.SetBackgroundColor(XLColor.Silver)
                                    .Font.SetBold(true)
                                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                                    recorrido_derecha++;
                                }

                                /*Fila 3*/
                                puntero_alfabeth = 0;
                                puntero_y++;

                                HojaData.Cell(Celda_Excel[puntero_alfabeth] + puntero_y.ToString()).SetValue(Area_Coordinacion.DES_COORDINACION)
                                    .Style
                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                    .Fill.SetBackgroundColor(XLColor.Silver)
                                    .Font.SetBold(true)
                                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                                recorrido_derecha = 0;
                                foreach (T_GEND_PROGRAMA_ESPECIALIDAD Item_Curso in o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(m => m.NOMBRE_ESPECIALIDAD))
                                {
                                    HojaData.Cell(Celda_Excel[recorrido_derecha * 2 + 1] + puntero_y.ToString()).SetValue(Item_Curso.STR_FRECUENCIA.ToString());
                                    HojaData.Range(Celda_Excel[recorrido_derecha * 2 + 1] + puntero_y.ToString() + ":" + Celda_Excel[recorrido_derecha * 2 + 2] + puntero_y.ToString()).Row(1).Merge()
                                    .Style
                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                    .Fill.SetBackgroundColor(XLColor.Silver)
                                    .Font.SetBold(true)
                                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                                    recorrido_derecha++;
                                }

                                //Recorremos a los Trabajadores
                                foreach (T_GENM_TRABAJADOR item_Trabajador in o_GEND_DIRECCION_COORDINACION.l_GENM_TRABAJADOR.Where(tra=>tra.ID_DIRECCION_MTC == Area_Coordinacion.ID_DIRECCION_MTC && tra.ID_COORDINACION_TECNICA == Area_Coordinacion.ID_COORDINACION_TECNICA).OrderBy(or=>or.FULLNAME_PERSONA_NATURAL))
                                {
                                    /*Fila contenido*/
                                    puntero_alfabeth = 0;
                                    puntero_y++;

                                    HojaData.Cell(Celda_Excel[puntero_alfabeth] + puntero_y.ToString()).SetValue(item_Trabajador.FULLNAME_PERSONA_NATURAL)
                                   .Style
                                   .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                   .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                   .Font.SetBold(true)
                                   .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                                    if (o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                                    {

                                        List<T_GEND_PROGRAMA_ESPECIALIDAD> l_Especialidad = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_VIEW_PROG_ESPEC_TRABAJADOR(item_Trabajador.XID_TRABAJADOR);

                                        recorrido_derecha = 0;
                                        //Recorremos los cursos de Especialidad
                                        foreach (T_GEND_PROGRAMA_ESPECIALIDAD Item_Curso in o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(m => m.NOMBRE_ESPECIALIDAD))
                                        {

                                            List<T_GEND_PROGRAMA_ESPECIALIDAD> new_especialidad = l_Especialidad.Where(px => px.ID_DPROGRAMA_ESPECIALIDAD == Item_Curso.ID_DPROGRAMA_ESPECIALIDAD).ToList();

                                            if (new_especialidad.First().FLG_REQUISITO)
                                            {
                                                HojaData.Cell(Celda_Excel[recorrido_derecha * 2 + 1] + puntero_y.ToString()).SetValue(new_especialidad.First().STR_FEC_CAPACITACION.ToString())
                                                .Style
                                                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                                .Fill.SetBackgroundColor(XLColor.LightBlue)
                                                .Font.SetBold(true)
                                                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                                                if (new_especialidad.First().SEMAFORO != "White")
                                                {
                                                    HojaData.Cell(Celda_Excel[recorrido_derecha * 2 + 2] + puntero_y.ToString()).SetValue("")
                                                    .Style
                                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                                    .Fill.SetBackgroundColor(XLColor.FromHtml(new_especialidad.First().SEMAFORO))
                                                    .Font.SetBold(true)
                                                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                                                }
                                                else
                                                {
                                                    HojaData.Cell(Celda_Excel[recorrido_derecha * 2 + 2] + puntero_y.ToString()).SetValue("")
                                                    .Style
                                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                                    .Font.SetBold(true)
                                                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                                                }
                                        
                                            }
                                            else
                                            {
                                                HojaData.Cell(Celda_Excel[recorrido_derecha * 2 + 1] + puntero_y.ToString()).SetValue(new_especialidad.First().STR_FEC_CAPACITACION.ToString())
                                                .Style
                                                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                                .Font.SetBold(true)
                                                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                                                if (new_especialidad.First().SEMAFORO != "White")
                                                {
                                                    HojaData.Cell(Celda_Excel[recorrido_derecha * 2 + 2] + puntero_y.ToString()).SetValue("")
                                                    .Style
                                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                                    .Fill.SetBackgroundColor(XLColor.FromHtml(new_especialidad.First().SEMAFORO))
                                                    .Font.SetBold(true)
                                                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                                                }
                                                else
                                                {
                                                    HojaData.Cell(Celda_Excel[recorrido_derecha * 2 + 2] + puntero_y.ToString()).SetValue("")
                                                    .Style
                                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                                    .Font.SetBold(true)
                                                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                                                }
                                            }

                                    

                                            recorrido_derecha++;
                                        }
                                    }
                                }


                                /*Imagen*/
                                byte[] bytes1 = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=Leyenda_Instruccion.png");
                                MemoryStream ms_image1 = new MemoryStream(bytes1);

                                HojaData.AddPicture(ms_image1)
                                    .MoveTo(HojaData.Cell(Celda_Excel[puntero_alfabeth] + (puntero_y + 2).ToString()).Address)
                                    .Scale(0.7);

                                var row = HojaData.Row(puntero_linea_inicio + 1);
                                row.Height = 150;
                                row.AdjustToContents();

                                //Ajustamos el contenido
                                for (int x = 0; x <= o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.Count(); x++ )
                                {
                                    HojaData.Column(x+1).AdjustToContents();
                                }
                        
                            }               
                    }
                    else
                    {
                        var HojaData = libroTrabajo.Worksheets.Add("Hoja 1");
                        name_excel = "Sin Registros"; 
                    }

                }
                catch (Exception)
                {
                    name_excel = "Error";
                }
            

            using (MemoryStream stream = new MemoryStream())
            {
                libroTrabajo.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }
        }


    }
}
