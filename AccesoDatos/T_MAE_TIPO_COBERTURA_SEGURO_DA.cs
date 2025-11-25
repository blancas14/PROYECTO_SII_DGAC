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
    public class T_MAE_TIPO_COBERTURA_SEGURO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_COBERTURA_SEGURO> prd_select_cobertura_seguro()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_Cobertura_Seguro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Cobertura_Seguro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_COBERTURA_SEGURO> l_MAE_TIPO_COBERTURA_SEGURO = new List<T_MAE_TIPO_COBERTURA_SEGURO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_COBERTURA_SEGURO o_TMAE_TIPO_COBERTURA_SEGURO = new T_MAE_TIPO_COBERTURA_SEGURO();
                        o_TMAE_TIPO_COBERTURA_SEGURO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_COBERTURA_SEGURO.XTIPO_COBERTURA = CShrapEncryption.EncryptString(dr["ID_TIPO_COBERTURA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPO_COBERTURA_SEGURO.Add(o_TMAE_TIPO_COBERTURA_SEGURO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_COBERTURA_SEGURO;
                }
            }
        }

        public List<T_MAE_TIPO_COBERTURA_SEGURO> prd_sel_pag_TipoCobertura(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_pag_TipoCobertura", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Cobertura", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_COBERTURA_SEGURO> l_MAE_TIPO_COBERTURA_SEGURO = new List<T_MAE_TIPO_COBERTURA_SEGURO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_COBERTURA_SEGURO o_T_MAE_TIPO_COBERTURA_SEGURO = new T_MAE_TIPO_COBERTURA_SEGURO();
                        o_T_MAE_TIPO_COBERTURA_SEGURO.XTIPO_COBERTURA = CShrapEncryption.EncryptString(dr["ID_TIPO_COBERTURA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_COBERTURA_SEGURO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_COBERTURA_SEGURO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_COBERTURA_SEGURO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_COBERTURA_SEGURO.Add(o_T_MAE_TIPO_COBERTURA_SEGURO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_COBERTURA_SEGURO;
                }
            }
        }

        public T_MAE_TIPO_COBERTURA_SEGURO prd_det_TipoCobertura(T_MAE_TIPO_COBERTURA_SEGURO o_MAE_TIPO_COBERTURA_SEGURO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_det_TipoCobertura", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cobertura", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TIPO_COBERTURA_SEGURO.XTIPO_COBERTURA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Cobertura", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_COBERTURA_SEGURO obj_MAE_TIPO_COBERTURA_SEGURO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_MAE_TIPO_COBERTURA_SEGURO = new T_MAE_TIPO_COBERTURA_SEGURO();
                        obj_MAE_TIPO_COBERTURA_SEGURO.ID_TIPO_COBERTURA = 0;
                        obj_MAE_TIPO_COBERTURA_SEGURO.XTIPO_COBERTURA = CShrapEncryption.EncryptString(dr["ID_TIPO_COBERTURA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_MAE_TIPO_COBERTURA_SEGURO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_MAE_TIPO_COBERTURA_SEGURO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_MAE_TIPO_COBERTURA_SEGURO;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_TipoCobertura(T_MAE_TIPO_COBERTURA_SEGURO o_TMAE_TIPO_COBERTURA_SEGURO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_TipoCobertura", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_COBERTURA_SEGURO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_COBERTURA_SEGURO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_COBERTURA_SEGURO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_COBERTURA_SEGURO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_COBERTURA_SEGURO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_COBERTURA_SEGURO.FEC_ACT;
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

        public Dictionary<string, object> prd_actualiza_TipoCobertura(T_MAE_TIPO_COBERTURA_SEGURO o_TMAE_TIPO_COBERTURA_SEGURO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_TipoCobertura", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cobertura", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_COBERTURA_SEGURO.XTIPO_COBERTURA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_COBERTURA_SEGURO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_COBERTURA_SEGURO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_COBERTURA_SEGURO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_COBERTURA_SEGURO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_COBERTURA_SEGURO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_COBERTURA_SEGURO.FEC_ACT;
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
