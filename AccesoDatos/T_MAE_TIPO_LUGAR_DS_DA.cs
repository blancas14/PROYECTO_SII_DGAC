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
    public class T_MAE_TIPO_LUGAR_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los registros del tipo lugar de vigilancia ds*/

        public List<T_MAE_TIPO_LUGAR_DS> prd_sel_pag_tipo_lugar_ds(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_tipo_lugar_ds", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LUGAR_DS> l_MAE_TIPO_LUGAR_DS = new List<T_MAE_TIPO_LUGAR_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_TMAE_TIPO_LUGAR_DS = new T_MAE_TIPO_LUGAR_DS();
                        o_TMAE_TIPO_LUGAR_DS.XTIPO_LUGAR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_LUGAR_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_LUGAR_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_LUGAR_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_LUGAR_DS.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_LUGAR_DS.Add(o_TMAE_TIPO_LUGAR_DS);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LUGAR_DS;
                }
            }
        }

        /*Permite listar los registros del tipo lugar de vigilancia ds*/
        public List<T_MAE_TIPO_LUGAR_DS> prd_select_tipo_lugar_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_tipo_lugar_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LUGAR_DS> l_MAE_TIPO_LUGAR_DS = new List<T_MAE_TIPO_LUGAR_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_TMAE_TIPO_LUGAR_DS = new T_MAE_TIPO_LUGAR_DS();
                        o_TMAE_TIPO_LUGAR_DS.ID_TIPO_LUGAR_DS =Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"].ToString().Trim());
                        o_TMAE_TIPO_LUGAR_DS.XTIPO_LUGAR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_LUGAR_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_LUGAR_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_LUGAR_DS.Add(o_TMAE_TIPO_LUGAR_DS);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LUGAR_DS;
                }
            }
        }

        public List<T_MAE_TIPO_LUGAR_DS> prd_select_tip_lug_avse_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_tip_lug_avse_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LUGAR_DS> l_MAE_TIPO_LUGAR_DS = new List<T_MAE_TIPO_LUGAR_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_TMAE_TIPO_LUGAR_DS = new T_MAE_TIPO_LUGAR_DS();
                        o_TMAE_TIPO_LUGAR_DS.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"].ToString().Trim());
                        o_TMAE_TIPO_LUGAR_DS.XTIPO_LUGAR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_LUGAR_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_LUGAR_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_LUGAR_DS.Add(o_TMAE_TIPO_LUGAR_DS);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LUGAR_DS;
                }
            }
        }
        /*Permite listar los registros del tipo lugar de vigilancia ds por el identificador propio del tipo lugar de vigilancia ds*/
        public T_MAE_TIPO_LUGAR_DS prd_det_tipo_lugar_ds(T_MAE_TIPO_LUGAR_DS o_TMAE_TIPO_LUGAR_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_det_tipo_lugar_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoLugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_LUGAR_DS.XTIPO_LUGAR_DS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_LUGAR_DS obj_TMAE_TIPO_LUGAR_DS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_LUGAR_DS = new T_MAE_TIPO_LUGAR_DS();
                        obj_TMAE_TIPO_LUGAR_DS.ID_TIPO_LUGAR_DS = 0;
                        obj_TMAE_TIPO_LUGAR_DS.XTIPO_LUGAR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_LUGAR_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_LUGAR_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_LUGAR_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_LUGAR_DS;

                }
            }
        }

        /*Permite insertar los registros del tipo lugar de vigilancia ds*/
        public Dictionary<string, object> prd_inserta_tipo_lugar_ds(T_MAE_TIPO_LUGAR_DS o_TMAE_TIPO_LUGAR_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_tipo_lugar_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_LUGAR_DS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_LUGAR_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_LUGAR_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_LUGAR_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_LUGAR_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_LUGAR_DS.FEC_ACT;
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

        /*Permite actualizar los registros del tipo lugar de vigilancia ds*/
        public Dictionary<string, object> prd_actualiza_tipo_lugar_ds(T_MAE_TIPO_LUGAR_DS o_TMAE_TIPO_LUGAR_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_tipo_lugar_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoLugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_LUGAR_DS.XTIPO_LUGAR_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_LUGAR_DS.DESCRIPCION.ToUpper();

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_LUGAR_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_LUGAR_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_LUGAR_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_LUGAR_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_LUGAR_DS.FEC_ACT;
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
    }
}
