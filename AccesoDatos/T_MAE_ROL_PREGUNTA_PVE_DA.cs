using Entidades.Helpers;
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
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_MAE_ROL_PREGUNTA_PVE_DA : BaseConexion
    {
        public List<T_MAE_ROL_PREGUNTA_PVE> prd_Search_Rol_Pregunta_Pve(T_MAE_ROL_PREGUNTA_PVE p_Mae_Rol_Pregunta_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEARCH_ROL_PREGUNTA_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Rol_Pregunta_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Rol_Pregunta_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Rol_Pregunta_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ROL_PREGUNTA_PVE> l_Mae_Rol_Pregunta_Pve = new List<T_MAE_ROL_PREGUNTA_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ROL_PREGUNTA_PVE o_Mae_Rol_Pregunta_Pve = new T_MAE_ROL_PREGUNTA_PVE();
                        o_Mae_Rol_Pregunta_Pve.XID_ROL_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ROL_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Rol_Pregunta_Pve.COD_ROL_PREGUNTA = DataUtil.ObjectToString(dr["COD_ROL_PREGUNTA"]);
                        o_Mae_Rol_Pregunta_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Rol_Pregunta_Pve.URL_IMAGEN = DataUtil.ObjectToString(dr["URL_IMAGEN"]);
                        o_Mae_Rol_Pregunta_Pve.FLG_IMAGEN = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_IMAGEN"]));
                        o_Mae_Rol_Pregunta_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Rol_Pregunta_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Mae_Rol_Pregunta_Pve.Add(o_Mae_Rol_Pregunta_Pve);
                    }

                    cn.Close();

                    return l_Mae_Rol_Pregunta_Pve;
                }
            }
        }

        public T_MAE_ROL_PREGUNTA_PVE prd_Get_Rol_Pregunta_Pve(string XID_ROL_PREGUNTA_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_ROL_PREGUNTA_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Rol_Pregunta_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_ROL_PREGUNTA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Rol_Pregunta_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_ROL_PREGUNTA_PVE o_Mae_Rol_Pregunta_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Rol_Pregunta_Pve = new T_MAE_ROL_PREGUNTA_PVE();
                        o_Mae_Rol_Pregunta_Pve.XID_ROL_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ROL_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Rol_Pregunta_Pve.COD_ROL_PREGUNTA = DataUtil.ObjectToString(dr["COD_ROL_PREGUNTA"]);
                        o_Mae_Rol_Pregunta_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Rol_Pregunta_Pve.URL_IMAGEN = DataUtil.ObjectToString(dr["URL_IMAGEN"]);
                        o_Mae_Rol_Pregunta_Pve.FLG_IMAGEN = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_IMAGEN"]));
                        o_Mae_Rol_Pregunta_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Rol_Pregunta_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Rol_Pregunta_Pve(T_MAE_ROL_PREGUNTA_PVE o_Mae_Rol_Pregunta_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_INSERT_ROL_PREGUNTA_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Cod_Rol_Pregunta", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Mae_Rol_Pregunta_Pve.COD_ROL_PREGUNTA);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Rol_Pregunta_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Url_Imagen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Rol_Pregunta_Pve.URL_IMAGEN;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Rol_Pregunta_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Rol_Pregunta_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Rol_Pregunta_Pve(T_MAE_ROL_PREGUNTA_PVE o_Mae_Rol_Pregunta_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_ROL_PREGUNTA_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Rol_Pregunta_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Rol_Pregunta_Pve.XID_ROL_PREGUNTA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Cod_Rol_Pregunta", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Mae_Rol_Pregunta_Pve.COD_ROL_PREGUNTA);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Rol_Pregunta_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Url_Imagen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Rol_Pregunta_Pve.URL_IMAGEN;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Rol_Pregunta_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Rol_Pregunta_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Rol_Pregunta_Pve.FEC_ACT;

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

        public List<T_MAE_ROL_PREGUNTA_PVE> prd_Select_Rol_Pregunta_Pve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SELECT_ROL_PREGUNTA_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Rol_Pregunta_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ROL_PREGUNTA_PVE> l_Mae_Rol_Pregunta_Pve = new List<T_MAE_ROL_PREGUNTA_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ROL_PREGUNTA_PVE o_Mae_Rol_Pregunta_Pve = new T_MAE_ROL_PREGUNTA_PVE();
                        o_Mae_Rol_Pregunta_Pve.XID_ROL_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ROL_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Rol_Pregunta_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Rol_Pregunta_Pve.Add(o_Mae_Rol_Pregunta_Pve);
                    }

                    cn.Close();

                    return l_Mae_Rol_Pregunta_Pve;
                }
            }
        }
    }
}
