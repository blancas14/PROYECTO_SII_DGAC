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
    public class T_MAE_NACIONALIDAD_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite listar la Nacionalidad*/
        public List<T_MAE_NACIONALIDAD> prd_select_Nacionalidad()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_select_nacionalidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_nacionalidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_NACIONALIDAD> L_MAE_NACIONALIDAD = new List<T_MAE_NACIONALIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_NACIONALIDAD o_TMAE_NACIONALIDAD = new T_MAE_NACIONALIDAD();
                        o_TMAE_NACIONALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_NACIONALIDAD.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);

                        //PARA LOS CONTACTOS
                        o_TMAE_NACIONALIDAD.XID_CNACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);

                        L_MAE_NACIONALIDAD.Add(o_TMAE_NACIONALIDAD);
                    }

                    cn.Close();
                    return L_MAE_NACIONALIDAD;
                }
            }
        }

        /*Permite listar la Nacionalidad a traves de web service*/
        public List<T_MAE_NACIONALIDAD> Prd_Obtener_Lista_Nacionalidad_WCF()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_LISTA_NACIONALIDAD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_nacionalidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_NACIONALIDAD> L_MAE_NACIONALIDAD = new List<T_MAE_NACIONALIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_NACIONALIDAD o_TMAE_NACIONALIDAD = new T_MAE_NACIONALIDAD();
                        o_TMAE_NACIONALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_NACIONALIDAD.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);

                        L_MAE_NACIONALIDAD.Add(o_TMAE_NACIONALIDAD);
                    }

                    cn.Close();
                    return L_MAE_NACIONALIDAD;
                }
            }
        }

        /*Permite Listar la nacionalidad para mostrarlo en la tabla*/
        public List<T_MAE_NACIONALIDAD> prd_sel_pag_nacionalidad(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_nacionalidad", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Nacionalidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_NACIONALIDAD> l_MAE_NACIONALIDAD = new List<T_MAE_NACIONALIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_NACIONALIDAD o_TMAE_NACIONALIDAD = new T_MAE_NACIONALIDAD();
                        o_TMAE_NACIONALIDAD.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_NACIONALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_NACIONALIDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_NACIONALIDAD.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_NACIONALIDAD.Add(o_TMAE_NACIONALIDAD);
                    }

                    cn.Close();
                    return l_MAE_NACIONALIDAD;
                }
            }
        }
        
        /*Permite insertar la nacionalidad*/
        public Dictionary<string, object> prd_inserta_Nacionalidad(T_MAE_NACIONALIDAD o_TMAE_NACIONALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_nacionalidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_NACIONALIDAD.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_NACIONALIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_NACIONALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_NACIONALIDAD.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_NACIONALIDAD.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_NACIONALIDAD.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Recuperamos los datos de la nacionalidad por el identificador de la nacionalidad */
        public T_MAE_NACIONALIDAD prd_det_nacionalidad(T_MAE_NACIONALIDAD o_TMAE_NACIONALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_nacionalidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_NACIONALIDAD.XID_NACIONALIDAD.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Nacionalidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_NACIONALIDAD obj_TMAE_NACIONALIDAD = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_NACIONALIDAD = new T_MAE_NACIONALIDAD();
                        obj_TMAE_NACIONALIDAD.ID_NACIONALIDAD = 0;
                        obj_TMAE_NACIONALIDAD.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_NACIONALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_NACIONALIDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_NACIONALIDAD;

                }
            }
        }

        /*Permite actualizar la nacionalidad*/
        public Dictionary<string, object> prd_actual_nacionalidad(T_MAE_NACIONALIDAD o_TMAE_NACIONALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_actualizacion_nacionalidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_NACIONALIDAD.XID_NACIONALIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_NACIONALIDAD.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_NACIONALIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_NACIONALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_NACIONALIDAD.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_NACIONALIDAD.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_NACIONALIDAD.FEC_ACT;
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
