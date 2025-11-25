using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos.Base;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_SINOV_DGAC_DA : BaseConexion
    {
        public List<T_GENM_SINOV_DGAC> prd_pag_suceso_sinov(string str_fec_ini, string str_fec_fin, int Id_CT, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_pag_suceso_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SINOV_DGAC> l_Datos = new List<T_GENM_SINOV_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SINOV_DGAC o_Datos = new T_GENM_SINOV_DGAC();
                        o_Datos.XID_SINOV_DGAC = CShrapEncryption.EncryptString(dr["ID_SINOV_DGAC"].ToString(), VariablesWeb.AuthKey);
                        o_Datos.ID_SINOV_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_SINOV_DGAC"]);
                        o_Datos.DESC_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["DESC_NOTIFICADOR"]);
                        o_Datos.DESC_FECHA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA"]);
                        o_Datos.HORA_OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["HORA_OCURRENCIA"]);
                        o_Datos.DESC_FECHA_HORA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA_HORA"]);
                        o_Datos.DESC_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_Datos.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Datos.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Datos.NUM_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Datos.ID_SITUACION_FO = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_FO"]);
                        o_Datos.DESC_SITUACION_FO = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION_FO"]);
                        o_Datos.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_Datos.Add(o_Datos);
                    }

                    cn.Close();
                    return l_Datos;
                }
            }
        }

        public List<T_GENM_SINOV_DGAC> prd_rpt_sinov(string str_fec_ini, string str_fec_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_rpt_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SINOV_DGAC> l_Datos = new List<T_GENM_SINOV_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SINOV_DGAC o_Datos = new T_GENM_SINOV_DGAC();
                        o_Datos.XID_SINOV_DGAC = CShrapEncryption.EncryptString(dr["ID_SINOV_DGAC"].ToString(), VariablesWeb.AuthKey);
                        o_Datos.ID_SINOV_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_SINOV_DGAC"]);
                        o_Datos.DESC_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["DESC_NOTIFICADOR"]);
                        o_Datos.DESC_FECHA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA"]);
                        o_Datos.HORA_OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["HORA_OCURRENCIA"]);
                        o_Datos.DESC_FECHA_HORA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA_HORA"]);
                        o_Datos.DESC_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_Datos.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Datos.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Datos.NUM_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        l_Datos.Add(o_Datos);
                    }

                    cn.Close();
                    return l_Datos;
                }
            }
        }

        public List<T_MAE_TAXONOMIA_SUCESO> prd_get_taxonomia_sinov()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_get_taxonomia_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                                        
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TAXONOMIA_SUCESO> l_Taxonomia_Suceso = new List<T_MAE_TAXONOMIA_SUCESO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TAXONOMIA_SUCESO o_Taxonomia_Suceso = new T_MAE_TAXONOMIA_SUCESO();
                        o_Taxonomia_Suceso.XID_TAXONOMIA_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TAXONOMIA_SUCESO"]), VariablesWeb.AuthKey);
                        o_Taxonomia_Suceso.ID_TAXONOMIA_SUCESO = DataUtil.ObjectToInt(dr["ID_TAXONOMIA_SUCESO"]);
                        o_Taxonomia_Suceso.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                        o_Taxonomia_Suceso.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Taxonomia_Suceso.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        l_Taxonomia_Suceso.Add(o_Taxonomia_Suceso);
                    }
                    
                    cn.Close();
                    return l_Taxonomia_Suceso;
                }
            }
        }

        public List<T_GENM_SINOV_DGAC> prd_pag_envios_sinov(string str_fec_ini, string str_fec_fin, int Id_CT, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_pag_envios_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SINOV_DGAC> l_Datos = new List<T_GENM_SINOV_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SINOV_DGAC o_Datos = new T_GENM_SINOV_DGAC();
                        o_Datos.XID_SINOV_DGAC = CShrapEncryption.EncryptString(dr["ID_SINOV_DGAC"].ToString(), VariablesWeb.AuthKey);
                        o_Datos.ID_SINOV_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_SINOV_DGAC"]);
                        o_Datos.DESC_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["DESC_NOTIFICADOR"]);
                        o_Datos.DESC_FECHA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA"]);
                        o_Datos.HORA_OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["HORA_OCURRENCIA"]);
                        o_Datos.DESC_FECHA_HORA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA_HORA"]);
                        o_Datos.DESC_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_Datos.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Datos.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Datos.NUM_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        o_Datos.ID_SITUACION_FO = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_FO"]);
                        o_Datos.DESC_SITUACION_FO = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION_FO"]);
                        o_Datos.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_Datos.Add(o_Datos);
                    }

                    cn.Close();
                    return l_Datos;
                }
            }
        }

        public List<T_GENM_SINOV_DGAC> prd_pag_suceso_admin_sinov(string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_pag_suceso_admin_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SINOV_DGAC> l_Datos = new List<T_GENM_SINOV_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SINOV_DGAC o_Datos = new T_GENM_SINOV_DGAC();
                        o_Datos.XID_SINOV_DGAC = CShrapEncryption.EncryptString(dr["ID_SINOV_DGAC"].ToString(), VariablesWeb.AuthKey);
                        o_Datos.ID_SINOV_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_SINOV_DGAC"]);
                        o_Datos.DESC_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["DESC_NOTIFICADOR"]);
                        o_Datos.DESC_FECHA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA"]);
                        o_Datos.HORA_OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["HORA_OCURRENCIA"]);
                        o_Datos.DESC_FECHA_HORA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA_HORA"]);
                        o_Datos.DESC_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_Datos.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Datos.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Datos.NUM_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                        //o_Datos.ID_SITUACION_FO = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_FO"]);
                        //o_Datos.DESC_SITUACION_FO = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION_FO"]);
                        o_Datos.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_Datos.Add(o_Datos);
                    }

                    cn.Close();
                    return l_Datos;
                }
            }
        }
        public T_GENM_SINOV_DGAC prd_get_sinov(int Id_Sinov)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_get_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Sinov", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Sinov;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_SINOV_DGAC o_Datos = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Datos = new T_GENM_SINOV_DGAC();
                        o_Datos.XID_SINOV_DGAC = CShrapEncryption.EncryptString(dr["ID_SINOV_DGAC"].ToString(), VariablesWeb.AuthKey);
                        o_Datos.ID_SINOV_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_SINOV_DGAC"]);
                        o_Datos.DESC_NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["DESC_NOTIFICADOR"]);
                        o_Datos.DESC_FECHA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA"]);
                        o_Datos.HORA_OCURRENCIA = DataUtil.ObjectToStringTryParse(dr["HORA_OCURRENCIA"]);
                        o_Datos.DESC_FECHA_HORA = DataUtil.ObjectToStringTryParse(dr["DESC_FECHA_HORA"]);
                        o_Datos.DESC_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_Datos.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Datos.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Datos.NUM_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUM_GENERADO"]);
                    }

                    cn.Close();
                    return o_Datos;
                }
            }
        }

    }
}
