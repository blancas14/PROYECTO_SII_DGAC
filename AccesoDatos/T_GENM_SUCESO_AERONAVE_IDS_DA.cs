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
    public class T_GENM_SUCESO_AERONAVE_IDS_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_suceso_ids(T_GENM_SUCESO_AERONAVE_IDS o_T_GENM_SUCESO_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_inserta_suceso_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_AERONAVE_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Obs_Suceso_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.OBS_SUCESO_1.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Causa_Fallo_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.XID_CAUSA_FALLO_IDS == null ? o_T_GENM_SUCESO_AERONAVE_IDS.XID_CAUSA_FALLO_IDS : CShrapEncryption.DecryptString(o_T_GENM_SUCESO_AERONAVE_IDS.XID_CAUSA_FALLO_IDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_SUCESO_AERONAVE_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Suceso_Aer_IDS", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());
                    result.Add("Id_Suceso_Aer_IDS", cmd.Parameters[8].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_update_suceso_ids(T_GENM_SUCESO_AERONAVE_IDS o_T_GENM_SUCESO_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_update_suceso_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suceso_Aer_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_AERONAVE_IDS.XID_SUCESO_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_SUCESO_AERONAVE_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Obs_Suceso_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.OBS_SUCESO_1.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Causa_Fallo_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.XID_CAUSA_FALLO_IDS == null ? o_T_GENM_SUCESO_AERONAVE_IDS.XID_CAUSA_FALLO_IDS : CShrapEncryption.DecryptString(o_T_GENM_SUCESO_AERONAVE_IDS.XID_CAUSA_FALLO_IDS, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_SUCESO_AERONAVE_IDS.FLG_ESTADO).ToString();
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

        public Dictionary<string, object> prd_inserta_archivo_suceso_ids(T_GENM_SUCESO_AERONAVE_IDS o_T_GENM_SUCESO_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_inserta_archivo_suceso_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.ID_AERONAVE_IDS;
                    cmd.Parameters.Add("In_Obs_Suceso_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.OBS_SUCESO_1.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Causa_Fallo_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.ID_CAUSA_FALLO_IDS;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_SUCESO_AERONAVE_IDS.FEC_REG;                    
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
