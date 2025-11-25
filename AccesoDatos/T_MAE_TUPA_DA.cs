using AccesoDatos.Base;
using Entidades;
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
    public class T_MAE_TUPA_DA : BaseConexion
    {
        public List<T_MAE_TUPA> PRD_SEL_PAG_TUPA(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_SEL_PAG_TUPA", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_TUPA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TUPA> l_MAE_TUPA = new List<T_MAE_TUPA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TUPA o_T_MAE_TUPA = new T_MAE_TUPA();
                        o_T_MAE_TUPA.XID_TUPA = CShrapEncryption.EncryptString(dr["ID_TUPA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TUPA.CODIGO = dr["CODIGO"].ToString().Trim();
                        o_T_MAE_TUPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TUPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TUPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TUPA.Add(o_T_MAE_TUPA);
                    }

                    cn.Close();
                    return l_MAE_TUPA;
                }
            }
        }

        public T_MAE_TUPA PRD_DET_TUPA(T_MAE_TUPA o_MAE_TUPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_DET_TUPA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TUPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TUPA.XID_TUPA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_TUPA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TUPA obj_TMAE_TUPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TUPA = new T_MAE_TUPA();
                        obj_TMAE_TUPA.ID_TUPA = 0;
                        obj_TMAE_TUPA.XID_TUPA = CShrapEncryption.EncryptString(dr["ID_TUPA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TUPA.CODIGO = dr["CODIGO"].ToString().Trim();
                        obj_TMAE_TUPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TUPA.DURACION_TRAMITE = dr["DURACION_TRAMITE"].ToString().Trim();
                        obj_TMAE_TUPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TUPA;

                }
            }
        }

        public Dictionary<string, object> PR_INSERT_TUPA(T_MAE_TUPA o_MAE_TUPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_INSERT_TUPA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_TUPA.CODIGO.ToUpper();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_TUPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Duracion_Tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_TUPA.DURACION_TRAMITE.ToUpper();
                    cmd.Parameters.Add("In_Modulo_Certif", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_TUPA.MODULO_CERTIF).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_TUPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_TUPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_TUPA.FEC_REG;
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

        public Dictionary<string, object> PRD_ACTUALIZA_TUPA(T_MAE_TUPA o_MAE_TUPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_ACTUALIZA_TUPA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TUPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TUPA.XID_TUPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_TUPA.CODIGO.ToUpper();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_TUPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Duracion_Tramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_TUPA.DURACION_TRAMITE.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_TUPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_TUPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_TUPA.FEC_ACT;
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

        public List<T_MAE_TUPA> PRD_SEL_TUPA()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_SEL_TUPA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_TUPA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TUPA> l_MAE_TUPA = new List<T_MAE_TUPA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TUPA o_T_MAE_TUPA = new T_MAE_TUPA();
                        o_T_MAE_TUPA.XID_TUPA = CShrapEncryption.EncryptString(dr["ID_TUPA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TUPA.CODIGO = dr["CODIGO"].ToString().Trim();
                        o_T_MAE_TUPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TUPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_TUPA.Add(o_T_MAE_TUPA);
                    }

                    cn.Close();
                    return l_MAE_TUPA;

                }
            }
        }
    }
}
