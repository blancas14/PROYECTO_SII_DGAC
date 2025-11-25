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
    public class T_GEND_MON_EXAM_TEORICO_RPAS_DA : BaseConexion
    {
        public List<T_GEND_MON_EXAM_TEORICO_RPAS> prd_Select_Mon_Exam_Teorico_Rpas(string XID_EXAMEN_TEORICO_RPAS_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MON_EXAM_TEORICO_RPAS_PVE.PRD_SEL_MON_EXAM_TEORICO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Rpas_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EXAMEN_TEORICO_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Mon_Exam_Teorico_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_MON_EXAM_TEORICO_RPAS> l_Gend_Mon_Exam_Teorico_Rpas = new List<T_GEND_MON_EXAM_TEORICO_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_MON_EXAM_TEORICO_RPAS o_Gend_Mon_Exam_Teorico_Rpas = new T_GEND_MON_EXAM_TEORICO_RPAS();
                        o_Gend_Mon_Exam_Teorico_Rpas.XID_MON_EXAM_TEORICO_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MON_EXAM_TEORICO_RPAS"]), VariablesWeb.AuthKey);
                        o_Gend_Mon_Exam_Teorico_Rpas.XID_EXAMEN_TEORICO_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_TEORICO_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Mon_Exam_Teorico_Rpas.ID_EVENTO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_EVENTO_EXAMEN_PVE"]);
                        o_Gend_Mon_Exam_Teorico_Rpas.DIRECCION_IP = DataUtil.ObjectToString(dr["DIRECCION_IP"]);
                        o_Gend_Mon_Exam_Teorico_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Mon_Exam_Teorico_Rpas.XFEC_REG = DataUtil.ObjectToString(dr["FEC_REG"]);
                        o_Gend_Mon_Exam_Teorico_Rpas.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_Gend_Mon_Exam_Teorico_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Mon_Exam_Teorico_Rpas.Add(o_Gend_Mon_Exam_Teorico_Rpas);
                    }

                    cn.Close();

                    return l_Gend_Mon_Exam_Teorico_Rpas;
                }
            }
        }

        public List<T_GENM_EXAMEN_TEORICO_RPAS_PVE> prd_Search_Examen_Teorico_Rpas_Pve(T_GENM_EXAMEN_TEORICO_RPAS_PVE p_Genm_Examen_Teorico_Rpas_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MON_EXAM_TEORICO_RPAS_PVE.PRD_SEA_EXAM_TEORICO_RPAS_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Examen_Teorico_Rpas_Pve.XID_USUARIO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria_Rpas_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Examen_Teorico_Rpas_Pve.XID_CATEGORIA_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Exam_Teorico_Rpas_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EXAMEN_TEORICO_RPAS_PVE> l_Genm_Examen_Teorico_Rpas_Pve = new List<T_GENM_EXAMEN_TEORICO_RPAS_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EXAMEN_TEORICO_RPAS_PVE o_Genm_Examen_Teorico_Rpas_Pve = new T_GENM_EXAMEN_TEORICO_RPAS_PVE();
                        o_Genm_Examen_Teorico_Rpas_Pve.XID_EXAMEN_TEORICO_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_TEORICO_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Rpas_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Rpas_Pve.XID_CATEGORIA_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Teorico_Rpas_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.COD_EXAMEN_TEORICO_RPAS = DataUtil.ObjectToString(dr["COD_EXAMEN_TEORICO_RPAS"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.PUNTAJE_FINAL = DataUtil.ObjectToInt(dr["PUNTAJE_FINAL"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.COD_CATEGORIA_RPAS = DataUtil.ObjectToString(dr["COD_CATEGORIA_RPAS"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.DESC_CATEGORIA_RPAS_PVE = DataUtil.ObjectToString(dr["DESC_CATEGORIA_RPAS_PVE"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.DESC_ESTADO_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Examen_Teorico_Rpas_Pve.FLG_BLOQUEADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_BLOQUEADO"]));
                        o_Genm_Examen_Teorico_Rpas_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Examen_Teorico_Rpas_Pve.Add(o_Genm_Examen_Teorico_Rpas_Pve);
                    }

                    cn.Close();

                    return l_Genm_Examen_Teorico_Rpas_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Switch_Examen_Teorico_Rpas_Pve(T_GEND_MON_EXAM_TEORICO_RPAS o_Gend_Mon_Exam_Teorico_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MON_EXAM_TEORICO_RPAS_PVE.PRD_SWITCH_EXAMEN_TEORICO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Rpas_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Mon_Exam_Teorico_Rpas.XID_EXAMEN_TEORICO_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Mon_Exam_Teorico_Rpas.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Mon_Exam_Teorico_Rpas.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Mon_Exam_Teorico_Rpas.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Mon_Exam_Teorico_Rpas.FEC_REG;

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

        public Dictionary<string, object> prd_Enable_Examen_Teorico_Rpas_Pve(T_GEND_MON_EXAM_TEORICO_RPAS o_Gend_Mon_Exam_Teorico_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MON_EXAM_TEORICO_RPAS_PVE.PRD_ENA_EXAM_TEORICO_RPAS_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cod_Conexion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Rpas_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Mon_Exam_Teorico_Rpas.XID_EXAMEN_TEORICO_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Mon_Exam_Teorico_Rpas.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Mon_Exam_Teorico_Rpas.FEC_REG;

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

        public Dictionary<string, object> prd_Cancel_Examen_Teorico_Rpas_Pve(T_GEND_MON_EXAM_TEORICO_RPAS o_Gend_Mon_Exam_Teorico_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MON_EXAM_TEORICO_RPAS_PVE.PRD_CAN_EXAM_TEORICO_RPAS_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cod_Conexion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Rpas_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Mon_Exam_Teorico_Rpas.XID_EXAMEN_TEORICO_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Gend_Mon_Exam_Teorico_Rpas.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Mon_Exam_Teorico_Rpas.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Mon_Exam_Teorico_Rpas.FEC_REG;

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

        public Dictionary<string, object> prd_Finish_Examen_Teorico_Rpas_Pve(T_GEND_MON_EXAM_TEORICO_RPAS o_Gend_Mon_Exam_Teorico_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MON_EXAM_TEORICO_RPAS_PVE.PRD_FIN_EXAM_TEORICO_RPAS_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cod_Conexion", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Teorico_Rpas_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Mon_Exam_Teorico_Rpas.XID_EXAMEN_TEORICO_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Mon_Exam_Teorico_Rpas.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Mon_Exam_Teorico_Rpas.FEC_REG;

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
