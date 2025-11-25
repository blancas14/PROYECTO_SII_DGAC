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
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class EmpresaRegulacionController : baseController
    {
        //
        // GET: /EmpresaRegulacion/

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();

            if (VariablesWeb.oT_Genm_Ea != null)
            {
                o_GENM_PERSONA_JURIDICA.RUC = VariablesWeb.oT_Genm_Ea.RUC;
                o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = VariablesWeb.oT_Genm_Ea.RAZON_SOCIAL;
            }

            ViewBag.L_FORMATO_OPERA_DRP = new T_MAE_FORMATO_OPERACION_LN().PRD_PAG_FORMATO_OPERA_DRP("", 1, 99).OrderBy(P => P.ID_FORMATO_OPERACION).ToList();

            return View(o_GENM_PERSONA_JURIDICA);
        }

        [UserSystem]
        public ActionResult ListarEmpresaAeronautica(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA, int page = 0, int pageSize = 10)
        {
            Session["oT_Genm_Ea"] = o_GENM_PERSONA_JURIDICA;

            //List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_pagina_empresa_aeronautica(o_GENM_PERSONA_JURIDICA, page, pageSize);
            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pagina_empresa_aeronautica(o_GENM_PERSONA_JURIDICA, page, pageSize);

            pageSize = l_GENM_PERSONA_JURIDICA.Count == 0 ? 0 : l_GENM_PERSONA_JURIDICA[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_PERSONA_JURIDICA }, JsonRequestBehavior.AllowGet);
        }

        private bool oT_Genm_Usuario(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA)
        {
            if (!String.IsNullOrEmpty(o_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA))
            {
                T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

                oT_Genm_Usuario.XPERSONA_JURIDICA = o_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA;
                oT_Genm_Usuario.RAZON_SOCIAL = o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL;

                Session["oT_Genm_Usuario"] = oT_Genm_Usuario;

                return true;
            }
            else
            {
                return false;
            }
        }


        [UserSystem]
        public ActionResult CargaOperacionesVuelo(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA)
        {
            if (oT_Genm_Usuario(o_GENM_PERSONA_JURIDICA))
            {
                return RedirectToAction("CargaOperacionVuelo", "OperacionVuelo");
            }
            else
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult ReporteEmpresaAeronautica(string XPERSONAJURIDICA, string XFORMATO)
        {
            T_GENM_PERSONA_JURIDICA objPersonaJuridica = new T_GENM_PERSONA_JURIDICA();

            var libroTrabajo = new XLWorkbook();
            string NameSheet = "";

            int _ID_FORMATO_OPERACION = DataUtil.NullString(XFORMATO).Length == 0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XFORMATO, VariablesWeb.AuthKey));
            NameSheet = "Form_" + _ID_FORMATO_OPERACION.ToString();

            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().PRD_DOWNLOAD_FORMAT_OPERACION(XPERSONAJURIDICA, XFORMATO);
            T_MAE_FORMATO_OPERACION obj_FormatoOperacion = new T_MAE_FORMATO_OPERACION_LN().PRD_MSELECT_FORMATO_OPERA_DRP(XFORMATO);

            if (obj_FormatoOperacion.ID_TIPO_AMBITO == (int)EnumTipoAmbito.INTERNACIONAL)
            {
                FormatoInternacional(libroTrabajo);
            }
            else
            {
                if (obj_FormatoOperacion.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_TURISTICO) FormatoTuristico(libroTrabajo);
                else if (obj_FormatoOperacion.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_DEPORTIVO) FormatoDeportivo(libroTrabajo);
                else if (obj_FormatoOperacion.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.ESCUELA_AVIACION) FormatoAviacion(libroTrabajo);
                else if (obj_FormatoOperacion.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_HELICOPTERO) FormatoHelicoptero(libroTrabajo);

                else if (obj_FormatoOperacion.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_NO_REGULAR) FormatoNacNoRegular(libroTrabajo, o_GENM_PERSONA_JURIDICA, obj_FormatoOperacion.ID_FORMATO_OPERACION);
                else if (obj_FormatoOperacion.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_NO_REGULAR_CARGA) FormatoNacNoRegular(libroTrabajo, o_GENM_PERSONA_JURIDICA, obj_FormatoOperacion.ID_FORMATO_OPERACION);
                else if (obj_FormatoOperacion.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_AVIACION_GENERAL) FormatoNacNoRegular(libroTrabajo, o_GENM_PERSONA_JURIDICA, obj_FormatoOperacion.ID_FORMATO_OPERACION);
                else if (obj_FormatoOperacion.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_AVIACION_PRIVADA) FormatoNacNoRegular(libroTrabajo, o_GENM_PERSONA_JURIDICA, obj_FormatoOperacion.ID_FORMATO_OPERACION);

                else if (obj_FormatoOperacion.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_REGULAR) FormatoNacRegular(libroTrabajo, o_GENM_PERSONA_JURIDICA);

                ParametrosCarga(libroTrabajo, o_GENM_PERSONA_JURIDICA);
            }

            using (MemoryStream stream = new MemoryStream())
            {
                libroTrabajo.SaveAs(stream);
                string NameFile = "(" + DataUtil.NullString(NameSheet.Replace('_', ' ')) + ")";
                o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL =  o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL.ToString() +" "+ NameFile.ToString();
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL.Trim() + ".xlsx");
            }
        }
        //FORMATO INTERNACIONAL
        private void FormatoInternacional(XLWorkbook libroTrabajo)
        {
            var hojaHorasOperacion = libroTrabajo.Worksheets.Add("OPERACION");

            // Fila 1
            hojaHorasOperacion.Cell("A1").SetValue("EMPRESA \n (a)");
            hojaHorasOperacion.Range("A1:A2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("A1:A2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("B1").SetValue("FECHA \n (a)");
            hojaHorasOperacion.Range("B1:B2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("B1:B2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C1").SetValue("AERODROMO");
            hojaHorasOperacion.Range("C1:F1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C6:F6").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C2").SetValue("CONTINENTE \n (b)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("D2").SetValue("PAIS \n (c)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("D2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("E2").SetValue("ORIGEN \n (d)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("E2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("F2").SetValue("DESTINO \n (e)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("F2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("G1").SetValue("PASAJEROS PAGOS DIRECTOS \n (f)");
            hojaHorasOperacion.Range("G1:G2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("G1:G2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("H1").SetValue("PASAJEROS EN CONEXION \n (g)");
            hojaHorasOperacion.Range("H1:H2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("H1:H2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("I1").SetValue("PASAJEROS NO PAGOS \n (h)");
            hojaHorasOperacion.Range("I1:I2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("I1:I2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("J1").SetValue("PASAJEROS EN TRANSITO \n (i)");
            hojaHorasOperacion.Range("J1:J2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("J1:J2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("K1").SetValue("TOTAL PASAJEROS \n (j) \n (f+g+h+i)");
            hojaHorasOperacion.Range("K1:K2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("K1:K2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("L1").SetValue("TOTAL INFANTES \n (k)");
            hojaHorasOperacion.Range("L1:L2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightSalmonPink)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("L1:L2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("M1").SetValue("CARGA (KG) DIRECTO \n (l)");
            hojaHorasOperacion.Range("M1:M2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("M1:M2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("N1").SetValue("CARGA (KG) EN CONEXION Y/O TRANSBORDO \n (m)");
            hojaHorasOperacion.Range("N1:N2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("N1:N2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("O1").SetValue("TOTAL CARGA (KG) \n (n) \n (l+m)");
            hojaHorasOperacion.Range("O1:O2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("O1:O2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("P1").SetValue("CORREO (KG) DIRECTO \n (o)");
            hojaHorasOperacion.Range("P1:P2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetWrapText(true)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("P1:P2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Q1").SetValue("CORREO (KG) EN CONEXION \n (p)");
            hojaHorasOperacion.Range("Q1:Q2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Q1:Q2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("R1").SetValue("TOTAL CORREO (KG.) \n (q) \n (o+p)");
            hojaHorasOperacion.Range("R1:R2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("R1:R2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("S1").SetValue("VUELOS REALIZADOS \n (r)");
            hojaHorasOperacion.Range("S1:S2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("S1:S2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("T1").SetValue("DISTANCIA (Km) \n (s)");
            hojaHorasOperacion.Range("T1:T2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("T1:T2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("U1").SetValue("CAPACIDAD DE ASIENTOS QUE TIENE LA AERONAVE \n (t)");
            hojaHorasOperacion.Range("U1:U2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("U1:U2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("V1").SetValue("FACTOR DE OCUPACION DE PASAJEROS \n (u) \n (j/t)");
            hojaHorasOperacion.Range("V1:V2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("V1:V2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("W1").SetValue("CAPACIDAD DE CARGA (KG.) DISPONIBLE DE LA AERONAVE \n (v)");
            hojaHorasOperacion.Range("W1:W2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("W1:W2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("X1").SetValue("FACTOR DE OCUPACION DE LA CARGA (KG.) \n (w) \n ((n+q)/v)");
            hojaHorasOperacion.Range("X1:X2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("X1:X2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Y1").SetValue("NUMERO DE VUELO \n (x)");
            hojaHorasOperacion.Range("Y1:Y2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Y1:Y2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Z1").SetValue("MATRICULA DEL AVION \n (y)");
            hojaHorasOperacion.Range("Z1:Z2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Z1:Z2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AA1").SetValue("FABRICANTE \n (z)");
            hojaHorasOperacion.Range("AA1:AA2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AA1:AA2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AB1").SetValue("MODELO \n (aa)");
            hojaHorasOperacion.Range("AB1:AB2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AB1:AB2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AC1").SetValue("DESIGNADOR \n OACI \n (ab)");
            hojaHorasOperacion.Range("AC1:AC2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AC1:AC2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AD1").SetValue("PESO  \n MAXIMO \n (ac)");
            hojaHorasOperacion.Range("AD1:AD2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AD1:AD2").Style.Font.FontSize = 8;

            //Fila 3
            hojaHorasOperacion.Cell("A3").SetValue("ID_EMPRESA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("B3").SetValue("FEC_OPERACION")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("C3").SetValue("CONTINENTE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("D3").SetValue("PAIS")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("E3").SetValue("ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("F3").SetValue("DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("G3").SetValue("PASJ_PAG_DIR")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("H3").SetValue("PASJ_CONEX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("I3").SetValue("PASJ_NO_PAG")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("J3").SetValue("PASJ_TRANSITO")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("K3").SetValue("TOT_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("L3").SetValue("TOT_INFAN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("M3").SetValue("CARGA_DIR")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("N3").SetValue("CARGA_CONEX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("O3").SetValue("TOT_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("P3").SetValue("CORREO_DIR")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Q3").SetValue("CORREO_CONEX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("R3").SetValue("TOT_CORREO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("S3").SetValue("VUEL_REALI")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("T3").SetValue("DISTANCIA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);

            hojaHorasOperacion.Cell("U3").SetValue("CAP_ASIEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("V3").SetValue("FAC_OCU_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("W3").SetValue("CAP_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("X3").SetValue("FAC_OCU_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Y3").SetValue("NUM_VUELO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Z3").SetValue("MATRICULA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AA3").SetValue("FAB_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AB3").SetValue("MOD_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AC3").SetValue("DESIGNADOR_OACI")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AD3").SetValue("PESO_MAX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);

            hojaHorasOperacion.Range("A3:AD3").SetAutoFilter();

            hojaHorasOperacion.Column(1).AdjustToContents();
            hojaHorasOperacion.Column(1).Width = 15;
            hojaHorasOperacion.Column(2).AdjustToContents();
            hojaHorasOperacion.Column(2).Width = 13;
            hojaHorasOperacion.Column(3).AdjustToContents();
            hojaHorasOperacion.Column(3).Width = 18;
            hojaHorasOperacion.Column(4).AdjustToContents();
            hojaHorasOperacion.Column(4).Width = 18;
            hojaHorasOperacion.Column(5).AdjustToContents();
            hojaHorasOperacion.Column(5).Width = 13;
            hojaHorasOperacion.Column(6).AdjustToContents();
            hojaHorasOperacion.Column(6).Width = 13;
            hojaHorasOperacion.Column(7).AdjustToContents();
            hojaHorasOperacion.Column(7).Width = 13;
            hojaHorasOperacion.Column(8).AdjustToContents();
            hojaHorasOperacion.Column(8).Width = 13;
            hojaHorasOperacion.Column(9).AdjustToContents();
            hojaHorasOperacion.Column(9).Width = 13;
            hojaHorasOperacion.Column(10).AdjustToContents();
            hojaHorasOperacion.Column(10).Width = 13;
            hojaHorasOperacion.Column(11).AdjustToContents();
            hojaHorasOperacion.Column(11).Width = 13;
            hojaHorasOperacion.Column(12).AdjustToContents();
            hojaHorasOperacion.Column(12).Width = 13;
            hojaHorasOperacion.Column(13).AdjustToContents();
            hojaHorasOperacion.Column(13).Width = 13;
            hojaHorasOperacion.Column(14).AdjustToContents();
            hojaHorasOperacion.Column(14).Width = 13;
            hojaHorasOperacion.Column(15).AdjustToContents();
            hojaHorasOperacion.Column(15).Width = 13;
            hojaHorasOperacion.Column(16).AdjustToContents();
            hojaHorasOperacion.Column(16).Width = 13;

            hojaHorasOperacion.Column(17).AdjustToContents();
            hojaHorasOperacion.Column(17).Width = 13;
            hojaHorasOperacion.Column(18).AdjustToContents();
            hojaHorasOperacion.Column(18).Width = 13;
            hojaHorasOperacion.Column(19).AdjustToContents();
            hojaHorasOperacion.Column(19).Width = 13;
            hojaHorasOperacion.Column(20).AdjustToContents();
            hojaHorasOperacion.Column(20).Width = 13;
            hojaHorasOperacion.Column(21).AdjustToContents();
            hojaHorasOperacion.Column(21).Width = 13;
            hojaHorasOperacion.Column(22).AdjustToContents();
            hojaHorasOperacion.Column(22).Width = 13;
            hojaHorasOperacion.Column(23).AdjustToContents();
            hojaHorasOperacion.Column(23).Width = 13;
            hojaHorasOperacion.Column(24).AdjustToContents();
            hojaHorasOperacion.Column(24).Width = 13;
            hojaHorasOperacion.Column(25).AdjustToContents();
            hojaHorasOperacion.Column(25).Width = 13;
            hojaHorasOperacion.Column(26).AdjustToContents();
            hojaHorasOperacion.Column(26).Width = 13;
            hojaHorasOperacion.Column(27).AdjustToContents();
            hojaHorasOperacion.Column(27).Width = 18;
            hojaHorasOperacion.Column(28).AdjustToContents();
            hojaHorasOperacion.Column(28).Width = 18;
            hojaHorasOperacion.Column(29).AdjustToContents();
            hojaHorasOperacion.Column(29).Width = 15;
            hojaHorasOperacion.Column(30).AdjustToContents();
            hojaHorasOperacion.Column(30).Width = 15;

            hojaHorasOperacion.Cell("B1").Comment.AddText("FECHA DE LA OPERACIÓN, SEGÚN EL MES Y AÑO DEL REPORTE");
            hojaHorasOperacion.Cell("A1").Comment.AddText("CÓDIGO DE EMPRESA");

            hojaHorasOperacion.Rows().AdjustToContents();
            hojaHorasOperacion.Rows("1").Height = 45;
            hojaHorasOperacion.Rows("2").Height = 55;
        }
        //PARAMETROS DE CARGA
        private void ParametrosCarga(XLWorkbook libroTrabajo, T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA)
        {
            int fila = 0;
            // Hoja de parametros
            var hojaParametros = libroTrabajo.Worksheets.Add("PARAMETROS");
            // Fila 1: Cabecera de parametros
            hojaParametros.Cell("A1").Value = "AEROPUERTOS";
            hojaParametros.Range("A1:B1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("C1").Value = "MESES";
            hojaParametros.Range("C1:D1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Orange)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

            // Fila 2: Cabecera de parametros
            hojaParametros.Cell("A2").SetValue("Código")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("B2").SetValue("Nombre").Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("C2").SetValue("Código").Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            hojaParametros.Cell("D2").SetValue("Nombre")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

            // Columna 1: Código de personal
            fila = 2;
            foreach (var item in o_GENM_PERSONA_JURIDICA.l_AERODROMO)
            {
                ++fila;
                hojaParametros.Cell("A" + fila).SetValue(item.OACI)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaParametros.Cell("B" + fila).SetValue(item.DESCRIPCION)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }

            fila = 2;
            foreach (var item in o_GENM_PERSONA_JURIDICA.l_MES)
            {
                ++fila;
                hojaParametros.Cell("C" + fila).SetValue(item.ID_MES)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaParametros.Cell("D" + fila).SetValue(item.DESCRIPCION)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }

            hojaParametros.Column(2).AdjustToContents();
            hojaParametros.Column(4).AdjustToContents();
        }
        //FORMATO PARA TURISTICO
        private void FormatoTuristico(XLWorkbook libroTrabajo)
        {
            var hojaHorasOperacion = libroTrabajo.Worksheets.Add("OPERACION");

            hojaHorasOperacion.Cell("A1").SetValue("EMPRESA \n (a)");
            hojaHorasOperacion.Range("A1:A2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("A1:A2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("B1").SetValue("FECHA \n (b)");
            hojaHorasOperacion.Range("B1:B2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("B1:B2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C1").SetValue("AERODROMO");
            hojaHorasOperacion.Range("C1:F1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C1:F1").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C2").SetValue("ORIGEN \n (c)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("D2").SetValue("CODIGO OACI ORIGEN \n (d)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("D2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("E2").SetValue("DESTINO \n (e)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("E2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("F2").SetValue("CODIGO OACI DESTINO \n (f)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("F2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("G1").SetValue("PASAJEROS \n (g)");
            hojaHorasOperacion.Range("G1:G2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("G1:G2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("H1").SetValue("INFANTES \n (h)");
            hojaHorasOperacion.Range("H1:H2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("H1:H2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("I1").SetValue("CARGA \n (kg) \n (i)");
            hojaHorasOperacion.Range("I1:I2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("I1:I2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("J1").SetValue("CORREO \n (kg) \n (j)");
            hojaHorasOperacion.Range("J1:J2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("J1:J2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("K1").SetValue("VUELOS REALIZADOS \n (k)");
            hojaHorasOperacion.Range("K1:K2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("K1:K2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("L1").SetValue("DISTANCIA \n (kg) \n (l)");
            hojaHorasOperacion.Range("L1:L2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("L1:L2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("M1").SetValue("CAPACIDAD \n DE \n ASIENTOS \n QUE TIENE \n (m)");
            hojaHorasOperacion.Range("M1:M2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("M1:M2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("N1").SetValue("FACTOR DE \n OCUPACION \n DE \n PASAJEROS \n (n) \n (g/m)");
            hojaHorasOperacion.Range("N1:N2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("N1:N2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("O1").SetValue("MATRICULA DEL AVION \n (o)");
            hojaHorasOperacion.Range("O1:O2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("O1:O2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("P1").SetValue("FABRICANTE \n (p)");
            hojaHorasOperacion.Range("P1:P2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("P1:P2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Q1").SetValue("MODELO \n (q)");
            hojaHorasOperacion.Range("Q1:Q2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Q1:Q2").Style.Font.FontSize = 8;


            hojaHorasOperacion.Cell("R1").SetValue("DESIGNADOR \n OACI \n (r)");
            hojaHorasOperacion.Range("R1:R2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("R1:R2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("S1").SetValue("PESO \n MAXIMO \n (s)");
            hojaHorasOperacion.Range("S1:S2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("S1:S2").Style.Font.FontSize = 8;


            // Fila 3
            hojaHorasOperacion.Cell("A3").SetValue("ID_EMPRESA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("B3").SetValue("FEC_OPERACION")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("C3").SetValue("DESC_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("D3").SetValue("OACI_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("E3").SetValue("DESC_DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("F3").SetValue("OACI_DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("G3").SetValue("TOT_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("H3").SetValue("TOT_INFAN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("I3").SetValue("TOT_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("J3").SetValue("TOT_CORREO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("K3").SetValue("VUEL_REALI")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("L3").SetValue("DISTANCIA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("M3").SetValue("CAP_ASIEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("N3").SetValue("FAC_OCU_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
           
            hojaHorasOperacion.Cell("O3").SetValue("MATRICULA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("P3").SetValue("FAB_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Q3").SetValue("MOD_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("R3").SetValue("DESIGNADOR_OACI")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("S3").SetValue("PESO_MAX")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);

            hojaHorasOperacion.Range("A3:S3").SetAutoFilter();

            hojaHorasOperacion.Column(2).AdjustToContents();
            hojaHorasOperacion.Column(2).Width = 13;
            hojaHorasOperacion.Column(3).AdjustToContents();
            hojaHorasOperacion.Column(3).Width = 13;
            hojaHorasOperacion.Column(4).AdjustToContents();
            hojaHorasOperacion.Column(4).Width = 13;
            hojaHorasOperacion.Column(5).AdjustToContents();
            hojaHorasOperacion.Column(5).Width = 13;
            hojaHorasOperacion.Column(6).AdjustToContents();
            hojaHorasOperacion.Column(6).Width = 13;
            hojaHorasOperacion.Column(7).AdjustToContents();
            hojaHorasOperacion.Column(7).Width = 13;
            hojaHorasOperacion.Column(8).AdjustToContents();
            hojaHorasOperacion.Column(8).Width = 13;
            hojaHorasOperacion.Column(9).AdjustToContents();
            hojaHorasOperacion.Column(9).Width = 13;
            hojaHorasOperacion.Column(10).AdjustToContents();
            hojaHorasOperacion.Column(10).Width = 13;
            hojaHorasOperacion.Column(11).AdjustToContents();
            hojaHorasOperacion.Column(11).Width = 13;
            hojaHorasOperacion.Column(12).AdjustToContents();
            hojaHorasOperacion.Column(12).Width = 13;
            hojaHorasOperacion.Column(13).AdjustToContents();
            hojaHorasOperacion.Column(13).Width = 13;
            hojaHorasOperacion.Column(14).AdjustToContents();
            hojaHorasOperacion.Column(14).Width = 13;
            hojaHorasOperacion.Column(15).AdjustToContents();
            hojaHorasOperacion.Column(15).Width = 13;
            hojaHorasOperacion.Column(16).AdjustToContents();
            hojaHorasOperacion.Column(16).Width = 18;
            hojaHorasOperacion.Column(17).AdjustToContents();
            hojaHorasOperacion.Column(17).Width = 18;
            hojaHorasOperacion.Column(18).AdjustToContents();
            hojaHorasOperacion.Column(18).Width = 15;
            hojaHorasOperacion.Column(19).AdjustToContents();
            hojaHorasOperacion.Column(19).Width = 15;

            hojaHorasOperacion.Cell("B1").Comment.AddText("FECHA DE LA OPERACIÓN, SEGÚN EL MES Y AÑO DEL REPORTE");
            hojaHorasOperacion.Cell("A1").Comment.AddText("CÓDIGO DE EMPRESA");
            hojaHorasOperacion.Cell("B2").Comment.AddText("CÓDIGO OACI DEL AEROPUERTO ORIGEN");
            hojaHorasOperacion.Cell("C2").Comment.AddText("CÓDIGO OACI DEL AEROPUERTO DESTINO");

            hojaHorasOperacion.Rows().AdjustToContents();
            hojaHorasOperacion.Rows("1").Height = 45;
            hojaHorasOperacion.Rows("2").Height = 55;
        }
        //FORMATO PARA DEPORTIVO
        private void FormatoDeportivo(XLWorkbook libroTrabajo)
        {
            var hojaHorasOperacion = libroTrabajo.Worksheets.Add("OPERACION");

            hojaHorasOperacion.Cell("A1").SetValue("EMPRESA \n (a)");
            hojaHorasOperacion.Range("A1:A2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("A1:A2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("B1").SetValue("FECHA \n (b)");
            hojaHorasOperacion.Range("B1:B2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("B1:B2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C1").SetValue("AERODROMO");
            hojaHorasOperacion.Range("C1:D1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C1:D1").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C2").SetValue("CODIGO OACI ORIGEN \n (c)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("D2").SetValue("CODIGO OACI DESTINO \n (d)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("D2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("E1").SetValue("PASAJEROS \n (e)");
            hojaHorasOperacion.Range("E1:E2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("E1:E2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("F1").SetValue("CARGA \n (kg) \n (f)");
            hojaHorasOperacion.Range("F1:F2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("F1:F2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("G1").SetValue("CORREO \n (kg) \n (g)");
            hojaHorasOperacion.Range("G1:G2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("G1:G2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("H1").SetValue("VUELOS REALIZADOS \n (h)");
            hojaHorasOperacion.Range("H1:H2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("H1:H2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("I1").SetValue("DISTANCIA \n (kg) \n (i)");
            hojaHorasOperacion.Range("I1:I2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("I1:I2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("J1").SetValue("CAPACIDAD \n DE \n ASIENTOS \n QUE TIENE \n (j)");
            hojaHorasOperacion.Range("J1:J2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("J1:J2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("K1").SetValue("FACTOR DE \n OCUPACION \n DE \n PASAJEROS \n (k) \n (e/j)");
            hojaHorasOperacion.Range("K1:K2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("K1:K2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("L1").SetValue("NUMERO \n DE VUELO \n (l)");
            hojaHorasOperacion.Range("L1:L2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("L1:L2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("M1").SetValue("MATRICULA DEL AVION \n (m)");
            hojaHorasOperacion.Range("M1:M2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("M1:M2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("N1").SetValue("FABRICANTE \n (n)");
            hojaHorasOperacion.Range("N1:N2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("N1:N2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("O1").SetValue("MODELO \n (o)");
            hojaHorasOperacion.Range("O1:O2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("O1:O2").Style.Font.FontSize = 8;


            hojaHorasOperacion.Cell("P1").SetValue("DESIGNADOR \n OACI \n (p)");
            hojaHorasOperacion.Range("P1:P2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("P1:P2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Q1").SetValue("PESO \n MAXIMO \n (q)");
            hojaHorasOperacion.Range("Q1:Q2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Q1:Q2").Style.Font.FontSize = 8;


            // Fila 3
            hojaHorasOperacion.Cell("A3").SetValue("ID_EMPRESA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("B3").SetValue("FEC_OPERACION")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("C3").SetValue("OACI_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("D3").SetValue("OACI_DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("E3").SetValue("TOT_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            
            hojaHorasOperacion.Cell("F3").SetValue("TOT_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("G3").SetValue("TOT_CORREO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("H3").SetValue("VUEL_REALI")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("I3").SetValue("DISTANCIA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("J3").SetValue("CAP_ASIEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("K3").SetValue("FAC_OCU_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("L3").SetValue("NUM_VUELO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("M3").SetValue("MATRICULA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("N3").SetValue("FAB_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("O3").SetValue("MOD_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("P3").SetValue("DESIGNADOR_OACI")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Q3").SetValue("PESO_MAX")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);

            hojaHorasOperacion.Range("A3:Q3").SetAutoFilter();

            hojaHorasOperacion.Column(2).AdjustToContents();
            hojaHorasOperacion.Column(2).Width = 13;

            hojaHorasOperacion.Column(5).AdjustToContents();
            hojaHorasOperacion.Column(5).Width = 13;
            hojaHorasOperacion.Column(6).AdjustToContents();
            hojaHorasOperacion.Column(6).Width = 13;
            hojaHorasOperacion.Column(7).AdjustToContents();
            hojaHorasOperacion.Column(7).Width = 13;
            hojaHorasOperacion.Column(8).AdjustToContents();
            hojaHorasOperacion.Column(8).Width = 13;
            hojaHorasOperacion.Column(9).AdjustToContents();
            hojaHorasOperacion.Column(9).Width = 13;
            hojaHorasOperacion.Column(10).AdjustToContents();
            hojaHorasOperacion.Column(10).Width = 13;
            hojaHorasOperacion.Column(11).AdjustToContents();
            hojaHorasOperacion.Column(11).Width = 13;
            hojaHorasOperacion.Column(12).AdjustToContents();
            hojaHorasOperacion.Column(12).Width = 13;
            hojaHorasOperacion.Column(13).AdjustToContents();
            hojaHorasOperacion.Column(13).Width = 13;
            hojaHorasOperacion.Column(14).AdjustToContents();
            hojaHorasOperacion.Column(14).Width = 13;
            hojaHorasOperacion.Column(15).AdjustToContents();
            hojaHorasOperacion.Column(15).Width = 13;
            hojaHorasOperacion.Column(16).AdjustToContents();
            hojaHorasOperacion.Column(16).Width = 18;
            hojaHorasOperacion.Column(17).AdjustToContents();
            hojaHorasOperacion.Column(17).Width = 18;

            hojaHorasOperacion.Cell("B1").Comment.AddText("FECHA DE LA OPERACIÓN, SEGÚN EL MES Y AÑO DEL REPORTE");
            hojaHorasOperacion.Cell("A1").Comment.AddText("CÓDIGO DE EMPRESA");
            hojaHorasOperacion.Cell("B2").Comment.AddText("CÓDIGO OACI DEL AEROPUERTO ORIGEN");
            hojaHorasOperacion.Cell("C2").Comment.AddText("CÓDIGO OACI DEL AEROPUERTO DESTINO");

            hojaHorasOperacion.Rows().AdjustToContents();
            hojaHorasOperacion.Rows("1").Height = 45;
            hojaHorasOperacion.Rows("2").Height = 55;
        }
        //FORMATO PARA AVIACION
        private void FormatoAviacion(XLWorkbook libroTrabajo)
        {
            var hojaHorasOperacion = libroTrabajo.Worksheets.Add("OPERACION");

            hojaHorasOperacion.Cell("A1").SetValue("EMPRESA \n (a)");
            hojaHorasOperacion.Range("A1:A2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("A1:A2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("B1").SetValue("FECHA \n (b)");
            hojaHorasOperacion.Range("B1:B2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("B1:B2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C1").SetValue("AERODROMO");
            hojaHorasOperacion.Range("C1:D1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C1:D1").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C2").SetValue("CODIGO OACI ORIGEN \n (c)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("D2").SetValue("CODIGO OACI DESTINO \n (d)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("D2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("E1").SetValue("ALUMNOS \n (e)");
            hojaHorasOperacion.Range("E1:E2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("E1:E2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("F1").SetValue("VUELOS REALIZADOS \n (f)");
            hojaHorasOperacion.Range("F1:F2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("F1:F2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("G1").SetValue("DISTANCIA \n (kg) \n (g)");
            hojaHorasOperacion.Range("G1:G2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("G1:G2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("H1").SetValue("CAPACIDAD \n DE \n ASIENTOS \n QUE TIENE \n (h)");
            hojaHorasOperacion.Range("H1:H2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("H1:H2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("I1").SetValue("MATRICULA DEL AVION \n (i)");
            hojaHorasOperacion.Range("I1:I2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("I1:I2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("J1").SetValue("FABRICANTE \n (j)");
            hojaHorasOperacion.Range("J1:J2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("J1:J2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("K1").SetValue("MODELO \n (k)");
            hojaHorasOperacion.Range("K1:K2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("K1:K2").Style.Font.FontSize = 8;


            hojaHorasOperacion.Cell("L1").SetValue("DESIGNADOR \n OACI \n (l)");
            hojaHorasOperacion.Range("L1:L2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("L1:L2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("M1").SetValue("PESO \n MAXIMO \n (m)");
            hojaHorasOperacion.Range("M1:M2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("M1:M2").Style.Font.FontSize = 8;


            // Fila 3
            hojaHorasOperacion.Cell("A3").SetValue("ID_EMPRESA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("B3").SetValue("FEC_OPERACION")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("C3").SetValue("OACI_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("D3").SetValue("OACI_DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("E3").SetValue("TOT_ALUM")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
                      
            hojaHorasOperacion.Cell("F3").SetValue("VUEL_REALI")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("G3").SetValue("DISTANCIA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("H3").SetValue("CAP_ASIEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);

            hojaHorasOperacion.Cell("I3").SetValue("MATRICULA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("J3").SetValue("FAB_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("K3").SetValue("MOD_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("L3").SetValue("DESIGNADOR_OACI")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("M3").SetValue("PESO_MAX")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);

            hojaHorasOperacion.Range("A3:M3").SetAutoFilter();

            hojaHorasOperacion.Column(2).AdjustToContents();
            hojaHorasOperacion.Column(2).Width = 13;

            hojaHorasOperacion.Column(5).AdjustToContents();
            hojaHorasOperacion.Column(5).Width = 13;
            hojaHorasOperacion.Column(6).AdjustToContents();
            hojaHorasOperacion.Column(6).Width = 13;
            hojaHorasOperacion.Column(7).AdjustToContents();
            hojaHorasOperacion.Column(7).Width = 13;
            hojaHorasOperacion.Column(8).AdjustToContents();
            hojaHorasOperacion.Column(8).Width = 13;
            hojaHorasOperacion.Column(9).AdjustToContents();
            hojaHorasOperacion.Column(9).Width = 13;
            hojaHorasOperacion.Column(10).AdjustToContents();
            hojaHorasOperacion.Column(10).Width = 18;
            hojaHorasOperacion.Column(11).AdjustToContents();
            hojaHorasOperacion.Column(11).Width = 18;
            hojaHorasOperacion.Column(12).AdjustToContents();
            hojaHorasOperacion.Column(12).Width = 15;
            hojaHorasOperacion.Column(13).AdjustToContents();
            hojaHorasOperacion.Column(13).Width = 15;


            hojaHorasOperacion.Cell("B1").Comment.AddText("FECHA DE LA OPERACIÓN, SEGÚN EL MES Y AÑO DEL REPORTE");
            hojaHorasOperacion.Cell("A1").Comment.AddText("CÓDIGO DE EMPRESA");
            hojaHorasOperacion.Cell("B2").Comment.AddText("CÓDIGO OACI DEL AEROPUERTO ORIGEN");
            hojaHorasOperacion.Cell("C2").Comment.AddText("CÓDIGO OACI DEL AEROPUERTO DESTINO");

            hojaHorasOperacion.Rows().AdjustToContents();
            hojaHorasOperacion.Rows("1").Height = 45;
            hojaHorasOperacion.Rows("2").Height = 55;
        }
        //FORMATO PARA HELICOPTERO
        private void FormatoHelicoptero(XLWorkbook libroTrabajo)
        {
            var hojaHorasOperacion = libroTrabajo.Worksheets.Add("OPERACION");

            //Fila 1
            hojaHorasOperacion.Cell("A1").SetValue("EMPRESA \n (a)");
            hojaHorasOperacion.Range("A1:A2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("A1:A2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("B1").SetValue("FECHA \n (a)");
            hojaHorasOperacion.Range("B1:B2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("B1:B2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C1").SetValue("TIPO DE \n SERVICIO \n (b)");
            hojaHorasOperacion.Range("C1:C2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C1:C2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("D1").SetValue("FABRICANTE \n Y MODELO \n (c)");
            hojaHorasOperacion.Range("D1:D2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("D1:D2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("E1").SetValue("MATRICULA \n (d)");
            hojaHorasOperacion.Range("E1:E2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("E1:E2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("F1").SetValue("OPERACION");
            hojaHorasOperacion.Range("F1:I1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("F1:I1").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("F2").SetValue("ORIGEN \n (e)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("F2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("G2").SetValue("DEPARTAMENTO \n (Ubicación) \n (f)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("G2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("H2").SetValue("DESTINO \n (g)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("H2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("I2").SetValue("DEPARTAMENTO \n (Ubicación) \n (h)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("I2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("J1").SetValue("PASAJEROS  \n (i)");
            hojaHorasOperacion.Range("J1:J2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("J1:J2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("K1").SetValue("CARGA \n INTERNA (kg.) \n (j)");
            hojaHorasOperacion.Range("K1:K2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("K1:K2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("L1").SetValue("CARGA \n EXTERNA (kg.) \n (k)");
            hojaHorasOperacion.Range("L1:L2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("L1:L2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("M1").SetValue("CORREO \n (kg) \n (l)");
            hojaHorasOperacion.Range("M1:M2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("M1:M2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("N1").SetValue("MOVIMIENTO \n DEL \n HELICOPTERO \n (m)");
            hojaHorasOperacion.Range("N1:N2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("N1:N2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("O1").SetValue("DISTANCIA \n (kg.) \n (n)");
            hojaHorasOperacion.Range("O1:O2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("O1:O2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("P1").SetValue("CAPACIDAD \n DE ASIENTOS \n (o)");
            hojaHorasOperacion.Range("P1:P2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("P1:P2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Q1").SetValue("CAPACIDAD \n DE BODEGA \n (kg.) \n (p)");
            hojaHorasOperacion.Range("Q1:Q2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Q1:Q2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("R1").SetValue("DESIGNADOR \n OACI \n (p)");
            hojaHorasOperacion.Range("R1:R2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("R1:R2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("S1").SetValue("PESO \n MAXIMO \n (q)");
            hojaHorasOperacion.Range("S1:S2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("S1:S2").Style.Font.FontSize = 8;

            // Fila 3
            hojaHorasOperacion.Cell("A3").SetValue("ID_EMPRESA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("B3").SetValue("FEC_OPERACION")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("C3").SetValue("TIPO_SERVICIO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("D3").SetValue("FAB_MOD_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("E3").SetValue("MATRICULA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("F3").SetValue("DESC_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("G3").SetValue("DEPART_UBI_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("H3").SetValue("DESC_DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("I3").SetValue("DEPART_UBI_DESTINO")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("J3").SetValue("TOT_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("K3").SetValue("CARG_INTERNA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("L3").SetValue("CARG_EXTERNA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("M3").SetValue("TOT_CORREO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("N3").SetValue("MOVIMIENTO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("O3").SetValue("DISTANCIA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("P3").SetValue("CAP_ASIEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Q3").SetValue("CAP_BODEGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("R3").SetValue("DESIGNADOR_OACI")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("S3").SetValue("PESO_MAX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);

            hojaHorasOperacion.Range("A3:S3").SetAutoFilter();

            hojaHorasOperacion.Column(1).AdjustToContents();
            hojaHorasOperacion.Column(1).Width = 15;
            hojaHorasOperacion.Column(2).AdjustToContents();
            hojaHorasOperacion.Column(2).Width = 13;
            hojaHorasOperacion.Column(3).AdjustToContents();
            hojaHorasOperacion.Column(3).Width = 20;
            hojaHorasOperacion.Column(4).AdjustToContents();
            hojaHorasOperacion.Column(4).Width = 18;

            hojaHorasOperacion.Column(5).AdjustToContents();
            hojaHorasOperacion.Column(5).Width = 13;
            hojaHorasOperacion.Column(6).AdjustToContents();
            hojaHorasOperacion.Column(6).Width = 13;
            hojaHorasOperacion.Column(7).AdjustToContents();
            hojaHorasOperacion.Column(7).Width = 20;
            hojaHorasOperacion.Column(8).AdjustToContents();
            hojaHorasOperacion.Column(8).Width = 13;
            hojaHorasOperacion.Column(9).AdjustToContents();
            hojaHorasOperacion.Column(8).Width = 18;
            hojaHorasOperacion.Column(10).AdjustToContents();
            hojaHorasOperacion.Column(10).Width = 18;
            hojaHorasOperacion.Column(11).AdjustToContents();
            hojaHorasOperacion.Column(11).Width = 18;
            hojaHorasOperacion.Column(12).AdjustToContents();
            hojaHorasOperacion.Column(12).Width = 18;
            hojaHorasOperacion.Column(13).AdjustToContents();
            hojaHorasOperacion.Column(13).Width = 13;
            hojaHorasOperacion.Column(14).AdjustToContents();
            hojaHorasOperacion.Column(14).Width = 13;
            hojaHorasOperacion.Column(15).AdjustToContents();
            hojaHorasOperacion.Column(15).Width = 13;
            hojaHorasOperacion.Column(16).AdjustToContents();
            hojaHorasOperacion.Column(16).Width = 13;
            hojaHorasOperacion.Column(17).AdjustToContents();
            hojaHorasOperacion.Column(17).Width = 13;
            hojaHorasOperacion.Column(18).AdjustToContents();
            hojaHorasOperacion.Column(18).Width = 15;
            hojaHorasOperacion.Column(19).AdjustToContents();
            hojaHorasOperacion.Column(19).Width = 15;


            hojaHorasOperacion.Cell("B1").Comment.AddText("FECHA DE LA OPERACIÓN, SEGÚN EL MES Y AÑO DEL REPORTE");
            hojaHorasOperacion.Cell("A1").Comment.AddText("CÓDIGO DE EMPRESA");

            hojaHorasOperacion.Rows().AdjustToContents();
            hojaHorasOperacion.Rows("1").Height = 30;
            hojaHorasOperacion.Rows("2").Height =40;

        }
        //FORMATO PARA NACIONAL NO REGULAR
        private void FormatoNacNoRegular(XLWorkbook libroTrabajo,T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA,int ID_FORMATO_OPERACION)
        {
            var hojaHorasOperacion = libroTrabajo.Worksheets.Add("OPERACION");

            var fechaHorasVuelo = Variables.FechaHoy;
            var titulo = DataUtil.NullStringUpper(o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL);

            /*
            // Fila 2
            hojaHorasOperacion.Cell("A2").SetValue("Cod.")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("B2").SetValue("Empresa");
            hojaHorasOperacion.Range("B2:E2").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetWrapText(true)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("F2").SetValue("Mes")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("G2").SetValue("Año")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            // Fila 03
            hojaHorasOperacion.Cell("A3").SetValue(o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA == 0 ? "" : o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA.ToString())
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("B3").SetValue(titulo);
            hojaHorasOperacion.Range("B3:E3").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("F3").SetValue(fechaHorasVuelo.Month)
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("G3").SetValue(fechaHorasVuelo.Year)
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            */

            // Fila 1
            hojaHorasOperacion.Cell("A1").SetValue("EMPRESA \n (a)");
            hojaHorasOperacion.Range("A1:A2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("A1:A2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("B1").SetValue("FECHA \n (b)");
            hojaHorasOperacion.Range("B1:B2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("B1:B2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C1").SetValue("OPERACIÓN");
            hojaHorasOperacion.Range("C1:H1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C1:H1").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C2").SetValue("ORIGEN \n (c)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("D2").SetValue("OACI \n ORIGEN \n (d)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("D2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("E2").SetValue("DEPARTAMENTO \n (e)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("E2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("F2").SetValue("DESTINO \n (f)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("F2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("G2").SetValue("OACI \n DESTINO \n (g)")
            .Style
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
            .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
            .Fill.SetBackgroundColor(XLColor.Yellow)
            .Alignment.SetWrapText(true)
            .Font.SetBold(true)
            .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("G2").Style.Font.FontSize = 8;


            hojaHorasOperacion.Cell("H2").SetValue("DEPARTAMENTO \n (h)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("H2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("I1").SetValue("PASAJEROS PAGOS DIRECTOS \n (i)");
            hojaHorasOperacion.Range("I1:I2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("I1:I2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("J1").SetValue("PASAJEROS EN CONEXION \n (j)");
            hojaHorasOperacion.Range("J1:J2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("J1:J2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("K1").SetValue("PASAJEROS NO PAGOS \n (k)");
            hojaHorasOperacion.Range("K1:K2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("K1:K2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("L1").SetValue("TOTAL PASAJEROS \n (l) \n (i+j+k)");
            hojaHorasOperacion.Range("L1:L2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("L1:L2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("M1").SetValue("TOTAL INFANTES \n (m)");
            hojaHorasOperacion.Range("M1:M2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightSalmonPink)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("M1:M2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("N1").SetValue("CARGA (KG) DIRECTO \n (n)");
            hojaHorasOperacion.Range("N1:N2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("N1:N2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("O1").SetValue("CARGA (KG) EN CONEXION Y/O TRANSBORDO \n (o)");
            hojaHorasOperacion.Range("O1:O2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("O1:O2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("P1").SetValue("TOTAL CARGA (KG) \n (p) \n (n+o)");
            hojaHorasOperacion.Range("P1:P2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("P1:P2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Q1").SetValue("CORREO (KG) DIRECTO \n (q)");
            hojaHorasOperacion.Range("Q1:Q2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetWrapText(true)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Q1:Q2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("R1").SetValue("CORREO (KG) EN CONEXION \n (r)");
            hojaHorasOperacion.Range("R1:R2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("R1:R2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("S1").SetValue("TOTAL CORREO (KG.) \n (s) \n (q+r)");
            hojaHorasOperacion.Range("S1:S2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("S1:S2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("T1").SetValue("VUELOS REALIZADOS \n (t)");
            hojaHorasOperacion.Range("T1:T2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("T1:T2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("U1").SetValue("DISTANCIA (Km) \n (u)");
            hojaHorasOperacion.Range("U1:U2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("U1:U2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("V1").SetValue("CAPACIDAD DE ASIENTOS QUE TIENE LA AERONAVE \n (v)");
            hojaHorasOperacion.Range("V1:V2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("V1:V2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("W1").SetValue("FACTOR DE OCUPACION DE PASAJEROS \n (w) \n (l/v)");
            hojaHorasOperacion.Range("W1:W2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("W1:W2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("X1").SetValue("CAPACIDAD DE CARGA (KG.) DISPONIBLE DE LA AERONAVE \n (x)");
            hojaHorasOperacion.Range("X1:X2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("X1:X2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Y1").SetValue("FACTOR DE OCUPACION DE LA CARGA (KG.) \n (y) \n ((p+s)/x)");
            hojaHorasOperacion.Range("Y1:Y2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Y1:Y2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Z1").SetValue("NUMERO DE VUELO \n (z)");
            hojaHorasOperacion.Range("Z1:Z2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Z1:Z2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AA1").SetValue("MATRICULA DEL AVION \n (aa)");
            hojaHorasOperacion.Range("AA1:AA2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AA1:AA2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AB1").SetValue("FABRICANTE \n (ab)");
            hojaHorasOperacion.Range("AB1:AB2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AB1:AB2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AC1").SetValue("MODELO \n (ac)");
            hojaHorasOperacion.Range("AC1:AC2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AC1:AC2").Style.Font.FontSize = 8;

            if (ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_NO_REGULAR || ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_NO_REGULAR_CARGA)
            {
                hojaHorasOperacion.Cell("AD1").SetValue("DESIGNADOR \n OACI \n (ad)");
                hojaHorasOperacion.Range("AD1:AD2").Column(1).Merge()
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.Silver)
                    .Alignment.SetWrapText(true)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                hojaHorasOperacion.Range("AD1:AD2").Style.Font.FontSize = 8;

                hojaHorasOperacion.Cell("AE1").SetValue("PESO \n MAXIMO \n (ae)");
                hojaHorasOperacion.Range("AE1:AE2").Column(1).Merge()
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.Silver)
                    .Alignment.SetWrapText(true)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                hojaHorasOperacion.Range("AE1:AE2").Style.Font.FontSize = 8;
            }

            // Fila 8
            hojaHorasOperacion.Cell("A3").SetValue("ID_EMPRESA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("B3").SetValue("FEC_OPERACION")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("C3").SetValue("DESC_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("D3").SetValue("OACI_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("E3").SetValue("DEPART_UBI_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("F3").SetValue("DESC_DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("G3").SetValue("OACI_DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("H3").SetValue("DEPART_UBI_DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("I3").SetValue("PASJ_PAG_DIR")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("J3").SetValue("PASJ_CONEX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("K3").SetValue("PASJ_NO_PAG")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("L3").SetValue("TOT_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("M3").SetValue("TOT_INFAN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("N3").SetValue("CARGA_DIR")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("O3").SetValue("CARGA_CONEX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("P3").SetValue("TOT_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Q3").SetValue("CORREO_DIR")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("R3").SetValue("CORREO_CONEX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("S3").SetValue("TOT_CORREO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("T3").SetValue("VUEL_REALI")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("U3").SetValue("DISTANCIA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("V3").SetValue("CAP_ASIEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("W3").SetValue("FAC_OCU_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("X3").SetValue("CAP_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Y3").SetValue("FAC_OCU_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Z3").SetValue("NUM_VUELO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AA3").SetValue("MATRICULA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AB3").SetValue("FAB_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AC3").SetValue("MOD_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);


            if (ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_NO_REGULAR || ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_NO_REGULAR_CARGA)
            {
                hojaHorasOperacion.Cell("AD3").SetValue("DESIGNADOR_OACI")
                 .Style
                 .Fill.SetBackgroundColor(XLColor.Silver);
                hojaHorasOperacion.Cell("AE3").SetValue("PESO_MAX")
                    .Style
                    .Fill.SetBackgroundColor(XLColor.Silver);

                hojaHorasOperacion.Range("A3:AE3").SetAutoFilter();
            }
            else
            {
                hojaHorasOperacion.Range("A3:AC3").SetAutoFilter();
            }

            hojaHorasOperacion.Column(1).AdjustToContents();
            hojaHorasOperacion.Column(1).Width = 13;
            hojaHorasOperacion.Column(2).AdjustToContents();
            hojaHorasOperacion.Column(2).Width = 13;
            hojaHorasOperacion.Column(3).AdjustToContents();
            hojaHorasOperacion.Column(3).Width = 13;
            hojaHorasOperacion.Column(4).AdjustToContents();
            hojaHorasOperacion.Column(4).Width = 13;
            hojaHorasOperacion.Column(5).AdjustToContents();
            hojaHorasOperacion.Column(5).Width = 15;
            hojaHorasOperacion.Column(6).AdjustToContents();
            hojaHorasOperacion.Column(6).Width = 13;
            hojaHorasOperacion.Column(7).AdjustToContents();
            hojaHorasOperacion.Column(7).Width = 13;
            hojaHorasOperacion.Column(8).AdjustToContents();
            hojaHorasOperacion.Column(8).Width = 15;
            hojaHorasOperacion.Column(9).AdjustToContents();
            hojaHorasOperacion.Column(9).Width = 13;
            hojaHorasOperacion.Column(10).AdjustToContents();
            hojaHorasOperacion.Column(10).Width = 13;
            hojaHorasOperacion.Column(11).AdjustToContents();
            hojaHorasOperacion.Column(11).Width = 13;
            hojaHorasOperacion.Column(12).AdjustToContents();
            hojaHorasOperacion.Column(12).Width = 13;
            hojaHorasOperacion.Column(13).AdjustToContents();
            hojaHorasOperacion.Column(13).Width = 13;
            hojaHorasOperacion.Column(14).AdjustToContents();
            hojaHorasOperacion.Column(14).Width = 13;
            hojaHorasOperacion.Column(15).AdjustToContents();
            hojaHorasOperacion.Column(15).Width = 13;
            hojaHorasOperacion.Column(16).AdjustToContents();
            hojaHorasOperacion.Column(16).Width = 13;

            hojaHorasOperacion.Column(17).AdjustToContents();
            hojaHorasOperacion.Column(17).Width = 13;
            hojaHorasOperacion.Column(18).AdjustToContents();
            hojaHorasOperacion.Column(18).Width = 13;
            hojaHorasOperacion.Column(19).AdjustToContents();
            hojaHorasOperacion.Column(19).Width = 13;
            hojaHorasOperacion.Column(20).AdjustToContents();
            hojaHorasOperacion.Column(20).Width = 13;
            hojaHorasOperacion.Column(21).AdjustToContents();
            hojaHorasOperacion.Column(21).Width = 13;
            hojaHorasOperacion.Column(22).AdjustToContents();
            hojaHorasOperacion.Column(22).Width = 13;
            hojaHorasOperacion.Column(23).AdjustToContents();
            hojaHorasOperacion.Column(23).Width = 13;
            hojaHorasOperacion.Column(24).AdjustToContents();
            hojaHorasOperacion.Column(24).Width = 13;

            hojaHorasOperacion.Column(25).AdjustToContents();
            hojaHorasOperacion.Column(25).Width = 13;
            hojaHorasOperacion.Column(26).AdjustToContents();
            hojaHorasOperacion.Column(26).Width = 13;
            hojaHorasOperacion.Column(27).AdjustToContents();
            hojaHorasOperacion.Column(27).Width = 13;

            hojaHorasOperacion.Column(28).AdjustToContents();
            hojaHorasOperacion.Column(28).Width = 18;
            hojaHorasOperacion.Column(29).AdjustToContents();
            hojaHorasOperacion.Column(29).Width = 18;

            if (ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_NO_REGULAR || ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_NO_REGULAR_CARGA)
            {
                hojaHorasOperacion.Column(30).AdjustToContents();
                hojaHorasOperacion.Column(30).Width = 18;
                hojaHorasOperacion.Column(31).AdjustToContents();
                hojaHorasOperacion.Column(31).Width = 18;
            }

            hojaHorasOperacion.Cell("B1").Comment.AddText("FECHA DE LA OPERACIÓN, SEGÚN EL MES Y AÑO DEL REPORTE");
            hojaHorasOperacion.Cell("A1").Comment.AddText("CÓDIGO DE EMPRESA");
            hojaHorasOperacion.Cell("D2").Comment.AddText("CÓDIGO OACI DEL AEROPUERTO ORIGEN");
            hojaHorasOperacion.Cell("G2").Comment.AddText("CÓDIGO OACI DEL AEROPUERTO DESTINO");

            hojaHorasOperacion.Rows().AdjustToContents();
            hojaHorasOperacion.Rows("1").Height = 45;
            hojaHorasOperacion.Rows("2").Height = 55;

        }
        //FORMATO PARA NACIONAL REGULAR
        private void FormatoNacRegular(XLWorkbook libroTrabajo, T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA)
        {
            var hojaHorasOperacion = libroTrabajo.Worksheets.Add("OPERACION");

            var fechaHorasVuelo = Variables.FechaHoy;
            var titulo = DataUtil.NullStringUpper(o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL);

            // Fila 2
            /*
            hojaHorasOperacion.Cell("A2").SetValue("Cod.")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("B2").SetValue("Empresa");
            hojaHorasOperacion.Range("B2:E2").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetWrapText(true)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("F2").SetValue("Mes")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("G2").SetValue("Año")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            */
            // Fila 03
            /*
            hojaHorasOperacion.Cell("A3").SetValue(o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA == 0 ? "" : o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA.ToString())
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("B3").SetValue(titulo);
            hojaHorasOperacion.Range("B3:E3").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("F3").SetValue(fechaHorasVuelo.Month)
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            hojaHorasOperacion.Cell("G3").SetValue(fechaHorasVuelo.Year)
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
            */

            // Fila 6

            hojaHorasOperacion.Cell("A1").SetValue("EMPRESA \n (a)");
            hojaHorasOperacion.Range("A1:A2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("A1:A2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("B1").SetValue("FECHA \n (b)");
            hojaHorasOperacion.Range("B1:B2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("B1:B2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C1").SetValue("AERODROMO");
            hojaHorasOperacion.Range("C1:H1").Row(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C1:H1").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("C2").SetValue("ORIGEN \n (c)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("C2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("D2").SetValue("CODIGO OACI ORIGEN \n (d)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("D2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("E2").SetValue("DEPARTAMENTO \n (e)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("E2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("F2").SetValue("DESTINO \n (f)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("F2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("G2").SetValue("CODIGO OACI DESTINO \n (g)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Yellow)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("G2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("H2").SetValue("DEPARTAMENTO \n (h)")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("H2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("I1").SetValue("PASAJEROS PAGOS DIRECTOS \n (i)");
            hojaHorasOperacion.Range("I1:I2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("I1:I2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("J1").SetValue("PASAJEROS EN CONEXION \n (j)");
            hojaHorasOperacion.Range("J1:J2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("J1:J2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("K1").SetValue("PASAJEROS NO PAGOS \n (k)");
            hojaHorasOperacion.Range("K1:K2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("K1:K2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("L1").SetValue("TOTAL PASAJEROS \n (l) \n (i+j+k)");
            hojaHorasOperacion.Range("L1:L2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("L1:L2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("M1").SetValue("TOTAL INFANTES \n (m)");
            hojaHorasOperacion.Range("M1:M2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightSalmonPink)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("M1:M2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("N1").SetValue("CARGA (KG) DIRECTO \n (n)");
            hojaHorasOperacion.Range("N1:N2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("N1:N2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("O1").SetValue("CARGA (KG) EN CONEXION Y/O TRANSBORDO \n (o)");
            hojaHorasOperacion.Range("O1:O2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("O1:O2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("P1").SetValue("TOTAL CARGA (KG) \n (p) \n (n+o)");
            hojaHorasOperacion.Range("P1:P2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("P1:P2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Q1").SetValue("CORREO (KG) DIRECTO \n (q)");
            hojaHorasOperacion.Range("Q1:Q2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetWrapText(true)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Q1:Q2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("R1").SetValue("CORREO (KG) EN CONEXION \n (r)");
            hojaHorasOperacion.Range("R1:R2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("R1:R2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("S1").SetValue("TOTAL CORREO (KG.) \n (s) \n (q+r)");
            hojaHorasOperacion.Range("S1:S2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("S1:S2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("T1").SetValue("VUELOS REALIZADOS \n (t)");
            hojaHorasOperacion.Range("T1:T2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("T1:T2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("U1").SetValue("DISTANCIA (Km) \n (u)");
            hojaHorasOperacion.Range("U1:U2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("U1:U2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("V1").SetValue("CAPACIDAD DE ASIENTOS QUE TIENE LA AERONAVE \n (v)");
            hojaHorasOperacion.Range("V1:V2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("V1:V2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("W1").SetValue("FACTOR DE OCUPACION DE PASAJEROS \n (w) \n (l/v)");
            hojaHorasOperacion.Range("W1:W2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("W1:W2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("X1").SetValue("CAPACIDAD DE CARGA (KG.) DISPONIBLE DE LA AERONAVE \n (x)");
            hojaHorasOperacion.Range("X1:X2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("X1:X2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Y1").SetValue("FACTOR DE OCUPACION DE LA CARGA (KG.) \n (y) \n ((p+s)/x)");
            hojaHorasOperacion.Range("Y1:Y2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.LightBlue)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Y1:Y2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("Z1").SetValue("NUMERO DE VUELO \n (z)");
            hojaHorasOperacion.Range("Z1:Z2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("Z1:Z2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AA1").SetValue("MATRICULA DEL AVION \n (aa)");
            hojaHorasOperacion.Range("AA1:AA2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AA1:AA2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AB1").SetValue("FABRICANTE \n (ab)");
            hojaHorasOperacion.Range("AB1:AB2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AB1:AB2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AC1").SetValue("MODELO \n (ac)");
            hojaHorasOperacion.Range("AC1:AC2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AC1:AC2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AD1").SetValue("DESIGNADOR \n OACI \n (ad)");
            hojaHorasOperacion.Range("AD1:AD2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AD1:AD2").Style.Font.FontSize = 8;

            hojaHorasOperacion.Cell("AE1").SetValue("PESO \n MAXIMO \n (ae)");
            hojaHorasOperacion.Range("AE1:AE2").Column(1).Merge()
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Alignment.SetWrapText(true)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaHorasOperacion.Range("AE1:AE2").Style.Font.FontSize = 8;



            // Fila 8
            hojaHorasOperacion.Cell("A3").SetValue("ID_EMPRESA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("B3").SetValue("FEC_OPERACION")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("C3").SetValue("DESC_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("D3").SetValue("OACI_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("E3").SetValue("DEPART_UBI_ORIGEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("F3").SetValue("DESC_DESTINO")
                 .Style
                 .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("G3").SetValue("OACI_DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("H3").SetValue("DEPART_UBI_DESTINO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("I3").SetValue("PASJ_PAG_DIR")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("J3").SetValue("PASJ_CONEX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("K3").SetValue("PASJ_NO_PAG")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("L3").SetValue("TOT_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("M3").SetValue("TOT_INFAN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("N3").SetValue("CARGA_DIR")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("O3").SetValue("CARGA_CONEX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("P3").SetValue("TOT_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Q3").SetValue("CORREO_DIR")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("R3").SetValue("CORREO_CONEX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("S3").SetValue("TOT_CORREO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("T3").SetValue("VUEL_REALI")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("U3").SetValue("DISTANCIA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("V3").SetValue("CAP_ASIEN")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("W3").SetValue("FAC_OCU_PASJ")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("X3").SetValue("CAP_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Y3").SetValue("FAC_OCU_CARGA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("Z3").SetValue("NUM_VUELO")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AA3").SetValue("MATRICULA")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AB3").SetValue("FAB_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AC3").SetValue("MOD_AERONAVE")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);

            hojaHorasOperacion.Cell("AD3").SetValue("DESIGNADOR_OACI")
               .Style
               .Fill.SetBackgroundColor(XLColor.Silver);
            hojaHorasOperacion.Cell("AE3").SetValue("PESO_MAX")
                .Style
                .Fill.SetBackgroundColor(XLColor.Silver);

            hojaHorasOperacion.Range("A3:AE3").SetAutoFilter();

            hojaHorasOperacion.Column(1).AdjustToContents();
            hojaHorasOperacion.Column(1).Width = 13;
            hojaHorasOperacion.Column(2).AdjustToContents();
            hojaHorasOperacion.Column(2).Width = 13;
            hojaHorasOperacion.Column(3).AdjustToContents();
            hojaHorasOperacion.Column(3).Width = 13;
            hojaHorasOperacion.Column(4).AdjustToContents();
            hojaHorasOperacion.Column(4).Width = 13;
            hojaHorasOperacion.Column(5).AdjustToContents();
            hojaHorasOperacion.Column(5).Width = 13;
            hojaHorasOperacion.Column(6).AdjustToContents();
            hojaHorasOperacion.Column(6).Width = 13;
            hojaHorasOperacion.Column(7).AdjustToContents();
            hojaHorasOperacion.Column(7).Width = 13;
            hojaHorasOperacion.Column(8).AdjustToContents();
            hojaHorasOperacion.Column(8).Width = 13;
            hojaHorasOperacion.Column(9).AdjustToContents();
            hojaHorasOperacion.Column(9).Width = 13;
            hojaHorasOperacion.Column(10).AdjustToContents();
            hojaHorasOperacion.Column(10).Width = 13;
            hojaHorasOperacion.Column(11).AdjustToContents();
            hojaHorasOperacion.Column(11).Width = 13;
            hojaHorasOperacion.Column(12).AdjustToContents();
            hojaHorasOperacion.Column(12).Width = 13;
            hojaHorasOperacion.Column(13).AdjustToContents();
            hojaHorasOperacion.Column(13).Width = 13;
            hojaHorasOperacion.Column(14).AdjustToContents();
            hojaHorasOperacion.Column(14).Width = 13;
            hojaHorasOperacion.Column(15).AdjustToContents();
            hojaHorasOperacion.Column(15).Width = 13;
            hojaHorasOperacion.Column(16).AdjustToContents();
            hojaHorasOperacion.Column(16).Width = 13;

            hojaHorasOperacion.Column(17).AdjustToContents();
            hojaHorasOperacion.Column(17).Width = 13;
            hojaHorasOperacion.Column(18).AdjustToContents();
            hojaHorasOperacion.Column(18).Width = 13;
            hojaHorasOperacion.Column(19).AdjustToContents();
            hojaHorasOperacion.Column(19).Width = 13;
            hojaHorasOperacion.Column(20).AdjustToContents();
            hojaHorasOperacion.Column(20).Width = 13;
            hojaHorasOperacion.Column(21).AdjustToContents();
            hojaHorasOperacion.Column(21).Width = 13;
            hojaHorasOperacion.Column(22).AdjustToContents();
            hojaHorasOperacion.Column(22).Width = 13;

            hojaHorasOperacion.Column(23).AdjustToContents();
            hojaHorasOperacion.Column(23).Width = 13;
            hojaHorasOperacion.Column(24).AdjustToContents();
            hojaHorasOperacion.Column(24).Width = 13;
            hojaHorasOperacion.Column(25).AdjustToContents();
            hojaHorasOperacion.Column(25).Width = 13;
            hojaHorasOperacion.Column(26).AdjustToContents();
            hojaHorasOperacion.Column(26).Width = 13;
            hojaHorasOperacion.Column(27).AdjustToContents();
            hojaHorasOperacion.Column(27).Width = 13;

            hojaHorasOperacion.Column(28).AdjustToContents();
            hojaHorasOperacion.Column(28).Width = 18;
            hojaHorasOperacion.Column(29).AdjustToContents();
            hojaHorasOperacion.Column(29).Width = 18;

            hojaHorasOperacion.Column(30).AdjustToContents();
            hojaHorasOperacion.Column(30).Width = 15;
            hojaHorasOperacion.Column(31).AdjustToContents();
            hojaHorasOperacion.Column(31).Width = 15;


            hojaHorasOperacion.Cell("B1").Comment.AddText("FECHA DE LA OPERACIÓN, SEGÚN EL MES Y AÑO DEL REPORTE");
            hojaHorasOperacion.Cell("A1").Comment.AddText("CÓDIGO DE EMPRESA");
            hojaHorasOperacion.Cell("D2").Comment.AddText("CÓDIGO OACI DEL AEROPUERTO ORIGEN");
            hojaHorasOperacion.Cell("G2").Comment.AddText("CÓDIGO OACI DEL AEROPUERTO DESTINO");

            hojaHorasOperacion.Rows().AdjustToContents();
            hojaHorasOperacion.Rows("1").Height = 45;
            hojaHorasOperacion.Rows("2").Height = 55;

        }

        [UserSystem]
        public ActionResult VerDatosAdicionales(string XPERSONAJURIDICA)
        {
            T_GENM_PERSONA_JURIDICA objPJ = new T_GENM_PERSONA_JURIDICA();
            objPJ.XPERSONAJURIDICA = XPERSONAJURIDICA;
            return PartialView("_ReporteEmpresa",objPJ);
        }

        [UserSystem]
        public ActionResult DownloadRptPJ(string XPERSONAJURIDICA)
        {
            try
            {
                BEReporte beReporte = new BEReporte();
                beReporte.NOMBRE_REPORTE = "Empresas/RptEmpresas.rdl";
                beReporte.RUTA_REPORTE = "";
                string _PERSONA_JURIDICA = CShrapEncryption.DecryptString(XPERSONAJURIDICA, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = _PERSONA_JURIDICA });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE, "PDF");

                return File(beReporte.REPORTE, "application/pdf");
            }
            catch (Exception)
            {
                return HttpNotFound();
            }

        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportEmpresasDRPA(string In_Ruc, string In_RazonSocial, string In_NombreComercial)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=ListadoEmpresasDRPA.xls");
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

            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
            o_GENM_PERSONA_JURIDICA.RUC = DataUtil.NullString(In_Ruc);
            o_GENM_PERSONA_JURIDICA.NOMBRE_COMERCIAL = DataUtil.NullString(In_NombreComercial);
            o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = DataUtil.NullString(In_RazonSocial);


            ViewBag.file = new T_GENM_PERSONA_JURIDICA_LN().prd_export_empresa_aeronautica_DRPA(o_GENM_PERSONA_JURIDICA).ToString();
            return View();
        }
    }
}
