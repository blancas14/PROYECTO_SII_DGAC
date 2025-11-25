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
    public class T_MAE_TIPO_CLASE_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite paginar los registros del color de cabello*/

        public List<T_MAE_TIPO_CLASE> prd_sel_pag_tipo_clase(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tipo_clase", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_clase", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_CLASE> l_MAE_TIPO_CLASE = new List<T_MAE_TIPO_CLASE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_CLASE o_T_MAE_TIPO_CLASE = new T_MAE_TIPO_CLASE();
                        o_T_MAE_TIPO_CLASE.XID_TIPO_CLASE = CShrapEncryption.EncryptString(dr["ID_TIPO_CLASE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_CLASE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_CLASE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_CLASE.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_CLASE.Add(o_T_MAE_TIPO_CLASE);
                    }

                    cn.Close();
                    return l_MAE_TIPO_CLASE;
                }
            }
        }



        public T_MAE_TIPO_CLASE prd_det_tipo_clase(T_MAE_TIPO_CLASE o_MAE_TIPO_CLASE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_tipo_clase", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_tipo_clase", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TIPO_CLASE.XID_TIPO_CLASE.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_tipo_clase", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_CLASE obj_TMAE_TIPO_CLASE = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_CLASE = new T_MAE_TIPO_CLASE();
                        obj_TMAE_TIPO_CLASE.ID_TIPO_CLASE = 0;
                        obj_TMAE_TIPO_CLASE.XID_TIPO_CLASE = CShrapEncryption.EncryptString(dr["ID_TIPO_CLASE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_CLASE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_CLASE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_TIPO_CLASE.FLG_EDITAR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EDITAR"].ToString().Trim()));
                        obj_TMAE_TIPO_CLASE.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_CLASE;

                }
            }
        }

        public List<T_MAE_TIPO_CLASE> prd_select_tipo_clase()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_tipo_clase", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Clase", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_CLASE> l_MAE_TIPO_CLASE = new List<T_MAE_TIPO_CLASE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_CLASE o_TMAE_TIPO_CLASE = new T_MAE_TIPO_CLASE();
                        o_TMAE_TIPO_CLASE.XID_TIPO_CLASE = CShrapEncryption.EncryptString(dr["ID_TIPO_CLASE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_CLASE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_CLASE.Add(o_TMAE_TIPO_CLASE);
                    }

                    cn.Close();
                    return l_MAE_TIPO_CLASE;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_tipo_clase(T_MAE_TIPO_CLASE o_TMAE_TIPO_CLASE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_tipo_clase", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_CLASE.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_CLASE.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_CLASE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_CLASE.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_CLASE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_CLASE.FEC_ACT;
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

        public Dictionary<string, object> prd_actualiza_Tipo_clase(T_MAE_TIPO_CLASE o_TMAE_TIPO_CLASE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_Tipo_clase", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Clase", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_CLASE.XID_TIPO_CLASE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_CLASE.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_CLASE.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_CLASE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_CLASE.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_CLASE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_CLASE.FEC_ACT;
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
