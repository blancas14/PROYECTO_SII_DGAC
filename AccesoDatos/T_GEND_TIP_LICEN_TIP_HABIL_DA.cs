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
    public class T_GEND_TIP_LICEN_TIP_HABIL_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_gend_tip_lic_hab(T_GEND_TIP_LICEN_TIP_HABIL o_TGEND_TIP_LICEN_TIP_HABIL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_gend_tip_lic_hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_LICEN_TIP_HABIL.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_LICEN_TIP_HABIL.XID_TIPO_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_TIP_LICEN_TIP_HABIL.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TIP_LICEN_TIP_HABIL.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TIP_LICEN_TIP_HABIL.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TIP_LICEN_TIP_HABIL.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TIP_LICEN_TIP_HABIL.FEC_ACT;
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

        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_tipo_habilitacion_Licencia(string Id_Tipo_Licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_select_tipo_habilitacion", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Tipo_Licencia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_HABILITACION_LIC> l_MAE_TIPO_HABILITACION_LIC = new List<T_MAE_TIPO_HABILITACION_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_HABILITACION_LIC o_TMAE_TIPO_HABILITACION_LIC = new T_MAE_TIPO_HABILITACION_LIC();
                        o_TMAE_TIPO_HABILITACION_LIC.XID_TIPO_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        o_TMAE_TIPO_HABILITACION_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_TIPO_HABILITACION_LIC.Add(o_TMAE_TIPO_HABILITACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_HABILITACION_LIC;
                }
            }
        }
    }
}
