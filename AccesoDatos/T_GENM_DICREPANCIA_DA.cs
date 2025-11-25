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
    public class T_GENM_DICREPANCIA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public T_GENM_DISCREPANCIA prd_det_discr_sel(string XID_DISCREPANCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_det_discr_sel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_DISCREPANCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DISCREPANCIA obj_T_Genm_Discrepancia = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_Genm_Discrepancia = new T_GENM_DISCREPANCIA();
                        obj_T_Genm_Discrepancia.ID_DISCREPANCIA = 0;
                        obj_T_Genm_Discrepancia.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_VENCIMIENTO"].ToString().Trim());
                        obj_T_Genm_Discrepancia.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_T_Genm_Discrepancia.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString().Trim();

                        obj_T_Genm_Discrepancia.XDISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString().Trim());
                        obj_T_Genm_Discrepancia.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString().Trim();
                        obj_T_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XTIPO_SUSTENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_SUSTENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.FLG_DISCREPANCIA = dr["FLG_DISCREPANCIA"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_T_Genm_Discrepancia;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_Discrepancia(T_GENM_DISCREPANCIA o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XINSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_estado_discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XESTADO_DISCREPANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Discrepancia.FECHA_VENCIMIENTO);
                    cmd.Parameters.Add("In_Id_tipo_sustento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XTIPO_SUSTENTO == null ? o_Genm_Discrepancia.XTIPO_SUSTENTO : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_SUSTENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Docuemnto_sustento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.DOCUMENTO_SUSTENTO);
                    cmd.Parameters.Add("In_Id_discrep_cri_coordi", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS == null ? o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.OBSERVACION_DISC);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Discrepancia.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Discrepancia.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Discrepancia.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_tipo_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ORDEN;
                    cmd.Parameters.Add("Out_Id_Discrepancia", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());
                    result.Add("Id_Discrepancia", CShrapEncryption.EncryptString(cmd.Parameters[18].Value.ToString().Trim(),VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_discrepancia(T_GENM_DISCREPANCIA o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_actualiza_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XINSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_estado_discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XESTADO_DISCREPANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Discrepancia.FECHA_VENCIMIENTO);
                    cmd.Parameters.Add("In_Id_tipo_sustento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XTIPO_SUSTENTO == null ? o_Genm_Discrepancia.XTIPO_SUSTENTO : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_SUSTENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Docuemnto_sustento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.DOCUMENTO_SUSTENTO);
                    cmd.Parameters.Add("In_Id_discrep_cri_coordi", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS == null ? o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.OBSERVACION_DISC);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Discrepancia.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Discrepancia.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Discrepancia.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_tipo_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ORDEN;
                    cmd.Parameters.Add("In_IdDiscrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREPANCIA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());
                    result.Add("Id_Discrepancia", o_Genm_Discrepancia.XDISCREPANCIA);

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actual_estado_discrepancia(T_GENM_DISCREPANCIA o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actual_estado_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREPANCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XINSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ORDEN;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Discrepancia.FEC_ACT;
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

        public Dictionary<string, object> prd_inserta_discrepancia_lista(T_GENM_DISCREPANCIA o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_discrepancia_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Id_Discrepancia", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Genm_Discrepancia.ID_CONTENIDO_LISTA_DSA);
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XINSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_estado_discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Fecha_vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Discrepancia.FECHA_VENCIMIENTO);
                    cmd.Parameters.Add("In_Id_tipo_sustento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XTIPO_SUSTENTO == null ? o_Genm_Discrepancia.XTIPO_SUSTENTO : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_SUSTENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Docuemnto_sustento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.DOCUMENTO_SUSTENTO);
                    cmd.Parameters.Add("In_Id_discrep_cri_coordi", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS == null ? o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.OBSERVACION_DISC);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Discrepancia.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Discrepancia.FEC_REG;
                    cmd.Parameters.Add("In_Id_tipo_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ORDEN;                    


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

        public Dictionary<string, object> prd_update_discrepancia_lista(T_GENM_DISCREPANCIA o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_update_discrepancia_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Genm_Discrepancia.ID_CONTENIDO_LISTA_DSA);
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XINSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_estado_discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Fecha_vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Discrepancia.FECHA_VENCIMIENTO);
                    cmd.Parameters.Add("In_Id_tipo_sustento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XTIPO_SUSTENTO == null ? o_Genm_Discrepancia.XTIPO_SUSTENTO : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_SUSTENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Docuemnto_sustento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.DOCUMENTO_SUSTENTO);
                    cmd.Parameters.Add("In_Id_discrep_cri_coordi", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS == null ? o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS : CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.OBSERVACION_DISC);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Discrepancia.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Discrepancia.FEC_ACT;                    
                    cmd.Parameters.Add("In_Id_tipo_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Discrepancia.ORDEN;
                    cmd.Parameters.Add("In_IdDiscrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREPANCIA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Discrepancia", o_Genm_Discrepancia.XDISCREPANCIA);

                    return result;

                }
            }
        }

        public T_GENM_DISCREPANCIA prd_get_datos_discrepancia(string Id_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_datos_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Actividad.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Oficio_Gen", OracleDbType.Char, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Criticidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Sustento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Docu_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DISCREPANCIA oT_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
                    oT_GENM_DISCREPANCIA.FLG_OFICIO_GENERADO = DataUtil.ObjectToIntTryParse(cmd.Parameters[1].Value.ToString());

                    oT_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP = new T_GENM_DOCUMENTO_DISCREPANCIA();

                    List<T_MAE_DISCREP_CRITICIDAD_DS> l_T_MAE_DISCREP_CRITICIDAD_DS = new List<T_MAE_DISCREP_CRITICIDAD_DS>();                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_DISCREP_CRITICIDAD_DS obj_TMAE_DISCREP_CRITICIDAD_DS = new T_MAE_DISCREP_CRITICIDAD_DS();
                        obj_TMAE_DISCREP_CRITICIDAD_DS.ID_DISCREP_CRITICIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_DISCREP_CRITICIDAD_DS"]);
                        obj_TMAE_DISCREP_CRITICIDAD_DS.XDISCREP_CRITICIDAD_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_DISCREP_CRITICIDAD_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_T_MAE_DISCREP_CRITICIDAD_DS.Add(obj_TMAE_DISCREP_CRITICIDAD_DS);
                    }
                    oT_GENM_DISCREPANCIA.l_T_MAE_DISCREP_CRITICIDAD_DS = l_T_MAE_DISCREP_CRITICIDAD_DS.Where(p => p.ID_DISCREP_CRITICIDAD_DS <= (int)EnumDescTipoCriticidad.Minimo).ToList();

                    List<T_MAE_TIPO_SUSTENTO> l_MAE_TIPO_SUSTENTO = new List<T_MAE_TIPO_SUSTENTO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_SUSTENTO o_TMAETIPOSUSTENTO = new T_MAE_TIPO_SUSTENTO();
                        o_TMAETIPOSUSTENTO.ID_TIPO_SUSTENTO = Convert.ToInt32((dr["ID_TIPO_SUSTENTO"].ToString().Trim()));
                        o_TMAETIPOSUSTENTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAETIPOSUSTENTO.XID_TIPO_SUSTENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_SUSTENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPO_SUSTENTO.Add(o_TMAETIPOSUSTENTO);
                    }
                    oT_GENM_DISCREPANCIA.l_T_MAE_TIPO_SUSTENTO = l_MAE_TIPO_SUSTENTO;

                    List<T_MAE_TIPO_DOCUMENTO_DS> l_MAE_TIPO_DOCUMENTO_DS = new List<T_MAE_TIPO_DOCUMENTO_DS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO_DS o_TMAE_TIPO_DOCUMENTO_DS = new T_MAE_TIPO_DOCUMENTO_DS();
                        o_TMAE_TIPO_DOCUMENTO_DS.ID_TIPO_DOCUMENTO_DS = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO_DS"].ToString().Trim());
                        o_TMAE_TIPO_DOCUMENTO_DS.XID_TIPO_DOCUMENTO_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_DOCUMENTO_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_DOCUMENTO_DS.Add(o_TMAE_TIPO_DOCUMENTO_DS);
                    }
                    oT_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.T_MAE_TIPO_DOCUMENTO_DS = l_MAE_TIPO_DOCUMENTO_DS;

                    cn.Close();
                    return oT_GENM_DISCREPANCIA;

                }
            }
        }

        public string prd_valida_oficio(string In_Flag, string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_valida_oficio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Flg_Base", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Flag);
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Valida_Oficio", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string valida = cmd.Parameters[2].Value.ToString().Trim(); 
                    
                    cn.Close();
                    return valida;

                }
            }
        }

        public T_GENM_DISCREPANCIA prd_editar_discrep_lista_dsa(string XID_DISCREPANCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_editar_discrep_lista_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_DISCREPANCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DISCREPANCIA obj_T_Genm_Discrepancia = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_Genm_Discrepancia = new T_GENM_DISCREPANCIA();
                        obj_T_Genm_Discrepancia.ID_DISCREPANCIA = 0;
                        obj_T_Genm_Discrepancia.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_VENCIMIENTO"].ToString().Trim());
                        obj_T_Genm_Discrepancia.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_T_Genm_Discrepancia.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString().Trim();

                        obj_T_Genm_Discrepancia.XDISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString().Trim());
                        obj_T_Genm_Discrepancia.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString().Trim();
                        obj_T_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.XTIPO_SUSTENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_SUSTENTO"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        obj_T_Genm_Discrepancia.FLG_DISCREPANCIA = dr["FLG_DISCREPANCIA"].ToString().Trim();
                        obj_T_Genm_Discrepancia.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        obj_T_Genm_Discrepancia.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_LISTA_DSA"]).ToString(), VariablesWeb.AuthKey);
                    }

                    cn.Close();
                    return obj_T_Genm_Discrepancia;

                }
            }
        }

        public Dictionary<string, object> prd_update_lista_discrep(T_GENM_DISCREPANCIA o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_update_lista_discrep", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey);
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

        public T_GENM_DISCREPANCIA prd_get_discrep_no_prog(int Id_Coordinaicon_Tecnica, int Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_discrep_no_prog", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Coordinaicon_Tecnica);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("Out_Oficio_Gen", OracleDbType.Char, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Criticidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Sustento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Docu_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DISCREPANCIA oT_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
                    oT_GENM_DISCREPANCIA.FLG_OFICIO_GENERADO = DataUtil.ObjectToIntTryParse(cmd.Parameters[2].Value.ToString());

                    oT_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP = new T_GENM_DOCUMENTO_DISCREPANCIA();

                    List<T_MAE_DISCREP_CRITICIDAD_DS> l_T_MAE_DISCREP_CRITICIDAD_DS = new List<T_MAE_DISCREP_CRITICIDAD_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_DISCREP_CRITICIDAD_DS obj_TMAE_DISCREP_CRITICIDAD_DS = new T_MAE_DISCREP_CRITICIDAD_DS();
                        obj_TMAE_DISCREP_CRITICIDAD_DS.XDISCREP_CRITICIDAD_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_DISCREP_CRITICIDAD_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_T_MAE_DISCREP_CRITICIDAD_DS.Add(obj_TMAE_DISCREP_CRITICIDAD_DS);
                    }
                    oT_GENM_DISCREPANCIA.l_T_MAE_DISCREP_CRITICIDAD_DS = l_T_MAE_DISCREP_CRITICIDAD_DS.Where(p => p.ID_DISCREP_CRITICIDAD_DS <= (int)EnumDescTipoCriticidad.Minimo).ToList();

                    List<T_MAE_TIPO_SUSTENTO> l_MAE_TIPO_SUSTENTO = new List<T_MAE_TIPO_SUSTENTO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_SUSTENTO o_TMAETIPOSUSTENTO = new T_MAE_TIPO_SUSTENTO();
                        o_TMAETIPOSUSTENTO.ID_TIPO_SUSTENTO = Convert.ToInt32((dr["ID_TIPO_SUSTENTO"].ToString().Trim()));
                        o_TMAETIPOSUSTENTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAETIPOSUSTENTO.XID_TIPO_SUSTENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_SUSTENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPO_SUSTENTO.Add(o_TMAETIPOSUSTENTO);
                    }
                    oT_GENM_DISCREPANCIA.l_T_MAE_TIPO_SUSTENTO = l_MAE_TIPO_SUSTENTO;

                    List<T_MAE_TIPO_DOCUMENTO_DS> l_MAE_TIPO_DOCUMENTO_DS = new List<T_MAE_TIPO_DOCUMENTO_DS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO_DS o_TMAE_TIPO_DOCUMENTO_DS = new T_MAE_TIPO_DOCUMENTO_DS();
                        o_TMAE_TIPO_DOCUMENTO_DS.ID_TIPO_DOCUMENTO_DS = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO_DS"].ToString().Trim());
                        o_TMAE_TIPO_DOCUMENTO_DS.XID_TIPO_DOCUMENTO_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_DOCUMENTO_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_DOCUMENTO_DS.Add(o_TMAE_TIPO_DOCUMENTO_DS);
                    }
                    oT_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.T_MAE_TIPO_DOCUMENTO_DS = l_MAE_TIPO_DOCUMENTO_DS;

                    cn.Close();
                    return oT_GENM_DISCREPANCIA;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_observacion(T_GENM_DISCREPANCIA o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_observacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Discrepancia", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XINSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Genm_Discrepancia.OBSERVACION_DISC);
                    cmd.Parameters.Add("In_Id_tipo_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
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

        public Dictionary<string, object> prd_actualiza_observacion(T_GENM_DISCREPANCIA o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_actualiza_observacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_IdDiscrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREPANCIA, VariablesWeb.AuthKey);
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
                    result.Add("Id_Discrepancia", o_Genm_Discrepancia.XDISCREPANCIA);

                    return result;

                }
            }
        }

        public T_GENM_DISCREPANCIA prd_get_observacion(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_get_observacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DISCREPANCIA obj_T_Genm_Discrepancia = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_Genm_Discrepancia = new T_GENM_DISCREPANCIA();
                        obj_T_Genm_Discrepancia.ID_DISCREPANCIA = 0;
                        obj_T_Genm_Discrepancia.XDISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Genm_Discrepancia.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString().Trim());
                        obj_T_Genm_Discrepancia.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString().Trim();                        
                    }

                    cn.Close();
                    return obj_T_Genm_Discrepancia;

                }
            }
        }

        public Dictionary<string, object> prd_borrar_discrepancia(T_GENM_DISCREPANCIA o_Genm_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_borrar_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XDISCREPANCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Discrepancia.XINSPECCION, VariablesWeb.AuthKey);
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
