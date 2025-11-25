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
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_DOC_DISC_MEDICO_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_doc_discrepancia(T_GENM_DOC_DISC_MEDICO o_TGENM_DOCUMENTO_DISCREPANCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_inserta_doc_discrepancia", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Docu_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_DOCUMENTO_DISCREPANCIA.ID_TIPO_DOCU_DISCREPANCIA);
                    cmd.Parameters.Add("In_Id_Tipo_Documento_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_DOCUMENTO_DISCREPANCIA.ID_TIPO_DOCUMENTO_DS);
                    cmd.Parameters.Add("In_Id_Discrepancia_Medico", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.XID_DISCREPANCIA_MEDICO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Fec_Documento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_DOCUMENTO;
                    cmd.Parameters.Add("In_Fec_Extension", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_TGENM_DOCUMENTO_DISCREPANCIA.XFEC_EXTENSION);
                    cmd.Parameters.Add("In_Nro_Doc", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_DOCUMENTO_DISCREPANCIA.NRO_DOC).ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DOCUMENTO_DISCREPANCIA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DOCUMENTO_DISCREPANCIA.FEC_REG;
                    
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
