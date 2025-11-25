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
    public class T_MAE_TIPO_VIA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los tipo de vía*/
        public List<T_MAE_TIPO_VIA> prd_pagina_tipo_via(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_tipo_via", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipovia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_VIA> l_MAE_TIPO_VIA = new List<T_MAE_TIPO_VIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_VIA o_TMAE_TIPOVIA = new T_MAE_TIPO_VIA();
                        o_TMAE_TIPOVIA.XTIPOVIA = CShrapEncryption.EncryptString(dr["ID_TIPO_VIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPOVIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPOVIA.NOMENCLATURA = dr["NOMENCLATURA"].ToString().Trim();
                        o_TMAE_TIPOVIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPOVIA.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_MAE_TIPO_VIA.Add(o_TMAE_TIPOVIA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_VIA;

                }
            }
        }

        /*Permite listar los tipos de vía por el identificador propio del tipo de vía*/
        public T_MAE_TIPO_VIA prd_detalle_tipo_via(T_MAE_TIPO_VIA o_TMAE_TIPOVIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_tipo_via", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipovia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPOVIA.XTIPOVIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipovia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_VIA obj_T_MAE_TIPOVIA = null;

                    foreach(DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_MAE_TIPOVIA = new T_MAE_TIPO_VIA();
                        obj_T_MAE_TIPOVIA.ID_TIPO_VIA = 0;
                        obj_T_MAE_TIPOVIA.XTIPOVIA = CShrapEncryption.EncryptString(dr["ID_TIPO_VIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_MAE_TIPOVIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_T_MAE_TIPOVIA.NOMENCLATURA = dr["NOMENCLATURA"].ToString().Trim();
                        obj_T_MAE_TIPOVIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_T_MAE_TIPOVIA;

                }
            }
        }

        /*Permite insertar los tipos de vías*/
        public Dictionary<string, object> prd_inserta_tipo_via(T_MAE_TIPO_VIA o_TMAE_TIPOVIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_tipo_via", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Nomenclatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.NOMENCLATURA.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPOVIA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;
                }
            }
        }

        /*Permite actualizar los tipos de vías*/
        public Dictionary<string, object> prd_actualiza_tipo_via(T_MAE_TIPO_VIA o_TMAE_TIPOVIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_tipo_via", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipovia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPOVIA.XTIPOVIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Nomenclatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.NOMENCLATURA.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPOVIA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOVIA.FEC_ACT;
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

    }
}
