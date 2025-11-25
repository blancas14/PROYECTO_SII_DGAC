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
    public class T_MAE_TIPO_VENCIMIENTO_POLIZA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_VENCIMIENTO_POLIZA> prd_select_tipo_vencimiento()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_Vencimiento_Poliza", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Vencimiento_Poliza", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_VENCIMIENTO_POLIZA> l_MAE_TIPO_VENCIMIENTO_POLIZA = new List<T_MAE_TIPO_VENCIMIENTO_POLIZA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_VENCIMIENTO_POLIZA o_TMAE_TIPO_VENCIMIENTO_POLIZA = new T_MAE_TIPO_VENCIMIENTO_POLIZA();
                        o_TMAE_TIPO_VENCIMIENTO_POLIZA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_VENCIMIENTO_POLIZA.XTIPO_VENCIMIENTO_POLIZA = CShrapEncryption.EncryptString(dr["ID_TIPO_VENCIMIENTO_POLIZA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPO_VENCIMIENTO_POLIZA.Add(o_TMAE_TIPO_VENCIMIENTO_POLIZA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_VENCIMIENTO_POLIZA;
                }
            }
        }


        public List<T_MAE_TIPO_VENCIMIENTO_POLIZA> prd_sel_pag_TipoVencPoliza(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_pag_TipoVencPoliza", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_TipoVencPoliza", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_VENCIMIENTO_POLIZA> l_MAE_TIPO_VENCIMIENTO_POLIZA = new List<T_MAE_TIPO_VENCIMIENTO_POLIZA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_VENCIMIENTO_POLIZA o_T_MAE_TIPO_VENCIMIENTO_POLIZA = new T_MAE_TIPO_VENCIMIENTO_POLIZA();
                        o_T_MAE_TIPO_VENCIMIENTO_POLIZA.XTIPO_VENCIMIENTO_POLIZA = CShrapEncryption.EncryptString(dr["ID_TIPO_VENCIMIENTO_POLIZA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_VENCIMIENTO_POLIZA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_VENCIMIENTO_POLIZA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_VENCIMIENTO_POLIZA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_VENCIMIENTO_POLIZA.Add(o_T_MAE_TIPO_VENCIMIENTO_POLIZA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_VENCIMIENTO_POLIZA;
                }
            }
        }

        public T_MAE_TIPO_VENCIMIENTO_POLIZA prd_det_TipoVencPoliza(T_MAE_TIPO_VENCIMIENTO_POLIZA o_MAE_TIPO_VENCIMIENTO_POLIZA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_det_TipoVencPoliza", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoVencPoliza", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TIPO_VENCIMIENTO_POLIZA.XTIPO_VENCIMIENTO_POLIZA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_TipoVencPoliza", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_VENCIMIENTO_POLIZA obj_TMAE_TIPO_VENCIMIENTO_POLIZA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_VENCIMIENTO_POLIZA = new T_MAE_TIPO_VENCIMIENTO_POLIZA();
                        obj_TMAE_TIPO_VENCIMIENTO_POLIZA.ID_TIPO_VENCIMIENTO_POLIZA = 0;
                        obj_TMAE_TIPO_VENCIMIENTO_POLIZA.XTIPO_VENCIMIENTO_POLIZA = CShrapEncryption.EncryptString(dr["ID_TIPO_VENCIMIENTO_POLIZA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_VENCIMIENTO_POLIZA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_VENCIMIENTO_POLIZA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_VENCIMIENTO_POLIZA;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_TipoVencPoliza(T_MAE_TIPO_VENCIMIENTO_POLIZA o_TMAE_TIPO_VENCIMIENTO_POLIZA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_TipoVencPoliza", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_VENCIMIENTO_POLIZA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_VENCIMIENTO_POLIZA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_VENCIMIENTO_POLIZA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_VENCIMIENTO_POLIZA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_VENCIMIENTO_POLIZA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_VENCIMIENTO_POLIZA.FEC_ACT;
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

        public Dictionary<string, object> prd_actualiza_TipoVencPoliza(T_MAE_TIPO_VENCIMIENTO_POLIZA o_TMAE_TIPO_VENCIMIENTO_POLIZA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_TipoVencPoliza", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoVencPoliza", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_VENCIMIENTO_POLIZA.XTIPO_VENCIMIENTO_POLIZA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_VENCIMIENTO_POLIZA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_VENCIMIENTO_POLIZA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_VENCIMIENTO_POLIZA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_VENCIMIENTO_POLIZA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_VENCIMIENTO_POLIZA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_VENCIMIENTO_POLIZA.FEC_ACT;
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
