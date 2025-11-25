using Entidades;
using Oracle.ManagedDataAccess.Client;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;
using System.Xml.Linq;

namespace AccesoDatos
{
    public class T_GENM_PV_PREVALIDAR_OPSPECS_DA : BaseConexion
    {
        public List<T_GENM_PV_PREVALIDAR_OPSPECS> Prd_Sel_Pag_Prevalidacion_Especificacion_Operacion_Pv(string descripcion, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_PAG_PREVALIDAR_OPSPECS_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xidPersonaJuridica.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xidUsuario.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Prevalidacion_Admin", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(flgPerfilPrevalidacionAdmin);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PV_PREVALIDAR_OPSPECS> l_GENM_PV_PREVALIDAR_OPSPECS = new List<T_GENM_PV_PREVALIDAR_OPSPECS>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_PREVALIDAR_OPSPECS o_GENM_PV_PREVALIDAR_OPSPECS = new T_GENM_PV_PREVALIDAR_OPSPECS();
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_PREVALIDAR_OPSPECS = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_OPSPECS"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_OPSPECS = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_OPSPECS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();                        
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_PREVALIDAR_TIT_HAB = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_TIT_HAB"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_TIT_HAB = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TIT_HAB"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PAIS_EMISION = DataUtil.ObjectToInt32(dr["ID_PAIS_EMISION"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.PAIS_EMISION = dr["PAIS_EMISION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_CAT_PREVALI_TIPO_ADJ = DataUtil.ObjectToInt32(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_OPERACION = dr["TIPO_OPERACION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_AERONAVE = dr["TIPO_AERONAVE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.AREA_OPERACION = dr["AREA_OPERACION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_EMISION = DataUtil.DateToStrDMY(dr["FECHA_EMISION"]).Equals(string.Empty) ? "SIN DATOS" : DataUtil.DateToStrDMY(dr["FECHA_EMISION"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]).Equals(string.Empty) ? "INDEFINIDO" : DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);    
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.OBSERVACIONES = dr["OBSERVACIONES"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_OPSPECS.FLG_REVISADO_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REVISADO_DGAC"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_OPSPECS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_OPSPECS.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_GENM_PV_PREVALIDAR_OPSPECS.Add(o_GENM_PV_PREVALIDAR_OPSPECS);
                    }

                    cn.Close();
                    return l_GENM_PV_PREVALIDAR_OPSPECS;
                }
            }
        }

        public T_GENM_PV_PREVALIDAR_OPSPECS Prd_Det_Prevalidacion_Especificacion_Operacion_Pv(T_GENM_PV_PREVALIDAR_OPSPECS o_GENM_PV_PREVALIDAR_OPSPECS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_DET_PREVALIDAR_OPSPECS_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_OpSpecs", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_OPSPECS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_PREVALIDAR_OPSPECS = 0;
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_OPSPECS = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_OPSPECS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_TIT_HAB = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TIT_HAB"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.PAIS_EMISION = dr["PAIS_EMISION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_OPERACION = dr["TIPO_OPERACION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_AERONAVE = dr["TIPO_AERONAVE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.AREA_OPERACION = dr["AREA_OPERACION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_EMISION = DataUtil.DateToStrDMY(dr["FECHA_EMISION"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);                   
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));       
                    }

                    cn.Close();
                    return o_GENM_PV_PREVALIDAR_OPSPECS;
                }
            }
        }

        public Dictionary<string, object> Prd_Insert_Prevalidacion_Especificacion_Operacion_Pv(T_GENM_PV_PREVALIDAR_OPSPECS o_GENM_PV_PREVALIDAR_OPSPECS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_INSERT_PREVALID_OPSPECS_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correos_Administradores", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Usuario_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.ID_USUARIO_SOLICITANTE;
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Tit_Hab", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_TIT_HAB, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_OPSPECS.XID_PAIS_EMISION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Cat_Prevali_Tipo_Adj", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_CAT_PREVALI_TIPO_ADJ, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_OPERACION.ToUpper();
                    cmd.Parameters.Add("In_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_AERONAVE.ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Area_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.AREA_OPERACION.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Emision", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_VENCIMIENTO).Date : (DateTime?)null;       
                    cmd.Parameters.Add("In_Nombre_Referencial", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();
                    
                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Correo_Administradores", cmd.Parameters[2].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public Dictionary<string, object> Prd_Update_Prevalidacion_Especificacion_Operacion_Pv(T_GENM_PV_PREVALIDAR_OPSPECS o_GENM_PV_PREVALIDAR_OPSPECS) 
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_UPDATE_PREVALID_OPSPECS_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correos_Administradores", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_OpSpecs", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_OPSPECS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.ID_USUARIO_SOLICITANTE;
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Tit_Hab", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_TIT_HAB, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_OPSPECS.XID_PAIS_EMISION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Cat_Prevali_Tipo_Adj", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_CAT_PREVALI_TIPO_ADJ, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Tipo_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_OPERACION.ToUpper();
                    cmd.Parameters.Add("In_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_AERONAVE.ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Area_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.AREA_OPERACION.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Emision", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_VENCIMIENTO).Date : (DateTime?)null;               
                    cmd.Parameters.Add("In_Nombre_Referencial", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_OPSPECS.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();
                    
                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Correo_Administradores", cmd.Parameters[2].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public List<T_GENM_PV_PREVALIDAR_OPSPECS> Prd_Trazabilidad_Especificacion_Operacion_Pv(BEPrevalidacionPV o_BEPrevalidacionPV, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_TRAZA_PREVALID_OPSPECS_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_OpsPecs", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_OPSPECS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Historico", OracleDbType.Char, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.FLG_HISTORICO) ? "1" : "0";
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PV_PREVALIDAR_OPSPECS> l_GENM_PV_PREVALIDAR_OPSPECS = new List<T_GENM_PV_PREVALIDAR_OPSPECS>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_PREVALIDAR_OPSPECS o_GENM_PV_PREVALIDAR_OPSPECS = new T_GENM_PV_PREVALIDAR_OPSPECS();
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_HPREVALIDAR_OPSPECS = CShrapEncryption.EncryptString(dr["ID_PV_HPREVALIDAR_OPSPECS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_PREVALIDAR_OPSPECS = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_OPSPECS"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_OPSPECS = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_OPSPECS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_PREVALIDAR_TIT_HAB = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_TIT_HAB"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_TIT_HAB = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TIT_HAB"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PAIS_EMISION = DataUtil.ObjectToInt32(dr["ID_PAIS_EMISION"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.PAIS_EMISION = dr["PAIS_EMISION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_CAT_PREVALI_TIPO_ADJ = DataUtil.ObjectToInt32(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_OPERACION = dr["TIPO_OPERACION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.TIPO_AERONAVE = dr["TIPO_AERONAVE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.AREA_OPERACION = dr["AREA_OPERACION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_EMISION = DataUtil.DateToStrDMY(dr["FECHA_EMISION"]).Equals(string.Empty) ? "SIN DATOS" : DataUtil.DateToStrDMY(dr["FECHA_EMISION"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]).Equals(string.Empty) ? "INDEFINIDO" : DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE"]); //CAMBIAR NOMBRE DE VARIABLE EN OBJETO
                        o_GENM_PV_PREVALIDAR_OPSPECS.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GENM_PV_PREVALIDAR_OPSPECS.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.OBSERVACIONES = dr["OBSERVACIONES"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.USUARIO_REG = dr["USUARIO_REG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.STR_FEC_REG = dr["FEC_REG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.FLG_FINALIZADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FINALIZADO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.FLG_APROBADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APROBADO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_OPSPECS.o_GEND_PV_PREVALIDAR_FILE.FLG_VENCIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VENCIDO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_OPSPECS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_OPSPECS.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim()); ;
                        l_GENM_PV_PREVALIDAR_OPSPECS.Add(o_GENM_PV_PREVALIDAR_OPSPECS);
                    }

                    cn.Close();
                    return l_GENM_PV_PREVALIDAR_OPSPECS;
                }
            }
        }
    }
}