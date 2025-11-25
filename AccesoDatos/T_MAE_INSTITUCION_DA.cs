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
    public class T_MAE_INSTITUCION_DA : BaseConexion
    {
        public List<T_MAE_INSTITUCION> prd_lista_institucion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_lista_institucion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Curso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_INSTITUCION> l_t_Mae_Institucion = new List<T_MAE_INSTITUCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_INSTITUCION o_MAE_INSTITUCION = new T_MAE_INSTITUCION();
                        o_MAE_INSTITUCION.ID_INSTITUCION = Convert.ToInt32(dr["ID_INSTITUCION"].ToString().Trim());
                        o_MAE_INSTITUCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_INSTITUCION.XID_INSTITUCION = CShrapEncryption.EncryptString(dr["ID_INSTITUCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_INSTITUCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_t_Mae_Institucion.Add(o_MAE_INSTITUCION);
                    }

                    cn.Close();
                    return l_t_Mae_Institucion;

                }
            }
        }

        public List<T_MAE_INSTITUCION> prd_pagina_institucion(string In_Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_pagina_institucion", cn))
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

                    List<T_MAE_INSTITUCION> T_MAE_INSTITUCION = new List<T_MAE_INSTITUCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_INSTITUCION o_T_MAE_INSTITUCION = new T_MAE_INSTITUCION();
                        o_T_MAE_INSTITUCION.XID_INSTITUCION = CShrapEncryption.EncryptString(dr["ID_INSTITUCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_INSTITUCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_INSTITUCION.ABREVIATURA = dr["ABREVIATURA"].ToString().Trim();
                        o_T_MAE_INSTITUCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_INSTITUCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        T_MAE_INSTITUCION.Add(o_T_MAE_INSTITUCION);
                    }

                    cn.Close();
                    return T_MAE_INSTITUCION;
                }
            }
        }

        public T_MAE_INSTITUCION prd_detalle_institucion(T_MAE_INSTITUCION o_MAE_INSTITUCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_detalle_institucion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Institucion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_INSTITUCION.XID_INSTITUCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_INSTITUCION obj_TMAE_INSTITUCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_INSTITUCION = new T_MAE_INSTITUCION();
                        obj_TMAE_INSTITUCION.ID_INSTITUCION = 0;
                        obj_TMAE_INSTITUCION.XID_INSTITUCION = CShrapEncryption.EncryptString(dr["ID_INSTITUCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_INSTITUCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_INSTITUCION.ABREVIATURA = dr["ABREVIATURA"].ToString().Trim();
                        obj_TMAE_INSTITUCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_INSTITUCION;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_institucion(T_MAE_INSTITUCION o_MAE_INSTITUCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_inserta_institucion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_INSTITUCION.DESCRIPCION);
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_INSTITUCION.ABREVIATURA);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_INSTITUCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_INSTITUCION.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_update_institucion(T_MAE_INSTITUCION o_MAE_INSTITUCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_update_institucion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Institucion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_INSTITUCION.XID_INSTITUCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_INSTITUCION.DESCRIPCION);
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_INSTITUCION.ABREVIATURA);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_INSTITUCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_INSTITUCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_INSTITUCION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

    }
}
