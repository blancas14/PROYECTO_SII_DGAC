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
    public class T_GENM_CORRECCION_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_correccion_pa(T_GENM_CORRECCION_PA o_TGENM_CORRECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_correccion_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CORRECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.FEC_ACT;

                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XAERONAVEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idinspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XINSPECTOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.MENSAJE;
                    cmd.Parameters.Add("In_Corregido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CORRECCIONPA.CORREGIDO).ToString();
                    cmd.Parameters.Add("In_Divcorreccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XDIVCORRECCIONPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_correccion_pa(T_GENM_CORRECCION_PA o_TGENM_CORRECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_correccion_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CORRECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.FEC_ACT;

                    cmd.Parameters.Add("In_Idcorreccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XCORRECCIONPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XAERONAVEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idinspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XINSPECTOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.MENSAJE;
                    cmd.Parameters.Add("In_Corregido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CORRECCIONPA.CORREGIDO).ToString();
                    cmd.Parameters.Add("In_Divcorreccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XDIVCORRECCIONPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }
        public Dictionary<string, object> prd_crud_correccion_pa(T_GENM_CORRECCION_PA o_TGENM_CORRECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_crud_correccion_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CORRECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.FEC_ACT;

                    cmd.Parameters.Add("In_Idcorreccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XAERONAVEPA, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_Idinspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XINSPECTOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idinspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_CORRECCIONPA.XINSPECTOR).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XINSPECTOR, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.MENSAJE;
                    cmd.Parameters.Add("In_Corregido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CORRECCIONPA.CORREGIDO).ToString();
                    cmd.Parameters.Add("In_Divcorreccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_DetDiv", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.DETDIV.Trim();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_delete_correccion_pa(T_GENM_CORRECCION_PA o_TGENM_CORRECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_delete_correccion_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CORRECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.FEC_ACT;

                    cmd.Parameters.Add("In_Idcorreccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XAERONAVEPA, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Idinspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_CORRECCIONPA.XINSPECTOR).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XINSPECTOR, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_Idinspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XINSPECTOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.MENSAJE;
                    cmd.Parameters.Add("In_Corregido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CORRECCIONPA.CORREGIDO).ToString();
                    cmd.Parameters.Add("In_Divcorreccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_DetDiv", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.DETDIV.Trim();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;
                }
            }
        }
        public Dictionary<string, object> prd_corregido_correccion_pa(T_GENM_CORRECCION_PA o_TGENM_CORRECCIONPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_corregido_correccion_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CORRECCIONPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.FEC_ACT;
                    cmd.Parameters.Add("In_Idcorreccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CORRECCIONPA.XAERONAVEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Divcorreccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_DetDiv", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CORRECCIONPA.DETDIV.Trim();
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
        public List<T_GENM_CORRECCION_PA> prd_sel_correccion_pa(string XAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_correccion_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Char, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XAERONAVEPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Correccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_CORRECCION_PA> l_T_Genm_Correccion_PA = new List<T_GENM_CORRECCION_PA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CORRECCION_PA o_T_Genm_Correccion_PA = new T_GENM_CORRECCION_PA();
                        o_T_Genm_Correccion_PA.DETDIV = dr["DIV"].ToString().Trim();
                        o_T_Genm_Correccion_PA.MENSAJE = dr["MENSAJE"].ToString().Trim();
                        l_T_Genm_Correccion_PA.Add(o_T_Genm_Correccion_PA);
                    }
                    cn.Close();
                    return l_T_Genm_Correccion_PA;
                }
            }
        }

    }
}
