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
    public class T_GENM_MENU_V2_DA : BaseConexion
    {
        public List<T_GENM_MENU> prd_Search_Menu(T_GENM_MENU p_Genm_Menu)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_SEARCH_MENU", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Menu.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Menu.FLG_ESTADO);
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
                        o_Genm_Menu.isDisabled = !DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Menu.title = DataUtil.ObjectToString(dr["RUTA_MENU"]);
                        l_Genm_Menu.Add(o_Genm_Menu);
                    }

                    cn.Close();

                    return l_Genm_Menu;
                }
            }
        }

        public T_GENM_MENU prd_Get_Menu(string XID_MENU)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_GET_MENU", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Menu", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_MENU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Menu", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_MENU o_Genm_Menu = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Menu = new T_GENM_MENU();
                        o_Genm_Menu.XID_MENU = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MENU"]), VariablesWeb.AuthKey);
                        o_Genm_Menu.XID_MENU_ORIGEN = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_MENU_ORIGEN"]), VariablesWeb.AuthKey);
                        o_Genm_Menu.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Menu.ORDEN = DataUtil.ObjectToInt(dr["ORDEN"]);
                        o_Genm_Menu.URL = DataUtil.ObjectToString(dr["URL"]);
                        o_Genm_Menu.RUTA_MENU = DataUtil.ObjectToString(dr["URL"]);
                        o_Genm_Menu.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Menu;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Menu(T_GENM_MENU o_Genm_Menu)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_INSERT_MENU", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Menu_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptStringReturnNull(o_Genm_Menu.XID_MENU_ORIGEN, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.DESCRIPCION;
                    cmd.Parameters.Add("In_Url", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.URL;
                    cmd.Parameters.Add("In_Flg_Externo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Menu.FLG_EXTERNO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Menu.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Menu.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Menu(T_GENM_MENU o_Genm_Menu)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_UPDATE_MENU", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Menu", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Menu.XID_MENU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Menu_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptStringReturnNull(o_Genm_Menu.XID_MENU_ORIGEN, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.DESCRIPCION;
                    cmd.Parameters.Add("In_Url", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.URL;
                    cmd.Parameters.Add("In_Flg_Externo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Menu.FLG_EXTERNO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Menu.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Menu.FEC_ACT;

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

        public Dictionary<string, object> prd_Move_Menu(T_GENM_MENU o_Genm_Menu)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_V2.PRD_MOVE_MENU", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Menu_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptStringReturnNull(o_Genm_Menu.XID_MENU_ORIGEN, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Menu_Origen", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Menu.XIDS_MENU_ORIGEN, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Menu_Destino", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Menu.XIDS_MENU_DESTINO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_DropPosition", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Menu.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Menu.FEC_ACT;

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
    }
}
