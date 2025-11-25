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
    public class T_MAE_TIPO_DOCUMENTO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar el tipo de documento*/
        public List<T_MAE_TIPO_DOCUMENTO> prd_pagina_tipo_documento(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_tipo_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipodocumento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_TMAE_TIPODOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_TMAE_TIPODOCUMENTO.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPODOCUMENTO.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        o_TMAE_TIPODOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPODOCUMENTO.CARACTERES = Convert.ToInt32(dr["CARACTERES"].ToString().Trim());
                        o_TMAE_TIPODOCUMENTO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPODOCUMENTO.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());

                        //PARA EL CASO DE LOS CONTACTOS
                        o_TMAE_TIPODOCUMENTO.XID_CTDOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_MAE_TIPO_DOCUMENTO.Add(o_TMAE_TIPODOCUMENTO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_DOCUMENTO;

                }
            }

        }
        /*Permite paginar el tipo de documento que esten activos*/
        public List<T_MAE_TIPO_DOCUMENTO> prd_pagina_tipo_documento_Activo(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_select_tipo_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipodocumento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_TMAE_TIPODOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_TMAE_TIPODOCUMENTO.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPODOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPODOCUMENTO.CARACTERES = Convert.ToInt32(dr["CARACTERES"].ToString().Trim());
                        o_TMAE_TIPODOCUMENTO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPODOCUMENTO.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_MAE_TIPO_DOCUMENTO.Add(o_TMAE_TIPODOCUMENTO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_DOCUMENTO;

                }
            }

        }
        /*Permite listar el tipo de documento por el identificador del tipo de documento*/
        public T_MAE_TIPO_DOCUMENTO prd_detalle_tipo_documento(T_MAE_TIPO_DOCUMENTO o_TMAE_TIPODOCUMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_tipo_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipodocumento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPODOCUMENTO.XTIPODOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipodocumento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_DOCUMENTO obj_TMAE_TIPODOCUMENTO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPODOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        obj_TMAE_TIPODOCUMENTO.ID_TIPO_DOCUMENTO = 0;
                        obj_TMAE_TIPODOCUMENTO.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPODOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPODOCUMENTO.CARACTERES = Convert.ToInt32(dr["CARACTERES"].ToString().Trim());
                        obj_TMAE_TIPODOCUMENTO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPODOCUMENTO;

                }
            }
        }
        /*Permite insertar el tipo de documento*/
        public Dictionary<string, object> prd_inserta_tipo_documento(T_MAE_TIPO_DOCUMENTO o_TMAE_TIPODOCUMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_tipo_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Caracteres", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.CARACTERES;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPODOCUMENTO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.FEC_ACT;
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
        /*Permite actualizar el tipo de documento*/
        public Dictionary<string, object> prd_actualiza_tipo_documento(T_MAE_TIPO_DOCUMENTO o_TMAE_TIPODOCUMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_tipo_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipodocumento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPODOCUMENTO.XTIPODOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.DESCRIPCION.ToUpper(); 
                    cmd.Parameters.Add("In_Caracteres", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.CARACTERES;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPODOCUMENTO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPODOCUMENTO.FEC_ACT;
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

        public List<T_MAE_TIPO_DOCUMENTO> prd_select_tipo_docu_eval()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_select_tipo_docu_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Docu_Eval", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_TMAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_TMAE_TIPO_DOCUMENTO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_HOSPITAL"].ToString().Trim());
                        o_TMAE_TIPO_DOCUMENTO.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_HOSPITAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_DOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_DOCUMENTO.Add(o_TMAE_TIPO_DOCUMENTO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_DOCUMENTO;
                }
            }
        }

        public List<T_MAE_TIPO_DOCUMENTO> prd_cb_tipo_documento()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_cb_tipo_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipodocumento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_TMAE_TIPODOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_TMAE_TIPODOCUMENTO.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPODOCUMENTO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"].ToString().Trim());
                        o_TMAE_TIPODOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPODOCUMENTO.CARACTERES = Convert.ToInt32(dr["CARACTERES"].ToString().Trim());
                        o_TMAE_TIPODOCUMENTO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));

                        //PARA EL CASO DE LOS CONTACTOS
                        o_TMAE_TIPODOCUMENTO.XID_CTDOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_MAE_TIPO_DOCUMENTO.Add(o_TMAE_TIPODOCUMENTO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_DOCUMENTO;

                }
            }

        }

    }
}