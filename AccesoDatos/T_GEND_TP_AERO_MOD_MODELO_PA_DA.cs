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
    public class T_GEND_TP_AERO_MOD_MODELO_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_tp_aero_mod_pa(T_GEND_TP_AERO_MOD_MODELO_PA o_T_GEND_TP_AERO_MOD_MODELO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_tp_aero_mod_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GEND_TP_AERO_MOD_MODELO_PA.XID_TIPO_AERONAVE_MODELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Modelo_Aeron_pa_LIC", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_TP_AERO_MOD_MODELO_PA.XID_MODELO_AERON_PA_LIC;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GEND_TP_AERO_MOD_MODELO_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_TP_AERO_MOD_MODELO_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_TP_AERO_MOD_MODELO_PA.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());
                    
                    return result;

                }
            }
        }

        public List<T_GEND_TP_AERO_MOD_MODELO_PA> prd_sel_det_tp_aero_modelo(string Id_Tipo_Aeronave_Modelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_det_tp_aero_modelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Tipo_Aeronave_Modelo.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tp_Aero_Modelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_TP_AERO_MOD_MODELO_PA> l_GEND_TP_AERO_MOD_MODELO_PA = new List<T_GEND_TP_AERO_MOD_MODELO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_TP_AERO_MOD_MODELO_PA o_T_GEND_TP_AERO_MOD_MODELO_PA = new T_GEND_TP_AERO_MOD_MODELO_PA();
                        o_T_GEND_TP_AERO_MOD_MODELO_PA.XID_TP_AERO_MOD_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_TP_AERO_MOD_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_TP_AERO_MOD_MODELO_PA.DES_ABREVIACION = dr["ABREVIACION"].ToString().Trim();
                        o_T_GEND_TP_AERO_MOD_MODELO_PA.DES_MODELO_AERONAVE = dr["DES_MOD_TIP_AER"].ToString().Trim();
                        l_GEND_TP_AERO_MOD_MODELO_PA.Add(o_T_GEND_TP_AERO_MOD_MODELO_PA);
                    }

                    cn.Close();
                    return l_GEND_TP_AERO_MOD_MODELO_PA;

                }
            }
        }


    }
}
