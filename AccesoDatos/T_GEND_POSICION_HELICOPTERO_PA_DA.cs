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
    public class T_GEND_POSICION_HELICOPTERO_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GEND_POSICION_HELICOPTERO_PA> prd_pagina_posicion_helicoptero_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_pagina_pos_helico_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Posicionhelicopteropa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_POSICION_HELICOPTERO_PA> l_GEND_POSICIONHELICOPTEROPA = new List<T_GEND_POSICION_HELICOPTERO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_POSICION_HELICOPTERO_PA o_TGEND_POSICIONHELICOPTEROPA = new T_GEND_POSICION_HELICOPTERO_PA();
                        o_TGEND_POSICIONHELICOPTEROPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONHELICOPTEROPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGEND_POSICIONHELICOPTEROPA.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        o_TGEND_POSICIONHELICOPTEROPA.XPOSICIONHELICOPTEROPA = CShrapEncryption.EncryptString(dr["ID_POSICION_HELICOPTERO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GEND_POSICIONHELICOPTEROPA.Add(o_TGEND_POSICIONHELICOPTEROPA);
                    }

                    cn.Close();
                    return l_GEND_POSICIONHELICOPTEROPA;
                }
            }
        }
        public List<T_GEND_POSICION_HELICOPTERO_PA> prd_select_pos_helico_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_pos_helico_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Posicionhelicopteropa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_POSICION_HELICOPTERO_PA> l_GEND_POSICIONHELICOPTEROPA = new List<T_GEND_POSICION_HELICOPTERO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_POSICION_HELICOPTERO_PA o_TGEND_POSICIONHELICOPTEROPA = new T_GEND_POSICION_HELICOPTERO_PA();
                        o_TGEND_POSICIONHELICOPTEROPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONHELICOPTEROPA.XPOSICIONHELICOPTEROPA = CShrapEncryption.EncryptString(dr["ID_POSICION_HELICOPTERO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_POSICIONHELICOPTEROPA.ID_POSICION_HELICOPTERO_PA = Convert.ToInt32(dr["ID_POSICION_HELICOPTERO_PA"].ToString().Trim());
                        l_GEND_POSICIONHELICOPTEROPA.Add(o_TGEND_POSICIONHELICOPTEROPA);
                    }

                    cn.Close();
                    return l_GEND_POSICIONHELICOPTEROPA;
                }
            }
        }
        public T_GEND_POSICION_HELICOPTERO_PA prd_detalle_posicion_helicoptero_pa(T_GEND_POSICION_HELICOPTERO_PA o_TGEND_POSICIONHELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_pos_helico_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPosicionhelicopteropa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_POSICIONHELICOPTEROPA.XPOSICIONHELICOPTEROPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Posicionhelicopteropa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_POSICION_HELICOPTERO_PA obj_TGEND_POSICIONHELICOPTEROPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_POSICIONHELICOPTEROPA = new T_GEND_POSICION_HELICOPTERO_PA();
                        obj_TGEND_POSICIONHELICOPTEROPA.ID_POSICION_HELICOPTERO_PA = 0;
                        obj_TGEND_POSICIONHELICOPTEROPA.XPOSICIONHELICOPTEROPA = CShrapEncryption.EncryptString(dr["ID_POSICION_HELICOPTERO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_POSICIONHELICOPTEROPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGEND_POSICIONHELICOPTEROPA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGEND_POSICIONHELICOPTEROPA;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_posicion_helicoptero_pa(T_GEND_POSICION_HELICOPTERO_PA o_TGEND_POSICIONHELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_pos_helico_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_POSICIONHELICOPTEROPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_POSICIONHELICOPTEROPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_POSICIONHELICOPTEROPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_POSICIONHELICOPTEROPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_POSICIONHELICOPTEROPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_POSICIONHELICOPTEROPA.FEC_ACT;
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

        public Dictionary<string, object> prd_actualiza_posicion_helicoptero_pa(T_GEND_POSICION_HELICOPTERO_PA o_TGEND_POSICIONHELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_pos_helico_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdPosicionhelicopteropa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_POSICIONHELICOPTEROPA.XPOSICIONHELICOPTEROPA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_POSICIONHELICOPTEROPA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_POSICIONHELICOPTEROPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_POSICIONHELICOPTEROPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_POSICIONHELICOPTEROPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_POSICIONHELICOPTEROPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_POSICIONHELICOPTEROPA.FEC_ACT;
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
