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
using Entidades.Base;

namespace AccesoDatos
{
    public class T_GEND_MONITOREO_EXAM_TEORICO_DA : BaseConexion
    {
        public List<T_GEND_MONITOREO_EXAM_TEORICO> prd_Select_Monitoreo_Exam_Teorico(string XID_EXAMEN_TEORICO_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_TEORICO_PVE.PRD_SEL_MONITOREO_EXAM_TEORICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Monitoreo_Exam_Teorico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_MONITOREO_EXAM_TEORICO> l_Gend_Monitoreo_Exam_Teorico = new List<T_GEND_MONITOREO_EXAM_TEORICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico = new T_GEND_MONITOREO_EXAM_TEORICO();
                        o_Gend_Monitoreo_Exam_Teorico.XID_MONITOREO_EXAM_TEORICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MONITOREO_EXAM_TEORICO"]), VariablesWeb.AuthKey);
                        o_Gend_Monitoreo_Exam_Teorico.XID_EXAMEN_TEORICO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_TEORICO_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Monitoreo_Exam_Teorico.XID_EVENTO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVENTO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Monitoreo_Exam_Teorico.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Monitoreo_Exam_Teorico.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Monitoreo_Exam_Teorico.NOTA_ANTERIOR = DataUtil.ObjectToInt(dr["NOTA_ANTERIOR"]);
                        o_Gend_Monitoreo_Exam_Teorico.NOTA_ACTUAL = DataUtil.ObjectToInt(dr["NOTA_ACTUAL"]);
                        o_Gend_Monitoreo_Exam_Teorico.DESC_EVENTO_EXAMEN = DataUtil.ObjectToString(dr["DESC_EVENTO_EXAMEN"]);
                        o_Gend_Monitoreo_Exam_Teorico.XFECHA_EVENTO_EXAMEN = DataUtil.ObjectToString(dr["FECHA_EVENTO_EXAMEN"]);
                        o_Gend_Monitoreo_Exam_Teorico.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_Gend_Monitoreo_Exam_Teorico.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Monitoreo_Exam_Teorico.Add(o_Gend_Monitoreo_Exam_Teorico);
                    }

                    cn.Close();

                    return l_Gend_Monitoreo_Exam_Teorico;
                }
            }
        }

        public List<T_GENM_EXAMEN_TEORICO_PVE> prd_Search_Examen_Teorico_Pve(T_GENM_EXAMEN_TEORICO_PVE p_Genm_Examen_Teorico_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_TEORICO_PVE.PRD_SEARCH_EXAMEN_TEORICO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Examen_Teorico_Pve.XID_USUARIO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Examen_Teorico_Pve.XID_CATEGORIA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Examen_Teorico_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EXAMEN_TEORICO_PVE> l_Genm_Examen_Teorico_Pve = new List<T_GENM_EXAMEN_TEORICO_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EXAMEN_TEORICO_PVE o_Genm_Examen_Teorico_Pve = new T_GENM_EXAMEN_TEORICO_PVE();
                        o_Genm_Examen_Teorico_Pve.XID_EXAMEN_TEORICO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_TEORICO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.XID_CATEGORIA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Examen_Teorico_Pve.COD_EXAMEN_TEORICO = DataUtil.ObjectToString(dr["COD_EXAMEN_TEORICO"]);
                        o_Genm_Examen_Teorico_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Examen_Teorico_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Genm_Examen_Teorico_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
                        o_Genm_Examen_Teorico_Pve.NOTA = DataUtil.ObjectToInt(dr["NOTA"]);
                        o_Genm_Examen_Teorico_Pve.APE_NOMBRES = DataUtil.ObjectToString(dr["APE_NOMBRES"]);
                        o_Genm_Examen_Teorico_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Examen_Teorico_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Examen_Teorico_Pve.NRO_EXAMEN_CATEGORIA = DataUtil.ObjectToInt(dr["NRO_EXAMEN_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.COD_CATEGORIA = DataUtil.ObjectToString(dr["COD_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                        o_Genm_Examen_Teorico_Pve.DESC_ESTADO_EXAMEN = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN"]);
                        o_Genm_Examen_Teorico_Pve.FLG_PROGRAMADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_PROGRAMADO"]));
                        o_Genm_Examen_Teorico_Pve.FLG_BLOQUEADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_BLOQUEADO"]));
                        o_Genm_Examen_Teorico_Pve.FLG_HISTORICO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_HISTORICO"]));
                        o_Genm_Examen_Teorico_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Examen_Teorico_Pve.Add(o_Genm_Examen_Teorico_Pve);
                    }

                    cn.Close();

                    return l_Genm_Examen_Teorico_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Switch_Examen_Teorico_Pve(T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_TEORICO_PVE.PRD_SWITCH_EXAMEN_TEORICO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Monitoreo_Exam_Teorico.XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Monitoreo_Exam_Teorico.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.FEC_REG;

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

        public Dictionary<string, object> prd_Auth_Examen_Teorico_Pve(T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_TEORICO_PVE.PRD_AUTH_EXAMEN_TEORICO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Monitoreo_Exam_Teorico.XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Gend_Monitoreo_Exam_Teorico.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Gend_Monitoreo_Exam_Teorico.DESCRIPCION);
                    cmd.Parameters.Add("In_Nota_Anterior", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.NOTA_ANTERIOR;
                    cmd.Parameters.Add("In_Nota_Actual", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.NOTA_ACTUAL;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.FEC_REG;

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

        public Dictionary<string, object> prd_Enable_Examen_Teorico_Pve(T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_TEORICO_PVE.PRD_ENABLE_EXAMEN_TEORICO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cod_Conexion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Monitoreo_Exam_Teorico.XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("connectionId", DataUtil.ObjectToString(cmd.Parameters[2].Value));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Cancel_Examen_Teorico_Pve(T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_TEORICO_PVE.PRD_CANCEL_EXAMEN_TEORICO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cod_Conexion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Monitoreo_Exam_Teorico.XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Gend_Monitoreo_Exam_Teorico.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("connectionId", DataUtil.ObjectToString(cmd.Parameters[2].Value));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Finish_Examen_Teorico_Pve(T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MONITOREO_EXAM_TEORICO_PVE.PRD_FINISH_EXAMEN_TEORICO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cod_Conexion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Monitoreo_Exam_Teorico.XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Monitoreo_Exam_Teorico.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("connectionId", DataUtil.ObjectToString(cmd.Parameters[2].Value));

                    return result;
                }
            }
        }
    }
}
