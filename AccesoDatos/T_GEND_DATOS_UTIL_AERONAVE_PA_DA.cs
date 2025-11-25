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
    public class T_GEND_DATOS_UTIL_AERONAVE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_gend_datos_util(T_GEND_DATOS_UTIL_AERONAVE_PA o_TGEND_AERONAVEPABANDEJA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_gend_datos_util", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Util_Aeronave_Rap_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XUTIL_AERONAVE_RAP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Datos_Tec_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XDATOS_TEC_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_AERONAVEPABANDEJA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AERONAVEPABANDEJA.FEC_ACT;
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
        public string prd_select_gend_datos_util(T_GEND_DATOS_UTIL_AERONAVE_PA o_TGEND_AERONAVEPABANDEJA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_gend_datos_util", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    
                    cmd.Parameters.Add("In_Datos_Tec_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AERONAVEPABANDEJA.XDATOS_TEC_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_gend_datos_util", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_UTIL_AERONAVE_RAP_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',');

                }
            }
        }
    }
}
