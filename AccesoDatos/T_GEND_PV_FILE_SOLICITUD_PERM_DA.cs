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
    public class T_GEND_PV_FILE_SOLICITUD_PERM_DA : BaseConexion
    {
        public T_GEND_PV_FILE_SOLICITUD_PERM Prd_Obtener_File_Solicitud_Permiso(T_GEND_PV_FILE_SOLICITUD_PERM o_GEND_PV_FILE_SOLICITUD_PERM)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_GET_FILE_SOLICITUD_PERM", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_PV_FILE_SOLICITUD_PERM.XID_PV_FILE_SOLICITUD_PERM, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GEND_PV_FILE_SOLICITUD_PERM obj_GEND_PV_FILE_SOLICITUD_PERM = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GEND_PV_FILE_SOLICITUD_PERM = new T_GEND_PV_FILE_SOLICITUD_PERM();
                        obj_GEND_PV_FILE_SOLICITUD_PERM.XID_PV_FILE_SOLICITUD_PERM = CShrapEncryption.EncryptString(dr["ID_PV_FILE_SOLICITUD_PERM"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString().Trim();
                        obj_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        obj_GEND_PV_FILE_SOLICITUD_PERM.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        obj_GEND_PV_FILE_SOLICITUD_PERM.PDF_CONTINGENCIA = (dr["PDF_CONTINGENCIA"] == DBNull.Value) ? null : (byte[])dr["PDF_CONTINGENCIA"];
                        obj_GEND_PV_FILE_SOLICITUD_PERM.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                    }
                    cn.Close();
                    return obj_GEND_PV_FILE_SOLICITUD_PERM;
                }
            }
        }

        public Dictionary<string, object> Prd_Actualizar_File_Solicitud_Permiso(T_GEND_PV_FILE_SOLICITUD_PERM o_GEND_PV_FILE_SOLICITUD_PERM)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_UPDATE_FILE_SOLICITUD_PERM", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Id_Pv_File_Solicitud_Perm", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_PV_FILE_SOLICITUD_PERM.XID_PV_FILE_SOLICITUD_PERM, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GEND_PV_FILE_SOLICITUD_PERM.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Ruta_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GEND_PV_FILE_SOLICITUD_PERM.RUTA_FILE);
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GEND_PV_FILE_SOLICITUD_PERM.FEC_ACT);
                    cmd.Parameters.Add("Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_GEND_PV_FILE_SOLICITUD_PERM.ID_USUARIO_ACT);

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
