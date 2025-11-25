using Entidades;
using Oracle.ManagedDataAccess.Client;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_MAE_ESPECIALIDAD_MEDICO_DA : BaseConexion
    {
        public List<T_MAE_ESPECIALIDAD_MEDICO> Prd_Select_Especialidad_Medico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_SELECT_ESPECIALIDAD_MEDIC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESPECIALIDAD_MEDICO> l_MAE_ESPECIALIDAD_MEDICO = new List<T_MAE_ESPECIALIDAD_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESPECIALIDAD_MEDICO o_MAE_ESPECIALIDAD_MEDICO = new T_MAE_ESPECIALIDAD_MEDICO();
                        o_MAE_ESPECIALIDAD_MEDICO.XID_ESPECIALIDAD_MEDICO = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_ESPECIALIDAD_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESPECIALIDAD_MEDICO.Add(o_MAE_ESPECIALIDAD_MEDICO);
                    }

                    cn.Close();
                    return l_MAE_ESPECIALIDAD_MEDICO;
                }
            }
        }

        public List<T_MAE_ESPECIALIDAD_MEDICO> Prd_Sel_Pag_Especialidad_Medico(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_PAG_ESPECIALIDAD_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;                 
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESPECIALIDAD_MEDICO> l_MAE_ESPECIALIDAD_MEDICO = new List<T_MAE_ESPECIALIDAD_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESPECIALIDAD_MEDICO o_T_MAE_ESPECIALIDAD_MEDICO = new T_MAE_ESPECIALIDAD_MEDICO();
                        o_T_MAE_ESPECIALIDAD_MEDICO.XID_ESPECIALIDAD_MEDICO = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_ESPECIALIDAD_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_ESPECIALIDAD_MEDICO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_ESPECIALIDAD_MEDICO.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());                       
                        l_MAE_ESPECIALIDAD_MEDICO.Add(o_T_MAE_ESPECIALIDAD_MEDICO);
                    }

                    cn.Close();
                    return l_MAE_ESPECIALIDAD_MEDICO;
                }
            }
        }

        public T_MAE_ESPECIALIDAD_MEDICO Prd_Det_Especialidad_Medico(T_MAE_ESPECIALIDAD_MEDICO o_MAE_ESPECIALIDAD_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_DET_ESPECIALIDAD_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Especialidad_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_ESPECIALIDAD_MEDICO.XID_ESPECIALIDAD_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_ESPECIALIDAD_MEDICO o_T_MAE_ESPECIALIDAD_MEDICO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_ESPECIALIDAD_MEDICO = new T_MAE_ESPECIALIDAD_MEDICO();
                        o_T_MAE_ESPECIALIDAD_MEDICO.XID_ESPECIALIDAD_MEDICO = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_ESPECIALIDAD_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim(); 
                        o_T_MAE_ESPECIALIDAD_MEDICO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return o_T_MAE_ESPECIALIDAD_MEDICO;
                }
            }
        }

        public Dictionary<string, object> Prd_Inserta_Especialidad_Medico(T_MAE_ESPECIALIDAD_MEDICO o_TMAE_MEDICO_EVALUADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_INSERT_ESPECIALIDAD_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    
                    cn.Close();
                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public Dictionary<string, object> Prd_Actualiza_Especialidad_Medico(T_MAE_ESPECIALIDAD_MEDICO o_TMAE_MEDICO_EVALUADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_UPDATE_ESPECIALIDAD_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Especialidad_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_MEDICO_EVALUADOR.XID_ESPECIALIDAD_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_MEDICO_EVALUADOR.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_MEDICO_EVALUADOR.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    return result;
                }
            }
        }
    }
}
