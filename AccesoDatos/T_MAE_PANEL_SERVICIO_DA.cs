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
    public class T_MAE_PANEL_SERVICIO_DA : BaseConexion
    {
        public List<T_MAE_PANEL_SERVICIO> prd_pag_ListPanel(int PAGE, int PAGESIZE, string TITULO_ESPANOL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.PRD_PAGINA_LIST_PANEL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_TituloEspanol", OracleDbType.Varchar2, ParameterDirection.Input).Value = TITULO_ESPANOL == null ? "" : TITULO_ESPANOL.Trim();
                    cmd.Parameters.Add("Out_Cur_Panel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = PAGE;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = PAGESIZE;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_PANEL_SERVICIO> l_MAE_PANEL_SERVICIO = new List<T_MAE_PANEL_SERVICIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PANEL_SERVICIO o_MAE_PANEL_SERVICIO = new T_MAE_PANEL_SERVICIO();
                        o_MAE_PANEL_SERVICIO.XID_PANEL_SERVICIO = CShrapEncryption.EncryptString(dr["ID_PANEL_SERVICIO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_PANEL_SERVICIO.STR_ICON = DataUtil.ObjectToString(dr["STR_ICON"]);
                        o_MAE_PANEL_SERVICIO.TITULO_ESPANOL = dr["TITULO_ESPANOL"].ToString().Trim().ToUpper();
                        o_MAE_PANEL_SERVICIO.TITULO_INGLES = dr["TITULO_INGLES"].ToString().Trim().ToUpper();
                        o_MAE_PANEL_SERVICIO.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim().ToUpper();
                        o_MAE_PANEL_SERVICIO.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim().ToUpper();
                        o_MAE_PANEL_SERVICIO.ORDEN = dr["ORDEN"].ToString();
                        o_MAE_PANEL_SERVICIO.URL = dr["URL"].ToString();
                        o_MAE_PANEL_SERVICIO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_MAE_PANEL_SERVICIO.XID_CATEGORIA_SERVICIO = dr["DESC_CATEGORIA"].ToString();
                        o_MAE_PANEL_SERVICIO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        l_MAE_PANEL_SERVICIO.Add(o_MAE_PANEL_SERVICIO);
                    }

                    cn.Close();
                    return l_MAE_PANEL_SERVICIO;
                }
            }
        }


        public Dictionary<string, object> prd_Inserta_Panel(T_MAE_PANEL_SERVICIO o_MAE_PANEL_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.prd_InsertPanel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_NombreImg", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.NOMBRE_IMAGEN;
                    cmd.Parameters.Add("In_Str_Icon", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.STR_ICON;
                    cmd.Parameters.Add("In_TituloEspanol", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.TITULO_ESPANOL;
                    cmd.Parameters.Add("In_TituloIngles", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.TITULO_INGLES;
                    cmd.Parameters.Add("In_DescripcionEspanol", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.DESCRIPCION_ESPANOL;
                    cmd.Parameters.Add("In_DescripcionIngles", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.DESCRIPCION_INGLES;
                    cmd.Parameters.Add("In_URL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.URL;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_MAE_PANEL_SERVICIO.ORDEN);
                    cmd.Parameters.Add("In_FlgEstado", OracleDbType.Char, ParameterDirection.Input).Value =  Convert.ToInt16(o_MAE_PANEL_SERVICIO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_UsuarioReg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_FecReg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.FEC_REG;
                    cmd.Parameters.Add("In_Id_UsuarioAct", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_CategoriaServicio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_PANEL_SERVICIO.XID_CATEGORIA_SERVICIO, VariablesWeb.AuthKey);


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                    return result;

                }
            }
        }
        
        public Dictionary<string, object> prd_modificar_Panel(T_MAE_PANEL_SERVICIO o_MAE_PANEL_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.prd_UpdatePanel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PanelServicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_PANEL_SERVICIO.XID_PANEL_SERVICIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NombreImg", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.NOMBRE_IMAGEN;
                    cmd.Parameters.Add("In_Str_Icon", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.STR_ICON;
                    cmd.Parameters.Add("In_TituloEspanol", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.TITULO_ESPANOL;
                    cmd.Parameters.Add("In_TituloIngles", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.TITULO_INGLES;
                    cmd.Parameters.Add("In_DescripcionEspanol", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.DESCRIPCION_ESPANOL;
                    cmd.Parameters.Add("In_DescripcionIngles", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.DESCRIPCION_INGLES;
                    cmd.Parameters.Add("In_URL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.URL;
                    cmd.Parameters.Add("In_Orden", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_MAE_PANEL_SERVICIO.ORDEN);
                    cmd.Parameters.Add("In_FlgEstado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_PANEL_SERVICIO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_UsuarioAct", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_PANEL_SERVICIO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_CategoriaServicio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_PANEL_SERVICIO.XID_CATEGORIA_SERVICIO, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_MAE_PANEL_SERVICIO prd_det_Panel(T_MAE_PANEL_SERVICIO o_MAE_PANEL_SERVICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.prd_MSelectPanel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Panel", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_PANEL_SERVICIO.XID_PANEL_SERVICIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Panel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);


                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_MAE_PANEL_SERVICIO = new T_MAE_PANEL_SERVICIO();
                        o_MAE_PANEL_SERVICIO.XID_PANEL_SERVICIO = CShrapEncryption.EncryptString(dr["ID_PANEL_SERVICIO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_PANEL_SERVICIO.STR_ICON = DataUtil.ObjectToString(dr["STR_ICON"]);
                        o_MAE_PANEL_SERVICIO.TITULO_ESPANOL = dr["TITULO_ESPANOL"].ToString().Trim().ToUpper();
                        o_MAE_PANEL_SERVICIO.TITULO_INGLES = dr["TITULO_INGLES"].ToString().Trim().ToUpper();
                        o_MAE_PANEL_SERVICIO.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim().ToUpper();
                        o_MAE_PANEL_SERVICIO.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim().ToUpper();
                        o_MAE_PANEL_SERVICIO.ORDEN = dr["ORDEN"].ToString();
                        o_MAE_PANEL_SERVICIO.URL = dr["URL"].ToString();
                        o_MAE_PANEL_SERVICIO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_MAE_PANEL_SERVICIO.NOMBRE_IMAGEN = DataUtil.ObjectToString(dr["NOMBRE_IMAGEN"]);
                        o_MAE_PANEL_SERVICIO.XID_CATEGORIA_SERVICIO = CShrapEncryption.EncryptString(dr["ID_CATEGORIA_SERVICIO"].ToString(), VariablesWeb.AuthKey);
                    }

                    cn.Close();
                    return o_MAE_PANEL_SERVICIO;
                }
            }
        }
        

    }
}
