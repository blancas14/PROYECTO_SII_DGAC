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
    public class T_MAE_TIPO_RESTRICCION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite Listar el tipo de restriccion para mostrarlo en la tabla*/
        public List<T_MAE_TIPO_RESTRICCION> prd_sel_pag_tipo_restriccion(string descripcion_esp, string descripcion_ing, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tipo_restriccion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion_esp.Equals(string.Empty) == true ? "0" : descripcion_esp.ToUpper();
                    cmd.Parameters.Add("In_Filtro_ing", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion_ing.Equals(string.Empty) == true ? "0" : descripcion_ing.ToUpper();
                    cmd.Parameters.Add("Out_Cur_Restriccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_RESTRICCION> l_MAE_TIPO_RESTRICCION = new List<T_MAE_TIPO_RESTRICCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_RESTRICCION o_TMAE_TIPO_RESTRICCION = new T_MAE_TIPO_RESTRICCION();
                        o_TMAE_TIPO_RESTRICCION.XID_TIPO_RESTRICCION = CShrapEncryption.EncryptString(dr["ID_TIPO_RESTRICCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_RESTRICCION.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        o_TMAE_TIPO_RESTRICCION.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim();
                        o_TMAE_TIPO_RESTRICCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_RESTRICCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_MAE_TIPO_RESTRICCION.Add(o_TMAE_TIPO_RESTRICCION);
                    }

                    cn.Close();
                    return l_MAE_TIPO_RESTRICCION;
                }
            }
        }

        /*Permite insertar el tipo de restriccion*/
        public Dictionary<string, object> prd_inserta_Tipo_Restriccion(T_MAE_TIPO_RESTRICCION o_TMAE_TIPO_RESTRICCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_tipo_restriccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion_esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.DESCRIPCION_ESPANOL.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_ing", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.DESCRIPCION_INGLES.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_RESTRICCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.FEC_ACT;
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

        /*Permite listar Tipo de restricciones por el identificador propio estado del Tipo de Restriccion*/
        public T_MAE_TIPO_RESTRICCION prd_det_tipo_restriccion(T_MAE_TIPO_RESTRICCION o_TMAE_TIPO_RESTRICCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_tipo_restriccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Restriccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_RESTRICCION.XID_TIPO_RESTRICCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Restriccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_RESTRICCION obj_TMAE_TIPO_REsTRICCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_REsTRICCION = new T_MAE_TIPO_RESTRICCION();
                        obj_TMAE_TIPO_REsTRICCION.ID_TIPO_RESTRICCION = 0;
                        obj_TMAE_TIPO_REsTRICCION.XID_TIPO_RESTRICCION = CShrapEncryption.EncryptString(dr["ID_TIPO_RESTRICCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_REsTRICCION.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        obj_TMAE_TIPO_REsTRICCION.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim();
                        obj_TMAE_TIPO_REsTRICCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_REsTRICCION;

                }
            }
        }
        /*Permite actualizar la nacionalidad*/
        public Dictionary<string, object> prd_actual_tipo_restriccion(T_MAE_TIPO_RESTRICCION o_TMAE_TIPO_RESTRICCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_act_Tipo_Restriccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Restriccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_RESTRICCION.XID_TIPO_RESTRICCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion_esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.DESCRIPCION_ESPANOL.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_ing", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.DESCRIPCION_INGLES.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_RESTRICCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_RESTRICCION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite listar los Tipo Restricción para el Multiselect o Combobox*/
        public List<T_MAE_TIPO_RESTRICCION> prd_select_Tipo_Restriccion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_Tipo_Restriccion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Restriccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_RESTRICCION> l_MAE_TIPO_TIPO_RESTRICCION = new List<T_MAE_TIPO_RESTRICCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_RESTRICCION o_TMAE_TIPO_RESTRICCION = new T_MAE_TIPO_RESTRICCION();
                        o_TMAE_TIPO_RESTRICCION.XID_TIPO_RESTRICCION = CShrapEncryption.EncryptString(dr["ID_TIPO_RESTRICCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_RESTRICCION.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        o_TMAE_TIPO_RESTRICCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_TIPO_TIPO_RESTRICCION.Add(o_TMAE_TIPO_RESTRICCION);
                    }

                    cn.Close();
                    return l_MAE_TIPO_TIPO_RESTRICCION;
                }
            }
        }

        public List<T_MAE_TIPO_RESTRICCION> prd_select_Tipo_Restriccion_x_tipo_Licecnia(string Id_tipo_Licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_Tipo_Restric_Licenc", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_tipo_Licencia , VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Restriccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_RESTRICCION> l_MAE_TIPO_TIPO_RESTRICCION = new List<T_MAE_TIPO_RESTRICCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_RESTRICCION o_TMAE_TIPO_RESTRICCION = new T_MAE_TIPO_RESTRICCION();
                        o_TMAE_TIPO_RESTRICCION.XID_TIPO_RESTRICCION = CShrapEncryption.EncryptString(dr["ID_TIPO_RESTRICCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_RESTRICCION.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        o_TMAE_TIPO_RESTRICCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_TIPO_TIPO_RESTRICCION.Add(o_TMAE_TIPO_RESTRICCION);
                    }

                    cn.Close();
                    return l_MAE_TIPO_TIPO_RESTRICCION;
                }
            }
        }

    }
}
