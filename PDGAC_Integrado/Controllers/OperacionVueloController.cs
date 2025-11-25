using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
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
    public class OperacionVueloController : baseController
    {
        //
        // GET: /OperacionVuelo/

        [UserSystem]
        public ActionResult CargaOperacionVuelo()
        {
            if (!String.IsNullOrEmpty(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA))
            {
                T_GENM_OPERACION_VUELO_DRP o_GENM_OPERACION_VUELO_DRP = CargaCombos();

                return View(o_GENM_OPERACION_VUELO_DRP);
            }
            else
            {
                return HttpNotFound();
            }
        }

        private T_GENM_OPERACION_VUELO_DRP CargaCombos()
        {
            T_GENM_OPERACION_VUELO_DRP o_GENM_OPERACION_VUELO_DRP = new T_GENM_OPERACION_VUELO_DRP();
            o_GENM_OPERACION_VUELO_DRP.l_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano().Where(a => Int32.Parse(a.DESCRIPCION) <= DateTime.Now.Year).OrderByDescending(a => Int32.Parse(a.DESCRIPCION)).ToList();
            o_GENM_OPERACION_VUELO_DRP.l_MAE_MES = new T_MAE_MES_LN().prd_select_mes();
            o_GENM_OPERACION_VUELO_DRP.l_MAE_FORMATO_OPERACION = new T_MAE_FORMATO_OPERACION_LN().PRD_PAG_FORMATO_OPERA_DRP("", 1, 999).OrderBy(p=>p.ID_FORMATO_OPERACION).ToList();
            o_GENM_OPERACION_VUELO_DRP.RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
            o_GENM_OPERACION_VUELO_DRP.FLAG_USUARIO_INTERNO = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            o_GENM_OPERACION_VUELO_DRP.ID_MES = Variables.FechaHoy.AddMonths(-1).Month;

            return o_GENM_OPERACION_VUELO_DRP;
        }

        private void ValidarCargaHorasVuelo(HttpPostedFileBase XLSX_OPERACION, T_GENM_OPERACION_VUELO_DRP o_GENM_HORA)
        {
            ModelState.Clear();

            if (XLSX_OPERACION == null || XLSX_OPERACION.ContentLength <= 0)
            {
                ModelState.AddModelError("XLSX_OPERACION", "El campo Archivo es obligatorio.");
            }
            if (o_GENM_HORA.ID_ANO == 0)
            {
                ModelState.AddModelError("ID_ANO", "El campo Año es obligatorio.");
            }
            if (o_GENM_HORA.ID_MES == 0)
            {
                ModelState.AddModelError("ID_MES", "El campo Mes es obligatorio.");
            }
            if (o_GENM_HORA.ID_FORMATO_OPERACION == 0)
            {
                ModelState.AddModelError("ID_FORMATO_OPERACION", "El campo Formato de Operación es obligatorio.");
            }
            if (XLSX_OPERACION != null && !XLSX_OPERACION.ContentType.Equals("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"))
            {
                ModelState.AddModelError("XLSX_OPERACION", "El formato del documento es incorrecto.");
            }
        }

        private void ValidarCargaHorasVueloFast(HttpPostedFileBase XLSX_OPERACION)
        {
            ModelState.Clear();

            if (XLSX_OPERACION == null || XLSX_OPERACION.ContentLength <= 0)
            {
                ModelState.AddModelError("XLSX_OPERACION", "El campo Archivo es obligatorio.");
            }
            else
            {
                T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA()
                {
                    RUC="",
                    RAZON_SOCIAL = ""
                };
                List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pagina_empresa_aeronautica(o_GENM_PERSONA_JURIDICA, 1, 9999999);
                T_GENM_OPERACION_VUELO_DRP o_GENM_OPERACION_VUELO_DRP = new T_GENM_OPERACION_VUELO_DRP();
                o_GENM_OPERACION_VUELO_DRP.l_MAE_FORMATO_OPERACION = new T_MAE_FORMATO_OPERACION_LN().PRD_PAG_FORMATO_OPERA_DRP("", 1, 999).OrderBy(p => p.ID_FORMATO_OPERACION).ToList();

                //Verificamos :
                var array_nom_file = Path.GetFileNameWithoutExtension(XLSX_OPERACION.FileName).Split('_');
                //(1) Formato del nombre del archivo
                if (array_nom_file.Count() != 3) ModelState.AddModelError("XLSX_OPERACION", "El Nombre del documento es incorrecto.");
                //(2) ID de Empresa existente
                else if (!l_GENM_PERSONA_JURIDICA.Any(s => s.ID_PERSONA_JURIDICA == DataUtil.ObjectToInt32(array_nom_file[0]))) ModelState.AddModelError("XLSX_OPERACION", "No existe ninguna empresa con el ID indicado.");
                //(3) Formato de Fecha Correcto
                else if (DataUtil.NullString(array_nom_file[1]).Length != 6) ModelState.AddModelError("XLSX_OPERACION", "El Formato de Fecha es Incorrecto.");
                //(4) Evaluamos el Mes
                else if (DataUtil.ObjectToInt32(DataUtil.NullString(array_nom_file[1]).Substring(0, 2)) < 1 || DataUtil.ObjectToInt32(DataUtil.NullString(array_nom_file[1]).Substring(0, 2)) > 12) ModelState.AddModelError("XLSX_OPERACION", "El Mes de Operacion es Incorrecto.");
                //(5) Evaluamos el Año
                else if (DataUtil.ObjectToInt32(DataUtil.NullString(array_nom_file[1]).Substring(2, 4)) < 1950 || DataUtil.ObjectToInt32(DataUtil.NullString(array_nom_file[1]).Substring(0, 2)) > DateTime.Now.Year) ModelState.AddModelError("XLSX_OPERACION", "El Año de Operacion es Incorrecto.");
                //(4) ID del Formato Correcto
                else if (!o_GENM_OPERACION_VUELO_DRP.l_MAE_FORMATO_OPERACION.Any(s => s.ID_FORMATO_OPERACION == DataUtil.ObjectToInt32(array_nom_file[2]))) ModelState.AddModelError("XLSX_OPERACION", "No existe ningún formato de Carga con el ID indicado.");    

            }
            if (XLSX_OPERACION != null && !XLSX_OPERACION.ContentType.Equals("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"))
            {
                ModelState.AddModelError("XLSX_OPERACION", "El formato del documento es incorrecto.");
            }
        }

        private bool ValidaDatosCabecera(int _codigo_ws,int _mes_ws,int _anio_ws,int ID_PERSONA_JURIDICA,DateTime FEC_REGIS, out string MensajeCabecera)
        {
            bool flag = true;
            StringBuilder _cabecera = new StringBuilder();

            if (_codigo_ws != ID_PERSONA_JURIDICA) _cabecera.Append("El codigo de la Empresa no corresponde según lo indicado en el formato <br>");
            if (_mes_ws != FEC_REGIS.Month) _cabecera.Append("El mes no corresponde según lo indicado en el formato <br>");
            if (_anio_ws != FEC_REGIS.Year) _cabecera.Append("El año no corresponde según lo indicado en el formato <br>");

            MensajeCabecera = _cabecera.ToString();
            if (DataUtil.NullString(MensajeCabecera).Length > 0) flag = !flag;

            return flag;
        }


        private bool ValidaDimensionDatos(int ColumnCount, int TIPO_FORMATO, List<int> ListaCargaCabecera, out string MensajeDimension)
        {
            bool flag = true;
            StringBuilder _dimension = new StringBuilder();

            if (TIPO_FORMATO == (int)EnumCargaOperacion.NACIONAL_REGULAR && ColumnCount != (int)EnumColumCargaOperacion.NACIONAL_REGULAR) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.NACIONAL_NO_REGULAR && ColumnCount != (int)EnumColumCargaOperacion.NACIONAL_NO_REGULAR) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.NACIONAL_NO_REGULAR_CARGA && ColumnCount != (int)EnumColumCargaOperacion.NACIONAL_NO_REGULAR_CARGA) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.NACIONAL_AVIACION_GENERAL && ColumnCount != (int)EnumColumCargaOperacion.NACIONAL_AVIACION_GENERAL) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.NACIONAL_AVIACION_PRIVADA && ColumnCount != (int)EnumColumCargaOperacion.NACIONAL_AVIACION_PRIVADA) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.NACIONAL_TURISTICO && ColumnCount != (int)EnumColumCargaOperacion.NACIONAL_TURISTICO) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.NACIONAL_HELICOPTERO && ColumnCount != (int)EnumColumCargaOperacion.NACIONAL_HELICOPTERO) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.NACIONAL_DEPORTIVO && ColumnCount != (int)EnumColumCargaOperacion.NACIONAL_DEPORTIVO) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.ESCUELA_AVIACION && ColumnCount != (int)EnumColumCargaOperacion.ESCUELA_AVIACION) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.INTERNACIONAL_REGULAR && ColumnCount != (int)EnumColumCargaOperacion.INTERNACIONAL_REGULAR) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.INTERNACIONAL_REGULAR_CARGA && ColumnCount != (int)EnumColumCargaOperacion.INTERNACIONAL_REGULAR_CARGA) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.INTERNACIONAL_NO_REGULAR && ColumnCount != (int)EnumColumCargaOperacion.INTERNACIONAL_NO_REGULAR) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");
            if (TIPO_FORMATO == (int)EnumCargaOperacion.INTERNACIONAL_NO_REGULAR_CARGA && ColumnCount != (int)EnumColumCargaOperacion.INTERNACIONAL_NO_REGULAR_CARGA) _dimension.Append("El documento adjuntado no tiene el correcto número de columnas <br>");

            MensajeDimension = _dimension.ToString();
            if (DataUtil.NullString(MensajeDimension).Length > 0) flag = !flag;

            return flag;
        }
        

        /*
        [UserSystem]
        [HttpPost]
        public ActionResult CargaOperacionVuelo(HttpPostedFileBase XLSX_OPERACION, T_GENM_OPERACION_VUELO_DRP o_GENM_OPERACION_VUELO_DRP, string ID_ANO_input = "")
        {
            DateTime Fec_Proceso = Variables.FechaHoy;

            ValidarCargaHorasVuelo(XLSX_OPERACION, o_GENM_OPERACION_VUELO_DRP);

            int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

            Dictionary<string, object> Errores = new Dictionary<string, object>();
            Dictionary<string, object> Excluidos = new Dictionary<string, object>();
            Dictionary<string, object> Mensajes = new Dictionary<string, object>();
            Dictionary<string, object> Registros = new Dictionary<string, object>();

            Dictionary<string, object> result_File = new Dictionary<string, object>();

            string RutaDocumento = "";
            string NombreDocumento = "";
            string MensajeCabecera = "";
            string MensajeDimension = "";

            int _Datos_Cabecera = 9;

            if (ModelState.IsValid)
            {
                DateTime FEC_REGIS = new DateTime(Convert.ToInt32(ID_ANO_input), o_GENM_OPERACION_VUELO_DRP.ID_MES, 1);
                bool ok = GuardarDocumento(XLSX_OPERACION, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, out RutaDocumento, out NombreDocumento);

                IXLWorksheet ws1 = null;

                if (ok)
                {

                    var l_OPERACION_DRP = new List<T_GENM_OPERACION_VUELO_DRP>();
                    int Tot_Rows = 0;
                    List<int> ListCargaNac = new List<int>();
                    List<int> ListCargaInt = new List<int>();

                    try
                    {
                        var workbook_Operacion = new XLWorkbook(RutaDocumento);
                        ws1 = workbook_Operacion.Worksheet(1);


                        if (!ws1.Row(3).IsEmpty())
                        {
                            var _row_Cabecera = ws1.Row(3);
                            int _codigo_ws = DataUtil.ObjectToInt32(_row_Cabecera.Cell(1).Value);
                            int _mes_ws = DataUtil.ObjectToInt32(_row_Cabecera.Cell(6).Value);
                            int _anio_ws = DataUtil.ObjectToInt32(_row_Cabecera.Cell(7).Value);
                            if (!ValidaDatosCabecera(_codigo_ws, _mes_ws, _anio_ws, ID_PERSONA_JURIDICA, FEC_REGIS, out  MensajeCabecera)) throw new CabeceraExption(MensajeCabecera);
                            
                            
                            if (!ValidaDimensionDatos(ws1.Columns().Count(),o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, out MensajeDimension)) throw new ColumnasDimensionExption(MensajeDimension);
                        }
                        else
                            Errores.Add("Error", "El formato de Archivo no es el correcto");

                        if (ws1.Row(9).IsEmpty()) Errores.Add("Error", "Las Operaciones no estan llenadas correctamente en el archivo");





                        if (Errores.Count()==0)
                        {
                            //READ DATA

                            if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.HELICOPTERO)
                                Tot_Rows = ws1.RowsUsed().Skip(4).Count() + _Datos_Cabecera;
                            else
                                Tot_Rows = ws1.RowsUsed().Skip(5).Count() + _Datos_Cabecera;

                            //var prueba = ws1.RowsUsed().Count();

                            for (int NumFil = _Datos_Cabecera; NumFil < Tot_Rows; NumFil++)
                            {
                                if (!ws1.Row(NumFil).IsEmpty())
                                {
                                    try
                                    {
                                        var rowOperacion = ws1.Row(NumFil);
                                        T_GENM_OPERACION_VUELO_DRP obj_OPERACION_DRP = null;

                                        ListCargaNac.Add((int)EnumCargaOperacion.NACIONAL);
                                        ListCargaNac.Add((int)EnumCargaOperacion.NACIONAL_NO_REGULAR);
                                        ListCargaNac.Add((int)EnumCargaOperacion.NACIONAL_NO_REGULAR_CARGA);
                                        ListCargaNac.Add((int)EnumCargaOperacion.NACIONAL_AVIACION_GENERAL);
                                        ListCargaNac.Add((int)EnumCargaOperacion.NACIONAL_AVIACION_PRIVADA);

                                        ListCargaInt.Add((int)EnumCargaOperacion.INTERNACIONAL);
                                        ListCargaInt.Add((int)EnumCargaOperacion.INTERNACIONAL_REGULAR_CARGA);
                                        ListCargaInt.Add((int)EnumCargaOperacion.INTERNACIONAL_NO_REGULAR);
                                        ListCargaInt.Add((int)EnumCargaOperacion.INTERNACIONAL_NO_REGULAR_CARGA);

                                        Dictionary<string, object> result = null;

                                        if (ListCargaNac.Any(s=>s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION) || ListCargaInt.Any(s=>s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION))//    o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL || o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.INTERNACIONAL)
                                        {
                                            if (ListCargaNac.Any(s=>s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION))  //   o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL)
                                            {
                                                obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();
                                                obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(1).Value);
                                                obj_OPERACION_DRP.OACI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(2).Value);
                                                obj_OPERACION_DRP.OACI_DESTINO = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                                obj_OPERACION_DRP.PASJ_PAG_DIR = DataUtil.ObjectToInt32(rowOperacion.Cell(4).Value);
                                                obj_OPERACION_DRP.PASJ_CONEX = DataUtil.ObjectToInt32(rowOperacion.Cell(5).Value);
                                                obj_OPERACION_DRP.PASJ_NO_PAG = DataUtil.ObjectToInt32(rowOperacion.Cell(6).Value);
                                                obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(7).Value);
                                                obj_OPERACION_DRP.TOT_INFAN = DataUtil.ObjectToInt32(rowOperacion.Cell(8).Value);
                                                obj_OPERACION_DRP.CARGA_DIR = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(9).Value, 3);
                                                obj_OPERACION_DRP.CARGA_CONEX = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(10).Value, 3);
                                                obj_OPERACION_DRP.TOT_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(11).Value, 3);
                                                obj_OPERACION_DRP.CORREO_DIR = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(12).Value, 3);
                                                obj_OPERACION_DRP.CORREO_CONEX = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(13).Value, 3);
                                                obj_OPERACION_DRP.TOT_CORREO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(14).Value, 3);
                                                obj_OPERACION_DRP.VUEL_REALI = DataUtil.ObjectToInt32(rowOperacion.Cell(15).Value);
                                                obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(16).Value, 3);
                                                obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(17).Value);
                                                obj_OPERACION_DRP.FAC_OCU_PASJ = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(18).Value, 3);
                                                obj_OPERACION_DRP.CAP_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(19).Value, 3);
                                                obj_OPERACION_DRP.FAC_OCU_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(20).Value, 3);
                                                obj_OPERACION_DRP.NUM_VUELO = DataUtil.NullString(rowOperacion.Cell(21).Value);
                                                obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(22).Value);
                                                obj_OPERACION_DRP.FAB_AERONAVE = DataUtil.NullString(rowOperacion.Cell(23).Value);
                                                obj_OPERACION_DRP.MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(24).Value);
                                            }
                                            else if (ListCargaInt.Any(s => s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION)) //(o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.INTERNACIONAL)
                                            {
                                                obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();
                                                obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(1).Value);

                                                obj_OPERACION_DRP.CONTENINTE = DataUtil.NullString(rowOperacion.Cell(2).Value);
                                                obj_OPERACION_DRP.PAIS = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                                obj_OPERACION_DRP.ORIGEN = DataUtil.NullString(rowOperacion.Cell(4).Value);
                                                obj_OPERACION_DRP.DESTINO = DataUtil.NullString(rowOperacion.Cell(5).Value);

                                                obj_OPERACION_DRP.PASJ_PAG_DIR = DataUtil.ObjectToInt32(rowOperacion.Cell(6).Value);
                                                obj_OPERACION_DRP.PASJ_CONEX = DataUtil.ObjectToInt32(rowOperacion.Cell(7).Value);
                                                obj_OPERACION_DRP.PASJ_NO_PAG = DataUtil.ObjectToInt32(rowOperacion.Cell(8).Value);
                                                obj_OPERACION_DRP.PASJ_TRANSITO = DataUtil.ObjectToInt32(rowOperacion.Cell(9).Value);
                                                obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(10).Value);
                                                obj_OPERACION_DRP.TOT_INFAN = DataUtil.ObjectToInt32(rowOperacion.Cell(11).Value);
                                                obj_OPERACION_DRP.CARGA_DIR = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(12).Value, 3);
                                                obj_OPERACION_DRP.CARGA_CONEX = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(13).Value, 3);
                                                obj_OPERACION_DRP.TOT_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(14).Value, 3);
                                                obj_OPERACION_DRP.CORREO_DIR = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(15).Value, 3);
                                                obj_OPERACION_DRP.CORREO_CONEX = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(16).Value, 3);
                                                obj_OPERACION_DRP.TOT_CORREO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(17).Value, 3);

                                                obj_OPERACION_DRP.VUEL_REALI = DataUtil.ObjectToInt32(rowOperacion.Cell(18).Value);
                                                obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(19).Value, 3);
                                                obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(20).Value);
                                                obj_OPERACION_DRP.FAC_OCU_PASJ = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(21).Value, 3);
                                                obj_OPERACION_DRP.CAP_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(22).Value, 3);
                                                obj_OPERACION_DRP.FAC_OCU_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(23).Value, 3);
                                                obj_OPERACION_DRP.NUM_VUELO = DataUtil.NullString(rowOperacion.Cell(24).Value);
                                                obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(25).Value);
                                                obj_OPERACION_DRP.FAB_AERONAVE = DataUtil.NullString(rowOperacion.Cell(26).Value);
                                                obj_OPERACION_DRP.MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(27).Value);
                                            }

                                            result = ValidaRegistroOperacionVuelo(obj_OPERACION_DRP, FEC_REGIS, ListCargaNac, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ID_PERSONA_JURIDICA);

                                        }
                                        else if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.TURISTICO)
                                        {
                                            obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();
                                            obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(1).Value);
                                            obj_OPERACION_DRP.OACI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(2).Value);
                                            obj_OPERACION_DRP.OACI_DESTINO = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                            obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(4).Value);
                                            obj_OPERACION_DRP.TOT_INFAN = DataUtil.ObjectToInt32(rowOperacion.Cell(5).Value);
                                            obj_OPERACION_DRP.TOT_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(6).Value, 3);
                                            obj_OPERACION_DRP.TOT_CORREO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(7).Value, 3);
                                            obj_OPERACION_DRP.VUEL_REALI = DataUtil.ObjectToInt32(rowOperacion.Cell(8).Value);
                                            obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(9).Value, 3);
                                            obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(10).Value);
                                            obj_OPERACION_DRP.FAC_OCU_PASJ = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(11).Value, 3);
                                            obj_OPERACION_DRP.CAP_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(12).Value, 3);
                                            obj_OPERACION_DRP.NUM_VUELO = DataUtil.NullString(rowOperacion.Cell(13).Value);
                                            obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(14).Value);
                                            obj_OPERACION_DRP.FAB_AERONAVE = DataUtil.NullString(rowOperacion.Cell(15).Value);
                                            obj_OPERACION_DRP.MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(16).Value);

                                            result = ValidaRegistroOperacionVuelo_Turistico(obj_OPERACION_DRP, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ID_PERSONA_JURIDICA);
                                        }
                                        else if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.HELICOPTERO)
                                        {
                                            obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();
                                            obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(1).Value);
                                            obj_OPERACION_DRP.TIPO_SERVICIO = DataUtil.NullString(rowOperacion.Cell(2).Value);
                                            obj_OPERACION_DRP.FAB_MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                            obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(4).Value);
                                            obj_OPERACION_DRP.DESC_ORIGEN = DataUtil.NullString(rowOperacion.Cell(5).Value);
                                            obj_OPERACION_DRP.DEPART_UBI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(6).Value);
                                            obj_OPERACION_DRP.DESC_DESTINO = DataUtil.NullString(rowOperacion.Cell(7).Value);
                                            obj_OPERACION_DRP.DEPART_UBI_DESTINO = DataUtil.NullString(rowOperacion.Cell(8).Value);
                                            obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(9).Value);
                                            obj_OPERACION_DRP.CARGA_INTERNA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(10).Value,3);
                                            obj_OPERACION_DRP.CARGA_EXTERNA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(11).Value, 3);
                                            obj_OPERACION_DRP.TOT_CORREO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(12).Value, 3);
                                            obj_OPERACION_DRP.MOVIMIENTO = DataUtil.ObjectToInt32(rowOperacion.Cell(13).Value);
                                            obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(14).Value, 3);
                                            obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(15).Value);
                                            obj_OPERACION_DRP.CAP_BODEGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(16).Value, 3);

                                            result = ValidaRegistroOperacionVuelo_Helicoptero(obj_OPERACION_DRP, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ID_PERSONA_JURIDICA);
                                        }



    
                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Excluidos.Add(NumFil.ToString(), "Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            l_OPERACION_DRP.Add(obj_OPERACION_DRP);
                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        Errores.Add("Error", ex.Message.ToString());
                                    }

                                }
                            }

                        }
                        
                    }
                    catch (CabeceraExption ex)
                    {
                        Errores.Add("Error", ex.Message.ToString());
                    }
                    catch (ColumnasDimensionExption ex)
                    {
                        Errores.Add("Error", ex.Message.ToString());
                    }
                    catch (Exception ex)
                    {
                        Errores.Add("Error", ex.Message.ToString());
                    }

                    if (Errores.Count > 0)
                    {
                        BorrarDocumento(RutaDocumento);

                        ViewBag.ErroresCargaHorasVuelo = Errores;
                    }
                    else
                    {
                        // insertamos el registro
                        var NumRowMensajes = 0;
                        var NumRowRegistros = 0;

                        string _id_File = CShrapEncryption.EncryptString("0",VariablesWeb.AuthKey);

                        try
                        {
                            //SAVE FILE
                            T_GENM_FILE_OPERA_VUELO_DRP obj_File = new T_GENM_FILE_OPERA_VUELO_DRP();
                            obj_File.NOM_FILE = XLSX_OPERACION.FileName.ToString();
                            obj_File.DESC_FILE = NombreDocumento;
                            obj_File.XID_FORMATO_OPERACION = CShrapEncryption.EncryptString(o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION.ToString(), VariablesWeb.AuthKey);
                            obj_File.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            obj_File.FEC_REG = Variables.FechaHoy;
                            obj_File.FLG_ESTADO = true;
                            result_File = new T_GENM_FILE_OPERA_VUELO_DRP_LN().PRD_INSERT_FILE_OPERA_DRP(obj_File);

                            if (!Convert.ToBoolean(result_File["flag"]))
                            {
                                BorrarDocumento(RutaDocumento);
                                Errores.Add("Error", result_File["message"].ToString());
                            }
                            else
                            {
                                //SAVE DATA OPERACION
                                foreach (var item in l_OPERACION_DRP)
                                {
                                    Dictionary<string, object> result = null;

                                    item.FEC_REG = Variables.FechaHoy;
                                    item.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    item.ESTADO = "A";
                                    item.FLG_ESTADO = true;
                                    item.XID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                                    item.XID_FILE_OPERACION = result_File["Id_File_Operacion"].ToString();
                                    _id_File = item.XID_FILE_OPERACION;
                                    item.ID_MES = item.FEC_OPERACION.Month;

                                    item.ID_ANO = (new T_MAE_ANO_LN().prd_cb_Ano()).Where(p => DataUtil.ObjectToInt32(p.DESCRIPCION) == item.FEC_OPERACION.Year).First().ID_ANO;


                                    if (ListCargaNac.Any(s => s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION) || ListCargaInt.Any(s => s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION))
                                        result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_INSERT_OPERACION_VUELO(item);

                                    if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.TURISTICO)
                                        result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_INSERT_OPERACION_VUELO_TURISTICO(item);

                                    if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.HELICOPTERO)
                                        result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_INSERT_OPERACION_VUELO_HELICOPTERO(item);

                                    if (Convert.ToBoolean(result["flag"]))
                                    {
                                        ++NumRowMensajes;
                                        Registros.Add(NumRowMensajes.ToString(), NumRowMensajes + "*" + result["message"].ToString());
                                    }
                                    else
                                    {
                                        ++NumRowRegistros;
                                        Mensajes.Add(NumRowRegistros.ToString(), NumRowRegistros + "*" + result["message"].ToString());
                                    }
                                }
                            }

                            ViewBag.MensajesCargaHorasVuelo = Mensajes;
                            ViewBag.RegistrosCargaHorasVuelo = Registros.Count();

                            ViewBag.TotalRegistros = l_OPERACION_DRP.Count() == 0 ? (Tot_Rows - _Datos_Cabecera) : l_OPERACION_DRP.Count();

                            if (Excluidos.Any())
                            {
                                ViewBag.ExcluidosCargaHorasVuelo = Excluidos;
                            }

                        }
                        catch (Exception ex)
                        {
                            BorrarDocumento(RutaDocumento);

                            T_GENM_FILE_OPERA_VUELO_DRP obj_File = new T_GENM_FILE_OPERA_VUELO_DRP();
                            obj_File.XID_FILE_OPERACION = _id_File;
                            obj_File.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            obj_File.FEC_REG = Variables.FechaHoy;
                            new T_GENM_FILE_OPERA_VUELO_DRP_LN().PRD_REMOVE_FILE_OPERA_DRP(obj_File);

                            Errores.Add(Guid.NewGuid().ToString(), "Error: " + ex.Message);

                            ViewBag.ErroresCargaHorasVuelo = Errores;
                        }
                    }

                    #region EJEMPLO AYUDA
                    
                    
                    #endregion
                }
                else
                {
                    ModelState.AddModelError("Archivo", RutaDocumento);
                }
            }

            ViewBag.NombreArchivo = XLSX_OPERACION==null ? "-" : XLSX_OPERACION.FileName.ToString();
            ViewBag.FechaProceso = Fec_Proceso.ToString("dd/MM/yyyy HH:mm:ss");

            var t_GENM_OPERACION_VUELO_DRP = CargaCombos();
            t_GENM_OPERACION_VUELO_DRP.ID_MES = o_GENM_OPERACION_VUELO_DRP.ID_MES;
            t_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION = o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION;

            return View(t_GENM_OPERACION_VUELO_DRP);
        }
        */

        [UserSystem]
        [HttpPost]
        public ActionResult OperacionVueloFast(HttpPostedFileBase XLSX_OPERACION, T_GENM_OPERACION_VUELO_DRP o_GENM_OPERACION_VUELO_DRP)
        {
            DateTime Fec_Proceso = Variables.FechaHoy;

            ValidarCargaHorasVueloFast(XLSX_OPERACION);
            int ID_PERSONA_JURIDICA = 0;
            if (ModelState.IsValid)
            {
                var array_nombre = Path.GetFileNameWithoutExtension(XLSX_OPERACION.FileName).Split('_');
                o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION = DataUtil.ObjectToInt32(array_nombre[2]);
                o_GENM_OPERACION_VUELO_DRP.ID_MES = DataUtil.ObjectToInt32(DataUtil.NullString(array_nombre[1]).Substring(0, 2));
                o_GENM_OPERACION_VUELO_DRP.ID_ANO = DataUtil.ObjectToInt32(DataUtil.NullString(array_nombre[1]).Substring(2, 4));

                ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(DataUtil.NullString(array_nombre[0]));
            }
            
            Dictionary<string, object> ValidCarga = new Dictionary<string, object>();
            var _ID_ANO = o_GENM_OPERACION_VUELO_DRP.ID_ANO == 0 ? 0 : (new T_MAE_ANO_LN().prd_cb_Ano()).Where(p => DataUtil.ObjectToInt32(p.DESCRIPCION) == o_GENM_OPERACION_VUELO_DRP.ID_ANO).FirstOrDefault().ID_ANO;
            ValidCarga = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_VALID_CARGA_OPERACION(new T_GENM_OPERACION_VUELO_DRP() { 
                ID_PERSONA_JURIDICA = ID_PERSONA_JURIDICA,
                ID_FORMATO_OPERACION = o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION,
                ID_ANO = _ID_ANO,
                ID_MES = o_GENM_OPERACION_VUELO_DRP.ID_MES
            });

            if(!Convert.ToBoolean(ValidCarga["flag"]))
            {
                ModelState.Clear();
                ModelState.AddModelError("*", ValidCarga["message"].ToString());
            }

            Dictionary<string, object> Errores = new Dictionary<string, object>();
            Dictionary<string, object> Excluidos = new Dictionary<string, object>();
            Dictionary<string, object> Mensajes = new Dictionary<string, object>();
            Dictionary<string, object> Registros = new Dictionary<string, object>();

            Dictionary<string, object> result_File = new Dictionary<string, object>();

            string RutaDocumento = "";
            string NombreDocumento = "";
            string MensajeCabecera = "";
            string MensajeDimension = "";

            int _Datos_Cabecera = 0;

            if (ModelState.IsValid)
            {

                DateTime FEC_REGIS = new DateTime(Convert.ToInt32(o_GENM_OPERACION_VUELO_DRP.ID_ANO), o_GENM_OPERACION_VUELO_DRP.ID_MES, 1);
                bool ok = GuardarDocumento(XLSX_OPERACION, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION,ID_PERSONA_JURIDICA, out RutaDocumento, out NombreDocumento);

                IXLWorksheet ws1 = null;

                if (ok)
                {

                    var l_OPERACION_DRP = new List<T_GENM_OPERACION_VUELO_DRP>();
                    int Tot_Rows = 0;

                    List<int> ListCargaCabecera = new List<int>();

                    List<int> ListCargaNacNoReg = new List<int>();
                    List<int> ListCargaTuristico = new List<int>();
                    List<int> ListCargaInt = new List<int>();

                    try
                    {
                        var workbook_Operacion = new XLWorkbook(RutaDocumento);
                        ws1 = workbook_Operacion.Worksheet(1);

                        //ListCargaCabecera.Add((int)EnumCargaOperacion.NACIONAL_REGULAR);
                        //ListCargaCabecera.Add((int)EnumCargaOperacion.NACIONAL_NO_REGULAR);
                        //ListCargaCabecera.Add((int)EnumCargaOperacion.NACIONAL_NO_REGULAR_CARGA);
                        //ListCargaCabecera.Add((int)EnumCargaOperacion.NACIONAL_AVIACION_GENERAL);
                        //ListCargaCabecera.Add((int)EnumCargaOperacion.NACIONAL_AVIACION_PRIVADA);

                        //if (ListCargaCabecera.Any(s => s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION))
                        //{
                            _Datos_Cabecera = 4;

                            ////FORMATOS CON CABECERA
                            //if (!ws1.Row(3).IsEmpty())
                            //{
                            //    var _row_Cabecera = ws1.Row(3);

                            //    int _codigo_ws = DataUtil.ObjectToInt32(_row_Cabecera.Cell(1).Value);
                            //    int _mes_ws = DataUtil.ObjectToInt32(_row_Cabecera.Cell(6).Value);
                            //    int _anio_ws = DataUtil.ObjectToInt32(_row_Cabecera.Cell(7).Value);

                            //    if (!ValidaDatosCabecera(_codigo_ws, _mes_ws, _anio_ws, ID_PERSONA_JURIDICA, FEC_REGIS, out  MensajeCabecera)) throw new CabeceraExption(MensajeCabecera);
                                if (!ValidaDimensionDatos(ws1.Columns().Count(), o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ListCargaCabecera, out MensajeDimension)) throw new ColumnasDimensionExption(MensajeDimension);
                            //}
                            //else
                            //    Errores.Add("Error", "El formato de Archivo no es el correcto");

                            if (ws1.Row(4).IsEmpty()) Errores.Add("Error", "Las Operaciones no estan llenadas correctamente en el archivo");
                        //}
                        //else
                        //{
                        //    _Datos_Cabecera = 4;

                        //    //FORMATOS SIN CABECERA
                        //    if (ws1.Row(3).IsEmpty()) Errores.Add("Error", "Las Operaciones no estan llenadas correctamente en el archivo");
                        //}

                        if (Errores.Count() == 0)
                        {
                            //READ DATA

                            //if (ListCargaCabecera.Any(s => s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION))
                            //{
                            //    Tot_Rows = ws1.RowsUsed().Skip(5).Count() + _Datos_Cabecera;
                            //}
                            //else
                            //{
                                 Tot_Rows = ws1.RowsUsed().Skip(3).Count() + _Datos_Cabecera;
                            //}

                            //var prueba = ws1.RowsUsed().Count();

                            for (int NumFil = _Datos_Cabecera; NumFil < Tot_Rows; NumFil++)
                            {
                                if (!ws1.Row(NumFil).IsEmpty())
                                {
                                    try
                                    {
                                        var rowOperacion = ws1.Row(NumFil);
                                        T_GENM_OPERACION_VUELO_DRP obj_OPERACION_DRP = null;

                                        ListCargaNacNoReg.Add((int)EnumCargaOperacion.NACIONAL_NO_REGULAR);
                                        ListCargaNacNoReg.Add((int)EnumCargaOperacion.NACIONAL_NO_REGULAR_CARGA);
                                        ListCargaNacNoReg.Add((int)EnumCargaOperacion.NACIONAL_AVIACION_GENERAL);
                                        ListCargaNacNoReg.Add((int)EnumCargaOperacion.NACIONAL_AVIACION_PRIVADA);

                                        //ListCargaTuristico.Add((int)EnumCargaOperacion.NACIONAL_TURISTICO);
                                        //ListCargaTuristico.Add((int)EnumCargaOperacion.NACIONAL_DEPORTIVO);
                                        //ListCargaTuristico.Add((int)EnumCargaOperacion.ESCUELA_AVIACION);

                                        ListCargaInt.Add((int)EnumCargaOperacion.INTERNACIONAL_REGULAR);
                                        ListCargaInt.Add((int)EnumCargaOperacion.INTERNACIONAL_REGULAR_CARGA);
                                        ListCargaInt.Add((int)EnumCargaOperacion.INTERNACIONAL_NO_REGULAR);
                                        ListCargaInt.Add((int)EnumCargaOperacion.INTERNACIONAL_NO_REGULAR_CARGA);

                                        Dictionary<string, object> result = null;

                                        //NACIONAL REGULAR
                                        if(o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_REGULAR)
                                        {
                                            obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();
                                            obj_OPERACION_DRP.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(rowOperacion.Cell(1).Value);
                                            obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(2).Value);
                                            obj_OPERACION_DRP.DESC_ORIGEN = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                            obj_OPERACION_DRP.OACI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(4).Value);
                                            obj_OPERACION_DRP.DEPART_UBI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(5).Value);
                                            obj_OPERACION_DRP.DESC_DESTINO = DataUtil.NullString(rowOperacion.Cell(6).Value);
                                            obj_OPERACION_DRP.OACI_DESTINO = DataUtil.NullString(rowOperacion.Cell(7).Value);
                                            obj_OPERACION_DRP.DEPART_UBI_DESTINO = DataUtil.NullString(rowOperacion.Cell(8).Value);
                                            obj_OPERACION_DRP.PASJ_PAG_DIR = DataUtil.ObjectToInt32(rowOperacion.Cell(9).Value);
                                            obj_OPERACION_DRP.PASJ_CONEX = DataUtil.ObjectToInt32(rowOperacion.Cell(10).Value);
                                            obj_OPERACION_DRP.PASJ_NO_PAG = DataUtil.ObjectToInt32(rowOperacion.Cell(11).Value);
                                            obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(12).Value);
                                            obj_OPERACION_DRP.TOT_INFAN = DataUtil.ObjectToInt32(rowOperacion.Cell(13).Value);
                                            obj_OPERACION_DRP.CARGA_DIR = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(14).Value, 3);
                                            obj_OPERACION_DRP.CARGA_CONEX = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(15).Value, 3);
                                            obj_OPERACION_DRP.TOT_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(16).Value, 3);
                                            obj_OPERACION_DRP.CORREO_DIR = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(17).Value, 3);
                                            obj_OPERACION_DRP.CORREO_CONEX = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(18).Value, 3);
                                            obj_OPERACION_DRP.TOT_CORREO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(19).Value, 3);
                                            obj_OPERACION_DRP.VUEL_REALI = DataUtil.ObjectToInt32(rowOperacion.Cell(20).Value);
                                            obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(21).Value, 3);
                                            obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(22).Value);
                                            obj_OPERACION_DRP.FAC_OCU_PASJ = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(23).Value, 3);
                                            obj_OPERACION_DRP.CAP_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(24).Value, 3);
                                            obj_OPERACION_DRP.FAC_OCU_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(25).Value, 3);
                                            obj_OPERACION_DRP.NUM_VUELO = DataUtil.NullString(rowOperacion.Cell(26).Value);
                                            obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(27).Value);
                                            obj_OPERACION_DRP.FAB_AERONAVE = DataUtil.NullString(rowOperacion.Cell(28).Value);
                                            obj_OPERACION_DRP.MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(29).Value);
                                            obj_OPERACION_DRP.DESIGNADOR_OACI = DataUtil.NullString(rowOperacion.Cell(30).Value);
                                            obj_OPERACION_DRP.PESO_MAXIMO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(31).Value, 3);

                                            result = ValidaRegistroOperacion_NAC_REG(obj_OPERACION_DRP, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ID_PERSONA_JURIDICA);
                                        }

                                        //HELICOPTERO
                                        else if(o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_HELICOPTERO)
                                        {
                                            obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();
                                            obj_OPERACION_DRP.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(rowOperacion.Cell(1).Value);
                                            obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(2).Value);
                                            obj_OPERACION_DRP.TIPO_SERVICIO = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                            obj_OPERACION_DRP.FAB_MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(4).Value);
                                            obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(5).Value);
                                            obj_OPERACION_DRP.DESC_ORIGEN = DataUtil.NullString(rowOperacion.Cell(6).Value);
                                            obj_OPERACION_DRP.DEPART_UBI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(7).Value);
                                            obj_OPERACION_DRP.DESC_DESTINO = DataUtil.NullString(rowOperacion.Cell(8).Value);
                                            obj_OPERACION_DRP.DEPART_UBI_DESTINO = DataUtil.NullString(rowOperacion.Cell(9).Value);
                                            obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(10).Value);
                                            obj_OPERACION_DRP.CARGA_INTERNA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(11).Value, 3);
                                            obj_OPERACION_DRP.CARGA_EXTERNA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(12).Value, 3);
                                            obj_OPERACION_DRP.TOT_CORREO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(13).Value, 3);
                                            obj_OPERACION_DRP.MOVIMIENTO = DataUtil.ObjectToInt32(rowOperacion.Cell(14).Value);
                                            obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(15).Value, 3);
                                            obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(16).Value);
                                            obj_OPERACION_DRP.CAP_BODEGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(17).Value, 3);
                                            obj_OPERACION_DRP.DESIGNADOR_OACI = DataUtil.NullString(rowOperacion.Cell(18).Value);
                                            obj_OPERACION_DRP.PESO_MAXIMO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(19).Value, 3);

                                            result = ValidaRegistroOperacionVuelo_Helicoptero(obj_OPERACION_DRP, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ID_PERSONA_JURIDICA);
                                        }
                                        //NACIONAL NO REGULAR
                                        else if(ListCargaNacNoReg.Any(s => s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION))
                                        {
                                            obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();
                                            obj_OPERACION_DRP.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(rowOperacion.Cell(1).Value);
                                            obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(2).Value);
                                            
                                            obj_OPERACION_DRP.DESC_ORIGEN = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                            obj_OPERACION_DRP.OACI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(4).Value);
                                            obj_OPERACION_DRP.DEPART_UBI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(5).Value);
                                            obj_OPERACION_DRP.DESC_DESTINO = DataUtil.NullString(rowOperacion.Cell(6).Value);
                                            obj_OPERACION_DRP.OACI_DESTINO = DataUtil.NullString(rowOperacion.Cell(7).Value);
                                            obj_OPERACION_DRP.DEPART_UBI_DESTINO = DataUtil.NullString(rowOperacion.Cell(8).Value);

                                            obj_OPERACION_DRP.PASJ_PAG_DIR = DataUtil.ObjectToInt32(rowOperacion.Cell(9).Value);
                                            obj_OPERACION_DRP.PASJ_CONEX = DataUtil.ObjectToInt32(rowOperacion.Cell(10).Value);
                                            obj_OPERACION_DRP.PASJ_NO_PAG = DataUtil.ObjectToInt32(rowOperacion.Cell(11).Value);
                                            obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(12).Value);
                                            obj_OPERACION_DRP.TOT_INFAN = DataUtil.ObjectToInt32(rowOperacion.Cell(13).Value);
                                            obj_OPERACION_DRP.CARGA_DIR = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(14).Value, 3);
                                            obj_OPERACION_DRP.CARGA_CONEX = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(15).Value, 3);
                                            obj_OPERACION_DRP.TOT_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(16).Value, 3);
                                            obj_OPERACION_DRP.CORREO_DIR = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(17).Value, 3);
                                            obj_OPERACION_DRP.CORREO_CONEX = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(18).Value, 3);
                                            obj_OPERACION_DRP.TOT_CORREO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(19).Value, 3);
                                            obj_OPERACION_DRP.VUEL_REALI = DataUtil.ObjectToInt32(rowOperacion.Cell(20).Value);
                                            obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(21).Value, 3);
                                            obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(22).Value);
                                            obj_OPERACION_DRP.FAC_OCU_PASJ = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(23).Value, 3);
                                            obj_OPERACION_DRP.CAP_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(24).Value, 3);
                                            obj_OPERACION_DRP.FAC_OCU_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(25).Value, 3);
                                            obj_OPERACION_DRP.NUM_VUELO = DataUtil.NullString(rowOperacion.Cell(26).Value);
                                            obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(27).Value);
                                            obj_OPERACION_DRP.FAB_AERONAVE = DataUtil.NullString(rowOperacion.Cell(28).Value);
                                            obj_OPERACION_DRP.MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(29).Value);
                                            obj_OPERACION_DRP.DESIGNADOR_OACI = DataUtil.NullString(rowOperacion.Cell(30).Value);
                                            obj_OPERACION_DRP.PESO_MAXIMO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(31).Value, 3);

                                            result = ValidaRegistroOperacion_NAC_NO_REG(obj_OPERACION_DRP, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ID_PERSONA_JURIDICA);
                                        }
                                        //TURISTICO
                                        else if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_TURISTICO)
                                        {
                                            obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();
                                            obj_OPERACION_DRP.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(rowOperacion.Cell(1).Value);
                                            obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(2).Value);
                                            obj_OPERACION_DRP.DESC_ORIGEN = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                            obj_OPERACION_DRP.OACI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(4).Value);
                                            obj_OPERACION_DRP.DESC_DESTINO = DataUtil.NullString(rowOperacion.Cell(5).Value);
                                            obj_OPERACION_DRP.OACI_DESTINO = DataUtil.NullString(rowOperacion.Cell(6).Value);

                                            obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(7).Value);
                                            obj_OPERACION_DRP.TOT_INFAN = DataUtil.ObjectToInt32(rowOperacion.Cell(8).Value);
                                            obj_OPERACION_DRP.TOT_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(9).Value, 3);
                                            obj_OPERACION_DRP.TOT_CORREO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(10).Value, 3);
                                            obj_OPERACION_DRP.VUEL_REALI = DataUtil.ObjectToInt32(rowOperacion.Cell(11).Value);
                                            obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(12).Value, 3);
                                            obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(13).Value);
                                            obj_OPERACION_DRP.FAC_OCU_PASJ = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(14).Value, 3);
                                            obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(15).Value);
                                            obj_OPERACION_DRP.FAB_AERONAVE = DataUtil.NullString(rowOperacion.Cell(16).Value);
                                            obj_OPERACION_DRP.MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(17).Value);
                                            obj_OPERACION_DRP.DESIGNADOR_OACI = DataUtil.NullString(rowOperacion.Cell(18).Value);
                                            obj_OPERACION_DRP.PESO_MAXIMO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(19).Value, 3);

                                            result = ValidaRegistroOperacionVuelo_Turistico(obj_OPERACION_DRP, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ID_PERSONA_JURIDICA);
                                        }
                                        //DEPORTIVO
                                        else if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_DEPORTIVO)
                                        {
                                            obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();
                                            obj_OPERACION_DRP.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(rowOperacion.Cell(1).Value);
                                            obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(2).Value);
                                            obj_OPERACION_DRP.OACI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                            obj_OPERACION_DRP.OACI_DESTINO = DataUtil.NullString(rowOperacion.Cell(4).Value);

                                            obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(5).Value);
                                            obj_OPERACION_DRP.TOT_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(6).Value, 3);
                                            obj_OPERACION_DRP.TOT_CORREO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(7).Value, 3);
                                            obj_OPERACION_DRP.VUEL_REALI = DataUtil.ObjectToInt32(rowOperacion.Cell(8).Value);
                                            obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(9).Value, 3);
                                            obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(10).Value);
                                            obj_OPERACION_DRP.FAC_OCU_PASJ = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(11).Value, 3);
                                            obj_OPERACION_DRP.NUM_VUELO = DataUtil.NullString(rowOperacion.Cell(12).Value);
                                            obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(13).Value);
                                            obj_OPERACION_DRP.FAB_AERONAVE = DataUtil.NullString(rowOperacion.Cell(14).Value);
                                            obj_OPERACION_DRP.MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(15).Value);
                                            obj_OPERACION_DRP.DESIGNADOR_OACI = DataUtil.NullString(rowOperacion.Cell(16).Value);
                                            obj_OPERACION_DRP.PESO_MAXIMO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(17).Value, 3);

                                            result = ValidaRegistroOperacionVuelo_Deportivo(obj_OPERACION_DRP, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ID_PERSONA_JURIDICA);
                                        }
                                        //ESCUELAS DE AVIACION
                                        else if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.ESCUELA_AVIACION)
                                        {
                                            obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();
                                            obj_OPERACION_DRP.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(rowOperacion.Cell(1).Value);
                                            obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(2).Value);
                                            obj_OPERACION_DRP.OACI_ORIGEN = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                            obj_OPERACION_DRP.OACI_DESTINO = DataUtil.NullString(rowOperacion.Cell(4).Value);

                                            obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(5).Value);
                                            obj_OPERACION_DRP.VUEL_REALI = DataUtil.ObjectToInt32(rowOperacion.Cell(6).Value);
                                            obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(7).Value, 3);
                                            obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(8).Value);
                                            obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(9).Value);
                                            obj_OPERACION_DRP.FAB_AERONAVE = DataUtil.NullString(rowOperacion.Cell(10).Value);
                                            obj_OPERACION_DRP.MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(11).Value);
                                            obj_OPERACION_DRP.DESIGNADOR_OACI = DataUtil.NullString(rowOperacion.Cell(12).Value);
                                            obj_OPERACION_DRP.PESO_MAXIMO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(13).Value, 3);

                                            result = ValidaRegistroOperacionVuelo_EscuelaAviacion(obj_OPERACION_DRP, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ID_PERSONA_JURIDICA);
                                        }
                                        //INTERNACIONAL
                                        else if(ListCargaInt.Any(s => s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION))
                                        {
                                            obj_OPERACION_DRP = new T_GENM_OPERACION_VUELO_DRP();

                                            obj_OPERACION_DRP.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(rowOperacion.Cell(1).Value);

                                            obj_OPERACION_DRP.FEC_OPERACION = DataUtil.StrToDateDMY(rowOperacion.Cell(2).Value);

                                            obj_OPERACION_DRP.CONTENINTE = DataUtil.NullString(rowOperacion.Cell(3).Value);
                                            obj_OPERACION_DRP.PAIS = DataUtil.NullString(rowOperacion.Cell(4).Value);
                                            obj_OPERACION_DRP.ORIGEN = DataUtil.NullString(rowOperacion.Cell(5).Value);
                                            obj_OPERACION_DRP.DESTINO = DataUtil.NullString(rowOperacion.Cell(6).Value);

                                            obj_OPERACION_DRP.PASJ_PAG_DIR = DataUtil.ObjectToInt32(rowOperacion.Cell(7).Value);
                                            obj_OPERACION_DRP.PASJ_CONEX = DataUtil.ObjectToInt32(rowOperacion.Cell(8).Value);
                                            obj_OPERACION_DRP.PASJ_NO_PAG = DataUtil.ObjectToInt32(rowOperacion.Cell(9).Value);
                                            obj_OPERACION_DRP.PASJ_TRANSITO = DataUtil.ObjectToInt32(rowOperacion.Cell(10).Value);
                                            obj_OPERACION_DRP.TOT_PASJ = DataUtil.ObjectToInt32(rowOperacion.Cell(11).Value);
                                            obj_OPERACION_DRP.TOT_INFAN = DataUtil.ObjectToInt32(rowOperacion.Cell(12).Value);
                                            obj_OPERACION_DRP.CARGA_DIR = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(13).Value, 3);
                                            obj_OPERACION_DRP.CARGA_CONEX = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(14).Value, 3);
                                            obj_OPERACION_DRP.TOT_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(15).Value, 3);
                                            obj_OPERACION_DRP.CORREO_DIR = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(16).Value, 3);
                                            obj_OPERACION_DRP.CORREO_CONEX = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(17).Value, 3);
                                            obj_OPERACION_DRP.TOT_CORREO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(18).Value, 3);

                                            obj_OPERACION_DRP.VUEL_REALI = DataUtil.ObjectToInt32(rowOperacion.Cell(19).Value);
                                            obj_OPERACION_DRP.DISTANCIA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(20).Value, 3);
                                            obj_OPERACION_DRP.CAP_ASIEN = DataUtil.ObjectToInt32(rowOperacion.Cell(21).Value);
                                            obj_OPERACION_DRP.FAC_OCU_PASJ = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(22).Value, 3);
                                            obj_OPERACION_DRP.CAP_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(23).Value, 3);
                                            obj_OPERACION_DRP.FAC_OCU_CARGA = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(24).Value, 3);
                                            obj_OPERACION_DRP.NUM_VUELO = DataUtil.NullString(rowOperacion.Cell(25).Value);
                                            obj_OPERACION_DRP.MATRICULA = DataUtil.NullString(rowOperacion.Cell(26).Value);
                                            obj_OPERACION_DRP.FAB_AERONAVE = DataUtil.NullString(rowOperacion.Cell(27).Value);
                                            obj_OPERACION_DRP.MOD_AERONAVE = DataUtil.NullString(rowOperacion.Cell(28).Value);
                                            obj_OPERACION_DRP.DESIGNADOR_OACI = DataUtil.NullString(rowOperacion.Cell(29).Value);
                                            obj_OPERACION_DRP.PESO_MAXIMO = DataUtil.ObjectToDecimal_RoundPlace(rowOperacion.Cell(30).Value, 3);

                                            result = ValidaRegistroOperacionVuelo_INTERNACIONAL(obj_OPERACION_DRP, FEC_REGIS, o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION, ID_PERSONA_JURIDICA);
                                        }

                                        if (!Convert.ToBoolean(result["flag"]))
                                        {
                                            Excluidos.Add(NumFil.ToString(), "Fila " + NumFil + ": <br/>" + result["message"].ToString());
                                        }
                                        else
                                        {
                                            l_OPERACION_DRP.Add(obj_OPERACION_DRP);
                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        Errores.Add("Error", ex.Message.ToString());
                                    }

                                }
                            }

                        }

                    }
                    catch (CabeceraExption ex)
                    {
                        Errores.Add("Error", ex.Message.ToString());
                    }
                    catch (ColumnasDimensionExption ex)
                    {
                        Errores.Add("Error", ex.Message.ToString());
                    }
                    catch (Exception ex)
                    {
                        Errores.Add("Error", ex.Message.ToString());
                    }

                    /*
                    if (Errores.Count == 0)
                    {
                        Errores.Add("Error", "Fin de Prueba");
                    }
                    */

                    if (Errores.Count > 0)
                    {
                        BorrarDocumento(RutaDocumento);

                        ViewBag.ErroresCargaHorasVuelo = Errores;
                    }
                    else
                    {
                        // insertamos el registro
                        var NumRowMensajes = 0;
                        var NumRowRegistros = 0;

                        string _id_File = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);

                        try
                        {
                            //SAVE FILE
                            T_GENM_FILE_OPERA_VUELO_DRP obj_File = new T_GENM_FILE_OPERA_VUELO_DRP();
                            obj_File.NOM_FILE = XLSX_OPERACION.FileName.ToString();
                            obj_File.DESC_FILE = NombreDocumento;
                            obj_File.XID_FORMATO_OPERACION = CShrapEncryption.EncryptString(o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION.ToString(), VariablesWeb.AuthKey);
                            obj_File.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            obj_File.FEC_REG = Variables.FechaHoy;
                            obj_File.FLG_ESTADO = true;
                            result_File = new T_GENM_FILE_OPERA_VUELO_DRP_LN().PRD_INSERT_FILE_OPERA_DRP(obj_File);

                            if (!Convert.ToBoolean(result_File["flag"]))
                            {
                                BorrarDocumento(RutaDocumento);
                                Errores.Add("Error", result_File["message"].ToString());
                            }
                            else
                            {
                                
                                //SAVE DATA OPERACION
                                foreach (var item in l_OPERACION_DRP)
                                {
                                    Dictionary<string, object> result = null;

                                    item.FEC_REG = Variables.FechaHoy;
                                    item.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    item.ESTADO = "A";
                                    item.FLG_ESTADO = true;
                                    item.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(ID_PERSONA_JURIDICA.ToString(), VariablesWeb.AuthKey); //VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
                                    item.XID_FILE_OPERACION = result_File["Id_File_Operacion"].ToString();
                                    _id_File = item.XID_FILE_OPERACION;
                                    item.ID_MES = item.FEC_OPERACION.Month;

                                    item.ID_ANO = (new T_MAE_ANO_LN().prd_cb_Ano()).Where(p => DataUtil.ObjectToInt32(p.DESCRIPCION) == item.FEC_OPERACION.Year).First().ID_ANO;


                                    if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_REGULAR)
                                        result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_INSERT_OPERACION_VUELO(item); //(CONFORME)

                                    else if (ListCargaNacNoReg.Any(s => s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION))
                                        result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_INSERT_OPERACION_VUELO_NO_REG(item); //(CONFORME)

                                    else if (ListCargaInt.Any(s => s == o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION))
                                        result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_INSERT_OPERACION_VUELO(item);//(CONFORME)

                                    else if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_TURISTICO)
                                        result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_INSERT_OPERACION_VUELO_TURISTICO(item);

                                    else if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_DEPORTIVO)
                                        result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_INSERT_OPERACION_VUELO_TURISTICO(item);

                                    else if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.ESCUELA_AVIACION)
                                        result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_INSERT_OPERACION_VUELO_TURISTICO(item);

                                    else if (o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION == (int)EnumCargaOperacion.NACIONAL_HELICOPTERO)
                                        result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_INSERT_OPERACION_VUELO_HELICOPTERO(item);//(CONFORME)

                                    if (Convert.ToBoolean(result["flag"]))
                                    {
                                        ++NumRowMensajes;
                                        Registros.Add(NumRowMensajes.ToString(), NumRowMensajes + "*" + result["message"].ToString());
                                    }
                                    else
                                    {
                                        ++NumRowRegistros;
                                        Mensajes.Add(NumRowRegistros.ToString(), NumRowRegistros + "*" + result["message"].ToString());
                                    }
                                }
                                
                            }

                            ViewBag.MensajesCargaHorasVuelo = Mensajes;
                            ViewBag.RegistrosCargaHorasVuelo = Registros.Count();

                            ViewBag.TotalRegistros = l_OPERACION_DRP.Count() == 0 ? (Tot_Rows - _Datos_Cabecera) : l_OPERACION_DRP.Count();

                            if (Excluidos.Any())
                            {
                                ViewBag.ExcluidosCargaHorasVuelo = Excluidos;
                            }

                        }
                        catch (Exception ex)
                        {
                            BorrarDocumento(RutaDocumento);

                            T_GENM_FILE_OPERA_VUELO_DRP obj_File = new T_GENM_FILE_OPERA_VUELO_DRP();
                            obj_File.XID_FILE_OPERACION = _id_File;
                            obj_File.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            obj_File.FEC_REG = Variables.FechaHoy;
                            new T_GENM_FILE_OPERA_VUELO_DRP_LN().PRD_REMOVE_FILE_OPERA_DRP(obj_File);

                            Errores.Add(Guid.NewGuid().ToString(), "Error: " + ex.Message);

                            ViewBag.ErroresCargaHorasVuelo = Errores;
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("Archivo", RutaDocumento);
                }
            }

            ViewBag.NombreArchivo = XLSX_OPERACION == null ? "-" : XLSX_OPERACION.FileName.ToString();
            ViewBag.FechaProceso = Fec_Proceso.ToString("dd/MM/yyyy HH:mm:ss");

            var t_GENM_OPERACION_VUELO_DRP = new T_GENM_OPERACION_VUELO_DRP(); 
            //t_GENM_OPERACION_VUELO_DRP.ID_MES = o_GENM_OPERACION_VUELO_DRP.ID_MES;
            //t_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION = o_GENM_OPERACION_VUELO_DRP.ID_FORMATO_OPERACION;
            t_GENM_OPERACION_VUELO_DRP.l_MAE_FORMATO_OPERACION = new T_MAE_FORMATO_OPERACION_LN().PRD_PAG_FORMATO_OPERA_DRP("", 1, 99).OrderBy(P => P.ID_FORMATO_OPERACION).ToList();
            t_GENM_OPERACION_VUELO_DRP.l_GENM_FILE_OPERA_VUELO_DRP = new T_GENM_FILE_OPERA_VUELO_DRP_LN().prd_select_Load_History();


            return View(t_GENM_OPERACION_VUELO_DRP);
        }
        
        private Dictionary<string, object> ValidaRegistroOperacion_NAC_REG(T_GENM_OPERACION_VUELO_DRP obj_OPERACION_DRP, DateTime FEC_REGIS, int TIPO_FORMATO, int ID_PERSONA_JURIDICA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string XPERSONAJURIDICA = CShrapEncryption.EncryptString(ID_PERSONA_JURIDICA.ToString(), VariablesWeb.AuthKey);
            string XFORMATO = "N";

            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().PRD_DOWNLOAD_FORMAT_OPERACION(XPERSONAJURIDICA, XFORMATO);

            result["flag"] = true;
            result["message"] = "";

            if (obj_OPERACION_DRP.ID_PERSONA_JURIDICA != ID_PERSONA_JURIDICA)
            {
                result["flag"] = false;
                result["message"] += "El ID_EMPRESA no coincide con lo indicado en el nombre del formato. <br>";
            }

            if (obj_OPERACION_DRP.FEC_OPERACION.Month != FEC_REGIS.Month || obj_OPERACION_DRP.FEC_OPERACION.Year != FEC_REGIS.Year)
            {
                result["flag"] = false;
                result["message"] += "La FEC_OPERACION no es valida, no coincide con los datos de registro. <br>";
            }

            if (obj_OPERACION_DRP.OACI_ORIGEN.Length>0 && o_GENM_PERSONA_JURIDICA.l_AERODROMO.Where(p => p.OACI == obj_OPERACION_DRP.OACI_ORIGEN).Count() == 0)
            {
                result["flag"] = false;
                result["message"] += "El OACI_ORIGEN no es valido, no coincide con los datos de registro. <br>";
            }
            if (obj_OPERACION_DRP.OACI_DESTINO.Length>0 && o_GENM_PERSONA_JURIDICA.l_AERODROMO.Where(p => p.OACI == obj_OPERACION_DRP.OACI_DESTINO).Count() == 0)
            {
                result["flag"] = false;
                result["message"] += "El OACI_DESTINO no es valido, no coincide con los datos de registro. <br>";
            }

            if ((obj_OPERACION_DRP.PASJ_PAG_DIR + obj_OPERACION_DRP.PASJ_CONEX + obj_OPERACION_DRP.PASJ_NO_PAG) != obj_OPERACION_DRP.TOT_PASJ)
            {
                result["flag"] = false;
                result["message"] += "El TOT_PASJ no es valido, no coincide con los datos indicados. <br>";
            }
            
            if((obj_OPERACION_DRP.CARGA_DIR+obj_OPERACION_DRP.CARGA_CONEX)!= obj_OPERACION_DRP.TOT_CARGA)
            {
                result["flag"] = false;
                result["message"] += "El TOT_CARGA no es valido, no coincide con los datos indicados. <br>";
            }
            if ((obj_OPERACION_DRP.CORREO_DIR + obj_OPERACION_DRP.CORREO_CONEX) != obj_OPERACION_DRP.TOT_CORREO)
            {
                result["flag"] = false;
                result["message"] += "El TOT_CORREO no es valido, no coincide con los datos indicados. <br>";
            }
            if (obj_OPERACION_DRP.CAP_ASIEN==0)
            {
                if (obj_OPERACION_DRP.CAP_ASIEN != obj_OPERACION_DRP.FAC_OCU_PASJ)
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_PASJ no es valido, no coincide con los datos indicados. <br>";
                }
            }
            else
            {
                if (DataUtil.ObjectToDecimal_RoundPlace(((double)obj_OPERACION_DRP.TOT_PASJ / (double)obj_OPERACION_DRP.CAP_ASIEN), 3) != DataUtil.ObjectToDecimal_RoundPlace(obj_OPERACION_DRP.FAC_OCU_PASJ, 3))
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_PASJ no es valido, no coincide con los datos indicados. <br>";
                }
            }
            if (obj_OPERACION_DRP.CAP_CARGA == 0)
            {
                if (obj_OPERACION_DRP.CAP_CARGA != obj_OPERACION_DRP.FAC_OCU_CARGA)
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_CARGA no es valido, no coincide con los datos indicados. <br>";
                }
            }
            else
            {
                if (DataUtil.ObjectToDecimal_RoundPlace((obj_OPERACION_DRP.TOT_CARGA + obj_OPERACION_DRP.TOT_CORREO) / obj_OPERACION_DRP.CAP_CARGA, 3) != DataUtil.ObjectToDecimal_RoundPlace(obj_OPERACION_DRP.FAC_OCU_CARGA, 3))
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_CARGA no es valido, no coincide con los datos indicados. <br>";
                }
            }
            
            return result;
        }

        private Dictionary<string, object> ValidaRegistroOperacion_NAC_NO_REG(T_GENM_OPERACION_VUELO_DRP obj_OPERACION_DRP, DateTime FEC_REGIS, int TIPO_FORMATO, int ID_PERSONA_JURIDICA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string XPERSONAJURIDICA = CShrapEncryption.EncryptString(ID_PERSONA_JURIDICA.ToString(), VariablesWeb.AuthKey);
            string XFORMATO = "N";

            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().PRD_DOWNLOAD_FORMAT_OPERACION(XPERSONAJURIDICA, XFORMATO);

            result["flag"] = true;
            result["message"] = "";

            if (obj_OPERACION_DRP.ID_PERSONA_JURIDICA != ID_PERSONA_JURIDICA)
            {
                result["flag"] = false;
                result["message"] += "El ID_EMPRESA no coincide con lo indicado en el nombre del formato. <br>";
            }

            if (obj_OPERACION_DRP.FEC_OPERACION.Month != FEC_REGIS.Month || obj_OPERACION_DRP.FEC_OPERACION.Year != FEC_REGIS.Year)
            {
                result["flag"] = false;
                result["message"] += "La FEC_OPERACION no es valida, no coincide con los datos de registro. <br>";
            }

            if (obj_OPERACION_DRP.OACI_ORIGEN.Length > 0 && o_GENM_PERSONA_JURIDICA.l_AERODROMO.Where(p => p.OACI == obj_OPERACION_DRP.OACI_ORIGEN).Count() == 0)
            {
                result["flag"] = false;
                result["message"] += "El OACI_ORIGEN no es valido, no coincide con los datos de registro. <br>";
            }
            if (obj_OPERACION_DRP.OACI_DESTINO.Length > 0 && o_GENM_PERSONA_JURIDICA.l_AERODROMO.Where(p => p.OACI == obj_OPERACION_DRP.OACI_DESTINO).Count() == 0)
            {
                result["flag"] = false;
                result["message"] += "El OACI_DESTINO no es valido, no coincide con los datos de registro. <br>";
            }

            if ((obj_OPERACION_DRP.PASJ_PAG_DIR + obj_OPERACION_DRP.PASJ_CONEX + obj_OPERACION_DRP.PASJ_NO_PAG) != obj_OPERACION_DRP.TOT_PASJ)
            {
                result["flag"] = false;
                result["message"] += "El TOT_PASJ no es valido, no coincide con los datos indicados. <br>";
            }

            if ((obj_OPERACION_DRP.CARGA_DIR + obj_OPERACION_DRP.CARGA_CONEX) != obj_OPERACION_DRP.TOT_CARGA)
            {
                result["flag"] = false;
                result["message"] += "El TOT_CARGA no es valido, no coincide con los datos indicados. <br>";
            }
            if ((obj_OPERACION_DRP.CORREO_DIR + obj_OPERACION_DRP.CORREO_CONEX) != obj_OPERACION_DRP.TOT_CORREO)
            {
                result["flag"] = false;
                result["message"] += "El TOT_CORREO no es valido, no coincide con los datos indicados. <br>";
            }
            if (obj_OPERACION_DRP.CAP_ASIEN == 0)
            {
                if (obj_OPERACION_DRP.CAP_ASIEN != obj_OPERACION_DRP.FAC_OCU_PASJ)
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_PASJ no es valido, no coincide con los datos indicados. <br>";
                }
            }
            else
            {
                if (DataUtil.ObjectToDecimal_RoundPlace(((double)obj_OPERACION_DRP.TOT_PASJ / (double)obj_OPERACION_DRP.CAP_ASIEN), 3) != DataUtil.ObjectToDecimal_RoundPlace(obj_OPERACION_DRP.FAC_OCU_PASJ, 3))
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_PASJ no es valido, no coincide con los datos indicados. <br>";
                }
            }
            if (obj_OPERACION_DRP.CAP_CARGA == 0)
            {
                if (obj_OPERACION_DRP.CAP_CARGA != obj_OPERACION_DRP.FAC_OCU_CARGA)
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_CARGA no es valido, no coincide con los datos indicados. <br>";
                }
            }
            else
            {
                if (DataUtil.ObjectToDecimal_RoundPlace((obj_OPERACION_DRP.TOT_CARGA + obj_OPERACION_DRP.TOT_CORREO) / obj_OPERACION_DRP.CAP_CARGA, 3) != DataUtil.ObjectToDecimal_RoundPlace(obj_OPERACION_DRP.FAC_OCU_CARGA, 3))
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_CARGA no es valido, no coincide con los datos indicados. <br>";
                }
            }

            return result;
        }

        private Dictionary<string, object> ValidaRegistroOperacionVuelo_Turistico(T_GENM_OPERACION_VUELO_DRP obj_OPERACION_DRP, DateTime FEC_REGIS, int TIPO_FORMATO, int ID_PERSONA_JURIDICA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string XPERSONAJURIDICA = CShrapEncryption.EncryptString(ID_PERSONA_JURIDICA.ToString(), VariablesWeb.AuthKey);

            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().PRD_DOWNLOAD_FORMAT_OPERACION(XPERSONAJURIDICA, "N");

            result["flag"] = true;
            result["message"] = "";

            if(obj_OPERACION_DRP.ID_PERSONA_JURIDICA != ID_PERSONA_JURIDICA)
            {
                result["flag"] = false;
                result["message"] += "El ID_EMPRESA no coincide con lo indicado en el nombre del formato. <br>";
            }

            if (obj_OPERACION_DRP.FEC_OPERACION.Month != FEC_REGIS.Month || obj_OPERACION_DRP.FEC_OPERACION.Year != FEC_REGIS.Year)
            {
                result["flag"] = false;
                result["message"] += "La FEC_OPERACION no es valida, no coincide con los datos de registro. <br>";
            }
            if (o_GENM_PERSONA_JURIDICA.l_AERODROMO.Where(p => p.OACI == obj_OPERACION_DRP.OACI_ORIGEN).Count() == 0)
            {
                result["flag"] = false;
                result["message"] += "El OACI_ORIGEN no es valido, no coincide con los datos de registro. <br>";
            }
            if (o_GENM_PERSONA_JURIDICA.l_AERODROMO.Where(p => p.OACI == obj_OPERACION_DRP.OACI_DESTINO).Count() == 0)
            {
                result["flag"] = false;
                result["message"] += "El OACI_DESTINO no es valido, no coincide con los datos de registro. <br>";
            }

            if (obj_OPERACION_DRP.CAP_ASIEN == 0)
            {
                if (obj_OPERACION_DRP.CAP_ASIEN != obj_OPERACION_DRP.FAC_OCU_PASJ)
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_PASJ no es valido, no coincide con los datos indicados. <br>";
                }
            }
            else
            {
                if (DataUtil.ObjectToDecimal_RoundPlace(((double)obj_OPERACION_DRP.TOT_PASJ / (double)obj_OPERACION_DRP.CAP_ASIEN), 3) != DataUtil.ObjectToDecimal_RoundPlace(obj_OPERACION_DRP.FAC_OCU_PASJ, 3))
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_PASJ no es valido, no coincide con los datos indicados. <br>";
                }
            }
            
            return result;
        }

        private Dictionary<string, object> ValidaRegistroOperacionVuelo_Deportivo(T_GENM_OPERACION_VUELO_DRP obj_OPERACION_DRP, DateTime FEC_REGIS, int TIPO_FORMATO, int ID_PERSONA_JURIDICA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string XPERSONAJURIDICA = CShrapEncryption.EncryptString(ID_PERSONA_JURIDICA.ToString(), VariablesWeb.AuthKey);

            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().PRD_DOWNLOAD_FORMAT_OPERACION(XPERSONAJURIDICA, "N");

            result["flag"] = true;
            result["message"] = "";

            if (obj_OPERACION_DRP.ID_PERSONA_JURIDICA != ID_PERSONA_JURIDICA)
            {
                result["flag"] = false;
                result["message"] += "El ID_EMPRESA no coincide con lo indicado en el nombre del formato. <br>";
            }

            if (obj_OPERACION_DRP.FEC_OPERACION.Month != FEC_REGIS.Month || obj_OPERACION_DRP.FEC_OPERACION.Year != FEC_REGIS.Year)
            {
                result["flag"] = false;
                result["message"] += "La FEC_OPERACION no es valida, no coincide con los datos de registro. <br>";
            }
            if (obj_OPERACION_DRP.OACI_ORIGEN.Length>0 && o_GENM_PERSONA_JURIDICA.l_AERODROMO.Where(p => p.OACI == obj_OPERACION_DRP.OACI_ORIGEN).Count() == 0)
            {
                result["flag"] = false;
                result["message"] += "El OACI_ORIGEN no es valido, no coincide con los datos de registro. <br>";
            }
            if (obj_OPERACION_DRP.OACI_DESTINO.Length > 0 && o_GENM_PERSONA_JURIDICA.l_AERODROMO.Where(p => p.OACI == obj_OPERACION_DRP.OACI_DESTINO).Count() == 0)
            {
                result["flag"] = false;
                result["message"] += "El OACI_DESTINO no es valido, no coincide con los datos de registro. <br>";
            }

            if (obj_OPERACION_DRP.CAP_ASIEN == 0)
            {
                if (obj_OPERACION_DRP.CAP_ASIEN != obj_OPERACION_DRP.FAC_OCU_PASJ)
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_PASJ no es valido, no coincide con los datos indicados. <br>";
                }
            }
            else
            {
                if (DataUtil.ObjectToDecimal_RoundPlace(((double)obj_OPERACION_DRP.TOT_PASJ / (double)obj_OPERACION_DRP.CAP_ASIEN), 3) != DataUtil.ObjectToDecimal_RoundPlace(obj_OPERACION_DRP.FAC_OCU_PASJ, 3))
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_PASJ no es valido, no coincide con los datos indicados. <br>";
                }
            }

            return result;
        }

        private Dictionary<string, object> ValidaRegistroOperacionVuelo_EscuelaAviacion(T_GENM_OPERACION_VUELO_DRP obj_OPERACION_DRP, DateTime FEC_REGIS, int TIPO_FORMATO, int ID_PERSONA_JURIDICA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string XPERSONAJURIDICA = CShrapEncryption.EncryptString(ID_PERSONA_JURIDICA.ToString(), VariablesWeb.AuthKey);

            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().PRD_DOWNLOAD_FORMAT_OPERACION(XPERSONAJURIDICA, "N");

            result["flag"] = true;
            result["message"] = "";

            if (obj_OPERACION_DRP.ID_PERSONA_JURIDICA != ID_PERSONA_JURIDICA)
            {
                result["flag"] = false;
                result["message"] += "El ID_EMPRESA no coincide con lo indicado en el nombre del formato. <br>";
            }

            if (obj_OPERACION_DRP.FEC_OPERACION.Month != FEC_REGIS.Month || obj_OPERACION_DRP.FEC_OPERACION.Year != FEC_REGIS.Year)
            {
                result["flag"] = false;
                result["message"] += "La FEC_OPERACION no es valida, no coincide con los datos de registro. <br>";
            }
            if (obj_OPERACION_DRP.OACI_ORIGEN.Length> 0 && o_GENM_PERSONA_JURIDICA.l_AERODROMO.Where(p => p.OACI == obj_OPERACION_DRP.OACI_ORIGEN).Count() == 0)
            {
                result["flag"] = false;
                result["message"] += "El OACI_ORIGEN no es valido, no coincide con los datos de registro. <br>";
            }
            if (obj_OPERACION_DRP.OACI_DESTINO.Length > 0 && o_GENM_PERSONA_JURIDICA.l_AERODROMO.Where(p => p.OACI == obj_OPERACION_DRP.OACI_DESTINO).Count() == 0)
            {
                result["flag"] = false;
                result["message"] += "El OACI_DESTINO no es valido, no coincide con los datos de registro. <br>";
            }
            return result;
        }

        private Dictionary<string, object> ValidaRegistroOperacionVuelo_Helicoptero(T_GENM_OPERACION_VUELO_DRP obj_OPERACION_DRP, DateTime FEC_REGIS, int TIPO_FORMATO, int ID_PERSONA_JURIDICA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            result["flag"] = true;
            result["message"] = "";

            if(obj_OPERACION_DRP.ID_PERSONA_JURIDICA != ID_PERSONA_JURIDICA)
            {
                result["flag"] = false;
                result["message"] += "El ID_EMPRESA no coincide con lo indicado en el nombre del formato. <br>";
            }

            if (obj_OPERACION_DRP.FEC_OPERACION.Month != FEC_REGIS.Month || obj_OPERACION_DRP.FEC_OPERACION.Year != FEC_REGIS.Year)
            {
                result["flag"] = false;
                result["message"] += "La FEC_OPERACION no es valida, no coincide con los datos de registro. <br>";
            }

            return result;
        }

        private Dictionary<string, object> ValidaRegistroOperacionVuelo_INTERNACIONAL(T_GENM_OPERACION_VUELO_DRP obj_OPERACION_DRP, DateTime FEC_REGIS, int TIPO_FORMATO, int ID_PERSONA_JURIDICA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string XPERSONAJURIDICA = CShrapEncryption.EncryptString(ID_PERSONA_JURIDICA.ToString(), VariablesWeb.AuthKey);

            result["flag"] = true;
            result["message"] = "";
            
            if (obj_OPERACION_DRP.ID_PERSONA_JURIDICA != ID_PERSONA_JURIDICA)
            {
                result["flag"] = false;
                result["message"] += "El ID_EMPRESA no coincide con lo indicado en el nombre del formato. <br>";
            }

            if (obj_OPERACION_DRP.FEC_OPERACION.Month != FEC_REGIS.Month || obj_OPERACION_DRP.FEC_OPERACION.Year != FEC_REGIS.Year)
            {
                result["flag"] = false;
                result["message"] += "La FEC_OPERACION no es valida, no coincide con los datos de registro. <br>";
            }
            
            if ((obj_OPERACION_DRP.PASJ_PAG_DIR + obj_OPERACION_DRP.PASJ_CONEX + obj_OPERACION_DRP.PASJ_NO_PAG + obj_OPERACION_DRP.PASJ_TRANSITO) != obj_OPERACION_DRP.TOT_PASJ)
            {
                result["flag"] = false;
                result["message"] += "El TOT_PASJ no es valido, no coincide con los datos indicados. <br>";
            }

            if ((obj_OPERACION_DRP.CARGA_DIR + obj_OPERACION_DRP.CARGA_CONEX) != obj_OPERACION_DRP.TOT_CARGA)
            {
                result["flag"] = false;
                result["message"] += "El TOT_CARGA no es valido, no coincide con los datos indicados. <br>";
            }
            if ((obj_OPERACION_DRP.CORREO_DIR + obj_OPERACION_DRP.CORREO_CONEX) != obj_OPERACION_DRP.TOT_CORREO)
            {
                result["flag"] = false;
                result["message"] += "El TOT_CORREO no es valido, no coincide con los datos indicados. <br>";
            }
            if (obj_OPERACION_DRP.CAP_ASIEN == 0)
            {
                if (obj_OPERACION_DRP.CAP_ASIEN != obj_OPERACION_DRP.FAC_OCU_PASJ)
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_PASJ no es valido, no coincide con los datos indicados. <br>";
                }
            }
            else
            {
                if (DataUtil.ObjectToDecimal_RoundPlace(((double)obj_OPERACION_DRP.TOT_PASJ / (double)obj_OPERACION_DRP.CAP_ASIEN), 3) != DataUtil.ObjectToDecimal_RoundPlace(obj_OPERACION_DRP.FAC_OCU_PASJ, 3))
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_PASJ no es valido, no coincide con los datos indicados. <br>";
                }
            }
            if (obj_OPERACION_DRP.CAP_CARGA == 0)
            {
                if (obj_OPERACION_DRP.CAP_CARGA != obj_OPERACION_DRP.FAC_OCU_CARGA)
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_CARGA no es valido, no coincide con los datos indicados. <br>";
                }
            }
            else
            {
                if (DataUtil.ObjectToDecimal_RoundPlace((obj_OPERACION_DRP.TOT_CARGA + obj_OPERACION_DRP.TOT_CORREO) / obj_OPERACION_DRP.CAP_CARGA, 3) != DataUtil.ObjectToDecimal_RoundPlace(obj_OPERACION_DRP.FAC_OCU_CARGA, 3))
                {
                    result["flag"] = false;
                    result["message"] += "El FAC_OCU_CARGA no es valido, no coincide con los datos indicados. <br>";
                }
            }

            return result;
        }

        private int ExtraerHora(string HORA)
        {
            try
            {
                var cnt = HORA.Split(':').Count();

                if (cnt == 2)
                {
                    return Convert.ToInt32(HORA.Split(':')[0]);
                }

                DateTime FECHA;

                if (DateTime.TryParse(HORA, out FECHA))
                {
                    var dias = (FECHA.Year == 1899) ? 0 : FECHA.Day;

                    return (24 * dias) + FECHA.Hour;
                }

                throw new FormatoHoraException(HORA);
            }
            catch (Exception)
            {
                throw new FormatoHoraException(HORA);
            }
        }

        private int ExtraerMin(string HORA)
        {
            try
            {
                var cnt = HORA.Split(':').Count();

                if (cnt == 2)
                {
                    int MIN = Convert.ToInt32(HORA.Split(':')[1]);

                    if (MIN > 59) throw new FormatoHoraException(HORA);

                    return MIN;
                }

                DateTime FECHA;

                if (DateTime.TryParse(HORA, out FECHA))
                {
                    return FECHA.Minute;
                }

                throw new FormatoHoraException(HORA);
            }
            catch (Exception)
            {
                throw new FormatoHoraException(HORA);
            }
        }

        [UserSystem]
        public bool BorrarDocumento(string RutaDocumento)
        {
            try
            {
                System.IO.File.Delete(RutaDocumento);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [UserSystem]
        private bool GuardarDocumento(HttpPostedFileBase Archivo, DateTime FEC_REG, int ID_FORMATO_OPERACION, int _ID_PERSONA_JURIDICA, out string message, out string NombreDocumento)
        {
            try
            {
                if (!Archivo.ContentType.Equals("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"))
                {
                    message = "El formato del documento es incorrecto";
                    NombreDocumento = "";
                    return false;
                }


                string ID_PERSONA_JURIDICA = _ID_PERSONA_JURIDICA.ToString();
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CapetaOperacionesDRP"];
                string RutaDocumento = @"\\" + server
                    + @"\" + carpeta
                    + @"\" + ID_PERSONA_JURIDICA;

                if (!System.IO.Directory.Exists(RutaDocumento))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumento);
                }

                string extension = Path.GetExtension(Archivo.FileName);

                RutaDocumento = RutaDocumento + @"\" +FEC_REG.ToString("ddMMyyyy")+ "_"+ID_FORMATO_OPERACION.ToString()+"_"+Variables.FechaHoy.ToString("ddMMyyyyHHmmss")+ extension;

                Archivo.SaveAs(RutaDocumento);

                message = RutaDocumento;
                NombreDocumento = FEC_REG.ToString("ddMMyyyy") + "_" + ID_FORMATO_OPERACION.ToString() + "_" + Variables.FechaHoy.ToString("ddMMyyyyHHmmss") + extension;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                NombreDocumento = "";
            }

            return false;
        }


        public class CabeceraExption : Exception
        {
            public CabeceraExption(string ERROR)
                : base(ERROR)
            {

            }
        }

        public class ColumnasDimensionExption : Exception
        {
            public ColumnasDimensionExption(string ERROR)
                : base(ERROR)
            {

            }
        }

        /*
        public class NumeroColumnasException : Exception
        {
            public NumeroColumnasException() { }
        }

        public class NumeroFilasException : Exception
        {
            public NumeroFilasException() { }
        }
        */

        [UserSystemAttribute]
        public ActionResult OperacionVueloFast()
        {
            T_GENM_OPERACION_VUELO_DRP o_GENM_OPERACION_VUELO_DRP = new T_GENM_OPERACION_VUELO_DRP();
            o_GENM_OPERACION_VUELO_DRP.l_MAE_FORMATO_OPERACION = new T_MAE_FORMATO_OPERACION_LN().PRD_PAG_FORMATO_OPERA_DRP("", 1, 99).OrderBy(P => P.ID_FORMATO_OPERACION).ToList();
            o_GENM_OPERACION_VUELO_DRP.l_GENM_FILE_OPERA_VUELO_DRP = new T_GENM_FILE_OPERA_VUELO_DRP_LN().prd_select_Load_History();
           return View(o_GENM_OPERACION_VUELO_DRP);
        }

        [UserSystemAttribute]
        public ActionResult HistorialCarga()
        {
            T_GENM_OPERACION_VUELO_DRP objReporte = new T_GENM_OPERACION_VUELO_DRP();
            objReporte = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_MSELECT_HISTORIAL_CARGA();

            return PartialView(objReporte);
        }

        [UserSystemAttribute]
        public JsonResult ListarHistorialCarga(string XPERSONA_JURIDICA, string XID_TIPO_FORMATO, string XANO, string XMES, int page = 0, int pageSize = 10)
        {

            XPERSONA_JURIDICA = DataUtil.NullString(XPERSONA_JURIDICA).Length > 0 ? XPERSONA_JURIDICA : CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
            XID_TIPO_FORMATO = DataUtil.NullString(XID_TIPO_FORMATO).Length > 0 ? XID_TIPO_FORMATO : CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
            XANO = DataUtil.NullString(XANO).Length > 0 ? XANO : CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
            XMES = DataUtil.NullString(XMES).Length > 0 ? XMES : CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);

            List<T_GENM_OPERACION_VUELO_DRP> l_GENM_OPERACION_VUELO_DRP = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_PAGINA_HISTORIAL_CARGA(XPERSONA_JURIDICA,XID_TIPO_FORMATO,XANO,XMES, page, pageSize);

            pageSize = l_GENM_OPERACION_VUELO_DRP.Count == 0 ? 0 : l_GENM_OPERACION_VUELO_DRP[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_OPERACION_VUELO_DRP }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult RemoveOperacion(string XID_FILE_OPERACION)
        {

            bool valido = false;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            T_GENM_FILE_OPERA_VUELO_DRP objFile = null;

                try
                {
                    objFile = new T_GENM_FILE_OPERA_VUELO_DRP();
                    objFile.XID_FILE_OPERACION = XID_FILE_OPERACION;
                    objFile.FEC_ACT = Variables.FechaHoy;
                    objFile.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objFile.FLG_ESTADO = true;
                    result = new T_GENM_OPERACION_VUELO_DRP_LN().PRD_REMOVE_OPERACION_DRP(objFile);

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
                        valido = !valido;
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
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
