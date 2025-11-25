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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_CALENDARIO_ALERTA_JIAC_DA : BaseConexion
    {
        public Dictionary<string, object> prd_ValidaInsertAlerta(T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioJIAC, XElement xEleInfraccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_ValidaInsertAlerta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_XmlElement", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInfraccion.ToString();
                    cmd.Parameters.Add("In_Id_Alerta", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objCalendarioJIAC.XID_ALERTA,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_FechaAlerta", OracleDbType.Date, ParameterDirection.Input).Value = objCalendarioJIAC.FEC_DESDE;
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

        public Dictionary<string, object> prd_InsertAlertaJIAc(T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioJIAC, XElement xEleInfraccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_InsertAlertaMulti", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_XmlElement", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInfraccion.ToString();
                    cmd.Parameters.Add("In_Id_Alerta", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objCalendarioJIAC.XID_ALERTA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_FecAlert", OracleDbType.Date, ParameterDirection.Input).Value = objCalendarioJIAC.FEC_DESDE.Date;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objCalendarioJIAC.OBSERVACION==null?"": objCalendarioJIAC.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objCalendarioJIAC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objCalendarioJIAC.FEC_REG;
                    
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


        public List<T_GEND_CALENDARIO_ALERTA_JIAC> prd_sel_AlertasJIAT(string XID_ANO, string XID_MES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_AlertasJIAT", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_ANO.Trim());
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_MES.Trim());
                    cmd.Parameters.Add("Out_Cur_alertasJIAC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CALENDARIO_ALERTA_JIAC> L_GEND_CALENDARIO_ALERTA_JIAC = new List<T_GEND_CALENDARIO_ALERTA_JIAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
                        o_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA = CShrapEncryption.EncryptString(dr["ID_CALENDARIO_ALERTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CALENDARIO_ALERTA_JIAC.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CALENDARIO_ALERTA_JIAC.XID_ALERTA = CShrapEncryption.EncryptString(dr["ID_ALERTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CALENDARIO_ALERTA_JIAC.DESC_ALERTA = dr["DESC_ALERTA"].ToString().Trim();
                        o_GEND_CALENDARIO_ALERTA_JIAC.NOMBRE_INFRACTOR = dr["NOMBRE_INFRACTOR"].ToString().Trim();
                        o_GEND_CALENDARIO_ALERTA_JIAC.FEC_DESDE = Convert.ToDateTime(dr["FEC_DESDE"]);
                        o_GEND_CALENDARIO_ALERTA_JIAC.FEC_HASTA = Convert.ToDateTime(dr["FEC_HASTA"]);
                        o_GEND_CALENDARIO_ALERTA_JIAC.FLG_ALERTA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ALERTA"].ToString()));
                        o_GEND_CALENDARIO_ALERTA_JIAC.id = o_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA;
                        o_GEND_CALENDARIO_ALERTA_JIAC.title = o_GEND_CALENDARIO_ALERTA_JIAC.NOMBRE_INFRACTOR;
                        o_GEND_CALENDARIO_ALERTA_JIAC.start = o_GEND_CALENDARIO_ALERTA_JIAC.FEC_DESDE.ToString("yyyy-MM-dd");
                        o_GEND_CALENDARIO_ALERTA_JIAC.end = o_GEND_CALENDARIO_ALERTA_JIAC.FEC_HASTA.ToString("yyyy-MM-dd");
                        o_GEND_CALENDARIO_ALERTA_JIAC.color = dr["COLOR"].ToString().Trim();
                        o_GEND_CALENDARIO_ALERTA_JIAC.data_toogle = "prueba";
                        L_GEND_CALENDARIO_ALERTA_JIAC.Add(o_GEND_CALENDARIO_ALERTA_JIAC);
                    }

                    cn.Close();
                    return L_GEND_CALENDARIO_ALERTA_JIAC;
                }
            }
        }



        public T_GEND_CALENDARIO_ALERTA_JIAC prd_det_Alerta(T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_AlertaJIAC1", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CalendarioAlerta", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Alertas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_CALENDARIO_ALERTA_JIAC obj_TGEND_CALENDARIO_ALERTA_JIAC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();

                        obj_TGEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA = CShrapEncryption.EncryptString(dr["ID_CALENDARIO_ALERTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_CALENDARIO_ALERTA_JIAC.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_CALENDARIO_ALERTA_JIAC.XID_ALERTA = CShrapEncryption.EncryptString(dr["ID_ALERTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_CALENDARIO_ALERTA_JIAC.NOMBRE_INFRACTOR = dr["NOMBRE_INFRACTOR"].ToString().Trim();
                        obj_TGEND_CALENDARIO_ALERTA_JIAC.FEC_DESDE = Convert.ToDateTime(dr["FEC_DESDE"].ToString());
                        obj_TGEND_CALENDARIO_ALERTA_JIAC.OBSERVACION = dr["OBSERVACION"].ToString();
                    }

                    cn.Close();
                    return obj_TGEND_CALENDARIO_ALERTA_JIAC;
                }
            }
        }

        public Dictionary<string, object> prd_UpdateAlertaJIAc(T_GEND_CALENDARIO_ALERTA_JIAC objAlertaJIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_UpdateAlertaJIAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CalendarioAlerta", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objAlertaJIAC.XID_CALENDARIO_ALERTA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Alerta", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objAlertaJIAC.XID_ALERTA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_FecAlert", OracleDbType.Date, ParameterDirection.Input).Value = objAlertaJIAC.FEC_DESDE.Date;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAlertaJIAC.OBSERVACION == null ? "" : objAlertaJIAC.OBSERVACION.ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objAlertaJIAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objAlertaJIAC.FEC_ACT;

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

        public Dictionary<string, object> prd_InsertaEventoExtra(T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioJIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_InsertaEventoExtra", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_FechaDesde", OracleDbType.Date, ParameterDirection.Input).Value = objCalendarioJIAC.FEC_DESDE;
                    cmd.Parameters.Add("In_FechaHasta", OracleDbType.Date, ParameterDirection.Input).Value = objCalendarioJIAC.FEC_HASTA;
                    cmd.Parameters.Add("In_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = objCalendarioJIAC.TITULO.ToString().Trim();
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objCalendarioJIAC.OBSERVACION.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objCalendarioJIAC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objCalendarioJIAC.FEC_REG;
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

        public Dictionary<string, object> prd_UpdateEventoExtra(T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioJIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_UpdateEventoExtra", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_CalendarioAlerta", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objCalendarioJIAC.XID_CALENDARIO_ALERTA,VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_FechaDesde", OracleDbType.Date, ParameterDirection.Input).Value = objCalendarioJIAC.FEC_DESDE;
                    cmd.Parameters.Add("In_FechaHasta", OracleDbType.Date, ParameterDirection.Input).Value = objCalendarioJIAC.FEC_HASTA;
                    cmd.Parameters.Add("In_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = objCalendarioJIAC.TITULO.ToString().Trim();
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objCalendarioJIAC.OBSERVACION.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objCalendarioJIAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objCalendarioJIAC.FEC_ACT;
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

        public T_GEND_CALENDARIO_ALERTA_JIAC prd_det_AlertaExtra(T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_AlertaJIAC_Exra", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CalendarioAlerta", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Alertas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_CALENDARIO_ALERTA_JIAC obj_TGEND_CALENDARIO_ALERTA_JIAC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();

                        obj_TGEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA = CShrapEncryption.EncryptString(dr["ID_CALENDARIO_ALERTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_CALENDARIO_ALERTA_JIAC.FEC_DESDE = Convert.ToDateTime(dr["FEC_DESDE"].ToString());
                        obj_TGEND_CALENDARIO_ALERTA_JIAC.FEC_HASTA = Convert.ToDateTime(dr["FEC_HASTA"].ToString());
                        obj_TGEND_CALENDARIO_ALERTA_JIAC.TITULO = dr["TITULO"].ToString().Trim();
                        obj_TGEND_CALENDARIO_ALERTA_JIAC.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_TGEND_CALENDARIO_ALERTA_JIAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                    }

                    cn.Close();
                    return obj_TGEND_CALENDARIO_ALERTA_JIAC;
                }
            }
        }

        public List<T_GEND_CALENDARIO_ALERTA_JIAC> prd_sel_AlertasJIAc(string XID_ANO, string XID_MES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_AlertasJIAc", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_ANO.Trim());
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_MES.Trim());
                    cmd.Parameters.Add("Out_Cur_alertasJIAC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CALENDARIO_ALERTA_JIAC> L_GEND_CALENDARIO_ALERTA_JIAC = new List<T_GEND_CALENDARIO_ALERTA_JIAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
                        o_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA = CShrapEncryption.EncryptString(dr["ID_CALENDARIO_ALERTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CALENDARIO_ALERTA_JIAC.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CALENDARIO_ALERTA_JIAC.XID_ALERTA = CShrapEncryption.EncryptString(dr["ID_ALERTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_CALENDARIO_ALERTA_JIAC.DESC_ALERTA = dr["DESC_ALERTA"].ToString().Trim();
                        o_GEND_CALENDARIO_ALERTA_JIAC.NOMBRE_INFRACTOR = dr["NOMBRE_INFRACTOR"].ToString().Trim();
                        o_GEND_CALENDARIO_ALERTA_JIAC.FEC_DESDE = Convert.ToDateTime(dr["FEC_DESDE"]);
                        o_GEND_CALENDARIO_ALERTA_JIAC.FEC_HASTA = Convert.ToDateTime(dr["FEC_HASTA"]);
                        o_GEND_CALENDARIO_ALERTA_JIAC.FLG_ALERTA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ALERTA"].ToString()));
                        o_GEND_CALENDARIO_ALERTA_JIAC.id = o_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA;
                        o_GEND_CALENDARIO_ALERTA_JIAC.title = o_GEND_CALENDARIO_ALERTA_JIAC.NOMBRE_INFRACTOR;
                        o_GEND_CALENDARIO_ALERTA_JIAC.start = o_GEND_CALENDARIO_ALERTA_JIAC.FEC_DESDE.ToString("yyyy-MM-dd");
                        o_GEND_CALENDARIO_ALERTA_JIAC.end = o_GEND_CALENDARIO_ALERTA_JIAC.FEC_HASTA.ToString("yyyy-MM-dd");
                        o_GEND_CALENDARIO_ALERTA_JIAC.color = dr["COLOR"].ToString().Trim();
                        o_GEND_CALENDARIO_ALERTA_JIAC.data_toogle = "prueba";
                        L_GEND_CALENDARIO_ALERTA_JIAC.Add(o_GEND_CALENDARIO_ALERTA_JIAC);
                    }

                    cn.Close();
                    return L_GEND_CALENDARIO_ALERTA_JIAC;
                }
            }
        }

    }
}
