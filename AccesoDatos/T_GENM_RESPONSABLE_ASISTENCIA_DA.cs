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
    public class T_GENM_RESPONSABLE_ASISTENCIA_DA : BaseConexion
    {
        public List<T_GENM_RESPONSABLE_ASISTENCIA> prd_pagina_responsable_asistencia(T_GENM_RESPONSABLE_ASISTENCIA s_Genm_Responsable_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_pag_responsable_asistencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Personal", OracleDbType.Varchar2, ParameterDirection.Input).Value = s_Genm_Responsable_Asistencia.NOMBRE_PERSONAL;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = s_Genm_Responsable_Asistencia.ID_COORDINACION_TECNICA; //Convert.ToInt32(CShrapEncryption.DecryptString(s_Genm_Responsable_Asistencia.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Responsable_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = s_Genm_Responsable_Asistencia.Pagina;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = s_Genm_Responsable_Asistencia.CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RESPONSABLE_ASISTENCIA> l_Genm_Responsable_Asistencia = new List<T_GENM_RESPONSABLE_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    DirectoryEntry DomainUser = new DirectoryEntry();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RESPONSABLE_ASISTENCIA o_Genm_Responsable_Asistencia = new T_GENM_RESPONSABLE_ASISTENCIA();
                        o_Genm_Responsable_Asistencia.ID_RESPONSABLE_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_RESPONSABLE_ASISTENCIA"]);
                        o_Genm_Responsable_Asistencia.ID_COORDINACION_TECNICA = DataUtil.ObjectToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Genm_Responsable_Asistencia.DESC_COORDINACION_TECNICA = DataUtil.ObjectToString(dr["DESC_COORDINACION_TECNICA"]);
                        o_Genm_Responsable_Asistencia.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        o_Genm_Responsable_Asistencia.NOMBRE_PERSONAL = DataUtil.ObjectToString(dr["NOMBRE_PERSONAL"]);
                        o_Genm_Responsable_Asistencia.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Genm_Responsable_Asistencia.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_Genm_Responsable_Asistencia.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString());

                        DomainUser = ValidDirectory.UserEntry(o_Genm_Responsable_Asistencia.LOGIN);

                        if (DataUtil.NullString(DomainUser).Trim().Equals(string.Empty))
                        {
                            o_Genm_Responsable_Asistencia.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                        }
                        else
                        {
                            o_Genm_Responsable_Asistencia.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                        }

                        l_Genm_Responsable_Asistencia.Add(o_Genm_Responsable_Asistencia);
                    }

                    cn.Close();
                    return l_Genm_Responsable_Asistencia;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_select_trabajador(int ID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_select_trabajador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> lGenmTrabajador = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmTrabajador = new T_GENM_TRABAJADOR();
                        oGenmTrabajador.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        oGenmTrabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        lGenmTrabajador.Add(oGenmTrabajador);
                    }

                    cn.Close();
                    return lGenmTrabajador;
                }
            }
        }

        public List<T_GENM_RESPONSABLE_ASISTENCIA> prd_select_responsable_asistencia(int ID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_select_responsable", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("Out_Cur_Responsable_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RESPONSABLE_ASISTENCIA> lGenmReponsableAsistencia = new List<T_GENM_RESPONSABLE_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var oGenmReponsableAsistencia = new T_GENM_RESPONSABLE_ASISTENCIA();
                        oGenmReponsableAsistencia.ID_RESPONSABLE_ASISTENCIA = Convert.ToInt32(dr["ID_RESPONSABLE_ASISTENCIA"]);
                        oGenmReponsableAsistencia.NOMBRE_PERSONAL = DataUtil.ObjectToString(dr["NOMBRE_PERSONAL"]);
                        lGenmReponsableAsistencia.Add(oGenmReponsableAsistencia);
                    }

                    cn.Close();
                    return lGenmReponsableAsistencia;
                }
            }
        }

        public T_GENM_RESPONSABLE_ASISTENCIA prd_obtener_responsable_asistencia(int ID_RESPONSABLE_ASISTENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_obt_responsable_asistencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Responsable_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = ID_RESPONSABLE_ASISTENCIA;
                    cmd.Parameters.Add("Out_Cur_Responsable_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESPONSABLE_ASISTENCIA o_Genm_Responsable_Asistencia = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Responsable_Asistencia = new T_GENM_RESPONSABLE_ASISTENCIA();
                        o_Genm_Responsable_Asistencia.ID_RESPONSABLE_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_RESPONSABLE_ASISTENCIA"]);
                        o_Genm_Responsable_Asistencia.ID_DIRECCION_MTC = DataUtil.ObjectToInt32(dr["ID_DIRECCION_MTC"]);
                        o_Genm_Responsable_Asistencia.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Genm_Responsable_Asistencia.ID_COORDINACION_TECNICA = DataUtil.ObjectToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Genm_Responsable_Asistencia.DESC_COORDINACION_TECNICA = DataUtil.ObjectToString(dr["DESC_COORDINACION_TECNICA"]);
                        o_Genm_Responsable_Asistencia.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        o_Genm_Responsable_Asistencia.NOMBRE_PERSONAL = DataUtil.ObjectToString(dr["NOMBRE_PERSONAL"]);
                        o_Genm_Responsable_Asistencia.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();
                    return o_Genm_Responsable_Asistencia;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_responsable_asistencia(T_GENM_RESPONSABLE_ASISTENCIA o_Genm_Responsable_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_inserta_responsable", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Responsable_Asistencia.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Responsable_Asistencia.ID_TRABAJADOR;
                    /* Falta otros campos extras */
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Responsable_Asistencia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Responsable_Asistencia.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_modifica_responsable_asistencia(T_GENM_RESPONSABLE_ASISTENCIA o_Genm_Responsable_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_modifica_responsable", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Responsable_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Responsable_Asistencia.ID_RESPONSABLE_ASISTENCIA;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Responsable_Asistencia.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Responsable_Asistencia.ID_TRABAJADOR;
                    /* Falta otros campos extras */
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Responsable_Asistencia.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Responsable_Asistencia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Responsable_Asistencia.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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


    }
}
