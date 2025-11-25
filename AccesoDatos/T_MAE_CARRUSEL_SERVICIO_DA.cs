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
    public class T_MAE_CARRUSEL_SERVICIO_DA : BaseConexion
    {
        public List<T_MAE_CARRUSEL_SERVICIO> prd_pag_Carrusel(int PAGE, int PAGESIZE, string DESCRIPCION_ESPANOL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.prd_ListaCarrusel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion_Imagen_Espanol", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION_ESPANOL == null ? "" : DESCRIPCION_ESPANOL.Trim();
                    cmd.Parameters.Add("Out_Cur_Carrusel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARRUSEL_SERVICIO> l_MAE_CARRUSEL_SERVICIO = new List<T_MAE_CARRUSEL_SERVICIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CARRUSEL_SERVICIO o_MAE_CARRUSEL_SERVICIO = new T_MAE_CARRUSEL_SERVICIO();
                        o_MAE_CARRUSEL_SERVICIO.XID_CARRUSEL_SERVICIO = CShrapEncryption.EncryptString(dr["ID_CARRUSEL_SERVICIO"].ToString(),VariablesWeb.AuthKey);
                        o_MAE_CARRUSEL_SERVICIO.NOMBRE_IMAGEN = DataUtil.ObjectToString(dr["NOMBRE_IMAGEN"]);
                        o_MAE_CARRUSEL_SERVICIO.DESCRIPCION_IMAGEN_ESPANOL = dr["DESCRIPCION_IMAGEN_ESPANOL"].ToString().Trim().ToUpper();
                        o_MAE_CARRUSEL_SERVICIO.DESCRIPCION_IMAGEN_INGLES = dr["DESCRIPCION_IMAGEN_INGLES"].ToString().Trim().ToUpper();
                        o_MAE_CARRUSEL_SERVICIO.ORDEN =dr["ORDEN"].ToString();
                        o_MAE_CARRUSEL_SERVICIO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));

                        l_MAE_CARRUSEL_SERVICIO.Add(o_MAE_CARRUSEL_SERVICIO);
                    }

                    cn.Close();
                    return l_MAE_CARRUSEL_SERVICIO;
                }
            }
        }

        public Dictionary<string, object> prd_Inserta_Carrusel(T_MAE_CARRUSEL_SERVICIO o_MAE_CARRUSEL_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.prd_InsertCarrusel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Descripcion_Espanol_Img", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.DESCRIPCION_IMAGEN_ESPANOL;
                    cmd.Parameters.Add("In_Descripcion_Ingles_Img", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.DESCRIPCION_IMAGEN_INGLES;
                    cmd.Parameters.Add("In_NombreImg", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.NOMBRE_IMAGEN;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.ORDEN;
                    cmd.Parameters.Add("In_FlgEstado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_CARRUSEL_SERVICIO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_UsuarioReg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_FecReg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.FEC_REG;
                    cmd.Parameters.Add("In_Id_UsuarioAct", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.FEC_ACT;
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

        public Dictionary<string, object> prd_modificar_Carrusel(T_MAE_CARRUSEL_SERVICIO o_MAE_CARRUSEL_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.prd_UpdateCarrusel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CarruselServicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_CARRUSEL_SERVICIO.XID_CARRUSEL_SERVICIO,VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion_Espanol_Img", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.DESCRIPCION_IMAGEN_ESPANOL;
                    cmd.Parameters.Add("In_Descripcion_Ingles_Img", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.DESCRIPCION_IMAGEN_INGLES;
                    cmd.Parameters.Add("In_NombreImg", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.NOMBRE_IMAGEN;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.ORDEN;
                    cmd.Parameters.Add("In_FlgEstado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_CARRUSEL_SERVICIO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_UsuarioAct", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_CARRUSEL_SERVICIO.FEC_ACT;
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

        public T_MAE_CARRUSEL_SERVICIO prd_det_Carrusel(T_MAE_CARRUSEL_SERVICIO o_MAE_CARRUSEL_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.prd_MselectCarrusel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Carruselservicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_CARRUSEL_SERVICIO.XID_CARRUSEL_SERVICIO,VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Carrusel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_MAE_CARRUSEL_SERVICIO = new T_MAE_CARRUSEL_SERVICIO();
                        o_MAE_CARRUSEL_SERVICIO.XID_CARRUSEL_SERVICIO = CShrapEncryption.EncryptString(dr["ID_CARRUSEL_SERVICIO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_CARRUSEL_SERVICIO.NOMBRE_IMAGEN = DataUtil.ObjectToString(dr["NOMBRE_IMAGEN"]);
                        o_MAE_CARRUSEL_SERVICIO.DESCRIPCION_IMAGEN_ESPANOL = dr["DESCRIPCION_IMAGEN_ESPANOL"].ToString().Trim().ToUpper();
                        o_MAE_CARRUSEL_SERVICIO.DESCRIPCION_IMAGEN_INGLES = dr["DESCRIPCION_IMAGEN_INGLES"].ToString().Trim().ToUpper();
                        o_MAE_CARRUSEL_SERVICIO.ORDEN = dr["ORDEN"].ToString();
                        o_MAE_CARRUSEL_SERVICIO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                    }

                    cn.Close();
                    return o_MAE_CARRUSEL_SERVICIO;
                }
            }
        }

    }
}
