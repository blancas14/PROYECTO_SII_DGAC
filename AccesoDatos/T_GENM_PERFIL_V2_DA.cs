using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PERFIL_V2_DA : BaseConexion
    {
        public List<T_GENM_PERFIL> prd_Search_Perfil(T_GENM_PERFIL p_Genm_Perfil, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_SEARCH_PERFIL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Perfil.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Perfil.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Perfil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERFIL> l_Genm_Perfil = new List<T_GENM_PERFIL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERFIL o_Genm_Perfil = new T_GENM_PERFIL();
                        o_Genm_Perfil.XID_PERFIL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERFIL"]), VariablesWeb.AuthKey);
                        o_Genm_Perfil.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Perfil.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Perfil.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Genm_Perfil.Add(o_Genm_Perfil);
                    }

                    cn.Close();

                    return l_Genm_Perfil;
                }
            }
        }

        public T_GENM_PERFIL prd_Get_Perfil(string XID_PERFIL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_GET_PERFIL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERFIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Perfil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERFIL o_Genm_Perfil = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Perfil = new T_GENM_PERFIL();
                        o_Genm_Perfil.XID_PERFIL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERFIL"]), VariablesWeb.AuthKey);
                        o_Genm_Perfil.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Perfil.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Perfil;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Perfil(T_GENM_PERFIL o_Genm_Perfil)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_INSERT_PERFIL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Perfil.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Xml_Menu", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Perfil.XIDS_MENU, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Perfil_Url", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Perfil.List_Perfil_Url, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Perfil.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Perfil.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Perfil(T_GENM_PERFIL o_Genm_Perfil)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_UPDATE_PERFIL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Perfil.XID_PERFIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Perfil.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Xml_Menu", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Perfil.XIDS_MENU, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Perfil_Url", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Perfil.List_Perfil_Url, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Perfil.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Perfil.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Perfil.FEC_ACT;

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

        public List<T_GENM_MENU> prd_Select_Menu(string XID_PERFIL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_SELECT_MENU_PERFIL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_PERFIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Menu", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MENU> l_Genm_Menu = new List<T_GENM_MENU>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MENU o_Genm_Menu = new T_GENM_MENU();
                        o_Genm_Menu.XID_MENU = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MENU"]), VariablesWeb.AuthKey);
                        o_Genm_Menu.XID_MENU_ORIGEN = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_MENU_ORIGEN"]), VariablesWeb.AuthKey);
                        o_Genm_Menu.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Menu.ORDEN = DataUtil.ObjectToInt(dr["ORDEN"]);
                        o_Genm_Menu.URL = DataUtil.ObjectToString(dr["URL"]);
                        o_Genm_Menu.RUTA_MENU = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Menu.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Menu.id = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MENU"]), VariablesWeb.AuthKey);
                        o_Genm_Menu.parentId = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_MENU_ORIGEN"]), VariablesWeb.AuthKey);
                        o_Genm_Menu.text = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Menu.hasChildren = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_PARENT_MENU"]));
                        o_Genm_Menu.@checked = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_CHECKED"]));
                        l_Genm_Menu.Add(o_Genm_Menu);
                    }

                    cn.Close();

                    return l_Genm_Menu;
                }
            }
        }

        public List<T_GEND_PERFIL_URL> prd_Select_Perfil_Url(string XID_PERFIL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_SELECT_PERFIL_URL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_PERFIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Perfil_Url", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PERFIL_URL> l_Gend_Perfil_Url = new List<T_GEND_PERFIL_URL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PERFIL_URL o_Gend_Perfil_Url = new T_GEND_PERFIL_URL();
                        o_Gend_Perfil_Url.XID_PERFIL_URL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERFIL_URL"]), VariablesWeb.AuthKey);
                        o_Gend_Perfil_Url.XID_PERFIL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERFIL"]), VariablesWeb.AuthKey);
                        o_Gend_Perfil_Url.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Perfil_Url.CONTROLADOR = DataUtil.ObjectToString(dr["CONTROLADOR"]);
                        o_Gend_Perfil_Url.VISTA = DataUtil.ObjectToString(dr["VISTA"]);
                        o_Gend_Perfil_Url.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Perfil_Url.Add(o_Gend_Perfil_Url);
                    }

                    cn.Close();

                    return l_Gend_Perfil_Url;
                }
            }
        }
    }
}
