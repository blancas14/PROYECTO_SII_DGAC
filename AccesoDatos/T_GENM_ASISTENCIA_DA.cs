using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_ASISTENCIA_DA : BaseConexion
    {
        public List<T_GENM_ASISTENCIA> prd_pagina_asistencia(T_GENM_ASISTENCIA s_Genm_Asistencia, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_pagina_asistencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(s_Genm_Asistencia.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = String.IsNullOrEmpty(s_Genm_Asistencia.XANO) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(s_Genm_Asistencia.XANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = String.IsNullOrEmpty(s_Genm_Asistencia.XMES) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(s_Genm_Asistencia.XMES, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ASISTENCIA> l_Genm_Asistencia = new List<T_GENM_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ASISTENCIA o_Genm_Asistencia = new T_GENM_ASISTENCIA();
                        o_Genm_Asistencia.ID_ASISTENCIA = DataUtil.ObjectToInt32(dr["ID_ASISTENCIA"]);
                        o_Genm_Asistencia.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        o_Genm_Asistencia.ID_MARCA_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_MTRABAJADOR"]);
                        o_Genm_Asistencia.EMP_NO = DataUtil.ObjectToString(dr["EMP_NO"]);
                        o_Genm_Asistencia.DIA = DataUtil.ObjectToDateTime(dr["DIA"]);
                        o_Genm_Asistencia.HORARIO = DataUtil.ObjectToString(dr["HORARIO"]);
                        o_Genm_Asistencia.HORA_ENT = DataUtil.ObjectToString(dr["HORA_ENT"]);
                        o_Genm_Asistencia.HORA_SAL = DataUtil.ObjectToString(dr["HORA_SAL"]);
                        o_Genm_Asistencia.MARC_ENT = DataUtil.ObjectToString(dr["MARC_ENT"]);
                        o_Genm_Asistencia.MARC_SAL = DataUtil.ObjectToString(dr["MARC_SAL"]);
                        o_Genm_Asistencia.NORMAL = DataUtil.ObjectToBoolean(dr["NORMAL"]);
                        o_Genm_Asistencia.TIEM_REAL = DataUtil.ObjectToBoolean(dr["TIEM_REAL"]);
                        o_Genm_Asistencia.FALTA = DataUtil.ObjectToBoolean(dr["FALTA"]);
                        o_Genm_Asistencia.HORA_EXTRA = DataUtil.ObjectToString(dr["HORA_EXTRA"]);
                        o_Genm_Asistencia.TIEM_TRABAJADO = DataUtil.ObjectToString(dr["TIEM_TRABAJADO"]);
                        o_Genm_Asistencia.NOM_ARCHIVOTXT = DataUtil.ObjectToString(dr["NOM_ARCHIVOTXT"]);
                        o_Genm_Asistencia.DESC_ANIO = DataUtil.ObjectToString(dr["DESC_ANIO"]);
                        o_Genm_Asistencia.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        o_Genm_Asistencia.N_DIA = DataUtil.ObjectToString(dr["N_DIA"]);
                        o_Genm_Asistencia.DESC_DIA = DataUtil.ObjectToString(dr["DESC_DIA"]);
                        o_Genm_Asistencia.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());

                        l_Genm_Asistencia.Add(o_Genm_Asistencia);
                    }

                    cn.Close();
                    return l_Genm_Asistencia;
                }
            }
        }

        public T_GENM_TRABAJADOR prd_validando_trabajador(string EMP_NO, string AC_NO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_validando_trabajador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Emp_No", OracleDbType.Varchar2, ParameterDirection.Input).Value = EMP_NO;
                    cmd.Parameters.Add("In_AC_No", OracleDbType.Varchar2, ParameterDirection.Input).Value = AC_NO;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TRABAJADOR o_Genm_Trabajador = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Trabajador = new T_GENM_TRABAJADOR();
                        o_Genm_Trabajador.ID_TRABAJADOR = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR"]);
                        o_Genm_Trabajador.FULLNAME_PERSONA_NATURAL = DataUtil.ObjectToString(dr["FULLNAME_PERSONA_NATURAL"]);
                        o_Genm_Trabajador.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Trabajador.NUM_CONTRATO = DataUtil.ObjectToString(dr["COD_PER_CAS_AEREO"]); // Se debe agregar COD_PER_CAS_AEREO a T_GENM_TRABAJADOR.class
                    }

                    cn.Close();
                    return o_Genm_Trabajador;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_asistencia(T_GENM_ASISTENCIA o_Genm_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.prd_inserta_asistencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_M_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Asistencia.ID_MARCA_TRABAJADOR;
                    cmd.Parameters.Add("In_Emp_No", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.EMP_NO;
                    cmd.Parameters.Add("In_Ac_No", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.AC_NO;
                    cmd.Parameters.Add("In_Dia", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Genm_Asistencia.XDIA);
                    cmd.Parameters.Add("In_Horario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.HORARIO;
                    cmd.Parameters.Add("In_Hora_Ent", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.HORA_ENT;
                    cmd.Parameters.Add("In_Hora_Sal", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.HORA_SAL;
                    cmd.Parameters.Add("In_Marc_Ent", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.MARC_ENT;
                    cmd.Parameters.Add("In_Marc_Sal", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.MARC_SAL;
                    cmd.Parameters.Add("In_Normal", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Asistencia.NORMAL).ToString();
                    cmd.Parameters.Add("In_Tiem_Real", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Asistencia.TIEM_REAL).ToString();
                    cmd.Parameters.Add("In_No_C_Ent", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.NO_CENT;
                    cmd.Parameters.Add("In_Salio_Tempr", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.SALIO_TEMPR;
                    cmd.Parameters.Add("In_Falta", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Asistencia.FALTA).ToString();
                    cmd.Parameters.Add("In_Hora_Extra", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.HORA_EXTRA;
                    cmd.Parameters.Add("In_Tiem_Trabajado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.TIEM_TRABAJADO;
                    cmd.Parameters.Add("In_Nom_Archivo_Txt", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Asistencia.NOM_ARCHIVOTXT;
                    /* Falta otros campos extras */
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Asistencia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Asistencia.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());

                    return result;
                }
            }
        }


    }
}
