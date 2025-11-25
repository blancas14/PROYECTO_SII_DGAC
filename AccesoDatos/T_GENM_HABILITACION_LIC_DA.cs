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
    public class T_GENM_HABILITACION_LIC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_HABILITACION_LIC> prd_sel_pag_Habilitacion(string Id_Licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_sel_pag_Habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Licencia.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HABILITACION_LIC> l_GENM_HABILITACION = new List<T_GENM_HABILITACION_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HABILITACION_LIC o_T_GENM_HABILITACION = new T_GENM_HABILITACION_LIC();
                        o_T_GENM_HABILITACION.XID_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.XID_TIPO_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_HABILITACION.TIPO_HABILITACION = dr["TIPO_HABILITACION"].ToString().Trim();
                        o_T_GENM_HABILITACION.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                        o_T_GENM_HABILITACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_HABILITACION.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString().Trim()));
                        o_T_GENM_HABILITACION.NRO_ORDEN = DataUtil.ObjectToIntNull(dr["NRO_ORDEN"]);// Convert.ToInt32(.ToString().Trim());
                        o_T_GENM_HABILITACION.XNRO_ORDEN = DataUtil.ObjectToString(dr["NRO_ORDEN"]);// Convert.ToInt32(.ToString().Trim());
                        o_T_GENM_HABILITACION.FLG_HISTORICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_HISTORICO"].ToString().Trim()));
                        o_T_GENM_HABILITACION.XFECHA_SUSPENCION = dr["FECHA_SUSPENCION"].ToString();
                        o_T_GENM_HABILITACION.MOTIVO_SUSPENCION = dr["MOTIVO_SUSPENCION"].ToString();
                        o_T_GENM_HABILITACION.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_T_GENM_HABILITACION.FLG_SUSPENCION_LICENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION_LICENCIA"].ToString().Trim()));
                        l_GENM_HABILITACION.Add(o_T_GENM_HABILITACION);

                    }

                    cn.Close();
                    return l_GENM_HABILITACION;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_Habilitacion(T_GENM_HABILITACION_LIC o_TGENM_HABILITACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_inserta_Habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HABILITACION_LIC.XID_TIPO_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HABILITACION_LIC.XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.FECHA_EXPEDICION;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_HABILITACION_LIC.OBSERVACION);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HABILITACION_LIC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nro_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.NRO_ORDEN;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.ID_PERSONA_JURIDICA;
                    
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
        public T_GENM_HABILITACION_LIC prd_det_habilitacion(T_GENM_HABILITACION_LIC o_TGENM_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_det_habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HABILITACION.XID_HABILITACION_LIC.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_HABILITACION_LIC obj_TGENM_HABILITACION_LIC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC();
                        obj_TGENM_HABILITACION_LIC.ID_HABILITACION_LIC = 0;
                        obj_TGENM_HABILITACION_LIC.XID_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_HABILITACION_LIC.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_HABILITACION_LIC.XID_TIPO_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_HABILITACION_LIC.TIPO_HABILITACION = dr["TIPO_HABILITACION"].ToString().Trim();
                        obj_TGENM_HABILITACION_LIC.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                        obj_TGENM_HABILITACION_LIC.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_TGENM_HABILITACION_LIC.NRO_ORDEN = DataUtil.ObjectToIntNull(dr["NRO_ORDEN"]);
                        obj_TGENM_HABILITACION_LIC.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntNull(dr["ID_PERSONA_JURIDICA"]);
                        obj_TGENM_HABILITACION_LIC.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString().Trim()));
                        obj_TGENM_HABILITACION_LIC.XFLG_SUSPENCION = dr["FLG_SUSPENCION"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TGENM_HABILITACION_LIC;

                }
            }
        }
        public Dictionary<string, object> prd_inserta_suspencion(T_GEND_SUSPENCION_HABILITACION o_TGEND_SUSPENCION_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_inserta_suspencion_hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_SUSPENCION_HABILITACION.XID_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGEND_SUSPENCION_HABILITACION.MOTIVO);
                    cmd.Parameters.Add("In_Fecha_Suspencion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_SUSPENCION_HABILITACION.FECHA_SUSPENCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_SUSPENCION_HABILITACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_SUSPENCION_HABILITACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_SUSPENCION_HABILITACION.FEC_REG;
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

        public Dictionary<string, object> prd_activar_habilitacion(T_GENM_HABILITACION_LIC o_TGENM_HABILITACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_activar_habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HABILITACION_LIC.XID_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.FEC_ACT;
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
        public Dictionary<string, object> prd_act_Habilitacion(T_GENM_HABILITACION_LIC o_TGENM_HABILITACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_act_Habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HABILITACION_LIC.XID_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_HABILITACION_LIC.OBSERVACION);
                    cmd.Parameters.Add("In_Nro_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.NRO_ORDEN;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HABILITACION_LIC.XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.FEC_ACT;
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


        public Dictionary<string, object> prd_Eliminar_Habilitacion(T_GENM_HABILITACION_LIC o_TGENM_HABILITACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_Eliminar_Habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Habilitacion_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HABILITACION_LIC.XID_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HABILITACION_LIC.FEC_ACT;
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
    }
}
