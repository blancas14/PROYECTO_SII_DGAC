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
    public class T_GENM_HORA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public T_GENM_HORA prd_tipo_aeronave_persona_juridica(string XPERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_TP_NAVES_POR_EMPRESA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_TIPO_AERONAVE_MODELO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_ANO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_MES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
                    o_GENM_HORA.l_MAE_TIPO_AERONAVE_MODELO = new List<T_MAE_TIPO_AERONAVE_MODELO>();
                    o_GENM_HORA.l_MAE_ANO = new List<T_MAE_ANO>();
                    o_GENM_HORA.l_MAE_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_AERONAVE_MODELO o_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO();
                        o_TIPO_AERONAVE_MODELO.ID_TIPO_AERONAVE_MODELO = Convert.ToInt32(dr["ID_TIPO_AERONAVE_MODELO"]);
                        o_TIPO_AERONAVE_MODELO.DESCRIPCION = dr["DESC_TP_MODELO"].ToString();

                        o_GENM_HORA.l_MAE_TIPO_AERONAVE_MODELO.Add(o_TIPO_AERONAVE_MODELO);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_ANO o_MAE_ANO = new T_MAE_ANO();
                        o_MAE_ANO.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_MAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_HORA.l_MAE_ANO.Add(o_MAE_ANO);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_MES o_MAE_MES = new T_MAE_MES();
                        o_MAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_MAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_HORA.l_MAE_MES.Add(o_MAE_MES);
                    }

                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        public List<T_MAE_TRIPULACION> prd_tipo_tripulacion(int ID_TIPO_AERONAVE_MODELO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_TP_TRIPU_POR_TP_NAVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_TIPO_TRIPULACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_TIPO_AERONAVE_MODELO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_AERONAVE_MODELO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TRIPULACION> l_MAE_TRIPULACION = new List<T_MAE_TRIPULACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TRIPULACION o_MAE_TRIPULACION = new T_MAE_TRIPULACION();
                        o_MAE_TRIPULACION.ID_TRIPULACION = Convert.ToInt32(dr["ID_TIPO_TRIPULACION"]);
                        o_MAE_TRIPULACION.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TRIPULACION.Add(o_MAE_TRIPULACION);
                    }

                    cn.Close();

                    return l_MAE_TRIPULACION;
                }
            }
        }

        public List<T_MAE_TIPO_AERONAVE_MODELO> prd_tipo_aeronave(int ID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_TP_NAVE_POR_PJ", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_TIPO_AERONAVE_MODELO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_AERONAVE_MODELO> l_MAE_TIPO_AERONAVE_MODELO = new List<T_MAE_TIPO_AERONAVE_MODELO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_AERONAVE_MODELO o_MAE_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO();
                        o_MAE_TIPO_AERONAVE_MODELO.XID_TIPO_AERONAVE_MODELO = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_MODELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_AERONAVE_MODELO.ID_TIPO_AERONAVE_MODELO = Convert.ToInt32(dr["ID_TIPO_AERONAVE_MODELO"]);
                        o_MAE_TIPO_AERONAVE_MODELO.DESCRIPCION = dr["DESC_TP_MODELO"].ToString();

                        l_MAE_TIPO_AERONAVE_MODELO.Add(o_MAE_TIPO_AERONAVE_MODELO);
                    }

                    cn.Close();

                    return l_MAE_TIPO_AERONAVE_MODELO;
                }
            }
        }

        public List<T_GENM_HORA> prd_pagina_hora(string XPERSONA_JURIDICA, int ID_TIPO_AERONAVE_MODELO, int ID_TRIPULACION, int ID_ANO, int ID_MES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_PAGINA_HORA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PERSONAL_AERONAUTICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("IN_TIPO_AERONAVE_MODELO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_AERONAVE_MODELO;
                    cmd.Parameters.Add("IN_ID_TIPO_TRIPULACION", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TRIPULACION;
                    cmd.Parameters.Add("IN_ID_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_ANO;
                    cmd.Parameters.Add("IN_ID_MES", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HORA> l_GENM_HORA = new List<T_GENM_HORA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
                        o_GENM_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_GENM_HORA.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_HORA.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_GENM_HORA.HORAH = Convert.ToInt32(dr["HORAH"]);
                        o_GENM_HORA.HORAM = Convert.ToInt32(dr["HORAM"]);
                        o_GENM_HORA.IFRH = Convert.ToInt32(dr["IFRH"]);
                        o_GENM_HORA.IFRM = Convert.ToInt32(dr["IFRM"]);
                        o_GENM_HORA.DIURH = Convert.ToInt32(dr["DIURH"]);
                        o_GENM_HORA.DIURM = Convert.ToInt32(dr["DIURM"]);
                        o_GENM_HORA.NOCTH = Convert.ToInt32(dr["NOCTH"]);
                        o_GENM_HORA.NOCTM = Convert.ToInt32(dr["NOCTM"]);
                        o_GENM_HORA.INSTRUH = Convert.ToInt32(dr["INSTRUH"]);
                        o_GENM_HORA.INSTRUM = Convert.ToInt32(dr["INSTRUM"]);
                        o_GENM_HORA.INTERH = Convert.ToInt32(dr["INTERH"]);
                        o_GENM_HORA.INTERM = Convert.ToInt32(dr["INTERM"]);
                        o_GENM_HORA.REFORH = Convert.ToInt32(dr["REFORH"]);
                        o_GENM_HORA.REFORM = Convert.ToInt32(dr["REFORM"]);

                        l_GENM_HORA.Add(o_GENM_HORA);
                    }

                    cn.Close();

                    return l_GENM_HORA;
                }
            }
        }

        public List<T_GENM_PERSONAL_AERONAUTICO> prd_personal_aeronautico(string XPERSONA_JURIDICA, int ID_TRIPULACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_PERSONAL_AERONAUTICO_PER_J", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PERSONAL_AERONAUTICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("IN_ID_TIPO_TRIPULACION", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TRIPULACION;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO = new List<T_GENM_PERSONAL_AERONAUTICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                        o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();

                        l_GENM_PERSONAL_AERONAUTICO.Add(o_GENM_PERSONAL_AERONAUTICO);
                    }

                    cn.Close();

                    return l_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public List<T_GENM_HORA> prd_hora(int ID_PERSONA_JURIDICA, int ID_TIPO_AERONAVE_MODELO, int ID_TRIPULACION, int ID_ANO, int ID_MES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_HORA_POR_EMPRESA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_HORA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("IN_ID_TIPO_AERONAVE_MODELO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_AERONAVE_MODELO;
                    cmd.Parameters.Add("IN_ID_TIPO_TRIPULACION", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TRIPULACION;
                    cmd.Parameters.Add("IN_ID_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_ANO;
                    cmd.Parameters.Add("IN_ID_MES", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HORA> l_GENM_HORA = new List<T_GENM_HORA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
                        o_GENM_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_GENM_HORA.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_GENM_HORA.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_GENM_HORA.ID_TRIPULACION = Convert.ToInt32(dr["ID_TRIPULACION"]);
                        o_GENM_HORA.ID_TIPO_AERONAVE_MODELO = Convert.ToInt32(dr["ID_TIPO_AERONAVE_MODELO"]);
                        o_GENM_HORA.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_HORA.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_GENM_HORA.HORAH = Convert.ToInt32(dr["HORAH"]);
                        o_GENM_HORA.HORAM = Convert.ToInt32(dr["HORAM"]);
                        o_GENM_HORA.IFRH = Convert.ToInt32(dr["IFRH"]);
                        o_GENM_HORA.IFRM = Convert.ToInt32(dr["IFRM"]);
                        o_GENM_HORA.DIURH = Convert.ToInt32(dr["DIURH"]);
                        o_GENM_HORA.DIURM = Convert.ToInt32(dr["DIURM"]);
                        o_GENM_HORA.NOCTH = Convert.ToInt32(dr["NOCTH"]);
                        o_GENM_HORA.NOCTM = Convert.ToInt32(dr["NOCTM"]);
                        o_GENM_HORA.INSTRUH = Convert.ToInt32(dr["INSTRUH"]);
                        o_GENM_HORA.INSTRUM = Convert.ToInt32(dr["INSTRUM"]);
                        o_GENM_HORA.INTERH = Convert.ToInt32(dr["INTERH"]);
                        o_GENM_HORA.INTERM = Convert.ToInt32(dr["INTERM"]);
                        o_GENM_HORA.REFORH = Convert.ToInt32(dr["REFORH"]);
                        o_GENM_HORA.REFORM = Convert.ToInt32(dr["REFORM"]);
                        o_GENM_HORA.OBSERVACION = dr["OBSERVACION"].ToString();

                        l_GENM_HORA.Add(o_GENM_HORA);
                    }

                    cn.Close();

                    return l_GENM_HORA;
                }
            }
        }

        public Dictionary<string, object> valida_registro_horas(T_GENM_HORA o_HORA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_VALIDA_REG_HORAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = o_HORA.ID_PERSONAL_AERONAUTICO;
                    cmd.Parameters.Add("IN_ID_TIPO_TRIPULACION", OracleDbType.Int32, ParameterDirection.Input).Value = o_HORA.ID_TRIPULACION;
                    cmd.Parameters.Add("IN_ID_TIPO_AERONAVE_MODELO", OracleDbType.Int32, ParameterDirection.Input).Value = o_HORA.ID_TIPO_AERONAVE_MODELO;
                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = o_HORA.ID_PERSONA_JURIDICA;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_insertar_hora(T_GENM_HORA o_GENM_HORA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_INSERTAR_HORA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_ID_USUARIO_REG", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_USUARIO_REG;
                    cmd.Parameters.Add("IN_FEC_REG", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_HORA.FEC_REG;

                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_PERSONAL_AERONAUTICO;
                    //cmd.Parameters.Add("IN_ID_MES", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_MES;
                    //cmd.Parameters.Add("IN_ID_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_ANO;
                    cmd.Parameters.Add("IN_FEC_REGIS", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_HORA.FEC_REGIS; 
                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("IN_ID_TIPO_TRIPULACION", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_TRIPULACION;
                    cmd.Parameters.Add("IN_ID_TIPO_AERONAVE_MODELO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_TIPO_AERONAVE_MODELO;
                    cmd.Parameters.Add("IN_ID_FUNCION", OracleDbType.Int32, ParameterDirection.Input).Value = 1;

                    cmd.Parameters.Add("IN_HORAH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.HORAH;
                    cmd.Parameters.Add("IN_HORAM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.HORAM;
                    cmd.Parameters.Add("IN_DIURH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.DIURH;
                    cmd.Parameters.Add("IN_DIURM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.DIURM;
                    cmd.Parameters.Add("IN_IFRH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.IFRH;
                    cmd.Parameters.Add("IN_IFRM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.IFRM;
                    cmd.Parameters.Add("IN_NOCTH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.NOCTH;
                    cmd.Parameters.Add("IN_NOCTM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.NOCTM;
                    cmd.Parameters.Add("IN_INSTRUH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTRUH;
                    cmd.Parameters.Add("IN_INSTRUM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTRUM;
                    cmd.Parameters.Add("IN_INTERH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INTERH;
                    cmd.Parameters.Add("IN_INTERM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INTERM;
                    cmd.Parameters.Add("IN_REFORH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.REFORH;
                    cmd.Parameters.Add("IN_REFORM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.REFORM;
                    cmd.Parameters.Add("IN_OBSERVACION", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_HORA.OBSERVACION;
                    cmd.Parameters.Add("IN_HISTORICO", OracleDbType.Char, ParameterDirection.Input).Value = o_GENM_HORA.FLG_HISTORICO ? '1' : '0';
                    cmd.Parameters.Add("IN_PARTE_MENSUAL", OracleDbType.Char, ParameterDirection.Input).Value = o_GENM_HORA.FLG_PARTE_MENSUAL ? '1' : '0';

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_modifica_hora(T_GENM_HORA o_GENM_HORA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_MODIFICA_HORA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_ID_USUARIO_ACT", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("IN_FEC_ACT", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_HORA.FEC_ACT;

                    cmd.Parameters.Add("IN_ID_HORA", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_HORA;
                    //cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_PERSONAL_AERONAUTICO;
                    //cmd.Parameters.Add("IN_ID_MES", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_MES;
                    //cmd.Parameters.Add("IN_ID_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_ANO;
                    //cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_PERSONA_JURIDICA;
                    //cmd.Parameters.Add("IN_ID_TIPO_TRIPULACION", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_TRIPULACION;
                    //cmd.Parameters.Add("IN_ID_TIPO_AERONAVE_MODELO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_TIPO_AERONAVE_MODELO;
                    //cmd.Parameters.Add("IN_ID_TIPO_FUNCION", OracleDbType.Int32, ParameterDirection.Input).Value = 1;

                    cmd.Parameters.Add("IN_HORAH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.HORAH;
                    cmd.Parameters.Add("IN_HORAM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.HORAM;
                    cmd.Parameters.Add("IN_DIURH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.DIURH;
                    cmd.Parameters.Add("IN_DIURM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.DIURM;
                    cmd.Parameters.Add("IN_IFRH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.IFRH;
                    cmd.Parameters.Add("IN_IFRM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.IFRM;
                    cmd.Parameters.Add("IN_NOCTH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.NOCTH;
                    cmd.Parameters.Add("IN_NOCTM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.NOCTM;
                    cmd.Parameters.Add("IN_INSTRUH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTRUH;
                    cmd.Parameters.Add("IN_INSTRUM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTRUM;
                    cmd.Parameters.Add("IN_INTERH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INTERH;
                    cmd.Parameters.Add("IN_INTERM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INTERM;
                    cmd.Parameters.Add("IN_REFORH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.REFORH;
                    cmd.Parameters.Add("IN_REFORM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.REFORM;
                    cmd.Parameters.Add("IN_OBSERVACION", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_HORA.OBSERVACION;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_HORA prd_consulta_general_HV(int ID_PERSONAL_AERONAUTICO, int ID_TIPO_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_CONSULTA_HORAS_VUELO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_ACU_ANO_PREVIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_ACU_PRESENTE_ANO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TOTALES_GENERALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("OUT_CUR_ANO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("OUT_NOMBRE_COMPLETO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_DESC_FUNCION", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_DESC_TIPO_FUNCION", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_DESC_TIPO_TRIPULACION", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ULT_VUELO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TOTALES_JUNIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TOTALES_MAYO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONAL_AERONAUTICO;
                    cmd.Parameters.Add("IN_ID_TIPO_LICENCIA", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_LICENCIA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
                    o_GENM_HORA.ID_PERSONAL_AERONAUTICO = ID_PERSONAL_AERONAUTICO;
                    o_GENM_HORA.ID_TIPO_LICENCIA = ID_TIPO_LICENCIA;
                    o_GENM_HORA.l_GENM_HORA_ACUMULADO_ANO_PREVIO = new List<T_GENM_HORA>();
                    o_GENM_HORA.l_GENM_HORA_ACUMULADO_PRESENTE_ANO = new List<T_GENM_HORA>();
                    o_GENM_HORA.l_GENM_HORA_TOTALES_GENERALES = new List<T_GENM_HORA>();
                    o_GENM_HORA.l_GENM_HORA_TOTALES_JUNIO = new List<T_GENM_HORA>();
                    o_GENM_HORA.l_GENM_HORA_TOTALES_MAYO = new List<T_GENM_HORA>();
                    o_GENM_HORA.l_MAE_ANO = new List<T_MAE_ANO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_GENM_HORA.NOMBRE_COMPLETO = Convert.ToString(cmd.Parameters[4].Value.ToString());
                    o_GENM_HORA.DESC_TIPO_FUNCION = Convert.ToString(cmd.Parameters[6].Value.ToString());
                    o_GENM_HORA.FEC_ULT_VUELO = Convert.ToDateTime(cmd.Parameters[8].Value.ToString());

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HORA o_HORA = new T_GENM_HORA();
                        //o_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_HORA.DESC_TIPO_TRIPULACION = dr["DESC_TIPO_TRIPULACION"].ToString();
                        //o_GENM_HORA.DESC_ANO = (dr["FEC_REGIS"].ToString());

                        var HORAH = Convert.ToInt32(dr["T_HORAH"]);
                        var HORAM = Convert.ToInt32(dr["T_HORAM"]);
                        o_HORA.HORAH = CalcularHora(HORAH, HORAM);
                        o_HORA.HORAM = CalcularMinutos(HORAM);
                        var IFRH = Convert.ToInt32(dr["T_IFRH"]);
                        var IFRM = Convert.ToInt32(dr["T_IFRM"]);
                        o_HORA.IFRH = CalcularHora(IFRH, IFRM);
                        o_HORA.IFRM = CalcularMinutos(IFRM);
                        var DIURH = Convert.ToInt32(dr["T_DIURH"]);
                        var DIURM = Convert.ToInt32(dr["T_DIURM"]);
                        o_HORA.DIURH = CalcularHora(DIURH, DIURM);
                        o_HORA.DIURM = CalcularMinutos(DIURM);
                        var NOCTH = Convert.ToInt32(dr["T_NOCTH"]);
                        var NOCTM = Convert.ToInt32(dr["T_NOCTM"]);
                        o_HORA.NOCTH = CalcularHora(NOCTH, NOCTM);
                        o_HORA.NOCTM = CalcularMinutos(NOCTM);
                        var INSTRUH = Convert.ToInt32(dr["T_INSTRUH"]);
                        var INSTRUM = Convert.ToInt32(dr["T_INSTRUM"]);
                        o_HORA.INSTRUH = CalcularHora(INSTRUH, INSTRUM);
                        o_HORA.INSTRUM = CalcularMinutos(INSTRUM);
                        var INTERH = Convert.ToInt32(dr["T_INTERH"]);
                        var INTERM = Convert.ToInt32(dr["T_INTERM"]);
                        o_HORA.INTERH = CalcularHora(INTERH, INTERM);
                        o_HORA.INTERM = CalcularMinutos(INTERM);
                        var REFORH = Convert.ToInt32(dr["T_REFORH"]);
                        var REFORM = Convert.ToInt32(dr["T_REFORM"]);
                        o_HORA.REFORH = CalcularHora(REFORH, REFORM);
                        o_HORA.REFORM = CalcularMinutos(REFORM);
                        var TOTAL_ACUMULADOH = Convert.ToInt32(dr["T_ACUMULADOH"]);
                        var TOTAL_ACUMULADOM = Convert.ToInt32(dr["T_ACUMULADOM"]);
                        o_HORA.TOTAL_ACUMULADOH = CalcularHora(TOTAL_ACUMULADOH, TOTAL_ACUMULADOM); ;
                        o_HORA.TOTAL_ACUMULADOM = CalcularMinutos(TOTAL_ACUMULADOM);

                        o_GENM_HORA.l_GENM_HORA_ACUMULADO_ANO_PREVIO.Add(o_HORA);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_HORA o_HORA = new T_GENM_HORA();
                        o_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_HORA.DESC_TIPO_TRIPULACION = dr["DESC_TIPO_TRIPULACION"].ToString();
                        o_HORA.DESC_TIPO_AERONAVE_MODELO = dr["DESC_TIPO_AERONAVE_MODELO"].ToString();
                        o_HORA.DESC_MES = dr["DESC_MES"].ToString();
                        var HORAH = Convert.ToInt32(dr["HORAH"]);
                        var HORAM = Convert.ToInt32(dr["HORAM"]);
                        o_HORA.HORAH = CalcularHora(HORAH, HORAM);
                        o_HORA.HORAM = CalcularMinutos(HORAM);
                        var IFRH = Convert.ToInt32(dr["IFRH"]);
                        var IFRM = Convert.ToInt32(dr["IFRM"]);
                        o_HORA.IFRH = CalcularHora(IFRH, IFRM);
                        o_HORA.IFRM = CalcularMinutos(IFRM);
                        var DIURH = Convert.ToInt32(dr["DIURH"]);
                        var DIURM = Convert.ToInt32(dr["DIURM"]);
                        o_HORA.DIURH = CalcularHora(DIURH, DIURM);
                        o_HORA.DIURM = CalcularMinutos(DIURM);
                        var NOCTH = Convert.ToInt32(dr["NOCTH"]);
                        var NOCTM = Convert.ToInt32(dr["NOCTM"]);
                        o_HORA.NOCTH = CalcularHora(NOCTH, NOCTM);
                        o_HORA.NOCTM = CalcularMinutos(NOCTM);
                        var INSTRUH = Convert.ToInt32(dr["INSTRUH"]);
                        var INSTRUM = Convert.ToInt32(dr["INSTRUM"]);
                        o_HORA.INSTRUH = CalcularHora(INSTRUH, INSTRUM);
                        o_HORA.INSTRUM = CalcularMinutos(INSTRUM);
                        var INTERH = Convert.ToInt32(dr["INTERH"]);
                        var INTERM = Convert.ToInt32(dr["INTERM"]);
                        o_HORA.INTERH = CalcularHora(INTERH, INTERM);
                        o_HORA.INTERM = CalcularMinutos(INTERM);
                        var REFORH = Convert.ToInt32(dr["REFORH"]);
                        var REFORM = Convert.ToInt32(dr["REFORM"]);
                        o_HORA.REFORH = CalcularHora(REFORH, REFORM);
                        o_HORA.REFORM = CalcularMinutos(REFORM);
                        var ACUMULADO_MESH = Convert.ToInt32(dr["ACUMULADO_MESH"]);
                        var ACUMULADO_MESM = Convert.ToInt32(dr["ACUMULADO_MESM"]);
                        o_HORA.ACUMULADO_MESH = CalcularHora(ACUMULADO_MESH, ACUMULADO_MESM);
                        o_HORA.ACUMULADO_MESM = CalcularMinutos(ACUMULADO_MESM);
                        o_HORA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();

                        o_GENM_HORA.l_GENM_HORA_ACUMULADO_PRESENTE_ANO.Add(o_HORA);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HORA o_HORA = new T_GENM_HORA();
                        //o_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_HORA.DESC_TIPO_TRIPULACION = dr["DESC_TIPO_TRIPULACION"].ToString();
                        var HORAH = Convert.ToInt32(dr["T_HORAH"]);
                        var HORAM = Convert.ToInt32(dr["T_HORAM"]);
                        o_HORA.HORAH = CalcularHora(HORAH, HORAM);
                        o_HORA.HORAM = CalcularMinutos(HORAM);
                        var IFRH = Convert.ToInt32(dr["T_IFRH"]);
                        var IFRM = Convert.ToInt32(dr["T_IFRM"]);
                        o_HORA.IFRH = CalcularHora(IFRH, IFRM);
                        o_HORA.IFRM = CalcularMinutos(IFRM);
                        var DIURH = Convert.ToInt32(dr["T_DIURH"]);
                        var DIURM = Convert.ToInt32(dr["T_DIURM"]);
                        o_HORA.DIURH = CalcularHora(DIURH, DIURM);
                        o_HORA.DIURM = CalcularMinutos(DIURM);
                        var NOCTH = Convert.ToInt32(dr["T_NOCTH"]);
                        var NOCTM = Convert.ToInt32(dr["T_NOCTM"]);
                        o_HORA.NOCTH = CalcularHora(NOCTH, NOCTM);
                        o_HORA.NOCTM = CalcularMinutos(NOCTM);
                        var INSTRUH = Convert.ToInt32(dr["T_INSTRUH"]);
                        var INSTRUM = Convert.ToInt32(dr["T_INSTRUM"]);
                        o_HORA.INSTRUH = CalcularHora(INSTRUH, INSTRUM);
                        o_HORA.INSTRUM = CalcularMinutos(INSTRUM);
                        var INTERH = Convert.ToInt32(dr["T_INTERH"]);
                        var INTERM = Convert.ToInt32(dr["T_INTERM"]);
                        o_HORA.INTERH = CalcularHora(INTERH, INTERM);
                        o_HORA.INTERM = CalcularMinutos(INTERM);
                        var REFORH = Convert.ToInt32(dr["T_REFORH"]);
                        var REFORM = Convert.ToInt32(dr["T_REFORM"]);
                        o_HORA.REFORH = CalcularHora(REFORH, REFORM);
                        o_HORA.REFORM = CalcularMinutos(REFORM);
                        var TOTAL_ACUMULADOH = Convert.ToInt32(dr["T_ACUMULADOH"]);
                        var TOTAL_ACUMULADOM = Convert.ToInt32(dr["T_ACUMULADOM"]);
                        o_HORA.TOTAL_ACUMULADOH = CalcularHora(TOTAL_ACUMULADOH, TOTAL_ACUMULADOM);
                        o_HORA.TOTAL_ACUMULADOM = CalcularMinutos(TOTAL_ACUMULADOM);

                        o_GENM_HORA.l_GENM_HORA_TOTALES_GENERALES.Add(o_HORA);
                    }
                                       

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_ANO o_MAE_ANO = new T_MAE_ANO();
                        o_MAE_ANO.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_MAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_HORA.l_MAE_ANO.Add(o_MAE_ANO);
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_HORA o_HORA = new T_GENM_HORA();
                        //o_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_HORA.DESC_TIPO_TRIPULACION = dr["DESC_TIPO_TRIPULACION"].ToString();
                        var HORAH = Convert.ToInt32(dr["T_HORAH"]);
                        var HORAM = Convert.ToInt32(dr["T_HORAM"]);
                        o_HORA.HORAH = CalcularHora(HORAH, HORAM);
                        o_HORA.HORAM = CalcularMinutos(HORAM);
                        var IFRH = Convert.ToInt32(dr["T_IFRH"]);
                        var IFRM = Convert.ToInt32(dr["T_IFRM"]);
                        o_HORA.IFRH = CalcularHora(IFRH, IFRM);
                        o_HORA.IFRM = CalcularMinutos(IFRM);
                        var DIURH = Convert.ToInt32(dr["T_DIURH"]);
                        var DIURM = Convert.ToInt32(dr["T_DIURM"]);
                        o_HORA.DIURH = CalcularHora(DIURH, DIURM);
                        o_HORA.DIURM = CalcularMinutos(DIURM);
                        var NOCTH = Convert.ToInt32(dr["T_NOCTH"]);
                        var NOCTM = Convert.ToInt32(dr["T_NOCTM"]);
                        o_HORA.NOCTH = CalcularHora(NOCTH, NOCTM);
                        o_HORA.NOCTM = CalcularMinutos(NOCTM);
                        var INSTRUH = Convert.ToInt32(dr["T_INSTRUH"]);
                        var INSTRUM = Convert.ToInt32(dr["T_INSTRUM"]);
                        o_HORA.INSTRUH = CalcularHora(INSTRUH, INSTRUM);
                        o_HORA.INSTRUM = CalcularMinutos(INSTRUM);
                        var INTERH = Convert.ToInt32(dr["T_INTERH"]);
                        var INTERM = Convert.ToInt32(dr["T_INTERM"]);
                        o_HORA.INTERH = CalcularHora(INTERH, INTERM);
                        o_HORA.INTERM = CalcularMinutos(INTERM);
                        var REFORH = Convert.ToInt32(dr["T_REFORH"]);
                        var REFORM = Convert.ToInt32(dr["T_REFORM"]);
                        o_HORA.REFORH = CalcularHora(REFORH, REFORM);
                        o_HORA.REFORM = CalcularMinutos(REFORM);
                        var TOTAL_ACUMULADOH = Convert.ToInt32(dr["T_ACUMULADOH"]);
                        var TOTAL_ACUMULADOM = Convert.ToInt32(dr["T_ACUMULADOM"]);
                        o_HORA.TOTAL_ACUMULADOH = CalcularHora(TOTAL_ACUMULADOH, TOTAL_ACUMULADOM);
                        o_HORA.TOTAL_ACUMULADOM = CalcularMinutos(TOTAL_ACUMULADOM);

                        o_GENM_HORA.l_GENM_HORA_TOTALES_JUNIO.Add(o_HORA);
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_HORA o_HORA = new T_GENM_HORA();
                        //o_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_HORA.DESC_TIPO_TRIPULACION = dr["DESC_TIPO_TRIPULACION"].ToString();
                        var HORAH = Convert.ToInt32(dr["T_HORAH"]);
                        var HORAM = Convert.ToInt32(dr["T_HORAM"]);
                        o_HORA.HORAH = CalcularHora(HORAH, HORAM);
                        o_HORA.HORAM = CalcularMinutos(HORAM);
                        var IFRH = Convert.ToInt32(dr["T_IFRH"]);
                        var IFRM = Convert.ToInt32(dr["T_IFRM"]);
                        o_HORA.IFRH = CalcularHora(IFRH, IFRM);
                        o_HORA.IFRM = CalcularMinutos(IFRM);
                        var DIURH = Convert.ToInt32(dr["T_DIURH"]);
                        var DIURM = Convert.ToInt32(dr["T_DIURM"]);
                        o_HORA.DIURH = CalcularHora(DIURH, DIURM);
                        o_HORA.DIURM = CalcularMinutos(DIURM);
                        var NOCTH = Convert.ToInt32(dr["T_NOCTH"]);
                        var NOCTM = Convert.ToInt32(dr["T_NOCTM"]);
                        o_HORA.NOCTH = CalcularHora(NOCTH, NOCTM);
                        o_HORA.NOCTM = CalcularMinutos(NOCTM);
                        var INSTRUH = Convert.ToInt32(dr["T_INSTRUH"]);
                        var INSTRUM = Convert.ToInt32(dr["T_INSTRUM"]);
                        o_HORA.INSTRUH = CalcularHora(INSTRUH, INSTRUM);
                        o_HORA.INSTRUM = CalcularMinutos(INSTRUM);
                        var INTERH = Convert.ToInt32(dr["T_INTERH"]);
                        var INTERM = Convert.ToInt32(dr["T_INTERM"]);
                        o_HORA.INTERH = CalcularHora(INTERH, INTERM);
                        o_HORA.INTERM = CalcularMinutos(INTERM);
                        var REFORH = Convert.ToInt32(dr["T_REFORH"]);
                        var REFORM = Convert.ToInt32(dr["T_REFORM"]);
                        o_HORA.REFORH = CalcularHora(REFORH, REFORM);
                        o_HORA.REFORM = CalcularMinutos(REFORM);
                        var TOTAL_ACUMULADOH = Convert.ToInt32(dr["T_ACUMULADOH"]);
                        var TOTAL_ACUMULADOM = Convert.ToInt32(dr["T_ACUMULADOM"]);
                        o_HORA.TOTAL_ACUMULADOH = CalcularHora(TOTAL_ACUMULADOH, TOTAL_ACUMULADOM);
                        o_HORA.TOTAL_ACUMULADOM = CalcularMinutos(TOTAL_ACUMULADOM);

                        o_GENM_HORA.l_GENM_HORA_TOTALES_MAYO.Add(o_HORA);
                    }


                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        public T_GENM_HORA prd_detalle_anos_anteriores(string XID_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_DETALLE_HORAS_CONVALIDACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_TIPO_TRIPULACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_ANO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_MES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_NOMBRE_COMPLETO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
                    o_GENM_HORA.l_MAE_TRIPULACION = new List<T_MAE_TRIPULACION>();
                    o_GENM_HORA.l_MAE_ANO = new List<T_MAE_ANO>();
                    o_GENM_HORA.l_MAE_MES = new List<T_MAE_MES>();
                    o_GENM_HORA.NOMBRE_COMPLETO = Convert.ToString(cmd.Parameters[3].Value.ToString());

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TRIPULACION o_MAE_TRIPULACION = new T_MAE_TRIPULACION();
                        o_MAE_TRIPULACION.ID_TRIPULACION = Convert.ToInt32(dr["ID_TIPO_TRIPULACION"]);
                        o_MAE_TRIPULACION.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_HORA.l_MAE_TRIPULACION.Add(o_MAE_TRIPULACION);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_ANO o_MAE_ANO = new T_MAE_ANO();
                        o_MAE_ANO.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_MAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_HORA.l_MAE_ANO.Add(o_MAE_ANO);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_MES o_MAE_MES = new T_MAE_MES();
                        o_MAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_MAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_HORA.l_MAE_MES.Add(o_MAE_MES);
                    }

                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        public T_GENM_HORA prd_hora_anos_anteriores(int ID_TRIPULACION, int ID_ANO, int ID_MES, int ID_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_HORA_ANOS_ANTERIORES", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_HORA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_TIPO_TRIPULACION", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TRIPULACION;
                    cmd.Parameters.Add("IN_ID_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_ANO;
                    cmd.Parameters.Add("IN_ID_MES", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONAL_AERONAUTICO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_HORA = new T_GENM_HORA();
                        o_GENM_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_GENM_HORA.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_GENM_HORA.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_GENM_HORA.HORAH = Convert.ToInt32(dr["HORAH"]);
                        o_GENM_HORA.HORAM = Convert.ToInt32(dr["HORAM"]);
                        o_GENM_HORA.IFRH = Convert.ToInt32(dr["IFRH"]);
                        o_GENM_HORA.IFRM = Convert.ToInt32(dr["IFRM"]);
                        o_GENM_HORA.DIURH = Convert.ToInt32(dr["DIURH"]);
                        o_GENM_HORA.DIURM = Convert.ToInt32(dr["DIURM"]);
                        o_GENM_HORA.NOCTH = Convert.ToInt32(dr["NOCTH"]);
                        o_GENM_HORA.NOCTM = Convert.ToInt32(dr["NOCTM"]);
                        o_GENM_HORA.INSTRUH = Convert.ToInt32(dr["INSTRUH"]);
                        o_GENM_HORA.INSTRUM = Convert.ToInt32(dr["INSTRUM"]);
                        o_GENM_HORA.INSTORH = Convert.ToInt32(dr["INSTORH"]);
                        o_GENM_HORA.INSTORM = Convert.ToInt32(dr["INSTORM"]);
                        o_GENM_HORA.INTERH = Convert.ToInt32(dr["INTERH"]);
                        o_GENM_HORA.INTERM = Convert.ToInt32(dr["INTERM"]);
                        o_GENM_HORA.REFORH = Convert.ToInt32(dr["REFORH"]);
                        o_GENM_HORA.REFORM = Convert.ToInt32(dr["REFORM"]);
                        o_GENM_HORA.DESC_ULT_VUELO = Convert.ToDateTime(dr["FEC_ULT_VUELO"]).ToString("dd/MM/yyyy");
                        o_GENM_HORA.OBSERVACION = dr["OBSERVACION"].ToString();

                    }

                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_horas_anos_anteriores(T_GENM_HORA o_GENM_HORA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_INS_HORA_CONVALIDACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_ID_USUARIO_REG", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_USUARIO_REG;
                    cmd.Parameters.Add("IN_FEC_REG", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_HORA.FEC_REG;

                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_PERSONAL_AERONAUTICO;
                    cmd.Parameters.Add("IN_ID_MES", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_MES;
                    cmd.Parameters.Add("IN_ID_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_ANO;
                    cmd.Parameters.Add("IN_ID_TIPO_TRIPULACION", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_TRIPULACION;
                    
                    cmd.Parameters.Add("IN_HORAH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.HORAH;
                    cmd.Parameters.Add("IN_HORAM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.HORAM;
                    cmd.Parameters.Add("IN_IFRH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.IFRH;
                    cmd.Parameters.Add("IN_IFRM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.IFRM;
                    cmd.Parameters.Add("IN_DIURH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.DIURH;
                    cmd.Parameters.Add("IN_DIURM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.DIURM;
                    cmd.Parameters.Add("IN_NOCTH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.NOCTH;
                    cmd.Parameters.Add("IN_NOCTM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.NOCTM;
                    cmd.Parameters.Add("IN_INSTRUH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTRUH;
                    cmd.Parameters.Add("IN_INSTRUM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTRUM;
                    cmd.Parameters.Add("IN_INSTORH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTORH;
                    cmd.Parameters.Add("IN_INSTORM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTORM;
                    cmd.Parameters.Add("IN_INTERH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INTERH;
                    cmd.Parameters.Add("IN_INTERM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INTERM;
                    cmd.Parameters.Add("IN_FEC_ULT_VUELO", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_HORA.DESC_ULT_VUELO);
                    cmd.Parameters.Add("IN_OBSERVACION", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_HORA.OBSERVACION;
                    cmd.Parameters.Add("IN_FEC_REGIS", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_HORA.FEC_REGIS;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_modifica_horas_anos_anteriores(T_GENM_HORA o_GENM_HORA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_MOD_HORA_CONVALIDACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_ID_USUARIO_ACT", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("IN_FEC_ACT", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_HORA.FEC_ACT;

                    cmd.Parameters.Add("IN_ID_HORA", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_HORA;

                    cmd.Parameters.Add("IN_HORAH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.HORAH;
                    cmd.Parameters.Add("IN_HORAM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.HORAM;
                    cmd.Parameters.Add("IN_IFRH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.IFRH;
                    cmd.Parameters.Add("IN_IFRM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.IFRM;
                    cmd.Parameters.Add("IN_DIURH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.DIURH;
                    cmd.Parameters.Add("IN_DIURM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.DIURM;
                    cmd.Parameters.Add("IN_NOCTH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.NOCTH;
                    cmd.Parameters.Add("IN_NOCTM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.NOCTM;
                    cmd.Parameters.Add("IN_INSTRUH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTRUH;
                    cmd.Parameters.Add("IN_INSTRUM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTRUM;
                    cmd.Parameters.Add("IN_INSTORH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTORH;
                    cmd.Parameters.Add("IN_INSTORM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INSTORM;
                    cmd.Parameters.Add("IN_INTERH", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INTERH;
                    cmd.Parameters.Add("IN_INTERM", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.INTERM;

                    o_GENM_HORA.FEC_ULT_VUELO = Convert.ToDateTime(o_GENM_HORA.DESC_ULT_VUELO);

                    cmd.Parameters.Add("IN_FEC_ULT_VUELO", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_HORA.FEC_ULT_VUELO;
                    cmd.Parameters.Add("IN_OBSERVACION", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_HORA.OBSERVACION;
                    cmd.Parameters.Add("IN_FEC_REGIS", OracleDbType.Date, ParameterDirection.Input).Value = new DateTime(Convert.ToInt32(o_GENM_HORA.FEC_ULT_VUELO.Year), o_GENM_HORA.FEC_ULT_VUELO.Month, 1);
 
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GENM_HORA prd_personal_tripu_periodo(int ID_TIPO_AERONAVE_MODELO, int ID_PERSONA_JURIDICA, int ID_TRIPULACION, DateTime FEC_REG)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_PERSONAL_TRIPU_POR_PERIODO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PERSONAL_AERONAUTICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("IN_ID_TIPO_TRIPULACION", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TRIPULACION;
                    cmd.Parameters.Add("IN_ID_TIPO_AERONAVE_MODELO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_AERONAVE_MODELO;
                    cmd.Parameters.Add("IN_FEC_REG", OracleDbType.Date, ParameterDirection.Input).Value = FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
                    o_GENM_HORA.l_GENM_PERSONAL_AERONAUTICO = new List<T_GENM_PERSONAL_AERONAUTICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                        o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();

                        o_GENM_HORA.l_GENM_PERSONAL_AERONAUTICO.Add(o_GENM_PERSONAL_AERONAUTICO);
                    }

                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        private int CalcularHora(int HORA, int MIN)
        {
            var HORAS_AUMENTO = 0;

            if (MIN > 59)
            {
                HORAS_AUMENTO = Convert.ToInt32(MIN / 60);
            }

            return HORA + HORAS_AUMENTO;
        }

        private int CalcularMinutos(int MIN)
        {
            if (MIN > 59)
	        {
                MIN = Convert.ToInt32(MIN % 60);
	        }

            return MIN;
        }

        public T_GENM_HORA prd_obtener_hora(int ID_HORA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_OBTENER_HORA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_HORA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_HORA", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HORA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = default(T_GENM_HORA);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_HORA = new T_GENM_HORA();
                        o_GENM_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_GENM_HORA.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_GENM_HORA.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_GENM_HORA.HORAH = Convert.ToInt32(dr["HORAH"]);
                        o_GENM_HORA.HORAM = Convert.ToInt32(dr["HORAM"]);
                        o_GENM_HORA.IFRH = Convert.ToInt32(dr["IFRH"]);
                        o_GENM_HORA.IFRM = Convert.ToInt32(dr["IFRM"]);
                        o_GENM_HORA.DIURH = Convert.ToInt32(dr["DIURH"]);
                        o_GENM_HORA.DIURM = Convert.ToInt32(dr["DIURM"]);
                        o_GENM_HORA.NOCTH = Convert.ToInt32(dr["NOCTH"]);
                        o_GENM_HORA.NOCTM = Convert.ToInt32(dr["NOCTM"]);
                        o_GENM_HORA.INSTRUH = Convert.ToInt32(dr["INSTRUH"]);
                        o_GENM_HORA.INSTRUM = Convert.ToInt32(dr["INSTRUM"]);
                        o_GENM_HORA.INTERH = Convert.ToInt32(dr["INTERH"]);
                        o_GENM_HORA.INTERM = Convert.ToInt32(dr["INTERM"]);
                        o_GENM_HORA.REFORH = Convert.ToInt32(dr["REFORH"]);
                        o_GENM_HORA.REFORM = Convert.ToInt32(dr["REFORM"]);
                        o_GENM_HORA.OBSERVACION = dr["OBSERVACION"].ToString();
                        // Detalle
                        o_GENM_HORA.DESC_TIPO_TRIPULACION = dr["DESC_TIPO_TRIPULACION"].ToString();
                        o_GENM_HORA.DESC_TIPO_AERONAVE_MODELO = dr["DESC_TIPO_AERONAVE_MODELO"].ToString();
                        o_GENM_HORA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_GENM_HORA.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString();
                        o_GENM_HORA.DESC_MES = dr["DESC_MES"].ToString();
                        o_GENM_HORA.USUARIO_REG = dr["USUARIO_REG"].ToString();
                        o_GENM_HORA.FLG_PARTE_MENSUAL = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PARTE_MENSUAL"]));
                    }

                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        public T_GENM_HORA prd_obtener_hora_anos_anteriores(int ID_HORA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_OBTENER_HORA_ANOS_ANT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_HORA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_HORA", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HORA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = default(T_GENM_HORA);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_HORA = new T_GENM_HORA();
                        o_GENM_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_GENM_HORA.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_GENM_HORA.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_GENM_HORA.HORAH = Convert.ToInt32(dr["HORAH"]);
                        o_GENM_HORA.DESC_ANO = dr["DES_ANO"].ToString();
                        o_GENM_HORA.HORAM = Convert.ToInt32(dr["HORAM"]);
                        o_GENM_HORA.IFRH = Convert.ToInt32(dr["IFRH"]);
                        o_GENM_HORA.IFRM = Convert.ToInt32(dr["IFRM"]);
                        o_GENM_HORA.DIURH = Convert.ToInt32(dr["DIURH"]);
                        o_GENM_HORA.DIURM = Convert.ToInt32(dr["DIURM"]);
                        o_GENM_HORA.NOCTH = Convert.ToInt32(dr["NOCTH"]);
                        o_GENM_HORA.NOCTM = Convert.ToInt32(dr["NOCTM"]);
                        o_GENM_HORA.INSTRUH = Convert.ToInt32(dr["INSTRUH"]);
                        o_GENM_HORA.INSTRUM = Convert.ToInt32(dr["INSTRUM"]);
                        o_GENM_HORA.INSTORH = Convert.ToInt32(dr["INSTORH"]);
                        o_GENM_HORA.INSTORM = Convert.ToInt32(dr["INSTORM"]);
                        o_GENM_HORA.INTERH = Convert.ToInt32(dr["INTERH"]);
                        o_GENM_HORA.INTERM = Convert.ToInt32(dr["INTERM"]);
                        o_GENM_HORA.DESC_ULT_VUELO = Convert.ToDateTime(dr["FEC_ULT_VUELO"]).ToString("dd/MM/yyyy");
                        o_GENM_HORA.OBSERVACION = dr["OBSERVACION"].ToString();
                        // Detalle
                        o_GENM_HORA.DESC_TIPO_TRIPULACION = dr["DESC_TIPO_TRIPULACION"].ToString();
                        o_GENM_HORA.USUARIO_REG = dr["USUARIO_REG"].ToString();
                    }

                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        public T_GENM_HORA prd_horas_vuelo_ano(int ID_PERSONAL_AERONAUTICO, int ID_TIPO_LICENCIA, int ID_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_HORAS_VUELO_ANO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_ACU_PRESENTE_ANO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TOTALES_GENERALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_NOMBRE_COMPLETO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_DESC_ANO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_DESC_TIPO_FUNCION", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONAL_AERONAUTICO;
                    cmd.Parameters.Add("IN_ID_TIPO_LICENCIA", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_LICENCIA;
                    cmd.Parameters.Add("IN_ID_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_ANO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
                    o_GENM_HORA.l_GENM_HORA_ACUMULADO_PRESENTE_ANO = new List<T_GENM_HORA>();
                    o_GENM_HORA.l_GENM_HORA_TOTALES_GENERALES = new List<T_GENM_HORA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_GENM_HORA.NOMBRE_COMPLETO = Convert.ToString(cmd.Parameters[2].Value.ToString());
                    o_GENM_HORA.DESC_ANO = Convert.ToString(cmd.Parameters[3].Value.ToString());
                    o_GENM_HORA.DESC_TIPO_FUNCION = Convert.ToString(cmd.Parameters[4].Value.ToString());

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HORA o_HORA = new T_GENM_HORA();
                        o_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_HORA.DESC_TIPO_TRIPULACION = dr["DESC_TIPO_TRIPULACION"].ToString();
                        o_HORA.DESC_TIPO_AERONAVE_MODELO = dr["DESC_TIPO_AERONAVE_MODELO"].ToString();
                        o_HORA.DESC_MES = dr["DESC_MES"].ToString();
                        var HORAH = Convert.ToInt32(dr["HORAH"]);
                        var HORAM = Convert.ToInt32(dr["HORAM"]);
                        o_HORA.HORAH = CalcularHora(HORAH, HORAM);
                        o_HORA.HORAM = CalcularMinutos(HORAM);
                        var IFRH = Convert.ToInt32(dr["IFRH"]);
                        var IFRM = Convert.ToInt32(dr["IFRM"]);
                        o_HORA.IFRH = CalcularHora(IFRH, IFRM);
                        o_HORA.IFRM = CalcularMinutos(IFRM);
                        var DIURH = Convert.ToInt32(dr["DIURH"]);
                        var DIURM = Convert.ToInt32(dr["DIURM"]);
                        o_HORA.DIURH = CalcularHora(DIURH, DIURM);
                        o_HORA.DIURM = CalcularMinutos(DIURM);
                        var NOCTH = Convert.ToInt32(dr["NOCTH"]);
                        var NOCTM = Convert.ToInt32(dr["NOCTM"]);
                        o_HORA.NOCTH = CalcularHora(NOCTH, NOCTM);
                        o_HORA.NOCTM = CalcularMinutos(NOCTM);
                        var INSTRUH = Convert.ToInt32(dr["INSTRUH"]);
                        var INSTRUM = Convert.ToInt32(dr["INSTRUM"]);
                        o_HORA.INSTRUH = CalcularHora(INSTRUH, INSTRUM);
                        o_HORA.INSTRUM = CalcularMinutos(INSTRUM);
                        var INTERH = Convert.ToInt32(dr["INTERH"]);
                        var INTERM = Convert.ToInt32(dr["INTERM"]);
                        o_HORA.INTERH = CalcularHora(INTERH, INTERM);
                        o_HORA.INTERM = CalcularMinutos(INTERM);
                        var REFORH = Convert.ToInt32(dr["REFORH"]);
                        var REFORM = Convert.ToInt32(dr["REFORM"]);
                        o_HORA.REFORH = CalcularHora(REFORH, REFORM);
                        o_HORA.REFORM = CalcularMinutos(REFORM);
                        var ACUMULADO_MESH = Convert.ToInt32(dr["ACUMULADO_MESH"]);
                        var ACUMULADO_MESM = Convert.ToInt32(dr["ACUMULADO_MESM"]);
                        o_HORA.ACUMULADO_MESH = CalcularHora(ACUMULADO_MESH, ACUMULADO_MESM);
                        o_HORA.ACUMULADO_MESM = CalcularMinutos(ACUMULADO_MESM);
                        o_HORA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();

                        o_GENM_HORA.l_GENM_HORA_ACUMULADO_PRESENTE_ANO.Add(o_HORA);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_HORA o_HORA = new T_GENM_HORA();
                        //o_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_HORA.DESC_TIPO_TRIPULACION = dr["DESC_TIPO_TRIPULACION"].ToString();
                        var HORAH = Convert.ToInt32(dr["T_HORAH"]);
                        var HORAM = Convert.ToInt32(dr["T_HORAM"]);
                        o_HORA.HORAH = CalcularHora(HORAH, HORAM);
                        o_HORA.HORAM = CalcularMinutos(HORAM);
                        var IFRH = Convert.ToInt32(dr["T_IFRH"]);
                        var IFRM = Convert.ToInt32(dr["T_IFRM"]);
                        o_HORA.IFRH = CalcularHora(IFRH, IFRM);
                        o_HORA.IFRM = CalcularMinutos(IFRM);
                        var DIURH = Convert.ToInt32(dr["T_DIURH"]);
                        var DIURM = Convert.ToInt32(dr["T_DIURM"]);
                        o_HORA.DIURH = CalcularHora(DIURH, DIURM);
                        o_HORA.DIURM = CalcularMinutos(DIURM);
                        var NOCTH = Convert.ToInt32(dr["T_NOCTH"]);
                        var NOCTM = Convert.ToInt32(dr["T_NOCTM"]);
                        o_HORA.NOCTH = CalcularHora(NOCTH, NOCTM);
                        o_HORA.NOCTM = CalcularMinutos(NOCTM);
                        var INSTRUH = Convert.ToInt32(dr["T_INSTRUH"]);
                        var INSTRUM = Convert.ToInt32(dr["T_INSTRUM"]);
                        o_HORA.INSTRUH = CalcularHora(INSTRUH, INSTRUM);
                        o_HORA.INSTRUM = CalcularMinutos(INSTRUM);
                        var INTERH = Convert.ToInt32(dr["T_INTERH"]);
                        var INTERM = Convert.ToInt32(dr["T_INTERM"]);
                        o_HORA.INTERH = CalcularHora(INTERH, INTERM);
                        o_HORA.INTERM = CalcularMinutos(INTERM);
                        var REFORH = Convert.ToInt32(dr["T_REFORH"]);
                        var REFORM = Convert.ToInt32(dr["T_REFORM"]);
                        o_HORA.REFORH = CalcularHora(REFORH, REFORM);
                        o_HORA.REFORM = CalcularMinutos(REFORM);
                        //var TOTAL_ACUMULADOH = Convert.ToInt32(dr["T_ACUMULADOH"]);
                        //var TOTAL_ACUMULADOM = Convert.ToInt32(dr["T_ACUMULADOM"]);
                        //o_HORA.TOTAL_ACUMULADOH = CalcularHora(TOTAL_ACUMULADOH, TOTAL_ACUMULADOM);
                        //o_HORA.TOTAL_ACUMULADOM = CalcularMinutos(TOTAL_ACUMULADOM);

                        o_GENM_HORA.l_GENM_HORA_TOTALES_GENERALES.Add(o_HORA);
                    }

                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        public T_GENM_HORA prd_detalle_horas(int ID_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_DETALLE_HORAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_TIPO_TRIPULACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_ANO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_MES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_PERSONA_JURIDICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_NOMBRE_COMPLETO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONAL_AERONAUTICO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
                    o_GENM_HORA.l_MAE_TRIPULACION = new List<T_MAE_TRIPULACION>();
                    o_GENM_HORA.l_MAE_ANO = new List<T_MAE_ANO>();
                    o_GENM_HORA.l_MAE_MES = new List<T_MAE_MES>();
                    o_GENM_HORA.l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    o_GENM_HORA.ID_PERSONAL_AERONAUTICO = ID_PERSONAL_AERONAUTICO;
                    o_GENM_HORA.NOMBRE_COMPLETO = Convert.ToString(cmd.Parameters[4].Value.ToString());

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TRIPULACION o_MAE_TRIPULACION = new T_MAE_TRIPULACION();
                        o_MAE_TRIPULACION.ID_TRIPULACION = Convert.ToInt32(dr["ID_TIPO_TRIPULACION"]);
                        o_MAE_TRIPULACION.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_HORA.l_MAE_TRIPULACION.Add(o_MAE_TRIPULACION);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_ANO o_MAE_ANO = new T_MAE_ANO();
                        o_MAE_ANO.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_MAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_HORA.l_MAE_ANO.Add(o_MAE_ANO);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_MES o_MAE_MES = new T_MAE_MES();
                        o_MAE_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_MAE_MES.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_HORA.l_MAE_MES.Add(o_MAE_MES);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();

                        o_GENM_HORA.l_GENM_PERSONA_JURIDICA.Add(o_GENM_PERSONA_JURIDICA);
                    }

                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        public T_GENM_HORA prd_hora_interno(int ID_PERSONA_JURIDICA, int ID_TIPO_AERONAVE_MODELO, int ID_TRIPULACION, int ID_ANO, int ID_MES, int ID_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_HORA_INTERNO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_HORA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_TIPO_TRIPULACION", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TRIPULACION;
                    cmd.Parameters.Add("IN_ID_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_ANO;
                    cmd.Parameters.Add("IN_ID_MES", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONAL_AERONAUTICO;
                    cmd.Parameters.Add("IN_ID_TIPO_AERONAVE_MODELO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_AERONAVE_MODELO;
                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_HORA = new T_GENM_HORA();
                        o_GENM_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_GENM_HORA.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_GENM_HORA.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_GENM_HORA.HORAH = Convert.ToInt32(dr["HORAH"]);
                        o_GENM_HORA.HORAM = Convert.ToInt32(dr["HORAM"]);
                        o_GENM_HORA.IFRH = Convert.ToInt32(dr["IFRH"]);
                        o_GENM_HORA.IFRM = Convert.ToInt32(dr["IFRM"]);
                        o_GENM_HORA.DIURH = Convert.ToInt32(dr["DIURH"]);
                        o_GENM_HORA.DIURM = Convert.ToInt32(dr["DIURM"]);
                        o_GENM_HORA.NOCTH = Convert.ToInt32(dr["NOCTH"]);
                        o_GENM_HORA.NOCTM = Convert.ToInt32(dr["NOCTM"]);
                        o_GENM_HORA.INSTRUH = Convert.ToInt32(dr["INSTRUH"]);
                        o_GENM_HORA.INSTRUM = Convert.ToInt32(dr["INSTRUM"]);
                        o_GENM_HORA.INTERH = Convert.ToInt32(dr["INTERH"]);
                        o_GENM_HORA.INTERM = Convert.ToInt32(dr["INTERM"]);
                        o_GENM_HORA.REFORH = Convert.ToInt32(dr["REFORH"]);
                        o_GENM_HORA.REFORM = Convert.ToInt32(dr["REFORM"]);
                        o_GENM_HORA.OBSERVACION = dr["OBSERVACION"].ToString();

                    }

                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        public Dictionary<string, object> prd_procesar_acumulado(T_GENM_HORA o_GENM_HORA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.SP_PROCESAR_ACUMULADO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_ID_USUARIO_ACT", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("IN_FEC_ACT", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_HORA.FEC_ACT;

                    cmd.Parameters.Add("IN_ID_ANO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_HORA.ID_ANO;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GENM_HORA prd_horas_vuelo_historico(int ID_PERSONAL_AERONAUTICO, int ID_TIPO_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.PRD_HORAS_VUELO_HISTORICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_TOTALES_GENERALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONAL_AERONAUTICO;
                    cmd.Parameters.Add("IN_ID_TIPO_LICENCIA", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_LICENCIA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
                    o_GENM_HORA.l_GENM_HORA_TOTALES_GENERALES = new List<T_GENM_HORA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HORA o_HORA = new T_GENM_HORA();
                        o_HORA.ID_HORA = Convert.ToInt32(dr["ID_HORA"]);
                        o_HORA.DESC_TIPO_TRIPULACION = dr["DESC_TIPO_TRIPULACION"].ToString();
                        o_HORA.FEC_ULT_VUELO = Convert.ToDateTime(dr["FEC_ULT_VUELO"]);
                        var HORAH = Convert.ToInt32(dr["T_HORAH"]);
                        var HORAM = Convert.ToInt32(dr["T_HORAM"]);
                        o_HORA.HORAH = CalcularHora(HORAH, HORAM);
                        o_HORA.HORAM = CalcularMinutos(HORAM);
                        var IFRH = Convert.ToInt32(dr["T_IFRH"]);
                        var IFRM = Convert.ToInt32(dr["T_IFRM"]);
                        o_HORA.IFRH = CalcularHora(IFRH, IFRM);
                        o_HORA.IFRM = CalcularMinutos(IFRM);
                        var DIURH = Convert.ToInt32(dr["T_DIURH"]);
                        var DIURM = Convert.ToInt32(dr["T_DIURM"]);
                        o_HORA.DIURH = CalcularHora(DIURH, DIURM);
                        o_HORA.DIURM = CalcularMinutos(DIURM);
                        var NOCTH = Convert.ToInt32(dr["T_NOCTH"]);
                        var NOCTM = Convert.ToInt32(dr["T_NOCTM"]);
                        o_HORA.NOCTH = CalcularHora(NOCTH, NOCTM);
                        o_HORA.NOCTM = CalcularMinutos(NOCTM);
                        var INSTRUH = Convert.ToInt32(dr["T_INSTRUH"]);
                        var INSTRUM = Convert.ToInt32(dr["T_INSTRUM"]);
                        o_HORA.INSTRUH = CalcularHora(INSTRUH, INSTRUM);
                        o_HORA.INSTRUM = CalcularMinutos(INSTRUM);
                        var INTERH = Convert.ToInt32(dr["T_INTERH"]);
                        var INTERM = Convert.ToInt32(dr["T_INTERM"]);
                        o_HORA.INTERH = CalcularHora(INTERH, INTERM);
                        o_HORA.INTERM = CalcularMinutos(INTERM);
                        var REFORH = Convert.ToInt32(dr["T_REFORH"]);
                        var REFORM = Convert.ToInt32(dr["T_REFORM"]);
                        o_HORA.REFORH = CalcularHora(REFORH, REFORM);
                        o_HORA.REFORM = CalcularMinutos(REFORM);
                        var TOTAL_ACUMULADOH = Convert.ToInt32(dr["T_ACUMULADOH"]);
                        var TOTAL_ACUMULADOM = Convert.ToInt32(dr["T_ACUMULADOM"]);
                        o_HORA.TOTAL_ACUMULADOH = CalcularHora(TOTAL_ACUMULADOH, TOTAL_ACUMULADOM); ;
                        o_HORA.TOTAL_ACUMULADOM = CalcularMinutos(TOTAL_ACUMULADOM);

                        o_GENM_HORA.l_GENM_HORA_TOTALES_GENERALES.Add(o_HORA);
                    }

                    cn.Close();

                    return o_GENM_HORA;
                }
            }
        }

        public Dictionary<string, object> prd_eliminar_horas_vuelo(T_GENM_HORA objHora)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.prd_eliminar_horas_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = objHora.ID_HORA;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objHora.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objHora.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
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

        public IEnumerable<T_GENM_HORA> prd_reporte_inconsistencias_horas_vuelo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_HORAS_VUELO.PDR_REP_INCONSISTENCIAS_HORAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_HORAS_VUELO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HORA> l_GENM_HORA = new List<T_GENM_HORA>();
                    
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HORA o_GENM_HORA = new T_GENM_HORA();
                        o_GENM_HORA.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_HORA.NOMBRE_COMPLETO = Convert.ToString(dr["NOMBRE_COMPLETO"]);
                        o_GENM_HORA.DESC_TIPO_TRIPULACION = Convert.ToString(dr["DESC_TIPO_TRIPULACION"]);
                        o_GENM_HORA.DESC_MES = dr["DESC_MES"].ToString();
                        var HORAH = Convert.ToInt32(dr["HORAH"]);
                        var HORAM = Convert.ToInt32(dr["HORAM"]);
                        o_GENM_HORA.HORAH = CalcularHora(HORAH, HORAM);
                        o_GENM_HORA.HORAM = CalcularMinutos(HORAM);
                        var IFRH = Convert.ToInt32(dr["IFRH"]);
                        var IFRM = Convert.ToInt32(dr["IFRM"]);
                        o_GENM_HORA.IFRH = CalcularHora(IFRH, IFRM);
                        o_GENM_HORA.IFRM = CalcularMinutos(IFRM);
                        var DIURH = Convert.ToInt32(dr["DIURH"]);
                        var DIURM = Convert.ToInt32(dr["DIURM"]);
                        o_GENM_HORA.DIURH = CalcularHora(DIURH, DIURM);
                        o_GENM_HORA.DIURM = CalcularMinutos(DIURM);
                        var NOCTH = Convert.ToInt32(dr["NOCTH"]);
                        var NOCTM = Convert.ToInt32(dr["NOCTM"]);
                        o_GENM_HORA.NOCTH = CalcularHora(NOCTH, NOCTM);
                        o_GENM_HORA.NOCTM = CalcularMinutos(NOCTM);
                        var INSTRUH = Convert.ToInt32(dr["INSTRUH"]);
                        var INSTRUM = Convert.ToInt32(dr["INSTRUM"]);
                        o_GENM_HORA.INSTRUH = CalcularHora(INSTRUH, INSTRUM);
                        o_GENM_HORA.INSTRUM = CalcularMinutos(INSTRUM);
                        var INTERH = Convert.ToInt32(dr["INTERH"]);
                        var INTERM = Convert.ToInt32(dr["INTERM"]);
                        o_GENM_HORA.INTERH = CalcularHora(INTERH, INTERM);
                        o_GENM_HORA.INTERM = CalcularMinutos(INTERM);
                        var REFORH = Convert.ToInt32(dr["REFORH"]);
                        var REFORM = Convert.ToInt32(dr["REFORM"]);
                        o_GENM_HORA.REFORH = CalcularHora(REFORH, REFORM);
                        o_GENM_HORA.REFORM = CalcularMinutos(REFORM);
                        o_GENM_HORA.FEC_REGIS = DataUtil.ObjectToDateTime(dr["FEC_REGIS"]);
                        o_GENM_HORA.FLG_HISTORICO = DataUtil.ObjectToBoolean(dr["FLG_HISTORICO"]);
                        o_GENM_HORA.FLG_CONVALIDACION = DataUtil.ObjectToBoolean(dr["FLG_CONVALIDACION"]);
                        o_GENM_HORA.FLG_PARTE_MENSUAL = DataUtil.ObjectToBoolean(dr["FLG_PARTE_MENSUAL"]);
                        o_GENM_HORA.LOGIN = Convert.ToString(dr["LOGIN"]);
                        o_GENM_HORA.FEC_REG = DataUtil.ObjectToDateTime(dr["FEC_REG"]);

                        l_GENM_HORA.Add(o_GENM_HORA);
                    }

                    cn.Close();

                    return l_GENM_HORA;
                }
            }
        }
    }
}
