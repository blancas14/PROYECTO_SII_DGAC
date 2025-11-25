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
    public class T_GEND_CATEGORIA_TEMA_RPAS_DA : BaseConexion
    {
        public List<T_GEND_CATEGORIA_TEMA_RPAS> prd_Search_Categoria_Tema_RPAS(T_GEND_CATEGORIA_TEMA_RPAS p_Gend_Categoria_Tema_RPAS, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_RPAS_PVE.PRD_SEARCH_CATEGORIA_TEMA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria_RPAS_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Categoria_Tema_RPAS.XID_CATEGORIA_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tema_RPAS_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Categoria_Tema_RPAS.XID_TEMA_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Gend_Categoria_Tema_RPAS.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Categoria_Tema_RPAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CATEGORIA_TEMA_RPAS> l_Gend_Categoria_Tema_RPAS = new List<T_GEND_CATEGORIA_TEMA_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CATEGORIA_TEMA_RPAS o_Gend_Categoria_Tema_RPAS = new T_GEND_CATEGORIA_TEMA_RPAS();
                        o_Gend_Categoria_Tema_RPAS.XID_CATEGORIA_TEMA_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_TEMA_RPAS"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema_RPAS.XID_CATEGORIA_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema_RPAS.XID_TEMA_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TEMA_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema_RPAS.CNT_PREGUNTA_CAT_TEMA = DataUtil.ObjectToInt(dr["CNT_PREGUNTA_CAT_TEMA"]);
                        o_Gend_Categoria_Tema_RPAS.DESC_CATEGORIA_RPAS_PVE = DataUtil.ObjectToString(dr["DESC_CATEGORIA_RPAS_PVE"]);
                        o_Gend_Categoria_Tema_RPAS.DESC_TEMA_RPAS_PVE = DataUtil.ObjectToString(dr["DESC_TEMA_RPAS_PVE"]);
                        o_Gend_Categoria_Tema_RPAS.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Categoria_Tema_RPAS.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[6].Value));
                        l_Gend_Categoria_Tema_RPAS.Add(o_Gend_Categoria_Tema_RPAS);
                    }

                    cn.Close();

                    return l_Gend_Categoria_Tema_RPAS;
                }
            }
        }

        public T_GEND_CATEGORIA_TEMA_RPAS prd_Get_Categoria_Tema_RPAS(string XID_CATEGORIA_TEMA_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_RPAS_PVE.PRD_GET_CATEGORIA_TEMA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria_Tema_RPAS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CATEGORIA_TEMA_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Categoria_Tema_RPAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_CATEGORIA_TEMA_RPAS o_Gend_Categoria_Tema_RPAS = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Categoria_Tema_RPAS = new T_GEND_CATEGORIA_TEMA_RPAS();
                        o_Gend_Categoria_Tema_RPAS.XID_CATEGORIA_TEMA_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_TEMA_RPAS"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema_RPAS.XID_CATEGORIA_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema_RPAS.XID_TEMA_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TEMA_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema_RPAS.CNT_PREGUNTA_CAT_TEMA = DataUtil.ObjectToInt(dr["CNT_PREGUNTA_CAT_TEMA"]);
                        o_Gend_Categoria_Tema_RPAS.DESC_CATEGORIA_RPAS_PVE = DataUtil.ObjectToString(dr["DESC_CATEGORIA_RPAS_PVE"]);
                        o_Gend_Categoria_Tema_RPAS.DESC_TEMA_RPAS_PVE = DataUtil.ObjectToString(dr["DESC_TEMA_RPAS_PVE"]);
                        o_Gend_Categoria_Tema_RPAS.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Categoria_Tema_RPAS;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Categoria_Tema_RPAS(T_GEND_CATEGORIA_TEMA_RPAS o_Gend_Categoria_Tema_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_RPAS_PVE.PRD_INSERT_CATEGORIA_TEMA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Categoria_RPAS_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema_RPAS.XID_CATEGORIA_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tema_RPAS_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema_RPAS.XID_TEMA_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Cnt_Pregunta_Cat_Tema", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Tema_RPAS.CNT_PREGUNTA_CAT_TEMA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Tema_RPAS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Categoria_Tema_RPAS.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Categoria_Tema_RPAS(T_GEND_CATEGORIA_TEMA_RPAS o_Gend_Categoria_Tema_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_RPAS_PVE.PRD_UPDATE_CATEGORIA_TEMA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Categoria_Tema_RPAS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema_RPAS.XID_CATEGORIA_TEMA_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria_RPAS_pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema_RPAS.XID_CATEGORIA_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tema_RPAS_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema_RPAS.XID_TEMA_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Cnt_Pregunta_Cat_Tema", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Tema_RPAS.CNT_PREGUNTA_CAT_TEMA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Categoria_Tema_RPAS.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Tema_RPAS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Categoria_Tema_RPAS.FEC_ACT;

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

        public List<T_MAE_TEMA_RPAS_PVE> prd_Select_Categoria_Tema_RPAS_Disponible(string XID_CATEGORIA_RPAS_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_RPAS_PVE.PRD_SEL_CAT_TEM_RPAS_DISPONI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria_RPAS_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CATEGORIA_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tema_RPAS_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TEMA_RPAS_PVE> l_Genm_Tema_RPAS_Pve = new List<T_MAE_TEMA_RPAS_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TEMA_RPAS_PVE o_Genm_Tema_RPAS_Pve = new T_MAE_TEMA_RPAS_PVE();
                        o_Genm_Tema_RPAS_Pve.XID_TEMA_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TEMA_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Tema_RPAS_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Genm_Tema_RPAS_Pve.Add(o_Genm_Tema_RPAS_Pve);
                    }

                    cn.Close();

                    return l_Genm_Tema_RPAS_Pve;
                }
            }
        }
    }
}
