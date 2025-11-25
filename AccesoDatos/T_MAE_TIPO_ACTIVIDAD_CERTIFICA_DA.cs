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
    public class T_MAE_TIPO_ACTIVIDAD_CERTIFICA_DA : BaseConexion
    {
        public List<T_MAE_TIPO_ACTIVIDAD_CERTIFICA> PRD_SEL_PAG_TIPO_ACT_CERTIF(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_SEL_PAG_TIPO_ACT_CERTIF", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tip_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ACTIVIDAD_CERTIFICA> l_MAE_TIPO_ACTIVIDAD_CERTIFICA = new List<T_MAE_TIPO_ACTIVIDAD_CERTIFICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_T_MAE_TIPO_ACTIVIDAD_CERTIFICA = new T_MAE_TIPO_ACTIVIDAD_CERTIFICA();
                        o_T_MAE_TIPO_ACTIVIDAD_CERTIFICA.XID_TIPO_ACTIVIDAD_CERTIFICA = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_CERTIFICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_ACTIVIDAD_CERTIFICA.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString().Trim();
                        o_T_MAE_TIPO_ACTIVIDAD_CERTIFICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_ACTIVIDAD_CERTIFICA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_ACTIVIDAD_CERTIFICA.Add(o_T_MAE_TIPO_ACTIVIDAD_CERTIFICA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_ACTIVIDAD_CERTIFICA;
                }
            }
        }

        public T_MAE_TIPO_ACTIVIDAD_CERTIFICA PRD_DET_TIPO_ACTIVIDAD_CERT(T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_MAE_TIPO_ACTIVIDAD_CERTIFICAO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_DET_TIPO_ACTIVIDAD_CERT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_Cert", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TIPO_ACTIVIDAD_CERTIFICAO.XID_TIPO_ACTIVIDAD_CERTIFICA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tip_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_ACTIVIDAD_CERTIFICA obj_TMAE_TIPO_ACTIVIDAD_CERTIFICA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_ACTIVIDAD_CERTIFICA = new T_MAE_TIPO_ACTIVIDAD_CERTIFICA();
                        obj_TMAE_TIPO_ACTIVIDAD_CERTIFICA.ID_TIPO_ACTIVIDAD_CERTIFICA = 0;
                        obj_TMAE_TIPO_ACTIVIDAD_CERTIFICA.XID_TIPO_ACTIVIDAD_CERTIFICA = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_CERTIFICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_ACTIVIDAD_CERTIFICA.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString().Trim();
                        obj_TMAE_TIPO_ACTIVIDAD_CERTIFICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_ACTIVIDAD_CERTIFICA;

                }
            }
        }


        public Dictionary<string, object> PR_INSERT_ACTIVIDAD_CERT(T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_TMAE_TIPO_ACTIVIDAD_CERTIFICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PR_INSERT_ACTIVIDAD_CERT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD_CERTIFICA.DESC_TIPO_ACTIVIDAD.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_ACTIVIDAD_CERTIFICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD_CERTIFICA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD_CERTIFICA.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_ACTUALIZA_TIPO_ACT_CERT(T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_MAE_TIPO_ACTIVIDAD_CERTIFICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_ACTUALIZA_TIPO_ACT_CERT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_Cert", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TIPO_ACTIVIDAD_CERTIFICA.XID_TIPO_ACTIVIDAD_CERTIFICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_TIPO_ACTIVIDAD_CERTIFICA.DESC_TIPO_ACTIVIDAD.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_TIPO_ACTIVIDAD_CERTIFICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_TIPO_ACTIVIDAD_CERTIFICA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_TIPO_ACTIVIDAD_CERTIFICA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;

                }
            }
        }
    }
}
