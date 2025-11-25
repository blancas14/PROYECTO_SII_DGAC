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
    public class T_MAE_UNIDAD_ORGANICA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();


        public List<T_MAE_UNIDAD_ORGANICA> prd_lista_Unidad()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_lista_Unidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Unidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_UNIDAD_ORGANICA> l_T_MAE_UNIDAD_ORGANICA = new List<T_MAE_UNIDAD_ORGANICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTableReader reader = ds.Tables[0].CreateDataReader();

                    while(reader.Read())
                    {
                        T_MAE_UNIDAD_ORGANICA o_TMAE_UNIDAD_ORGANICA = new T_MAE_UNIDAD_ORGANICA(reader);
                        o_TMAE_UNIDAD_ORGANICA.XID_UNIDAD_ORGANICA = CShrapEncryption.EncryptString(o_TMAE_UNIDAD_ORGANICA.ID_UNIDAD_ORGANICA.ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_UNIDAD_ORGANICA.XID_UNIDAD_ORIGEN = CShrapEncryption.EncryptString(o_TMAE_UNIDAD_ORGANICA.ID_UNIDAD_ORIGEN.ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_MAE_UNIDAD_ORGANICA.Add(o_TMAE_UNIDAD_ORGANICA);
                    }

                    cn.Close();
                    return l_T_MAE_UNIDAD_ORGANICA;
                }
            }
        }



        public List<T_MAE_UNIDAD_ORGANICA> prd_sel_pag_dependencia(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_Dependencia", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Dependencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_UNIDAD_ORGANICA> l_MAE_UNIDAD_ORGANICA = new List<T_MAE_UNIDAD_ORGANICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_UNIDAD_ORGANICA o_T_MAE_UNIDAD_ORGANICA = new T_MAE_UNIDAD_ORGANICA();
                        o_T_MAE_UNIDAD_ORGANICA.XID_UNIDAD_ORGANICA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ORGANICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_UNIDAD_ORGANICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_UNIDAD_ORGANICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_UNIDAD_ORGANICA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_UNIDAD_ORGANICA.Add(o_T_MAE_UNIDAD_ORGANICA);
                    }

                    cn.Close();
                    return l_MAE_UNIDAD_ORGANICA;
                }
            }
        }

        public T_MAE_UNIDAD_ORGANICA prd_det_dependencia(T_MAE_UNIDAD_ORGANICA o_MAE_UNIDAD_ORGANICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_Dependencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dependencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_UNIDAD_ORGANICA.XID_UNIDAD_ORGANICA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Dependencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    DataTableReader reader = ds.Tables[0].CreateDataReader();

                    T_MAE_UNIDAD_ORGANICA obj_TMAE_UNIDAD_ORGANICA = new T_MAE_UNIDAD_ORGANICA();

                    while (reader.Read())
                    {
                        obj_TMAE_UNIDAD_ORGANICA = new T_MAE_UNIDAD_ORGANICA(reader);
                        obj_TMAE_UNIDAD_ORGANICA.XID_UNIDAD_ORGANICA = CShrapEncryption.EncryptString(obj_TMAE_UNIDAD_ORGANICA.ID_UNIDAD_ORGANICA.ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_UNIDAD_ORGANICA.XID_UNIDAD_ORIGEN = CShrapEncryption.EncryptString(obj_TMAE_UNIDAD_ORGANICA.ID_UNIDAD_ORIGEN.ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_UNIDAD_ORGANICA.ID_UNIDAD_ORGANICA = 0;
                        obj_TMAE_UNIDAD_ORGANICA.ID_UNIDAD_ORIGEN = 0;
                    }

                    cn.Close();
                    return obj_TMAE_UNIDAD_ORGANICA;

                }
            }
        }

        public List<T_MAE_UNIDAD_ORGANICA> prd_select_Dependencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_select_Dependencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Dependencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_UNIDAD_ORGANICA> l_MAE_UNIDAD_ORGANICA = new List<T_MAE_UNIDAD_ORGANICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_UNIDAD_ORGANICA o_TMAE_UNIDAD_ORGANICA = new T_MAE_UNIDAD_ORGANICA();
                        o_TMAE_UNIDAD_ORGANICA.XID_UNIDAD_ORGANICA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ORGANICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_UNIDAD_ORGANICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_UNIDAD_ORGANICA.Add(o_TMAE_UNIDAD_ORGANICA);
                    }

                    cn.Close();
                    return l_MAE_UNIDAD_ORGANICA;
                }
            }
        }


        public Dictionary<string, object> prd_inserta_dependencia(T_MAE_UNIDAD_ORGANICA o_TMAE_UNIDAD_ORGANICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_dependencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_flg_acordeon", OracleDbType.Char, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.FLG_ACORDEON==true ? "#" : "";
                    cmd.Parameters.Add("In_Orden", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.ORDEN.ToString();
                    cmd.Parameters.Add("In_Id_Unidad_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.ID_UNIDAD_ORIGEN;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_UNIDAD_ORGANICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public bool prd_ActualizarMovimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO,
            string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA, string IN_COD_USUARIO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_ActualizarMovimiento_menu", cn))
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

        public Dictionary<string, object> prd_actualiza_dependencia(T_MAE_UNIDAD_ORGANICA o_TMAE_UNIDAD_ORGANICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_dependencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Dependencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_UNIDAD_ORGANICA.XID_UNIDAD_ORGANICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_UNIDAD_ORGANICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ORGANICA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}
