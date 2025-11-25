using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_GEND_REVISION_PAC_DS_DA : BaseConexion
    {
        public Dictionary<string, object> prd_insertar_rev_pac_ds(T_GENM_PAC_DS o_T_GENM_PAC_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PAC_VIGILANCIA.prd_insertar_rev_pac_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Revision_Pac_Ds", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Envio", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Estado_Pac", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Num_Oficio", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Num_Pac", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PAC_DS.ID_OFICIO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PAC_DS.o_T_GEND_DISCREPANCIA_PAC_DS.ID_DISCREPANCIA;
                    cmd.Parameters.Add("In_Id_Discrepancia_Pac_Ds", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PAC_DS.o_T_GEND_DISCREPANCIA_PAC_DS.ID_DISCREPANCIA_PAC_DS;
                    cmd.Parameters.Add("In_Id_Estado_Pac_Ds", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PAC_DS.o_T_GEND_REVISION_PAC_DS.ID_ESTADO_REV_PAC_DS;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_PAC_DS.o_T_GEND_REVISION_PAC_DS.COMENTARIO;
                    cmd.Parameters.Add("In_Flg_Enviar", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_GENM_PAC_DS.FLG_ENVIAR);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_PAC_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_PAC_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_PAC_DS.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Revision_Pac_Ds", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("envio", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("Id_Estado_Pac", cmd.Parameters[4].Value.ToString().Trim());
                    result.Add("Numero_Oficio", cmd.Parameters[5].Value.ToString().Trim());
                    result.Add("Numero_Pac", cmd.Parameters[6].Value.ToString().Trim());

                    return result;


                }
            }

        }
    }
}
