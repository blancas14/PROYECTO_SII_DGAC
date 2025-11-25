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
    public class T_MAE_TIPO_PERMISO_ASISTENCIA_DA : BaseConexion
    {
        public List<T_MAE_TIPO_PERMISO_ASISTENCIA> prd_select_tipo_permiso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_select_tipo_permiso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cur_Tipo_Permiso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_PERMISO_ASISTENCIA> lMaeCargo = new List<T_MAE_TIPO_PERMISO_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oMaeCargo = new T_MAE_TIPO_PERMISO_ASISTENCIA();
                        oMaeCargo.ID_TIPO_PERMISO_ASISTENCIA = Convert.ToInt32(dr["ID_TIPO_PERMISO_ASISTENCIA"]);
                        oMaeCargo.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaeCargo.FLG_GOCE_HABER = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_GOCE_HABER"]));
                        oMaeCargo.FLG_CUENTA_VACACIONES = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUENTA_VACACIONES"]));
                        oMaeCargo.FLG_RANGO_FECHAS = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_RANGO_FECHAS"]));
                        lMaeCargo.Add(oMaeCargo);
                    }

                    cn.Close();
                    return lMaeCargo;
                }
            }
        }

        public List<T_MAE_TIPO_PERMISO_ASISTENCIA> prd_pagina_tipo_permiso(T_MAE_TIPO_PERMISO_ASISTENCIA sCargoPI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_pagina_tipo_permiso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = sCargoPI.DESCRIPCION;
                    cmd.Parameters.Add("Out_Cur_Tipo_Permiso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = sCargoPI.CantRegxPag;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = sCargoPI.Pagina;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_PERMISO_ASISTENCIA> lMaeCargo = new List<T_MAE_TIPO_PERMISO_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_PERMISO_ASISTENCIA oMaeCargo = new T_MAE_TIPO_PERMISO_ASISTENCIA();
                        oMaeCargo.ID_TIPO_PERMISO_ASISTENCIA = Convert.ToInt32(dr["ID_TIPO_PERMISO_ASISTENCIA"]);
                        oMaeCargo.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaeCargo.FLG_GOCE_HABER = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_GOCE_HABER"]));
                        oMaeCargo.FLG_CUENTA_VACACIONES = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUENTA_VACACIONES"]));
                        oMaeCargo.FLG_RANGO_FECHAS = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_RANGO_FECHAS"]));
                        oMaeCargo.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        oMaeCargo.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());
                        lMaeCargo.Add(oMaeCargo);
                    }

                    cn.Close();
                    return lMaeCargo;
                }
            }
        }

        public T_MAE_TIPO_PERMISO_ASISTENCIA prd_obtener_tipo_permiso(int ID_TIPO_PERMISO_ASISTENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_obtener_tipo_permiso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_PERMISO_ASISTENCIA;
                    cmd.Parameters.Add("Out_Cur_Tipo_Permiso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_PERMISO_ASISTENCIA oMaeCargo = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oMaeCargo = new T_MAE_TIPO_PERMISO_ASISTENCIA();
                        oMaeCargo.ID_TIPO_PERMISO_ASISTENCIA = Convert.ToInt32(dr["ID_TIPO_PERMISO_ASISTENCIA"]);
                        oMaeCargo.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaeCargo.FLG_GOCE_HABER = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_GOCE_HABER"]));
                        oMaeCargo.FLG_CUENTA_VACACIONES = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUENTA_VACACIONES"]));
                        oMaeCargo.FLG_RANGO_FECHAS = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_RANGO_FECHAS"]));
                        oMaeCargo.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return oMaeCargo;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_tipo_permiso(T_MAE_TIPO_PERMISO_ASISTENCIA oMaeCargo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_inserta_tipo_permiso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeCargo.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Goce_Haber", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oMaeCargo.FLG_GOCE_HABER);
                    cmd.Parameters.Add("In_Flg_Cuenta_Vacaciones", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oMaeCargo.FLG_CUENTA_VACACIONES);
                    cmd.Parameters.Add("In_Flg_Rango_Fechas", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oMaeCargo.FLG_RANGO_FECHAS);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oMaeCargo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oMaeCargo.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString())));
                    result.Add("message", cmd.Parameters[7].Value);

                    return result;
                }
            }
        }


        public Dictionary<string, object> prd_modificar_tipo_permiso(T_MAE_TIPO_PERMISO_ASISTENCIA oMaeCargo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_modificar_tipo_permiso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = oMaeCargo.ID_TIPO_PERMISO_ASISTENCIA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeCargo.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Flg_Goce_Haber", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oMaeCargo.FLG_GOCE_HABER);
                    cmd.Parameters.Add("In_Flg_Cuenta_Vacaciones", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oMaeCargo.FLG_CUENTA_VACACIONES);
                    cmd.Parameters.Add("In_Flg_Rango_Fechas", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oMaeCargo.FLG_RANGO_FECHAS);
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

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;
                }
            }
        }
    }
}
