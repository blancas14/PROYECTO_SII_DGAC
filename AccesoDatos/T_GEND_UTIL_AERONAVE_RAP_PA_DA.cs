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
    public class T_GEND_UTIL_AERONAVE_RAP_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GEND_UTIL_AERONAVE_RAP_PA> prd_select_rap_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_rap_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_UTIL_AERONAVE_RAP_PA> l_GEND_POSICIONHELICESPA = new List<T_GEND_UTIL_AERONAVE_RAP_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_UTIL_AERONAVE_RAP_PA o_TGEND_POSICIONHELICESPA = new T_GEND_UTIL_AERONAVE_RAP_PA();
                        o_TGEND_POSICIONHELICESPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONHELICESPA.XUTIL_AERONAVE_RAP_PA = CShrapEncryption.EncryptString(dr["ID_UTIL_AERONAVE_RAP_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GEND_POSICIONHELICESPA.Add(o_TGEND_POSICIONHELICESPA);
                    }

                    cn.Close();
                    return l_GEND_POSICIONHELICESPA;
                }
            }
        }

        public List<T_GEND_UTIL_AERONAVE_RAP_PA> prd_pagina_util_aer_rap_pa(string Filtro_Tipo_Rap, string Filtro_Rap, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_util_aer_rap_pa", cn))
                {
                    string DATO = Filtro_Rap.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Rap.ToString().Trim(), VariablesWeb.AuthKey);
                    string TIPOPA = Filtro_Tipo_Rap.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Filtro_Tipo_Rap.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Tipo_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(TIPOPA);
                    cmd.Parameters.Add("In_Filtro_Rap", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(DATO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_UtilAeronaveRap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_UTIL_AERONAVE_RAP_PA> l_GEND_UTILAERRAP = new List<T_GEND_UTIL_AERONAVE_RAP_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_UTIL_AERONAVE_RAP_PA o_TGEND_UTILAERRAP = new T_GEND_UTIL_AERONAVE_RAP_PA();
                        o_TGEND_UTILAERRAP.XUTIL_AERONAVE_RAP_PA = CShrapEncryption.EncryptString(dr["ID_UTIL_AERONAVE_RAP_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_UTILAERRAP.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_UTILAERRAP.XDESRAP = dr["DESCRIPCIONRAP"].ToString().Trim();
                        o_TGEND_UTILAERRAP.XDESTIPOPA = dr["DES_TIPO_PA"].ToString().Trim();
                        o_TGEND_UTILAERRAP.XRAP = CShrapEncryption.EncryptString(dr["ID_RAP"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_UTILAERRAP.XID_TIPO_PARQUE_AEREO = CShrapEncryption.EncryptString(dr["ID_TIPO_PARQUE_AEREO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_UTILAERRAP.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGEND_UTILAERRAP.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GEND_UTILAERRAP.Add(o_TGEND_UTILAERRAP);
                    }

                    cn.Close();
                    return l_GEND_UTILAERRAP;
                }
            }
        }

        public T_GEND_UTIL_AERONAVE_RAP_PA prd_detalle_util_aer_rap_pa(T_GEND_UTIL_AERONAVE_RAP_PA o_TGEND_UTILAERRAP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_util_aer_rap_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdUtilAeronaveRap", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_UTILAERRAP.XUTIL_AERONAVE_RAP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_UtilAeronaveRap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_UTIL_AERONAVE_RAP_PA obj_TGEND_UTILAERRAP = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_UTILAERRAP = new T_GEND_UTIL_AERONAVE_RAP_PA();
                        obj_TGEND_UTILAERRAP.ID_UTIL_AERONAVE_RAP_PA = 0;
                        obj_TGEND_UTILAERRAP.XUTIL_AERONAVE_RAP_PA = CShrapEncryption.EncryptString(dr["ID_UTIL_AERONAVE_RAP_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_UTILAERRAP.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGEND_UTILAERRAP.XRAP = CShrapEncryption.EncryptString(dr["ID_RAP"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_UTILAERRAP.XID_TIPO_PARQUE_AEREO = CShrapEncryption.EncryptString(dr["ID_TIPO_PARQUE_AEREO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_UTILAERRAP.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGEND_UTILAERRAP;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_util_aer_rap_pa(T_GEND_UTIL_AERONAVE_RAP_PA o_TGEND_UTILAERRAP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_util_aer_rap_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Parque_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_UTILAERRAP.XID_TIPO_PARQUE_AEREO, VariablesWeb.AuthKey); 
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_UTILAERRAP.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_UTILAERRAP.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_UTILAERRAP.FEC_REG;
                    cmd.Parameters.Add("In_IdRap", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_UTILAERRAP.XRAP, VariablesWeb.AuthKey);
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

        public Dictionary<string, object> prd_actualiza_util_aer_rap_pa(T_GEND_UTIL_AERONAVE_RAP_PA o_TGEND_UTILAERRAP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_util_aer_rap_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdUtilAeronaveRap", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_UTILAERRAP.XUTIL_AERONAVE_RAP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Parque_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_UTILAERRAP.XID_TIPO_PARQUE_AEREO, VariablesWeb.AuthKey); 
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_UTILAERRAP.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_UTILAERRAP.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_UTILAERRAP.FEC_ACT;
                    cmd.Parameters.Add("In_IdRap", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_UTILAERRAP.XRAP, VariablesWeb.AuthKey);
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

        public List<T_GEND_UTIL_AERONAVE_RAP_PA> prd_select_rap_pa_i()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_rap_pa_i", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_UTIL_AERONAVE_RAP_PA> l_GEND_POSICIONHELICESPA = new List<T_GEND_UTIL_AERONAVE_RAP_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_UTIL_AERONAVE_RAP_PA o_TGEND_POSICIONHELICESPA = new T_GEND_UTIL_AERONAVE_RAP_PA();
                        o_TGEND_POSICIONHELICESPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONHELICESPA.XUTIL_AERONAVE_RAP_PA = CShrapEncryption.EncryptString(dr["ID_UTIL_AERONAVE_RAP_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GEND_POSICIONHELICESPA.Add(o_TGEND_POSICIONHELICESPA);
                    }

                    cn.Close();
                    return l_GEND_POSICIONHELICESPA;
                }
            }
        }

    }
}
