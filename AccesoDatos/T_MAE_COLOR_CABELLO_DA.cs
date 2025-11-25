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
    public class T_MAE_COLOR_CABELLO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite paginar los registros del color de cabello*/

        public List<T_MAE_COLOR_CABELLO> prd_sel_pag_color_cabello(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_color_cabello", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_color_cabello", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_COLOR_CABELLO> l_MAE_COLOR_CABELLO = new List<T_MAE_COLOR_CABELLO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_COLOR_CABELLO o_T_MAE_COLOR_CABELLO = new T_MAE_COLOR_CABELLO();
                        o_T_MAE_COLOR_CABELLO.XID_COLOR_CABELLO = CShrapEncryption.EncryptString(dr["ID_COLOR_CABELLO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_COLOR_CABELLO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_COLOR_CABELLO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_COLOR_CABELLO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_COLOR_CABELLO.Add(o_T_MAE_COLOR_CABELLO);
                    }

                    cn.Close();
                    return l_MAE_COLOR_CABELLO;
                }
            }
        }

        public T_MAE_COLOR_CABELLO prd_det_color_cabello(T_MAE_COLOR_CABELLO o_MAE_COLOR_CABELLO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_color_cabello", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ColorCabello", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_COLOR_CABELLO.XID_COLOR_CABELLO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Color_Cabello", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_COLOR_CABELLO obj_TMAE_COLOR_CABELLO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_COLOR_CABELLO = new T_MAE_COLOR_CABELLO();
                        obj_TMAE_COLOR_CABELLO.ID_COLOR_CABELLO = 0;
                        obj_TMAE_COLOR_CABELLO.XID_COLOR_CABELLO = CShrapEncryption.EncryptString(dr["ID_COLOR_CABELLO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_COLOR_CABELLO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_COLOR_CABELLO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_COLOR_CABELLO.FLG_EDITAR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EDITAR"].ToString().Trim()));
                        obj_TMAE_COLOR_CABELLO.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_COLOR_CABELLO;

                }
            }
        }

        public List<T_MAE_COLOR_CABELLO> prd_select_color_cabello()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_color_cabello", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Color_cabello", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_COLOR_CABELLO> l_MAE_COLOR_CABELLO = new List<T_MAE_COLOR_CABELLO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_COLOR_CABELLO o_TMAE_COLOR_CABELLO = new T_MAE_COLOR_CABELLO();
                        o_TMAE_COLOR_CABELLO.XID_COLOR_CABELLO = CShrapEncryption.EncryptString(dr["ID_COLOR_CABELLO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_COLOR_CABELLO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_COLOR_CABELLO.Add(o_TMAE_COLOR_CABELLO);
                    }

                    cn.Close();
                    return l_MAE_COLOR_CABELLO;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_color_cabello(T_MAE_COLOR_CABELLO o_TMAE_COLOR_CABELLO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_color_cabello", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_COLOR_CABELLO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_COLOR_CABELLO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_COLOR_CABELLO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_COLOR_CABELLO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_COLOR_CABELLO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_COLOR_CABELLO.FEC_ACT;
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
        public Dictionary<string, object> prd_actualiza_color_cabello(T_MAE_COLOR_CABELLO o_TMAE_COLOR_CABELLO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_color_cabello", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ColorCabello", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_COLOR_CABELLO.XID_COLOR_CABELLO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_COLOR_CABELLO.DESCRIPCION.ToUpper();

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_COLOR_CABELLO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_COLOR_CABELLO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_COLOR_CABELLO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_COLOR_CABELLO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_COLOR_CABELLO.FEC_ACT;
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
