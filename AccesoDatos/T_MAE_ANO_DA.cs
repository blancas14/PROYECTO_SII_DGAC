using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_MAE_ANO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_ANO> prd_pagina_Ano(string Filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_pagina_ano", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim();
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ANO> l_MAE_ANO = new List<T_MAE_ANO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_TMAE_ANO = new T_MAE_ANO();
                        o_TMAE_ANO.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_ANO.DESC_ANIO = dr["DESC_ANIO"].ToString().Trim();
                        o_TMAE_ANO.DESC_DECENIO = dr["DESC_DECENIO"].ToString().Trim();
                        o_TMAE_ANO.COLOR = dr["COLOR"].ToString().Trim();
                        o_TMAE_ANO.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_TMAE_ANO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim())); ;
                        l_MAE_ANO.Add(o_TMAE_ANO);
                    }

                    cn.Close();
                    return l_MAE_ANO;

                }
            }
        }

        /*Permite insertar los registros de Año*/
        public Dictionary<string, object> prd_inserta_Ano(T_MAE_ANO o_TMAE_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_anio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ANO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Desc_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ANO.DESC_ANIO;
                    cmd.Parameters.Add("In_Desc_Decenio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ANO.DESC_DECENIO;
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ANO.COLOR;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_ANO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ANO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ANO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ANO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ANO.FEC_ACT;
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

        /*Permite listar los registros del Helipuerto por el identificador propio del Helipuerto*/
        public T_MAE_ANO prd_detalle_Ano(T_MAE_ANO o_MAE_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_detalle_anio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_anio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_ANO.XANO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_ANO obj_TMAE_ANO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_ANO = new T_MAE_ANO();
                        obj_TMAE_ANO.ID_ANO = 0;
                        obj_TMAE_ANO.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_ANO.DESC_ANIO = dr["DESC_ANIO"].ToString().Trim();
                        obj_TMAE_ANO.DESC_DECENIO = dr["DESC_DECENIO"].ToString().Trim();
                        obj_TMAE_ANO.COLOR = dr["COLOR"].ToString().Trim();
                        obj_TMAE_ANO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_ANO;

                }
            }
        }

        /*Permite actualizar los registros del aeródromo*/
        public Dictionary<string, object> prd_actualiza_ano(T_MAE_ANO o_TMAE_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_actualiza_anio", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_anio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_ANO.XANO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ANO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Desc_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ANO.DESC_ANIO;
                    cmd.Parameters.Add("In_Desc_Decenio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ANO.DESC_DECENIO;
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_ANO.COLOR;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_ANO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ANO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ANO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_ANO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_ANO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_MAE_ANO> prd_cb_Ano()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_select_cb_anho", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_anho", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ANO> l_MAE_ANO = new List<T_MAE_ANO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_TMAE_ANO = new T_MAE_ANO();
                        o_TMAE_ANO.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_TMAE_ANO.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ANO.Add(o_TMAE_ANO);
                    }

                    cn.Close();
                    return l_MAE_ANO;

                }
            }
        }
    }
}
