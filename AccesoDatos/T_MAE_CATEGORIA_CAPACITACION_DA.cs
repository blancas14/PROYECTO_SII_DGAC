using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public partial class T_MAE_CATEGORIA_CAPACITACION_DA : BaseConexion
    {
        //LISTA LAS AREAS DE CAPACITACIÓN
        public List<T_MAE_CATEGORIA_CAPACITACION> PRD_LISTA_CATEGORIA()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_LISTA_CAT_CAPACITACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Categoria_Capacitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CATEGORIA_CAPACITACION> l_T_MAE_CATEGORIA_CAPACITACION = new List<T_MAE_CATEGORIA_CAPACITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CATEGORIA_CAPACITACION o_T_MAE_CATEGORIA_CAPACITACION = new T_MAE_CATEGORIA_CAPACITACION();
                        o_T_MAE_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION = CShrapEncryption.EncryptString(dr["ID_CATEGORIA_CAPACITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_CATEGORIA_CAPACITACION.ID_CATEGORIA_CAPACITACION = DataUtil.ObjectToInt32(dr["ID_CATEGORIA_CAPACITACION"]);
                        o_T_MAE_CATEGORIA_CAPACITACION.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"].ToString());
                        o_T_MAE_CATEGORIA_CAPACITACION.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        o_T_MAE_CATEGORIA_CAPACITACION.ID_CATEGORIA_ORIGEN = DataUtil.ObjectToInt32(dr["ID_CATEGORIA_ORIGEN"]);
                        o_T_MAE_CATEGORIA_CAPACITACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_T_MAE_CATEGORIA_CAPACITACION.Add(o_T_MAE_CATEGORIA_CAPACITACION);
                    }

                    cn.Close();
                    return l_T_MAE_CATEGORIA_CAPACITACION;
                }
            }
        } 

        //MOVE OPTION CATEGORIA CAPACITACIÓN
        public bool PRD_ACTUALIZA_MOVIMIENTO(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO, string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA, string IN_COD_USUARIO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_ACTUALIZA_MOVIMIENTO", cn))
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

        //DETALLE DE LA CATEGORIA

        public T_MAE_CATEGORIA_CAPACITACION PRD_MSELECT_CATEGORIA(T_MAE_CATEGORIA_CAPACITACION o_MAE_CATEGORIA_CAPACITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_CATEGORIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Categoria", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_CATEGORIA_CAPACITACION obj_TMAE_CATEGORIA_CAPACITACION = null;
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_CATEGORIA_CAPACITACION = new T_MAE_CATEGORIA_CAPACITACION();
                        obj_TMAE_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION = CShrapEncryption.EncryptString(dr["ID_CATEGORIA_CAPACITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_CATEGORIA_CAPACITACION.ID_CATEGORIA_CAPACITACION = DataUtil.ObjectToInt32(dr["ID_CATEGORIA_CAPACITACION"]);
                        obj_TMAE_CATEGORIA_CAPACITACION.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"].ToString());
                        obj_TMAE_CATEGORIA_CAPACITACION.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        obj_TMAE_CATEGORIA_CAPACITACION.ID_CATEGORIA_ORIGEN = DataUtil.ObjectToInt32(dr["ID_CATEGORIA_ORIGEN"]);
                        obj_TMAE_CATEGORIA_CAPACITACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_CATEGORIA_CAPACITACION;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_CATEGORIA (T_MAE_CATEGORIA_CAPACITACION o_MAE_CATEGORIA_CAPACITACION)
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_CATEGORIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_CATEGORIA_CAPACITACION.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_MAE_CATEGORIA_CAPACITACION.ORDEN);
                    cmd.Parameters.Add("In_Id_CategoriaOrigen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_MAE_CATEGORIA_CAPACITACION.ID_CATEGORIA_ORIGEN);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_CATEGORIA_CAPACITACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_CATEGORIA_CAPACITACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_CATEGORIA_CAPACITACION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_CATEGORIA_CAPACITACION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_CATEGORIA_CAPACITACION.FEC_ACT;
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

        public Dictionary<string, object> PRD_UPDATE_CATEGORIA(T_MAE_CATEGORIA_CAPACITACION o_MAE_CATEGORIA_CAPACITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_CATEGORIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_CATEGORIA_CAPACITACION.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_MAE_CATEGORIA_CAPACITACION.ORDEN);
                    cmd.Parameters.Add("In_Id_CategoriaOrigen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_MAE_CATEGORIA_CAPACITACION.ID_CATEGORIA_ORIGEN);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_CATEGORIA_CAPACITACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_CATEGORIA_CAPACITACION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_CATEGORIA_CAPACITACION.FEC_ACT;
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
