using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_RPT_SUCESO_CIAA_DA : BaseConexion
    {        
        public BEReporteSucesoCIAA prd_rpt_filtro()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SUCESO_CIAA.prd_rpt_filtro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Operacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Peso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Clasificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Categoria", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEReporteSucesoCIAA o_Genm_Reporte = new BEReporteSucesoCIAA();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    /*l_Ano.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = 0,
                                DESCRIPCION = "TODOS"
                            }
                        );*/
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ano.Add(o_Ano);
                    }
                    
                    List<T_MAE_FASE_VUELO_SUCESO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO_SUCESO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_FASE_VUELO_SUCESO o_Fase_Vuelo = new T_MAE_FASE_VUELO_SUCESO();
                        o_Fase_Vuelo.ID_FASE_VUELO_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO_SUCESO"]);
                        o_Fase_Vuelo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }

                    List<T_MAE_TIPO_OPERACION_SUCESO> l_Tipo_Operacion = new List<T_MAE_TIPO_OPERACION_SUCESO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_OPERACION_SUCESO o_Tipo_Operacion = new T_MAE_TIPO_OPERACION_SUCESO();
                        o_Tipo_Operacion.ID_TIPO_OPERACION_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_OPERACION_SUCESO"]);
                        o_Tipo_Operacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Operacion.Add(o_Tipo_Operacion);
                    }

                    List<string> l_Peso_Aeronave = new List<string>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Peso_Aeronave.Add(DataUtil.ObjectToStringTryParse(dr["PESO_AERONAVE_CALCULADO"]));
                    }

                    List<T_GENM_DEPARTAMENTO> l_Departamento = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = DataUtil.ObjectToStringTryParse(dr["ID_DEPARTAMENTO"]);
                        o_Departamento.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DEPARTAMENTO"]);
                        l_Departamento.Add(o_Departamento);
                    }

                    List<T_MAE_MES> l_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Mes.Add(o_Mes);
                    }

                    List<T_MAE_CLASIFICACION_SUCESO> l_Clasificacion = new List<T_MAE_CLASIFICACION_SUCESO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_CLASIFICACION_SUCESO o_Clasificacion = new T_MAE_CLASIFICACION_SUCESO();
                        o_Clasificacion.ID_CLASIFICACION_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_CLASIFICACION_SUCESO"]);
                        o_Clasificacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Clasificacion.Add(o_Clasificacion);
                    }

                    List<T_MAE_CATEGORIA_SUCESO> l_Categoria = new List<T_MAE_CATEGORIA_SUCESO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_CATEGORIA_SUCESO o_Categoria = new T_MAE_CATEGORIA_SUCESO();
                        o_Categoria.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO"]);
                        o_Categoria.GRUPO = DataUtil.ObjectToStringTryParse(dr["GRUPO"]);
                        o_Categoria.ADREP = DataUtil.ObjectToStringTryParse(dr["ADREP"]);
                        o_Categoria.CATEGORIA_SNS = DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SNS"]);
                        o_Categoria.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Categoria.Add(o_Categoria);
                    }

                    o_Genm_Reporte.l_T_Mae_Ano = l_Ano;
                    o_Genm_Reporte.l_T_Mae_Fase_Vuelo_Suceso = l_Fase_Vuelo;
                    o_Genm_Reporte.l_T_Mae_Tipo_Operacion_Suceso = l_Tipo_Operacion;
                    o_Genm_Reporte.l_Peso_Aeronave_Ciaa = l_Peso_Aeronave;
                    o_Genm_Reporte.l_T_Genm_Departamento = l_Departamento;
                    o_Genm_Reporte.l_T_Mae_Mes = l_Mes;
                    o_Genm_Reporte.l_T_Mae_Clasificacion_Suceso = l_Clasificacion;
                    o_Genm_Reporte.l_T_Mae_Categoria_Suceso = l_Categoria;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEReporteSucesoCIAA prd_rpt_dashboard_one(string Id_Ano, string Id_Fase_Vuelo, string Id_Tipo_Operacion, string Id_Peso_Aeronave, string Id_Departamento, string Id_Mes, string Id_Clasificacion, string Id_Categoria)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SUCESO_CIAA.prd_rpt_dashboard_one", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano.Equals(string.Empty) ? "0" : Id_Ano;
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Fase_Vuelo.Equals(string.Empty) ? "0" : Id_Fase_Vuelo;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion.Equals(string.Empty) ? "0" : Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Id_Peso_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Peso_Aeronave.Equals(string.Empty) ? "0" : Id_Peso_Aeronave;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Departamento.Equals(string.Empty) ? "0" : Id_Departamento;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes.Equals(string.Empty) ? "0" : Id_Mes;
                    cmd.Parameters.Add("In_Id_Clasificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Clasificacion.Equals(string.Empty) ? "0" : Id_Clasificacion;
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Categoria.Equals(string.Empty) ? "0" : Id_Categoria;
                    cmd.Parameters.Add("Out_Cur_Fatalidades", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Peso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Operacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mapa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Peso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Operacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Clasificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Ano_Accidente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Mes_Accidente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Cat_Accidente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Suceso_G3", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mapa_Accidente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Mes_Accidente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Cat_Accidente_2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Lista_Cat_Accidente_3", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEReporteSucesoCIAA o_Genm_Reporte = new BEReporteSucesoCIAA();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<string> l_Anio_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Anio_1.Add(DataUtil.ObjectToStringTryParse(dr["ANIO"]));
                    }

                    List<string> l_Fatalaidad_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Fatalaidad_1.Add(DataUtil.ObjectToStringTryParse(dr["TOTAL_FATALIDADES"]));
                    }

                    List<string> l_Accidente_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Accidente_1.Add(DataUtil.ObjectToStringTryParse(dr["TOTAL_ACCIDENTES"]));
                    }

                    List<string> l_Accidente_Fatal_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_Accidente_Fatal_1.Add(DataUtil.ObjectToStringTryParse(dr["ACCIDENTE_FATAL"]));
                    }

                    List<string> l_Fase_Vuelo_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Fase_Vuelo_1.Add('"' + DataUtil.ObjectToStringTryParse(dr["FASE_VUELO_SUCESO"]) + '"');
                    }
                    
                    List<string> l_Total_Fase_Vuelo_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_Total_Fase_Vuelo_1.Add(DataUtil.ObjectToStringTryParse(dr["TOTAL_FASE_VUELO"]));
                    }

                    List<T_MAE_FASE_VUELO_SUCESO> l_Fase_Vuelo_Cantidad = new List<T_MAE_FASE_VUELO_SUCESO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_FASE_VUELO_SUCESO o_Fase = new T_MAE_FASE_VUELO_SUCESO();
                        o_Fase.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["FASE_VUELO_SUCESO"]);
                        o_Fase.TotalVirtual = DataUtil.ObjectToIntTryParse(dr["TOTAL_FASE_VUELO"]);
                        l_Fase_Vuelo_Cantidad.Add(o_Fase);
                    }

                    List<string> l_Peso_Aeronave_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Peso_Aeronave_1.Add('"' + DataUtil.ObjectToStringTryParse(dr["PESO_AERONAVE_CALCULADO"]) + '"');
                    }
                    
                    List<string> l_Total_Peso_Aeronave_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Total_Peso_Aeronave_1.Add(DataUtil.ObjectToStringTryParse(dr["TOTAL_PESO_AERONAVE"]));
                    }

                    List<string> l_Peso_Cantidad = new List<string>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        l_Peso_Cantidad.Add(DataUtil.ObjectToStringTryParse(dr["PESO_AERONAVE_CALCULADO"]) + '^' + DataUtil.ObjectToStringTryParse(dr["TOTAL_PESO_AERONAVE"]));
                    }

                    List<string> l_Tipo_Operacion_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Tipo_Operacion_1.Add('"' + DataUtil.ObjectToStringTryParse(dr["TIPO_OPERACION_SUCESO"]) + '"');
                    }

                    List<string> l_Total_Tipo_Operacion_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Total_Tipo_Operacion_1.Add(DataUtil.ObjectToStringTryParse(dr["TOTAL_TIPO_OPERACION"]));
                    }

                    List<string> l_Operacion_Cantidad = new List<string>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        l_Operacion_Cantidad.Add(DataUtil.ObjectToStringTryParse(dr["TIPO_OPERACION_SUCESO"]) + '^' + DataUtil.ObjectToStringTryParse(dr["TOTAL_TIPO_OPERACION"]));
                    }

                    List<T_GENM_MAPA_PERU> l_Mapa_Peru = new List<T_GENM_MAPA_PERU>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_MAPA_PERU o_Mapa_Peru = new T_GENM_MAPA_PERU();
                        o_Mapa_Peru.CODIGO = DataUtil.ObjectToStringTryParse(dr["ID_DEPARTAMENTO"]);
                        o_Mapa_Peru.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                        o_Mapa_Peru.TEXT_X = DataUtil.ObjectToIntTryParse(dr["TEXT_X"]);
                        o_Mapa_Peru.TEXT_Y = DataUtil.ObjectToIntTryParse(dr["TEXT_Y"]);
                        o_Mapa_Peru.NOMBRE_PATH = DataUtil.ObjectToStringTryParse(dr["NOMBRE_PATH"]);
                        o_Mapa_Peru.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["TOTAL_DEPARTAMENTO"]);
                        o_Mapa_Peru.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        o_Mapa_Peru.HOVECOLOR = DataUtil.ObjectToStringTryParse(dr["HOVECOLOR"]);
                        o_Mapa_Peru.SELECTEDCOLOR = DataUtil.ObjectToStringTryParse(dr["SELECTEDCOLOR"]);
                        l_Mapa_Peru.Add(o_Mapa_Peru);
                    }

                    List<T_MAE_ANO> l_Anio = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_ANO o_Anio = new T_MAE_ANO();
                        o_Anio.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Anio.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Anio.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        l_Anio.Add(o_Anio);
                    }

                    List<T_MAE_FASE_VUELO_SUCESO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO_SUCESO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_FASE_VUELO_SUCESO o_Fase_Vuelo = new T_MAE_FASE_VUELO_SUCESO();
                        o_Fase_Vuelo.ID_FASE_VUELO_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO_SUCESO"]);
                        o_Fase_Vuelo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }

                    List<string> l_Peso = new List<string>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_Peso.Add(DataUtil.ObjectToStringTryParse(dr["PESO_AERONAVE_CALCULADO"]));
                    }
                    
                    List<T_MAE_TIPO_OPERACION_SUCESO> l_Operacion = new List<T_MAE_TIPO_OPERACION_SUCESO>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_MAE_TIPO_OPERACION_SUCESO o_Operacion = new T_MAE_TIPO_OPERACION_SUCESO();
                        o_Operacion.ID_TIPO_OPERACION_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_OPERACION_SUCESO"]);
                        o_Operacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Operacion.Add(o_Operacion);
                    }

                    List<T_GENM_SUCESO_AEREO> l_Suceso_Aereo = new List<T_GENM_SUCESO_AEREO>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_GENM_SUCESO_AEREO o_Suceso = new T_GENM_SUCESO_AEREO();
                        o_Suceso.ID_SUCESO_AEREO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_AEREO"]);
                        o_Suceso.ID_FASE_VUELO_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO_SUCESO"]);
                        o_Suceso.FASE_VUELO_SUCESO = DataUtil.ObjectToStringTryParse(dr["FASE_VUELO_SUCESO"]);
                        o_Suceso.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Suceso.DESC_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]);
                        o_Suceso.PESO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["PESO_AERONAVE_CALCULADO"]);
                        o_Suceso.ID_TIPO_OPERACION_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_OPERACION_SUCESO"]);
                        o_Suceso.TIPO_OPERACION_SUCESO = DataUtil.ObjectToStringTryParse(dr["TIPO_OPERACION_SUCESO"]);
                        o_Suceso.ID_CLASIFICACION_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_CLASIFICACION_SUCESO"]);
                        o_Suceso.CLASIFICACION_SUCESO = DataUtil.ObjectToStringTryParse(dr["CLASIFICACION_SUCESO"]);
                        o_Suceso.MESES = DataUtil.ObjectToIntTryParse(dr["MESES"]);
                        o_Suceso.CATEGORIA_SUCESO = DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO"]);
                        l_Suceso_Aereo.Add(o_Suceso);
                    }

                    List<T_MAE_CLASIFICACION_SUCESO> l_Clasificacion = new List<T_MAE_CLASIFICACION_SUCESO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_CLASIFICACION_SUCESO o_Clasificacion = new T_MAE_CLASIFICACION_SUCESO();
                        o_Clasificacion.ID_CLASIFICACION_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_CLASIFICACION_SUCESO"]);
                        o_Clasificacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["CLASIFICACION_SUCESO"]);
                        o_Clasificacion.CANTIDAD = DataUtil.ObjectToIntTryParse(dr["TOTAL_CLASIFICACION"]);
                        l_Clasificacion.Add(o_Clasificacion);
                    }

                    List<T_MAE_ANO> l_Anio_Accidente = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_MAE_ANO o_Anio = new T_MAE_ANO();
                        o_Anio.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Anio.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Anio.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        l_Anio_Accidente.Add(o_Anio);
                    }

                    List<T_MAE_MES> l_Mes_Accidente = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["MES"]);
                        l_Mes_Accidente.Add(o_Mes);
                    }

                    List<string> l_Mes_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        l_Mes_1.Add('"' + DataUtil.ObjectToStringTryParse(dr["MES"]) + '"');
                    }

                    List<string> l_Categoria = new List<string>();
                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        l_Categoria.Add(DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO_1"]));
                    }

                    List<string> l_Categoria_1 = new List<string>();
                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        l_Categoria_1.Add('"' + DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO_1"]) + '"');
                    }

                    List<T_GENM_SUCESO_AEREO> l_Suceso_Accidente = new List<T_GENM_SUCESO_AEREO>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
                    {
                        T_GENM_SUCESO_AEREO o_Suceso = new T_GENM_SUCESO_AEREO();
                        o_Suceso.ID_SUCESO_AEREO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_AEREO"]);
                        o_Suceso.ID_FASE_VUELO_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO_SUCESO"]);
                        o_Suceso.FASE_VUELO_SUCESO = DataUtil.ObjectToStringTryParse(dr["FASE_VUELO_SUCESO"]);
                        o_Suceso.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Suceso.DESC_ANO = DataUtil.ObjectToStringTryParse(dr["ANIO"]);
                        o_Suceso.PESO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["PESO_AERONAVE_CALCULADO"]);
                        o_Suceso.ID_TIPO_OPERACION_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_OPERACION_SUCESO"]);
                        o_Suceso.TIPO_OPERACION_SUCESO = DataUtil.ObjectToStringTryParse(dr["TIPO_OPERACION_SUCESO"]);
                        o_Suceso.ID_CLASIFICACION_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_CLASIFICACION_SUCESO"]);
                        o_Suceso.CLASIFICACION_SUCESO = DataUtil.ObjectToStringTryParse(dr["CLASIFICACION_SUCESO"]);
                        o_Suceso.MESES = DataUtil.ObjectToIntTryParse(dr["MESES"]);
                        o_Suceso.CATEGORIA_SUCESO = DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO"]);
                        o_Suceso.CATEGORIA_SUCESO_1 = DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO_1"]);
                        o_Suceso.CATEGORIA_SUCESO_2 = DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO_2"]);
                        o_Suceso.CATEGORIA_SUCESO_3 = DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO_3"]);
                        l_Suceso_Accidente.Add(o_Suceso);
                    }

                    List<T_GENM_MAPA_PERU> l_Mapa_Peru_Accidente = new List<T_GENM_MAPA_PERU>();
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GENM_MAPA_PERU o_Mapa_Peru = new T_GENM_MAPA_PERU();
                        o_Mapa_Peru.CODIGO = DataUtil.ObjectToStringTryParse(dr["ID_DEPARTAMENTO"]);
                        o_Mapa_Peru.NOMBRE = DataUtil.ObjectToStringTryParse(dr["NOMBRE"]);
                        o_Mapa_Peru.TEXT_X = DataUtil.ObjectToIntTryParse(dr["TEXT_X"]);
                        o_Mapa_Peru.TEXT_Y = DataUtil.ObjectToIntTryParse(dr["TEXT_Y"]);
                        o_Mapa_Peru.NOMBRE_PATH = DataUtil.ObjectToStringTryParse(dr["NOMBRE_PATH"]);
                        o_Mapa_Peru.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["TOTAL_DEPARTAMENTO"]);
                        o_Mapa_Peru.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        o_Mapa_Peru.HOVECOLOR = DataUtil.ObjectToStringTryParse(dr["HOVECOLOR"]);
                        o_Mapa_Peru.SELECTEDCOLOR = DataUtil.ObjectToStringTryParse(dr["SELECTEDCOLOR"]);
                        l_Mapa_Peru_Accidente.Add(o_Mapa_Peru);
                    }

                    List<T_MAE_CLASIFICACION_SUCESO> l_Clasificacion_Mes = new List<T_MAE_CLASIFICACION_SUCESO>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_MAE_CLASIFICACION_SUCESO o_Clasificacion = new T_MAE_CLASIFICACION_SUCESO();
                        o_Clasificacion.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Clasificacion.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Clasificacion.ACCIDENTE = DataUtil.ObjectToIntTryParse(dr["ACCIDENTE"]);
                        o_Clasificacion.INCIDENTE = DataUtil.ObjectToIntTryParse(dr["INCIDENTE"]);
                        o_Clasificacion.INCIDENTE_GRAVE = DataUtil.ObjectToIntTryParse(dr["INCIDENTE_GRAVE"]);
                        o_Clasificacion.CANTIDAD = DataUtil.ObjectToIntTryParse(dr["TOTAL"]);
                        l_Clasificacion_Mes.Add(o_Clasificacion);
                    }

                    List<string> l_Categoria_2 = new List<string>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        l_Categoria_2.Add(DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO_2"]));
                    }

                    List<string> l_Categoria_Desc_2 = new List<string>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        l_Categoria_Desc_2.Add('"' + DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO_2"]) + '"');
                    }

                    List<string> l_Categoria_3 = new List<string>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        l_Categoria_3.Add(DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO_3"]));
                    }

                    List<string> l_Categoria_Desc_3 = new List<string>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        l_Categoria_Desc_3.Add('"' + DataUtil.ObjectToStringTryParse(dr["CATEGORIA_SUCESO_3"]) + '"');
                    }

                    o_Genm_Reporte.DESC_ANIO = String.Join(",", l_Anio_1.ToArray());
                    o_Genm_Reporte.TOTAL_FATALIDADES = String.Join(",", l_Fatalaidad_1.ToArray());
                    o_Genm_Reporte.TOTAL_ACCIDENTES = String.Join(",", l_Accidente_1.ToArray());
                    o_Genm_Reporte.ACCIDENTE_FATAL = String.Join(",", l_Accidente_Fatal_1.ToArray());

                    o_Genm_Reporte.DESC_FASE_VUELO = String.Join(",", l_Fase_Vuelo_1.ToArray());
                    o_Genm_Reporte.TOTAL_FASE_VUELO = String.Join(",", l_Total_Fase_Vuelo_1.ToArray());
                    o_Genm_Reporte.l_T_Mae_Fase_Vuelo_Suceso = l_Fase_Vuelo_Cantidad;

                    o_Genm_Reporte.DESC_PESO_AERONAVE = String.Join(",", l_Peso_Aeronave_1.ToArray());
                    o_Genm_Reporte.TOTAL_PESO_AERONAVE = String.Join(",", l_Total_Peso_Aeronave_1.ToArray());

                    o_Genm_Reporte.DESC_TIPO_OPERACION = String.Join(",", l_Tipo_Operacion_1.ToArray());
                    o_Genm_Reporte.TOTAL_TIPO_OPERACION = String.Join(",", l_Total_Tipo_Operacion_1.ToArray());

                    o_Genm_Reporte.l_T_Genm_Mapa_Peru = l_Mapa_Peru;

                    o_Genm_Reporte.lista_T_Mae_Ano = l_Anio;
                    o_Genm_Reporte.lista_T_Mae_Fase_Vuelo_Suceso = l_Fase_Vuelo;
                    o_Genm_Reporte.l_Peso_Aeronave_Ciaa = l_Peso;
                    o_Genm_Reporte.l_Peso_Aeronave_Cantidad = l_Peso_Cantidad;
                    o_Genm_Reporte.l_T_Mae_Tipo_Operacion_Suceso = l_Operacion;
                    o_Genm_Reporte.l_Tipo_Operacion_Cantidad = l_Operacion_Cantidad;
                    o_Genm_Reporte.lista_T_Genm_Suceso_Aereo = l_Suceso_Aereo;

                    o_Genm_Reporte.l_T_Mae_Clasificacion_Suceso = l_Clasificacion;

                    o_Genm_Reporte.lista_T_Mae_Ano_Accidente = l_Anio_Accidente;
                    o_Genm_Reporte.lista_T_Mae_Mes_Accidente = l_Mes_Accidente;
                    o_Genm_Reporte.DESC_MES = String.Join(",", l_Mes_1.ToArray());
                    o_Genm_Reporte.l_Categoria_Suceso = l_Categoria;
                    o_Genm_Reporte.DESC_CATEGORIA_SUCESO = String.Join(",", l_Categoria_1.ToArray());
                    o_Genm_Reporte.lista_T_Genm_Suceso_Accidente = l_Suceso_Accidente;
                    o_Genm_Reporte.l_T_Genm_Mapa_Peru_Accidente = l_Mapa_Peru_Accidente;

                    o_Genm_Reporte.l_T_Mae_Clasificacion_Mes = l_Clasificacion_Mes;

                    o_Genm_Reporte.lista_Categoria_2 = l_Categoria_2;
                    o_Genm_Reporte.Desc_Categoria_2 = String.Join(",", l_Categoria_Desc_2.ToArray());

                    o_Genm_Reporte.lista_Categoria_3 = l_Categoria_3;
                    o_Genm_Reporte.Desc_Categoria_3 = String.Join(",", l_Categoria_Desc_3.ToArray());

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }


    }
}
