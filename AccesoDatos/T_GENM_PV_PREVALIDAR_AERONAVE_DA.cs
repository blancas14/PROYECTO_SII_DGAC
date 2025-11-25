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
    public class T_GENM_PV_PREVALIDAR_AERONAVE_DA : BaseConexion
    {
       public List<T_GENM_PV_PREVALIDAR_AERONAVE> Prd_Sel_Pag_Prevalidacion_Aeronave_Pv(string descripcion, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_PAG_PREVALIDAR_AERONAVE_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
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

                    List<T_GENM_PV_PREVALIDAR_AERONAVE> l_GENM_PV_PREVALIDAR_AERONAVE = new List<T_GENM_PV_PREVALIDAR_AERONAVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {                    
                        T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA = new T_GEND_PV_PREVALIDAR_FILE();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD = new T_GEND_PV_PREVALIDAR_FILE();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE = new T_GEND_PV_PREVALIDAR_FILE();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_PV_PREVALIDAR_AERONAVE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_AERONAVE"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();   
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_PV_PREVALIDAR_OPSPECS = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_OPSPECS"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_OPSPECS = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_OPSPECS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_FABRICANTE_PA = DataUtil.ObjectToInt32(dr["ID_FABRICANTE_PA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.FABRICANTE_PA = dr["FABRICANTE_PA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_MODELO_TIPO_AERONAVE_PA = DataUtil.ObjectToInt32(dr["ID_MODELO_TIPO_AERONAVE_PA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.MODELO_TIPO_AERONAVE_PA = dr["MODELO_TIPO_AERONAVE_PA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.PESO_BASICO_VACIO = dr["PESO_BASICO_VACIO"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_GENERAL= DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_SEGURO = DataUtil.DateToStrDMY(dr["VENCIMIENTO_SEGURO"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_CERTI_MATRICULA = DataUtil.DateToStrDMY(dr["VENCIMIENTO_CERTI_MATRICULA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_CERTI_AERONAV = DataUtil.DateToStrDMY(dr["VENCIMIENTO_CERTI_AERONAV"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_SITUACION_AERONAVE = DataUtil.ObjectToInt32(dr["ID_SITUACION_AERONAVE"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_SITUACION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_SITUACION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.SITUACION_AERONAVE = dr["SITUACION_AERONAVE"].ToString().Trim();                        
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.OBSERVACIONES = dr["OBSERVACIONES"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_AERONAVE.FLG_REVISADO_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REVISADO_DGAC"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_AERONAVE.FLG_VINCULADO_A_OPSPECS = o_GENM_PV_PREVALIDAR_AERONAVE.ID_PV_PREVALIDAR_OPSPECS != 0 ?  true : false;
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_CM"]);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_CA"]);
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_SA"]);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_CM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_CA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_SA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.ID_PV_CAT_PREVALI_TIPO_ADJ = DataUtil.ObjectToInt32(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_CM"].ToString().Trim());
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.ID_PV_CAT_PREVALI_TIPO_ADJ =DataUtil.ObjectToInt32(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_CA"].ToString().Trim());
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.ID_PV_CAT_PREVALI_TIPO_ADJ = DataUtil.ObjectToInt32(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_SA"].ToString().Trim());
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_CM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_CA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_SA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_CM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_CA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_SA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_CM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_CA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_SA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_FILE = dr["NOMBRE_FILE_CM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_FILE = dr["NOMBRE_FILE_CA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_FILE = dr["NOMBRE_FILE_SA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.RUTA_FILE = dr["RUTA_FILE_CM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.RUTA_FILE = dr["RUTA_FILE_CA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.RUTA_FILE = dr["RUTA_FILE_SA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA = o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA;
                        o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD = o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD;
                        o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE = o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE;
                        o_GENM_PV_PREVALIDAR_AERONAVE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_AERONAVE.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());                       
                        l_GENM_PV_PREVALIDAR_AERONAVE.Add(o_GENM_PV_PREVALIDAR_AERONAVE);
                    }

                    cn.Close();
                    return l_GENM_PV_PREVALIDAR_AERONAVE;
                }
            }
        }

        public T_GENM_PV_PREVALIDAR_AERONAVE Prd_Det_Prevalidacion_Aeronave_Pv(T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_DET_PREVALIDAR_AERONAVE_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_PV_PREVALIDAR_AERONAVE = 0;
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_FABRICANTE_PA = DataUtil.ObjectToInt32(dr["ID_FABRICANTE_PA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.FABRICANTE_PA = dr["FABRICANTE_PA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_MODELO_TIPO_AERONAVE_PA = DataUtil.ObjectToInt32(dr["ID_MODELO_TIPO_AERONAVE_PA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.MODELO_TIPO_AERONAVE_PA = dr["MODELO_TIPO_AERONAVE_PA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.PESO_BASICO_VACIO = dr["PESO_BASICO_VACIO"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_SEGURO = dr["VENCIMIENTO_SEGURO"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_CERTI_MATRICULA = dr["VENCIMIENTO_CERTI_MATRICULA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_CERTI_AERONAV = dr["VENCIMIENTO_CERTI_AERONAV"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_SITUACION_AERONAVE  = DataUtil.ObjectToInt32(dr["ID_SITUACION_AERONAVE"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_SITUACION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_SITUACION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.SITUACION_AERONAVE = dr["SITUACION_AERONAVE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.CANTIDAD_ADJUNTOS = DataUtil.ObjectToInt32(dr["CANTIDAD_ADJUNTOS"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE = new T_GEND_PV_PREVALIDAR_FILE();
                        o_GEND_PV_PREVALIDAR_FILE.ID_PV_CAT_PREVALI_TIPO_ADJ = DataUtil.ObjectToInt32(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"]);
                        o_GEND_PV_PREVALIDAR_FILE.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.TXT_TIPO_ADJUNTO_ESP = DataUtil.ToCustomTitleCase(dr["TIPO_ADJUNTO_ESP"].ToString());
                        o_GEND_PV_PREVALIDAR_FILE.TXT_TIPO_ADJUNTO_ENG = DataUtil.ToCustomTitleCase(dr["TIPO_ADJUNTO_ENG"].ToString());
                        o_GEND_PV_PREVALIDAR_FILE.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE"]);
                        o_GEND_PV_PREVALIDAR_FILE.XID_PV_PREVALIDAR_FILE = (DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE"]) == 0 ) ? "" : CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE.FECHA_EMISION = DataUtil.DateToStrDMY(dr["FECHA_EMISION"]);
                        o_GEND_PV_PREVALIDAR_FILE.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);  //DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]).Equals(string.Empty) ? "INDEFINIDO" : DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);
                        o_GEND_PV_PREVALIDAR_FILE.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GEND_PV_PREVALIDAR_FILE.XID_PV_ESTADO_PREVALIDACION = (DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]) == 0) ? "" : CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim(); 
                        o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();      
                        o_GEND_PV_PREVALIDAR_FILE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));

                        if (o_GEND_PV_PREVALIDAR_FILE.ID_PV_CAT_PREVALI_TIPO_ADJ == 5)
                            o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA = o_GEND_PV_PREVALIDAR_FILE;
                        if (o_GEND_PV_PREVALIDAR_FILE.ID_PV_CAT_PREVALI_TIPO_ADJ == 6)
                            o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD = o_GEND_PV_PREVALIDAR_FILE;
                        if (o_GEND_PV_PREVALIDAR_FILE.ID_PV_CAT_PREVALI_TIPO_ADJ == 7)
                            o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE = o_GEND_PV_PREVALIDAR_FILE;

                        o_GENM_PV_PREVALIDAR_AERONAVE.L_GEND_PV_PREVALIDAR_FILE.Add(o_GEND_PV_PREVALIDAR_FILE);
                    }

                    cn.Close();
                    return o_GENM_PV_PREVALIDAR_AERONAVE;
                }
            }
        }

        public Dictionary<string, object> Prd_Inserta_Prevalidacion_Aeronave_Pv(T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_INSERT_PREVALID_AERONAV_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correos_Administradores", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.ID_USUARIO_SOLICITANTE;
                    cmd.Parameters.Add("In_Id_Fabricante_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_AERONAVE.XID_FABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Modelo_Tipo_Aeronave_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Peso_Basico_Vacio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.PESO_BASICO_VACIO;
                    cmd.Parameters.Add("In_Id_Situaion_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.XID_SITUACION_AERONAVE != null) ? CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_AERONAVE.XID_SITUACION_AERONAVE, VariablesWeb.AuthKey) : null;
                    cmd.Parameters.Add("In_Fecha_Emision_CM", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Emision_CA", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Emision_SA", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_CM", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_CA", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_SA", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Nombre_Referencial_CM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_Referencial_CA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_Referencial_SA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_File_CM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Nombre_File_CA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Nombre_File_SA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File_CM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.RUTA_FILE;
                    cmd.Parameters.Add("In_Ruta_File_CA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.RUTA_FILE;
                    cmd.Parameters.Add("In_Ruta_File_SA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.RUTA_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.FEC_REG;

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

        public Dictionary<string, object> Prd_Update_Prevalidacion_Aeronave_Pv(T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_UPDATE_PREVALID_AERONAV_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correos_Administradores", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.ID_USUARIO_SOLICITANTE;
                    cmd.Parameters.Add("In_Id_Fabricante_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_AERONAVE.XID_FABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Modelo_Tipo_Aeronave_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Peso_Basico_Vacio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.PESO_BASICO_VACIO;
                    cmd.Parameters.Add("In_Id_Situaion_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.XID_SITUACION_AERONAVE != null)? CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_AERONAVE.XID_SITUACION_AERONAVE, VariablesWeb.AuthKey) : null;
                    cmd.Parameters.Add("In_Fecha_Emision_CM", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Emision_CA", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Emision_SA", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_CM", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_CA", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_SA", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Nombre_Referencial_CM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_Referencial_CA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_Referencial_SA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_File_CM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Nombre_File_CA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Nombre_File_SA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File_CM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.RUTA_FILE;
                    cmd.Parameters.Add("In_Ruta_File_CA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.RUTA_FILE;
                    cmd.Parameters.Add("In_Ruta_File_SA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.RUTA_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_AERONAVE.FEC_ACT;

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

        public T_GENM_PV_PREVALIDAR_AERONAVE Prd_Obtener_Info_Aeronave(string Matricula, string Usuario_SIIDGAC, string Fecha_Permiso_Inicio, string Fecha_Permiso_Fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_GET_INFO_AERONAVE_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = Matricula.Trim().ToUpper();
                    cmd.Parameters.Add("In_Usuario_Siidgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = Usuario_SIIDGAC.Trim().ToUpper();
                    cmd.Parameters.Add("In_Fecha_Permiso_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Inicio != null) ? Convert.ToDateTime(Fecha_Permiso_Inicio).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Permiso_Fin", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Fin != null) ? Convert.ToDateTime(Fecha_Permiso_Fin).Date : (DateTime?)null;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);            
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE();
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_AERONAVE"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.FABRICANTE_PA = dr["FABRICANTE_PA"].ToString();
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.MODELO_TIPO_AERONAVE_PA = dr["MODELO_TIPO_AERONAVE_PA"].ToString();
                        o_GENM_PV_PREVALIDAR_AERONAVE.MATRICULA = DataUtil.NullString(dr["MATRICULA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.PESO_BASICO_VACIO = DataUtil.NullString(dr["PESO_BASICO_VACIO"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_GENERAL = DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"].ToString());
                    }

                    cn.Close();
                    o_GENM_PV_PREVALIDAR_AERONAVE.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
                    o_GENM_PV_PREVALIDAR_AERONAVE.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();
                    return o_GENM_PV_PREVALIDAR_AERONAVE;
                }
            }
        }

        public List<T_GENM_PV_PREVALIDAR_AERONAVE> Prd_Obtener_Info_Lista_Aeronave(string idModeloTipoAeronavePa, string Usuario_SIIDGAC, string Fecha_Permiso_Inicio, string Fecha_Permiso_Fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_GET_INFO_LISTA_AERONAVE_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Modelo_Tipo_Aeronave_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(idModeloTipoAeronavePa.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Usuario_Siidgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = Usuario_SIIDGAC.Trim().ToUpper();
                    cmd.Parameters.Add("In_Fecha_Permiso_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Inicio != null) ? Convert.ToDateTime(Fecha_Permiso_Inicio).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Permiso_Fin", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Fin != null) ? Convert.ToDateTime(Fecha_Permiso_Fin).Date : (DateTime?)null;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_PV_PREVALIDAR_AERONAVE> l_GENM_PV_PREVALIDAR_AERONAVE = new List<T_GENM_PV_PREVALIDAR_AERONAVE>();                

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE();
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_AERONAVE"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.FABRICANTE_PA = dr["FABRICANTE_PA"].ToString();
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.MODELO_TIPO_AERONAVE_PA = dr["MODELO_TIPO_AERONAVE_PA"].ToString();
                        o_GENM_PV_PREVALIDAR_AERONAVE.MATRICULA = DataUtil.NullString(dr["MATRICULA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.PESO_BASICO_VACIO = DataUtil.NullString(dr["PESO_BASICO_VACIO"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_GENERAL = DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"].ToString());
                        o_GENM_PV_PREVALIDAR_AERONAVE.OUT_FLG_RESULT = "1";
                        o_GENM_PV_PREVALIDAR_AERONAVE.OUT_MESSAGE = "Aeronave Operativa.";
                        l_GENM_PV_PREVALIDAR_AERONAVE.Add(o_GENM_PV_PREVALIDAR_AERONAVE);
                    }
                    
                    if(l_GENM_PV_PREVALIDAR_AERONAVE.Count == 0)
                    {
                        T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE();
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE = "";
                        o_GENM_PV_PREVALIDAR_AERONAVE.FABRICANTE_PA = "";
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA = "";
                        o_GENM_PV_PREVALIDAR_AERONAVE.MODELO_TIPO_AERONAVE_PA = "";
                        o_GENM_PV_PREVALIDAR_AERONAVE.MATRICULA = "";
                        o_GENM_PV_PREVALIDAR_AERONAVE.PESO_BASICO_VACIO = "";
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_GENERAL = "";
                        o_GENM_PV_PREVALIDAR_AERONAVE.OUT_FLG_RESULT = "0";
                        o_GENM_PV_PREVALIDAR_AERONAVE.OUT_MESSAGE = "Ninguna aeronave cuenta con documentación vigente teniendo en cuenta las fechas seleccionadas.";
                        l_GENM_PV_PREVALIDAR_AERONAVE.Add(o_GENM_PV_PREVALIDAR_AERONAVE);
                    }

                    cn.Close();
                    return l_GENM_PV_PREVALIDAR_AERONAVE;
                }
            }
        }

        public List<T_GENM_PV_PREVALIDAR_AERONAVE> Prd_Trazabilidad_Aeronave_Pv(BEPrevalidacionPV o_BEPrevalidacionPV, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_TRAZA_PREVALI_AERONAVE_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Historico", OracleDbType.Char, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.FLG_HISTORICO) ? "1" : "0";
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PV_PREVALIDAR_AERONAVE> l_GENM_PV_PREVALIDAR_AERONAVE = new List<T_GENM_PV_PREVALIDAR_AERONAVE>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PV_PREVALIDAR_AERONAVE = new T_GENM_PV_PREVALIDAR_AERONAVE();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA = new T_GEND_PV_PREVALIDAR_FILE();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD = new T_GEND_PV_PREVALIDAR_FILE();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE = new T_GEND_PV_PREVALIDAR_FILE();
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_HPREVALIDAR_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PV_HPREVALIDAR_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_PV_PREVALIDAR_AERONAVE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_AERONAVE"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_PV_PREVALIDAR_OPSPECS = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_OPSPECS"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_OPSPECS = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_OPSPECS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_FABRICANTE_PA = DataUtil.ObjectToInt32(dr["ID_FABRICANTE_PA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.FABRICANTE_PA = dr["FABRICANTE_PA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_MODELO_TIPO_AERONAVE_PA = DataUtil.ObjectToInt32(dr["ID_MODELO_TIPO_AERONAVE_PA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.MODELO_TIPO_AERONAVE_PA = dr["MODELO_TIPO_AERONAVE_PA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.PESO_BASICO_VACIO = dr["PESO_BASICO_VACIO"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_GENERAL = DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_SEGURO = DataUtil.DateToStrDMY(dr["VENCIMIENTO_SEGURO"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_CERTI_MATRICULA = DataUtil.DateToStrDMY(dr["VENCIMIENTO_CERTI_MATRICULA"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.VENCIMIENTO_CERTI_AERONAV = DataUtil.DateToStrDMY(dr["VENCIMIENTO_CERTI_AERONAV"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_SITUACION_AERONAVE = DataUtil.ObjectToInt32(dr["ID_SITUACION_AERONAVE"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_SITUACION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_SITUACION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.SITUACION_AERONAVE = dr["SITUACION_AERONAVE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_AERONAVE.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.OBSERVACIONES = dr["OBSERVACIONES"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.FLG_VINCULADO_A_OPSPECS = o_GENM_PV_PREVALIDAR_AERONAVE.ID_PV_PREVALIDAR_OPSPECS != 0 ? true : false;
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_CM"]);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_CA"]);
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_SA"]);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_CM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_CA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_SA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_CM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_CA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_SA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_CM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_CA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_SA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG_CM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG_CA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG_SA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_CM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_CA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_SA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.NOMBRE_FILE = dr["NOMBRE_FILE_CM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.NOMBRE_FILE = dr["NOMBRE_FILE_CA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.NOMBRE_FILE = dr["NOMBRE_FILE_SA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.RUTA_FILE = dr["RUTA_FILE_CM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.RUTA_FILE = dr["RUTA_FILE_CA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.RUTA_FILE = dr["RUTA_FILE_SA"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FLG_FINALIZADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FINALIZADO_CM"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FLG_FINALIZADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FINALIZADO_CA"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FLG_FINALIZADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FINALIZADO_SA"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FLG_APROBADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APROBADO_CM"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FLG_APROBADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APROBADO_CA"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FLG_APROBADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APROBADO_SA"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.FLG_VENCIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VENCIDO_CM"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.FLG_VENCIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VENCIDO_CA"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.FLG_VENCIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VENCIDO_SA"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA = o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA;
                        o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD = o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD;
                        o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE = o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE;
                        o_GENM_PV_PREVALIDAR_AERONAVE.USUARIO_REG = dr["USUARIO_REG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.STR_FEC_REG = dr["FEC_REG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_AERONAVE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_AERONAVE.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim()); ;
                        l_GENM_PV_PREVALIDAR_AERONAVE.Add(o_GENM_PV_PREVALIDAR_AERONAVE);
                    }

                    cn.Close();
                    return l_GENM_PV_PREVALIDAR_AERONAVE;
                }
            }
        }

        public T_GEND_PV_AERONAVE Prd_Obtener_Info_Aeronave(string Matricula)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_EMISION_ADMIN.PRD_GET_INFO_AERONAVE_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = Matricula.Trim().ToUpper();
                    //cmd.Parameters.Add("In_Usuario_Siidgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = Usuario_SIIDGAC.Trim().ToUpper();
                    //cmd.Parameters.Add("In_Fecha_Permiso_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Inicio != null) ? Convert.ToDateTime(Fecha_Permiso_Inicio).Date : (DateTime?)null;
                    //cmd.Parameters.Add("In_Fecha_Permiso_Fin", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Fin != null) ? Convert.ToDateTime(Fecha_Permiso_Fin).Date : (DateTime?)null;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_PV_AERONAVE o_GEND_PV_AERONAVE = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_PV_AERONAVE = new T_GEND_PV_AERONAVE();
                        o_GEND_PV_AERONAVE.ID_PV_PREVALIDAR_AERONAVE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_AERONAVE"]);
                        o_GEND_PV_AERONAVE.XID_PV_PREVALIDAR_AERONAVE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_AERONAVE"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_PV_AERONAVE.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_PV_AERONAVE.ID_FABRICANTE_PA = DataUtil.ObjectToInt32(dr["ID_FABRICANTE_PA"]);
                        o_GEND_PV_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_PV_AERONAVE.FABRICANTE = dr["FABRICANTE"].ToString();
                        o_GEND_PV_AERONAVE.ID_MODELO_TIPO_AERONAVE_PA = DataUtil.ObjectToInt32(dr["ID_MODELO_TIPO_AERONAVE_PA"]);
                        o_GEND_PV_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_PV_AERONAVE.TIPO_AERONAVE = dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString();
                        o_GEND_PV_AERONAVE.MATRICULA = DataUtil.NullString(dr["MATRICULA"]);
                        o_GEND_PV_AERONAVE.PESO_BASICO_VACIO = DataUtil.NullString(dr["PESO_BASICO_VACIO"]);
                        o_GEND_PV_AERONAVE.CALLSIGN = DataUtil.NullString(dr["CALLSIGN"]);
                        o_GEND_PV_AERONAVE.NUMERO_VUELO = DataUtil.NullString(dr["NUMERO_VUELO"]);
                        o_GEND_PV_AERONAVE.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"].ToString());
                    }

                    cn.Close();
                    //o_GEND_PV_AERONAVE.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
                    //o_GEND_PV_AERONAVE.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();
                    return o_GEND_PV_AERONAVE;
                }
            }
        }
    }
}