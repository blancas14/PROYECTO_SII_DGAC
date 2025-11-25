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
    public class T_MAE_ESFERA_INSTRUCCION_DA : BaseConexion
    {
        public List<T_MAE_ESFERA_INSTRUCCION> prd_lista_esfera()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_lista_esfera", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Curso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESFERA_INSTRUCCION> l_t_Mae_Esfera = new List<T_MAE_ESFERA_INSTRUCCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESFERA_INSTRUCCION o_MAE_ESFERA = new T_MAE_ESFERA_INSTRUCCION();
                        o_MAE_ESFERA.ID_ESFERA_INSTRUCCION = Convert.ToInt32(dr["ID_ESFERA_INSTRUCCION"].ToString().Trim());
                        o_MAE_ESFERA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_ESFERA.XID_ESFERA_INSTRUCCION = CShrapEncryption.EncryptString(dr["ID_ESFERA_INSTRUCCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_ESFERA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_t_Mae_Esfera.Add(o_MAE_ESFERA);
                    }

                    cn.Close();
                    return l_t_Mae_Esfera;

                }
            }
        }

        public List<T_MAE_ESFERA_INSTRUCCION> prd_pagina_esfera(string In_Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_pagina_esfera", cn))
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

                    List<T_MAE_ESFERA_INSTRUCCION> T_MAE_INSTRUCCION = new List<T_MAE_ESFERA_INSTRUCCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESFERA_INSTRUCCION o_T_MAE_INSTRUCCION = new T_MAE_ESFERA_INSTRUCCION();
                        o_T_MAE_INSTRUCCION.XID_ESFERA_INSTRUCCION = CShrapEncryption.EncryptString(dr["ID_ESFERA_INSTRUCCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_INSTRUCCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_INSTRUCCION.ABREVIATURA = dr["ABREVIATURA"].ToString().Trim();
                        o_T_MAE_INSTRUCCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_INSTRUCCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        T_MAE_INSTRUCCION.Add(o_T_MAE_INSTRUCCION);
                    }

                    cn.Close();
                    return T_MAE_INSTRUCCION;
                }
            }
        }

        public T_MAE_ESFERA_INSTRUCCION prd_detalle_instruccion(T_MAE_ESFERA_INSTRUCCION o_MAE_INSTRUCCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_detalle_instruccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Instruccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_INSTRUCCION.XID_ESFERA_INSTRUCCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_ESFERA_INSTRUCCION obj_TMAE_INSTRUCCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_INSTRUCCION = new T_MAE_ESFERA_INSTRUCCION();
                        obj_TMAE_INSTRUCCION.ID_ESFERA_INSTRUCCION = 0;
                        obj_TMAE_INSTRUCCION.XID_ESFERA_INSTRUCCION = CShrapEncryption.EncryptString(dr["ID_ESFERA_INSTRUCCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_INSTRUCCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_INSTRUCCION.ABREVIATURA = dr["ABREVIATURA"].ToString().Trim();
                        obj_TMAE_INSTRUCCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_INSTRUCCION;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_instruccion(T_MAE_ESFERA_INSTRUCCION o_MAE_ESFERA_INSTRUCCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_inserta_instruccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_ESFERA_INSTRUCCION.DESCRIPCION);
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_ESFERA_INSTRUCCION.ABREVIATURA);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_ESFERA_INSTRUCCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_ESFERA_INSTRUCCION.FEC_REG;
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

        public Dictionary<string, object> prd_update_instruccion(T_MAE_ESFERA_INSTRUCCION o_MAE_ESFERA_INSTRUCCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.prd_update_instruccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Instruccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_MAE_ESFERA_INSTRUCCION.XID_ESFERA_INSTRUCCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_ESFERA_INSTRUCCION.DESCRIPCION);
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_MAE_ESFERA_INSTRUCCION.ABREVIATURA);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_ESFERA_INSTRUCCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_ESFERA_INSTRUCCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_ESFERA_INSTRUCCION.FEC_ACT;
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
