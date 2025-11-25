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
    public class T_MAE_PV_AREA_EVALUACION_DA : BaseConexion
    {
        public List<T_MAE_PV_AREA_EVALUACION> Prd_Pagina_Area_Evaluacion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_PAG_AREA_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();  
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_PV_AREA_EVALUACION> l_MAE_PV_AREA_EVALUACION = new List<T_MAE_PV_AREA_EVALUACION>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_AREA_EVALUACION o_MAE_PV_AREA_EVALUACION = new T_MAE_PV_AREA_EVALUACION();
                        o_MAE_PV_AREA_EVALUACION.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_PV_AREA_EVALUACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_PV_AREA_EVALUACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_MAE_PV_AREA_EVALUACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());
                        l_MAE_PV_AREA_EVALUACION.Add(o_MAE_PV_AREA_EVALUACION);
                    }

                    cn.Close();
                    return l_MAE_PV_AREA_EVALUACION;
                }
            }
        }

        public List<T_MAE_PV_AREA_EVALUACION> Prd_Select_Area_Evaluacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_SEL_AREA_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_PV_AREA_EVALUACION> l_MAE_PV_AREA_EVALUACION = new List<T_MAE_PV_AREA_EVALUACION>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_AREA_EVALUACION o_MAE_PV_AREA_EVALUACION = new T_MAE_PV_AREA_EVALUACION();
                        o_MAE_PV_AREA_EVALUACION.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_PV_AREA_EVALUACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_PV_AREA_EVALUACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_PV_AREA_EVALUACION.Add(o_MAE_PV_AREA_EVALUACION);
                    }

                    cn.Close();
                    return l_MAE_PV_AREA_EVALUACION;
                }
            }
        }

        public T_MAE_PV_AREA_EVALUACION Prd_Detalle_Area_Evaluacion(T_MAE_PV_AREA_EVALUACION o_MAE_PV_AREA_EVALUACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_DET_AREA_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Area_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_MAE_PV_AREA_EVALUACION.XID_PV_AREA_EVALUACION == null || DataUtil.NullString(o_MAE_PV_AREA_EVALUACION.XID_PV_AREA_EVALUACION).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_MAE_PV_AREA_EVALUACION.XID_PV_AREA_EVALUACION, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_MAE_PV_AREA_EVALUACION = new T_MAE_PV_AREA_EVALUACION();
                        o_MAE_PV_AREA_EVALUACION.ID_PV_AREA_EVALUACION = 0;
                        o_MAE_PV_AREA_EVALUACION.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_PV_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_PV_AREA_EVALUACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_PV_AREA_EVALUACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_MAE_PV_AREA_EVALUACION.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return o_MAE_PV_AREA_EVALUACION;
                }
            }
        }

        public Dictionary<string, object> Prd_Insertar_Area_Evaluacion(T_MAE_PV_AREA_EVALUACION o_TMAE_AREA_EVALUACION_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_INSERT_AREA_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AREA_EVALUACION_AUT.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_AREA_EVALUACION_AUT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AREA_EVALUACION_AUT.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AREA_EVALUACION_AUT.FEC_REG;               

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

        public Dictionary<string, object> Prd_Actualiza_Area_Evaluacion(T_MAE_PV_AREA_EVALUACION o_TMAE_AREA_EVALUACION_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_UPDATE_AREA_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Area_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AREA_EVALUACION_AUT.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_AREA_EVALUACION_AUT.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AREA_EVALUACION_AUT.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AREA_EVALUACION_AUT.FEC_ACT;                  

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
    }
}
