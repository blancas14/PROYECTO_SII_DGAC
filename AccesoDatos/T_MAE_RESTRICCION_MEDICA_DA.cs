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
    public class T_MAE_RESTRICCION_MEDICA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_RESTRICCION_MEDICA> prd_sel_pag_restric_medica(string txtDescripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_restric_medica", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtDescripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Restriccion_Medica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_RESTRICCION_MEDICA> l_MAE_ESTADO_DISCREPANCIA_DS = new List<T_MAE_RESTRICCION_MEDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_RESTRICCION_MEDICA o_MAE_RESTRICCION_MEDICA = new T_MAE_RESTRICCION_MEDICA();
                        o_MAE_RESTRICCION_MEDICA.XID_RESTRICCION_MEDICA = CShrapEncryption.EncryptString(dr["ID_RESTRICCION_MEDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_RESTRICCION_MEDICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_RESTRICCION_MEDICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_MAE_RESTRICCION_MEDICA.FLG_EDITAR = dr["FLG_EDITAR"].ToString().Trim();
                        o_MAE_RESTRICCION_MEDICA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_ESTADO_DISCREPANCIA_DS.Add(o_MAE_RESTRICCION_MEDICA);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_DISCREPANCIA_DS;
                }
            }
        }

        public List<T_MAE_RESTRICCION_MEDICA> prd_select_restric_medica()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_restric_medica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Restriccion_Medica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_RESTRICCION_MEDICA> l_TMAE_RESTRICCION_MEDICA = new List<T_MAE_RESTRICCION_MEDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_RESTRICCION_MEDICA obj_TMAE_RESTRICCION_MEDICA = new T_MAE_RESTRICCION_MEDICA();
                        obj_TMAE_RESTRICCION_MEDICA.XID_RESTRICCION_MEDICA = CShrapEncryption.EncryptString(dr["ID_RESTRICCION_MEDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_RESTRICCION_MEDICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_TMAE_RESTRICCION_MEDICA.Add(obj_TMAE_RESTRICCION_MEDICA);
                    }

                    cn.Close();
                    return l_TMAE_RESTRICCION_MEDICA;

                }
            }
        }

        public T_MAE_RESTRICCION_MEDICA prd_det_restric_medica(T_MAE_RESTRICCION_MEDICA o_T_MAE_RESTRICCION_MEDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_restric_medica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Restriccion_Medica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_MAE_RESTRICCION_MEDICA.XID_RESTRICCION_MEDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Restriccion_Medica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_RESTRICCION_MEDICA.ID_RESTRICCION_MEDICA = 0;
                        o_T_MAE_RESTRICCION_MEDICA.XID_RESTRICCION_MEDICA = CShrapEncryption.EncryptString(dr["ID_RESTRICCION_MEDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_RESTRICCION_MEDICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_RESTRICCION_MEDICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_RESTRICCION_MEDICA.FLG_EDITAR = dr["FLG_EDITAR"].ToString().Trim();
                        o_T_MAE_RESTRICCION_MEDICA.DES_FLAG_ESTADO = dr["DES_FLAG_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return o_T_MAE_RESTRICCION_MEDICA;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_restric_medica(T_MAE_RESTRICCION_MEDICA o_T_MAE_RESTRICCION_MEDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_restric_medica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_RESTRICCION_MEDICA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_RESTRICCION_MEDICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_RESTRICCION_MEDICA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_RESTRICCION_MEDICA.FEC_REG;                    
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

        public Dictionary<string, object> prd_actualiza_restric_medica(T_MAE_RESTRICCION_MEDICA o_T_MAE_RESTRICCION_MEDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_restric_medica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Restriccion_Medica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_MAE_RESTRICCION_MEDICA.XID_RESTRICCION_MEDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_RESTRICCION_MEDICA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_RESTRICCION_MEDICA.FLG_ESTADO).ToString();                    
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_RESTRICCION_MEDICA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_RESTRICCION_MEDICA.FEC_ACT;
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
