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
    public class T_GEND_COBERTURA_SEGURO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_cobertura(T_GEND_COBERTURA_SEGURO oCobertura)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_gend_cobertura_seg", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Seguros", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oCobertura.XSEGUROS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Cobertura", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oCobertura.XTIPO_COBERTURA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Monto", OracleDbType.Double, ParameterDirection.Input).Value = oCobertura.MONTO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oCobertura.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oCobertura.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oCobertura.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oCobertura.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oCobertura.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public List<T_GEND_COBERTURA_SEGURO> prd_detalle_cobertura_seguros(T_GENM_SEGUROS o_Genm_Seguros)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_Cobertura_Seg", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Seguros", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Seguros.XSEGUROS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_cobertura_Seg", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    string prueba = CShrapEncryption.DecryptString(o_Genm_Seguros.XSEGUROS, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    
                    List<T_GEND_COBERTURA_SEGURO> l_GEND_COBERTURA_SEGUROS = new List<T_GEND_COBERTURA_SEGURO>();
                    T_GENM_SEGUROS o_GENM_SEGUROS = new T_GENM_SEGUROS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_COBERTURA_SEGURO o_Gend_Cobertura_Seguros = new T_GEND_COBERTURA_SEGURO();
                        o_Gend_Cobertura_Seguros.XCOBERTURA_SEGURO = CShrapEncryption.EncryptString(dr["ID_COBERTURA_SEGURO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Gend_Cobertura_Seguros.XSEGUROS = CShrapEncryption.EncryptString(dr["ID_SEGUROS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Gend_Cobertura_Seguros.XTIPO_COBERTURA = CShrapEncryption.EncryptString(dr["ID_TIPO_COBERTURA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Gend_Cobertura_Seguros.MONTO = Double.Parse(dr["MONTO"].ToString());
                        o_Gend_Cobertura_Seguros.TIPO_COBERTURA = dr["TIPO_COBERTURA"].ToString().Trim();
                        l_GEND_COBERTURA_SEGUROS.Add(o_Gend_Cobertura_Seguros);
                    }

                    cn.Close();
                    return l_GEND_COBERTURA_SEGUROS;
                }
            }
        }


    }
}
