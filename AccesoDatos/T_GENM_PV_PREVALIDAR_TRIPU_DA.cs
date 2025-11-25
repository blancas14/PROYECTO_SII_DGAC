using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;
using static Entidades.BEListaAsientos;

namespace AccesoDatos
{
    public class T_GENM_PV_PREVALIDAR_TRIPU_DA : BaseConexion
    {
       public List<T_GENM_PV_PREVALIDAR_TRIPU> Prd_Sel_Pag_Prevalidacion_Tripulacion_Pv(string nombre, string apellidoPaterno, string apellidoMaterno, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_PAG_PREVALIDAR_TRIPU_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = nombre.Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = apellidoPaterno.Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = apellidoMaterno.Trim().ToUpper();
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
                    List<T_GENM_PV_PREVALIDAR_TRIPU> l_GENM_PV_PREVALIDAR_AERONAVE = new List<T_GENM_PV_PREVALIDAR_TRIPU>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {                    
                        T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_LICENCIA = new T_GEND_PV_PREVALIDAR_FILE();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO = new T_GEND_PV_PREVALIDAR_FILE();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA = new T_GEND_PV_PREVALIDAR_FILE();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PV_PREVALIDAR_TRIPU = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_TRIPU"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TRIPU"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PAIS_EMISION = DataUtil.ObjectToInt32(dr["ID_PAIS_EMISION"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_TIPO_LICENCIA = DataUtil.ObjectToInt32(dr["ID_TIPO_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ESP = dr["TIPO_LICENCIA_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ENG = dr["TIPO_LICENCIA_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_LICENCIA = DataUtil.ObjectToInt32(dr["ID_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);      
                        o_GENM_PV_PREVALIDAR_TRIPU.NUMERO_LICENCIA = dr["NUMERO_LICENCIA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PERSONA_NATURAL = DataUtil.ObjectToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE_COMPLETO = dr["NOMBRE"].ToString().Trim();          
                        o_GENM_PV_PREVALIDAR_TRIPU.PAIS_EMISION = dr["PAIS_EMISION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_GENERAL= DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_LICENCIA = DataUtil.DateToStrDMY(dr["VENCIMIENTO_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_APTO_MEDICO = DataUtil.DateToStrDMY(dr["VENCIMIENTO_APTO_MEDICO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_COMP_LINGUI = DataUtil.DateToStrDMY(dr["VENCIMIENTO_COMP_LINGUI"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.OBSERVACIONES = dr["OBSERVACIONES"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString().Trim()));                   
                        o_GENM_PV_PREVALIDAR_TRIPU.FLG_REVISADO_DGAC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REVISADO_DGAC"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_L"]);
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_AM"]);
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_CL"]);
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_L"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_AM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_CL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_L"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_AM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_CL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_L"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_AM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_CL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_L"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_AM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_CL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_FILE = dr["NOMBRE_FILE_L"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_FILE = dr["NOMBRE_FILE_AM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_FILE = dr["NOMBRE_FILE_CL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE = dr["RUTA_FILE_L"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.RUTA_FILE = dr["RUTA_FILE_AM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.RUTA_FILE = dr["RUTA_FILE_CL"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA = o_GEND_PV_PREVALIDAR_FILE_LICENCIA;
                        o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO = o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO;
                        o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA = o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA;
                        o_GENM_PV_PREVALIDAR_TRIPU.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_TRIPU.TotalVirtual = Convert.ToInt32(cmd.Parameters[8].Value.ToString().Trim());                       
                        l_GENM_PV_PREVALIDAR_AERONAVE.Add(o_GENM_PV_PREVALIDAR_TRIPU);
                    }

                    cn.Close();
                    return l_GENM_PV_PREVALIDAR_AERONAVE;
                }
            }
        }

        public T_GENM_PV_PREVALIDAR_TRIPU Prd_Det_Prevalidacion_Tripulacion_Pv(T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_DET_PREVALIDAR_TRIPU_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Tripu", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor_Tripu", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PV_PREVALIDAR_TRIPU = 0;
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TRIPU"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PAIS_EMISION = DataUtil.ObjectToInt32(dr["ID_PAIS_EMISION"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.PAIS_EMISION = dr["PAIS_EMISION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_TIPO_LICENCIA = DataUtil.ObjectToInt32(dr["ID_TIPO_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ESP = dr["TIPO_LICENCIA_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ENG = dr["TIPO_LICENCIA_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_LICENCIA = DataUtil.ObjectToInt32(dr["ID_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey); 
                        o_GENM_PV_PREVALIDAR_TRIPU.NUMERO_LICENCIA = dr["NUMERO_LICENCIA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PERSONA_NATURAL = DataUtil.ObjectToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE = dr["NOMBRE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_LICENCIA = dr["VENCIMIENTO_LICENCIA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_APTO_MEDICO = dr["VENCIMIENTO_APTO_MEDICO"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_COMP_LINGUI = dr["VENCIMIENTO_COMP_LINGUI"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE = new T_GEND_PV_PREVALIDAR_FILE();
                        o_GEND_PV_PREVALIDAR_FILE.ID_PV_CAT_PREVALI_TIPO_ADJ = DataUtil.ObjectToInt32(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"]);
                        o_GEND_PV_PREVALIDAR_FILE.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE"]);
                        o_GEND_PV_PREVALIDAR_FILE.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE.FECHA_EMISION = DataUtil.DateToStrDMY(dr["FECHA_EMISION"]);
                        o_GEND_PV_PREVALIDAR_FILE.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);  //DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]).Equals(string.Empty) ? "INDEFINIDO" : DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);
                        o_GEND_PV_PREVALIDAR_FILE.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GEND_PV_PREVALIDAR_FILE.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));

                        if (o_GEND_PV_PREVALIDAR_FILE.ID_PV_CAT_PREVALI_TIPO_ADJ == 8)
                            o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA = o_GEND_PV_PREVALIDAR_FILE;
                        if (o_GEND_PV_PREVALIDAR_FILE.ID_PV_CAT_PREVALI_TIPO_ADJ == 9)
                            o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO = o_GEND_PV_PREVALIDAR_FILE;
                        if (o_GEND_PV_PREVALIDAR_FILE.ID_PV_CAT_PREVALI_TIPO_ADJ == 10)
                            o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA = o_GEND_PV_PREVALIDAR_FILE;
                    }

                    cn.Close();
                    return o_GENM_PV_PREVALIDAR_TRIPU;
                }
            }
        }

        public Dictionary<string, object> Prd_Insert_Prevalidacion_Tripulacion_Pv(T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_INSERT_PREVALID_TRIPU_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correos_Administradores", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Usuario_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.ID_USUARIO_SOLICITANTE;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PAIS_EMISION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.XID_LICENCIA == null || DataUtil.NullString(o_GENM_PV_PREVALIDAR_TRIPU.XID_LICENCIA).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.NUMERO_LICENCIA.ToUpper();
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONAL_AERONAUTICO == null || DataUtil.NullString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONAL_AERONAUTICO).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_NATURAL == null || DataUtil.NullString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_NATURAL).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_NATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE.ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_PATERNO.ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_MATERNO != null) ? o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_MATERNO.ToUpper() : "";    
                    cmd.Parameters.Add("In_Fecha_Emision_L", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Emision_AM", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Emision_CL", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_L", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_AM", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_CL", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Nombre_Referencial_L", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_Referencial_AM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_Referencial_CL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_File_L", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Nombre_File_AM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Nombre_File_CL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File_L", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE;
                    cmd.Parameters.Add("In_Ruta_File_AM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.RUTA_FILE;
                    cmd.Parameters.Add("In_Ruta_File_CL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.RUTA_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.FEC_REG;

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

        public Dictionary<string, object> Prd_Update_Prevalidacion_Tripulacion_Pv(T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_UPDATE_PREVALID_TRIPU_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correos_Administradores", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Tripu", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.ID_USUARIO_SOLICITANTE;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PAIS_EMISION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.XID_LICENCIA == null || DataUtil.NullString(o_GENM_PV_PREVALIDAR_TRIPU.XID_LICENCIA).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value =o_GENM_PV_PREVALIDAR_TRIPU.NUMERO_LICENCIA;
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONAL_AERONAUTICO == null || DataUtil.NullString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONAL_AERONAUTICO).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_NATURAL == null || DataUtil.NullString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_NATURAL).Trim().Equals(string.Empty)) ? null : CShrapEncryption.DecryptString(o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_NATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE.ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_PATERNO.ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_MATERNO.ToUpper();        
                    cmd.Parameters.Add("In_Fecha_Emision_L", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Emision_AM", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Emision_CL", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FECHA_EMISION != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FECHA_EMISION).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_L", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_AM", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Vencimiento_CL", OracleDbType.Date, ParameterDirection.Input).Value = (o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FECHA_VENCIMIENTO != null) ? Convert.ToDateTime(o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FECHA_VENCIMIENTO).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Nombre_Referencial_L", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_Referencial_AM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_Referencial_CL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_REFERENCIAL;
                    cmd.Parameters.Add("In_Nombre_File_L", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Nombre_File_AM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Nombre_File_CL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File_L", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE;
                    cmd.Parameters.Add("In_Ruta_File_AM", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.RUTA_FILE;
                    cmd.Parameters.Add("In_Ruta_File_CL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.RUTA_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_PREVALIDAR_TRIPU.FEC_ACT;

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

        public T_GENM_PV_PREVALIDAR_TRIPU Prd_Obtener_Info_Tripulante_A_Prevalidar(string idTipoLicencia, string numeroLicencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_GET_INFO_TRIPU_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(idTipoLicencia.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = numeroLicencia.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_LICENCIA = DataUtil.ObjectToInt32(dr["ID_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PERSONA_NATURAL = DataUtil.ObjectToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE = DataUtil.NullString(dr["NOMBRES"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_PATERNO = DataUtil.NullString(dr["APELLIDO_PATERNO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_MATERNO = DataUtil.NullString(dr["APELLIDO_MATERNO"]);
                    }

                    cn.Close();
                    o_GENM_PV_PREVALIDAR_TRIPU.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
                    o_GENM_PV_PREVALIDAR_TRIPU.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();
                    return o_GENM_PV_PREVALIDAR_TRIPU;
                }
            }
        }

        public List<T_GENM_PV_PREVALIDAR_TRIPU> Prd_Obtener_Info_Lista_Tripulante(string idTipoLicencia, string Usuario_SIIDGAC, string Fecha_Permiso_Inicio, string Fecha_Permiso_Fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_GET_INFO_LISTA_TRIPU_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(idTipoLicencia.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Usuario_Siidgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = Usuario_SIIDGAC.Trim().ToUpper();
                    cmd.Parameters.Add("In_Fecha_Permiso_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Inicio != null) ? Convert.ToDateTime(Fecha_Permiso_Inicio).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Permiso_Fin", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Fin != null) ? Convert.ToDateTime(Fecha_Permiso_Fin).Date : (DateTime?)null;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PV_PREVALIDAR_TRIPU> l_GENM_PV_PREVALIDAR_TRIPU = new List<T_GENM_PV_PREVALIDAR_TRIPU>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TRIPU"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.PAIS_EMISION = dr["PAIS_EMISION"].ToString();
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ESP = dr["TIPO_LICENCIA_ESP"].ToString();
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ENG = dr["TIPO_LICENCIA_ENG"].ToString();
                        o_GENM_PV_PREVALIDAR_TRIPU.NUMERO_LICENCIA = DataUtil.NullString(dr["NUMERO_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE = DataUtil.NullString(dr["NOMBRE"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_PATERNO = DataUtil.NullString(dr["APELLIDO_PATERNO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_MATERNO = DataUtil.NullString(dr["APELLIDO_MATERNO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_GENERAL = DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"].ToString());
                        o_GENM_PV_PREVALIDAR_TRIPU.OUT_FLG_RESULT = "1";
                        o_GENM_PV_PREVALIDAR_TRIPU.OUT_MESSAGE = "Tripulante Operativo.";
                        l_GENM_PV_PREVALIDAR_TRIPU.Add(o_GENM_PV_PREVALIDAR_TRIPU);
                    }

                    if (l_GENM_PV_PREVALIDAR_TRIPU.Count == 0)
                    {
                        T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PAIS_EMISION = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.PAIS_EMISION = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_TIPO_LICENCIA = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ESP = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ENG = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.NUMERO_LICENCIA = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_PATERNO = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_MATERNO = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_GENERAL = "";
                        o_GENM_PV_PREVALIDAR_TRIPU.OUT_FLG_RESULT = "0";
                        o_GENM_PV_PREVALIDAR_TRIPU.OUT_MESSAGE = "Níngun tripulante cuenta con documentación vigente teniendo en cuenta las fechas seleccionadas.";
                        l_GENM_PV_PREVALIDAR_TRIPU.Add(o_GENM_PV_PREVALIDAR_TRIPU);
                    }

                    cn.Close();
                    return l_GENM_PV_PREVALIDAR_TRIPU;
                }
            }
        }

        public T_GENM_PV_PREVALIDAR_TRIPU Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(string idPaisEmision, string idTipoLicencia, string numeroLicencia, string Usuario_SIIDGAC, string Fecha_Permiso_Inicio, string Fecha_Permiso_Fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_GET_INFO_LICENCIA_TRIPU_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pais_Emision", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(idPaisEmision.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(idTipoLicencia.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = numeroLicencia.Trim().ToUpper();
                    cmd.Parameters.Add("In_Usuario_Siidgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = Usuario_SIIDGAC.Trim().ToUpper();
                    cmd.Parameters.Add("In_Fecha_Permiso_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Inicio != null) ? Convert.ToDateTime(Fecha_Permiso_Inicio).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Permiso_Fin", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Fin != null) ? Convert.ToDateTime(Fecha_Permiso_Fin).Date : (DateTime?)null;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TRIPU"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.PAIS_EMISION = dr["PAIS_EMISION"].ToString();
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ESP = dr["TIPO_LICENCIA_ESP"].ToString();
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ENG = dr["TIPO_LICENCIA_ENG"].ToString();
                        o_GENM_PV_PREVALIDAR_TRIPU.NUMERO_LICENCIA = DataUtil.NullString(dr["NUMERO_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE = DataUtil.NullString(dr["NOMBRE"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_PATERNO = DataUtil.NullString(dr["APELLIDO_PATERNO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_MATERNO = DataUtil.NullString(dr["APELLIDO_MATERNO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_GENERAL = DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"].ToString());
                    }

                    cn.Close();
                    o_GENM_PV_PREVALIDAR_TRIPU.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
                    o_GENM_PV_PREVALIDAR_TRIPU.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();
                    return o_GENM_PV_PREVALIDAR_TRIPU;
                }
            }
        }

        public T_GENM_PV_PREVALIDAR_TRIPU Prd_Obtener_Info_Tripulante_Por_Nombre(string nombre, string apellidoPaterno, string apellidoMaterno, string Usuario_SIIDGAC, string Fecha_Permiso_Inicio, string Fecha_Permiso_Fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_GET_INFO_NOMBRE_TRIPU_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = nombre.Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = apellidoPaterno.Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = (apellidoMaterno == null || apellidoMaterno.Trim().Equals(string.Empty)) ? null : apellidoMaterno.Trim().ToUpper();
                    cmd.Parameters.Add("In_Usuario_Siidgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = Usuario_SIIDGAC.Trim().ToUpper();
                    cmd.Parameters.Add("In_Fecha_Permiso_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Inicio != null) ? Convert.ToDateTime(Fecha_Permiso_Inicio).Date : (DateTime?)null;
                    cmd.Parameters.Add("In_Fecha_Permiso_Fin", OracleDbType.Date, ParameterDirection.Input).Value = (Fecha_Permiso_Fin != null) ? Convert.ToDateTime(Fecha_Permiso_Fin).Date : (DateTime?)null;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TRIPU"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.PAIS_EMISION = dr["PAIS_EMISION"].ToString();
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ESP = dr["TIPO_LICENCIA_ESP"].ToString();
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ENG = dr["TIPO_LICENCIA_ENG"].ToString();
                        o_GENM_PV_PREVALIDAR_TRIPU.NUMERO_LICENCIA = DataUtil.NullString(dr["NUMERO_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE = DataUtil.NullString(dr["NOMBRE"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_PATERNO = DataUtil.NullString(dr["APELLIDO_PATERNO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_MATERNO = DataUtil.NullString(dr["APELLIDO_MATERNO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_GENERAL = DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"].ToString());
                    }

                    cn.Close();
                    o_GENM_PV_PREVALIDAR_TRIPU.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
                    o_GENM_PV_PREVALIDAR_TRIPU.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();
                    return o_GENM_PV_PREVALIDAR_TRIPU;
                }
            }
        }

        public List<T_GENM_PV_PREVALIDAR_TRIPU> Prd_Trazabilidad_Tripulante_Pv(BEPrevalidacionPV o_BEPrevalidacionPV, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_TRAZA_PREVALI_TRIPU_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Tripu", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Historico", OracleDbType.Char, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.FLG_HISTORICO) ? "1" : "0";
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PV_PREVALIDAR_TRIPU> l_GENM_PV_PREVALIDAR_TRIPU = new List<T_GENM_PV_PREVALIDAR_TRIPU>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU = new T_GENM_PV_PREVALIDAR_TRIPU();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_LICENCIA = new T_GEND_PV_PREVALIDAR_FILE();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO = new T_GEND_PV_PREVALIDAR_FILE();
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA = new T_GEND_PV_PREVALIDAR_FILE();
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_HPREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_HPREVALIDAR_TRIPU"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PV_PREVALIDAR_TRIPU = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_TRIPU"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TRIPU"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_USUARIO_SOLICITANTE = DataUtil.ObjectToInt32(dr["ID_USUARIO_SOLICITANTE"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PAIS_EMISION = DataUtil.ObjectToInt32(dr["ID_PAIS_EMISION"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.PAIS_EMISION = dr["PAIS_EMISION"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_LICENCIA = DataUtil.ObjectToInt32(dr["ID_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_TIPO_LICENCIA = DataUtil.ObjectToInt32(dr["ID_TIPO_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ESP = dr["TIPO_LICENCIA_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.TIPO_LICENCIA_ENG = dr["TIPO_LICENCIA_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.NUMERO_LICENCIA = dr["NUMERO_LICENCIA"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PERSONA_NATURAL = DataUtil.ObjectToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE = dr["NOMBRE"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim(); ;
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_GENERAL = DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_LICENCIA = DataUtil.DateToStrDMY(dr["VENCIMIENTO_LICENCIA"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_APTO_MEDICO = DataUtil.DateToStrDMY(dr["VENCIMIENTO_APTO_MEDICO"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.VENCIMIENTO_COMP_LINGUI = DataUtil.DateToStrDMY(dr["VENCIMIENTO_COMP_LINGUI"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PREVALIDAR_TRIPU.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.OBSERVACIONES = dr["OBSERVACIONES"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_L"]);
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_AM"]);
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE_CL"]);
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_L"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_AM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE_CL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_L"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_AM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ_CL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_L"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_AM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP_CL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG_L"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG_AM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG_CL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_L"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_AM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL_CL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.NOMBRE_FILE = dr["NOMBRE_FILE_L"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.NOMBRE_FILE = dr["NOMBRE_FILE_AM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.NOMBRE_FILE = dr["NOMBRE_FILE_CL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.RUTA_FILE = dr["RUTA_FILE_L"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.RUTA_FILE = dr["RUTA_FILE_AM"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.RUTA_FILE = dr["RUTA_FILE_CL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FLG_FINALIZADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FINALIZADO_L"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FLG_FINALIZADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FINALIZADO_AM"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FLG_FINALIZADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FINALIZADO_CL"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FLG_APROBADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APROBADO_L"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FLG_APROBADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APROBADO_AM"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FLG_APROBADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APROBADO_CL"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_LICENCIA.FLG_VENCIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VENCIDO_L"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.FLG_VENCIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VENCIDO_AM"].ToString().Trim()));
                        o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.FLG_VENCIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_VENCIDO_CL"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA = o_GEND_PV_PREVALIDAR_FILE_LICENCIA;
                        o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO = o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO;
                        o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA = o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA;
                        o_GENM_PV_PREVALIDAR_TRIPU.USUARIO_REG = dr["USUARIO_REG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.STR_FEC_REG = dr["FEC_REG"].ToString().Trim();
                        o_GENM_PV_PREVALIDAR_TRIPU.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PV_PREVALIDAR_TRIPU.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim()); ;
                        l_GENM_PV_PREVALIDAR_TRIPU.Add(o_GENM_PV_PREVALIDAR_TRIPU);
                    }

                    cn.Close();
                    return l_GENM_PV_PREVALIDAR_TRIPU;
                }
            }
        }

        public T_GEND_PV_TRIPULANTE Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(string idPaisEmision, string idTipoLicencia, string numeroLicencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_EMISION_ADMIN.PRD_GET_INFO_TRIPU_LICENCIA_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pais_Emision", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(idPaisEmision.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(idTipoLicencia.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = numeroLicencia.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GEND_PV_TRIPULANTE o_GEND_PV_TRIPULANTE = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_PV_TRIPULANTE = new T_GEND_PV_TRIPULANTE();
                        o_GEND_PV_TRIPULANTE.ID_PV_PREVALIDAR_TRIPU = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_TRIPU"]);
                        o_GEND_PV_TRIPULANTE.XID_PV_PREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TRIPU"].ToString(), VariablesWeb.AuthKey);
                        //.ID_LICENCIA = DataUtil.ObjectToInt32(dr["ID_LICENCIA"]);
                        o_GEND_PV_TRIPULANTE.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        //o_GEND_PV_TRIPULANTE.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GEND_PV_TRIPULANTE.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_TRIPULANTE.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_TRIPULANTE.ID_PAIS_EMISION = DataUtil.ObjectToInt32(dr["ID_PAIS_EMISION"]);
                        o_GEND_PV_TRIPULANTE.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_TRIPULANTE.PAIS_EMISION = DataUtil.NullString(dr["PAIS_EMISION"]);
                        o_GEND_PV_TRIPULANTE.ID_TIPO_LICENCIA = DataUtil.ObjectToInt32(dr["ID_TIPO_LICENCIA"]);
                        o_GEND_PV_TRIPULANTE.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_TRIPULANTE.TIPO_LICENCIA = DataUtil.NullString(dr["TIPO_LICENCIA"]);
                        o_GEND_PV_TRIPULANTE.NUMERO_LICENCIA = DataUtil.NullString(dr["NUMERO_LICENCIA"]);
                        o_GEND_PV_TRIPULANTE.NOMBRE = DataUtil.NullString(dr["NOMBRE"]);
                        o_GEND_PV_TRIPULANTE.APELLIDO_PATERNO = DataUtil.NullString(dr["APELLIDO_PATERNO"]);
                        o_GEND_PV_TRIPULANTE.APELLIDO_MATERNO = DataUtil.NullString(dr["APELLIDO_MATERNO"]);
                        o_GEND_PV_TRIPULANTE.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"].ToString()); 
                    }

                    cn.Close();
                    //o_GEND_PV_TRIPULANTE.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
                    //o_GEND_PV_TRIPULANTE.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();
                    return o_GEND_PV_TRIPULANTE;
                }
            }
        }
        //A IMPLEMENTAR EN ACTUALIZACION
        //public T_GEND_PV_TRIPULANTE Prd_Obtener_Info_Tripulante_Por_Nombre(string nombre, string apelllidoPaterno, string apellidoMaterno)
        //{
        //    using (OracleConnection cn = new OracleConnection(cadena))
        //    {
        //        using (OracleCommand cmd = new OracleCommand("PCK_PV_EMISION_ADMIN.PRD_GET_INFO_TRIPU_LICENCIA_PV", cn))
        //        {
        //            cmd.BindByName = true;
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Clear();
        //            cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
        //            cmd.Parameters.Add("In_Nombre", OracleDbType.Int32, ParameterDirection.Input).Value = nombre.Trim().ToUpper();
        //            cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Int32, ParameterDirection.Input).Value = apelllidoPaterno.Trim().ToUpper();
        //            cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = apellidoMaterno.Trim().ToUpper();
        //            cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //            cn.Open();
        //            cmd.ExecuteNonQuery();
        //            OracleDataAdapter da = new OracleDataAdapter(cmd);
        //            DataSet ds = new DataSet();
        //            da.Fill(ds);
        //            T_GEND_PV_TRIPULANTE o_GEND_PV_TRIPULANTE = null;

        //            foreach (DataRow dr in ds.Tables[0].Rows)
        //            {
        //                o_GEND_PV_TRIPULANTE = new T_GEND_PV_TRIPULANTE();
        //                o_GEND_PV_TRIPULANTE.ID_PV_PREVALIDAR_TRIPU = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_TRIPU"]);
        //                o_GEND_PV_TRIPULANTE.XID_PV_PREVALIDAR_TRIPU = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_TRIPU"].ToString(), VariablesWeb.AuthKey);
        //                //.ID_LICENCIA = DataUtil.ObjectToInt32(dr["ID_LICENCIA"]);
        //                o_GEND_PV_TRIPULANTE.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
        //                //o_GEND_PV_TRIPULANTE.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
        //                o_GEND_PV_TRIPULANTE.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
        //                o_GEND_PV_TRIPULANTE.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
        //                o_GEND_PV_TRIPULANTE.ID_PAIS_EMISION = DataUtil.ObjectToInt32(dr["ID_PAIS_EMISION"]);
        //                o_GEND_PV_TRIPULANTE.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString().Trim(), VariablesWeb.AuthKey);
        //                o_GEND_PV_TRIPULANTE.PAIS_EMISION = DataUtil.NullString(dr["PAIS_EMISION"]);
        //                o_GEND_PV_TRIPULANTE.ID_TIPO_LICENCIA = DataUtil.ObjectToInt32(dr["ID_TIPO_LICENCIA"]);
        //                o_GEND_PV_TRIPULANTE.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
        //                o_GEND_PV_TRIPULANTE.TIPO_LICENCIA = DataUtil.NullString(dr["TIPO_LICENCIA"]);
        //                o_GEND_PV_TRIPULANTE.NUMERO_LICENCIA = DataUtil.NullString(dr["NUMERO_LICENCIA"]);
        //                o_GEND_PV_TRIPULANTE.NOMBRE = DataUtil.NullString(dr["NOMBRE"]);
        //                o_GEND_PV_TRIPULANTE.APELLIDO_PATERNO = DataUtil.NullString(dr["APELLIDO_PATERNO"]);
        //                o_GEND_PV_TRIPULANTE.APELLIDO_MATERNO = DataUtil.NullString(dr["APELLIDO_MATERNO"]);
        //            }

        //            cn.Close();
        //            //o_GEND_PV_TRIPULANTE.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
        //            //o_GEND_PV_TRIPULANTE.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();
        //            return o_GEND_PV_TRIPULANTE;
        //        }
        //    }
        //}
    }
}