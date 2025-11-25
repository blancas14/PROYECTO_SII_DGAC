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
    public class T_MAE_IDENT_DISCO_LIMITANTE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_IDENT_DISCO_LIMITANTE_PA> prd_select_disco_limitante_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_disco_limitante_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_DiscoLimitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_IDENT_DISCO_LIMITANTE_PA> l_T_Mae_Ident_Disco_Limitante_PA = new List<T_MAE_IDENT_DISCO_LIMITANTE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_IDENT_DISCO_LIMITANTE_PA o_T_Mae_Ident_Disco_Limitante_PA = new T_MAE_IDENT_DISCO_LIMITANTE_PA();
                        o_T_Mae_Ident_Disco_Limitante_PA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Mae_Ident_Disco_Limitante_PA.XIDENT_DISCO_LIMITANTE_PA = CShrapEncryption.EncryptString(dr["ID_IDENT_DISCO_LIMITANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Mae_Ident_Disco_Limitante_PA.Add(o_T_Mae_Ident_Disco_Limitante_PA);
                    }

                    cn.Close();
                    return l_T_Mae_Ident_Disco_Limitante_PA;
                }
            }
        }

        public List<T_MAE_IDENT_DISCO_LIMITANTE_PA> prd_pagina_disco_limitante_pa(string In_Filtro, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_disco_limitante_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Filtro.ToString().Trim().ToUpper();                    
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Disco_Limitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_IDENT_DISCO_LIMITANTE_PA> l_MAE_DISCO_LIMITANTE = new List<T_MAE_IDENT_DISCO_LIMITANTE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_IDENT_DISCO_LIMITANTE_PA o_TMAE_DISCO_LIMITANTE = new T_MAE_IDENT_DISCO_LIMITANTE_PA();
                        o_TMAE_DISCO_LIMITANTE.XIDENT_DISCO_LIMITANTE_PA = CShrapEncryption.EncryptString(dr["ID_IDENT_DISCO_LIMITANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_DISCO_LIMITANTE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_DISCO_LIMITANTE.DESCRIPCION_DETALLE = dr["DESCRIPCION_DETALLE"].ToString().Trim();
                        o_TMAE_DISCO_LIMITANTE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_DISCO_LIMITANTE.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_MAE_DISCO_LIMITANTE.Add(o_TMAE_DISCO_LIMITANTE);
                    }

                    cn.Close();
                    return l_MAE_DISCO_LIMITANTE;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_disco_limitante_pa(T_MAE_IDENT_DISCO_LIMITANTE_PA o_TMAE_IDENT_DISCO_LIMITANTE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_disco_limitante_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_IDENT_DISCO_LIMITANTE_PA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_Detalle", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_IDENT_DISCO_LIMITANTE_PA.DESCRIPCION_DETALLE.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_IDENT_DISCO_LIMITANTE_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_IDENT_DISCO_LIMITANTE_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_IDENT_DISCO_LIMITANTE_PA.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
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

        public Dictionary<string, object> prd_actual_disco_limit_pa(T_MAE_IDENT_DISCO_LIMITANTE_PA o_TMAE_IDENT_DISCO_LIMITANTE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actual_disco_limit_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ident_Disco_limitante_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_IDENT_DISCO_LIMITANTE_PA.XIDENT_DISCO_LIMITANTE_PA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_IDENT_DISCO_LIMITANTE_PA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_Detalle", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_IDENT_DISCO_LIMITANTE_PA.DESCRIPCION_DETALLE.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_IDENT_DISCO_LIMITANTE_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_IDENT_DISCO_LIMITANTE_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_IDENT_DISCO_LIMITANTE_PA.FEC_ACT;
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

        public T_MAE_IDENT_DISCO_LIMITANTE_PA prd_detalle_dis_limit_pa(T_MAE_IDENT_DISCO_LIMITANTE_PA o_TMAE_IDENT_DISCO_LIMITANTE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_dis_limit_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ident_Disco_limitante_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_IDENT_DISCO_LIMITANTE_PA.XIDENT_DISCO_LIMITANTE_PA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Disco_Limitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_IDENT_DISCO_LIMITANTE_PA obj_TMAE_IDENT_DISCO_LIMITANTE_PA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_IDENT_DISCO_LIMITANTE_PA = new T_MAE_IDENT_DISCO_LIMITANTE_PA();
                        obj_TMAE_IDENT_DISCO_LIMITANTE_PA.ID_IDENT_DISCO_LIMITANTE_PA = 0;
                        obj_TMAE_IDENT_DISCO_LIMITANTE_PA.XIDENT_DISCO_LIMITANTE_PA = CShrapEncryption.EncryptString(dr["ID_IDENT_DISCO_LIMITANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_IDENT_DISCO_LIMITANTE_PA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_IDENT_DISCO_LIMITANTE_PA.DESCRIPCION_DETALLE = dr["DESCRIPCION_DETALLE"].ToString().Trim();
                        obj_TMAE_IDENT_DISCO_LIMITANTE_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_IDENT_DISCO_LIMITANTE_PA;

                }
            }
        }
    }
}
