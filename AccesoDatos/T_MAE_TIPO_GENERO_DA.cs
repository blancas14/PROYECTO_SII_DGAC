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
    public class T_MAE_TIPO_GENERO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar el tipo de género*/
        public List<T_MAE_TIPO_GENERO> prd_pagina_tipo_genero(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_tipo_genero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipogenero", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_GENERO> l_MAE_TIPO_GENERO = new List<T_MAE_TIPO_GENERO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_GENERO o_TMAE_TIPOGENERO = new T_MAE_TIPO_GENERO();
                        o_TMAE_TIPOGENERO.XTIPOGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPOGENERO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPOGENERO.ID_TIPO_GENERO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_GENERO"]);
                        o_TMAE_TIPOGENERO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPOGENERO.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());

                        //PARA LOS CONTACTOS
                        o_TMAE_TIPOGENERO.XID_CGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_MAE_TIPO_GENERO.Add(o_TMAE_TIPOGENERO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_GENERO;

                }
            }
        }

        /*Permite listar el tipo de género por el identificador del tipo de género*/
        public T_MAE_TIPO_GENERO prd_detalle_tipo_genero(T_MAE_TIPO_GENERO o_TMAE_TIPOGENERO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_tipo_genero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipogenero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPOGENERO.XTIPOGENERO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipogenero", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_GENERO obj_TMAE_TIPOGENERO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPOGENERO = new T_MAE_TIPO_GENERO();
                        obj_TMAE_TIPOGENERO.ID_TIPO_GENERO = 0;
                        obj_TMAE_TIPOGENERO.XTIPOGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPOGENERO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPOGENERO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPOGENERO;

                }
            }
        }
        /*Permite insertar el tipo de género*/
        public Dictionary<string, object> prd_inserta_tipo_genero(T_MAE_TIPO_GENERO o_TMAE_TIPOGENERO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_tipo_genero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOGENERO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPOGENERO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOGENERO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOGENERO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOGENERO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOGENERO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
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
        /*Permite actualizar el tipo de género*/
        public Dictionary<string, object> prd_actualiza_tipo_genero(T_MAE_TIPO_GENERO o_TMAE_TIPOGENERO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_tipo_genero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipogenero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPOGENERO.XTIPOGENERO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOGENERO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPOGENERO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOGENERO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOGENERO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOGENERO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOGENERO.FEC_ACT;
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
    }
}
