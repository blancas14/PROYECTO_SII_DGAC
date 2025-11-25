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

namespace AccesoDatos
{
    public class T_GENM_CONSULTA_WWSS_SERVICE_DA : BaseConexion
    {

        //APLICADO DESDE EL MÓDULO CONSULTAS PIDE

        public Dictionary<string, object> PRD_INSERT_CONSULTA_WWSS_SERVICE(T_GENM_CONSULTA_WWSS_SERVICE o_GENM_CONSULTA_WWSS_SERVICE)
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ACCESO_WWSS_SERVICE.PRD_INSERT_CONSULTA_WWSS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_wwss_service", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_CONSULTA_WWSS_SERVICE.ID_WWSS_SERVICE;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_CONSULTA_WWSS_SERVICE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Str_Dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_CONSULTA_WWSS_SERVICE.STR_DATO;
                    cmd.Parameters.Add("In_Fec_Consulta", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_CONSULTA_WWSS_SERVICE.FEC_CONSULTA;
                    cmd.Parameters.Add("In_Flg_Exito", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_CONSULTA_WWSS_SERVICE.FLG_EXITO).ToString();
                    cmd.Parameters.Add("In_Str_Error", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_CONSULTA_WWSS_SERVICE.STR_ERROR);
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

        //APLICADO DESDE CUALQUIER MÓDULO DIFERENTE AL CONSULTAS PIDE
        public Dictionary<string, object> PRD_INSERT_CONSULTA_WWSS_ALL(T_GENM_CONSULTA_WWSS_SERVICE o_GENM_CONSULTA_WWSS_SERVICE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ACCESO_WWSS_SERVICE.PRD_INSERT_CONSULTA_WWSS_ALL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_wwss_service", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_CONSULTA_WWSS_SERVICE.ID_WWSS_SERVICE;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_CONSULTA_WWSS_SERVICE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Str_Dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_CONSULTA_WWSS_SERVICE.STR_DATO;
                    cmd.Parameters.Add("In_Fec_Consulta", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_CONSULTA_WWSS_SERVICE.FEC_CONSULTA;
                    cmd.Parameters.Add("In_Flg_Exito", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_CONSULTA_WWSS_SERVICE.FLG_EXITO).ToString();
                    cmd.Parameters.Add("In_Str_Error", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_CONSULTA_WWSS_SERVICE.STR_ERROR);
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
    }
}
