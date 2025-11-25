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
    public class T_MAE_PV_SITUACION_PERMISO_DA : BaseConexion
    {
        /// <summary>
        /// Pagina los tipos de situacion del permiso de vuelo
        /// </summary>
        /// <param name="DESCRIPCION"></param>
        /// <param name="NumPag"></param>
        /// <param name="CantRegxPag"></param>
        /// <returns></returns>
        public List<T_MAE_PV_SITUACION_PERMISO> Prd_Pagina_Situacion_Permiso(string DESCRIPCION = "", int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_PAG_SITUACION_PERMISO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Desc_Situacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;                

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_PV_SITUACION_PERMISO> l_MAE_PV_SITUACION_PERMISO = new List<T_MAE_PV_SITUACION_PERMISO>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_SITUACION_PERMISO o_T_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO();
                        o_T_MAE_PV_SITUACION_PERMISO.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_PV_SITUACION_PERMISO.ID_PV_SITUACION_PERMISO = DataUtil.ObjectToInt32(dr["ID_PV_SITUACION_PERMISO"].ToString());
                        o_T_MAE_PV_SITUACION_PERMISO.COLOR = dr["COLOR"].ToString().Trim();
                        o_T_MAE_PV_SITUACION_PERMISO.DESCRIPCION_ESP = dr["DESCRIPCION_ESP"].ToString().Trim();
                        o_T_MAE_PV_SITUACION_PERMISO.DESCRIPCION_ENG = dr["DESCRIPCION_ENG"].ToString().Trim();
                        o_T_MAE_PV_SITUACION_PERMISO.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString().Trim());
                        o_T_MAE_PV_SITUACION_PERMISO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_PV_SITUACION_PERMISO.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());
                        l_MAE_PV_SITUACION_PERMISO.Add(o_T_MAE_PV_SITUACION_PERMISO);
                    }
                    cn.Close();
                    return l_MAE_PV_SITUACION_PERMISO;
                }
            }
        }

        public List<T_MAE_PV_SITUACION_PERMISO> Prd_Select_Situacion_Permiso_Derivacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_SEL_SITUACION_PERMISO_DER", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_PV_SITUACION_PERMISO> l_MAE_PV_SITUACION_PERMISO = new List<T_MAE_PV_SITUACION_PERMISO>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO();
                        o_MAE_PV_SITUACION_PERMISO.ID_PV_SITUACION_PERMISO = DataUtil.ObjectToInt32(dr["ID_PV_SITUACION_PERMISO"]);
                        o_MAE_PV_SITUACION_PERMISO.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_PV_SITUACION_PERMISO.DESCRIPCION_ESP = dr["DESCRIPCION_ESP"].ToString().Trim();
                        l_MAE_PV_SITUACION_PERMISO.Add(o_MAE_PV_SITUACION_PERMISO);
                    }

                    cn.Close();
                    return l_MAE_PV_SITUACION_PERMISO;
                }
            }
        }

        /// <summary>
        /// Muestra el detalle de cada situacion del permiso de vuelo
        /// </summary>
        /// <param name="XID_PV_SITUACION_PERMISO"></param>
        /// <returns></returns>
        public T_MAE_PV_SITUACION_PERMISO Prd_Detalle_Situacion_Permiso (string XID_PV_SITUACION_PERMISO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_DET_SITUACION_PERMISO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Situacion_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PV_SITUACION_PERMISO.Trim(), VariablesWeb.AuthKey));                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO = null;
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO();
                        o_MAE_PV_SITUACION_PERMISO.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_PV_SITUACION_PERMISO.COLOR = dr["COLOR"].ToString().Trim();
                        o_MAE_PV_SITUACION_PERMISO.DESCRIPCION_ESP = dr["DESCRIPCION_ESP"].ToString().Trim();
                        o_MAE_PV_SITUACION_PERMISO.DESCRIPCION_ENG = dr["DESCRIPCION_ENG"].ToString().Trim();
                        o_MAE_PV_SITUACION_PERMISO.ORDEN = Convert.ToInt32(dr["ORDEN"].ToString().Trim());
                        o_MAE_PV_SITUACION_PERMISO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }
                    cn.Close();
                    return o_MAE_PV_SITUACION_PERMISO;
                }
            }
        }

        /// <summary>
        /// Actualiza el color de un tipo de situacion - PVN / PVI
        /// </summary>
        /// <param name="o_MAE_PV_SITUACION_PERMISO"></param>
        /// <returns></returns>
        public Dictionary<string, object> Prd_Actualiza_Situacion_Permiso (T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_UPDATE_SITUACION_PERMISO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Situacion_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_PV_SITUACION_PERMISO.XID_PV_SITUACION_PERMISO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PV_SITUACION_PERMISO.COLOR.ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_PV_SITUACION_PERMISO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_PV_SITUACION_PERMISO.FEC_ACT;                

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
