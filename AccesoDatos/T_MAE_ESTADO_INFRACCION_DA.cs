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
    public class T_MAE_ESTADO_INFRACCION_DA : BaseConexion
    {

        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_estado_Infraccion(T_MAE_ESTADO_INFRACCION o_TMAE_ESTADO_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_estado_Infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_ESTADO_INFRACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.FEC_ACT;
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.COLOR.ToString();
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

        public Dictionary<string, object> prd_actualiza_estado_Infraccion(T_MAE_ESTADO_INFRACCION o_TMAE_ESTADO_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_estado_Infrac", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estado_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_ESTADO_INFRACCION.XID_ESTADO_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_ESTADO_INFRACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.FEC_ACT;
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ESTADO_INFRACCION.COLOR.ToUpper();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public T_MAE_ESTADO_INFRACCION prd_det_estado_infraccion(T_MAE_ESTADO_INFRACCION o_TMAE_ESTADO_INFRACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_estado_infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estado_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_ESTADO_INFRACCION.XID_ESTADO_INFRACCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Estado_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_ESTADO_INFRACCION obj_TMAE_ESTADO_INFRACCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_ESTADO_INFRACCION = new T_MAE_ESTADO_INFRACCION();
                        obj_TMAE_ESTADO_INFRACCION.ID_ESTADO_INFRACCION = 0;
                        obj_TMAE_ESTADO_INFRACCION.XID_ESTADO_INFRACCION = CShrapEncryption.EncryptString(dr["ID_ESTADO_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ESTADO_INFRACCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_ESTADO_INFRACCION.COLOR = dr["COLOR"].ToString().Trim();
                        obj_TMAE_ESTADO_INFRACCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_ESTADO_INFRACCION.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_ESTADO_INFRACCION;

                }
            }
        }

        public List<T_MAE_ESTADO_INFRACCION> prd_select_estado_infraccion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_select_estado_infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Estado_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_INFRACCION> l_MAE_ESTADO_INFRACCION = new List<T_MAE_ESTADO_INFRACCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_INFRACCION o_TMAE_ESTADO_INFRACCION = new T_MAE_ESTADO_INFRACCION();
                        o_TMAE_ESTADO_INFRACCION.XID_ESTADO_INFRACCION = CShrapEncryption.EncryptString(dr["ID_ESTADO_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ESTADO_INFRACCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESTADO_INFRACCION.Add(o_TMAE_ESTADO_INFRACCION);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_INFRACCION;
                }
            }
        }


        public List<T_MAE_ESTADO_INFRACCION> prd_sel_pag_estado_infraccion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_estado_infraccion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    //cmd.Parameters.Add("In_color", OracleDbType.Varchar2, ParameterDirection.Input).Value = color.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Estado_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_INFRACCION> l_MAE_ESTADO_INFRACCION = new List<T_MAE_ESTADO_INFRACCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_INFRACCION o_T_MAE_ESTADO_INFRACCION = new T_MAE_ESTADO_INFRACCION();
                        o_T_MAE_ESTADO_INFRACCION = new T_MAE_ESTADO_INFRACCION();
                        o_T_MAE_ESTADO_INFRACCION.XID_ESTADO_INFRACCION = CShrapEncryption.EncryptString(dr["ID_ESTADO_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_ESTADO_INFRACCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_ESTADO_INFRACCION.COLOR = dr["COLOR"].ToString().Trim();
                        o_T_MAE_ESTADO_INFRACCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_ESTADO_INFRACCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_ESTADO_INFRACCION.Add(o_T_MAE_ESTADO_INFRACCION);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_INFRACCION;
                }
            }
        }



    }
}
