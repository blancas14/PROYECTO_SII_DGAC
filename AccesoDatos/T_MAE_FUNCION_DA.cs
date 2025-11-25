using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_FUNCION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_FUNCION> prd_sel_pag_funcion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_funcion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_funcion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_FUNCION> l_MAE_FUNCION = new List<T_MAE_FUNCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_FUNCION o_T_MAE_FUNCION = new T_MAE_FUNCION();
                        o_T_MAE_FUNCION.XID_FUNCION = CShrapEncryption.EncryptString(dr["ID_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_FUNCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_FUNCION.SIGLA = dr["SIGLA"].ToString().Trim();
                        o_T_MAE_FUNCION.FLG_ACU_HORA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACU_HORA"].ToString().Trim()));
                        o_T_MAE_FUNCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_FUNCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_FUNCION.Add(o_T_MAE_FUNCION);
                    }

                    cn.Close();
                    return l_MAE_FUNCION;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_funcion(T_MAE_FUNCION o_TMAE_TIPO_FUNCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_funcion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_FUNCION.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Sigla", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_FUNCION.SIGLA.ToUpper();
                    cmd.Parameters.Add("In_Flg_Acu_Hora", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_FUNCION.FLG_ACU_HORA).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_FUNCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_FUNCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_FUNCION.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_MAE_FUNCION prd_det_funcion(T_MAE_FUNCION o_MAE_FUNCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_funcion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_FUNCION.XID_FUNCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Funcion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_FUNCION obj_TMAE_TIPO_FUNCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_FUNCION = new T_MAE_FUNCION();
                        obj_TMAE_TIPO_FUNCION.ID_FUNCION = 0;
                        obj_TMAE_TIPO_FUNCION.XID_FUNCION = CShrapEncryption.EncryptString(dr["ID_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_FUNCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_FUNCION.SIGLA = dr["SIGLA"].ToString().Trim();
                        obj_TMAE_TIPO_FUNCION.FLG_ACU_HORA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACU_HORA"].ToString().Trim()));
                        obj_TMAE_TIPO_FUNCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_FUNCION;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_funcion(T_MAE_FUNCION o_TMAE_TIPO_FUNCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_funcion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_FUNCION.XID_FUNCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_FUNCION.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Sigla", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_FUNCION.SIGLA.ToUpper();
                    cmd.Parameters.Add("In_Flg_Acu_Hora", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_FUNCION.FLG_ACU_HORA).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_FUNCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_FUNCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_FUNCION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_MAE_FUNCION> prd_Tipo_funcion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_sel_tipo_funcion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Funcion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_FUNCION> l_MAE_FUNCION = new List<T_MAE_FUNCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_FUNCION o_TMAE_FUNCION = new T_MAE_FUNCION();
                        o_TMAE_FUNCION.ID_FUNCION = Convert.ToInt32(dr["ID_FUNCION"]);
                        o_TMAE_FUNCION.XID_FUNCION = CShrapEncryption.EncryptString(dr["ID_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_FUNCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_FUNCION.Add(o_TMAE_FUNCION);
                    }

                    cn.Close();
                    return l_MAE_FUNCION;
                }
            }
        }
    }
}
