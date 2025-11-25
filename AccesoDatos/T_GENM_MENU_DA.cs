using AccesoDatos.Base;
using Entidades;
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
    public class T_GENM_MENU_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_MENU> prd_lista_menu()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_lista_menu", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Menu", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MENU> l_T_GENM_MENU = new List<T_GENM_MENU>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTableReader reader = ds.Tables[0].CreateDataReader();

                    while (reader.Read())
                    {
                        T_GENM_MENU o_TGENM_MENU = new T_GENM_MENU(reader);
                        o_TGENM_MENU.XMENU = CShrapEncryption.EncryptString(o_TGENM_MENU.ID_MENU.ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MENU.XMENU_ORIGEN = CShrapEncryption.EncryptString(o_TGENM_MENU.ID_MENU_ORIGEN.ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_GENM_MENU.Add(o_TGENM_MENU);
                    }

                    cn.Close();
                    return l_T_GENM_MENU;
                }
            }
        }

        public List<T_GENM_MENU> prd_lista_menu2(string Perfil)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_lista_menu2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Perfil, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Menu", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MENU> l_T_GENM_MENU = new List<T_GENM_MENU>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTableReader reader = ds.Tables[0].CreateDataReader();

                    while (reader.Read())
                    {
                        T_GENM_MENU o_TGENM_MENU = new T_GENM_MENU(reader);
                        o_TGENM_MENU.XMENU = CShrapEncryption.EncryptString(o_TGENM_MENU.ID_MENU.ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MENU.XMENU_ORIGEN = CShrapEncryption.EncryptString(o_TGENM_MENU.ID_MENU_ORIGEN.ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_GENM_MENU.Add(o_TGENM_MENU);
                    }

                    cn.Close();
                    return l_T_GENM_MENU;
                }
            }
        }

        public bool prd_ActualizarMovimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO,
            string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA, string IN_COD_USUARIO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_ActualizarMovimiento_menu", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_ID_MENU_ORIGEN", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(IN_ID_MENU_ORIGEN,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("IN_ID_MENU_DESTINO", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(IN_ID_MENU_DESTINO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("IN_MODO", OracleDbType.Varchar2, ParameterDirection.Input).Value = IN_MODO;
                    cmd.Parameters.Add("IN_ID_USUARIO", OracleDbType.Int32, ParameterDirection.Input).Value = IN_ID_USUARIO;
                    cmd.Parameters.Add("IN_FECHA", OracleDbType.Date, ParameterDirection.Input).Value = IN_FECHA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    return true;
                }
            }
        }

        public T_GENM_MENU prd_detalle_menu(string XMENU)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_menu", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Menu", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XMENU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Menu", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTableReader reader = ds.Tables[0].CreateDataReader();
                    T_GENM_MENU o_TGENM_MENU = new T_GENM_MENU();

                    while (reader.Read())
                    {
                        o_TGENM_MENU = new T_GENM_MENU(reader);
                        o_TGENM_MENU.XMENU = CShrapEncryption.EncryptString(o_TGENM_MENU.ID_MENU.ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MENU.XMENU_ORIGEN = CShrapEncryption.EncryptString(o_TGENM_MENU.ID_MENU_ORIGEN.ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MENU.ID_MENU = 0;
                        o_TGENM_MENU.ID_MENU_ORIGEN = 0;
                    }

                    cn.Close();
                    return o_TGENM_MENU;
                }
            }
        }

        public bool prd_inserta_menu(T_GENM_MENU o_Genm_Menu)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_menu", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.DESCRIPCION;
                    cmd.Parameters.Add("In_Url", OracleDbType.Char, ParameterDirection.Input).Value = o_Genm_Menu.URL;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Menu.ORDEN;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Menu.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Menu.FEC_REG;
                    cmd.Parameters.Add("In_Ruta_Menu", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.RUTA_MENU.ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Menu.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Externo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Menu.FLG_EXTERNO).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    return true;
                }
            }
        }

        public bool prd_actualiza_menu(T_GENM_MENU o_Genm_Menu)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_menu", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Menu", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Menu.XMENU,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.DESCRIPCION;
                    cmd.Parameters.Add("In_Url", OracleDbType.Char, ParameterDirection.Input).Value = o_Genm_Menu.URL;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Char, ParameterDirection.Input).Value = o_Genm_Menu.ORDEN;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Menu.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Menu.FEC_REG;
                    cmd.Parameters.Add("In_Ruta_Menu", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Menu.RUTA_MENU.ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Menu.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Externo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Menu.FLG_EXTERNO).ToString();
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    return true;
                }
            }
        }

        public List<T_GENM_MENU> prd_lista_menuE(string Perfil)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_lista_menuE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Perfil, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Menu", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MENU> l_T_GENM_MENU = new List<T_GENM_MENU>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTableReader reader = ds.Tables[0].CreateDataReader();

                    while (reader.Read())
                    {
                        T_GENM_MENU o_TGENM_MENU = new T_GENM_MENU(reader);
                        o_TGENM_MENU.XMENU = CShrapEncryption.EncryptString(o_TGENM_MENU.ID_MENU.ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_MENU.XMENU_ORIGEN = CShrapEncryption.EncryptString(o_TGENM_MENU.ID_MENU_ORIGEN.ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_GENM_MENU.Add(o_TGENM_MENU);
                    }

                    cn.Close();
                    return l_T_GENM_MENU;
                }
            }
        }
    }
}
