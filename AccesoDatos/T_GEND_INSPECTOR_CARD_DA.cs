using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_INSPECTOR_CARD_DA : BaseConexion
    {
        public List<T_GEND_INSPECTOR_CARD> prd_Search_Inspector_Card(T_GEND_INSPECTOR_CARD p_Gend_Inspector_Card, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_SEARCH_INSPECTOR_CARD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Inspector_Card.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Inspector_Card.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Inspector_Card.NUMERO_RESOLUCION;
                    cmd.Parameters.Add("In_Cod_Inspector_Card", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(p_Gend_Inspector_Card.COD_INSPECTOR_CARD);
                    cmd.Parameters.Add("In_Fecha_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Inspector_Card.XFECHA_DESDE;
                    cmd.Parameters.Add("In_Fecha_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Inspector_Card.XFECHA_HASTA;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Inspector_Card", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_INSPECTOR_CARD> l_Gend_Inspector_Card = new List<T_GEND_INSPECTOR_CARD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD();
                        o_Gend_Inspector_Card.XID_INSPECTOR_CARD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_CARD"]), VariablesWeb.AuthKey);
                        o_Gend_Inspector_Card.COD_INSPECTOR_CARD = DataUtil.ObjectToInt(dr["COD_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Gend_Inspector_Card.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Inspector_Card.DIRECCION_MTC = DataUtil.ObjectToString(dr["DIRECCION_MTC"]);
                        o_Gend_Inspector_Card.COORDINACION_TECNICA = DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]);
                        o_Gend_Inspector_Card.DESC_TRAMITE_INSPECTOR_CARD = DataUtil.ObjectToString(dr["DESC_TRAMITE_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.DESC_TIPO_FECHA = DataUtil.ObjectToString(dr["DESC_TIPO_FECHA"]);
                        o_Gend_Inspector_Card.XFECHA_VIGENCIA = DataUtil.ObjectToString(dr["FECHA_VIGENCIA"]);
                        o_Gend_Inspector_Card.XFECHA_EMISION = DataUtil.ObjectToString(dr["FECHA_EMISION"]);
                        o_Gend_Inspector_Card.ID_ESTADO_INSPECTOR_CARD = DataUtil.ObjectToInt(dr["ID_ESTADO_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.DESC_ESTADO_INSPECTOR_CARD = DataUtil.ObjectToString(dr["DESC_ESTADO_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.COMENTARIO = DataUtil.ObjectToString(dr["COMENTARIO"]);
                        o_Gend_Inspector_Card.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Inspector_Card.FLG_VENCIDO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_VENCIDO"]));
                        o_Gend_Inspector_Card.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[9].Value));
                        l_Gend_Inspector_Card.Add(o_Gend_Inspector_Card);
                    }

                    cn.Close();

                    return l_Gend_Inspector_Card;
                }
            }
        }

        public T_GEND_INSPECTOR_CARD prd_Get_Inspector_Card(string XID_INSPECTOR_CARD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_GET_INSPECTOR_CARD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector_Card", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_INSPECTOR_CARD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inspector_Card", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD();
                        o_Gend_Inspector_Card.XID_INSPECTOR_CARD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_CARD"]), VariablesWeb.AuthKey);
                        o_Gend_Inspector_Card.XID_INSPECTOR_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_DGAC"]), VariablesWeb.AuthKey);
                        o_Gend_Inspector_Card.COD_INSPECTOR_CARD = DataUtil.ObjectToInt(dr["COD_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Gend_Inspector_Card.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Inspector_Card.DIRECCION_MTC = DataUtil.ObjectToString(dr["DIRECCION_MTC"]);
                        o_Gend_Inspector_Card.COORDINACION_TECNICA = DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]);
                        o_Gend_Inspector_Card.DESC_TRAMITE_INSPECTOR_CARD = DataUtil.ObjectToString(dr["DESC_TRAMITE_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.DESC_TIPO_FECHA = DataUtil.ObjectToString(dr["DESC_TIPO_FECHA"]);
                        o_Gend_Inspector_Card.XFECHA_VIGENCIA = DataUtil.ObjectToString(dr["FECHA_VIGENCIA"]);
                        o_Gend_Inspector_Card.XFECHA_EMISION = DataUtil.ObjectToString(dr["FECHA_EMISION"]);
                        o_Gend_Inspector_Card.ID_ESTADO_INSPECTOR_CARD = DataUtil.ObjectToInt(dr["ID_ESTADO_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.DESC_ESTADO_INSPECTOR_CARD = DataUtil.ObjectToString(dr["DESC_ESTADO_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.COMENTARIO = DataUtil.ObjectToString(dr["COMENTARIO"]);
                        o_Gend_Inspector_Card.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Inspector_Card;
                }
            }
        }

        public Dictionary<string, object> prd_Cancel_Inspector_Card(T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_CANCEL_INSPECTOR_CARD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspector_Card", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Inspector_Card.XID_INSPECTOR_CARD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.COMENTARIO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Inspector_Card.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Inspector_Card.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Devolucion_Inspector_Card(T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_DEVOLUCION_INSPECTOR_CARD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspector_Card", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Inspector_Card.XID_INSPECTOR_CARD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Url_Firma_Devolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.URL_FIRMA_DEVOLUCION;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Inspector_Card.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Inspector_Card.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        public List<T_GEND_INSPECTOR_CARD> prd_Export_Inspector_Card(T_GEND_INSPECTOR_CARD p_Gend_Inspector_Card)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_EXPORT_INSPECTOR_CARD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Inspector_Card.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Inspector_Card.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Inspector_Card.NUMERO_RESOLUCION;
                    cmd.Parameters.Add("In_Cod_Inspector_Card", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(p_Gend_Inspector_Card.COD_INSPECTOR_CARD);
                    cmd.Parameters.Add("In_Fecha_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Inspector_Card.XFECHA_DESDE;
                    cmd.Parameters.Add("In_Fecha_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Inspector_Card.XFECHA_HASTA;
                    cmd.Parameters.Add("Out_Cur_Inspector_Card", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_INSPECTOR_CARD> l_Gend_Inspector_Card = new List<T_GEND_INSPECTOR_CARD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD();
                        o_Gend_Inspector_Card.XID_INSPECTOR_CARD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_CARD"]), VariablesWeb.AuthKey);
                        o_Gend_Inspector_Card.RNUM = DataUtil.ObjectToInt(dr["RNUM"]);
                        o_Gend_Inspector_Card.XCOD_INSPECTOR_CARD = DataUtil.ObjectToString(dr["COD_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Gend_Inspector_Card.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Inspector_Card.DIRECCION_MTC = DataUtil.ObjectToString(dr["DIRECCION_MTC"]);
                        o_Gend_Inspector_Card.COORDINACION_TECNICA = DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]);
                        o_Gend_Inspector_Card.DESC_TRAMITE_INSPECTOR_CARD = DataUtil.ObjectToString(dr["DESC_TRAMITE_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.DESC_TIPO_FECHA = DataUtil.ObjectToString(dr["DESC_TIPO_FECHA"]);
                        o_Gend_Inspector_Card.XFECHA_VIGENCIA = DataUtil.ObjectToString(dr["FECHA_VIGENCIA"]);
                        o_Gend_Inspector_Card.XFECHA_EMISION = DataUtil.ObjectToString(dr["FECHA_EMISION"]);
                        o_Gend_Inspector_Card.DESC_ESTADO_INSPECTOR_CARD = DataUtil.ObjectToString(dr["DESC_ESTADO_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.COMENTARIO = DataUtil.ObjectToString(dr["COMENTARIO"]);
                        o_Gend_Inspector_Card.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Inspector_Card.Add(o_Gend_Inspector_Card);
                    }

                    cn.Close();

                    return l_Gend_Inspector_Card;
                }
            }
        }

        public Dictionary<string, object> prd_Recover_Inspector_Card(T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_RECOVER_INSPECTOR_CARD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspector_Card", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Inspector_Card.XID_INSPECTOR_CARD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Inspector_Card.XID_INSPECTOR_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.COMENTARIO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Inspector_Card.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Inspector_Card.FEC_ACT;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }
    }
}
