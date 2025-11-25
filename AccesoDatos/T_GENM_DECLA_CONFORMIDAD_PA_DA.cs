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
    public class T_GENM_DECLA_CONFORMIDAD_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar las declaraciones de conformidades*/
        public List<T_GENM_DECLA_CONFORMIDAD_PA> prd_pagina_decla_conformidad_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_dec_conf_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Declaconformidadpa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DECLA_CONFORMIDAD_PA> l_GENM_DECLACONFORMIDADPA = new List<T_GENM_DECLA_CONFORMIDAD_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DECLA_CONFORMIDAD_PA o_TGENM_DECLACONFORMIDADPA = new T_GENM_DECLA_CONFORMIDAD_PA();
                        o_TGENM_DECLACONFORMIDADPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DECLACONFORMIDADPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_DECLACONFORMIDADPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        o_TGENM_DECLACONFORMIDADPA.XDECLACONFORMIDADPA = CShrapEncryption.EncryptString(dr["ID_DECLA_CONFORMIDAD_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_DECLACONFORMIDADPA.Add(o_TGENM_DECLACONFORMIDADPA);
                    }

                    cn.Close();
                    return l_GENM_DECLACONFORMIDADPA;

                }
            }
        }
        /*Permite listar las declaraciones de conformidades*/
        public List<T_GEND_ITEM_CONFORMIDAD_PA> prd_select_decla_conformidad()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_decla_conformidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_Declaracion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ITEM_CONFORMIDAD_PA> l_GENM_DECLACONFORMIDADPA = new List<T_GEND_ITEM_CONFORMIDAD_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ITEM_CONFORMIDAD_PA o_TGENM_DECLACONFORMIDADPA = new T_GEND_ITEM_CONFORMIDAD_PA();
                        o_TGENM_DECLACONFORMIDADPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DECLACONFORMIDADPA.XDECLACONFORMIDADPA = CShrapEncryption.EncryptString(dr["ID_DECLA_CONFORMIDAD_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_DECLACONFORMIDADPA.Add(o_TGENM_DECLACONFORMIDADPA);
                    }

                    cn.Close();
                    return l_GENM_DECLACONFORMIDADPA;

                }
            }
        }
        /*Permite listra las declaraciones de conformidades por el identificador propio de las declaraciones de conformidades*/
        public T_GENM_DECLA_CONFORMIDAD_PA prd_detalle_decla_conformidad_pa(T_GENM_DECLA_CONFORMIDAD_PA o_TGENM_DECLACONFORMIDADPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_dec_conf_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdDeclaconformidadpa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DECLACONFORMIDADPA.XDECLACONFORMIDADPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Declaconformidadpa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DECLA_CONFORMIDAD_PA obj_TGENM_DECLACONFORMIDADPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_DECLACONFORMIDADPA = new T_GENM_DECLA_CONFORMIDAD_PA();
                        obj_TGENM_DECLACONFORMIDADPA.ID_DECLA_CONFORMIDAD_PA = 0;
                        obj_TGENM_DECLACONFORMIDADPA.XDECLACONFORMIDADPA = CShrapEncryption.EncryptString(dr["ID_DECLA_CONFORMIDAD_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_DECLACONFORMIDADPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGENM_DECLACONFORMIDADPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_DECLACONFORMIDADPA;
                }
            }
        }
        /*Permite insertar las declaraciones de conformidades*/
        public Dictionary<string, object> prd_inserta_decla_conformidad_pa(T_GENM_DECLA_CONFORMIDAD_PA o_TGENM_DECLACONFORMIDADPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_dec_conf_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DECLACONFORMIDADPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DECLACONFORMIDADPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DECLACONFORMIDADPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DECLACONFORMIDADPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DECLACONFORMIDADPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DECLACONFORMIDADPA.FEC_ACT;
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
        /*Permite actualizar las declaraciones de conformidades*/
        public Dictionary<string, object> prd_actualiza_decla_conformidad_pa(T_GENM_DECLA_CONFORMIDAD_PA o_TGENM_DECLACONFORMIDADPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_dec_conf_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdDeclaconformidadpa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DECLACONFORMIDADPA.XDECLACONFORMIDADPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DECLACONFORMIDADPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DECLACONFORMIDADPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DECLACONFORMIDADPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DECLACONFORMIDADPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DECLACONFORMIDADPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DECLACONFORMIDADPA.FEC_ACT;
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
