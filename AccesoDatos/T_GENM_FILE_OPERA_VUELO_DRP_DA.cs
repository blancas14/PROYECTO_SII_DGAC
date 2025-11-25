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
    public class T_GENM_FILE_OPERA_VUELO_DRP_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERT_FILE_OPERA_DRP(T_GENM_FILE_OPERA_VUELO_DRP o_TGENM_FILE_OPERA_VUELO_DRP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_INSERT_FILE_OPERA_DRP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Formato", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_FILE_OPERA_VUELO_DRP.XID_FORMATO_OPERACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nom_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_FILE_OPERA_VUELO_DRP.NOM_FILE);
                    cmd.Parameters.Add("In_Desc_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_FILE_OPERA_VUELO_DRP.DESC_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_FILE_OPERA_VUELO_DRP.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FILE_OPERA_VUELO_DRP.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FILE_OPERA_VUELO_DRP.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_File_Operacion", OracleDbType.Int32, 8).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());
                    result.Add("Id_File_Operacion",  CShrapEncryption.EncryptString(cmd.Parameters[8].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_REMOVE_FILE_OPERA_DRP(T_GENM_FILE_OPERA_VUELO_DRP o_TGENM_FILE_OPERA_VUELO_DRP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_REMOVE_FILE_OPERA_DRP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_File_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_FILE_OPERA_VUELO_DRP.XID_FILE_OPERACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FILE_OPERA_VUELO_DRP.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FILE_OPERA_VUELO_DRP.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_FILE_OPERA_VUELO_DRP> prd_select_Load_History()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_LOAD_HISTORY", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Load", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FILE_OPERA_VUELO_DRP> l_GENM_FILE_OPERA_VUELO_DRP = new List<T_GENM_FILE_OPERA_VUELO_DRP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FILE_OPERA_VUELO_DRP o_GENM_FILE_OPERA_VUELO_DRP = new T_GENM_FILE_OPERA_VUELO_DRP();
                        o_GENM_FILE_OPERA_VUELO_DRP.XID_FILE_OPERACION = CShrapEncryption.EncryptString(dr["ID_FILE_OPERACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_FILE_OPERA_VUELO_DRP.NOM_FILE = DataUtil.NullString(dr["NOM_FILE"]);
                        o_GENM_FILE_OPERA_VUELO_DRP.LOGIN = DataUtil.NullString(dr["LOGIN"]);
                        o_GENM_FILE_OPERA_VUELO_DRP.STR_FEC_REG = DataUtil.NullString(dr["FEC_REG"]);
                        o_GENM_FILE_OPERA_VUELO_DRP.NRO_REG = DataUtil.ObjectToInt32(dr["NRO_REG"]);

                        l_GENM_FILE_OPERA_VUELO_DRP.Add(o_GENM_FILE_OPERA_VUELO_DRP);
                    }

                    cn.Close();
                    return l_GENM_FILE_OPERA_VUELO_DRP;
                }
            }
        }

    }
}
