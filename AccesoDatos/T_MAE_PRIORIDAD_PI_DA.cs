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
    public class T_MAE_PRIORIDAD_PI_DA : BaseConexion
    {
        public List<T_MAE_PRIORIDAD_PI> prd_select_prioridad_pi()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_prioridad_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cur_Prioridad_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_PRIORIDAD_PI> lMaePrioridad = new List<T_MAE_PRIORIDAD_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oMaePrioridad = new T_MAE_PRIORIDAD_PI();
                        oMaePrioridad.ID_PRIORIDAD_PI = Convert.ToInt32(dr["ID_PRIORIDAD_PI"]);
                        oMaePrioridad.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaePrioridad.VALOR = DataUtil.ObjectToInt32(dr["VALOR"]);
                        lMaePrioridad.Add(oMaePrioridad);
                    }

                    cn.Close();
                    return lMaePrioridad;
                }
            }
        }

        public List<T_MAE_PRIORIDAD_PI> prd_pagina_prioridad_pi(T_MAE_PRIORIDAD_PI sPrioridadPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_pagina_prioridad_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = sPrioridadPI.DESCRIPCION;
                    cmd.Parameters.Add("Out_Cur_Prioridad_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = sPrioridadPI.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = sPrioridadPI.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_PRIORIDAD_PI> lMaePrioridad = new List<T_MAE_PRIORIDAD_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_PRIORIDAD_PI oMaePrioridad = new T_MAE_PRIORIDAD_PI();
                        oMaePrioridad.ID_PRIORIDAD_PI = Convert.ToInt32(dr["ID_PRIORIDAD_PI"]);
                        oMaePrioridad.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaePrioridad.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        oMaePrioridad.VALOR = DataUtil.ObjectToInt32(dr["VALOR"]);
                        oMaePrioridad.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());
                        lMaePrioridad.Add(oMaePrioridad);
                    }

                    cn.Close();
                    return lMaePrioridad;
                }
            }
        }

        public T_MAE_PRIORIDAD_PI prd_obtener_prioridad_pi(int ID_PRIORIDAD_PI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_obtener_prioridad_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Prioridad_PI", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PRIORIDAD_PI;
                    cmd.Parameters.Add("Out_Cur_Prioridad_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_PRIORIDAD_PI oMaePrioridad = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oMaePrioridad = new T_MAE_PRIORIDAD_PI();
                        oMaePrioridad.ID_PRIORIDAD_PI = Convert.ToInt32(dr["ID_PRIORIDAD_PI"]);
                        oMaePrioridad.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaePrioridad.VALOR = DataUtil.ObjectToInt32(dr["VALOR"]);
                        oMaePrioridad.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return oMaePrioridad;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_prioridad_pi(T_MAE_PRIORIDAD_PI oMaePrioridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_inserta_prioridad_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaePrioridad.DESCRIPCION;
                    cmd.Parameters.Add("In_Valor", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaePrioridad.VALOR;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oMaePrioridad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oMaePrioridad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString())));
                    result.Add("message", cmd.Parameters[5].Value);

                    return result;
                }
            }
        }


        public Dictionary<string, object> prd_modificar_prioridad_pi(T_MAE_PRIORIDAD_PI oMaePrioridad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_modificar_prioridad_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Prioridad_PI", OracleDbType.Int32, ParameterDirection.Input).Value = oMaePrioridad.ID_PRIORIDAD_PI;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaePrioridad.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Valor", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaePrioridad.VALOR; 
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oMaePrioridad.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oMaePrioridad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oMaePrioridad.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;
                }
            }
        }
    }
}
