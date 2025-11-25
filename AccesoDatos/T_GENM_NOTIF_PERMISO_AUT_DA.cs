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
    public class T_GENM_NOTIF_PERMISO_AUT_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_NOTIF_PERMISO_AUT(T_GENM_NOTIF_PERMISO_AUT o_T_GENM_NOTIF_PERMISO_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERT_NOTIF_PERMISO_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_GENM_NOTIF_PERMISO_AUT.XID_PERMISO_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_CorreoPara", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_T_GENM_NOTIF_PERMISO_AUT.CORREO_PARA);
                    cmd.Parameters.Add("In_CorreoCC", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_T_GENM_NOTIF_PERMISO_AUT.CORREO_CC);
                    cmd.Parameters.Add("In_Flg_Adjunto", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_NOTIF_PERMISO_AUT.FILE_SOLICITUD_ADJUNTO).ToString();

                    cmd.Parameters.Add("In_Flg_AMHS", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_NOTIF_PERMISO_AUT.FLG_AMHS).ToString();
                    cmd.Parameters.Add("In_Flg_ConstanciaPV", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_NOTIF_PERMISO_AUT.FLG_CONSTANCIA_PV).ToString();

                    cmd.Parameters.Add("In_Flg_Coments", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_NOTIF_PERMISO_AUT.FLG_INCLUD_COMENTS).ToString();
                    cmd.Parameters.Add("In_Asunto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_T_GENM_NOTIF_PERMISO_AUT.ASUNTO);
                    cmd.Parameters.Add("In_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_T_GENM_NOTIF_PERMISO_AUT.MENSAJE);
                    cmd.Parameters.Add("In_Flg_estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_NOTIF_PERMISO_AUT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_USuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_NOTIF_PERMISO_AUT.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_NOTIF_PERMISO_AUT.FEC_REG; ;
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("CONT_PERMISO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());
                    result.Add("XCONT_SOLICITUD_PERMISO",  CShrapEncryption.EncryptString(cmd.Parameters[14].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }
    }
}
