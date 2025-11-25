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
    public class T_GEND_PV_PREVALIDAR_FILE_DA : BaseConexion
    {
       public List<T_GEND_PV_PREVALIDAR_FILE> Prd_Trazabilidad_File_Pv(BEPrevalidacionPV o_BEPrevalidacionPV, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_TRAZA_PREVALIDAR_FILE_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_PREVALIDAR_AERONAVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Estado_Prevalid_Aero", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_ESTADO_PREVALIDACION == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_ESTADO_PREVALIDACION).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.XID_PV_ESTADO_PREVALIDACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_File_CM", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_PREVALIDAR_FILE == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_PREVALIDAR_FILE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_PREVALIDAR_FILE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_File_CA", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_PREVALIDAR_FILE == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_PREVALIDAR_FILE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_PREVALIDAR_FILE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_File_SA", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_PREVALIDAR_FILE == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_PREVALIDAR_FILE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_PREVALIDAR_FILE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_CatPrevaliTipoAdj_CM", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_CAT_PREVALI_TIPO_ADJ == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_CAT_PREVALI_TIPO_ADJ).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_MATRICULA.XID_PV_CAT_PREVALI_TIPO_ADJ, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_CatPrevaliTipoAdj_CA", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_CAT_PREVALI_TIPO_ADJ == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_CAT_PREVALI_TIPO_ADJ).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_CERT_AERONAVEGABILIDAD.XID_PV_CAT_PREVALI_TIPO_ADJ, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_CatPrevaliTipoAdj_SA", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_CAT_PREVALI_TIPO_ADJ == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_CAT_PREVALI_TIPO_ADJ).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_AERONAVE.o_GEND_PV_PREVALIDAR_FILE_SEGURO_AERONAVE.XID_PV_CAT_PREVALI_TIPO_ADJ, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_CM", OracleDbType.Char, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.FLG_CERTIFICADO_MATRICULA) ? "1" : "0";
                    cmd.Parameters.Add("In_Flg_CA", OracleDbType.Char, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.FLG_CERTIFICADO_AERONAVEGABILIDAD) ? "1" : "0";
                    cmd.Parameters.Add("In_Flg_SA", OracleDbType.Char, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.FLG_SEGURO_AERONAVE) ? "1" : "0";
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_Tripu", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_PREVALIDAR_TRIPU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Estado_Prevalid_Tripu", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_ESTADO_PREVALIDACION == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_ESTADO_PREVALIDACION).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.XID_PV_ESTADO_PREVALIDACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_File_L", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_PREVALIDAR_FILE == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_PREVALIDAR_FILE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_PREVALIDAR_FILE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_File_AM", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_PREVALIDAR_FILE == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_PREVALIDAR_FILE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_PREVALIDAR_FILE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_Prevalidar_File_CL", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_PREVALIDAR_FILE == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_PREVALIDAR_FILE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_PREVALIDAR_FILE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_CatPrevaliTipoAdj_L", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_CAT_PREVALI_TIPO_ADJ == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_CAT_PREVALI_TIPO_ADJ).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_LICENCIA.XID_PV_CAT_PREVALI_TIPO_ADJ, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_CatPrevaliTipoAdj_AM", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_CAT_PREVALI_TIPO_ADJ == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_CAT_PREVALI_TIPO_ADJ).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO.XID_PV_CAT_PREVALI_TIPO_ADJ, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pv_CatPrevaliTipoAdj_CL", OracleDbType.Int32, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_CAT_PREVALI_TIPO_ADJ == null || DataUtil.NullString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_CAT_PREVALI_TIPO_ADJ).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_BEPrevalidacionPV.o_GENM_PV_PREVALIDAR_TRIPU.o_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA.XID_PV_CAT_PREVALI_TIPO_ADJ, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_L", OracleDbType.Char, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.FLG_LICENCIA) ? "1" : "0";
                    cmd.Parameters.Add("In_Flg_AM", OracleDbType.Char, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.FLG_APTO_MEDICO) ? "1" : "0";
                    cmd.Parameters.Add("In_Flg_CL", OracleDbType.Char, ParameterDirection.Input).Value = (o_BEPrevalidacionPV.FLG_COMPETENCIA_LINGUISTICA) ? "1" : "0";
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GEND_PV_PREVALIDAR_FILE> l_GEND_PV_PREVALIDAR_FILE = new List<T_GEND_PV_PREVALIDAR_FILE>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PV_PREVALIDAR_FILE o_GEND_PV_PREVALIDAR_FILE = new T_GEND_PV_PREVALIDAR_FILE();
                        o_GEND_PV_PREVALIDAR_FILE.XID_PV_PREVALIDAR_FILE = CShrapEncryption.EncryptString(dr["ID_PV_PREVALIDAR_FILE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE.ID_PV_PREVALIDAR_FILE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_FILE"]);
                        o_GEND_PV_PREVALIDAR_FILE.NOMBRE_REFERENCIAL = dr["NOMBRE_REFERENCIAL"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.ID_PV_CAT_PREVALI_TIPO_ADJ = DataUtil.ObjectToInt32(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"]);
                        o_GEND_PV_PREVALIDAR_FILE.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.FECHA_EMISION = DataUtil.DateToStrDMY(dr["FECHA_EMISION"]);
                        o_GEND_PV_PREVALIDAR_FILE.FECHA_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_VENCIMIENTO"]);
                        o_GEND_PV_PREVALIDAR_FILE.ID_PV_ESTADO_PREVALIDACION = DataUtil.ObjectToInt32(dr["ID_PV_ESTADO_PREVALIDACION"]);
                        o_GEND_PV_PREVALIDAR_FILE.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_PREVALIDAR_FILE.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.ESTADO_PREVALIDACION_ENG = dr["ESTADO_PREVALIDACION_ENG"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.USUARIO_REG = dr["USUARIO_REG"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.STR_FEC_REG = dr["FEC_REG"].ToString().Trim();
                        o_GEND_PV_PREVALIDAR_FILE.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim()); ;
                        l_GEND_PV_PREVALIDAR_FILE.Add(o_GEND_PV_PREVALIDAR_FILE);
                    }

                    cn.Close();
                    return l_GEND_PV_PREVALIDAR_FILE;
                }
            }
        }
    }
}