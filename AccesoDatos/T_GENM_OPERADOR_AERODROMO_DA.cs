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
    public class T_GENM_OPERADOR_AERODROMO_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERT_SERVICIOS_AYUDA(T_GENM_OPERADOR_AERODROMO o_TGENM_OPERADOR_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_UPDATE_OPERADOR_AERODROMO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OPERADOR_AERODROMO.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OPERADOR_AERODROMO.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OPERADOR_AERODROMO.XID_ESTADO_AUTO_CERT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_RD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERADOR_AERODROMO.RD);                    
                    cmd.Parameters.Add("In_Fec_Resolucion", OracleDbType.Date, ParameterDirection.Input).Value = (o_TGENM_OPERADOR_AERODROMO.FEC_RD.Year == 1 || DataUtil.DateToStrDMY(o_TGENM_OPERADOR_AERODROMO.FEC_RD).Equals(string.Empty)) ? (DateTime?)null : o_TGENM_OPERADOR_AERODROMO.FEC_RD;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = (o_TGENM_OPERADOR_AERODROMO.FEC_INICIO.Year == 1 || DataUtil.DateToStrDMY(o_TGENM_OPERADOR_AERODROMO.FEC_INICIO).Equals(string.Empty)) ? Convert.ToDateTime(DataUtil.DateToStrDMY(o_TGENM_OPERADOR_AERODROMO.FEC_INICIO)) : o_TGENM_OPERADOR_AERODROMO.FEC_INICIO;
                    cmd.Parameters.Add("In_Fec_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = (o_TGENM_OPERADOR_AERODROMO.FEC_VENCIMIENTO.Year == 1 || DataUtil.DateToStrDMY(o_TGENM_OPERADOR_AERODROMO.FEC_VENCIMIENTO).Equals(string.Empty)) ? (DateTime?)null : o_TGENM_OPERADOR_AERODROMO.FEC_VENCIMIENTO;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_OPERADOR_AERODROMO.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERADOR_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OPERADOR_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value =  Convert.ToInt16(o_TGENM_OPERADOR_AERODROMO.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Nom_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_OPERADOR_AERODROMO.NOM_FILE);
                    cmd.Parameters.Add("In_Id_Titular", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OPERADOR_AERODROMO.XID_TITULARIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Uso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OPERADOR_AERODROMO.XID_USO, VariablesWeb.AuthKey);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }
        public Dictionary<string, object> prd_update_archivo_rd(T_GENM_OPERADOR_AERODROMO o_TGENM_OPERADOR_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_update_archivo_rd", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_OPERADOR_AERODROMO.NOM_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_OPERADOR_AERODROMO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_OPERADOR_AERODROMO.FEC_ACT;
                    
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
