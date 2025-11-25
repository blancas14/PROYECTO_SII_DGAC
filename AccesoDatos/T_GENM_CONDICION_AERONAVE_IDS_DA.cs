using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_CONDICION_AERONAVE_IDS_DA : BaseConexion
    {
        public List<T_GENM_CONDICION_AERONAVE_IDS> prd_lista_condicion_ids()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_lista_condicion_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ids", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONDICION_AERONAVE_IDS> l_MAE_CONDICION_IDS = new List<T_GENM_CONDICION_AERONAVE_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONDICION_AERONAVE_IDS o_MAE_CONDICION_IDS = new T_GENM_CONDICION_AERONAVE_IDS();
                        o_MAE_CONDICION_IDS.ID_CONDICION_IDS = Convert.ToInt32(dr["ID_CONDICION_IDS"].ToString().Trim());
                        o_MAE_CONDICION_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_CONDICION_IDS.XID_CONDICION_IDS = CShrapEncryption.EncryptString(dr["ID_CONDICION_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_CONDICION_IDS.Add(o_MAE_CONDICION_IDS);
                    }

                    cn.Close();
                    return l_MAE_CONDICION_IDS;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_condicion_aer_ids(T_GENM_CONDICION_AERONAVE_IDS o_T_GENM_CONDICION_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_inserta_condicion_aer_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_CONDICION_AERONAVE_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Condicion_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_CONDICION_AERONAVE_IDS.XID_CONDICION_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Situacion_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_CONDICION_AERONAVE_IDS.XID_SITUACION_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CONDICION_AERONAVE_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_CONDICION_AERONAVE_IDS.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_CONDICION_AERONAVE_IDS.FLG_ESTADO).ToString();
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

        public Dictionary<string, object> prd_update_condicion_aer_ids(T_GENM_CONDICION_AERONAVE_IDS o_T_GENM_CONDICION_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_update_condicion_aer_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Condicion_Aer_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_CONDICION_AERONAVE_IDS.XID_CONDICION_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_CONDICION_AERONAVE_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Condicion_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_CONDICION_AERONAVE_IDS.XID_CONDICION_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Situacion_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_CONDICION_AERONAVE_IDS.XID_SITUACION_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_CONDICION_AERONAVE_IDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_CONDICION_AERONAVE_IDS.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_CONDICION_AERONAVE_IDS.FLG_ESTADO).ToString();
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

        public List<T_GENM_CONDICION_AERONAVE_IDS> prd_lista_condicion_aer_ids(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_lista_condicion_aer_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Ids", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONDICION_AERONAVE_IDS> l_MAE_CONDICION_IDS = new List<T_GENM_CONDICION_AERONAVE_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONDICION_AERONAVE_IDS o_MAE_CONDICION_IDS = new T_GENM_CONDICION_AERONAVE_IDS();
                        o_MAE_CONDICION_IDS.XID_CONDICION_AERONAVE_IDS = ((DataUtil.ObjectToStringTryParse(dr["ID_CONDICION_AERONAVE_IDS"]).Trim().Equals(string.Empty)) ? string.Empty : (CShrapEncryption.EncryptString(dr["ID_CONDICION_AERONAVE_IDS"].ToString().Trim(), VariablesWeb.AuthKey)));
                        o_MAE_CONDICION_IDS.XID_SITUACION_IDS = ((DataUtil.ObjectToStringTryParse(dr["ID_SITUACION_IDS"]).Trim().Equals(string.Empty)) ? string.Empty : (CShrapEncryption.EncryptString(dr["ID_SITUACION_IDS"].ToString().Trim(), VariablesWeb.AuthKey)));
                        o_MAE_CONDICION_IDS.XID_CONDICION_IDS = CShrapEncryption.EncryptString(dr["ID_CONDICION_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_CONDICION_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        
                        l_MAE_CONDICION_IDS.Add(o_MAE_CONDICION_IDS);
                    }

                    cn.Close();
                    return l_MAE_CONDICION_IDS;
                }
            }
        }

    }
}
