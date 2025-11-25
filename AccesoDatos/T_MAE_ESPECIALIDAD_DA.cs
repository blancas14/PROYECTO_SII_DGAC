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
    public class T_MAE_ESPECIALIDAD_DA : BaseConexion
    {
        public List<T_MAE_ESPECIALIDAD> prd_lista_especialidad()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_lista_especialidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Especialidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESPECIALIDAD> l_t_Mae_Especialidad = new List<T_MAE_ESPECIALIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESPECIALIDAD o_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD();
                        o_MAE_ESPECIALIDAD.ID_ESPECIALIDAD = Convert.ToInt32(dr["ID_ESPECIALIDAD"].ToString().Trim());
                        o_MAE_ESPECIALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_ESPECIALIDAD.XID_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_ESPECIALIDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_t_Mae_Especialidad.Add(o_MAE_ESPECIALIDAD);
                    }

                    cn.Close();
                    return l_t_Mae_Especialidad;

                }
            }
        }

        public List<T_MAE_ESPECIALIDAD> prd_pagina_especialidad(string In_Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_pagina_especialidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESPECIALIDAD> T_MAE_ESPECIALIDAD = new List<T_MAE_ESPECIALIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESPECIALIDAD o_T_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD();
                        o_T_MAE_ESPECIALIDAD.XID_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_ESPECIALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();                        
                        o_T_MAE_ESPECIALIDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_ESPECIALIDAD.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        T_MAE_ESPECIALIDAD.Add(o_T_MAE_ESPECIALIDAD);
                    }

                    cn.Close();
                    return T_MAE_ESPECIALIDAD;
                }
            }
        }

        public T_MAE_ESPECIALIDAD prd_detalle_especialidad(T_MAE_ESPECIALIDAD o_MAE_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_detalle_especialidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_ESPECIALIDAD.XID_ESPECIALIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_ESPECIALIDAD obj_TMAE_ESPECIALIDAD = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD();
                        obj_TMAE_ESPECIALIDAD.ID_ESPECIALIDAD = 0;
                        obj_TMAE_ESPECIALIDAD.XID_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ESPECIALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_ESPECIALIDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_ESPECIALIDAD;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_especialidad(T_MAE_ESPECIALIDAD o_MAE_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_inserta_especialidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_ESPECIALIDAD.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_ESPECIALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_ESPECIALIDAD.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_update_especialidad(T_MAE_ESPECIALIDAD o_MAE_ESPECIALIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_update_especialidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_ESPECIALIDAD.XID_ESPECIALIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_ESPECIALIDAD.DESCRIPCION);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_ESPECIALIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_ESPECIALIDAD.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_ESPECIALIDAD.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_MAE_ESPECIALIDAD> PRD_MSELECT_FUNC_DIR_COORD(int XID_DIRECCION_MTC, int XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_FUNC_DIR_COORD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(XID_DIRECCION_MTC);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(XID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("Out_Cur_Fuciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESPECIALIDAD> T_MAE_ESPECIALIDAD = new List<T_MAE_ESPECIALIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESPECIALIDAD o_T_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD();
                        o_T_MAE_ESPECIALIDAD.XID_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_ESPECIALIDAD.ID_ESPECIALIDAD = DataUtil.ObjectToInt32(dr["ID_ESPECIALIDAD"].ToString());
                        o_T_MAE_ESPECIALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        T_MAE_ESPECIALIDAD.Add(o_T_MAE_ESPECIALIDAD);
                    }

                    cn.Close();
                    return T_MAE_ESPECIALIDAD;
                }
            }
        }
        
        

    }
}
