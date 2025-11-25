using AccesoDatos.Base;
using Entidades;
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
    public class T_MAE_PV_MOTIVO_VUELO_DA : BaseConexion
    {
        public List<T_MAE_PV_MOTIVO_VUELO> Prd_Pagina_Motivo_Vuelo(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_PAG_MOTIVO_VUELO", cn))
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
                    List<T_MAE_PV_MOTIVO_VUELO> l_MAE_PV_MOTIVO_VUELO = new List<T_MAE_PV_MOTIVO_VUELO>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELO = new T_MAE_PV_MOTIVO_VUELO();
                        o_MAE_PV_MOTIVO_VUELO.XID_PV_MOTIVO_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_MOTIVO_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_PV_MOTIVO_VUELO.DESC_ESP_MOTIVO = dr["DESC_ESP_MOTIVO"].ToString().Trim();
                        o_MAE_PV_MOTIVO_VUELO.DESC_ENG_MOTIVO = dr["DESC_ENG_MOTIVO"].ToString().Trim();
                        o_MAE_PV_MOTIVO_VUELO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_MAE_PV_MOTIVO_VUELO.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());
                        l_MAE_PV_MOTIVO_VUELO.Add(o_MAE_PV_MOTIVO_VUELO);
                    }

                    cn.Close();
                    return l_MAE_PV_MOTIVO_VUELO;
                }
            }
        }

        public List<T_MAE_PV_MOTIVO_VUELO> Prd_Select_Motivo_Vuelo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_SEL_MOTIVO_VUELO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_PV_MOTIVO_VUELO> l_MAE_PV_MOTIVO_VUELO = new List<T_MAE_PV_MOTIVO_VUELO>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PV_MOTIVO_VUELO o_T_MAE_PV_MOTIVO_VUELO = new T_MAE_PV_MOTIVO_VUELO();
                        o_T_MAE_PV_MOTIVO_VUELO.XID_PV_MOTIVO_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_MOTIVO_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_PV_MOTIVO_VUELO.DESC_ESP_MOTIVO = dr["DESC_ESP_MOTIVO"].ToString().Trim();
                        o_T_MAE_PV_MOTIVO_VUELO.DESC_ENG_MOTIVO = dr["DESC_ENG_MOTIVO"].ToString().Trim();
                        o_T_MAE_PV_MOTIVO_VUELO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_PV_MOTIVO_VUELO.Add(o_T_MAE_PV_MOTIVO_VUELO);
                    }

                    cn.Close();
                    return l_MAE_PV_MOTIVO_VUELO;
                }
            }
        }

        public T_MAE_PV_MOTIVO_VUELO Prd_Detalle_Motivo_Vuelo(T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_DET_MOTIVO_VUELO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Motivo_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_PV_MOTIVO_VUELO.XID_PV_MOTIVO_VUELO.Trim(), VariablesWeb.AuthKey);             

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_PV_MOTIVO_VUELO obj_MAE_PV_MOTIVO_VUELO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_MAE_PV_MOTIVO_VUELO = new T_MAE_PV_MOTIVO_VUELO();
                        obj_MAE_PV_MOTIVO_VUELO.ID_PV_MOTIVO_VUELO = 0;
                        obj_MAE_PV_MOTIVO_VUELO.XID_PV_MOTIVO_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_MOTIVO_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_MAE_PV_MOTIVO_VUELO.DESC_ESP_MOTIVO = dr["DESC_ESP_MOTIVO"].ToString().Trim();
                        obj_MAE_PV_MOTIVO_VUELO.DESC_ENG_MOTIVO = dr["DESC_ENG_MOTIVO"].ToString().Trim();
                        obj_MAE_PV_MOTIVO_VUELO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_MAE_PV_MOTIVO_VUELO.ESTADO = dr["ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_MAE_PV_MOTIVO_VUELO;

                }
            }
        }

        public Dictionary<string, object> Prd_Insertar_Motivo_Vuelo(T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_INSERT_MOTIVO_VUELO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion_Esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PV_MOTIVO_VUELO.DESC_ESP_MOTIVO.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_Eng", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PV_MOTIVO_VUELO.DESC_ENG_MOTIVO.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_PV_MOTIVO_VUELO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_PV_MOTIVO_VUELO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_PV_MOTIVO_VUELO.FEC_REG;               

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

        public Dictionary<string, object> Prd_Actualizar_Motivo_Vuelo(T_MAE_PV_MOTIVO_VUELO o_MAE_PV_MOTIVO_VUELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_UPDATE_MOTIVO_VUELO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Motivo_vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_PV_MOTIVO_VUELO.XID_PV_MOTIVO_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion_Esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PV_MOTIVO_VUELO.DESC_ESP_MOTIVO.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_Eng", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_PV_MOTIVO_VUELO.DESC_ENG_MOTIVO.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_PV_MOTIVO_VUELO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_PV_MOTIVO_VUELO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_PV_MOTIVO_VUELO.FEC_ACT;                  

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
