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
    public class T_GENM_FIRMA_LIC_DA : BaseConexion
    {
        public T_GENM_FIRMA_LIC prd_det_firma_lic(int Id_Firma_Lic)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_firma_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Firma_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Firma_Lic;
                    cmd.Parameters.Add("Out_Cur_Firma_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_FIRMA_LIC obj_TGENM_FIRMA_LIC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_FIRMA_LIC = new T_GENM_FIRMA_LIC();
                        obj_TGENM_FIRMA_LIC.ID_FIRMA_LIC = DataUtil.ObjectToInt32(dr["ID_FIRMA_LIC"]);
                        obj_TGENM_FIRMA_LIC.ID_PERSONA_NATURAL = DataUtil.ObjectToInt32(dr["ID_PERSONA_NATURAL"]);
                        obj_TGENM_FIRMA_LIC.ID_CARGO = DataUtil.ObjectToInt32(dr["ID_CARGO"]);
                        obj_TGENM_FIRMA_LIC.URL_FIRMA = DataUtil.ObjectToString(dr["URL_FIRMA"]);
                        obj_TGENM_FIRMA_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));                   
                    }

                    cn.Close();
                    return obj_TGENM_FIRMA_LIC;

                }
            }
        }

        public List<T_GENM_FIRMA_LIC> prd_select_firma_lic()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_firma_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Firma_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FIRMA_LIC> l_GENM_FIRMA_LIC = new List<T_GENM_FIRMA_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FIRMA_LIC o_TGENM_FIRMA_LIC = new T_GENM_FIRMA_LIC();
                        o_TGENM_FIRMA_LIC.ID_FIRMA_LIC = DataUtil.ObjectToInt32(dr["ID_FIRMA_LIC"]);
                        o_TGENM_FIRMA_LIC.ID_PERSONA_NATURAL = DataUtil.ObjectToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_TGENM_FIRMA_LIC.ID_CARGO = DataUtil.ObjectToInt32(dr["ID_CARGO"]);
                        o_TGENM_FIRMA_LIC.URL_FIRMA = DataUtil.ObjectToString(dr["URL_FIRMA"]);
                        o_TGENM_FIRMA_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_FIRMA_LIC.PERSONA_NATURAL = DataUtil.ObjectToString(dr["PERSONA_NATURAL"]);
                        o_TGENM_FIRMA_LIC.CARGO = DataUtil.ObjectToString(dr["CARGO"]);

                        l_GENM_FIRMA_LIC.Add(o_TGENM_FIRMA_LIC);
                    }

                    cn.Close();
                    return l_GENM_FIRMA_LIC;
                }
            }
        }


        public Dictionary<string, object> prd_inserta_firma_lic(T_GENM_FIRMA_LIC o_TGENM_FIRMA_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_firma_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.ID_CARGO;
                    cmd.Parameters.Add("In_Url_Firma", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.URL_FIRMA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_FIRMA_LIC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.FEC_REG;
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

        public Dictionary<string, object> prd_actualiza_firma_lic(T_GENM_FIRMA_LIC o_TGENM_FIRMA_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualiza_firma_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Firma_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.ID_FIRMA_LIC;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.ID_CARGO;
                    cmd.Parameters.Add("In_Url_Firma", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.URL_FIRMA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_FIRMA_LIC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FIRMA_LIC.FEC_ACT;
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
        public List<T_GENM_PERSONA_NATURAL> prd_select_persona_natural()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_f_persona_natural", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Natural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_NATURAL> l_PERSONA_NATURAL = new List<T_GENM_PERSONA_NATURAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_TGENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                        o_TGENM_PERSONA_NATURAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_TGENM_PERSONA_NATURAL.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        l_PERSONA_NATURAL.Add(o_TGENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return l_PERSONA_NATURAL;
                }
            }
        }
    }
}
