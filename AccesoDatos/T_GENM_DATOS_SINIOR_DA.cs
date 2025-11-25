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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_DATOS_SINIOR_DA : BaseConexionSinior
    {
        public List<T_GENM_DATOS_SINIOR> sp_prd_pag_suceso_sinov(string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("Pkg_Sinior.sp_prd_pag_suceso_sinov", cn))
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

                    List<T_GENM_DATOS_SINIOR> l_Datos = new List<T_GENM_DATOS_SINIOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_SINIOR o_Datos = new T_GENM_DATOS_SINIOR();
                        o_Datos.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Datos.USUARIO = DataUtil.ObjectToStringTryParse(dr["USUARIO"]);
                        o_Datos.NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOTIFICADOR"]);
                        o_Datos.FECHAOCURRENCIA = DataUtil.ObjectToStringTryParse(dr["FECHAOCURRENCIA"]);
                        o_Datos.FECHA = DataUtil.ObjectToStringTryParse(dr["FECHA"]);
                        o_Datos.HORAOCURRENCIA = DataUtil.ObjectToStringTryParse(dr["HORAOCURRENCIA"]);
                        o_Datos.AERODROMO = DataUtil.ObjectToStringTryParse(dr["AERODROMO"]);
                        o_Datos.CIUDAD = DataUtil.ObjectToStringTryParse(dr["CIUDAD"]);
                        o_Datos.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Datos.NUMEROGENERADO = DataUtil.ObjectToStringTryParse(dr["NUMEROGENERADO"]);
                        o_Datos.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_Datos.Add(o_Datos);
                    }

                    cn.Close();
                    return l_Datos;
                }
            }
        }

        public T_GENM_DATOS_SINIOR sp_prd_get_sinov(int Id_Codigo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("Pkg_Sinior.sp_prd_get_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Codigo);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_DATOS_SINIOR o_Datos = new T_GENM_DATOS_SINIOR();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Datos.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Datos.USUARIO = DataUtil.ObjectToStringTryParse(dr["USUARIO"]);
                        o_Datos.NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOTIFICADOR"]);
                        o_Datos.FECHAOCURRENCIA = DataUtil.ObjectToStringTryParse(dr["FECHAOCURRENCIA"]);
                        o_Datos.FECHA = DataUtil.ObjectToStringTryParse(dr["FECHA"]);
                        o_Datos.HORAOCURRENCIA = DataUtil.ObjectToStringTryParse(dr["HORAOCURRENCIA"]);
                        o_Datos.AERODROMO = DataUtil.ObjectToStringTryParse(dr["AERODROMO"]);
                        o_Datos.CIUDAD = DataUtil.ObjectToStringTryParse(dr["CIUDAD"]);
                        o_Datos.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Datos.NUMEROGENERADO = DataUtil.ObjectToStringTryParse(dr["NUMEROGENERADO"]);
                    }

                    cn.Close();
                    return o_Datos;
                }
            }
        }

        public T_GENM_DATOS_SINIOR sp_prd_numero_sinov(string Id_Numero)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("Pkg_Sinior.sp_prd_numero_sinov", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Numero);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_DATOS_SINIOR o_Datos = new T_GENM_DATOS_SINIOR();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Datos.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Datos.USUARIO = DataUtil.ObjectToStringTryParse(dr["USUARIO"]);
                        o_Datos.NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOTIFICADOR"]);
                        o_Datos.FECHAOCURRENCIA = DataUtil.ObjectToStringTryParse(dr["FECHAOCURRENCIA"]);
                        o_Datos.FECHA = DataUtil.ObjectToStringTryParse(dr["FECHA"]);
                        o_Datos.HORAOCURRENCIA = DataUtil.ObjectToStringTryParse(dr["HORAOCURRENCIA"]);
                        o_Datos.AERODROMO = DataUtil.ObjectToStringTryParse(dr["AERODROMO"]);
                        o_Datos.CIUDAD = DataUtil.ObjectToStringTryParse(dr["CIUDAD"]);
                        o_Datos.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Datos.NUMEROGENERADO = DataUtil.ObjectToStringTryParse(dr["NUMEROGENERADO"]);
                    }

                    cn.Close();
                    return o_Datos;
                }
            }
        }
        public List<T_GENM_DATOS_SINIOR> sp_prd_rpt_sinov(string str_fec_ini, string str_fec_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("Pkg_Sinior.sp_prd_rpt_sinov", cn))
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

                    List<T_GENM_DATOS_SINIOR> l_Datos = new List<T_GENM_DATOS_SINIOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_SINIOR o_Datos = new T_GENM_DATOS_SINIOR();
                        o_Datos.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Datos.USUARIO = DataUtil.ObjectToStringTryParse(dr["USUARIO"]);
                        o_Datos.NOTIFICADOR = DataUtil.ObjectToStringTryParse(dr["NOTIFICADOR"]);
                        o_Datos.FECHAOCURRENCIA = DataUtil.ObjectToStringTryParse(dr["FECHAOCURRENCIA"]);
                        o_Datos.FECHA = DataUtil.ObjectToStringTryParse(dr["FECHA"]);
                        o_Datos.HORAOCURRENCIA = DataUtil.ObjectToStringTryParse(dr["HORAOCURRENCIA"]);
                        o_Datos.AERODROMO = DataUtil.ObjectToStringTryParse(dr["AERODROMO"]);
                        o_Datos.CIUDAD = DataUtil.ObjectToStringTryParse(dr["CIUDAD"]);
                        o_Datos.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Datos.NUMEROGENERADO = DataUtil.ObjectToStringTryParse(dr["NUMEROGENERADO"]);
                        l_Datos.Add(o_Datos);
                    }

                    cn.Close();
                    return l_Datos;
                }
            }
        }

    }
}
