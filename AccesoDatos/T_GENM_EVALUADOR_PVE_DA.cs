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
    public class T_GENM_EVALUADOR_PVE_DA : BaseConexion
    {
        public List<T_GENM_EVALUADOR_PVE> prd_Search_Evaluador_Pve(T_GENM_EVALUADOR_PVE p_Genm_Evaluador_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_EXAMEN_PVE.PRD_SEARCH_EVALUADOR_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Evaluador_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(p_Genm_Evaluador_Pve.ID_TIPO_EVALUADOR_PVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Evaluador_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Evaluador_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUADOR_PVE> l_Genm_Evaluador_Pve = new List<T_GENM_EVALUADOR_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EVALUADOR_PVE o_Genm_Evaluador_Pve = new T_GENM_EVALUADOR_PVE();
                        o_Genm_Evaluador_Pve.XID_EVALUADOR_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUADOR_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluador_Pve.XID_TRABAJADOR = DataUtil.ObjectToString(dr["ID_TRABAJADOR"]);
                        o_Genm_Evaluador_Pve.ID_TIPO_EVALUADOR_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_EVALUADOR_PVE"]);
                        o_Genm_Evaluador_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Evaluador_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Evaluador_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Evaluador_Pve.DESC_TIPO_EVALUADOR_PVE = DataUtil.ObjectToString(dr["DESC_TIPO_EVALUADOR_PVE"]);
                        o_Genm_Evaluador_Pve.NRO_INTENTO = DataUtil.ObjectToInt(dr["NRO_INTENTO"]);
                        o_Genm_Evaluador_Pve.FLG_BLOQUEADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_BLOQUEADO"]));
                        o_Genm_Evaluador_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Evaluador_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Genm_Evaluador_Pve.Add(o_Genm_Evaluador_Pve);
                    }

                    cn.Close();

                    return l_Genm_Evaluador_Pve;
                }
            }
        }

        public T_GENM_EVALUADOR_PVE prd_Get_Evaluador_Pve(string XID_EVALUADOR_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_EXAMEN_PVE.PRD_GET_EVALUADOR_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluador_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EVALUADOR_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evaluador_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_EVALUADOR_PVE o_Genm_Evaluador_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Evaluador_Pve = new T_GENM_EVALUADOR_PVE();
                        o_Genm_Evaluador_Pve.XID_EVALUADOR_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUADOR_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluador_Pve.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluador_Pve.ID_TIPO_EVALUADOR_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_EVALUADOR_PVE"]);
                        o_Genm_Evaluador_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Evaluador_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Evaluador_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Evaluador_Pve.DESC_TIPO_EVALUADOR_PVE = DataUtil.ObjectToString(dr["DESC_TIPO_EVALUADOR_PVE"]);
                        o_Genm_Evaluador_Pve.NRO_INTENTO = DataUtil.ObjectToInt(dr["NRO_INTENTO"]);
                        o_Genm_Evaluador_Pve.FLG_BLOQUEADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_BLOQUEADO"]));
                        o_Genm_Evaluador_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Evaluador_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Evaluador_Pve(T_GENM_EVALUADOR_PVE o_Genm_Evaluador_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_EXAMEN_PVE.PRD_INSERT_EVALUADOR_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Evaluador_Pve.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Evaluador_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Evaluador_Pve.ID_TIPO_EVALUADOR_PVE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Evaluador_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Evaluador_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Evaluador_Pve(T_GENM_EVALUADOR_PVE o_Genm_Evaluador_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_EXAMEN_PVE.PRD_UPDATE_EVALUADOR_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Evaluador_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Evaluador_Pve.XID_EVALUADOR_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Evaluador_Pve.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Evaluador_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Evaluador_Pve.ID_TIPO_EVALUADOR_PVE;
                    cmd.Parameters.Add("In_Flg_Bloqueado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Evaluador_Pve.FLG_BLOQUEADO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Evaluador_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Evaluador_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Evaluador_Pve.FEC_ACT;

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

        public List<T_GENM_EVALUADOR_PVE> prd_Select_Evaluador_Pve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_EXAMEN_PVE.PRD_SELECT_EVALUADOR_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Evaluador_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUADOR_PVE> l_Genm_Evaluador_Pve = new List<T_GENM_EVALUADOR_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EVALUADOR_PVE o_Genm_Evaluador_Pve = new T_GENM_EVALUADOR_PVE();
                        o_Genm_Evaluador_Pve.XID_EVALUADOR_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUADOR_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluador_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        l_Genm_Evaluador_Pve.Add(o_Genm_Evaluador_Pve);
                    }

                    cn.Close();

                    return l_Genm_Evaluador_Pve;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_Select_Trabajador(string NOMBRE_COMPLETO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_SELECT_TRABAJADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> l_Genm_Trabajador = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR o_Genm_Trabajador = new T_GENM_TRABAJADOR();
                        o_Genm_Trabajador.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Trabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Trabajador.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Trabajador.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        l_Genm_Trabajador.Add(o_Genm_Trabajador);
                    }

                    cn.Close();

                    return l_Genm_Trabajador;
                }
            }
        }

        public T_GENM_EVALUADOR_PVE prd_Get_Evaluador_Pve_Por_User(string XID_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_EXAMEN_PVE.PRD_GET_EVALUADOR_PVE_X_USER", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_USUARIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evaluador_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_EVALUADOR_PVE o_Genm_Evaluador_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Evaluador_Pve = new T_GENM_EVALUADOR_PVE();
                        o_Genm_Evaluador_Pve.XID_EVALUADOR_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUADOR_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluador_Pve.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Evaluador_Pve.ID_TIPO_EVALUADOR_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_EVALUADOR_PVE"]);
                        o_Genm_Evaluador_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Evaluador_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Evaluador_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Evaluador_Pve.DESC_TIPO_EVALUADOR_PVE = DataUtil.ObjectToString(dr["DESC_TIPO_EVALUADOR_PVE"]);
                        o_Genm_Evaluador_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Evaluador_Pve;
                }
            }
        }
    }
}
