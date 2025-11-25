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
    public class T_GEND_DISPOSICION_INFRACCION_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_Sometimiento(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_Sometimiento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_TRAMITE.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMEN_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;
                    cmd.Parameters.Add("In_Fec_Notificacion_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_NOTIFICACION_DIS;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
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

        
        public Dictionary<string, object> prd_actualiza_Sometimiento(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_Sometimiento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Disposicion_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DISPOSICION_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_TRAMITE.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMEN_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;
                    cmd.Parameters.Add("In_Fec_Notificacion_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_NOTIFICACION_DIS;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());
                    
                   
                    return result;
                }
            }
                
        }

        public T_GEND_DISPOSICION_INFRACCION prd_det_all_infraccion(string xid_detalle_infraccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_all_infraccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Det_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_detalle_infraccion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Det_Infraccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_DISPOSICION_INFRACCION obj_T_GEND_DISPOSICION_INFRACCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GEND_DISPOSICION_INFRACCION = new T_GEND_DISPOSICION_INFRACCION();

                        obj_T_GEND_DISPOSICION_INFRACCION.XID_DETALLE_INFRACCION = CShrapEncryption.EncryptString(dr["ID_DETALLE_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DISPOSICION_INFRACCION.XID_DISPOSICION_INFRACCION = CShrapEncryption.EncryptString(dr["ID_DISPOSICION_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DISPOSICION_INFRACCION.DESC_UNIDAD = dr["DESC_UNIDAD"].ToString().Trim();
                        obj_T_GEND_DISPOSICION_INFRACCION.DESC_ACCION = dr["DESC_ACCION"].ToString().Trim();
                        obj_T_GEND_DISPOSICION_INFRACCION.DESC_DOC = dr["DESC_DOC"].ToString().Trim();
                        obj_T_GEND_DISPOSICION_INFRACCION.STR_FEC_DOC = dr["FEC_DOC"].ToString().Trim();

                        obj_T_GEND_DISPOSICION_INFRACCION.XID_TIPO_DOC_TRAMITE = dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim()!="" ?  CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey): "";
                        obj_T_GEND_DISPOSICION_INFRACCION.NUM_DOC_TRAMITE = dr["NUM_DOC_TRAMITE"].ToString().Trim();
                        obj_T_GEND_DISPOSICION_INFRACCION.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DISPOSICION_INFRACCION.SEGMEN_DOC_TRAMITE = dr["SEGMENT_DOC_TRAMITE"].ToString().Trim();

                        if (dr["FEC_EMISION_DIS"].ToString().Trim() != "")
                        {
                            obj_T_GEND_DISPOSICION_INFRACCION.FEC_EMISION_DIS = Convert.ToDateTime(dr["FEC_EMISION_DIS"].ToString().Trim()).Date;
                        }

                        obj_T_GEND_DISPOSICION_INFRACCION.XID_TIPO_DOC_NOTI = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_NOTI"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DISPOSICION_INFRACCION.NUM_DOC_NOTI = dr["NUM_DOC_NOTI"].ToString().Trim();
                        obj_T_GEND_DISPOSICION_INFRACCION.XID_ANO_NOTI = CShrapEncryption.EncryptString(dr["ID_ANO_NOTI"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DISPOSICION_INFRACCION.SEGMENT_DOC_NOTI = dr["SEGMENT_DOC_NOTI"].ToString().Trim();

                        string str_anio = dr["FEC_EMISION_NOTI"].ToString().Trim();

                        if (str_anio!="")
                        {
                            obj_T_GEND_DISPOSICION_INFRACCION.FEC_EMISION_NOTI = Convert.ToDateTime(dr["FEC_EMISION_NOTI"].ToString().Trim()).Date;
                        }

                        if (dr["FEC_NOTIFICACION_DIS"].ToString().Trim()!="")
                        {
                            obj_T_GEND_DISPOSICION_INFRACCION.FEC_NOTIFICACION_DIS = Convert.ToDateTime(dr["FEC_NOTIFICACION_DIS"].ToString().Trim()).Date;
                        }
                        else
                        {
                            obj_T_GEND_DISPOSICION_INFRACCION.FEC_NOTIFICACION_DIS = DateTime.Now;
                        }

                        

                        obj_T_GEND_DISPOSICION_INFRACCION.XID_TIPO_SANCION = CShrapEncryption.EncryptString(dr["ID_TIPO_SANCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DISPOSICION_INFRACCION.CANT_UIT = Convert.ToDecimal(dr["CANT_UIT"].ToString().Trim());
                        obj_T_GEND_DISPOSICION_INFRACCION.XID_UIT = CShrapEncryption.EncryptString(dr["ID_UIT"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_T_GEND_DISPOSICION_INFRACCION.MONTO_NOTIF = Convert.ToDecimal(dr["MONTO_NOTIF"].ToString().Trim());
                        obj_T_GEND_DISPOSICION_INFRACCION.CANT_TIEMPO = Convert.ToInt32(dr["CANT_TIEMPO"].ToString().Trim());

                        obj_T_GEND_DISPOSICION_INFRACCION.XID_TIEMPO_SANCION = CShrapEncryption.EncryptString(dr["ID_TIEMPO_SANCION"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_T_GEND_DISPOSICION_INFRACCION.XID_TIPO_DOC_REC = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_REC"].ToString().Trim(),VariablesWeb.AuthKey);
                        obj_T_GEND_DISPOSICION_INFRACCION.NUM_DOC_REC = dr["NUM_DOC_REC"].ToString().Trim();
                        obj_T_GEND_DISPOSICION_INFRACCION.XID_ANO_REC = CShrapEncryption.EncryptString(dr["ID_ANO_REC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DISPOSICION_INFRACCION.XID_TIPO_RESULTADO = CShrapEncryption.EncryptString(dr["ID_TIPO_RESULTADO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DISPOSICION_INFRACCION.OBS_RESULTADO = dr["OBS_RESULTADO"].ToString().Trim();

                        //obj_T_GEND_DISPOSICION_INFRACCION.MONTO_NOTIF = Convert.ToDecimal(dr["MONTO_NOTIF"].ToString().Trim());
                        obj_T_GEND_DISPOSICION_INFRACCION.XID_TIPO_PAGO = CShrapEncryption.EncryptString(dr["ID_TIPO_PAGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GEND_DISPOSICION_INFRACCION.PORC_BENEFICIO = Convert.ToDecimal(dr["PORC_BENEFICIO"].ToString().Trim());
                        obj_T_GEND_DISPOSICION_INFRACCION.MONTO_PAGO = Convert.ToDecimal(dr["MONTO_PAGO"].ToString().Trim());
                        obj_T_GEND_DISPOSICION_INFRACCION.NRO_RECIBO = dr["NRO_RECIBO"].ToString().Trim();
                        if (dr["FEC_PAGO"].ToString().Trim() != "")
                        {
                            obj_T_GEND_DISPOSICION_INFRACCION.FEC_PAGO = Convert.ToDateTime(dr["FEC_PAGO"].ToString().Trim()).Date;
                        }
                        obj_T_GEND_DISPOSICION_INFRACCION.DESC_EXPEDIENTE = dr["DESC_EXPEDIENTE"].ToString().Trim();


                    }

                    cn.Close();
                    return obj_T_GEND_DISPOSICION_INFRACCION;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_Dictamen(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_Dictamen", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_TRAMITE.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMEN_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;
                    cmd.Parameters.Add("In_Fec_Notificacion_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_NOTIFICACION_DIS;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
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


        public Dictionary<string, object> prd_actualiza_Dictamen(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_Dictamen", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Disposicion_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DISPOSICION_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_TRAMITE.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMEN_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;
                    cmd.Parameters.Add("In_Fec_Notificacion_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_NOTIFICACION_DIS;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());


                    return result;
                }
            }

        }

        public Dictionary<string, object> prd_inserta_NotificacionRD(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_NotificacionRD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    //cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_TRAMITE.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMEN_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Noti", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_NOTI.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Noti", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_NOTI.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio_Noti", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_NOTI.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Noti", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMENT_DOC_NOTI.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Noti", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_NOTI;

                    cmd.Parameters.Add("In_Fec_Notificacion_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_NOTIFICACION_DIS;

                    cmd.Parameters.Add("In_Id_Tipo_Sancion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_SANCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Cant_UIt", OracleDbType.Decimal, ParameterDirection.Input).Value = objDisposicion.CANT_UIT;
                    
                    //Para la UIT
                    int num_Id_UIT = 0;
                    if (objDisposicion.XID_UIT.ToString().Trim() != "0")
                    {
                        num_Id_UIT = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_UIT.ToString().Trim(), VariablesWeb.AuthKey));
                    }

                    cmd.Parameters.Add("In_Id_UIT", OracleDbType.Int32, ParameterDirection.Input).Value = num_Id_UIT;
                    cmd.Parameters.Add("In_Monto_UIT", OracleDbType.Decimal, ParameterDirection.Input).Value = objDisposicion.MONTO_NOTIF;

                    cmd.Parameters.Add("In_Cant_Tiempo", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.CANT_TIEMPO;

                    //Para el tiempo de sancion
                    int num_tiempo_sancion = 0;
                    if (DataUtil.NullString(objDisposicion.XID_TIEMPO_SANCION).Trim().Equals(string.Empty))
                    {
                        num_tiempo_sancion = 0;
                    }
                    else
                    {
                        num_tiempo_sancion = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIEMPO_SANCION.ToString().Trim(), VariablesWeb.AuthKey));
                    }

                    cmd.Parameters.Add("In_Id_Tiempo_Sancion", OracleDbType.Int32, ParameterDirection.Input).Value = num_tiempo_sancion;

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[22].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[23].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public Dictionary<string, object> prd_actualiza_NotificacionRD(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_NotificacionRD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Disposicion_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DISPOSICION_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    //cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_TRAMITE.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMEN_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Noti", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_NOTI.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Noti", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_NOTI.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio_Noti", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_NOTI.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Noti", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMENT_DOC_NOTI.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Noti", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_NOTI;

                    cmd.Parameters.Add("In_Fec_Notificacion_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_NOTIFICACION_DIS;

                    cmd.Parameters.Add("In_Id_Tipo_Sancion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_SANCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Cant_UIt", OracleDbType.Decimal, ParameterDirection.Input).Value = objDisposicion.CANT_UIT;

                    //Para la UIT
                    int num_Id_UIT = 0;
                    if (objDisposicion.XID_UIT.ToString().Trim() != "0")
                    {
                        num_Id_UIT = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_UIT.ToString().Trim(), VariablesWeb.AuthKey));
                    }

                    cmd.Parameters.Add("In_Id_UIT", OracleDbType.Int32, ParameterDirection.Input).Value = num_Id_UIT;
                    cmd.Parameters.Add("In_Monto_UIT", OracleDbType.Decimal, ParameterDirection.Input).Value = objDisposicion.MONTO_NOTIF;

                    cmd.Parameters.Add("In_Cant_Tiempo", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.CANT_TIEMPO;

                    //Para el tiempo de sancion
                    int num_tiempo_sancion = 0;
                    if (DataUtil.NullString(objDisposicion.XID_TIEMPO_SANCION).Trim().Equals(string.Empty))
                    {
                        num_tiempo_sancion = 0;
                    }
                    else
                    {
                        num_tiempo_sancion = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIEMPO_SANCION.ToString().Trim(), VariablesWeb.AuthKey));
                    }

                    cmd.Parameters.Add("In_Id_Tiempo_Sancion", OracleDbType.Int32, ParameterDirection.Input).Value = num_tiempo_sancion;

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[23].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[24].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_RecursoReconsideracion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_RecursoRec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_REC.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Rec", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_REC.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_REC.ToString().Trim(), VariablesWeb.AuthKey));

                    //cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_TRAMITE.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE == null ? "" : objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XANO==null? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMEN_DOC_TRAMITE == null ? "" : objDisposicion.SEGMEN_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Noti", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XID_TIPO_DOC_NOTI==null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_NOTI.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Noti", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_NOTI == null ? "" : objDisposicion.NUM_DOC_NOTI.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio_Noti", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XID_ANO_NOTI==null ? 0 :Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_NOTI.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Noti", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMENT_DOC_NOTI == null ? "" : objDisposicion.SEGMENT_DOC_NOTI.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Noti", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_NOTI;
                    cmd.Parameters.Add("In_Fec_Notificacion_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_NOTIFICACION_DIS;

                    cmd.Parameters.Add("In_Id_Tipo_Resultado", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XID_TIPO_RESULTADO==null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_RESULTADO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_ObsResultado", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.OBS_RESULTADO == null ? "" : objDisposicion.OBS_RESULTADO.ToString().Trim();

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[21].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[22].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public Dictionary<string, object> prd_actualiza_RecursoReconsideracion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_RecursoRec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Disposicion_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DISPOSICION_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_REC.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Rec", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_REC.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_REC.ToString().Trim(), VariablesWeb.AuthKey));

                    //cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_TRAMITE.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE == null ? "" : objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XANO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMEN_DOC_TRAMITE == null ? "" : objDisposicion.SEGMEN_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Noti", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XID_TIPO_DOC_NOTI == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_NOTI.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Noti", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_NOTI == null ? "" : objDisposicion.NUM_DOC_NOTI.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio_Noti", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XID_ANO_NOTI == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_NOTI.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Noti", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMENT_DOC_NOTI == null ? "" : objDisposicion.SEGMENT_DOC_NOTI.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Noti", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_NOTI;
                    cmd.Parameters.Add("In_Fec_Notificacion_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_NOTIFICACION_DIS;

                    cmd.Parameters.Add("In_Id_Tipo_Resultado", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XID_TIPO_RESULTADO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_RESULTADO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_ObsResultado", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.OBS_RESULTADO == null ? "" : objDisposicion.OBS_RESULTADO.ToString().Trim();

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[22].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[23].Value.ToString().Trim());


                    return result;
                }
            }

        }


        public Dictionary<string, object> prd_inserta_RecursoApelacion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_RecursoApelacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_REC.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Rec", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_REC.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_REC.ToString().Trim(), VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE == null ? "" : objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XANO==null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMEN_DOC_TRAMITE == null ? "" : objDisposicion.SEGMEN_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;

                    cmd.Parameters.Add("In_Fec_Notificacion_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_NOTIFICACION_DIS;

                    cmd.Parameters.Add("In_Id_Tipo_Resultado", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XID_TIPO_RESULTADO==null ? 0 :Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_RESULTADO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_ObsResultado", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.OBS_RESULTADO == null ? "" : objDisposicion.OBS_RESULTADO.ToString().Trim();

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[16].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[17].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public Dictionary<string, object> prd_actualiza_RecursoApelacion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_RecursoApelacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Disposicion_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DISPOSICION_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_REC.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Num_Doc_Rec", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_REC.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_REC.ToString().Trim(), VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE == null ? "" : objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XANO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Segment_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.SEGMEN_DOC_TRAMITE == null ? "" : objDisposicion.SEGMEN_DOC_TRAMITE.ToString().Trim();
                    cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;

                    cmd.Parameters.Add("In_Fec_Notificacion_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_NOTIFICACION_DIS;

                    cmd.Parameters.Add("In_Id_Tipo_Resultado", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XID_TIPO_RESULTADO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_RESULTADO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_ObsResultado", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.OBS_RESULTADO == null ? "" : objDisposicion.OBS_RESULTADO.ToString().Trim();

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[17].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[18].Value.ToString().Trim());


                    return result;
                }
            }
        }

            public decimal prd_det_monto_notif(string xid_detalle_infraccion)
            {
                using (OracleConnection cn = new OracleConnection(cadena))
                {
                    using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_monto_notif", cn))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();

                        cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_detalle_infraccion.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("Out_Monto", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        cn.Close();

                        decimal resultado = Convert.ToDecimal(cmd.Parameters[1].Value.ToString().Trim());

                        return resultado;
                    }
                }

            }


            public Dictionary<string, object> prd_inserta_ProntoPago(T_GEND_DISPOSICION_INFRACCION objDisposicion)
            {
                using (OracleConnection cn = new OracleConnection(cadena))
                {
                    using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_ProntoPago", cn))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                        
                        cmd.Parameters.Add("In_Id_Tipo_Doc_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_REC.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Num_Doc_Rec", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_REC.ToString().Trim();
                        cmd.Parameters.Add("In_Id_Anio_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_REC.ToString().Trim(), VariablesWeb.AuthKey));
                        
                        cmd.Parameters.Add("In_Monto_Notif", OracleDbType.Decimal, ParameterDirection.Input).Value = Convert.ToDecimal(objDisposicion.MONTO_NOTIF.ToString().Trim());
                        cmd.Parameters.Add("In_Id_Tipo_Pago", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_PAGO.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Monto_Pago", OracleDbType.Decimal, ParameterDirection.Input).Value = Convert.ToDecimal(objDisposicion.MONTO_PAGO.ToString().Trim());
                        cmd.Parameters.Add("In_Num_Recibo", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NRO_RECIBO.ToString().Trim();
                        cmd.Parameters.Add("In_Fec_Pago", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_PAGO;
                        cmd.Parameters.Add("In_Porc_Beneficio", OracleDbType.Decimal, ParameterDirection.Input).Value = Convert.ToDecimal(objDisposicion.PORC_BENEFICIO.ToString().Trim());
                        
                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                        cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                        cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                        cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        cn.Close();

                        Dictionary<string, object> result = new Dictionary<string, object>();

                        result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[15].Value.ToString().Trim())));
                        result.Add("message", cmd.Parameters[16].Value.ToString().Trim());

                        return result;

                    }
                }
            }


            public Dictionary<string, object> prd_actualiza_ProntoPago(T_GEND_DISPOSICION_INFRACCION objDisposicion)
            {

                using (OracleConnection cn = new OracleConnection(cadena))
                {
                    using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_ProntoPago", cn))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_Disposicion_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DISPOSICION_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_Tipo_Doc_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_REC.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Num_Doc_Rec", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_REC.ToString().Trim();
                        cmd.Parameters.Add("In_Id_Anio_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_REC.ToString().Trim(), VariablesWeb.AuthKey));

                        cmd.Parameters.Add("In_Monto_Notif", OracleDbType.Decimal, ParameterDirection.Input).Value = Convert.ToDecimal(objDisposicion.MONTO_NOTIF.ToString().Trim());
                        cmd.Parameters.Add("In_Id_Tipo_Pago", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_PAGO.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Monto_Pago", OracleDbType.Decimal, ParameterDirection.Input).Value = Convert.ToDecimal(objDisposicion.MONTO_PAGO.ToString().Trim());
                        cmd.Parameters.Add("In_Num_Recibo", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NRO_RECIBO.ToString().Trim();
                        cmd.Parameters.Add("In_Fec_Pago", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_PAGO;
                        cmd.Parameters.Add("In_Porc_Beneficio", OracleDbType.Decimal, ParameterDirection.Input).Value = Convert.ToDecimal(objDisposicion.PORC_BENEFICIO.ToString().Trim());

                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                        cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                        cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                        cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        cn.Close();

                        Dictionary<string, object> result = new Dictionary<string, object>();

                        result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[16].Value.ToString().Trim())));
                        result.Add("message", cmd.Parameters[17].Value.ToString().Trim());


                        return result;
                    }
                }

            }


            public T_GEND_DISPOSICION_INFRACCION prd_det_disposicion_copiado(string xid_detalle_infraccion)
            {
                using (OracleConnection cn = new OracleConnection(cadena))
                {
                    using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_disposicion_copiado", cn))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_detalle_infraccion.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("Out_Cur_Disposicion_Infrac", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        T_GEND_DISPOSICION_INFRACCION obj_T_GEND_DISPOSICION_INFRACCION = null;

                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            obj_T_GEND_DISPOSICION_INFRACCION = new T_GEND_DISPOSICION_INFRACCION();
                            obj_T_GEND_DISPOSICION_INFRACCION.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey);
                            obj_T_GEND_DISPOSICION_INFRACCION.NUM_DOC_TRAMITE = dr["NUM_DOC_TRAMITE"].ToString().Trim();
                            obj_T_GEND_DISPOSICION_INFRACCION.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                            obj_T_GEND_DISPOSICION_INFRACCION.SEGMEN_DOC_TRAMITE = dr["SEGMENT_DOC_TRAMITE"].ToString().Trim();
                            obj_T_GEND_DISPOSICION_INFRACCION.FEC_NOTIFICACION_DIS = Convert.ToDateTime(dr["FEC_EMISION_DIS"].ToString().Trim()).Date;
                        }

                        cn.Close();
                        return obj_T_GEND_DISPOSICION_INFRACCION;
                    }
                }
            }

            public Dictionary<string, object> prd_inserta_ProcesoContencioso(T_GEND_DISPOSICION_INFRACCION objDisposicion)
            {
                using (OracleConnection cn = new OracleConnection(cadena))
                {
                    using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_ProcesoCont", cn))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_Tipo_Doc_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_REC.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Num_Doc_Rec", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_REC.ToString().Trim();
                        cmd.Parameters.Add("In_Id_Anio_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_REC.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Desc_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.DESC_EXPEDIENTE == null ? "" : objDisposicion.DESC_EXPEDIENTE.ToString().Trim();
                        cmd.Parameters.Add("In_Id_Tipo_Resultado", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XID_TIPO_RESULTADO==null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_RESULTADO.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Obs_Resultado", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.OBS_RESULTADO == null ? "" : objDisposicion.OBS_RESULTADO.ToString().Trim();
                        
                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                        cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                        cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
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


            public Dictionary<string, object> prd_actualiza_ProcesoContencioso(T_GEND_DISPOSICION_INFRACCION objDisposicion)
            {

                using (OracleConnection cn = new OracleConnection(cadena))
                {
                    using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_ProcesoCont", cn))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_Disposicion_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DISPOSICION_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_Tipo_Doc_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_REC.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Num_Doc_Rec", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_REC.ToString().Trim();
                        cmd.Parameters.Add("In_Id_Anio_Rec", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO_REC.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Desc_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.DESC_EXPEDIENTE == null ? "" : objDisposicion.DESC_EXPEDIENTE.ToString().Trim();
                        cmd.Parameters.Add("In_Id_Tipo_Resultado", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.XID_TIPO_RESULTADO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_RESULTADO.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Obs_Resultado", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.OBS_RESULTADO == null ? "" : objDisposicion.OBS_RESULTADO.ToString().Trim();

                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                        cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                        cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                        cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        cn.Close();

                        Dictionary<string, object> result = new Dictionary<string, object>();

                        result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                        result.Add("message", cmd.Parameters[14].Value.ToString().Trim());


                        return result;
                    }
                }

            }

            public Dictionary<string, object> prd_inserta_ProcesoSuspencion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
            {
                using (OracleConnection cn = new OracleConnection(cadena))
                {
                    using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_ProcesoSusp", cn))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));

                        cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_TRAMITE.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                        cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;

                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                        cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                        cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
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


            public Dictionary<string, object> prd_actualiza_ProcesoSuspencion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
            {

                using (OracleConnection cn = new OracleConnection(cadena))
                {
                    using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_ProcesoSusp", cn))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_Disposicion_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DISPOSICION_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC_TRAMITE.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC_TRAMITE.ToString().Trim();
                        cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XANO.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Fec_Emision_Dis", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_EMISION_DIS;

                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                        cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                        cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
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


            public Dictionary<string, object> prd_inserta_PagoCoctivo(T_GEND_PAGOS_INFRACCION objDisposicion)
            {
                using (OracleConnection cn = new OracleConnection(cadena))
                {
                    using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_PagoCoctivo", cn))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));

                        cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC.ToString().Trim();
                        cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO.ToString().Trim(), VariablesWeb.AuthKey));
                        
                        cmd.Parameters.Add("In_Nro_recibo", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NRO_RECIBO;
                        cmd.Parameters.Add("In_Monto", OracleDbType.Decimal, ParameterDirection.Input).Value = Convert.ToDecimal(objDisposicion.MONTO.ToString().Trim());
                        cmd.Parameters.Add("In_Fec_Pago", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_PAGO;

                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                        cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                        cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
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

            public Dictionary<string, object> prd_actualiza_PagoCoctivo(T_GEND_PAGOS_INFRACCION objDisposicion)
            {
                using (OracleConnection cn = new OracleConnection(cadena))
                {
                    using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_PagoCoctivo", cn))
                    {
                        cmd.BindByName = true;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("In_Id_Detalle_Pago", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_PAGO_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Id_Detalle_Infrac", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_DETALLE_INFRACCION.ToString().Trim(), VariablesWeb.AuthKey));

                        cmd.Parameters.Add("In_Id_Tipo_Doc_Tram", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_TIPO_DOC.ToString().Trim(), VariablesWeb.AuthKey));
                        cmd.Parameters.Add("In_Num_Doc_Tram", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NUM_DOC.ToString().Trim();
                        cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDisposicion.XID_ANO.ToString().Trim(), VariablesWeb.AuthKey));

                        cmd.Parameters.Add("In_Nro_recibo", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDisposicion.NRO_RECIBO;
                        cmd.Parameters.Add("In_Monto", OracleDbType.Decimal, ParameterDirection.Input).Value = Convert.ToDecimal(objDisposicion.MONTO.ToString().Trim());
                        cmd.Parameters.Add("In_Fec_Pago", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_PAGO;

                        cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = 1;
                        cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_REG;
                        cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_REG;
                        cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDisposicion.ID_USUARIO_ACT;
                        cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDisposicion.FEC_ACT;
                        cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        OracleDataAdapter da = new OracleDataAdapter(cmd);

                        cn.Close();

                        Dictionary<string, object> result = new Dictionary<string, object>();

                        result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                        result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                        return result;

                    }
                }
            }


    }
}
