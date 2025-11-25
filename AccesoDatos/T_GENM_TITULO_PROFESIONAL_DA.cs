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
    public class T_GENM_TITULO_PROFESIONAL_DA : BaseConexion
    {
        public List<T_GENM_TITULO_PROFESIONAL> PRD_SEL_PAG_TITULO_PROFESIONAL(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_SEL_PAG_TITULO_PROFESIONAL", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Titulo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TITULO_PROFESIONAL> l_T_GENM_TITULO_PROFESIONAL = new List<T_GENM_TITULO_PROFESIONAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TITULO_PROFESIONAL o_T_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL();
                        o_T_GENM_TITULO_PROFESIONAL.XID_TITULO_PROFESIONAL = CShrapEncryption.EncryptString(dr["ID_TITULO_PROFESIONAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_TITULO_PROFESIONAL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_TITULO_PROFESIONAL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_TITULO_PROFESIONAL.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_T_GENM_TITULO_PROFESIONAL.Add(o_T_GENM_TITULO_PROFESIONAL);
                    }

                    cn.Close();
                    return l_T_GENM_TITULO_PROFESIONAL;
                }
            }
        }

        public T_GENM_TITULO_PROFESIONAL PRD_DET_TIPO_MODALIDAD(T_GENM_TITULO_PROFESIONAL o_GENM_TITULO_PROFESIONAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_DET_TITULO_PROFESIONAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Titulo_Profesional", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_TITULO_PROFESIONAL.XID_TITULO_PROFESIONAL.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Titulo_Profesional", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TITULO_PROFESIONAL o_T_GENM_TITULO_PROFESIONAL = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GENM_TITULO_PROFESIONAL = new T_GENM_TITULO_PROFESIONAL();
                        o_T_GENM_TITULO_PROFESIONAL.ID_TITULO_PROFESIONAL = 0;
                        o_T_GENM_TITULO_PROFESIONAL.XID_TITULO_PROFESIONAL = CShrapEncryption.EncryptString(dr["ID_TITULO_PROFESIONAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_TITULO_PROFESIONAL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_TITULO_PROFESIONAL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return o_T_GENM_TITULO_PROFESIONAL;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_TITULO_PROF(T_GENM_TITULO_PROFESIONAL o_TGENM_TITULO_PROFESIONAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_TITULO_PROF", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TITULO_PROFESIONAL.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TITULO_PROFESIONAL.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TITULO_PROFESIONAL.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TITULO_PROFESIONAL.FEC_REG;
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

        public Dictionary<string, object> PRD_UPDATE_TITULO_PROF(T_GENM_TITULO_PROFESIONAL o_TGENM_TITULO_PROFESIONAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_TITULO_PROF", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Titulo_Profesional", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TITULO_PROFESIONAL.XID_TITULO_PROFESIONAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TITULO_PROFESIONAL.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TITULO_PROFESIONAL.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TITULO_PROFESIONAL.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TITULO_PROFESIONAL.FEC_ACT;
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
