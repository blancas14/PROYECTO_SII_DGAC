using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PERMISO_ASISTENCIA_DA : BaseConexion
    {
        public List<T_GENM_PERMISO_ASISTENCIA> prd_pagina_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA s_Genm_Permiso_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_pag_permiso_asistencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.FECHA_DESDE ?? "";
                    cmd.Parameters.Add("In_Fecha_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.FECHA_HASTA ?? "";
                    cmd.Parameters.Add("Out_Cur_Permiso_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.Pagina;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERMISO_ASISTENCIA> l_Genm_Permiso_Asistencia = new List<T_GENM_PERMISO_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERMISO_ASISTENCIA o_Genm_Permiso_Asistencia = new T_GENM_PERMISO_ASISTENCIA();
                        o_Genm_Permiso_Asistencia.ID_PERMISO_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.ID_TIPO_PERMISO_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_TIPO_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.TIPO_PERMISO_ASISTENCIA = DataUtil.ObjectToString(dr["TIPO_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        o_Genm_Permiso_Asistencia.NOMBRE_PERSONAL = DataUtil.ObjectToString(dr["NOMBRE_PERSONAL"]);
                        o_Genm_Permiso_Asistencia.FLG_RANGO_FECHAS = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_RANGO_FECHAS"]));
                        o_Genm_Permiso_Asistencia.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        o_Genm_Permiso_Asistencia.FECHA_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_FINAL"]);
                        o_Genm_Permiso_Asistencia.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO"]);
                        o_Genm_Permiso_Asistencia.XFECHA_FINAL = DataUtil.DateToStrDMY(dr["FECHA_FINAL"]);
                        o_Genm_Permiso_Asistencia.HORA_SALIDA = DataUtil.ObjectToString(dr["HORA_SALIDA"]);
                        o_Genm_Permiso_Asistencia.HORA_RETORNO = DataUtil.ObjectToString(dr["HORA_RETORNO"]);
                        o_Genm_Permiso_Asistencia.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Permiso_Asistencia.FLG_GOCE_HABER = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_GOCE_HABER"]));
                        o_Genm_Permiso_Asistencia.FLG_CUENTA_VACACIONES = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUENTA_VACACIONES"]));
                        o_Genm_Permiso_Asistencia.ID_RESPONSABLE_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_RESPONSABLE_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.RESPONSABLE_ASISTENCIA = DataUtil.ObjectToString(dr["RESPONSABLE_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.FLG_VALIDADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_VALIDADO"]));
                        o_Genm_Permiso_Asistencia.FLG_AUTORIZADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_AUTORIZADO"]));
                        o_Genm_Permiso_Asistencia.FLG_ATENDIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ATENDIDO"]));
                        o_Genm_Permiso_Asistencia.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Genm_Permiso_Asistencia.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString());

                        l_Genm_Permiso_Asistencia.Add(o_Genm_Permiso_Asistencia);
                    }

                    cn.Close();
                    return l_Genm_Permiso_Asistencia;
                }
            }
        }

        public List<T_GENM_PERMISO_ASISTENCIA> prd_pagina_mis_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA s_Genm_Permiso_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_pag_mis_permiso_asistencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.ID_TRABAJADOR ;
                    cmd.Parameters.Add("In_Fecha_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.FECHA_DESDE ?? "";
                    cmd.Parameters.Add("In_Fecha_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.FECHA_HASTA ?? "";
                    cmd.Parameters.Add("Out_Cur_Permiso_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.Pagina;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERMISO_ASISTENCIA> l_Genm_Permiso_Asistencia = new List<T_GENM_PERMISO_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERMISO_ASISTENCIA o_Genm_Permiso_Asistencia = new T_GENM_PERMISO_ASISTENCIA();
                        o_Genm_Permiso_Asistencia.ID_PERMISO_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.ID_TIPO_PERMISO_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_TIPO_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.TIPO_PERMISO_ASISTENCIA = DataUtil.ObjectToString(dr["TIPO_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        o_Genm_Permiso_Asistencia.NOMBRE_PERSONAL = DataUtil.ObjectToString(dr["NOMBRE_PERSONAL"]);
                        o_Genm_Permiso_Asistencia.FLG_RANGO_FECHAS = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_RANGO_FECHAS"]));
                        o_Genm_Permiso_Asistencia.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        o_Genm_Permiso_Asistencia.FECHA_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_FINAL"]);
                        o_Genm_Permiso_Asistencia.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO"]);
                        o_Genm_Permiso_Asistencia.XFECHA_FINAL = DataUtil.DateToStrDMY(dr["FECHA_FINAL"]);
                        o_Genm_Permiso_Asistencia.HORA_SALIDA = DataUtil.ObjectToString(dr["HORA_SALIDA"]);
                        o_Genm_Permiso_Asistencia.HORA_RETORNO = DataUtil.ObjectToString(dr["HORA_RETORNO"]);
                        o_Genm_Permiso_Asistencia.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Permiso_Asistencia.FLG_GOCE_HABER = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_GOCE_HABER"]));
                        o_Genm_Permiso_Asistencia.FLG_CUENTA_VACACIONES = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUENTA_VACACIONES"]));
                        o_Genm_Permiso_Asistencia.ID_RESPONSABLE_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_RESPONSABLE_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.RESPONSABLE_ASISTENCIA = DataUtil.ObjectToString(dr["RESPONSABLE_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.FLG_VALIDADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_VALIDADO"]));
                        o_Genm_Permiso_Asistencia.FLG_AUTORIZADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_AUTORIZADO"]));
                        o_Genm_Permiso_Asistencia.FLG_ATENDIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ATENDIDO"]));
                        o_Genm_Permiso_Asistencia.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Genm_Permiso_Asistencia.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString());

                        l_Genm_Permiso_Asistencia.Add(o_Genm_Permiso_Asistencia);
                    }

                    cn.Close();
                    return l_Genm_Permiso_Asistencia;
                }
            }
        }

        public List<T_GENM_PERMISO_ASISTENCIA> prd_pagina_bandeja_autoriza(T_GENM_PERMISO_ASISTENCIA s_Genm_Permiso_Asistencia, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_pagina_bandeja_autoriza", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Fecha_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.FECHA_DESDE ?? "";
                    cmd.Parameters.Add("In_Fecha_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = s_Genm_Permiso_Asistencia.FECHA_HASTA ?? "";
                    cmd.Parameters.Add("Out_Cur_Permiso_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERMISO_ASISTENCIA> l_Genm_Permiso_Asistencia = new List<T_GENM_PERMISO_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERMISO_ASISTENCIA o_Genm_Permiso_Asistencia = new T_GENM_PERMISO_ASISTENCIA();
                        o_Genm_Permiso_Asistencia.ID_PERMISO_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.ID_TIPO_PERMISO_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_TIPO_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.TIPO_PERMISO_ASISTENCIA = DataUtil.ObjectToString(dr["TIPO_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        o_Genm_Permiso_Asistencia.NOMBRE_PERSONAL = DataUtil.ObjectToString(dr["NOMBRE_PERSONAL"]);
                        o_Genm_Permiso_Asistencia.FLG_RANGO_FECHAS = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_RANGO_FECHAS"]));
                        o_Genm_Permiso_Asistencia.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        o_Genm_Permiso_Asistencia.FECHA_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_FINAL"]);
                        o_Genm_Permiso_Asistencia.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO"]);
                        o_Genm_Permiso_Asistencia.XFECHA_FINAL = DataUtil.DateToStrDMY(dr["FECHA_FINAL"]);
                        o_Genm_Permiso_Asistencia.HORA_SALIDA = DataUtil.ObjectToString(dr["HORA_SALIDA"]);
                        o_Genm_Permiso_Asistencia.HORA_RETORNO = DataUtil.ObjectToString(dr["HORA_RETORNO"]);
                        o_Genm_Permiso_Asistencia.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Permiso_Asistencia.FLG_GOCE_HABER = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_GOCE_HABER"]));
                        o_Genm_Permiso_Asistencia.FLG_CUENTA_VACACIONES = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUENTA_VACACIONES"]));
                        o_Genm_Permiso_Asistencia.ID_RESPONSABLE_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_RESPONSABLE_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.RESPONSABLE_ASISTENCIA = DataUtil.ObjectToString(dr["RESPONSABLE_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.FLG_VALIDADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_VALIDADO"]));
                        o_Genm_Permiso_Asistencia.FLG_AUTORIZADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_AUTORIZADO"]));
                        o_Genm_Permiso_Asistencia.FLG_ATENDIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ATENDIDO"]));
                        o_Genm_Permiso_Asistencia.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Genm_Permiso_Asistencia.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString());

                        l_Genm_Permiso_Asistencia.Add(o_Genm_Permiso_Asistencia);
                    }

                    cn.Close();
                    return l_Genm_Permiso_Asistencia;
                }
            }
        }

        public T_GENM_PERMISO_ASISTENCIA prd_obtener_permiso_asistencia(int ID_PERMISO_ASISTENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_obt_permiso_asistencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERMISO_ASISTENCIA;
                    cmd.Parameters.Add("Out_Cur_Permiso_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERMISO_ASISTENCIA o_Genm_Permiso_Asistencia = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Permiso_Asistencia = new T_GENM_PERMISO_ASISTENCIA();
                        o_Genm_Permiso_Asistencia.ID_PERMISO_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.ID_TIPO_PERMISO_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_TIPO_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.TIPO_PERMISO_ASISTENCIA = DataUtil.ObjectToString(dr["TIPO_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        o_Genm_Permiso_Asistencia.NOMBRE_PERSONAL = DataUtil.ObjectToString(dr["NOMBRE_PERSONAL"]);
                        o_Genm_Permiso_Asistencia.FLG_RANGO_FECHAS = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_RANGO_FECHAS"]));
                        o_Genm_Permiso_Asistencia.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]);
                        o_Genm_Permiso_Asistencia.FECHA_FINAL = DataUtil.ObjectToDateTime(dr["FECHA_FINAL"]);
                        o_Genm_Permiso_Asistencia.HORA_SALIDA = DataUtil.ObjectToString(dr["HORA_SALIDA"]);
                        o_Genm_Permiso_Asistencia.HORA_RETORNO = DataUtil.ObjectToString(dr["HORA_RETORNO"]);
                        o_Genm_Permiso_Asistencia.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Permiso_Asistencia.FLG_GOCE_HABER = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_GOCE_HABER"]));
                        o_Genm_Permiso_Asistencia.FLG_CUENTA_VACACIONES = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUENTA_VACACIONES"]));
                        o_Genm_Permiso_Asistencia.ID_PERMISO_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_PERMISO_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.RESPONSABLE_ASISTENCIA = DataUtil.ObjectToString(dr["RESPONSABLE_ASISTENCIA"]);
                        o_Genm_Permiso_Asistencia.RESPUESTA = DataUtil.ObjectToString(dr["RESPUESTA"]);
                        o_Genm_Permiso_Asistencia.FLG_VALIDADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_VALIDADO"]));
                        o_Genm_Permiso_Asistencia.FLG_AUTORIZADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_AUTORIZADO"]));
                        o_Genm_Permiso_Asistencia.FLG_ATENDIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ATENDIDO"]));
                        o_Genm_Permiso_Asistencia.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Genm_Permiso_Asistencia.ARCHIVO = DataUtil.ObjectToString(dr["ARCHIVO"]);
                    }

                    cn.Close();
                    return o_Genm_Permiso_Asistencia;

                }
            }
        }

        public int prd_obtener_saldo_dias(int ID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_obtener_saldo_dias", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TRABAJADOR;
                    cmd.Parameters.Add("Out_Cur_Permiso_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERMISO_ASISTENCIA o_Genm_Permiso_Asistencia = new T_GENM_PERMISO_ASISTENCIA();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Permiso_Asistencia.SALDO_DIAS = DataUtil.ObjectToInt32(dr["SALDO_DIAS"]);
                    }

                    cn.Close();
                    return o_Genm_Permiso_Asistencia.SALDO_DIAS;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA o_Genm_Permiso_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_inserta_permiso_asistencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Id_Responsable_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ID_RESPONSABLE_ASISTENCIA;
                    cmd.Parameters.Add("In_Id_Tipo_Permiso_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ID_TIPO_PERMISO_ASISTENCIA;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Final", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.FECHA_FINAL;
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.HORA_SALIDA;
                    cmd.Parameters.Add("In_Hora_Retorno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.HORA_RETORNO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Goce_Haber", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Permiso_Asistencia.FLG_GOCE_HABER);
                    cmd.Parameters.Add("In_Flg_Cuenta_Vacaciones", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Permiso_Asistencia.FLG_CUENTA_VACACIONES);
                    cmd.Parameters.Add("In_Flg_Rango_Fechas", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Permiso_Asistencia.FLG_RANGO_FECHAS);
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ARCHIVO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modifica_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA o_Genm_Permiso_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_modifica_permiso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ID_PERMISO_ASISTENCIA;
                    cmd.Parameters.Add("In_Respuesta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.RESPUESTA;
                    cmd.Parameters.Add("In_Flg_Autorizado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Permiso_Asistencia.FLG_AUTORIZADO);  
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public Dictionary<string, object> prd_cancelar_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA o_Genm_Permiso_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_cancelar_permiso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ID_PERMISO_ASISTENCIA;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_confirmar_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA o_Genm_Permiso_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_confirmar_permiso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ID_PERMISO_ASISTENCIA;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Permiso_Asistencia.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;
                }
            }
        }

        /*INFORMACION DEL PANEL PRINCIPAL*/

        /*Retorna
            Las fechas de las vacaciones y el coordinador q autorizo
        */
        public List<T_GENM_PERMISO_ASISTENCIA> PRD_VACACIONES_MAIN(int ID_TRABAJADOR = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_obt_permisos_de_vacacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(ID_TRABAJADOR);
                    cmd.Parameters.Add("Out_Cur_Permiso_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERMISO_ASISTENCIA> l_Genm_Permiso_Asistencia = new List<T_GENM_PERMISO_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERMISO_ASISTENCIA o_Genm_Permiso_Asistencia = new T_GENM_PERMISO_ASISTENCIA();
                        o_Genm_Permiso_Asistencia.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        o_Genm_Permiso_Asistencia.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO"]);
                        o_Genm_Permiso_Asistencia.XFECHA_INICIO = DataUtil.DateToStrDMY(dr["FECHA_INICIO"]);
                        o_Genm_Permiso_Asistencia.XFECHA_FINAL = DataUtil.DateToStrDMY(dr["FECHA_FINAL"]);
                        o_Genm_Permiso_Asistencia.RESPONSABLE_ASISTENCIA = DataUtil.NullString(dr["AUTORIZA"]);

                        l_Genm_Permiso_Asistencia.Add(o_Genm_Permiso_Asistencia);
                    }

                    cn.Close();
                    return l_Genm_Permiso_Asistencia;
                }
            }
        }


    }
}
