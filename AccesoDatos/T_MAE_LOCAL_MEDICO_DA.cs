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
    public class T_MAE_LOCAL_MEDICO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite paginar los registros del color de cabello*/

        public List<T_MAE_LOCAL_MEDICO> prd_sel_pag_local_medico(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_local_medico", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_local_medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_LOCAL_MEDICO> l_MAE_LOCAL_MEDICO = new List<T_MAE_LOCAL_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_LOCAL_MEDICO o_T_MAE_LOCAL_MEDICO = new T_MAE_LOCAL_MEDICO();
                        o_T_MAE_LOCAL_MEDICO.XID_LOCAL_MEDICO = CShrapEncryption.EncryptString(dr["ID_LOCAL_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_LOCAL_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_LOCAL_MEDICO.XID_TIPO_CENTRO_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_CENTRO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_LOCAL_MEDICO.DESCRIPCION_CENTRO_MEDICO = dr["DESCRIPCION_CENTRO_MEDICO"].ToString().Trim();
                        o_T_MAE_LOCAL_MEDICO.EMAIL_RESPONSABLE = dr["EMAIL_RESPONSABLE"].ToString().Trim();
                        o_T_MAE_LOCAL_MEDICO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_LOCAL_MEDICO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_LOCAL_MEDICO.Add(o_T_MAE_LOCAL_MEDICO);
                    }

                    cn.Close();
                    return l_MAE_LOCAL_MEDICO;
                }
            }
        }

        public T_MAE_LOCAL_MEDICO prd_det_local_medico(T_MAE_LOCAL_MEDICO o_MAE_LOCAL_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_local_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_local_medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_LOCAL_MEDICO.XID_LOCAL_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_local_Medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_LOCAL_MEDICO obj_T_MAE_LOCAL_MEDICO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_MAE_LOCAL_MEDICO = new T_MAE_LOCAL_MEDICO();
                        obj_T_MAE_LOCAL_MEDICO.ID_LOCAL_MEDICO = 0;
                        obj_T_MAE_LOCAL_MEDICO.XID_LOCAL_MEDICO = CShrapEncryption.EncryptString(dr["ID_LOCAL_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_MAE_LOCAL_MEDICO.XID_TIPO_CENTRO_MEDICO = CShrapEncryption.EncryptString(dr["ID_TIPO_CENTRO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_MAE_LOCAL_MEDICO.DESCRIPCION_CENTRO_MEDICO = dr["DESCRIPCION_CENTRO_MEDICO"].ToString().Trim();
                        obj_T_MAE_LOCAL_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_T_MAE_LOCAL_MEDICO.EMAIL_RESPONSABLE = dr["EMAIL_RESPONSABLE"].ToString().Trim();
                        obj_T_MAE_LOCAL_MEDICO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_T_MAE_LOCAL_MEDICO.FLG_EDITAR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EDITAR"].ToString().Trim()));
                        obj_T_MAE_LOCAL_MEDICO.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_T_MAE_LOCAL_MEDICO;

                }
            }
        }

        public List<T_MAE_LOCAL_MEDICO> prd_select_local_medico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_local_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_local_Medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_LOCAL_MEDICO> l_MAE_LOCAL_MEDICO = new List<T_MAE_LOCAL_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_LOCAL_MEDICO o_TMAE_LOCAL_MEDICO = new T_MAE_LOCAL_MEDICO();
                        o_TMAE_LOCAL_MEDICO.XID_LOCAL_MEDICO = CShrapEncryption.EncryptString(dr["ID_LOCAL_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_LOCAL_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_LOCAL_MEDICO.Add(o_TMAE_LOCAL_MEDICO);
                    }

                    cn.Close();
                    return l_MAE_LOCAL_MEDICO;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_local_medico(T_MAE_LOCAL_MEDICO o_TMAE_LOCAL_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_local_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Id_Centro_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_LOCAL_MEDICO.XID_TIPO_CENTRO_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Email_Responsable", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.EMAIL_RESPONSABLE.ToLower();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_LOCAL_MEDICO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.FEC_ACT;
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

        public Dictionary<string, object> prd_actualiza_local_medico(T_MAE_LOCAL_MEDICO o_TMAE_LOCAL_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_local_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_local_medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_LOCAL_MEDICO.XID_LOCAL_MEDICO, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Id_Centro_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_LOCAL_MEDICO.XID_TIPO_CENTRO_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Email_Responsable", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.EMAIL_RESPONSABLE.ToLower();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_LOCAL_MEDICO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_LOCAL_MEDICO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }
    }
}
