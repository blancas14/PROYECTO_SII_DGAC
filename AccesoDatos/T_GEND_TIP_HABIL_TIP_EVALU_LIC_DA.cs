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
    public class T_GEND_TIP_HABIL_TIP_EVALU_LIC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_gend_tip_habil_evaluacion(T_GEND_TIP_HABIL_TIP_EVALU_LIC o_TGEND_TIP_HABIL_TIP_EVALU_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_gend_tip_hab_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_HABIL_TIP_EVALU_LIC.XID_TIPO_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_HABIL_TIP_EVALU_LIC.XID_TIPO_EVALUACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_TIP_HABIL_TIP_EVALU_LIC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TIP_HABIL_TIP_EVALU_LIC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TIP_HABIL_TIP_EVALU_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TIP_HABIL_TIP_EVALU_LIC.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TIP_HABIL_TIP_EVALU_LIC.FEC_ACT;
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

        public List<T_MAE_TIPO_EVALUACION_LIC> prd_select_tipo_Evaluacion_Hab(string Id_Tipo_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_select_tipo_Evaluacion_Hab", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Tipo_Habilitacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_EVALUACION_LIC> l_MAE_TIPO_EVALUACION_LIC = new List<T_MAE_TIPO_EVALUACION_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_EVALUACION_LIC o_TMAE_TIPO_EVALUACION_LIC = new T_MAE_TIPO_EVALUACION_LIC();
                        o_TMAE_TIPO_EVALUACION_LIC.XID_TIPO_EVALUACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_EVALUACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_EVALUACION_LIC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_EVALUACION_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_TIPO_EVALUACION_LIC.Add(o_TMAE_TIPO_EVALUACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_EVALUACION_LIC;
                }
            }
        }
    }
}
