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
    public class T_MAE_TIPO_RESULTADO_EXAMEN_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_RESULTADO_EXAMEN> prd_sel_pag_tip_result_exa(string txtDescripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tip_result_exa", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtDescripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_tip_result_exa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_RESULTADO_EXAMEN> l_MAE_TIPO_RESULTADO_EXAMEN = new List<T_MAE_TIPO_RESULTADO_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_RESULTADO_EXAMEN o_MAE_TIPO_RESULTADO_EXAMEN = new T_MAE_TIPO_RESULTADO_EXAMEN();
                        o_MAE_TIPO_RESULTADO_EXAMEN.XID_TIPO_RESULTADO_EXAMEN = CShrapEncryption.EncryptString(dr["ID_TIPO_RESULTADO_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_RESULTADO_EXAMEN.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_TIPO_RESULTADO_EXAMEN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_MAE_TIPO_RESULTADO_EXAMEN.FLG_EDITAR = dr["FLG_EDITAR"].ToString().Trim();
                        o_MAE_TIPO_RESULTADO_EXAMEN.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_RESULTADO_EXAMEN.Add(o_MAE_TIPO_RESULTADO_EXAMEN);
                    }

                    cn.Close();
                    return l_MAE_TIPO_RESULTADO_EXAMEN;
                }
            }
        }

        public List<T_MAE_TIPO_RESULTADO_EXAMEN> prd_select_tip_result_exa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_tip_result_exa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_tip_result_exa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TIPO_RESULTADO_EXAMEN> l_MAE_TIPO_RESULTADO_EXAMEN = new List<T_MAE_TIPO_RESULTADO_EXAMEN>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_RESULTADO_EXAMEN obj_TMAE_TIPO_RESULTADO_EXAMEN = new T_MAE_TIPO_RESULTADO_EXAMEN();
                        obj_TMAE_TIPO_RESULTADO_EXAMEN.XID_TIPO_RESULTADO_EXAMEN = CShrapEncryption.EncryptString(dr["ID_TIPO_RESULTADO_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_RESULTADO_EXAMEN.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_RESULTADO_EXAMEN.Add(obj_TMAE_TIPO_RESULTADO_EXAMEN);
                    }

                    cn.Close();
                    return l_MAE_TIPO_RESULTADO_EXAMEN;

                }
            }
        }

        public T_MAE_TIPO_RESULTADO_EXAMEN prd_det_tip_result_exa(T_MAE_TIPO_RESULTADO_EXAMEN o_T_MAE_TIPO_RESULTADO_EXAMEN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_tip_result_exa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Resultado_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_MAE_TIPO_RESULTADO_EXAMEN.XID_TIPO_RESULTADO_EXAMEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_tip_result_exa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_TIPO_RESULTADO_EXAMEN.ID_TIPO_RESULTADO_EXAMEN = 0;
                        o_T_MAE_TIPO_RESULTADO_EXAMEN.XID_TIPO_RESULTADO_EXAMEN = CShrapEncryption.EncryptString(dr["ID_TIPO_RESULTADO_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_RESULTADO_EXAMEN.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_RESULTADO_EXAMEN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_RESULTADO_EXAMEN.FLG_EDITAR = dr["FLG_EDITAR"].ToString().Trim();
                        o_T_MAE_TIPO_RESULTADO_EXAMEN.DES_FLAG_ESTADO = dr["DES_FLAG_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return o_T_MAE_TIPO_RESULTADO_EXAMEN;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_tip_result_exa(T_MAE_TIPO_RESULTADO_EXAMEN o_T_MAE_TIPO_RESULTADO_EXAMEN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_tip_result_exa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_TIPO_RESULTADO_EXAMEN.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_TIPO_RESULTADO_EXAMEN.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_TIPO_RESULTADO_EXAMEN.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_TIPO_RESULTADO_EXAMEN.FEC_REG;                    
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

        public Dictionary<string, object> prd_actualiza_tip_result_exa(T_MAE_TIPO_RESULTADO_EXAMEN o_T_MAE_TIPO_RESULTADO_EXAMEN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_tip_result_exa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Resultado_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_MAE_TIPO_RESULTADO_EXAMEN.XID_TIPO_RESULTADO_EXAMEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_TIPO_RESULTADO_EXAMEN.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_TIPO_RESULTADO_EXAMEN.FLG_ESTADO).ToString();                    
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_TIPO_RESULTADO_EXAMEN.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_TIPO_RESULTADO_EXAMEN.FEC_ACT;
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
