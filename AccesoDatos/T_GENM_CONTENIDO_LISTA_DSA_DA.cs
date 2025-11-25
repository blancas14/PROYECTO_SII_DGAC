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
    public class T_GENM_CONTENIDO_LISTA_DSA_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_contenido(T_GENM_CONTENIDO_LISTA_DSA o_TGENM_CONTENIDO_LISTA_DSA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_contenido", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_LISTA_DSA.XID_LISTA_VERIFICACION_DSA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Referencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_CONTENIDO_LISTA_DSA.REFERENCIA);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Clob, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_DSA.DESCRIPCION;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_DSA.ORDEN;
                    cmd.Parameters.Add("In_Contenido_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_DSA.ID_CONTENIDO_ORIGEN;
                    cmd.Parameters.Add("In_Flg_Titulo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_LISTA_DSA.FLG_TITULO).ToString();
                    cmd.Parameters.Add("In_Flg_Ayuda", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_LISTA_DSA.FLG_AYUDA).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Rap_Lista_DSA", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_DSA.XID_RAP_LISTA_DSA == null ? null : CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_LISTA_DSA.XID_RAP_LISTA_DSA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Orientacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_LISTA_DSA.FLG_ORIENTACION).ToString();
                    cmd.Parameters.Add("In_Peso_SMS", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_CONTENIDO_LISTA_DSA.PESO);
                    cmd.Parameters.Add("In_Indice", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_CONTENIDO_LISTA_DSA.INDICE);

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

        public Dictionary<string, object> prd_actualiza_contenido(T_GENM_CONTENIDO_LISTA_DSA o_TGENM_CONTENIDO_LISTA_DSA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_actualiza_contenido", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_LISTA_DSA.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_LISTA_DSA.XID_LISTA_VERIFICACION_DSA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Referencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_CONTENIDO_LISTA_DSA.REFERENCIA);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Clob, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_DSA.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Titulo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_LISTA_DSA.FLG_TITULO).ToString();
                    cmd.Parameters.Add("In_Flg_Ayuda", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_LISTA_DSA.FLG_AYUDA).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_DSA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_DSA.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Rap_Lista_DSA", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CONTENIDO_LISTA_DSA.XID_RAP_LISTA_DSA == null ? null : CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_LISTA_DSA.XID_RAP_LISTA_DSA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Orientacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CONTENIDO_LISTA_DSA.FLG_ORIENTACION).ToString();
                    cmd.Parameters.Add("In_Peso_SMS", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_CONTENIDO_LISTA_DSA.PESO);
                    cmd.Parameters.Add("In_Indice", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_CONTENIDO_LISTA_DSA.INDICE);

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

        public T_GENM_CONTENIDO_LISTA_DSA prd_get_contenido_lista(T_GENM_CONTENIDO_LISTA_DSA o_TGENM_CONTENIDO_LISTA_DSA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_contenido_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_CONTENIDO_LISTA_DSA.XID_CONTENIDO_LISTA_DSA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CONTENIDO_LISTA_DSA o_Contenido_Lista = new T_GENM_CONTENIDO_LISTA_DSA(); ;
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {                        
                        o_Contenido_Lista.XID_CONTENIDO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Lista.XID_LISTA_VERIFICACION_DSA = CShrapEncryption.EncryptString(dr["ID_LISTA_VERIFICACION_DSA"].ToString(), VariablesWeb.AuthKey);                        
                        o_Contenido_Lista.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Contenido_Lista.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Contenido_Lista.REFERENCIA = dr["REFERENCIA"].ToString();
                        o_Contenido_Lista.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Contenido_Lista.FLG_TITULO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_TITULO"]));
                        o_Contenido_Lista.FLG_AYUDA = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_AYUDA"]));
                        o_Contenido_Lista.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Contenido_Lista.FLG_ORIENTACION = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ORIENTACION"]));
                        o_Contenido_Lista.XID_RAP_LISTA_DSA = DataUtil.ObjectToStringTryParse(dr["ID_RAP_LISTA_DSA"]) == String.Empty ? "" : CShrapEncryption.EncryptString(dr["ID_RAP_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Lista.PESO = DataUtil.ObjectToStringTryParse(dr["PESO_SMS"]);
                        o_Contenido_Lista.INDICE = DataUtil.ObjectToStringTryParse(dr["INDICE"]);
                    }

                    cn.Close();
                    return o_Contenido_Lista;

                }
            }
        }

        public List<T_GENM_CONTENIDO_LISTA_DSA> prd_sel_contenido_lista_veri(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_sel_contenido_lista_veri", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_CONTENIDO_LISTA_DSA> l_T_GENM_CONTENIDO_LISTA_DSA = new List<T_GENM_CONTENIDO_LISTA_DSA>(); 
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTENIDO_LISTA_DSA o_Contenido_Lista = new T_GENM_CONTENIDO_LISTA_DSA();
                        o_Contenido_Lista.XID_CONTENIDO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Lista.XID_LISTA_VERIFICACION_DSA = CShrapEncryption.EncryptString(dr["ID_LISTA_VERIFICACION_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Lista.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Contenido_Lista.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Contenido_Lista.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString());
                        o_Contenido_Lista.ID_CONTENIDO_ORIGEN = Convert.ToInt32(dr["ID_CONTENIDO_ORIGEN"]);
                        o_Contenido_Lista.REFERENCIA = (DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]).Trim().Equals(string.Empty)) ? Regex.Replace(dr["REFERENCIA"].ToString(), @"<[^>]*>", String.Empty) : DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]) + " - " + Regex.Replace(dr["REFERENCIA"].ToString(), @"<[^>]*>", String.Empty);
                        o_Contenido_Lista.DESCRIPCION = Regex.Replace(dr["DESCRIPCION"].ToString(), @"<[^>]*>", String.Empty);
                        o_Contenido_Lista.FLG_TITULO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_TITULO"]));
                        o_Contenido_Lista.FLG_AYUDA = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_AYUDA"]));
                        o_Contenido_Lista.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Contenido_Lista.CODIFICACION_PELIGRO = DataUtil.ObjectToStringTryParse(dr["CODIFICACION_PELIGRO"]);
                        o_Contenido_Lista.INDICE = DataUtil.ObjectToStringTryParse(dr["INDICE"]);
                        o_Contenido_Lista.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);

                        l_T_GENM_CONTENIDO_LISTA_DSA.Add(o_Contenido_Lista);
                    }

                    cn.Close();
                    return l_T_GENM_CONTENIDO_LISTA_DSA;

                }
            }
        }

        public bool prd_actualizar_movimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO,
            string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA, string IN_COD_USUARIO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_actualizar_movimiento_menu", cn))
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

        public List<T_GENM_CONTENIDO_LISTA_DSA> prd_recursividad_lista(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_recursividad_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_CONTENIDO_LISTA_DSA> l_T_GENM_CONTENIDO_LISTA_DSA = new List<T_GENM_CONTENIDO_LISTA_DSA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTENIDO_LISTA_DSA o_Contenido_Lista = new T_GENM_CONTENIDO_LISTA_DSA();
                        o_Contenido_Lista.XID_CONTENIDO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_Contenido_Lista.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Contenido_Lista.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString());
                        //o_Contenido_Lista.REFERENCIA = Regex.Replace(dr["REFERENCIA"].ToString(), @"<[^>]*>", String.Empty);
                        //o_Contenido_Lista.DESCRIPCION = Regex.Replace(dr["DESCRIPCION"].ToString(), @"<[^>]*>", String.Empty);
                        o_Contenido_Lista.REFERENCIA = dr["REFERENCIA"].ToString();
                        o_Contenido_Lista.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Contenido_Lista.POSICION = DataUtil.ObjectToInt32(dr["POSICION"].ToString());
                        o_Contenido_Lista.FLG_TITULO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_TITULO"]));
                        o_Contenido_Lista.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_Contenido_Lista.FLG_ORIENTACION = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ORIENTACION"]));
                        l_T_GENM_CONTENIDO_LISTA_DSA.Add(o_Contenido_Lista);
                    }

                    cn.Close();
                    return l_T_GENM_CONTENIDO_LISTA_DSA;

                }
            }
        }

        public List<T_GENM_CONTENIDO_LISTA_DSA> prd_get_subdimension_ide(int Id_Lista_Verificacion, int Id_Dimension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_subdimension_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Verificacion_DSA", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Lista_Verificacion);
                    cmd.Parameters.Add("In_Id_Dimension_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Dimension);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTENIDO_LISTA_DSA> l_Contenido_SubDimension = new List<T_GENM_CONTENIDO_LISTA_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTENIDO_LISTA_DSA o_Contenido_SubDimension_IDE = new T_GENM_CONTENIDO_LISTA_DSA();
                        o_Contenido_SubDimension_IDE.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Contenido_SubDimension_IDE.DESCRIPCION = Regex.Replace(dr["DESCRIPCION"].ToString(), @"<[^>]*>", String.Empty);
                        l_Contenido_SubDimension.Add(o_Contenido_SubDimension_IDE);
                    }

                    cn.Close();
                    return l_Contenido_SubDimension;
                }
            }
        }

    }
}
