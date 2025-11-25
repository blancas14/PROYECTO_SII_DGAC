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
    public partial class T_GENM_CONTENIDO_LISTA_PS_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_contenido(T_GENM_CONTENIDO_LISTA_PS o_TGENM_CONTENIDO_LISTA_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_contenido", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Lista_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_LISTA_PS.XID_LISTA_PRUEBA_SEGURIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Referencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_CONTENIDO_LISTA_PS.REFERENCIA);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Clob, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_PS.DESCRIPCION;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_PS.ORDEN;
                    cmd.Parameters.Add("In_Contenido_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_PS.ID_CONTENIDO_ORIGEN;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_PS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_PS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Tipo_Contenido_PS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_CONTENIDO_LISTA_PS.ID_TIPO_CONTENIDO_PS);
                    cmd.Parameters.Add("In_Id_Factor_PS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_CONTENIDO_LISTA_PS.ID_FACTOR_PS);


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

        public Dictionary<string, object> prd_update_contenido(T_GENM_CONTENIDO_LISTA_PS o_TGENM_CONTENIDO_LISTA_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_update_contenido", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Contenido_Lista_PS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_LISTA_PS.XID_CONTENIDO_LISTA_PS, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Referencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_CONTENIDO_LISTA_PS.REFERENCIA);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Clob, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_PS.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_LISTA_PS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_PS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_PS.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Tipo_Contenido_PS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_CONTENIDO_LISTA_PS.ID_TIPO_CONTENIDO_PS);
                    cmd.Parameters.Add("In_Id_Factor_PS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_TGENM_CONTENIDO_LISTA_PS.ID_FACTOR_PS);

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
        public List<T_GENM_CONTENIDO_LISTA_PS> prd_sel_contenido_lista_ps(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_sel_contenido_lista_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_CONTENIDO_LISTA_PS> l_T_GENM_CONTENIDO_LISTA_PS = new List<T_GENM_CONTENIDO_LISTA_PS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTENIDO_LISTA_PS o_Contenido_Lista_PS = new T_GENM_CONTENIDO_LISTA_PS();
                        o_Contenido_Lista_PS.XID_CONTENIDO_LISTA_PS = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_LISTA_PS"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Lista_PS.XID_LISTA_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_LISTA_PRUEBA_SEGURIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Lista_PS.ID_CONTENIDO_LISTA_PS = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_PS"]);
                        o_Contenido_Lista_PS.ID_LISTA_PRUEBA_SEGURIDAD = Convert.ToInt32(dr["ID_LISTA_PRUEBA_SEGURIDAD"]);
                        o_Contenido_Lista_PS.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString());
                        o_Contenido_Lista_PS.ID_CONTENIDO_ORIGEN = Convert.ToInt32(dr["ID_CONTENIDO_ORIGEN"]);
                        o_Contenido_Lista_PS.REFERENCIA = Regex.Replace(dr["REFERENCIA"].ToString(), @"<[^>]*>", String.Empty);
                        o_Contenido_Lista_PS.DESCRIPCION = Regex.Replace(dr["DESCRIPCION"].ToString(), @"<[^>]*>", String.Empty);                                                
                        o_Contenido_Lista_PS.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Contenido_Lista_PS.ID_FACTOR_PS = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_ORIGEN"]);
                        o_Contenido_Lista_PS.DESC_FACTOR = DataUtil.ObjectToStringTryParse(dr["DESC_FACTOR"]);
                        l_T_GENM_CONTENIDO_LISTA_PS.Add(o_Contenido_Lista_PS);
                    }

                    cn.Close();
                    return l_T_GENM_CONTENIDO_LISTA_PS;

                }
            }
        }

        public bool prd_actualizar_movimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO, string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA, string IN_COD_USUARIO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_actualizar_movimiento_menu", cn))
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
        public T_GENM_CONTENIDO_LISTA_PS prd_get_contenido_lista_ps(T_GENM_CONTENIDO_LISTA_PS o_TGENM_CONTENIDO_LISTA_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_get_contenido_lista_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contenido_Lista_PS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_LISTA_PS.XID_CONTENIDO_LISTA_PS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CONTENIDO_LISTA_PS o_Contenido_Lista_PS = new T_GENM_CONTENIDO_LISTA_PS(); ;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Contenido_Lista_PS.XID_CONTENIDO_LISTA_PS = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_LISTA_PS"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Lista_PS.XID_LISTA_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_LISTA_PRUEBA_SEGURIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Lista_PS.ID_CONTENIDO_LISTA_PS = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_PS"]);
                        o_Contenido_Lista_PS.ID_LISTA_PRUEBA_SEGURIDAD = Convert.ToInt32(dr["ID_LISTA_PRUEBA_SEGURIDAD"]);
                        o_Contenido_Lista_PS.REFERENCIA = dr["REFERENCIA"].ToString();
                        o_Contenido_Lista_PS.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Contenido_Lista_PS.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Contenido_Lista_PS.ID_FACTOR_PS = DataUtil.ObjectToIntTryParse(dr["ID_FACTOR_PS"]);
                        o_Contenido_Lista_PS.ID_TIPO_CONTENIDO_PS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CONTENIDO_PS"]);
                    }

                    cn.Close();
                    return o_Contenido_Lista_PS;

                }
            }
        }

    }
}
