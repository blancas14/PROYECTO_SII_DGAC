using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_CONTENIDO_FORMATO_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_contenido(T_GENM_CONTENIDO_FORMATO o_TGENM_CONTENIDO_FORMATO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_inserta_contenido", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_FORMATO.XID_FORMATO_AMBIENTAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Clob, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_FORMATO.DESCRIPCION;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_FORMATO.ORDEN;
                    cmd.Parameters.Add("In_Contenido_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_FORMATO.ID_CONTENIDO_ORIGEN;
                    cmd.Parameters.Add("In_Flg_Cabecera", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_FORMATO.FLG_CABECERA).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_FORMATO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_FORMATO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_FORMATO.FEC_REG;
                    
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

        public Dictionary<string, object> prd_actualiza_contenido(T_GENM_CONTENIDO_FORMATO o_TGENM_CONTENIDO_FORMATO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_actualiza_contenido", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Contenido_Formato", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_FORMATO.XID_CONTENIDO_FORMATO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_FORMATO.XID_FORMATO_AMBIENTAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Clob, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_FORMATO.DESCRIPCION;                    
                    cmd.Parameters.Add("In_Flg_Cabecera", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_FORMATO.FLG_CABECERA).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_FORMATO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_FORMATO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_FORMATO.FEC_REG;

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
        public T_GENM_CONTENIDO_FORMATO prd_get_contenido_formato(T_GENM_CONTENIDO_FORMATO o_TGENM_CONTENIDO_FORMATO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_get_contenido_formato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contenido_Formato", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_FORMATO.XID_CONTENIDO_FORMATO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CONTENIDO_FORMATO o_Contenido_Formato = new T_GENM_CONTENIDO_FORMATO(); ;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Contenido_Formato.XID_CONTENIDO_FORMATO = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_FORMATO"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Formato.XID_FORMATO_AMBIENTAL = CShrapEncryption.EncryptString(dr["ID_FORMATO_AMBIENTAL"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Formato.ID_CONTENIDO_FORMATO = Convert.ToInt32(dr["ID_CONTENIDO_FORMATO"]);
                        o_Contenido_Formato.ID_FORMATO_AMBIENTAL = Convert.ToInt32(dr["ID_FORMATO_AMBIENTAL"]);
                        o_Contenido_Formato.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Contenido_Formato.FLG_CABECERA = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CABECERA"]));                        
                        o_Contenido_Formato.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));                        
                    }

                    cn.Close();
                    return o_Contenido_Formato;

                }
            }
        }
        public List<T_GENM_CONTENIDO_FORMATO> prd_sel_contenido_formato(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_sel_contenido_formato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_CONTENIDO_FORMATO> l_T_GENM_CONTENIDO_FORMATO = new List<T_GENM_CONTENIDO_FORMATO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTENIDO_FORMATO o_Contenido_Formato = new T_GENM_CONTENIDO_FORMATO();
                        o_Contenido_Formato.XID_CONTENIDO_FORMATO = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_FORMATO"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Formato.XID_FORMATO_AMBIENTAL = CShrapEncryption.EncryptString(dr["ID_FORMATO_AMBIENTAL"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Formato.ID_CONTENIDO_FORMATO = Convert.ToInt32(dr["ID_CONTENIDO_FORMATO"]);
                        o_Contenido_Formato.ID_FORMATO_AMBIENTAL = Convert.ToInt32(dr["ID_FORMATO_AMBIENTAL"]);
                        o_Contenido_Formato.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString());
                        o_Contenido_Formato.ID_CONTENIDO_ORIGEN = Convert.ToInt32(dr["ID_CONTENIDO_ORIGEN"]);                        
                        o_Contenido_Formato.DESCRIPCION = Regex.Replace(dr["DESCRIPCION"].ToString(), @"<[^>]*>", String.Empty);
                        o_Contenido_Formato.FLG_CABECERA = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CABECERA"]));                        
                        o_Contenido_Formato.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        l_T_GENM_CONTENIDO_FORMATO.Add(o_Contenido_Formato);
                    }

                    cn.Close();
                    return l_T_GENM_CONTENIDO_FORMATO;

                }
            }
        }

        public bool prd_actualizar_movimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO, string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA, string IN_COD_USUARIO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_actualizar_movimiento_menu", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_ID_MENU_ORIGEN", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(IN_ID_MENU_ORIGEN, VariablesWeb.AuthKey);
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

    }
}
