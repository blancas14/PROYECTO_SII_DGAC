using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_GENM_REGISTRADOR_VUELO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_REGISTRADOR_VUELO> prd_select_registrador_vuelo(string XAERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_registrador_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Registrador_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REGISTRADOR_VUELO> l_Genm_Registrador_Vuelo = new List<T_GENM_REGISTRADOR_VUELO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REGISTRADOR_VUELO o_Genm_Registrador_Vuelo = new T_GENM_REGISTRADOR_VUELO();
                        o_Genm_Registrador_Vuelo.XID_REGISTRADOR_VUELO = CShrapEncryption.EncryptString(dr["ID_REGISTRADOR_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Registrador_Vuelo.XID_TIPO_REGISTRADOR_VUELO = CShrapEncryption.EncryptString(dr["ID_TIPO_REGISTRADOR_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Registrador_Vuelo.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Registrador_Vuelo.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);                        
                        o_Genm_Registrador_Vuelo.NUMERO_PARTE = dr["NUMERO_PARTE"].ToString();
                        o_Genm_Registrador_Vuelo.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Registrador_Vuelo.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Registrador_Vuelo.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Registrador_Vuelo.DESCRIPCION_REGISTRADOR_VUELO = dr["DESCRIPCION_REGISTRADOR_VUELO"].ToString();
                        o_Genm_Registrador_Vuelo.ID_REGISTRADOR_VUELO = 0;
                        l_Genm_Registrador_Vuelo.Add(o_Genm_Registrador_Vuelo);
                    }

                    cn.Close();
                    return l_Genm_Registrador_Vuelo;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_registrador_vuelo(T_GENM_REGISTRADOR_VUELO o_TGENM_REGISTRADOR_VUELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_registrador_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REGISTRADOR_VUELO.NUMERO_SERIE.ToUpper();
                    cmd.Parameters.Add("In_Numero_Parte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REGISTRADOR_VUELO.NUMERO_PARTE.ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Registrador_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_REGISTRADOR_VUELO.XID_TIPO_REGISTRADOR_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Fabricante_pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_REGISTRADOR_VUELO.XID_FABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Modelo_pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_REGISTRADOR_VUELO.XID_MODELO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aeronave_pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_REGISTRADOR_VUELO.XID_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_REGISTRADOR_VUELO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_REGISTRADOR_VUELO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_REGISTRADOR_VUELO.FEC_REG;                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Registrador_Vuelo", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());
                    result.Add("Id_Registrador_Vuelo", CShrapEncryption.EncryptString(cmd.Parameters[11].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_registra_vuelo(T_GENM_REGISTRADOR_VUELO o_TGENM_REGISTRADOR_VUELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_registra_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Registrador_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_REGISTRADOR_VUELO.XID_REGISTRADOR_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REGISTRADOR_VUELO.NUMERO_SERIE.ToUpper();
                    cmd.Parameters.Add("In_Numero_Parte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REGISTRADOR_VUELO.NUMERO_PARTE.ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Registrador_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_REGISTRADOR_VUELO.XID_TIPO_REGISTRADOR_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Fabricante_pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_REGISTRADOR_VUELO.XID_FABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Modelo_pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_REGISTRADOR_VUELO.XID_MODELO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aeronave_pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_REGISTRADOR_VUELO.XID_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_REGISTRADOR_VUELO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_REGISTRADOR_VUELO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_REGISTRADOR_VUELO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());
                    result.Add("Id_Registrador_Vuelo", o_TGENM_REGISTRADOR_VUELO.XID_REGISTRADOR_VUELO);

                    return result;

                }
            }
        }


    }
}
