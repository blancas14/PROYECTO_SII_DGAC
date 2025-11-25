using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_UNIDAD_MEDIDA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        
        /*Permite listar las unidades de medida*/
        public List<T_MAE_UNIDAD_MEDIDA> prd_select_unidad_medida()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_unidad_medida", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Unidad_Medida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_UNIDAD_MEDIDA> l_GEND_POSICIONHELICESPA = new List<T_MAE_UNIDAD_MEDIDA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_T_Mae_Unidad_Medida = new T_MAE_UNIDAD_MEDIDA();
                        o_T_Mae_Unidad_Medida.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Mae_Unidad_Medida.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        o_T_Mae_Unidad_Medida.XTIPOUNIDADMEDIDA = CShrapEncryption.EncryptString(dr["ID_TIPO_UNIDAD_MEDIDA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Unidad_Medida.XUNIDAD_MEDIDA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GEND_POSICIONHELICESPA.Add(o_T_Mae_Unidad_Medida);
                    }

                    cn.Close();
                    return l_GEND_POSICIONHELICESPA;
                }
            }
        }

        /*Permite paginar las unidades de medida*/
        public List<T_MAE_UNIDAD_MEDIDA> prd_pagina_unidad_medida(string Filtro_Descripcion, string Filtro_Tipo_Unidad_Medida, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_unidad_medida", cn))
                {
                    string DATO = Filtro_Tipo_Unidad_Medida.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Tipo_Unidad_Medida.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Tipo_Unidad_Medida", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(DATO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Unidadmedida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_UNIDAD_MEDIDA> l_MAE_UNIDADMEDIDA = new List<T_MAE_UNIDAD_MEDIDA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDADMEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDADMEDIDA.XUNIDAD_MEDIDA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_UNIDADMEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDADMEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        o_TMAE_UNIDADMEDIDA.DESTIPOUNIDADMEDIDA = dr["DESTIPOUNIDADMEDIDA"].ToString().Trim();
                        o_TMAE_UNIDADMEDIDA.XTIPOUNIDADMEDIDA = CShrapEncryption.EncryptString(dr["ID_TIPO_UNIDAD_MEDIDA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_UNIDADMEDIDA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_UNIDADMEDIDA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_UNIDADMEDIDA.Add(o_TMAE_UNIDADMEDIDA);
                    }

                    cn.Close();
                    return l_MAE_UNIDADMEDIDA;
                }
            }
        }

        /*Permite listar las unidades de medida por el identificador propio de la unidad de medida*/
        public T_MAE_UNIDAD_MEDIDA prd_detalle_unidad_medida(T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDADMEDIDA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_unidad_medida", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdUnidadmedida", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_UNIDADMEDIDA.XUNIDAD_MEDIDA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Unidadmedida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_UNIDAD_MEDIDA obj_TMAE_UNIDADMEDIDA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_UNIDADMEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        obj_TMAE_UNIDADMEDIDA.ID_UNIDAD_MEDIDA = 0;
                        obj_TMAE_UNIDADMEDIDA.XUNIDAD_MEDIDA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_UNIDADMEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_UNIDADMEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        obj_TMAE_UNIDADMEDIDA.XTIPOUNIDADMEDIDA = CShrapEncryption.EncryptString(dr["ID_TIPO_UNIDAD_MEDIDA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_UNIDADMEDIDA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_UNIDADMEDIDA;

                }
            }
        }

        /*Permite insertar las unidades de medidas*/
        public Dictionary<string, object> prd_inserta_unidad_medida(T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDADMEDIDA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_unidad_medida", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Uni_Medida", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.UNI_MEDIDA.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_UNIDADMEDIDA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.FEC_ACT;
                    cmd.Parameters.Add("In_IdTipounidadmedida", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_UNIDADMEDIDA.XTIPOUNIDADMEDIDA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite actualizar las unidades de medida*/
        public Dictionary<string, object> prd_actualiza_unidad_medida(T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDADMEDIDA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_unidad_medida", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdUnidadmedida", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_UNIDADMEDIDA.XUNIDAD_MEDIDA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Uni_Medida", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.UNI_MEDIDA.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_UNIDADMEDIDA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDADMEDIDA.FEC_ACT;
                    cmd.Parameters.Add("In_IdTipounidadmedida", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_UNIDADMEDIDA.XTIPOUNIDADMEDIDA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }


    }
}
