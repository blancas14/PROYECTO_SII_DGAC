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
    public class T_GENM_ALERTA_JIAC_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_alertaJIAC(T_GENM_ALERTA_JIAC o_TGENM_ALERTA_JIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_alertaJIAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.COLOR.ToString();
                    cmd.Parameters.Add("In_Flg_Correo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_ALERTA_JIAC.FLG_CORREO).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_ALERTA_JIAC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_alertaJIAC(T_GENM_ALERTA_JIAC o_TGENM_ALERTA_JIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_alertaJIAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_AlertaJIAC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_ALERTA_JIAC.XID_ALERTA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.COLOR.ToString();
                    cmd.Parameters.Add("In_Flg_Correo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_ALERTA_JIAC.FLG_CORREO).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_ALERTA_JIAC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_ALERTA_JIAC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public T_GENM_ALERTA_JIAC prd_det_alertaJIAC(T_GENM_ALERTA_JIAC o_TGENM_ALERTA_JIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_alertaJIAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Alerta", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_ALERTA_JIAC.XID_ALERTA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Alerta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_ALERTA_JIAC obj_TGENM_ALERTA_JIAC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC();
                        obj_TGENM_ALERTA_JIAC.ID_ALERTA = 0;
                        obj_TGENM_ALERTA_JIAC.XID_ALERTA = CShrapEncryption.EncryptString(dr["ID_ALERTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_ALERTA_JIAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGENM_ALERTA_JIAC.COLOR = dr["COLOR"].ToString().Trim();
                        obj_TGENM_ALERTA_JIAC.FLG_CORREO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CORREO"].ToString().Trim()));
                        obj_TGENM_ALERTA_JIAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGENM_ALERTA_JIAC.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                        obj_TGENM_ALERTA_JIAC.DESCRIPCION_CORREO = dr["DESCRIPCION_CORREO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TGENM_ALERTA_JIAC;

                }
            }
        }

        public List<T_GENM_ALERTA_JIAC> prd_select_alertaJIAC()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_select_alertaJIAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_alertaJIAc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ALERTA_JIAC> l_GENM_ALERTA_JIAC = new List<T_GENM_ALERTA_JIAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ALERTA_JIAC o_TGENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC();
                        o_TGENM_ALERTA_JIAC.XID_ALERTA = CShrapEncryption.EncryptString(dr["ID_ALERTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_ALERTA_JIAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_ALERTA_JIAC.COLOR = dr["COLOR"].ToString().Trim();
                        l_GENM_ALERTA_JIAC.Add(o_TGENM_ALERTA_JIAC);
                    }

                    cn.Close();
                    return l_GENM_ALERTA_JIAC;
                }
            }
        }


        public List<T_GENM_ALERTA_JIAC> prd_sel_pag_alertaJIAC(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_alertaJIAC", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_AlertaJIAC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ALERTA_JIAC> l_GENM_ALERTA_JIAC = new List<T_GENM_ALERTA_JIAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ALERTA_JIAC o_T_GENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC();
                        o_T_GENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC();
                        o_T_GENM_ALERTA_JIAC.XID_ALERTA = CShrapEncryption.EncryptString(dr["ID_ALERTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_ALERTA_JIAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_ALERTA_JIAC.COLOR = dr["COLOR"].ToString().Trim();
                        o_T_GENM_ALERTA_JIAC.FLG_CORREO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CORREO"].ToString().Trim()));
                        o_T_GENM_ALERTA_JIAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_ALERTA_JIAC.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_ALERTA_JIAC.Add(o_T_GENM_ALERTA_JIAC);
                    }

                    cn.Close();
                    return l_GENM_ALERTA_JIAC;
                }
            }
        }
    }
}
