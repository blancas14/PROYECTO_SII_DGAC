using AccesoDatos.Base;
using Entidades;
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
    public class T_GENM_CONDICION_LABORAL_DA : BaseConexion
    {
        public List<T_GENM_CONDICION_LABORAL> PRD_PAG_CONDICION_CONTRATO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_CONDICION_CONTRATO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Condicion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONDICION_LABORAL> l_GENM_CONDICION_LABORAL = new List<T_GENM_CONDICION_LABORAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONDICION_LABORAL o_GENM_CONDICION_LABORAL = new T_GENM_CONDICION_LABORAL();
                        o_GENM_CONDICION_LABORAL.XID_CONDICION_LABORAL = CShrapEncryption.EncryptString(dr["ID_CONDICION_LABORAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_CONDICION_LABORAL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_GENM_CONDICION_LABORAL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_CONDICION_LABORAL.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_CONDICION_LABORAL.Add(o_GENM_CONDICION_LABORAL);
                    }

                    cn.Close();
                    return l_GENM_CONDICION_LABORAL;
                }
            }
        }

        public T_GENM_CONDICION_LABORAL PRD_DET_CONDICION(T_GENM_CONDICION_LABORAL o_GENM_CONDICION_LABORAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_DET_CONDICION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Condicion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_CONDICION_LABORAL.XID_CONDICION_LABORAL.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Condicion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CONDICION_LABORAL obj_GENM_CONDICION_LABORAL = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_CONDICION_LABORAL = new T_GENM_CONDICION_LABORAL();
                        obj_GENM_CONDICION_LABORAL.ID_CONDICION_LABORAL = 0;
                        obj_GENM_CONDICION_LABORAL.XID_CONDICION_LABORAL = CShrapEncryption.EncryptString(dr["ID_CONDICION_LABORAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_CONDICION_LABORAL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_GENM_CONDICION_LABORAL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_GENM_CONDICION_LABORAL;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_CONDICION(T_GENM_CONDICION_LABORAL o_TGENM_CONDICION_LABORAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_CONDICION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CONDICION_LABORAL.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONDICION_LABORAL.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONDICION_LABORAL.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CONDICION_LABORAL.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_CONDICION(T_GENM_CONDICION_LABORAL o_TGENM_CONDICION_LABORAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_CONDICION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Condicion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONDICION_LABORAL.XID_CONDICION_LABORAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CONDICION_LABORAL.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONDICION_LABORAL.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONDICION_LABORAL.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CONDICION_LABORAL.FEC_ACT;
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

    }
}
