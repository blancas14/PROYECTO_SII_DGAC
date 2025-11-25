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
    public class T_MAE_TIPO_PRUEBA_SEGURIDAD_DA : BaseConexion
    {
        public List<T_MAE_TIPO_PRUEBA_SEGURIDAD> prd_get_tipo_prueba_seguridad()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_get_tipo_prueba_seguridad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_PRUEBA_SEGURIDAD> l_MAE_TIPO_PRUEBA_SEGURIDAD = new List<T_MAE_TIPO_PRUEBA_SEGURIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_PRUEBA_SEGURIDAD o_MAE_TIPO_PRUEBA_SEGURIDAD = new T_MAE_TIPO_PRUEBA_SEGURIDAD();
                        o_MAE_TIPO_PRUEBA_SEGURIDAD.ID_TIPO_PRUEBA_SEGURIDAD = Convert.ToInt32(dr["ID_TIPO_PRUEBA_SEGURIDAD"].ToString().Trim());
                        o_MAE_TIPO_PRUEBA_SEGURIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_TIPO_PRUEBA_SEGURIDAD.XID_TIPO_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_PRUEBA_SEGURIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_MAE_TIPO_PRUEBA_SEGURIDAD.Add(o_MAE_TIPO_PRUEBA_SEGURIDAD);
                    }

                    cn.Close();
                    return l_MAE_TIPO_PRUEBA_SEGURIDAD;
                }
            }
        }

        public List<T_MAE_TIPO_PRUEBA_SEGURIDAD> prd_pagina_tipo_prueba_ps(string DESCRIPCION, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_pagina_tipo_prueba_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();                    
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_PS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_PRUEBA_SEGURIDAD> Tipos = new List<T_MAE_TIPO_PRUEBA_SEGURIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_PRUEBA_SEGURIDAD o_TipoInspeccion = new T_MAE_TIPO_PRUEBA_SEGURIDAD();
                        o_TipoInspeccion.XID_TIPO_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_PRUEBA_SEGURIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_TipoInspeccion.ID_TIPO_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_PRUEBA_SEGURIDAD"]);
                        o_TipoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoInspeccion.COLOR = dr["COLOR"].ToString();
                        o_TipoInspeccion.NUMERO = DataUtil.ObjectToIntTryParse(dr["NUMERO"]);
                        o_TipoInspeccion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_TipoInspeccion.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        Tipos.Add(o_TipoInspeccion);
                    }

                    cn.Close();
                    return Tipos;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_tipo_prueba_ps(T_MAE_TIPO_PRUEBA_SEGURIDAD objTipoPrueba)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_tipo_prueba_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoPrueba.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoPrueba.XID_GIRO);
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoPrueba.COLOR);
                    cmd.Parameters.Add("In_Numero", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(objTipoPrueba.NUMERO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objTipoPrueba.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objTipoPrueba.FEC_REG;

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

        public Dictionary<string, object> prd_update_tipo_prueba_ps(T_MAE_TIPO_PRUEBA_SEGURIDAD objTipoPrueba)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_update_tipo_prueba_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objTipoPrueba.XID_TIPO_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoPrueba.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoPrueba.XID_GIRO);
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objTipoPrueba.COLOR);
                    cmd.Parameters.Add("In_Numero", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(objTipoPrueba.NUMERO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objTipoPrueba.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objTipoPrueba.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objTipoPrueba.FEC_ACT;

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

        public T_MAE_TIPO_PRUEBA_SEGURIDAD prd_detalle_tipo_prueba(T_MAE_TIPO_PRUEBA_SEGURIDAD objTipoPrueba)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_detalle_tipo_prueba", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objTipoPrueba.XID_TIPO_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Prueba", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro_Prueba", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_PRUEBA_SEGURIDAD o_Tipo_Prueba = new T_MAE_TIPO_PRUEBA_SEGURIDAD();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Tipo_Prueba.XID_TIPO_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_TIPO_PRUEBA_SEGURIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD = Convert.ToInt32(dr["ID_TIPO_PRUEBA_SEGURIDAD"]);
                        o_Tipo_Prueba.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Prueba.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        o_Tipo_Prueba.NUMERO = DataUtil.ObjectToIntTryParse(dr["NUMERO"]);
                        o_Tipo_Prueba.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        
                    }

                    List<T_GENM_GIRO> l_Giro = new List<T_GENM_GIRO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Giro.Add(o_Giro);
                    }

                    List<int> l_Giro_Prueba = new List<int>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        l_Giro_Prueba.Add(o_Giro.ID_GIRO);
                    }

                    o_Tipo_Prueba.l_T_GENM_GIRO = l_Giro;
                    o_Tipo_Prueba.ID_GIROS = l_Giro_Prueba;

                    cn.Close();

                    return o_Tipo_Prueba;
                }
            }
        }



    }
}
