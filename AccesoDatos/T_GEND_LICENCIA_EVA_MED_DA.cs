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
    public class T_GEND_LICENCIA_EVA_MED_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_licen_eval_med(T_GEND_LICENCIA_EVA_MED o_TGEND_LICENCIA_EVA_MED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_inserta_licen_eval_med", cn))
                {
                                        
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_LICENCIA_EVA_MED.XID_LICENCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_LICENCIA_EVA_MED.XID_PERSONAL_AERONAUTICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Res_Eval_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_LICENCIA_EVA_MED.XID_RES_EVAL_EXAMEN.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tramite_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_LICENCIA_EVA_MED.XID_TRAMITE_EVALUACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_LICENCIA_EVA_MED.XID_TIPO_LICENCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Motivo_Eva_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_LICENCIA_EVA_MED.XID_TIPO_MOTIVO_EVA_LIC.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_LICENCIA_EVA_MED.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_LICENCIA_EVA_MED.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_LICENCIA_EVA_MED.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Licencia_Eva_Med", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());
                    result.Add("Id_Licencia_Eva_Med", cmd.Parameters[11].Value.ToString().Trim());
                    
                    return result;

                }
            }
        }
        public Dictionary<string, object> prd_inserta_licen_pandemia(T_GEND_LICENCIA_EVA_MED o_TGEND_LICENCIA_EVA_MED)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_inserta_licen_pandemia", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_LICENCIA_EVA_MED.XID_LICENCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_LICENCIA_EVA_MED.XID_PERSONAL_AERONAUTICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Res_Eval_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_LICENCIA_EVA_MED.XID_RES_EVAL_EXAMEN.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tramite_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGEND_LICENCIA_EVA_MED.XID_TRAMITE_EVALUACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_LICENCIA_EVA_MED.FECHA_VENCIMIENTO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_LICENCIA_EVA_MED.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_LICENCIA_EVA_MED.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_LICENCIA_EVA_MED.FEC_REG;
                    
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
