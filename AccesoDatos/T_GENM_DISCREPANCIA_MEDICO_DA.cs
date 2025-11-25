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
    public class T_GENM_DISCREPANCIA_MEDICO_DA : BaseConexion
    {
        public List<T_GENM_DISCREPANCIA_MEDICO> prd_detalle_Discrepancias(string inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_detalle_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(inspeccion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCREPANCIA_MEDICO> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCREPANCIA_MEDICO o_Genm_Discrepancia = new T_GENM_DISCREPANCIA_MEDICO();
                        o_Genm_Discrepancia.XID_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_INSPECCION_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XID_DISCREPANCIA_MEDICO = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_Genm_Discrepancia.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString();
                        o_Genm_Discrepancia.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString();
                        o_Genm_Discrepancia.DESCRIPCION_ESTADO_DISC = dr["DESCRIPCION_ESTADO_DISC"].ToString();
                        o_Genm_Discrepancia.DESCRIPCION_CRIPTICIDAD = dr["DESCRIPCION_CRIPTICIDAD"].ToString();
                        o_Genm_Discrepancia.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        o_Genm_Discrepancia.XVALIDA_LEVANTAMIENTO = DataUtil.ObjectToInt32(dr["VALIDA_LEVANTAMIENTO"]);
                        o_Genm_Discrepancia.XVALIDA_VENCIMIENTO = DataUtil.ObjectToInt32(dr["VALIDA_FECHA"]);
                        o_Genm_Discrepancia.XVALIDA_DISCREPANCIA = DataUtil.ObjectToInt32(dr["VALIDA_DISCREPANCIA"]);
                        o_Genm_Discrepancia.XVALIDA_ESTADO = DataUtil.ObjectToInt32(dr["VALIDA_ESTADO"]);
                        o_Genm_Discrepancia.OBSERVACION_RESUMEN = dr["OBSERVACION_DISC"].ToString();

                        l_Genm_Discrepancia.Add(o_Genm_Discrepancia);
                    }

                    cn.Close();
                    return l_Genm_Discrepancia;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_discrepancia(T_GENM_DISCREPANCIA_MEDICO o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_inserta_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Discrepancia", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XID_INSPECCION_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Discrepancia.FECHA_VENCIMIENTO);
                    cmd.Parameters.Add("In_Id_Tipo_Sustento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XTIPO_SUSTENTO == null ? o_Genm_Discrepancia.XTIPO_SUSTENTO : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_SUSTENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Docuemnto_Sustento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.DOCUMENTO_SUSTENTO);
                    cmd.Parameters.Add("In_Id_Discrep_Cri_Coordi", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS == null ? o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.OBSERVACION_DISC);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Discrepancia.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Discrepancia.FEC_REG;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Discrepancia", CShrapEncryption.EncryptString(cmd.Parameters[2].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_discrepancia(T_GENM_DISCREPANCIA_MEDICO o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_actualiza_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Discrepancia_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XID_DISCREPANCIA_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XID_INSPECCION_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Discrepancia.FECHA_VENCIMIENTO);
                    cmd.Parameters.Add("In_Id_Tipo_Sustento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XTIPO_SUSTENTO == null ? o_Genm_Discrepancia.XTIPO_SUSTENTO : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_SUSTENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Docuemnto_Sustento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.DOCUMENTO_SUSTENTO);
                    cmd.Parameters.Add("In_Id_Discrep_Cri_Coordi", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS == null ? o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.OBSERVACION_DISC);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Discrepancia.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Discrepancia.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Discrepancia", o_Genm_Discrepancia.XID_DISCREPANCIA_MEDICO);

                    return result;

                }
            }
        }

        public T_GENM_DISCREPANCIA_MEDICO prd_det_discr_sel(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_det_discr_sel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Discrepancia_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DISCREPANCIA_MEDICO obj_T_Genm_Discrepancia = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_Genm_Discrepancia = new T_GENM_DISCREPANCIA_MEDICO();
                        obj_T_Genm_Discrepancia.ID_DISCREPANCIA_MEDICO = 0;
                        obj_T_Genm_Discrepancia.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_VENCIMIENTO"].ToString().Trim());
                        obj_T_Genm_Discrepancia.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_T_Genm_Discrepancia.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString().Trim();
                        obj_T_Genm_Discrepancia.XID_DISCREPANCIA_MEDICO = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XID_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_INSPECCION_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString().Trim());
                        obj_T_Genm_Discrepancia.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString().Trim();
                        obj_T_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XTIPO_SUSTENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_SUSTENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        //obj_T_Genm_Discrepancia.FLG_DISCREPANCIA = dr["FLG_DISCREPANCIA"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_T_Genm_Discrepancia;

                }
            }
        }
        public Dictionary<string, object> prd_actual_estado_discrepancia(T_GENM_DISCREPANCIA_MEDICO o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_actual_estado_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XID_DISCREPANCIA_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XID_INSPECCION_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ORDEN;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Discrepancia.FEC_ACT;
                    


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

    }
}
