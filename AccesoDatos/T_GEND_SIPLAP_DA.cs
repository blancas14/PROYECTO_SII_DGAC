using AccesoDatos.Base;
using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
using System.Configuration;

namespace AccesoDatos
{
    public class T_GEND_SIPLAP_DA : BaseConexion
    {
        public List<T_GEND_SIPLAP> prd_Search_SIPLAP(T_GEND_SIPLAP p_Gend_Siplap, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SIPLAP.PRD_SEARCH_SIPLAP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(p_Gend_Siplap.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Siplap.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Siplap.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Gend_Siplap.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_SIPLAP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_SIPLAP> l_Gend_Siplap = new List<T_GEND_SIPLAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Gend_Siplap = new T_GEND_SIPLAP();
                        o_Gend_Siplap.XID_SIPLAP = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SIPLAP"]), VariablesWeb.AuthKey);
                        o_Gend_Siplap.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), VariablesWeb.AuthKey);
                        o_Gend_Siplap.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]);
                        o_Gend_Siplap.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Gend_Siplap.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Siplap.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Gend_Siplap.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Siplap.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[7].Value));
                        l_Gend_Siplap.Add(o_Gend_Siplap);
                    }

                    cn.Close();

                    return l_Gend_Siplap;
                }
            }
        }

        public T_GEND_SIPLAP prd_Get_SIPLAP(string XID_REGISTRO_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SIPLAP.PRD_GET_SIPLAP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_SIPLAP", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_REGISTRO_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_SIPLAP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_SIPLAP o_Gend_Siplap = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Siplap = new T_GEND_SIPLAP();
                        o_Gend_Siplap.XID_SIPLAP = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SIPLAP"]), VariablesWeb.AuthKey);
                        o_Gend_Siplap.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), VariablesWeb.AuthKey);
                        o_Gend_Siplap.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]);
                        o_Gend_Siplap.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Gend_Siplap.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Siplap.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Gend_Siplap.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Siplap;
                }
            }
        }

        public List<T_GENM_PERSONAL_AERONAUTICO> prd_Get_Personal_Aeronautico_LAP()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SIPLAP.PRD_SEL_PA_LAP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Personal_Aeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONAL_AERONAUTICO> l_Genm_Personal_Aeronautico = new List<T_GENM_PERSONAL_AERONAUTICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Genm_Personal_Aeronautico = new T_GENM_PERSONAL_AERONAUTICO();
                        o_Genm_Personal_Aeronautico.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), VariablesWeb.AuthKey);
                        o_Genm_Personal_Aeronautico.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        l_Genm_Personal_Aeronautico.Add(o_Genm_Personal_Aeronautico);
                    }

                    cn.Close();

                    return l_Genm_Personal_Aeronautico;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_SIPLAP(T_GEND_SIPLAP o_Gend_Siplap)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SIPLAP.PRD_INSERT_SIPLAP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Siplap.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Siplap.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Siplap.FEC_REG;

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

        public Dictionary<string, object> prd_Update_SIPLAP(T_GEND_SIPLAP o_Gend_Siplap)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SIPLAP.PRD_UPDATE_SIPLAP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_SIPLAP", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Siplap.XID_SIPLAP, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Siplap.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Siplap.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Siplap.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Siplap.FEC_ACT;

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

        public List<T_GENM_RECORD_HORA> prd_Select_Hora_SIPLAP(string XID_ANO, string XID_MES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SIPLAP.PRD_SELECT_HORA_SIPLAP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Hora", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RECORD_HORA> l_Genm_Record_Hora = new List<T_GENM_RECORD_HORA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Genm_Record_Hora = new T_GENM_RECORD_HORA();
                        o_Genm_Record_Hora.XID_PERSONAL_AERONAUTICO = DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_Genm_Record_Hora.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Record_Hora.FEC_REGIS = DataUtil.ObjectToString(dr["FEC_REGIS"]);
                        o_Genm_Record_Hora.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        o_Genm_Record_Hora.DESC_ANO = DataUtil.ObjectToString(dr["DESC_ANO"]);
                        o_Genm_Record_Hora.XID_PERSONA_JURIDICA = DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]);
                        o_Genm_Record_Hora.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Record_Hora.XID_TIPO_AERONAVE_MODELO = DataUtil.ObjectToString(dr["ID_TIPO_AERONAVE_MODELO"]);
                        o_Genm_Record_Hora.DESC_TIPO_AERONAVE_MODELO = DataUtil.ObjectToString(dr["DESC_TIPO_AERONAVE_MODELO"]);
                        o_Genm_Record_Hora.XID_TIPO_TRIPULACION = DataUtil.ObjectToString(dr["ID_TIPO_TRIPULACION"]);
                        o_Genm_Record_Hora.DESC_TIPO_TRIPULACION = DataUtil.ObjectToString(dr["DESC_TIPO_TRIPULACION"]);
                        o_Genm_Record_Hora.HORAS = DataUtil.ObjectToString(dr["HORAS"]);
                        o_Genm_Record_Hora.IFR = DataUtil.ObjectToString(dr["IFR"]);
                        o_Genm_Record_Hora.DIURNO = DataUtil.ObjectToString(dr["DIURNO"]);
                        o_Genm_Record_Hora.NOCTURNO = DataUtil.ObjectToString(dr["NOCTURNO"]);
                        o_Genm_Record_Hora.INSTRUCTOR = DataUtil.ObjectToString(dr["INSTRUCTOR"]);
                        o_Genm_Record_Hora.INTERNAC = DataUtil.ObjectToString(dr["INTERNAC"]);
                        o_Genm_Record_Hora.REFORZADA = DataUtil.ObjectToString(dr["REFORZADA"]);
                        o_Genm_Record_Hora.TOTAL = DataUtil.ObjectToString(dr["TOTAL"]);
                        l_Genm_Record_Hora.Add(o_Genm_Record_Hora);
                    }

                    cn.Close();

                    return l_Genm_Record_Hora;
                }
            }
        }
    }
}
