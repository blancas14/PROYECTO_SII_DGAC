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

namespace AccesoDatos
{
    public class T_GENM_RESULTADO_EXAMEN_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_resultado_exam(T_GENM_RESULTADO_EXAMEN o_T_GENM_RESULTADO_EXAMEN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_inserta_resultado_exam", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Eval_Nro_Ficha", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_RESULTADO_EXAMEN.EVAL_NRO_FICHA;
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RESULTADO_EXAMEN.ID_LOCAL_MEDICO;
                    cmd.Parameters.Add("In_Flg_Evaluacion", OracleDbType.Char, ParameterDirection.Input).Value = o_T_GENM_RESULTADO_EXAMEN.FLG_EVALUACION;
                    cmd.Parameters.Add("In_Cod_Examen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_RESULTADO_EXAMEN.COD_EXAMEN.ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Resultado_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RESULTADO_EXAMEN.ID_TIPO_RESULTADO_EXAMEN;
                    cmd.Parameters.Add("In_Obs_Examen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_RESULTADO_EXAMEN.OBS_EXAMEN.ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Control_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RESULTADO_EXAMEN.ID_TIPO_CONTROL_MEDICO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RESULTADO_EXAMEN.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_RESULTADO_EXAMEN.FEC_REG;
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
