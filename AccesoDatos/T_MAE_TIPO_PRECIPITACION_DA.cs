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
    public class T_MAE_TIPO_PRECIPITACION_DA : BaseConexion
    {
        public List<T_MAE_TIPO_PRECIPITACION> prd_pag_tipo_precipitacion(string DESCRIPCION, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_pag_tipo_precipitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_PRECIPITACION> DimensionIDE = new List<T_MAE_TIPO_PRECIPITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_PRECIPITACION o_Naturaleza = new T_MAE_TIPO_PRECIPITACION();
                        o_Naturaleza.ID_TIPO_PRECIPITACION = Convert.ToInt32(dr["ID_TIPO_PRECIPITACION"]);
                        o_Naturaleza.XID_TIPO_PRECIPITACION = CShrapEncryption.EncryptString(dr["ID_TIPO_PRECIPITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Naturaleza.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Naturaleza.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Naturaleza.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        DimensionIDE.Add(o_Naturaleza);
                    }

                    cn.Close();
                    return DimensionIDE;
                }
            }
        }
        public T_MAE_TIPO_PRECIPITACION prd_det_tipo_precipitacion(T_MAE_TIPO_PRECIPITACION o_Precipitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_det_tipo_precipitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Precipitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Precipitacion.XID_TIPO_PRECIPITACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_PRECIPITACION TipoPrecipitacion = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        TipoPrecipitacion = new T_MAE_TIPO_PRECIPITACION();
                        TipoPrecipitacion.XID_TIPO_PRECIPITACION = CShrapEncryption.EncryptString(dr["ID_TIPO_PRECIPITACION"].ToString(), VariablesWeb.AuthKey);
                        TipoPrecipitacion.ID_TIPO_PRECIPITACION = Convert.ToInt32(dr["ID_TIPO_PRECIPITACION"]);
                        TipoPrecipitacion.DESC_TIPO_PRECIPITACION = dr["DESCRIPCION"].ToString();
                        TipoPrecipitacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return TipoPrecipitacion;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_tipo_precipita(T_MAE_TIPO_PRECIPITACION o_Precipitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_inserta_tipo_precipita", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Precipitacion.DESC_TIPO_PRECIPITACION).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Precipitacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Precipitacion.FEC_REG;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_tipo_precipita(T_MAE_TIPO_PRECIPITACION o_Precipitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_actualiza_tipo_precipita", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Precipitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Precipitacion.XID_TIPO_PRECIPITACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Precipitacion.DESC_TIPO_PRECIPITACION).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Precipitacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Precipitacion.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Precipitacion.FLG_ESTADO).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }
    }
}
