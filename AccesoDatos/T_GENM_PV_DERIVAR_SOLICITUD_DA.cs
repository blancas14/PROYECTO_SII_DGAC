using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PV_DERIVAR_SOLICITUD_DA : BaseConexion
    {
        public Dictionary<string, object> Prd_Recepcionar_Derivacion(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_RECEPCIONAR_DERIVACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Derivar_Solicitud", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_DERIVAR_SOLICITUD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_DERIVAR_SOLICITUD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Recepcion", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_DERIVAR_SOLICITUD.FEC_RECEPCION;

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

        public Dictionary<string, object> Prd_Inserta_Derivacion_Origen(T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_INSERT_DERIVAR_SOLICITUD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correos_Administradores", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Nombre_Insp", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo_Insp", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Item_Evaluacion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO == null || DataUtil.NullString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_GENM_PV_SOLICITUD_PERMISO.XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_SOLICITUD_PERMISO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Xml_Derivacion", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_GENM_PV_SOLICITUD_PERMISO.L_GENM_PV_DERIVAR_SOLICITUD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_SOLICITUD_PERMISO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_SOLICITUD_PERMISO.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Usuario_Correo_Admin", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Nombre_Insp", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Nombre_Correo", cmd.Parameters[4].Value.ToString().Trim());
                    result.Add("Item_Evaluacion", cmd.Parameters[5].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public List<T_GENM_PV_DERIVAR_SOLICITUD> Prd_Sel_Pag_Derivar_Solicitud(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_PAG_DERIVAR_SOLICITUD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_DERIVAR_SOLICITUD.XID_USUARIO_DESTINO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_visto", OracleDbType.Char, ParameterDirection.Input).Value = o_GENM_PV_DERIVAR_SOLICITUD.ID_SITUACION.ToString().Trim();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PV_DERIVAR_SOLICITUD> l_GENM_PV_DERIVAR_SOLICITUD = new List<T_GENM_PV_DERIVAR_SOLICITUD>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_DERIVAR_SOLICITUD obj_GENM_PV_DERIVAR_SOLICITUD = new T_GENM_PV_DERIVAR_SOLICITUD();
                        obj_GENM_PV_DERIVAR_SOLICITUD.ID_PV_DERIVAR_SOLICITUD = DataUtil.ObjectToInt32(dr["ID_PV_DERIVAR_SOLICITUD"]);
                        obj_GENM_PV_DERIVAR_SOLICITUD.XID_PV_DERIVAR_SOLICITUD = CShrapEncryption.EncryptString(dr["ID_PV_DERIVAR_SOLICITUD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVAR_SOLICITUD.ID_PV_SOLICITUD_PERMISO = DataUtil.ObjectToInt32(dr["ID_PV_SOLICITUD_PERMISO"]);
                        obj_GENM_PV_DERIVAR_SOLICITUD.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SOLICITUD_PERMISO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVAR_SOLICITUD.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_GENM_PV_DERIVAR_SOLICITUD.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        obj_GENM_PV_DERIVAR_SOLICITUD.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVAR_SOLICITUD.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.ID_USUARIO_ORIGEN = DataUtil.ObjectToInt32(dr["ID_USUARIO_ORIGEN"]);
                        obj_GENM_PV_DERIVAR_SOLICITUD.XID_USUARIO_ORIGEN = CShrapEncryption.EncryptString(dr["ID_USUARIO_ORIGEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVAR_SOLICITUD.USUARIO_ORIGEN = dr["USUARIO_ORIGEN"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.ID_PV_AREA_EVALUACION = DataUtil.ObjectToInt32(dr["ID_PV_AREA_EVALUACION"]);
                        obj_GENM_PV_DERIVAR_SOLICITUD.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVAR_SOLICITUD.AREA_EVALUACION = dr["AREA_EVALUACION"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.ID_PV_ITEM_EVALUACION = DataUtil.ObjectToInt32(dr["ID_PV_ITEM_EVALUACION"]);
                        obj_GENM_PV_DERIVAR_SOLICITUD.XID_PV_ITEM_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_ITEM_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVAR_SOLICITUD.ITEM_EVALUACION = dr["ITEM_EVALUACION"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.ID_USUARIO_DESTINO = DataUtil.ObjectToInt32(dr["ID_USUARIO_DESTINO"]);
                        obj_GENM_PV_DERIVAR_SOLICITUD.XID_USUARIO_DESTINO = CShrapEncryption.EncryptString(dr["ID_USUARIO_DESTINO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVAR_SOLICITUD.USUARIO_DESTINO = dr["USUARIO_DESTINO"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.ID_PV_FILE_RPTA_DERIVACION = DataUtil.ObjectToInt32(dr["ID_PV_FILE_RPTA_DERIVACION"]);
                        obj_GENM_PV_DERIVAR_SOLICITUD.XID_PV_FILE_RPTA_DERIVACION = CShrapEncryption.EncryptString(dr["ID_PV_FILE_RPTA_DERIVACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.OBSERVACION_DERIVACION = dr["OBSERVACION_DERIVACION"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.ID_PV_ESTADO_DERIVACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_DERIVACION"]);
                        obj_GENM_PV_DERIVAR_SOLICITUD.XID_PV_ESTADO_DERIVACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_DERIVACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_PV_DERIVAR_SOLICITUD.ESTADO_DERIVACION = dr["ESTADO_DERIVACION"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.STR_FEC_DERIVACION = dr["FEC_DERIVACION"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.FLG_VISTO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VISTO"].ToString().Trim()));
                        obj_GENM_PV_DERIVAR_SOLICITUD.STR_FEC_RECEPCION = dr["FEC_RECEPCION"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.FLG_ATENDIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ATENDIDO"].ToString().Trim()));
                        obj_GENM_PV_DERIVAR_SOLICITUD.OBSERVACION_RESPUESTA = dr["OBSERVACION_RESPUESTA"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.STR_FEC_RESPUESTA = dr["FEC_RESPUESTA"].ToString().Trim();
                        obj_GENM_PV_DERIVAR_SOLICITUD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_GENM_PV_DERIVAR_SOLICITUD.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_GENM_PV_DERIVAR_SOLICITUD.Add(obj_GENM_PV_DERIVAR_SOLICITUD);
                    }

                    cn.Close();
                    return l_GENM_PV_DERIVAR_SOLICITUD;
                }
            }
        }

        /// <summary>
        /// OBTIENE EL DETALLE DE LA DOCUMENTACION DERIVADA
        /// </summary>
        /// <param name="o_GENM_PV_DERIVAR_SOLICITUD"></param>
        /// <returns></returns>
        public T_GENM_PV_DERIVAR_SOLICITUD Prd_Obtener_Detalle_Solicitd_Derivada(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_DET_SOLICITUD_DERIVADA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Derivar_Solicitud", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_DERIVAR_SOLICITUD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_DERIVAR_SOLICITUD.ID_PV_DERIVAR_SOLICITUD = DataUtil.ObjectToInt32(dr["ID_PV_DERIVAR_SOLICITUD"]);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_DERIVAR_SOLICITUD = CShrapEncryption.EncryptString(dr["ID_PV_DERIVAR_SOLICITUD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.ID_PV_SOLICITUD_PERMISO = DataUtil.ObjectToInt32(dr["ID_PV_SOLICITUD_PERMISO"]);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SOLICITUD_PERMISO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.ID_USUARIO_ORIGEN = DataUtil.ObjectToInt32(dr["ID_USUARIO_ORIGEN"]);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_USUARIO_ORIGEN = CShrapEncryption.EncryptString(dr["ID_USUARIO_ORIGEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.USUARIO_ORIGEN = dr["USUARIO_ORIGEN"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.ID_PV_AREA_EVALUACION = DataUtil.ObjectToInt32(dr["ID_PV_AREA_EVALUACION"]);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.AREA_EVALUACION = dr["AREA_EVALUACION"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.ID_PV_ITEM_EVALUACION = DataUtil.ObjectToInt32(dr["ID_PV_ITEM_EVALUACION"]);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_ITEM_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_ITEM_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.ITEM_EVALUACION = dr["ITEM_EVALUACION"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.ID_USUARIO_DESTINO = DataUtil.ObjectToInt32(dr["ID_USUARIO_DESTINO"]);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_USUARIO_DESTINO = CShrapEncryption.EncryptString(dr["ID_USUARIO_DESTINO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.USUARIO_DESTINO = dr["USUARIO_DESTINO"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.ID_PV_FILE_RPTA_DERIVACION = DataUtil.ObjectToInt32(dr["ID_PV_FILE_RPTA_DERIVACION"]);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_FILE_RPTA_DERIVACION = CShrapEncryption.EncryptString(dr["ID_PV_FILE_RPTA_DERIVACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.OBSERVACION_DERIVACION = dr["OBSERVACION_DERIVACION"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.ID_PV_ESTADO_DERIVACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_DERIVACION"]);
                        o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_ESTADO_DERIVACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_DERIVACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_DERIVAR_SOLICITUD.ESTADO_DERIVACION = dr["ESTADO_DERIVACION"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.STR_FEC_DERIVACION = dr["FEC_DERIVACION"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.FLG_VISTO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VISTO"].ToString().Trim()));
                        o_GENM_PV_DERIVAR_SOLICITUD.STR_FEC_RECEPCION = dr["FEC_RECEPCION"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.FLG_ATENDIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ATENDIDO"].ToString().Trim()));
                        o_GENM_PV_DERIVAR_SOLICITUD.OBSERVACION_RESPUESTA = dr["OBSERVACION_RESPUESTA"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.STR_FEC_RESPUESTA = dr["FEC_RESPUESTA"].ToString().Trim();
                        o_GENM_PV_DERIVAR_SOLICITUD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PV_DERIVAR_SOLICITUD.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                    }

                    cn.Close();
                    return o_GENM_PV_DERIVAR_SOLICITUD;
                }
            }
        }

        public Dictionary<string, object> Prd_Inserta_Derivacion_Respuesta(T_GENM_PV_DERIVAR_SOLICITUD o_GENM_PV_DERIVAR_SOLICITUD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_INSERT_DERIVA_RESPUESTA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correos_Admin_E_Insp", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Nombre_Inspector", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo_Operador", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Notificar_Por_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Derivar_Solicitud", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_DERIVAR_SOLICITUD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Estado_Derivacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_DERIVAR_SOLICITUD.XID_PV_ESTADO_DERIVACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fec_Respuesta", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_DERIVAR_SOLICITUD.FEC_RESPUESTA;
                    cmd.Parameters.Add("In_Observacion_Respuesta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVAR_SOLICITUD.OBSERVACION_RESPUESTA.ToUpper();
                    cmd.Parameters.Add("In_Nombre_Referencial", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVAR_SOLICITUD.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_DERIVAR_SOLICITUD.RUTA_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_DERIVAR_SOLICITUD.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_DERIVAR_SOLICITUD.FEC_RESPUESTA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Usuario_Correo_Admin_E_Insp", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Nombre_Inspector", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Correo_Operador", cmd.Parameters[4].Value.ToString().Trim());
                    result.Add("Notificar_Por_Correo", cmd.Parameters[5].Value.ToString().Trim());
                    return result;
                }
            }
        }
    }
}
