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
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_GEND_CATEGORIA_TEMA_DA : BaseConexion
    {
        public List<T_GEND_CATEGORIA_TEMA> prd_Search_Categoria_Tema(T_GEND_CATEGORIA_TEMA p_Gend_Categoria_Tema, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_PVE.PRD_SEARCH_CATEGORIA_TEMA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Categoria_Tema.XID_CATEGORIA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tema_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Categoria_Tema.XID_TEMA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Gend_Categoria_Tema.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Categoria_Tema", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CATEGORIA_TEMA> l_Gend_Categoria_Tema = new List<T_GEND_CATEGORIA_TEMA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema = new T_GEND_CATEGORIA_TEMA();
                        o_Gend_Categoria_Tema.XID_CATEGORIA_TEMA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_TEMA"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema.XID_CATEGORIA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema.XID_TEMA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TEMA_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema.NRO_PREGUNTA_CATEGORIA_TEMA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA_CATEGORIA_TEMA"]);
                        o_Gend_Categoria_Tema.COD_CATEGORIA = DataUtil.ObjectToString(dr["COD_CATEGORIA"]);
                        o_Gend_Categoria_Tema.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                        o_Gend_Categoria_Tema.NRO_PREGUNTA_CATEGORIA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA_CATEGORIA"]);
                        o_Gend_Categoria_Tema.COD_TEMA = DataUtil.ObjectToString(dr["COD_TEMA"]);
                        o_Gend_Categoria_Tema.DESC_TEMA = DataUtil.ObjectToString(dr["DESC_TEMA"]);
                        o_Gend_Categoria_Tema.NRO_PREGUNTA_TEMA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA_TEMA"]);
                        o_Gend_Categoria_Tema.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Gend_Categoria_Tema.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[6].Value));
                        l_Gend_Categoria_Tema.Add(o_Gend_Categoria_Tema);
                    }

                    cn.Close();

                    return l_Gend_Categoria_Tema;
                }
            }
        }

        public T_GEND_CATEGORIA_TEMA prd_Get_Categoria_Tema(string XID_CATEGORIA_TEMA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_PVE.PRD_GET_CATEGORIA_TEMA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria_Tema", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CATEGORIA_TEMA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Categoria_Tema", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Categoria_Tema = new T_GEND_CATEGORIA_TEMA();
                        o_Gend_Categoria_Tema.XID_CATEGORIA_TEMA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_TEMA"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema.XID_CATEGORIA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema.XID_TEMA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TEMA_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Categoria_Tema.NRO_PREGUNTA_CATEGORIA_TEMA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA_CATEGORIA_TEMA"]);
                        o_Gend_Categoria_Tema.DESC_CATEGORIA = DataUtil.ObjectToString(dr["DESC_CATEGORIA"]);
                        o_Gend_Categoria_Tema.NRO_PREGUNTA_CATEGORIA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA_CATEGORIA"]);
                        o_Gend_Categoria_Tema.DESC_TEMA = DataUtil.ObjectToString(dr["DESC_TEMA"]);
                        o_Gend_Categoria_Tema.NRO_PREGUNTA_TEMA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA_TEMA"]);
                        o_Gend_Categoria_Tema.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Categoria_Tema;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Categoria_Tema(T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_PVE.PRD_INSERT_CATEGORIA_TEMA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Categoria_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema.XID_CATEGORIA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tema_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema.XID_TEMA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nro_Pregunta_Categoria_Tema", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Tema.NRO_PREGUNTA_CATEGORIA_TEMA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Tema.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Categoria_Tema.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Categoria_Tema(T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_PVE.PRD_UPDATE_CATEGORIA_TEMA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Categoria_Tema", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema.XID_CATEGORIA_TEMA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Categoria_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema.XID_CATEGORIA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tema_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema.XID_TEMA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nro_Pregunta_Categoria_Tema", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Tema.NRO_PREGUNTA_CATEGORIA_TEMA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Categoria_Tema.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Tema.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Categoria_Tema.FEC_ACT;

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

        public Dictionary<string, object> prd_Delete_Categoria_Tema(T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_PVE.PRD_DELETE_CATEGORIA_TEMA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Categoria_Tema", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Categoria_Tema.XID_CATEGORIA_TEMA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Categoria_Tema.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Categoria_Tema.FEC_ACT;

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

        public List<T_MAE_TEMA_PVE> prd_Select_Categoria_Tema_Disponible(string XID_CATEGORIA_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_PVE.PRD_SELECT_CAT_TEM_DISPONIBLE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CATEGORIA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tema_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TEMA_PVE> l_Genm_Tema_Pve = new List<T_MAE_TEMA_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TEMA_PVE o_Genm_Tema_Pve = new T_MAE_TEMA_PVE();
                        o_Genm_Tema_Pve.XID_TEMA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TEMA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Tema_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Genm_Tema_Pve.Add(o_Genm_Tema_Pve);
                    }

                    cn.Close();

                    return l_Genm_Tema_Pve;
                }
            }
        }
    }
}
