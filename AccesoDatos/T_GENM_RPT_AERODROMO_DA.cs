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
    public class T_GENM_RPT_AERODROMO_DA : BaseConexion
    {
        public List<T_GENM_RPT_AERODROMO> prd_select_rpt_aerodromo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_select_rpt_aerodromo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RPT_AERODROMO> l_t_Genm_Rpt_Aerodromo = new List<T_GENM_RPT_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RPT_AERODROMO o_MAE_TIPO_CONTRATO = new T_GENM_RPT_AERODROMO();
                        o_MAE_TIPO_CONTRATO.ID_RPT_AERODROMO = Convert.ToInt32(dr["ID_RPT_AERODROMO"].ToString().Trim());
                        o_MAE_TIPO_CONTRATO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_TIPO_CONTRATO.XID_RPT_AERODROMO = CShrapEncryption.EncryptString(dr["ID_RPT_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        l_t_Genm_Rpt_Aerodromo.Add(o_MAE_TIPO_CONTRATO);
                    }

                    cn.Close();
                    return l_t_Genm_Rpt_Aerodromo;

                }
            }
        }
        public BEReporteAerodromo prd_rpt_1(string Id_Ambito, string Id_Ano, int Id_Origen, string Id_Ciudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_rpt_1", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ambito;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Origen);
                    cmd.Parameters.Add("In_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Ciudad).ToUpper();
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEReporteAerodromo T_Genm_Reporte = new BEReporteAerodromo();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<BEReporteAerodromo> l_Rpt_Ano = new List<BEReporteAerodromo>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANO"]);
                        o_RpotAerodromo.CIUDAD = DataUtil.ObjectToStringTryParse(dr["CIUDAD"]);
                        o_RpotAerodromo.VUEL_REALI = DataUtil.ObjectToIntTryParse(dr["VUEL_REALI"]);
                        l_Rpt_Ano.Add(o_RpotAerodromo);
                    }

                    List<BEReporteAerodromo> l_Rpt_Ano_Mes = new List<BEReporteAerodromo>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANO"]);
                        o_RpotAerodromo.CIUDAD = DataUtil.ObjectToStringTryParse(dr["CIUDAD"]);
                        o_RpotAerodromo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_RpotAerodromo.VUEL_REALI = DataUtil.ObjectToIntTryParse(dr["VUEL_REALI"]);
                        l_Rpt_Ano_Mes.Add(o_RpotAerodromo);
                    }

                    T_Genm_Reporte.l_T_Rpt_Ano = l_Rpt_Ano;
                    T_Genm_Reporte.l_T_Rpt_Ano_Mes = l_Rpt_Ano_Mes;

                    cn.Close();
                    return T_Genm_Reporte;
                }
            }
        }
        public List<BEReporteAerodromo> prd_rpt_2(string Id_Ano, string Id_Tipo_Operacion, string Id_Ciudad, int Id_Ruta, int Id_Ambito, string Id_Departamento_Nac)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_rpt_2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(Id_Ciudad);
                    cmd.Parameters.Add("In_Id_Ruta", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ruta;
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ambito;
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(Id_Departamento_Nac);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_RpotAerodromo.PORCENTAJE_PASAJERO = DataUtil.ObjectToStringTryParse(dr["PORCENTAJE_PASAJERO"]);
                        o_RpotAerodromo.PORCENTAJE_VUELO = DataUtil.ObjectToStringTryParse(dr["PORCENTAJE_VUELO"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public BEReporteAerodromo prd_rpt_3(string Id_Ano, string Id_Tipo_Operacion, string Id_Ciudad, int Id_Ruta, int Id_Ambito, string Id_Departamento_Nac)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_rpt_3", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(Id_Ciudad);
                    cmd.Parameters.Add("In_Id_Ruta", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ruta;
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ambito;
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(Id_Departamento_Nac);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();

                    

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<BEReporteAerodromo> l_Operacion_Vuelo = new List<BEReporteAerodromo>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_Operacion_vuelo = new BEReporteAerodromo();
                        o_Operacion_vuelo.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Operacion_vuelo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Operacion_vuelo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Operacion_vuelo.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Operacion_vuelo.TOT_PASJ = DataUtil.ObjectToIntTryParse(dr["TOT_PASJ"]);
                        o_Operacion_vuelo.VUEL_REALI = DataUtil.ObjectToIntTryParse(dr["VUEL_REALI"]);
                        l_Operacion_Vuelo.Add(o_Operacion_vuelo);
                    }

                    List<T_MAE_MES> l_Mes = new List<T_MAE_MES>();
                    foreach(DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Mes.Add(o_Mes);
                    }

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ano.Add(o_Ano);
                    }

                    o_RpotAerodromo.l_T_Operacion_Vuelo = l_Operacion_Vuelo;
                    o_RpotAerodromo.l_T_Mae_Mes = l_Mes;
                    o_RpotAerodromo.l_T_Mae_Ano = l_Ano;

                    cn.Close();

                    return o_RpotAerodromo;
                }
            }
        }
        public List<BEReporteAerodromo> prd_export_rpt_1(string Id_Ano, int Id_Ambito, string Id_Tipo_Operacion, int Id_Ruta_Nac, string Id_Ciudad_Nac, string Id_Depart_Nac)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_export_rpt_1", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ambito;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Id_Ruta", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullStringUpper(Id_Ruta_Nac);
                    cmd.Parameters.Add("In_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad_Nac;
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(Id_Depart_Nac);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_RpotAerodromo.DESC_OPERACION = DataUtil.ObjectToStringTryParse(dr["DESC_OPERACION"]);
                        o_RpotAerodromo.XFEC_OPERACION = DataUtil.ObjectToStringTryParse(dr["FEC_OPERACION"]);
                        o_RpotAerodromo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_RpotAerodromo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_RpotAerodromo.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(dr["DESC_ORIGEN"]);
                        o_RpotAerodromo.DEPART_UBI_ORIGEN = DataUtil.ObjectToStringTryParse(dr["DEPART_UBI_ORIGEN"]);
                        o_RpotAerodromo.DESC_DESTINO = DataUtil.ObjectToStringTryParse(dr["DESC_DESTINO"]);
                        o_RpotAerodromo.DEPART_UBI_DESTINO = DataUtil.ObjectToStringTryParse(dr["DEPART_UBI_DESTINO"]);
                        o_RpotAerodromo.TOT_PASJ = DataUtil.ObjectToIntTryParse(dr["TOT_PASJ"]);
                        o_RpotAerodromo.TOT_CARGA = DataUtil.ObjectToDecimalTryParse(dr["TOT_CARGA"]);
                        o_RpotAerodromo.TOT_CORREO = DataUtil.ObjectToDecimalTryParse(dr["TOT_CORREO"]);
                        o_RpotAerodromo.VUEL_REALI = DataUtil.ObjectToIntTryParse(dr["VUEL_REALI"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public List<BEReporteAerodromo> prd_export_rpt_2(int Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_export_rpt_2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ano);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_RpotAerodromo.DESC_OPERACION = DataUtil.ObjectToStringTryParse(dr["DESC_OPERACION"]);
                        o_RpotAerodromo.XFEC_OPERACION = DataUtil.ObjectToStringTryParse(dr["FEC_OPERACION"]);
                        o_RpotAerodromo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_RpotAerodromo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_RpotAerodromo.OACI_ORIGEN = DataUtil.ObjectToStringTryParse(dr["OACI_ORIGEN"]);
                        o_RpotAerodromo.OACI_DESTINO = DataUtil.ObjectToStringTryParse(dr["OACI_DESTINO"]);
                        o_RpotAerodromo.PASJ_PAG_DIR = DataUtil.ObjectToIntTryParse(dr["PASJ_PAG_DIR"]);
                        o_RpotAerodromo.PASJ_CONEX = DataUtil.ObjectToIntTryParse(dr["PASJ_CONEX"]);
                        o_RpotAerodromo.PASJ_NO_PAG = DataUtil.ObjectToIntTryParse(dr["PASJ_NO_PAG"]);
                        o_RpotAerodromo.PASJ_TRANSITO = DataUtil.ObjectToIntTryParse(dr["PASJ_TRANSITO"]);
                        o_RpotAerodromo.TOT_PASJ = DataUtil.ObjectToIntTryParse(dr["TOT_PASJ"]);
                        o_RpotAerodromo.TOT_INFAN = DataUtil.ObjectToIntTryParse(dr["TOT_INFAN"]);
                        o_RpotAerodromo.CARGA_DIR = DataUtil.ObjectToDecimalTryParse(dr["CARGA_DIR"]);
                        o_RpotAerodromo.CARGA_CONEX = DataUtil.ObjectToDecimalTryParse(dr["CARGA_CONEX"]);
                        o_RpotAerodromo.TOT_CARGA = DataUtil.ObjectToDecimalTryParse(dr["TOT_CARGA"]);
                        o_RpotAerodromo.CORREO_DIR = DataUtil.ObjectToDecimalTryParse(dr["CORREO_DIR"]);
                        o_RpotAerodromo.CORREO_CONEX = DataUtil.ObjectToDecimalTryParse(dr["CORREO_CONEX"]);
                        o_RpotAerodromo.TOT_CORREO = DataUtil.ObjectToDecimalTryParse(dr["TOT_CORREO"]);
                        o_RpotAerodromo.VUEL_REALI = DataUtil.ObjectToIntTryParse(dr["VUEL_REALI"]);
                        o_RpotAerodromo.DISTANCIA = DataUtil.ObjectToDecimalTryParse(dr["DISTANCIA"]);
                        o_RpotAerodromo.CAP_ASIEN = DataUtil.ObjectToIntTryParse(dr["CAP_ASIEN"]);
                        o_RpotAerodromo.FAC_OCU_PASJ = DataUtil.ObjectToDecimalTryParse(dr["FAC_OCU_PASJ"]);
                        o_RpotAerodromo.CAP_CARGA = DataUtil.ObjectToDecimalTryParse(dr["CAP_CARGA"]);
                        o_RpotAerodromo.FAC_OCU_CARGA = DataUtil.ObjectToDecimalTryParse(dr["FAC_OCU_CARGA"]);
                        o_RpotAerodromo.NUM_VUELO = DataUtil.ObjectToStringTryParse(dr["NUM_VUELO"]);
                        o_RpotAerodromo.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_RpotAerodromo.FAB_AERONAVE = DataUtil.ObjectToStringTryParse(dr["FAB_AERONAVE"]);
                        o_RpotAerodromo.MOD_AERONAVE = DataUtil.ObjectToStringTryParse(dr["MOD_AERONAVE"]);
                        o_RpotAerodromo.ESTADO = DataUtil.ObjectToStringTryParse(dr["ESTADO"]);
                        o_RpotAerodromo.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public List<BEReporteAerodromo> prd_rpt_4()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_rpt_4", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_RpotAerodromo.ANIO_2018 = DataUtil.ObjectToStringTryParse(dr["ANIO_2018"]) == "0" ? null : DataUtil.ObjectToStringTryParse(dr["ANIO_2018"]);
                        o_RpotAerodromo.ANIO_2019 = DataUtil.ObjectToStringTryParse(dr["ANIO_2019"]) == "0" ? null : DataUtil.ObjectToStringTryParse(dr["ANIO_2019"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public List<BEReporteAerodromo> prd_rpt_5(string Id_Ano, int Id_Tipo_Operacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_rpt_5", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Operacion);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_RpotAerodromo.ANIO_2018 = DataUtil.ObjectToStringTryParse(dr["ANIO_2018"]) == "0" ? null : DataUtil.ObjectToStringTryParse(dr["ANIO_2018"]);
                        o_RpotAerodromo.ANIO_2019 = DataUtil.ObjectToStringTryParse(dr["ANIO_2019"]) == "0" ? null : DataUtil.ObjectToStringTryParse(dr["ANIO_2019"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public BEReporteAerodromo prd_rpt_filtro()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_rpt_filtro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ambito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEReporteAerodromo o_Genm_Reporte = new BEReporteAerodromo();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    l_Ano.Add(
                            new T_MAE_ANO()
                            {
                                ID_ANO = 0,
                                DESCRIPCION = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ano.Add(o_Ano);
                    }

                    List<T_MAE_PV_TIPO_AMBITO> l_Ambito = new List<T_MAE_PV_TIPO_AMBITO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_PV_TIPO_AMBITO o_Ambito = new T_MAE_PV_TIPO_AMBITO();
                        o_Ambito.ID_PV_TIPO_AMBITO = DataUtil.ObjectToIntTryParse(dr["ID_PV_TIPO_AMBITO"]);
                        o_Ambito.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);                        
                        l_Ambito.Add(o_Ambito);
                    }

                    o_Genm_Reporte.l_T_Mae_Ano = l_Ano;
                    o_Genm_Reporte.l_T_Mae_Tipo_Ambito = l_Ambito;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }
        public List<T_MAE_AERODROMO> prd_get_OACI(string Id_Ano, int Id_Tipo_Operacion, int Id_Departamento, int Id_Origen)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_get_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Operacion);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Departamento);
                    cmd.Parameters.Add("In_Id_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Origen);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_Genm_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.OACI = DataUtil.ObjectToStringTryParse(dr["OACI"]);                        
                        l_Genm_Aerodromo.Add(o_Aerodromo);
                    }

                    cn.Close();
                    return l_Genm_Aerodromo;
                }
            }
        }
        public List<BEReporteAerodromo> prd_get_continente(string Id_Ano, string Id_Tipo_Operacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_get_continente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.CONTINENTE = DataUtil.ObjectToStringTryParse(dr["CONTINENTE"]);                        
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public List<BEReporteAerodromo> prd_get_pais(string Id_Ano, string Id_Tipo_Operacion, string Continente)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_get_pais", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Continente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Continente).ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.PAIS = DataUtil.ObjectToStringTryParse(dr["PAIS"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }

        public List<BEReporteAerodromo> prd_rpt_1_int(string Id_Ano, int Id_Tipo_Operacion, string Id_Continente, string Id_Pais, int Id_Origen_Int, string Id_Ciudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_rpt_1_int", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Operacion);
                    cmd.Parameters.Add("In_Continente", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Continente;
                    cmd.Parameters.Add("In_Pais", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Pais;
                    cmd.Parameters.Add("In_Id_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Origen_Int);
                    cmd.Parameters.Add("In_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_RpotAerodromo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_RpotAerodromo.TOT_PASJ = DataUtil.ObjectToIntTryParse(dr["TOT_PASJ"]);
                        o_RpotAerodromo.TOT_CARGA = DataUtil.ObjectToDecimalTryParse(dr["TOT_CARGA"]);
                        o_RpotAerodromo.TOT_CORREO = DataUtil.ObjectToDecimalTryParse(dr["TOT_CORREO"]);
                        o_RpotAerodromo.VUEL_REALI = DataUtil.ObjectToIntTryParse(dr["VUEL_REALI"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public List<T_GENM_CIUDAD> prd_get_ciudad_int(string Id_Ano, string Id_Tipo_Operacion, string Id_Continente, string Id_Pais, int Id_Ruta)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_get_ciudad_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Continente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Continente).ToUpper();
                    cmd.Parameters.Add("In_Pais", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Pais).ToUpper();
                    cmd.Parameters.Add("In_Id_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ruta);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CIUDAD> l_Genm_Ciudad = new List<T_GENM_CIUDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CIUDAD o_Ciudad = new T_GENM_CIUDAD();
                        o_Ciudad.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Genm_Ciudad.Add(o_Ciudad);
                    }

                    cn.Close();
                    return l_Genm_Ciudad;
                }
            }
        }
        public List<BEReporteAerodromo> prd_export_rpt_1_int(string Id_Ano, int Id_Ambito, string Id_Tipo_Operacion, string Id_Continente, string Id_Pais, int Id_Ruta_Int, string Id_Ciudad_Int)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_export_rpt_1_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ambito;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Continente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Continente).ToUpper();
                    cmd.Parameters.Add("In_Pais", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Pais).ToUpper();
                    cmd.Parameters.Add("In_Id_Ruta", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ruta_Int;
                    cmd.Parameters.Add("In_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Ciudad_Int).ToUpper();                    
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_RpotAerodromo.DESC_OPERACION = DataUtil.ObjectToStringTryParse(dr["DESC_OPERACION"]);
                        o_RpotAerodromo.XFEC_OPERACION = DataUtil.ObjectToStringTryParse(dr["FEC_OPERACION"]);
                        o_RpotAerodromo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_RpotAerodromo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_RpotAerodromo.CONTINENTE = DataUtil.ObjectToStringTryParse(dr["CONTINENTE"]);
                        o_RpotAerodromo.PAIS = DataUtil.ObjectToStringTryParse(dr["PAIS"]);
                        o_RpotAerodromo.ORIGEN = DataUtil.ObjectToStringTryParse(dr["ORIGEN"]);
                        o_RpotAerodromo.DESTINO = DataUtil.ObjectToStringTryParse(dr["DESTINO"]);
                        o_RpotAerodromo.TOT_PASJ = DataUtil.ObjectToIntTryParse(dr["TOT_PASJ"]);
                        o_RpotAerodromo.TOT_CARGA = DataUtil.ObjectToDecimalTryParse(dr["TOT_CARGA"]);
                        o_RpotAerodromo.TOT_CORREO = DataUtil.ObjectToDecimalTryParse(dr["TOT_CORREO"]);
                        o_RpotAerodromo.VUEL_REALI = DataUtil.ObjectToIntTryParse(dr["VUEL_REALI"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public List<BEReporteAerodromo> prd_get_ciudad_nac(string Id_Ano, string Id_Tipo_Operacion, int Id_Ruta, int Id_Ambito, string Id_Departamento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_get_ciudad_nac", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Id_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ruta);
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ambito);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Departamento).ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.CIUDAD = DataUtil.ObjectToStringTryParse(dr["CIUDAD"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public BEReporteAerodromo prd_rpt_3_int(string Id_Ano, string Id_Tipo_Operacion, string Id_Continente, string Id_Pais, int Id_Ruta_Int, string Id_Ciudad_Int, int Id_Ambito)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_rpt_3_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Continente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Continente).ToUpper();
                    cmd.Parameters.Add("In_Pais", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Pais).ToUpper();
                    cmd.Parameters.Add("In_Id_Ruta", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ruta_Int;
                    cmd.Parameters.Add("In_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Ciudad_Int).ToUpper();
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ambito;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();



                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<BEReporteAerodromo> l_Operacion_Vuelo = new List<BEReporteAerodromo>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_Operacion_vuelo = new BEReporteAerodromo();
                        o_Operacion_vuelo.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Operacion_vuelo.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Operacion_vuelo.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Operacion_vuelo.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Operacion_vuelo.TOT_PASJ = DataUtil.ObjectToIntTryParse(dr["TOT_PASJ"]);
                        o_Operacion_vuelo.VUEL_REALI = DataUtil.ObjectToIntTryParse(dr["VUEL_REALI"]);
                        l_Operacion_Vuelo.Add(o_Operacion_vuelo);
                    }

                    List<T_MAE_MES> l_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Mes.Add(o_Mes);
                    }

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ano.Add(o_Ano);
                    }

                    o_RpotAerodromo.l_T_Operacion_Vuelo = l_Operacion_Vuelo;
                    o_RpotAerodromo.l_T_Mae_Mes = l_Mes;
                    o_RpotAerodromo.l_T_Mae_Ano = l_Ano;

                    cn.Close();

                    return o_RpotAerodromo;
                }
            }
        }
        public List<BEReporteAerodromo> prd_rpt_2_int(string Id_Ano, string Id_Tipo_Operacion, string Id_Continente, string Id_Pais, int Id_Ruta_Int, string Id_Ciudad_Int, int Id_Ambito)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_rpt_2_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Continente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Continente).ToUpper();
                    cmd.Parameters.Add("In_Pais", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Pais).ToUpper();
                    cmd.Parameters.Add("In_Id_Ruta", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ruta_Int;
                    cmd.Parameters.Add("In_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Ciudad_Int).ToUpper();
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Ambito;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_RpotAerodromo.PORCENTAJE_PASAJERO = DataUtil.ObjectToStringTryParse(dr["PORCENTAJE_PASAJERO"]);
                        o_RpotAerodromo.PORCENTAJE_VUELO = DataUtil.ObjectToStringTryParse(dr["PORCENTAJE_VUELO"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public List<T_MAE_ANO> prd_get_anio(string Id_Ambito, int Id_Flg)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_get_anio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ambito;
                    cmd.Parameters.Add("In_Id_Flg", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Flg);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ANO> l_Mae_Ano = new List<T_MAE_ANO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Mae_Ano.Add(o_Ano);
                    }

                    cn.Close();
                    return l_Mae_Ano;
                }
            }
        }
        public List<BEReporteAerodromo> prd_get_depart_nac(string Id_Ano, string Id_Tipo_Operacion, int Id_Ruta, int Id_Ambito)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_get_depart_nac", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Operacion;
                    cmd.Parameters.Add("In_Id_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ruta);
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ambito);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.DEPARTAMENTO = DataUtil.ObjectToStringTryParse(dr["DEPARTAMENTO"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }
        public List<BEReporteAerodromo> prd_select_all_ciudad(string Id_Ambito, string Id_Ano, int Id_Origen)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AERODROMO.prd_select_all_ciudad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ambito", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ambito;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ano;
                    cmd.Parameters.Add("In_Id_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Origen);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEReporteAerodromo> l_Genm_Reporte = new List<BEReporteAerodromo>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEReporteAerodromo o_RpotAerodromo = new BEReporteAerodromo();
                        o_RpotAerodromo.CIUDAD = DataUtil.ObjectToStringTryParse(dr["CIUDAD"]);
                        l_Genm_Reporte.Add(o_RpotAerodromo);
                    }

                    cn.Close();
                    return l_Genm_Reporte;
                }
            }
        }

    }
}
