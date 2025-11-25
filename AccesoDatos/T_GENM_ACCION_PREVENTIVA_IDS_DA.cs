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
    public class T_GENM_ACCION_PREVENTIVA_IDS_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_preventiva_ids(T_GENM_ACCION_PREVENTIVA_IDS o_T_GENM_ACCION_PREVENTIVA_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_inserta_preventiva_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ACCION_PREVENTIVA_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Cargo_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ACCION_PREVENTIVA_IDS.XID_CARGO_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nro_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.NRO_LICENCIA == null ? "" : o_T_GENM_ACCION_PREVENTIVA_IDS.NRO_LICENCIA.Trim().ToUpper();
                    cmd.Parameters.Add("In_Certificado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.CERTIFICADO == null ? "" : o_T_GENM_ACCION_PREVENTIVA_IDS.CERTIFICADO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.NOMBRE == null ? "" : o_T_GENM_ACCION_PREVENTIVA_IDS.NOMBRE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Obs_Preventiva_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.OBS_PREVENTIVA_1 == null ? "" : o_T_GENM_ACCION_PREVENTIVA_IDS.OBS_PREVENTIVA_1.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_ACCION_PREVENTIVA_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.XID_PERSONA_JURIDICA == null ? o_T_GENM_ACCION_PREVENTIVA_IDS.XID_PERSONA_JURIDICA : CShrapEncryption.DecryptString(o_T_GENM_ACCION_PREVENTIVA_IDS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);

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

        public Dictionary<string, object> prd_update_preventiva_ids(T_GENM_ACCION_PREVENTIVA_IDS o_T_GENM_ACCION_PREVENTIVA_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_update_preventiva_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Accion_Preven_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ACCION_PREVENTIVA_IDS.XID_ACCION_PREVENTIVA_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ACCION_PREVENTIVA_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Cargo_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ACCION_PREVENTIVA_IDS.XID_CARGO_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nro_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.NRO_LICENCIA == null ? "" : o_T_GENM_ACCION_PREVENTIVA_IDS.NRO_LICENCIA.Trim().ToUpper();
                    cmd.Parameters.Add("In_Certificado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.CERTIFICADO == null ? "" : o_T_GENM_ACCION_PREVENTIVA_IDS.CERTIFICADO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.NOMBRE == null ? "" : o_T_GENM_ACCION_PREVENTIVA_IDS.NOMBRE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Obs_Preventiva_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.OBS_PREVENTIVA_1 == null ? "" : o_T_GENM_ACCION_PREVENTIVA_IDS.OBS_PREVENTIVA_1.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_ACCION_PREVENTIVA_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ACCION_PREVENTIVA_IDS.XID_PERSONA_JURIDICA == null ? o_T_GENM_ACCION_PREVENTIVA_IDS.XID_PERSONA_JURIDICA : CShrapEncryption.DecryptString(o_T_GENM_ACCION_PREVENTIVA_IDS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());
                    return result;

                }
            }
        }

    }
}
