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
    public class T_GENM_TIPO_CUENTA_DA : BaseConexion
    {
        public List<T_GENM_TIPO_CUENTA> PRD_PAG_TIPO_CUENTA_BANCO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_TIPO_CUENTA_BANCO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_TipoCuenta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_CUENTA> l_GENM_TIPO_CUENTA = new List<T_GENM_TIPO_CUENTA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_CUENTA o_TGENM_TIPO_CUENTA = new T_GENM_TIPO_CUENTA();
                        o_TGENM_TIPO_CUENTA.XID_TIPO_CUENTA = CShrapEncryption.EncryptString(dr["ID_TIPO_CUENTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_TIPO_CUENTA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_TIPO_CUENTA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_TIPO_CUENTA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_TIPO_CUENTA.Add(o_TGENM_TIPO_CUENTA);
                    }

                    cn.Close();
                    return l_GENM_TIPO_CUENTA;
                }
            }
        }

        public T_GENM_TIPO_CUENTA PRD_DET_TIPO_CUENTA(T_GENM_TIPO_CUENTA o_GENM_TIPO_CUENTA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_DET_TIPO_CUENTA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoCUenta", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_TIPO_CUENTA.XID_TIPO_CUENTA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Nivel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TIPO_CUENTA obj_GENM_TIPO_CUENTA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_TIPO_CUENTA = new T_GENM_TIPO_CUENTA();
                        obj_GENM_TIPO_CUENTA.ID_TIPO_CUENTA = 0;
                        obj_GENM_TIPO_CUENTA.XID_TIPO_CUENTA = CShrapEncryption.EncryptString(dr["ID_TIPO_CUENTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_TIPO_CUENTA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_GENM_TIPO_CUENTA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_GENM_TIPO_CUENTA;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_TIPO_CUENTA(T_GENM_TIPO_CUENTA o_TGENM_TIPO_CUENTA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_TIPO_CUENTA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TIPO_CUENTA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_CUENTA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_CUENTA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_CUENTA.FEC_REG;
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

        public Dictionary<string, object> PRD_UPDATE_TIPO_CUENTA(T_GENM_TIPO_CUENTA o_TGENM_TIPO_CUENTA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_TIPO_CUENTA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoCuenta", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TIPO_CUENTA.XID_TIPO_CUENTA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TIPO_CUENTA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TIPO_CUENTA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TIPO_CUENTA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TIPO_CUENTA.FEC_ACT;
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
