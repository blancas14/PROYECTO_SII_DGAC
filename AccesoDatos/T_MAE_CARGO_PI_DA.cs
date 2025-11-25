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
    public class T_MAE_CARGO_PI_DA : BaseConexion
    {
        public List<T_MAE_CARGO_PI> prd_select_cargo_pi()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_select_cargo_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cur_Cargo_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARGO_PI> lMaeCargo = new List<T_MAE_CARGO_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oMaeCargo = new T_MAE_CARGO_PI();
                        oMaeCargo.ID_CARGO_PI = Convert.ToInt32(dr["ID_CARGO_PI"]);
                        oMaeCargo.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaeCargo.Add(oMaeCargo);
                    }

                    cn.Close();
                    return lMaeCargo;
                }
            }
        }

        public List<T_MAE_CARGO_PI> prd_pagina_cargo_pi(T_MAE_CARGO_PI sCargoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_pagina_cargo_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = sCargoPI.DESCRIPCION;
                    cmd.Parameters.Add("Out_Cur_Cargo_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = sCargoPI.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = sCargoPI.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARGO_PI> lMaeCargo = new List<T_MAE_CARGO_PI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CARGO_PI oMaeCargo = new T_MAE_CARGO_PI();
                        oMaeCargo.ID_CARGO_PI = Convert.ToInt32(dr["ID_CARGO_PI"]);
                        oMaeCargo.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaeCargo.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        oMaeCargo.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());
                        lMaeCargo.Add(oMaeCargo);
                    }

                    cn.Close();
                    return lMaeCargo;
                }
            }
        }

        public T_MAE_CARGO_PI prd_obtener_cargo_pi(int ID_CARGO_PI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_obtener_cargo_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cargo_PI", OracleDbType.Int32, ParameterDirection.Input).Value = ID_CARGO_PI;
                    cmd.Parameters.Add("Out_Cur_Cargo_PI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_CARGO_PI oMaeCargo = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oMaeCargo = new T_MAE_CARGO_PI();
                        oMaeCargo.ID_CARGO_PI = Convert.ToInt32(dr["ID_CARGO_PI"]);
                        oMaeCargo.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaeCargo.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return oMaeCargo;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_cargo_pi(T_MAE_CARGO_PI oMaeCargo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_inserta_cargo_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeCargo.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oMaeCargo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oMaeCargo.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString())));
                    result.Add("message", cmd.Parameters[4].Value);

                    return result;
                }
            }
        }


        public Dictionary<string, object> prd_modificar_cargo_pi(T_MAE_CARGO_PI oMaeCargo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CONSOLIDADO_PI.prd_modificar_cargo_pi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cargo_PI", OracleDbType.Int32, ParameterDirection.Input).Value = oMaeCargo.ID_CARGO_PI;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeCargo.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oMaeCargo.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oMaeCargo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oMaeCargo.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;
                }
            }
        }
    }
}
