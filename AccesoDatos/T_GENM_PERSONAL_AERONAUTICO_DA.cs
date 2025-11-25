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
    public class T_GENM_PERSONAL_AERONAUTICO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_PERSONAL_AERONAUTICO> prd_pagina_personal_aeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO, int page = 1, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_PAGINA_PERSONAL_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    
                    cmd.Parameters.Add("OUT_CUR_PERSONAL_AERONAUTICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;

                    cmd.Parameters.Add("IN_ID_TIPO_DOCUMENTO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("IN_NRO_DOCUMENTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO ?? "";
                    cmd.Parameters.Add("IN_APELLIDOS", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.APELLIDOS ?? "";
                    cmd.Parameters.Add("IN_NOMBRE_COMPLETO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO ?? "";
                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("IN_ID_TIPO_FUNCION", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_FUNCION;
                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO = new List<T_GENM_PERSONAL_AERONAUTICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONAL_AERONAUTICO obj_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                        obj_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.DESC_TIPO_DOCUMENTO = dr["DESC_TIPO_DOCUMENTO"].ToString();
                        obj_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        obj_GENM_PERSONAL_AERONAUTICO.XNUMERO_DOCUMENTO = CShrapEncryption.EncryptString(dr["NUMERO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        obj_GENM_PERSONAL_AERONAUTICO.XFECHA_NACIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_NACIMIENTO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.DESC_TIPO_GENERO = dr["DESC_TIPO_GENERO"].ToString();
                        obj_GENM_PERSONAL_AERONAUTICO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));

                        obj_GENM_PERSONAL_AERONAUTICO.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString());

                        l_GENM_PERSONAL_AERONAUTICO.Add(obj_GENM_PERSONAL_AERONAUTICO);
                    }

                    cn.Close();

                    return l_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_buscar_personal_aeronautico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_BUSCAR_PERSONAL_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_TIPO_DOCUMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_PERSONA_JURIDICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_FUNCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();
                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    List<T_MAE_TIPO_FUNCION> l_MAE_TIPO_FUNCION = new List<T_MAE_TIPO_FUNCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_MAE_TIPO_DOCUMENTO.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_DOCUMENTO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_MAE_TIPO_DOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        
                        l_MAE_TIPO_DOCUMENTO.Add(o_MAE_TIPO_DOCUMENTO);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();

                        l_GENM_PERSONA_JURIDICA.Add(o_GENM_PERSONA_JURIDICA);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_FUNCION o_MAE_TIPO_FUNCION = new T_MAE_TIPO_FUNCION();
                        o_MAE_TIPO_FUNCION.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_FUNCION.ID_TIPO_FUNCION = Convert.ToInt32(dr["ID_TIPO_FUNCION"]);
                        o_MAE_TIPO_FUNCION.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_FUNCION.Add(o_MAE_TIPO_FUNCION);
                    }

                    cn.Close();

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                    o_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_DOCUMENTO = l_MAE_TIPO_DOCUMENTO;
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;
                    o_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_FUNCION = l_MAE_TIPO_FUNCION;

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }


        public T_GENM_PERSONAL_AERONAUTICO prd_nuevo_personal_aeronautico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_NUEVO_PERSONAL_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_TIPO_DOCUMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_ESTADO_CIVIL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_GENERO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_PAIS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_NACIONALIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_COLOR_CABELLO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_COLOR_OJOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_DEPARTAMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();
                    List<T_MAE_TIPO_ESTADO_CIVIL> l_MAE_TIPO_ESTADO_CIVIL = new List<T_MAE_TIPO_ESTADO_CIVIL>();
                    List<T_MAE_TIPO_GENERO> l_MAE_TIPO_GENERO = new List<T_MAE_TIPO_GENERO>();
                    List<T_GENM_PAIS> l_GENM_PAIS = new List<T_GENM_PAIS>();
                    List<T_MAE_NACIONALIDAD> l_MAE_NACIONALIDAD = new List<T_MAE_NACIONALIDAD>();
                    List<T_MAE_COLOR_CABELLO> l_MAE_COLOR_CABELLO = new List<T_MAE_COLOR_CABELLO>();
                    List<T_MAE_COLOR_OJO> l_MAE_COLOR_OJO = new List<T_MAE_COLOR_OJO>();
                    List<T_GENM_DEPARTAMENTO> l_GENM_DEPARTAMENTO = new List<T_GENM_DEPARTAMENTO>();
                    
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_MAE_TIPO_DOCUMENTO.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_DOCUMENTO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_MAE_TIPO_DOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_MAE_TIPO_DOCUMENTO.CARACTERES = Convert.ToInt32(dr["CARACTERES"]);
                        o_MAE_TIPO_DOCUMENTO.ID_OLD = Convert.ToInt32(dr["ID_OLD"]);

                        l_MAE_TIPO_DOCUMENTO.Add(o_MAE_TIPO_DOCUMENTO);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_ESTADO_CIVIL o_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL();
                        o_MAE_TIPO_ESTADO_CIVIL.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_ESTADO_CIVIL.ID_TIPO_ESTADO_CIVIL = Convert.ToInt32(dr["ID_TIPO_ESTADO_CIVIL"]);
                        o_MAE_TIPO_ESTADO_CIVIL.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_ESTADO_CIVIL.Add(o_MAE_TIPO_ESTADO_CIVIL);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_GENERO o_MAE_TIPO_GENERO = new T_MAE_TIPO_GENERO();
                        o_MAE_TIPO_GENERO.XTIPOGENERO = CShrapEncryption.EncryptString
                            (dr["ID_TIPO_GENERO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_GENERO.ID_TIPO_GENERO = Convert.ToInt32(dr["ID_TIPO_GENERO"]);
                        o_MAE_TIPO_GENERO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_GENERO.Add(o_MAE_TIPO_GENERO);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PAIS o_GENM_PAIS = new T_GENM_PAIS();
                        o_GENM_PAIS.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PAIS.ID_PAIS = Convert.ToInt32(dr["ID_PAIS"]);
                        o_GENM_PAIS.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_PAIS.Add(o_GENM_PAIS);
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_NACIONALIDAD o_MAE_NACIONALIDAD = new T_MAE_NACIONALIDAD();
                        o_MAE_NACIONALIDAD.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_NACIONALIDAD.ID_NACIONALIDAD = Convert.ToInt32(dr["ID_NACIONALIDAD"]);
                        o_MAE_NACIONALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_NACIONALIDAD.Add(o_MAE_NACIONALIDAD);
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_COLOR_CABELLO o_MAE_COLOR_CABELLO = new T_MAE_COLOR_CABELLO();
                        o_MAE_COLOR_CABELLO.XID_COLOR_CABELLO = CShrapEncryption.EncryptString(dr["ID_COLOR_CABELLO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_COLOR_CABELLO.ID_COLOR_CABELLO = Convert.ToInt32(dr["ID_COLOR_CABELLO"]);
                        o_MAE_COLOR_CABELLO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_COLOR_CABELLO.Add(o_MAE_COLOR_CABELLO);
                    }

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_COLOR_OJO o_MAE_COLOR_OJO = new T_MAE_COLOR_OJO();
                        o_MAE_COLOR_OJO.XID_COLOR_OJO = CShrapEncryption.EncryptString(dr["ID_COLOR_OJOS"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_COLOR_OJO.ID_COLOR_OJO = Convert.ToInt32(dr["ID_COLOR_OJOS"]);
                        o_MAE_COLOR_OJO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_COLOR_OJO.Add(o_MAE_COLOR_OJO);
                    }

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_GENM_DEPARTAMENTO = new T_GENM_DEPARTAMENTO();
                        o_GENM_DEPARTAMENTO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DEPARTAMENTO.ID_DEPARTAMENTO = Convert.ToInt32(dr["ID_DEPARTAMENTO"]);
                        o_GENM_DEPARTAMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_DEPARTAMENTO.Add(o_GENM_DEPARTAMENTO);
                    }

                    cn.Close();

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                    o_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_DOCUMENTO = l_MAE_TIPO_DOCUMENTO;
                    o_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_ESTADO_CIVIL = l_MAE_TIPO_ESTADO_CIVIL;
                    o_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_GENERO = l_MAE_TIPO_GENERO;
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_PAIS = l_GENM_PAIS;
                    o_GENM_PERSONAL_AERONAUTICO.l_MAE_NACIONALIDAD = l_MAE_NACIONALIDAD;
                    o_GENM_PERSONAL_AERONAUTICO.l_MAE_COLOR_CABELLO = l_MAE_COLOR_CABELLO;
                    o_GENM_PERSONAL_AERONAUTICO.l_MAE_COLOR_OJO = l_MAE_COLOR_OJO;
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_DEPARTAMENTO = l_GENM_DEPARTAMENTO;

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_personal_aeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_INSERTAR_PER_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_ID_USUARIO_REG", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_USUARIO_REG;
                    cmd.Parameters.Add("IN_FEC_REG", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.FEC_REG;                    
                    cmd.Parameters.Add("IN_ID_TIPO_DOCUMENTO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("IN_NUMERO_DOCUMENTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("IN_APELLIDO_PATERNO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO.ToUpper().Trim();
                    cmd.Parameters.Add("IN_APELLIDO_MATERNO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO);
                    cmd.Parameters.Add("IN_NOMBRES", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.NOMBRES.ToUpper().Trim();
                    cmd.Parameters.Add("IN_CORREO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.CORREO;
                    cmd.Parameters.Add("IN_ID_TIPO_GENERO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_GENERO;
                    cmd.Parameters.Add("IN_TELEFONO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.TELEFONO;
                    cmd.Parameters.Add("IN_DIRECCION", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_PERSONAL_AERONAUTICO.DIRECCION);
                    cmd.Parameters.Add("IN_DIRECCION2", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_PERSONAL_AERONAUTICO.DIRECCION2);
                    cmd.Parameters.Add("IN_FECHA_NACIMIENTO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GENM_PERSONAL_AERONAUTICO.XFECHA_NACIMIENTO);
                    cmd.Parameters.Add("IN_ID_TIPO_ESTADO_CIVIL", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_ESTADO_CIVIL;
                    cmd.Parameters.Add("IN_ID_PAIS", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_PAIS;
                    cmd.Parameters.Add("IN_ID_NACIONALIDAD", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_NACIONALIDAD;
                    cmd.Parameters.Add("IN_UBIGEO", OracleDbType.Varchar2, ParameterDirection.Input).Value = (o_GENM_PERSONAL_AERONAUTICO.XDISTRITO != null ? CShrapEncryption.DecryptString(o_GENM_PERSONAL_AERONAUTICO.XDISTRITO, VariablesWeb.AuthKey) : "");
                    cmd.Parameters.Add("IN_PESO", OracleDbType.Double, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.PESO;
                    cmd.Parameters.Add("IN_ESTATURA", OracleDbType.Double, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ESTATURA;
                    cmd.Parameters.Add("IN_MASA_CORPORAL", OracleDbType.Double, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.MASA_CORPORAL;
                    cmd.Parameters.Add("IN_ID_COLOR_CABELLO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_COLOR_CABELLO;
                    cmd.Parameters.Add("IN_ID_COLOR_OJOS", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_COLOR_OJOS;
                    cmd.Parameters.Add("IN_OCUPACION", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.OCUPACION;
                    cmd.Parameters.Add("IN_OBSERVACION", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.OBSERVACION;
                    cmd.Parameters.Add("IN_FLG_EXTRANJERO", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PERSONAL_AERONAUTICO.FLG_EXTRANJERO).ToString();
                    cmd.Parameters.Add("IN_ARCHIVO_FOTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FOTO;
                    cmd.Parameters.Add("IN_ARCHIVO_FIRMA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FIRMA;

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

        public T_GENM_PERSONA_NATURAL prd_detalle_persona_natural(string NUMERO_DOCUMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_DETALLE_PER_NATURAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PERSONA_NATURAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_NRO_DOCUMENTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(NUMERO_DOCUMENTO).Trim();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = default(T_GENM_PERSONA_NATURAL);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                        o_GENM_PERSONA_NATURAL.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_GENM_PERSONA_NATURAL.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_GENM_PERSONA_NATURAL.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_GENM_PERSONA_NATURAL.NOMBRE =  DataUtil.NullString(dr["NOMBRES"].ToString());
                        o_GENM_PERSONA_NATURAL.CORREO = DataUtil.NullString(dr["CORREO"].ToString());
                        o_GENM_PERSONA_NATURAL.TELEFONO = DataUtil.NullString(dr["TELEFONO"].ToString());
                        o_GENM_PERSONA_NATURAL.DIRECCION = DataUtil.NullString(dr["DIRECCION"].ToString());
                        o_GENM_PERSONA_NATURAL.ID_TIPO_GENERO = DataUtil.ObjectToInt32(dr["ID_TIPO_GENERO"]);
                        o_GENM_PERSONA_NATURAL.ID_TIPO_ESTADO_CIVIL = DataUtil.ObjectToInt32(dr["ID_TIPO_ESTADO_CIVIL"]);
                        o_GENM_PERSONA_NATURAL.ID_PAIS = DataUtil.ObjectToInt32(dr["ID_PAIS"]);
                        o_GENM_PERSONA_NATURAL.ID_NACIONALIDAD = DataUtil.ObjectToInt32(dr["ID_NACIONALIDAD"]);
                        o_GENM_PERSONA_NATURAL.XFECHA_NACIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_NACIMIENTO"]);
                        if (DataUtil.ObjectToString(dr["UBIGEO"]) != "")
                        {
                            o_GENM_PERSONA_NATURAL.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Substring(0, 2), VariablesWeb.AuthKey);
                            o_GENM_PERSONA_NATURAL.XPROVINCIA = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Substring(0, 4), VariablesWeb.AuthKey);
                            o_GENM_PERSONA_NATURAL.XDISTRITO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString(), VariablesWeb.AuthKey);
                        }
                    }

                    cn.Close();

                    return o_GENM_PERSONA_NATURAL;
                }
            }
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_editar_personal_aeronautico(string XID_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_DETALLE_PER_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PERSONAL_AERONAUTICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_PROVINCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_DISTRITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_PAIS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_NACIONALIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey)); ;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = default(T_GENM_PERSONAL_AERONAUTICO);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PERSONAL_AERONAUTICO = prd_nuevo_personal_aeronautico();
                        o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PERSONAL_AERONAUTICO.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_GENM_PERSONAL_AERONAUTICO.ID_COLOR_CABELLO = Convert.ToInt32(dr["ID_COLOR_CABELLO"]);
                        o_GENM_PERSONAL_AERONAUTICO.ID_COLOR_OJOS = Convert.ToInt32(dr["ID_COLOR_OJOS"]);
                        o_GENM_PERSONAL_AERONAUTICO.ESTATURA = Convert.ToDouble(dr["ESTATURA"]);
                        o_GENM_PERSONAL_AERONAUTICO.PESO = Convert.ToDouble(dr["PESO"]);
                        o_GENM_PERSONAL_AERONAUTICO.OCUPACION = dr["OCUPACION"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.FLG_EXTRANJERO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EXTRANJERO"].ToString()));
                        o_GENM_PERSONAL_AERONAUTICO.MASA_CORPORAL = Convert.ToDouble(dr["MASA_CORPORAL"]);
                        o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.ID_OLD_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_OLD_TIPO_DOCUMENTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.DESC_TIPO_DOCUMENTO = dr["DESC_TIPO_DOCUMENTO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRES = dr["NOMBRES"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.CORREO = dr["CORREO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_GENERO = Convert.ToInt32(dr["ID_TIPO_GENERO"]);
                        o_GENM_PERSONAL_AERONAUTICO.DESC_TIPO_GENERO = dr["DESC_TIPO_GENERO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.TELEFONO = dr["TELEFONO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.DIRECCION = dr["DIRECCION"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.DIRECCION2 = dr["DIRECCION2"].ToString(); 
                        o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_ESTADO_CIVIL = Convert.ToInt32(dr["ID_TIPO_ESTADO_CIVIL"]);
                        o_GENM_PERSONAL_AERONAUTICO.XFECHA_NACIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_NACIMIENTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NRO_LEGAJO = dr["NRO_LEGAJO"].ToString();
                        if (DataUtil.ObjectToString(dr["UBIGEO"]) != "")
                        {
                            o_GENM_PERSONAL_AERONAUTICO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Substring(0, 2), VariablesWeb.AuthKey);
                            o_GENM_PERSONAL_AERONAUTICO.XPROVINCIA = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Substring(0, 4), VariablesWeb.AuthKey);
                            o_GENM_PERSONAL_AERONAUTICO.XDISTRITO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString(), VariablesWeb.AuthKey);
                        }
                        o_GENM_PERSONAL_AERONAUTICO.ID_PAIS = Convert.ToInt32(dr["ID_PAIS"]);
                        o_GENM_PERSONAL_AERONAUTICO.DESC_PAIS = dr["DESC_PAIS"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.ID_NACIONALIDAD = Convert.ToInt32(dr["ID_NACIONALIDAD"]);
                        o_GENM_PERSONAL_AERONAUTICO.DESC_NACIONALIDAD = dr["DESC_NACIONALIDAD"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FOTO = dr["ARCHIVO_FOTO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FIRMA = dr["ARCHIVO_FIRMA"].ToString(); 

                    }

                    if (o_GENM_PERSONAL_AERONAUTICO != null)
                    {
                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_PROVINCIA = new List<T_GENM_PROVINCIA>();
                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_DISTRITO = new List<T_GENM_DISTRITO>();
                        o_GENM_PERSONAL_AERONAUTICO.l_GEND_PERS_AERONAUT_NACIONALI = new List<T_GENM_PERSONAL_AERONAUTICO>();
                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_PAIS = new List<T_GENM_PAIS>();
                        o_GENM_PERSONAL_AERONAUTICO.l_MAE_NACIONALIDAD = new List<T_MAE_NACIONALIDAD>();

                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            T_GENM_PROVINCIA o_GENM_PROVINCIA = new T_GENM_PROVINCIA();
                            o_GENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PROVINCIA.ID_PROVINCIA = Convert.ToInt32(dr["ID_PROVINCIA"]);
                            o_GENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString();

                            o_GENM_PERSONAL_AERONAUTICO.l_GENM_PROVINCIA.Add(o_GENM_PROVINCIA);
                        }

                        foreach (DataRow dr in ds.Tables[2].Rows)
                        {
                            T_GENM_DISTRITO o_GENM_DISTRITO = new T_GENM_DISTRITO();
                            o_GENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_DISTRITO.ID_DISTRITO = Convert.ToInt32(dr["ID_DISTRITO"]);
                            o_GENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                            o_GENM_PERSONAL_AERONAUTICO.l_GENM_DISTRITO.Add(o_GENM_DISTRITO);
                        }

                        foreach (DataRow dr in ds.Tables[3].Rows)
                        {
                            T_GENM_PAIS o_GENM_PAIS = new T_GENM_PAIS();
                            o_GENM_PAIS.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_PAIS.ID_PAIS = Convert.ToInt32(dr["ID_PAIS"]);
                            o_GENM_PAIS.DESCRIPCION = dr["DESCRIPCION"].ToString();

                            o_GENM_PERSONAL_AERONAUTICO.l_GENM_PAIS.Add(o_GENM_PAIS);
                        }

                        foreach (DataRow dr in ds.Tables[4].Rows)
                        {
                            T_MAE_NACIONALIDAD o_MAE_NACIONALIDAD = new T_MAE_NACIONALIDAD();
                            o_MAE_NACIONALIDAD.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString(), VariablesWeb.AuthKey);
                            o_MAE_NACIONALIDAD.ID_NACIONALIDAD = Convert.ToInt32(dr["ID_NACIONALIDAD"]);
                            o_MAE_NACIONALIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString();

                            o_GENM_PERSONAL_AERONAUTICO.l_MAE_NACIONALIDAD.Add(o_MAE_NACIONALIDAD);
                        }
                    }

                    cn.Close();

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public Dictionary<string, object> prd_modificar_personal_aeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_MODIFICAR_PER_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_ID_USUARIO_ACT", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("IN_FEC_ACT", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.FEC_ACT;

                    cmd.Parameters.Add("IN_ID_PERSONA_NATURAL", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO;
                    cmd.Parameters.Add("IN_APELLIDO_PATERNO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO.ToUpper().Trim();
                    cmd.Parameters.Add("IN_APELLIDO_MATERNO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO);                  
                    cmd.Parameters.Add("IN_NOMBRES", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.NOMBRES.ToUpper().Trim();
                    cmd.Parameters.Add("IN_CORREO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.CORREO;
                    cmd.Parameters.Add("IN_ID_TIPO_GENERO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_GENERO;
                    cmd.Parameters.Add("IN_TELEFONO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.TELEFONO;
                    cmd.Parameters.Add("IN_DIRECCION", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_PERSONAL_AERONAUTICO.DIRECCION);
                    cmd.Parameters.Add("IN_DIRECCION2", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_PERSONAL_AERONAUTICO.DIRECCION2);
                    cmd.Parameters.Add("IN_FECHA_NACIMIENTO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GENM_PERSONAL_AERONAUTICO.XFECHA_NACIMIENTO);
                    cmd.Parameters.Add("IN_ID_TIPO_ESTADO_CIVIL", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_ESTADO_CIVIL;
                    cmd.Parameters.Add("IN_ID_PAIS", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_PAIS;
                    cmd.Parameters.Add("IN_ID_NACIONALIDAD", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_NACIONALIDAD;
                    cmd.Parameters.Add("IN_UBIGEO", OracleDbType.Varchar2, ParameterDirection.Input).Value = (o_GENM_PERSONAL_AERONAUTICO.XDISTRITO != null ? CShrapEncryption.DecryptString(o_GENM_PERSONAL_AERONAUTICO.XDISTRITO, VariablesWeb.AuthKey) : "");
                    //cmd.Parameters.Add("IN_UBIGEO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_DISTRITO;
                    cmd.Parameters.Add("IN_PESO", OracleDbType.Double, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.PESO;
                    cmd.Parameters.Add("IN_ESTATURA", OracleDbType.Double, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ESTATURA;
                    cmd.Parameters.Add("IN_MASA_CORPORAL", OracleDbType.Double, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.MASA_CORPORAL;
                    cmd.Parameters.Add("IN_ID_COLOR_CABELLO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_COLOR_CABELLO;
                    cmd.Parameters.Add("IN_ID_COLOR_OJOS", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_COLOR_OJOS;
                    cmd.Parameters.Add("IN_OCUPACION", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.OCUPACION;
                    cmd.Parameters.Add("IN_OBSERVACION", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.OBSERVACION;
                    cmd.Parameters.Add("In_FLG_ESTADO", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PERSONAL_AERONAUTICO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("IN_ID_TIPO_DOCUMENTO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO;

                    cmd.Parameters.Add("IN_ARCHIVO_FOTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FOTO;
                    cmd.Parameters.Add("IN_ARCHIVO_FIRMA", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FIRMA;
                    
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

        public Dictionary<string, object> prd_cambiar_nacionalidad(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_CAMBIAR_NACIONALIDAD_PA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_ID_USUARIO_REG", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_USUARIO_REG;
                    cmd.Parameters.Add("IN_FEC_REG", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.FEC_REG;

                    cmd.Parameters.Add("IN_ID_PERSONA_NATURAL", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO;
                    cmd.Parameters.Add("IN_NUMERO_DOCUMENTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.NRO_DOCUMENTO;
                    cmd.Parameters.Add("IN_APELLIDO_PATERNO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO);
                    cmd.Parameters.Add("IN_APELLIDO_MATERNO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO);
                    cmd.Parameters.Add("IN_NOMBRES", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_PERSONAL_AERONAUTICO.NOMBRES);
                    cmd.Parameters.Add("IN_ID_PAIS", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_PAIS;
                    cmd.Parameters.Add("IN_ID_NACIONALIDAD", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_NACIONALIDAD;
                    cmd.Parameters.Add("IN_ID_TIPO_DOCUMENTO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO;
                    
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

        public T_GENM_PERSONAL_AERONAUTICO prd_nacionalidad_extranjera(string XID_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_NACIONALIDAD_EXTRANJERA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PERSONAL_AERONAUTICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cmd.Parameters.Add("IN_ID_PERSONAL_AERONAUTICO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey)); ;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = default(T_GENM_PERSONAL_AERONAUTICO);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PERSONAL_AERONAUTICO = prd_nuevo_personal_aeronautico();
                        o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PERSONAL_AERONAUTICO.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.DESC_TIPO_DOCUMENTO = dr["DESC_TIPO_DOCUMENTO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRES = dr["NOMBRES"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.ID_PAIS = Convert.ToInt32(dr["ID_PAIS"]);
                        o_GENM_PERSONAL_AERONAUTICO.DESC_PAIS = dr["DESC_PAIS"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.ID_NACIONALIDAD = Convert.ToInt32(dr["ID_NACIONALIDAD"]);
                        o_GENM_PERSONAL_AERONAUTICO.DESC_NACIONALIDAD = dr["DESC_NACIONALIDAD"].ToString();
                    }

                    cn.Close();

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_valida_persona_aeronautico(string XPERSONALAERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_valida_persona_aeronautico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONALAERONAUTICO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Personal_Aero", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONAL_AERONAUTICO o_T_GENM_PERSONAL_AERONAUTICO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                        o_T_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = CShrapEncryption.EncryptString(dr["NUMERO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);                                                
                    }

                    cn.Close();
                    return o_T_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_sel_rpt_licencia_hab(string XID_PERSONAL_AERONAUTICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.PRD_SEL_RPT_LICENCIA_HAB", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_Personal_Aeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vinculo_Laboral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Hab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey)); ;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                    o_GENM_PERSONAL_AERONAUTICO.l_GEND_VINCULO_LABORAL = new List<T_GEND_VINCULO_LABORAL_PJ_PA>();
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_LICENCIA = new List<T_GENM_LICENCIA>();
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_EVALUACION_LIC = new List<T_GENM_EVALUACION_LIC>();
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_HABILITACION_LIC = new List<T_GENM_HABILITACION_LIC>();
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_EVALUACION_HAB = new List<T_GENM_EVALUACION_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FIRMA = DataUtil.ObjectToString(dr["ARCHIVO_FIRMA"]);
                        o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_VINCULO_LABORAL_PJ_PA o_GEND_VINCULO_LABORAL = new T_GEND_VINCULO_LABORAL_PJ_PA();
                        o_GEND_VINCULO_LABORAL.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_GEND_VINCULO_LABORAL.DESCRIPCION_FUNCION = dr["DESCRIPCION_FUNCION"].ToString();
                        o_GEND_VINCULO_LABORAL.XFECHA_INICIO = dr["FECHA_INICIO"].ToString();
                        o_GEND_VINCULO_LABORAL.XFECHA_TERMINO = dr["FECHA_TERMINO"].ToString();
                        o_GEND_VINCULO_LABORAL.ESTADO = dr["ESTADO"].ToString();

                        o_GENM_PERSONAL_AERONAUTICO.l_GEND_VINCULO_LABORAL.Add(o_GEND_VINCULO_LABORAL);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_LICENCIA o_GENM_LICENCIA = new T_GENM_LICENCIA();
                        o_GENM_LICENCIA.ID_LICENCIA = Convert.ToInt32(dr["ID_LICENCIA"]);
                        o_GENM_LICENCIA.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_LICENCIA.NRO_LICENCIA = dr["NRO_LICENCIA"].ToString();
                        o_GENM_LICENCIA.NRO_LEGAJO = dr["NRO_LEGAJO"].ToString();
                        o_GENM_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_LICENCIA.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString();
                        o_GENM_LICENCIA.FECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString();
                        o_GENM_LICENCIA.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_GENM_LICENCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_GENM_LICENCIA.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString()));
                        o_GENM_LICENCIA.FLG_HISTORICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_HISTORICO"].ToString()));
                        o_GENM_LICENCIA.FLG_CONVALIDACION_LICENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CONVALIDACION_LICENCIA"].ToString()));
                        o_GENM_LICENCIA.XFECHA_SUSPENCION = dr["FECHA_SUSPENCION"].ToString();
                        o_GENM_LICENCIA.MOTIVO_SUSPENCION = dr["MOTIVO_SUSPENCION"].ToString();
                        o_GENM_LICENCIA.FLG_SIN_RESTRICCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SIN_RESTRICCION"].ToString()));
                        o_GENM_LICENCIA.TIPO_RESTRICCION = dr["TIPO_RESTRICCION"].ToString();
                        o_GENM_LICENCIA.ESTADO_CARD = dr["ESTADO_CARD"].ToString();
                        o_GENM_LICENCIA.FLG_ACU_HORA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACU_HORA"].ToString()));
                        o_GENM_LICENCIA.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_LICENCIA.FLG_REVOCACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REVOCACION"].ToString()));

                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_LICENCIA.Add(o_GENM_LICENCIA);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_EVALUACION_LIC o_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC();
                        o_GENM_EVALUACION_LIC.ID_LICENCIA = Convert.ToInt32(dr["ID_LICENCIA"]);
                        o_GENM_EVALUACION_LIC.TIPO_EVALUACION = dr["TIPO_EVALUACION"].ToString();
                        o_GENM_EVALUACION_LIC.XFECHA_PROX_EVALUACION = dr["FECHA_EVALUACION"].ToString();
                        o_GENM_EVALUACION_LIC.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString();
                        o_GENM_EVALUACION_LIC.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_GENM_EVALUACION_LIC.XFECHA_PRORROGA = dr["FECHA_PRORROGA"].ToString();

                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_EVALUACION_LIC.Add(o_GENM_EVALUACION_LIC);
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_HABILITACION_LIC o_GENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC();
                        o_GENM_HABILITACION_LIC.ID_LICENCIA = Convert.ToInt32(dr["ID_LICENCIA"]);
                        o_GENM_HABILITACION_LIC.ID_HABILITACION_LIC = Convert.ToInt32(dr["ID_HABILITACION_LIC"]);
                        o_GENM_HABILITACION_LIC.TIPO_HABILITACION = dr["TIPO_HABILITACION"].ToString();
                        o_GENM_HABILITACION_LIC.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString();
                        o_GENM_HABILITACION_LIC.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_GENM_HABILITACION_LIC.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString()));
                        o_GENM_HABILITACION_LIC.NRO_ORDEN = DataUtil.ObjectToInt32(dr["NRO_ORDEN"]);
                        o_GENM_HABILITACION_LIC.XFECHA_SUSPENCION = dr["FECHA_SUSPENCION"].ToString();
                        o_GENM_HABILITACION_LIC.MOTIVO_SUSPENCION = dr["MOTIVO_SUSPENCION"].ToString();

                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_HABILITACION_LIC.Add(o_GENM_HABILITACION_LIC);
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_EVALUACION_HABILITACION o_GENM_EVALUACION_HAB = new T_GENM_EVALUACION_HABILITACION();
                        o_GENM_EVALUACION_HAB.ID_HABILITACION_LIC = Convert.ToInt32(dr["ID_HABILITACION_LIC"]);
                        o_GENM_EVALUACION_HAB.TIPO_EVALUACION = dr["TIPO_EVALUACION"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_PROX_EVALUACION = dr["FECHA_EVALUACION"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_PRORROGA = dr["FECHA_PRORROGA"].ToString();

                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_EVALUACION_HAB.Add(o_GENM_EVALUACION_HAB);
                    }

                    cn.Close();

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pagina_empresa_aeronautica(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA, int page, int pageSize)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_PAGINA_EMPRESA_AERONAUTICA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_EMPRESA_AERONAUTICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;

                    cmd.Parameters.Add("IN_RUC", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONA_JURIDICA.RUC ?? "";
                    cmd.Parameters.Add("IN_RAZON_SOCIAL", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL ?? "";

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA obj_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        obj_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        obj_GENM_PERSONA_JURIDICA.NOMBRE_COMERCIAL = DataUtil.ObjectToString(dr["NOMBRE_COMERCIAL"]);
                        obj_GENM_PERSONA_JURIDICA.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        obj_GENM_PERSONA_JURIDICA.RUC = DataUtil.ObjectToString(dr["RUC"]);

                        obj_GENM_PERSONA_JURIDICA.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString());

                        l_GENM_PERSONA_JURIDICA.Add(obj_GENM_PERSONA_JURIDICA);
                    }
                    
                    cn.Close();

                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public T_GENM_LICENCIA prd_constancia_licencia(int ID_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.PRD_SEL_CONSTANCIA_LIC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Clase", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Vinculo_Laboral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Hab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = ID_LICENCIA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_LICENCIA o_GENM_LICENCIA = new T_GENM_LICENCIA();
                    o_GENM_LICENCIA.l_MAE_TIPO_CLASE = new List<T_MAE_TIPO_CLASE>();
                    o_GENM_LICENCIA.l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    o_GENM_LICENCIA.l_GENM_HABILITACION_LIC = new List<T_GENM_HABILITACION_LIC>();
                    o_GENM_LICENCIA.l_GENM_EVALUACION_HAB = new List<T_GENM_EVALUACION_HABILITACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_LICENCIA.ID_LICENCIA = Convert.ToInt32(dr["ID_LICENCIA"]);
                        o_GENM_LICENCIA.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString();
                        o_GENM_LICENCIA.NOMBRE = dr["NOMBRE_COMPLETO"].ToString();
                        o_GENM_LICENCIA.FLG_PER_TIERRA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PER_TIERRA"].ToString()));

                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_CLASE o_MAE_TIPO_CLASE = new T_MAE_TIPO_CLASE();
                        o_MAE_TIPO_CLASE.ID_TIPO_CLASE = Convert.ToInt32(dr["ID_TIPO_CLASE"]);
                        o_MAE_TIPO_CLASE.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_LICENCIA.l_MAE_TIPO_CLASE.Add(o_MAE_TIPO_CLASE);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_GENM_PERSONA_JURIDICA.ID_OLD = Convert.ToInt32(dr["ID_OLD"]);

                        o_GENM_LICENCIA.l_GENM_PERSONA_JURIDICA.Add(o_GENM_PERSONA_JURIDICA);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_HABILITACION_LIC o_GENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC();
                        o_GENM_HABILITACION_LIC.ID_LICENCIA = Convert.ToInt32(dr["ID_LICENCIA"]);
                        o_GENM_HABILITACION_LIC.ID_HABILITACION_LIC = Convert.ToInt32(dr["ID_HABILITACION_LIC"]);
                        o_GENM_HABILITACION_LIC.TIPO_HABILITACION = dr["TIPO_HABILITACION"].ToString();
                        o_GENM_HABILITACION_LIC.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString();
                        o_GENM_HABILITACION_LIC.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_GENM_HABILITACION_LIC.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString()));
                        o_GENM_HABILITACION_LIC.NRO_ORDEN = DataUtil.ObjectToInt32(dr["NRO_ORDEN"]);
                        o_GENM_HABILITACION_LIC.XFECHA_SUSPENCION = dr["FECHA_SUSPENCION"].ToString();
                        o_GENM_HABILITACION_LIC.MOTIVO_SUSPENCION = dr["MOTIVO_SUSPENCION"].ToString();

                        o_GENM_LICENCIA.l_GENM_HABILITACION_LIC.Add(o_GENM_HABILITACION_LIC);
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_EVALUACION_HABILITACION o_GENM_EVALUACION_HAB = new T_GENM_EVALUACION_HABILITACION();
                        o_GENM_EVALUACION_HAB.ID_HABILITACION_LIC = Convert.ToInt32(dr["ID_HABILITACION_LIC"]);
                        o_GENM_EVALUACION_HAB.ID_EVALUACION_HABILITACION = Convert.ToInt32(dr["ID_EVALUACION_HABILITACION"]);
                        o_GENM_EVALUACION_HAB.TIPO_EVALUACION = dr["TIPO_EVALUACION"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_PROX_EVALUACION = dr["FECHA_EVALUACION"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_GENM_EVALUACION_HAB.XFECHA_PRORROGA = dr["FECHA_PRORROGA"].ToString();

                        o_GENM_LICENCIA.l_GENM_EVALUACION_HAB.Add(o_GENM_EVALUACION_HAB);
                    }

                    cn.Close();

                    return o_GENM_LICENCIA;
                }
            }
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_sel_rpt_personal()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.PRD_SEL_RPT_PERSONAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PERSONAL_AERONAUTICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_LICENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                    o_GENM_PERSONAL_AERONAUTICO.l_PERSONAL_AERONAUTICO = new List<T_GENM_PERSONAL_AERONAUTICO>();
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_LICENCIA = new List<T_GENM_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONAL_AERONAUTICO obj_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                        obj_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        obj_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();

                        o_GENM_PERSONAL_AERONAUTICO.l_PERSONAL_AERONAUTICO.Add(obj_GENM_PERSONAL_AERONAUTICO);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_LICENCIA obj_GENM_LICENCIA = new T_GENM_LICENCIA();
                        obj_GENM_LICENCIA.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        obj_GENM_LICENCIA.NRO_LEGAJO = dr["NRO_LEGAJO"].ToString();
                        obj_GENM_LICENCIA.NRO_LICENCIA = dr["NRO_LICENCIA"].ToString();
                        obj_GENM_LICENCIA.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString();

                        o_GENM_PERSONAL_AERONAUTICO.l_GENM_LICENCIA.Add(obj_GENM_LICENCIA);
                    }

                    cn.Close();

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        public T_GENM_PERSONA_JURIDICA prd_sel_rpt_empresa_aeronautica(string XPERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_sel_rpt_empresa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PERSONA_JURIDICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TP_AERONAVE_MOD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_PERSONAL_AERONAUTICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_TRIPULACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_MES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XPERSONAJURIDICA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONA_JURIDICA obj_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                    obj_GENM_PERSONA_JURIDICA.l_TIPO_AERONAVE_MODELO = new List<T_MAE_TIPO_AERONAVE_MODELO>();
                    obj_GENM_PERSONA_JURIDICA.l_PERSONAL_AERONAUTICO = new List<T_GENM_PERSONAL_AERONAUTICO>();
                    obj_GENM_PERSONA_JURIDICA.l_TIPO_TRIPULACION = new List<T_MAE_TRIPULACION>();
                    obj_GENM_PERSONA_JURIDICA.l_MES = new List<T_MAE_MES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        obj_GENM_PERSONA_JURIDICA.RUC = dr["RUC"].ToString();
                        obj_GENM_PERSONA_JURIDICA.NOMBRE_COMERCIAL = dr["NOMBRE_COMERCIAL"].ToString();
                        obj_GENM_PERSONA_JURIDICA.DIRECCION = dr["DIRECCION"].ToString();
                        obj_GENM_PERSONA_JURIDICA.TELEFONO1 = dr["TELEFONO1"].ToString();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_AERONAVE_MODELO obj_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO();
                        obj_TIPO_AERONAVE_MODELO.ID_TIPO_AERONAVE_MODELO = Convert.ToInt32(dr["ID_TIPO_AERONAVE_MODELO"]);
                        obj_TIPO_AERONAVE_MODELO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        obj_GENM_PERSONA_JURIDICA.l_TIPO_AERONAVE_MODELO.Add(obj_TIPO_AERONAVE_MODELO);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONAL_AERONAUTICO obj_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                        obj_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        obj_PERSONAL_AERONAUTICO.DESC_TIPO_DOCUMENTO = dr["DESC_TIPO_DOCUMENTO"].ToString();
                        obj_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        obj_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        obj_PERSONAL_AERONAUTICO.DESC_TIPO_FUNCION = dr["DESC_TIPO_FUNCION"].ToString();
                        obj_PERSONAL_AERONAUTICO.XFECHA_INICIO = dr["FECHA_INICIO"].ToString();
                        obj_PERSONAL_AERONAUTICO.XFECHA_TERMINO = dr["FECHA_TERMINO"].ToString();
                        obj_PERSONAL_AERONAUTICO.FIRMA = dr["ESTADO"].ToString();

                        obj_GENM_PERSONA_JURIDICA.l_PERSONAL_AERONAUTICO.Add(obj_PERSONAL_AERONAUTICO);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TRIPULACION obj_TRIPULACION = new T_MAE_TRIPULACION();
                        obj_TRIPULACION.ID_TRIPULACION = Convert.ToInt32(dr["ID_TIPO_TRIPULACION"]);
                        obj_TRIPULACION.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        obj_TRIPULACION.TIPO_FUNCION = dr["TIPO_FUNCION"].ToString();

                        obj_GENM_PERSONA_JURIDICA.l_TIPO_TRIPULACION.Add(obj_TRIPULACION);
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_MES obj_MES = new T_MAE_MES();
                        obj_MES.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        obj_MES.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        obj_GENM_PERSONA_JURIDICA.l_MES.Add(obj_MES);
                    }

                    cn.Close();

                    return obj_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_buscar_per_aer_pj(string Id_Empresa)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_buscar_per_aer_pj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Id_Empresa.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("OUT_CUR_TIPO_DOCUMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_PERSONA_JURIDICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_FUNCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();
                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    List<T_MAE_TIPO_FUNCION> l_MAE_TIPO_FUNCION = new List<T_MAE_TIPO_FUNCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_MAE_TIPO_DOCUMENTO.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_DOCUMENTO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_MAE_TIPO_DOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_DOCUMENTO.Add(o_MAE_TIPO_DOCUMENTO);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_GENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();

                        l_GENM_PERSONA_JURIDICA.Add(o_GENM_PERSONA_JURIDICA);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_FUNCION o_MAE_TIPO_FUNCION = new T_MAE_TIPO_FUNCION();
                        o_MAE_TIPO_FUNCION.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_FUNCION.ID_TIPO_FUNCION = Convert.ToInt32(dr["ID_TIPO_FUNCION"]);
                        o_MAE_TIPO_FUNCION.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_MAE_TIPO_FUNCION.Add(o_MAE_TIPO_FUNCION);
                    }

                    cn.Close();

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                    o_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_DOCUMENTO = l_MAE_TIPO_DOCUMENTO;
                    o_GENM_PERSONAL_AERONAUTICO.l_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;
                    o_GENM_PERSONAL_AERONAUTICO.l_MAE_TIPO_FUNCION = l_MAE_TIPO_FUNCION;

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }


        public List<T_GENM_PERSONAL_AERONAUTICO> prd_sel_pag_personal_aeronautico(string txtTipoDocumento, string txtNumeroDoc, string txtApellidos, string txtNombres, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_sel_pag_per_aeronautico", cn))
                {
                    string TIPODOCUMENTO = txtTipoDocumento.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtTipoDocumento.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(TIPODOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtNumeroDoc.Trim();
                    cmd.Parameters.Add("In_Apellidos", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtApellidos.Trim().ToUpper();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtNombres.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Personal_Aeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO = new List<T_GENM_PERSONAL_AERONAUTICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                        o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_GENM_PERSONAL_AERONAUTICO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.TotalVirtual = Convert.ToInt32(cmd.Parameters[7].Value.ToString().Trim());
                        l_GENM_PERSONAL_AERONAUTICO.Add(o_GENM_PERSONAL_AERONAUTICO);
                    }

                    cn.Close();
                    return l_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }

        // angel 25-02-2021
        public T_GENM_PERSONAL_AERONAUTICO prd_view_personal_aeronautico(string NUMERO_DOCUMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.SP_VIEW_PERSONAL_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PERSONAL_AERONAUTICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_NRO_DOCUMENTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(NUMERO_DOCUMENTO).Trim();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
                        o_GENM_PERSONAL_AERONAUTICO.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToInt(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GENM_PERSONAL_AERONAUTICO.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_GENM_PERSONAL_AERONAUTICO.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_GENM_PERSONAL_AERONAUTICO.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.NRO_LEGAJO = DataUtil.ObjectToString(dr["NRO_LEGAJO"]);
                        o_GENM_PERSONAL_AERONAUTICO.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                        o_GENM_PERSONAL_AERONAUTICO.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        o_GENM_PERSONAL_AERONAUTICO.UBIGEO = DataUtil.ObjectToString(dr["UBIGEO"]);
                        o_GENM_PERSONAL_AERONAUTICO.ESTATURA = DataUtil.ObjectToDouble(dr["ESTATURA"]);
                        o_GENM_PERSONAL_AERONAUTICO.PESO = DataUtil.ObjectToDouble(dr["PESO"]);
                        o_GENM_PERSONAL_AERONAUTICO.OCUPACION = DataUtil.ObjectToString(dr["OCUPACION"]);
                        o_GENM_PERSONAL_AERONAUTICO.OBSERVACION = DataUtil.ObjectToString(dr["OBSERVACION"]);
                        o_GENM_PERSONAL_AERONAUTICO.MASA_CORPORAL = DataUtil.ObjectToDouble(dr["MASA_CORPORAL"]);
                        o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        o_GENM_PERSONAL_AERONAUTICO.ARCHIVO_FIRMA = DataUtil.ObjectToString(dr["ARCHIVO_FIRMA"]);
                        o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_FUNCION = DataUtil.ObjectToInt(dr["ID_TIPO_FUNCION"]);
                        o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt(dr["ID_PERSONA_JURIDICA"]);
                    }

                    cn.Close();

                    return o_GENM_PERSONAL_AERONAUTICO;
                }
            }
        }
    }

}
