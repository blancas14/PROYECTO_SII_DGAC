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
    public class T_GENM_EMISION_PV_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERT_EMISION_PV(T_GENM_EMISION_PV o_TGENM_EMISION_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERT_EMISION_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PermisoVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_TGENM_EMISION_PV.XID_PERMISO_VUELO, VariablesWeb.AuthKey) );
                    cmd.Parameters.Add("In_Cont_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_TGENM_EMISION_PV.XCONT_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_PV", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_EMISION_PV.NUMERACION);
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_TGENM_EMISION_PV.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Obs_Permiso_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_EMISION_PV.OBS_EMISION);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_EMISION_PV.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EMISION_PV.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EMISION_PV.FEC_REG;
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_EMISION_PV", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());
                    result.Add("ID_EMISION_PV", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_REMOVE_EMISION_PV(T_GENM_EMISION_PV o_TGENM_EMISION_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_REMOVE_EMISION_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Emision_PV", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_TGENM_EMISION_PV.XID_EMISION_PV, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;
                }
            }
        }
    }
}
