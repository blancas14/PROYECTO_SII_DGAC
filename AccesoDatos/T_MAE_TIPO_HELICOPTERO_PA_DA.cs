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
    public class T_MAE_TIPO_HELICOPTERO_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los tipos de helicópteros*/
        public List<T_MAE_TIPO_HELICOPTERO_PA> prd_pagina_tip_helico_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_tip_helico_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipohelicopteropa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_HELICOPTERO_PA> l_MAE_TIPO_HELICOPTERO_PA = new List<T_MAE_TIPO_HELICOPTERO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA = new T_MAE_TIPO_HELICOPTERO_PA();
                        o_TMAE_TIPOHELICOPTEROPA.XTIPOHELICOPTEROPA = CShrapEncryption.EncryptString(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPOHELICOPTEROPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();                        
                        o_TMAE_TIPOHELICOPTEROPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPOHELICOPTEROPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_MAE_TIPO_HELICOPTERO_PA.Add(o_TMAE_TIPOHELICOPTEROPA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_HELICOPTERO_PA;

                }
            }
        }

        /*Permite listar los tipos de helicópteros*/
        public List<T_MAE_TIPO_HELICOPTERO_PA> prd_select_tip_helico_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_tip_helico_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipohelicopteropa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_HELICOPTERO_PA> l_MAE_TIPO_HELICOPTERO_PA = new List<T_MAE_TIPO_HELICOPTERO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA = new T_MAE_TIPO_HELICOPTERO_PA();
                        o_TMAE_TIPOHELICOPTEROPA.XTIPOHELICOPTEROPA = CShrapEncryption.EncryptString(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPOHELICOPTEROPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPOHELICOPTEROPA.ID_TIPO_HELICOPTERO_PA = Convert.ToInt32(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim());
                        l_MAE_TIPO_HELICOPTERO_PA.Add(o_TMAE_TIPOHELICOPTEROPA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_HELICOPTERO_PA;

                }
            }
        }
        /*Permite listar los tipos de helicópteros según el identificador del tipo de helicóptero*/
        public T_MAE_TIPO_HELICOPTERO_PA prd_detalle_tip_helico_pa(T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_tip_helico_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipohelicopteropa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPOHELICOPTEROPA.XTIPOHELICOPTEROPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipohelicopteropa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_HELICOPTERO_PA obj_TMAE_TIPOHELICOPTEROPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPOHELICOPTEROPA = new T_MAE_TIPO_HELICOPTERO_PA();
                        obj_TMAE_TIPOHELICOPTEROPA.ID_TIPO_HELICOPTERO_PA = 0;
                        obj_TMAE_TIPOHELICOPTEROPA.XTIPOHELICOPTEROPA = CShrapEncryption.EncryptString(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPOHELICOPTEROPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPOHELICOPTEROPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPOHELICOPTEROPA;

                }
            }
        }

        /*Permite insertar los tipos de helicópteros*/
        public Dictionary<string, object> prd_inserta_tip_helico_pa(T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_tip_helico_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOHELICOPTEROPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPOHELICOPTEROPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOHELICOPTEROPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOHELICOPTEROPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOHELICOPTEROPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOHELICOPTEROPA.FEC_ACT;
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
        /*Permite actualizar los tipos de helicópteros*/
        public Dictionary<string, object> prd_actualiza_tip_helico_pa(T_MAE_TIPO_HELICOPTERO_PA o_TMAE_TIPOHELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_tip_helico_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipohelicopteropa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPOHELICOPTEROPA.XTIPOHELICOPTEROPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPOHELICOPTEROPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPOHELICOPTEROPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOHELICOPTEROPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOHELICOPTEROPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPOHELICOPTEROPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPOHELICOPTEROPA.FEC_ACT;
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
