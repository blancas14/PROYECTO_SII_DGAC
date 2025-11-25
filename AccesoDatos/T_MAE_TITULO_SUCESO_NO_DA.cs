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

namespace AccesoDatos
{
    public class T_MAE_TITULO_SUCESO_NO_DA : BaseConexion
    {
        public List<T_MAE_TITULO_SUCESO_NO> prd_listar_tipo_suceso(int Id_Tipo_Suceso, int Id_Titulo_Origen)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_listar_tipo_suceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Suceso;
                    cmd.Parameters.Add("In_Id_Titulo_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Titulo_Origen;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TITULO_SUCESO_NO> l_MAE_TITULO = new List<T_MAE_TITULO_SUCESO_NO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_TMAE_TITULO = new T_MAE_TITULO_SUCESO_NO();
                        o_TMAE_TITULO.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_TMAE_TITULO.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                        o_TMAE_TITULO.CODIGO_SUCESO = DataUtil.ObjectToStringTryParse(dr["CODIGO_SUCESO"]);
                        o_TMAE_TITULO.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_TMAE_TITULO.ID_TITULO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_ORIGEN"]);
                        o_TMAE_TITULO.FLG_VISTA = DataUtil.ObjectToIntTryParse(dr["FLG_VISTA"]);
                        l_MAE_TITULO.Add(o_TMAE_TITULO);
                    }

                    cn.Close();
                    return l_MAE_TITULO;
                }
            }
        }

        public Dictionary<string, object> prd_agregar_suceso_aga(T_MAE_TITULO_SUCESO_NO o_TMAE_TITULO_SUCESO_NO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_agregar_suceso_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.ID_TIPO_SUCESO_NO;
                    cmd.Parameters.Add("In_Id_Titulo_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.ID_TITULO_ORIGEN;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TITULO_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Categoria_Adred", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.ID_CATEGORIA_ADRED;
                    cmd.Parameters.Add("In_Id_Evento_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.ID_EVENTO_SUCESO;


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

        public Dictionary<string, object> prd_editar_suceso_aga(T_MAE_TITULO_SUCESO_NO o_TMAE_TITULO_SUCESO_NO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_editar_suceso_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.ID_TITULO_SUCESO_NO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TITULO_SUCESO_NO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Categoria_Adred", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.ID_CATEGORIA_ADRED;
                    cmd.Parameters.Add("In_Id_Evento_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.ID_EVENTO_SUCESO;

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

        public T_MAE_TITULO_SUCESO_NO prd_get_titulo_suceso(T_MAE_TITULO_SUCESO_NO o_TMAE_TITULO_SUCESO_NO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_get_titulo_suceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TITULO_SUCESO_NO.ID_TITULO_SUCESO_NO;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TITULO_SUCESO_NO o_TMAE_TITULO = new T_MAE_TITULO_SUCESO_NO();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {                       
                        o_TMAE_TITULO.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_TMAE_TITULO.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                        o_TMAE_TITULO.CODIGO_SUCESO = DataUtil.ObjectToStringTryParse(dr["CODIGO_SUCESO"]);
                        o_TMAE_TITULO.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_TMAE_TITULO.ID_TITULO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_ORIGEN"]);
                        o_TMAE_TITULO.FLG_VISTA = DataUtil.ObjectToIntTryParse(dr["FLG_VISTA"]);
                        o_TMAE_TITULO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TITULO.ID_CATEGORIA_ADRED = DataUtil.ObjectToIntTryParse(dr["ID_CATEGORIA_ADRED"]);
                        o_TMAE_TITULO.ID_EVENTO_SUCESO = DataUtil.ObjectToIntTryParse(dr["ID_EVENTO_SUCESO"]);
                    }

                    cn.Close();
                    return o_TMAE_TITULO;
                }
            }
        }

        public List<T_MAE_TITULO_SUCESO_NO> prd_get_grupo_aga()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_get_grupo_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TITULO_SUCESO_NO> l_MAE_TITULO = new List<T_MAE_TITULO_SUCESO_NO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_TMAE_TITULO = new T_MAE_TITULO_SUCESO_NO();
                        o_TMAE_TITULO.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_TMAE_TITULO.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);                        
                        l_MAE_TITULO.Add(o_TMAE_TITULO);
                    }

                    cn.Close();
                    return l_MAE_TITULO;
                }
            }
        }

    }
}
