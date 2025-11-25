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
    public class T_GENM_LICENCIA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_licencia(T_GENM_LICENCIA o_TGENM_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_inserta_licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Convalidacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_LICENCIA.FLG_CONVALIDACION_LICENCIA).ToString();
                    cmd.Parameters.Add("In_Nro_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_LICENCIA.NRO_LICENCIA);
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_TGENM_LICENCIA.FECHA_EXPEDICION);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_LICENCIA.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Restriccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_TIPO_RESTRICCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Card", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_ESTADO_CARD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = (o_TGENM_LICENCIA.XID_PERSONA_JURIDICA == null) ? null : CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nro_Licencia_Extranjera", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_LICENCIA.NRO_LICENCIA_EXTRANJERA;
                    cmd.Parameters.Add("In_Id_Acc_Extranjera", OracleDbType.Int32, ParameterDirection.Input).Value = (o_TGENM_LICENCIA.XID_ACC_EXTRANJERA == null) ? null : CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_ACC_EXTRANJERA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_LICENCIA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_LICENCIA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_LICENCIA.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Flg_Autorizacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_LICENCIA.FLG_AUTORIZACION).ToString();


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public List<T_GENM_LICENCIA> prd_sel_pag_licencia(string Id_Personal_Aeronautico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_sel_pag_licencia", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Personal_Aeronautico.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LICENCIA> l_GENM_LICENCIA = new List<T_GENM_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_LICENCIA o_T_GENM_LICENCIA = new T_GENM_LICENCIA();
                        o_T_GENM_LICENCIA.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_LICENCIA.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_LICENCIA.NRO_LICENCIA = dr["NRO_LICENCIA"].ToString().Trim();
                        o_T_GENM_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_LICENCIA.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString().Trim();
                        o_T_GENM_LICENCIA.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                        o_T_GENM_LICENCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_LICENCIA.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString().Trim()));
                        o_T_GENM_LICENCIA.FLG_HISTORICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_HISTORICO"].ToString().Trim()));
                        o_T_GENM_LICENCIA.XID_TIPO_RESTRICCION = CShrapEncryption.EncryptString(dr["ID_TIPO_RESTRICCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_LICENCIA.TIPO_RESTRICCION = dr["TIPO_RESTRICCION"].ToString().Trim();
                        o_T_GENM_LICENCIA.ID_EMISION_CARD = Convert.ToInt32(dr["ID_EMISION_CARD"].ToString().Trim());
                        o_T_GENM_LICENCIA.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_T_GENM_LICENCIA.FLG_VENCIMIENTO_APTOMEDICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VENCIMIENTO_APTOMEDICO"].ToString().Trim()));
                        o_T_GENM_LICENCIA.FLG_ACU_HORA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACU_HORA"].ToString().Trim()));
                        o_T_GENM_LICENCIA.FLG_SIN_RESTRICCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SIN_RESTRICCION"].ToString().Trim()));
                        o_T_GENM_LICENCIA.XFECHA_SUSPENCION = dr["FECHA_SUSPENCION"].ToString();
                        o_T_GENM_LICENCIA.MOTIVO_SUSPENCION = dr["MOTIVO_SUSPENCION"].ToString();
                        o_T_GENM_LICENCIA.FLG_REVOCACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REVOCACION"].ToString().Trim()));

                        l_GENM_LICENCIA.Add(o_T_GENM_LICENCIA);
                    }

                    cn.Close();
                    return l_GENM_LICENCIA;
                }
            }
        }

        public T_GENM_LICENCIA prd_det_Licencia(T_GENM_LICENCIA o_TGENM_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_det_licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_LICENCIA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_LICENCIA obj_TGENM_LICENCIA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_LICENCIA = new T_GENM_LICENCIA();
                        obj_TGENM_LICENCIA.ID_TIPO_LICENCIA = 0;
                        obj_TGENM_LICENCIA.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_LICENCIA.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString().Trim();
                        obj_TGENM_LICENCIA.NRO_LICENCIA = dr["NRO_LICENCIA"].ToString().Trim();
                        obj_TGENM_LICENCIA.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                        obj_TGENM_LICENCIA.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_TGENM_LICENCIA.XID_TIPO_RESTRICCION = CShrapEncryption.EncryptString(dr["ID_TIPO_RESTRICCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_LICENCIA.XID_ESTADO_CARD = CShrapEncryption.EncryptString(dr["ID_ESTADO_CARD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_LICENCIA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_LICENCIA.FLG_CONVALIDACION_LICENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CONVALIDACION_LICENCIA"].ToString().Trim()));
                        obj_TGENM_LICENCIA.NRO_LICENCIA_EXTRANJERA = dr["NRO_LICENCIA_EXTRANJERA"].ToString().Trim();
                        obj_TGENM_LICENCIA.XID_ACC_EXTRANJERA = CShrapEncryption.EncryptString(dr["ID_ACC_EXTRANJERA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_LICENCIA.DESCRIPCION_ACC_EXTRANJERA = dr["DESCRIPCION_ACC_EXTRANJERA"].ToString().Trim();
                        obj_TGENM_LICENCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGENM_LICENCIA.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString().Trim()));
                        obj_TGENM_LICENCIA.XFLG_SUSPENCION = dr["FLG_SUSPENCION"].ToString().Trim();
                        obj_TGENM_LICENCIA.NRO_LEGAJO = dr["NRO_LEGAJO"].ToString().Trim();
                        obj_TGENM_LICENCIA.FLG_HISTORICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_HISTORICO"].ToString().Trim()));
                        obj_TGENM_LICENCIA.FLG_AUTORIZACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AUTORIZACION"].ToString().Trim()));
                        obj_TGENM_LICENCIA.FLG_PERIODO_VENCIMIENTO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PERIODO_VENCIMIENTO"].ToString().Trim()));
                        obj_TGENM_LICENCIA.PERIODO_VENCIMIENTO = Convert.ToInt32(dr["PERIODO_VENCIMIENTO"]);
                        obj_TGENM_LICENCIA.FLG_REVOCACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REVOCACION"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_LICENCIA;
                }
            }
        }

        public Dictionary<string, object> prd_act_Licencia(T_GENM_LICENCIA o_TGENM_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_act_Licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nro_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_LICENCIA.NRO_LICENCIA);
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_TGENM_LICENCIA.FECHA_EXPEDICION);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGENM_LICENCIA.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Restriccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_TIPO_RESTRICCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Card", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_ESTADO_CARD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = (o_TGENM_LICENCIA.XID_PERSONA_JURIDICA == null) ? null : CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_LICENCIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_LICENCIA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Flg_Historico", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_LICENCIA.FLG_HISTORICO).ToString();
                    cmd.Parameters.Add("In_Flg_Autorizacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_LICENCIA.FLG_AUTORIZACION).ToString();
                    cmd.Parameters.Add("In_Flg_Revocacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_LICENCIA.FLG_REVOCACION).ToString();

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

        public Dictionary<string, object> prd_Eliminar_Licencia(T_GENM_LICENCIA o_TGENM_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_Eliminar_Licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_LICENCIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_LICENCIA.FEC_ACT;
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

        public Dictionary<string, object> prd_inserta_suspencion(T_GEND_SUSPENCION_LICENCIA o_TGEND_SUSPENCION_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_inserta_suspencion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_SUSPENCION_LICENCIA.XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_TGEND_SUSPENCION_LICENCIA.MOTIVO);
                    cmd.Parameters.Add("In_Fecha_Suspencion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_SUSPENCION_LICENCIA.FECHA_SUSPENCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_SUSPENCION_LICENCIA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_SUSPENCION_LICENCIA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_SUSPENCION_LICENCIA.FEC_REG;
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

        public Dictionary<string, object> prd_activar_licencia(T_GENM_LICENCIA o_TGENM_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_activar_licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_LICENCIA.XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_LICENCIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_LICENCIA.FEC_ACT;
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

        public List<T_GENM_LICENCIA> prd_select_Licencia(string Id_Personal_Aeronautico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_select_Licencia", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Personal_Aeronautico.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LICENCIA> l_GENM_LICENCIA = new List<T_GENM_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_LICENCIA o_T_GENM_LICENCIA = new T_GENM_LICENCIA();
                        o_T_GENM_LICENCIA.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_LICENCIA.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString().Trim();
                        o_T_GENM_LICENCIA.NRO_LICENCIA = DataUtil.ObjectToString(dr["NRO_LICENCIA"]);
                        o_T_GENM_LICENCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_LICENCIA.TITULO = o_T_GENM_LICENCIA.NRO_LICENCIA + " - " + o_T_GENM_LICENCIA.TIPO_LICENCIA;
                        l_GENM_LICENCIA.Add(o_T_GENM_LICENCIA);
                    }

                    cn.Close();
                    return l_GENM_LICENCIA;
                }
            }
        }

        public Dictionary<string, object> prd_Eliminar_Evaluacion_Lic(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_Eliminar_Evaluacion_Lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_EVALUACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Motivo_Eliminacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.MOTIVO_ELIMINACION;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    // SE AGREGO EL MOIVO DE LA ELIMIACION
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

        public Dictionary<string, object> prd_Eliminar_Evaluacion_Hab(T_GENM_EVALUACION_HABILITACION o_TGENM_EVALUACION_HAB)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_Eliminar_Evaluacion_Hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EVALUACION_HAB.XID_EVALUACION_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EVALUACION_HAB.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_HAB.FEC_ACT;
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

        public List<T_GENM_LICENCIA> prd_sel_pag_ultimo_nro_lic(string NRO_LICENCIA, int page = 1, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.PRD_SEL_PAG_ULTIMO_NRO_LIC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_LICENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;

                    cmd.Parameters.Add("IN_NRO_LICENCIA", OracleDbType.Varchar2, ParameterDirection.Input).Value = NRO_LICENCIA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LICENCIA> l_GENM_LICENCIA = new List<T_GENM_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_LICENCIA o_Genm_Licencia = new T_GENM_LICENCIA();
                        o_Genm_Licencia.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_Genm_Licencia.NOMBRE = dr["NOMBRE_COMPLETO"].ToString();
                        o_Genm_Licencia.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString();
                        o_Genm_Licencia.NRO_LICENCIA = dr["NRO_LICENCIA"].ToString();

                        o_Genm_Licencia.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString());

                        l_GENM_LICENCIA.Add(o_Genm_Licencia);
                    }

                    cn.Close();

                    return l_GENM_LICENCIA;
                }
            }
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_consulta_licencia(int Id_Documento, string Id_TipoDocumento, string NumeroDocumento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_consulta_licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Documento;
                    cmd.Parameters.Add("In_Id_TipoDocumento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_TipoDocumento.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NroDocumento", OracleDbType.Varchar2, ParameterDirection.Input).Value = NumeroDocumento;
                    cmd.Parameters.Add("Out_CurPersonalAeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_CurLicencias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_ACCESO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                    o_GENM_PERSONAL_AERONAUTICO.FLAG_RESULT = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim()));
                    o_GENM_PERSONAL_AERONAUTICO.MESSAGE = cmd.Parameters[6].Value.ToString().Trim();
                    o_GENM_PERSONAL_AERONAUTICO.FLAG_ACCESO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim()));

                    if (o_GENM_PERSONAL_AERONAUTICO.FLAG_ACCESO)
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            T_GENM_LICENCIA o_Genm_Licencia = null;
                            o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(dr["ID_PERSONAL_AERONAUTICO"]);                                
                            o_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString();
                            o_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString();
                            o_GENM_PERSONAL_AERONAUTICO.NOMBRES = dr["NOMBRES"].ToString();
                            o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                            o_GENM_PERSONAL_AERONAUTICO.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PERSONAL_AERONAUTICO.DESC_NACIONALIDAD = dr["DESC_NACIONALIDAD"].ToString();
                            o_GENM_PERSONAL_AERONAUTICO.XFECHA_APTO_MEDICO = DataUtil.ObjectToStringTryParse(dr["XFECHA_APTO_MEDICO"]);

                            foreach (DataRow dr1 in ds.Tables[1].Rows)
                            {
                                o_Genm_Licencia = new T_GENM_LICENCIA();
                                o_Genm_Licencia.XID_LICENCIA = CShrapEncryption.EncryptString(dr1["ID_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Licencia.ID_LICENCIA = DataUtil.ObjectToIntTryParse(dr1["ID_LICENCIA"]);                                
                                o_Genm_Licencia.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(dr1["ID_TIPO_LICENCIA"]);                                
                                
                                o_Genm_Licencia.NRO_LICENCIA = dr1["NRO_LICENCIA"].ToString();
                                o_Genm_Licencia.DESCRIPCION_ESPANOL = dr1["DESCRIPCION_ESPANOL"].ToString();
                                o_Genm_Licencia.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr1["ID_TIPO_FUNCION"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Licencia.DESC_TIPO_FUNCION = dr1["DESC_TIPO_FUNCION"].ToString();
                                o_Genm_Licencia.DESC_TIPO_LICENCIA = dr1["DESCRIPCION_ESPANOL"].ToString();
                            }

                            o_GENM_PERSONAL_AERONAUTICO.o_Genm_Licencia = o_Genm_Licencia;

                        }
                     }

                    cn.Close();

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        /// <summary>
        /// Muestra información Detallad de la Licencia
        /// </summary>
        /// <param name="xid_licencia"></param>
        /// <returns></returns>
        public T_GENM_PERSONAL_AERONAUTICO PRD_MSELECT_DETAIL_LICENCIA(string xid_licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SIPA_WEB.prd_ConsultaLicenciaPA_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_licencia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_CurPersonalAeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_CurLicencias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_CurHabilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_CurEvaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = null;
                    T_GENM_LICENCIA o_Genm_Licencia = null;
                    List<T_GENM_HABILITACION_LIC> l_Genm_habilitacion = new List<T_GENM_HABILITACION_LIC>();
                    T_GENM_HABILITACION_LIC o_Genm_habilitacion = null;

                    List<T_GENM_EVALUACION_LIC> l_Genm_Apto = new List<T_GENM_EVALUACION_LIC>();
                    T_GENM_EVALUACION_LIC o_Genm_Apto = null;

                    List<T_GENM_EVALUACION_LIC> l_Genm_OACI = new List<T_GENM_EVALUACION_LIC>();
                    T_GENM_EVALUACION_LIC o_Genm_OACI = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                        o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONAL_AERONAUTICO.ESTATURA = Convert.ToDouble(dr["ESTATURA"]);
                        o_GENM_PERSONAL_AERONAUTICO.PESO = Convert.ToDouble(dr["PESO"]);
                        o_GENM_PERSONAL_AERONAUTICO.OCUPACION = dr["OCUPACION"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.FLG_EXTRANJERO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EXTRANJERO"].ToString()));
                        o_GENM_PERSONAL_AERONAUTICO.MASA_CORPORAL = Convert.ToDouble(dr["MASA_CORPORAL"]);
                        o_GENM_PERSONAL_AERONAUTICO.DESC_TIPO_DOCUMENTO = dr["DESC_TIPO_DOCUMENTO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRES = dr["NOMBRES"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.CORREO = dr["CORREO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.DESC_TIPO_GENERO = dr["DESC_TIPO_GENERO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.TELEFONO = dr["TELEFONO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.DIRECCION = dr["DIRECCION"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.DIRECCION2 = dr["DIRECCION2"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.XFECHA_NACIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_NACIMIENTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NRO_LEGAJO = dr["NRO_LEGAJO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.DESC_PAIS = dr["DESC_PAIS"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.DESC_NACIONALIDAD = dr["DESC_NACIONALIDAD"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FOTO = dr["ARCHIVO_FOTO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FIRMA = dr["ARCHIVO_FIRMA"].ToString();

                    }

                    foreach (DataRow dr1 in ds.Tables[1].Rows)
                    {
                        o_Genm_Licencia = new T_GENM_LICENCIA();
                        o_Genm_Licencia.XID_LICENCIA = CShrapEncryption.EncryptString(dr1["ID_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Licencia.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr1["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Licencia.NRO_LICENCIA = dr1["NRO_LICENCIA"].ToString();
                        //o_Genm_Licencia.DESCRIPCION = dr1["DESCRIPCION_ESPANOL"].ToString();
                        //o_Genm_Licencia.DESCRIPCION_INGLES = dr1["DESCRIPCION_INGLES"].ToString();
                        o_Genm_Licencia.TIPO_LICENCIA = dr1["DESCRIPCION_ESPANOL"].ToString();
                        o_Genm_Licencia.FECHA_EXPEDICION = dr1["FECHA_EXPEDICION"].ToString();
                        o_Genm_Licencia.XFEC_VENCIMIENTO = dr1["FECHA_VENCIMIENTO"].ToString();
                        o_Genm_Licencia.XFEC_PRORROGA = DataUtil.NullString(dr1["FECHA_PRORROGA"]);
                        o_Genm_Licencia.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_SUSPENCION"].ToString()));
                        o_Genm_Licencia.FLG_HISTORICO = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_HISTORICO"].ToString()));
                        o_Genm_Licencia.FLG_AUTORIZACION = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_AUTORIZACION"].ToString()));
                        o_Genm_Licencia.OBSERVACION = DataUtil.NullString(dr1["RESTRICCION_ESPANOL"].ToString());
                    }

                    foreach (DataRow dr2 in ds.Tables[2].Rows)
                    {
                        o_Genm_habilitacion = new T_GENM_HABILITACION_LIC();
                        o_Genm_habilitacion.XID_HABILITACION_LIC = CShrapEncryption.EncryptString(dr2["ID_HABILITACION_LIC"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_habilitacion.TIPO_HABILITACION = dr2["DESC_HABILITACION"].ToString();
                        //o_Genm_habilitacion.DESC_HABILITACION_INGLES = dr2["DESC_HABILITACION_INGLES"].ToString();
                        o_Genm_habilitacion.XFECHA_EXPEDICION = dr2["FECHA_EXPEDICION"].ToString();
                        o_Genm_habilitacion.XFECHA_VENCIMIENTO = dr2["FECHA_VENCIMIENTO"].ToString();
                        l_Genm_habilitacion.Add(o_Genm_habilitacion);
                    }

                    foreach (DataRow dr3 in ds.Tables[3].Rows)
                    {
                        if (dr3["ID_TIPO_EVALUACION_LIC"].ToString().Trim() == "1")
                        {
                            o_Genm_Apto = new T_GENM_EVALUACION_LIC();
                            o_Genm_Apto.XID_TIPO_EVALUACION_LIC = CShrapEncryption.EncryptString(dr3["ID_TIPO_EVALUACION_LIC"].ToString(), VariablesWeb.AuthKey);
                            o_Genm_Apto.DES_TIPO_EVALUACION = dr3["DESC_EVALUACION"].ToString();
                            o_Genm_Apto.TIPO_CLASE = dr3["DESC_CLASE"].ToString();
                            o_Genm_Apto.XFECHA_EXPEDICION = dr3["FECHA_EXPEDICION"].ToString();
                            o_Genm_Apto.XFECHA_VENCIMIENTO = dr3["FECHA_VENCIMIENTO"].ToString();
                            o_Genm_Apto.XFECHA_PRORROGA = dr3["FECHA_PRORROGA"].ToString();
                            o_Genm_Apto.DESC_SIT_APTO = Convert.ToBoolean(Convert.ToInt16(dr3["DESC_SIT_APTO"].ToString()));
                            l_Genm_Apto.Add(o_Genm_Apto);
                        }
                        else
                        {
                            o_Genm_OACI = new T_GENM_EVALUACION_LIC();
                            o_Genm_OACI.XID_TIPO_EVALUACION_LIC = CShrapEncryption.EncryptString(dr3["ID_TIPO_EVALUACION_LIC"].ToString(), VariablesWeb.AuthKey);
                            o_Genm_OACI.TIPO_EVALUACION = dr3["DESC_EVALUACION"].ToString();
                            o_Genm_OACI.TIPO_CLASE = dr3["DESC_CLASE"].ToString();
                            o_Genm_OACI.XFECHA_EXPEDICION = dr3["FECHA_EXPEDICION"].ToString();
                            o_Genm_OACI.XFECHA_VENCIMIENTO = dr3["FECHA_VENCIMIENTO"].ToString();
                            o_Genm_OACI.XFECHA_PRORROGA = dr3["FECHA_PRORROGA"].ToString();
                            o_Genm_OACI.DESC_SIT_APTO = Convert.ToBoolean(Convert.ToInt16(dr3["DESC_SIT_APTO"].ToString()));
                            l_Genm_OACI.Add(o_Genm_OACI);
                        }

                    }

                    o_GENM_PERSONAL_AERONAUTICO.o_Genm_Licencia = o_Genm_Licencia;
                    o_GENM_PERSONAL_AERONAUTICO.l_Genm_habilitacion = l_Genm_habilitacion;
                    o_GENM_PERSONAL_AERONAUTICO.l_EvaluacionApto = l_Genm_Apto;
                    o_GENM_PERSONAL_AERONAUTICO.l_EvaluacionOACI = l_Genm_OACI;

                    cn.Close();

                    return o_GENM_PERSONAL_AERONAUTICO;

                }
            }
        }

        public List<T_GENM_REPORTE_LICENCIA> prd_reporte_data_licencia(int filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_reporte_data_licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = filtro;
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPORTE_LICENCIA> lista_T_Genm_Reporte_Licencia = new List<T_GENM_REPORTE_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPORTE_LICENCIA t_genm_reporte_licencia = new T_GENM_REPORTE_LICENCIA();
                        t_genm_reporte_licencia.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        t_genm_reporte_licencia.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        t_genm_reporte_licencia.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        t_genm_reporte_licencia.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        t_genm_reporte_licencia.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        t_genm_reporte_licencia.TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["TIPO_DOCUMENTO"]);
                        t_genm_reporte_licencia.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        t_genm_reporte_licencia.NRO_LEGAJO = DataUtil.ObjectToString(dr["NRO_LEGAJO"]);
                        t_genm_reporte_licencia.SEXO = DataUtil.ObjectToString(dr["SEXO"]);
                        t_genm_reporte_licencia.ESTADO_CIVIL = DataUtil.ObjectToString(dr["ESTADO_CIVIL"]);
                        t_genm_reporte_licencia.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                        t_genm_reporte_licencia.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        t_genm_reporte_licencia.PAIS = DataUtil.ObjectToString(dr["PAIS"]);
                        t_genm_reporte_licencia.NACIONALIDAD = DataUtil.ObjectToString(dr["NACIONALIDAD"]);
                        t_genm_reporte_licencia.UBIGEO = DataUtil.ObjectToString(dr["UBIGEO"]);
                        t_genm_reporte_licencia.NRO_LICENCIA = DataUtil.ObjectToString(dr["NRO_LICENCIA"]);
                        t_genm_reporte_licencia.LICENCIA = DataUtil.ObjectToString(dr["LICENCIA"]);
                        t_genm_reporte_licencia.FECHA_EXPEDICION = DataUtil.ObjectToDateTimeNull(dr["FECHA_EXPEDICION"]);
                        t_genm_reporte_licencia.FLG_CONVALIDACION_LICENCIA = DataUtil.ObjectToBoolean(dr["FLG_CONVALIDACION_LICENCIA"]);
                        t_genm_reporte_licencia.NRO_LICENCIA_EXTRANJERA = DataUtil.ObjectToString(dr["NRO_LICENCIA_EXTRANJERA"]);
                        t_genm_reporte_licencia.ACC_EXTRANJERA = DataUtil.ObjectToString(dr["ACC_EXTRANJERA"]);
                        t_genm_reporte_licencia.FLG_SUSPENCION = DataUtil.ObjectToBoolean(dr["FLG_SUSPENCION"]);
                        t_genm_reporte_licencia.FLG_AUTORIZACION = DataUtil.ObjectToBoolean(dr["FLG_AUTORIZACION"]);
                        t_genm_reporte_licencia.TIPO_FUNCION = DataUtil.ObjectToString(dr["TIPO_FUNCION"]);

                        if (filtro == 2)
                        {
                            t_genm_reporte_licencia.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                            t_genm_reporte_licencia.FECHA_INICIO = DataUtil.ObjectToDateTimeNull(dr["FECHA_INICIO"]);
                            t_genm_reporte_licencia.FECHA_TERMINO = DataUtil.ObjectToDateTimeNull(dr["FECHA_TERMINO"]);
                            t_genm_reporte_licencia.FLG_CONTRATO_INDETERMINADO = DataUtil.ObjectToBoolean(dr["FLG_CONTRATO_INDETERMINADO"]);
                            t_genm_reporte_licencia.TIPO_EVALUACION = DataUtil.ObjectToString(dr["TIPO_EVALUACION"]);
                            t_genm_reporte_licencia.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTimeNull(dr["FECHA_VENCIMIENTO"]);
                            t_genm_reporte_licencia.TIPO_HABILITACION = DataUtil.ObjectToString(dr["TIPO_HABILITACION"]);
                        }

                        lista_T_Genm_Reporte_Licencia.Add(t_genm_reporte_licencia);
                    }

                    cn.Close();

                    return lista_T_Genm_Reporte_Licencia;
                }
            }
        }
        public List<T_GENM_REPORTE_LICENCIA> prd_rpt_pilotos(string Id_Tipo_Licecnia, string str_fec_ini)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_LICENCIA.prd_rpt_pilotos", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Licecnia;
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPORTE_LICENCIA> lista_T_Genm_Reporte_Licencia = new List<T_GENM_REPORTE_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPORTE_LICENCIA t_genm_reporte_licencia = new T_GENM_REPORTE_LICENCIA();
                        t_genm_reporte_licencia.NRO_LEGAJO = DataUtil.ObjectToStringTryParse(dr["NRO_LEGAJO"]);
                        t_genm_reporte_licencia.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        t_genm_reporte_licencia.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        t_genm_reporte_licencia.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        t_genm_reporte_licencia.TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LICENCIA"]);
                        t_genm_reporte_licencia.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        t_genm_reporte_licencia.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString().Trim()));
                        t_genm_reporte_licencia.DESC_SUSPENSION = DataUtil.ObjectToStringTryParse(dr["SUSPENCION_LICENCIA"]);
                        t_genm_reporte_licencia.TIPO_EVALUACION = DataUtil.ObjectToStringTryParse(dr["DESC_EVALUACION_LICENCIA"]);
                        t_genm_reporte_licencia.XFECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]);
                        t_genm_reporte_licencia.XFECHA_PRORROGA = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO_PRORROGA"]);
                        t_genm_reporte_licencia.ESTADO_VENCIDO = DataUtil.ObjectToStringTryParse(dr["ESTADO_VENCIDO"]);
                        t_genm_reporte_licencia.ESTADO_PRORROGA = DataUtil.ObjectToStringTryParse(dr["ESTADO_PRORROGA"]);
                        t_genm_reporte_licencia.MOTIVO_SUSPENSION = DataUtil.ObjectToStringTryParse(dr["MOTIVO_SUSPENCION"]);
                        t_genm_reporte_licencia.XFECHA_SUSPENSION = DataUtil.ObjectToStringTryParse(dr["FECHA_SUSPENCION"]);
                        lista_T_Genm_Reporte_Licencia.Add(t_genm_reporte_licencia);
                    }

                    cn.Close();

                    return lista_T_Genm_Reporte_Licencia;
                }
            }
        }
        public List<T_GENM_REPORTE_LICENCIA> prd_lista_personal(string In_Criterio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_lista_personal", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Criterio.ToUpper().Trim();
                    cmd.Parameters.Add("Out_Cur_Personal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPORTE_LICENCIA> l_GENM_PERSONAL_AERONAUTICO = new List<T_GENM_REPORTE_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPORTE_LICENCIA obj_GENM_PERSONAL_AERONAUTICO = new T_GENM_REPORTE_LICENCIA();
                        obj_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(dr["ID_PERSONAL_AERONAUTICO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.ID_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_LICENCIA"]);
                        obj_GENM_PERSONAL_AERONAUTICO.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LICENCIA"]);
                        obj_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        obj_GENM_PERSONAL_AERONAUTICO.DESCRIPCION_ESPANOL = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ESPANOL"]);
                        obj_GENM_PERSONAL_AERONAUTICO.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        obj_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        
                        l_GENM_PERSONAL_AERONAUTICO.Add(obj_GENM_PERSONAL_AERONAUTICO);
                    }

                    cn.Close();

                    return l_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public List<T_GENM_REPORTE_LICENCIA> prd_lista_personal_nav(string In_Criterio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_lista_personal_nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Criterio.ToUpper().Trim();
                    cmd.Parameters.Add("Out_Cur_Personal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPORTE_LICENCIA> l_GENM_PERSONAL_AERONAUTICO = new List<T_GENM_REPORTE_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPORTE_LICENCIA obj_GENM_PERSONAL_AERONAUTICO = new T_GENM_REPORTE_LICENCIA();
                        obj_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(dr["ID_PERSONAL_AERONAUTICO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.ID_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_LICENCIA"]);
                        obj_GENM_PERSONAL_AERONAUTICO.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LICENCIA"]);
                        obj_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        obj_GENM_PERSONAL_AERONAUTICO.DESCRIPCION_ESPANOL = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ESPANOL"]);
                        obj_GENM_PERSONAL_AERONAUTICO.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(dr["NRO_LICENCIA"]);
                        obj_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);

                        l_GENM_PERSONAL_AERONAUTICO.Add(obj_GENM_PERSONAL_AERONAUTICO);
                    }

                    cn.Close();

                    return l_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public Dictionary<string, object> prd_Generate_Numero_Licencia(string XID_TIPO_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.PRD_GENERATE_NRO_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_TIPO_LICENCIA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

        //PV
        public T_GENM_PERSONAL_AERONAUTICO Prd_MSelect_PersonalAeronautico(int Id_Documento, string Id_TipoDocumento, string NumeroDocumento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_CONSULTA_PERSONAL_AERO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Documento;
                    cmd.Parameters.Add("In_Id_TipoDocumento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_TipoDocumento.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NroDocumento", OracleDbType.Varchar2, ParameterDirection.Input).Value = NumeroDocumento;
                    cmd.Parameters.Add("Out_CurPersonalAeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_CurLicencias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                    o_GENM_PERSONAL_AERONAUTICO.FLAG_RESULT = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim()));
                    o_GENM_PERSONAL_AERONAUTICO.MESSAGE = cmd.Parameters[6].Value.ToString().Trim();

                    if (o_GENM_PERSONAL_AERONAUTICO.FLAG_RESULT)
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            T_GENM_LICENCIA o_Genm_Licencia = null;
                            o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PERSONAL_AERONAUTICO.APELLIDOS = dr["APELLIDO_PATERNO"].ToString() + " " + dr["APELLIDO_MATERNO"].ToString();
                            o_GENM_PERSONAL_AERONAUTICO.NOMBRES = dr["NOMBRES"].ToString();
                            o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                            o_GENM_PERSONAL_AERONAUTICO.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PERSONAL_AERONAUTICO.DESC_NACIONALIDAD = dr["DESC_NACIONALIDAD"].ToString();

                            foreach (DataRow dr1 in ds.Tables[1].Rows)
                            {
                                o_Genm_Licencia = new T_GENM_LICENCIA();
                                o_Genm_Licencia.XID_LICENCIA = CShrapEncryption.EncryptString(dr1["ID_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Licencia.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr1["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                                o_Genm_Licencia.NRO_LICENCIA = dr1["NRO_LICENCIA"].ToString();
                                o_Genm_Licencia.DESCRIPCION_ESPANOL = dr1["DESCRIPCION_ESPANOL"].ToString();
                                o_Genm_Licencia.DESCRIPCION_INGLES = dr1["DESCRIPCION_INGLES"].ToString();
                                o_Genm_Licencia.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr1["ID_TIPO_FUNCION"].ToString(), VariablesWeb.AuthKey);
                            }

                            o_GENM_PERSONAL_AERONAUTICO.o_Genm_Licencia = o_Genm_Licencia;
                        }
                    }

                    cn.Close();

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }
    }
}
