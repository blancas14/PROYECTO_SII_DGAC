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
    public class T_GENM_COMPANIA_SEGUROS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_COMPANIA_SEGUROS> prd_select_compañia_seguros()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_Compania_seguros", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Compania_Seguro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COMPANIA_SEGUROS> l_GENM_COMPANIA_SEGUROS = new List<T_GENM_COMPANIA_SEGUROS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COMPANIA_SEGUROS o_GENM_COMPANIA_SEGUROS = new T_GENM_COMPANIA_SEGUROS();
                        o_GENM_COMPANIA_SEGUROS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_GENM_COMPANIA_SEGUROS.XCOMPANIA_SEGUROS = CShrapEncryption.EncryptString(dr["ID_COMPANIA_SEGUROS"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_COMPANIA_SEGUROS.Add(o_GENM_COMPANIA_SEGUROS);
                    }

                    cn.Close();
                    return l_GENM_COMPANIA_SEGUROS;
                }
            }
        }


        public List<T_GENM_COMPANIA_SEGUROS> prd_sel_pag_CompaniaSeguro(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_pag_CompaniaSeguro", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Compania", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COMPANIA_SEGUROS> l_GENM_COMPANIA_SEGUROS = new List<T_GENM_COMPANIA_SEGUROS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COMPANIA_SEGUROS o_T_GENM_COMPANIA_SEGUROS = new T_GENM_COMPANIA_SEGUROS();
                        o_T_GENM_COMPANIA_SEGUROS.XCOMPANIA_SEGUROS = CShrapEncryption.EncryptString(dr["ID_COMPANIA_SEGUROS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_COMPANIA_SEGUROS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_COMPANIA_SEGUROS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_COMPANIA_SEGUROS.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_COMPANIA_SEGUROS.Add(o_T_GENM_COMPANIA_SEGUROS);
                    }

                    cn.Close();
                    return l_GENM_COMPANIA_SEGUROS;
                }
            }
        }

        public T_GENM_COMPANIA_SEGUROS prd_det_CompaniaSeguro(T_GENM_COMPANIA_SEGUROS o_GENM_COMPANIA_SEGUROS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_det_CompaniaSeguro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CompaniaSeguros", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_COMPANIA_SEGUROS.XCOMPANIA_SEGUROS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_CompaniaSeguroo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_COMPANIA_SEGUROS obj_TGENM_COMPANIA_SEGUROS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_COMPANIA_SEGUROS = new T_GENM_COMPANIA_SEGUROS();
                        obj_TGENM_COMPANIA_SEGUROS.ID_COMPANIA_SEGUROS = 0;
                        obj_TGENM_COMPANIA_SEGUROS.XCOMPANIA_SEGUROS = CShrapEncryption.EncryptString(dr["ID_COMPANIA_SEGUROS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_COMPANIA_SEGUROS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGENM_COMPANIA_SEGUROS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_COMPANIA_SEGUROS;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_CompaniaSeguro(T_GENM_COMPANIA_SEGUROS o_TGENM_COMPANIA_SEGUROS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_CompaniaSeguro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_COMPANIA_SEGUROS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_COMPANIA_SEGUROS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_COMPANIA_SEGUROS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_COMPANIA_SEGUROS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_COMPANIA_SEGUROS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_COMPANIA_SEGUROS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_CompaniaSeguro(T_GENM_COMPANIA_SEGUROS o_TGENM_COMPANIA_SEGUROS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_CompaniaSeguro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CompaniaSeguro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_COMPANIA_SEGUROS.XCOMPANIA_SEGUROS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_COMPANIA_SEGUROS.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_COMPANIA_SEGUROS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_COMPANIA_SEGUROS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_COMPANIA_SEGUROS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_COMPANIA_SEGUROS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_COMPANIA_SEGUROS.FEC_ACT;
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



    }
}
