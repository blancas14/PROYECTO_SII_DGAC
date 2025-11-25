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
    public class T_GENM_ARCHIVO_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_archivo(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_inserta_archivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Archivo.NOMBRE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Archivo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Directorio", OracleDbType.Char, ParameterDirection.Input).Value = o_Genm_Archivo.ID_DIRECTORIO;
                    cmd.Parameters.Add("In_Flg_CTSIG", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Archivo.FLG_CTSIG);
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Archivo.FEC_REG;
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

        public Dictionary<string, object> prd_crear_carpeta(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_crear_carpeta", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Archivo.NOMBRE;
                    cmd.Parameters.Add("In_Id_Directorio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Archivo.ID_DIRECTORIO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Archivo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Flg_CTSIG", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Archivo.FLG_CTSIG);
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Archivo.FEC_REG;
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

        public Dictionary<string, object> prd_editar_carpeta(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_editar_carpeta", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Archivo.ID_ARCHIVO;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Archivo.NOMBRE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Archivo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Archivo.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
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

        public T_GENM_ARCHIVO prd_sel_archivo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_sel_archivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_ARCHIVO o_Genm_Archivo = new T_GENM_ARCHIVO();

                    o_Genm_Archivo.l_Genm_Usuario = new List<T_GENM_ARCHIVO>();
                    o_Genm_Archivo.l_Genm_Archivo = new List<T_GENM_ARCHIVO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ARCHIVO obj_Genm_Archivo = new T_GENM_ARCHIVO();
                        obj_Genm_Archivo.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        obj_Genm_Archivo.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        obj_Genm_Archivo.SELECTED = (obj_Genm_Archivo.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

                        o_Genm_Archivo.l_Genm_Usuario.Add(obj_Genm_Archivo);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_ARCHIVO obj_Genm_Archivo = new T_GENM_ARCHIVO();
                        obj_Genm_Archivo.ID_ARCHIVO = Convert.ToInt32(dr["ID_ARCHIVO"]);
                        obj_Genm_Archivo.NOMBRE = dr["NOMBRE"].ToString().Trim();
                        obj_Genm_Archivo.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        obj_Genm_Archivo.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        obj_Genm_Archivo.FLG_DIRECTORIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DIRECTORIO"]));
                        obj_Genm_Archivo.ID_DIRECTORIO = DataUtil.ObjectToInt32(dr["ID_DIRECTORIO"]);
                        obj_Genm_Archivo.SYS_GUID = DataUtil.ObjectToString(dr["SYS_GUID"]);
                        o_Genm_Archivo.l_Genm_Archivo.Add(obj_Genm_Archivo);
                    }

                    cn.Close();
                    return o_Genm_Archivo;
                }
            }
        }

        public List<T_GENM_ARCHIVO> prd_sel_carpetas(int ID_USUARIO_REG, int ID_DIRECTORIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_sel_carpetas", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_USUARIO_REG;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ARCHIVO> l_Genm_Archivo = new List<T_GENM_ARCHIVO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ARCHIVO o_Genm_Archivo = new T_GENM_ARCHIVO();
                        o_Genm_Archivo.ID_ARCHIVO = Convert.ToInt32(dr["ID_ARCHIVO"]);
                        o_Genm_Archivo.NOMBRE = dr["NOMBRE"].ToString().Trim();
                        o_Genm_Archivo.ID_DIRECTORIO = Convert.ToInt32(dr["ID_DIRECTORIO"]);
                        o_Genm_Archivo.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        o_Genm_Archivo.SELECTED = (o_Genm_Archivo.ID_ARCHIVO == ID_DIRECTORIO);

                        l_Genm_Archivo.Add(o_Genm_Archivo);
                    }

                    cn.Close();
                    return l_Genm_Archivo;
                }
            }
        }

        public T_GENM_ARCHIVO prd_obtener_archivo(string IDENTIFICADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_obtener_archivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Identificador", OracleDbType.Varchar2, ParameterDirection.Input).Value = IDENTIFICADOR;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_ARCHIVO o_Genm_Archivo = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Archivo = new T_GENM_ARCHIVO();
                        o_Genm_Archivo.ID_ARCHIVO = Convert.ToInt32(dr["ID_ARCHIVO"]);
                        o_Genm_Archivo.NOMBRE = dr["NOMBRE"].ToString().Trim();
                        o_Genm_Archivo.ID_DIRECTORIO = Convert.ToInt32(dr["ID_DIRECTORIO"]);
                        o_Genm_Archivo.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        o_Genm_Archivo.SYS_GUID = DataUtil.ObjectToString(dr["SYS_GUID"]);
                    }

                    cn.Close();
                    return o_Genm_Archivo;
                }
            }
        }

        public List<T_GENM_ARCHIVO> prd_lista_archivo(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_lista_archivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Directorio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Archivo.ID_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Archivo.ID_USUARIO_REG;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ARCHIVO> l_Genm_Archivo = new List<T_GENM_ARCHIVO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ARCHIVO obj_Genm_Archivo = new T_GENM_ARCHIVO();
                        obj_Genm_Archivo.ID_ARCHIVO = Convert.ToInt32(dr["ID_ARCHIVO"]);
                        obj_Genm_Archivo.NOMBRE = dr["NOMBRE"].ToString().Trim();
                        obj_Genm_Archivo.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        obj_Genm_Archivo.FLG_DIRECTORIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DIRECTORIO"]));
                        obj_Genm_Archivo.ID_DIRECTORIO = DataUtil.ObjectToInt32(dr["ID_DIRECTORIO"]);
                        obj_Genm_Archivo.SYS_GUID = DataUtil.ObjectToString(dr["SYS_GUID"]);

                        l_Genm_Archivo.Add(obj_Genm_Archivo);
                    }

                    cn.Close();
                    return l_Genm_Archivo;
                }
            }
        }

        public Dictionary<string, object> prd_eliminar_archivo(T_GENM_ARCHIVO objArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_eliminar_archivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = objArchivo.ID_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objArchivo.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objArchivo.FEC_ACT;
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

        public Dictionary<string, object> prd_eliminar_carpeta(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_eliminar_carpeta", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Archivo.ID_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Archivo.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Archivo.FEC_ACT;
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

        public List<T_GENM_ARCHIVO> prd_pagina_archivo(T_GENM_ARCHIVO oGenmArchivo, int page, int pageSize)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_pagina_archivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmArchivo.NOMBRE;
                    cmd.Parameters.Add("In_Fecha_Reg", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(oGenmArchivo.XFEC_REG);
                    cmd.Parameters.Add("In_Id_Motivo_Envio_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivo.ID_MOTIVO_ENVIO_ARCHIVO;
                    cmd.Parameters.Add("In_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmArchivo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Page", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_PageSize", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ARCHIVO> lGenmArchivo = new List<T_GENM_ARCHIVO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ARCHIVO _GenmArchivo = new T_GENM_ARCHIVO();
                        _GenmArchivo.ID_ARCHIVO = Convert.ToInt32(dr["ID_ARCHIVO"]);
                        _GenmArchivo.RNUM = Convert.ToInt32(dr["RNUM"]);
                        _GenmArchivo.NOMBRE = dr["NOMBRE"].ToString();
                        _GenmArchivo.SYS_GUID = dr["SYS_GUID"].ToString();
                        _GenmArchivo.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        _GenmArchivo.FEC_REG = Convert.ToDateTime(dr["FEC_REG"]);
                        _GenmArchivo.FEC_ACT = DataUtil.ObjectToDateTimeNull(dr["FEC_ACT"]);
                        _GenmArchivo.XFEC_REG = _GenmArchivo.FEC_REG.ToString("dd/MM/yyyy HH:mm");
                        if (_GenmArchivo.FEC_ACT != null) _GenmArchivo.XFEC_ACT = _GenmArchivo.FEC_ACT.Value.ToString("dd/MM/yyyy HH:mm");
                        _GenmArchivo.MOTIVO_ENVIO_ARCHIVO = DataUtil.ObjectToString(dr["MOTIVO_ENVIO_ARCHIVO"]);
                        _GenmArchivo.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString());

                        lGenmArchivo.Add(_GenmArchivo);
                    }

                    cn.Close();

                    return lGenmArchivo;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_bandeja_archivo(T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_inserta_bandeja_archivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Bandeja_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmBandejaArchivo.ID_BANDEJA_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmBandejaArchivo.ID_ARCHIVO;
                    cmd.Parameters.Add("In_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmBandejaArchivo.MENSAJE;
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmBandejaArchivo.NOMBRE_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmBandejaArchivo.ID_TRABAJADOR;
                    cmd.Parameters.Add("In_Id_Motivo_Envio_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmBandejaArchivo.ID_MOTIVO_ENVIO_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmBandejaArchivo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oGenmBandejaArchivo.FLG_ESTADO);
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmBandejaArchivo.FEC_REG;
                    cmd.Parameters.Add("Out_Id_Bandeja_Archivo", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("Id_Bandeja_Archivo", cmd.Parameters[9].Value.ToString().Trim());
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());
                    
                    return result;
                }
            }
        }

        public List<T_GENM_BANDEJA_ARCHIVO> prd_sel_inbox(int In_Id_Trabajador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_sel_inbox", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Trabajador;
                    cmd.Parameters.Add("Out_Cur_Bandeja_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA_ARCHIVO> lGenmBandejaArchivo = new List<T_GENM_BANDEJA_ARCHIVO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo = new T_GENM_BANDEJA_ARCHIVO();
                        oGenmBandejaArchivo.ID_BANDEJA_ARCHIVO = Convert.ToInt32(dr["ID_BANDEJA_ARCHIVO"]);
                        oGenmBandejaArchivo.ID_ARCHIVO = Convert.ToInt32(dr["ID_ARCHIVO"]);
                        oGenmBandejaArchivo.ID_MOTIVO_ENVIO_ARCHIVO = Convert.ToInt32(dr["ID_MOTIVO_ENVIO_ARCHIVO"]);
                        oGenmBandejaArchivo.MOTIVO_ENVIO_ARCHIVO = dr["MOTIVO_ENVIO_ARCHIVO"].ToString();
                        oGenmBandejaArchivo.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString();
                        oGenmBandejaArchivo.MENSAJE = DataUtil.ObjectToString(dr["MENSAJE"]);
                        oGenmBandejaArchivo.REMITENTE = dr["REMITENTE"].ToString();
                        oGenmBandejaArchivo.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        oGenmBandejaArchivo.FEC_REG = Convert.ToDateTime(dr["FEC_REG"]);
                        oGenmBandejaArchivo.FEC_ACT = DataUtil.ObjectToDateTimeNull(dr["FEC_ACT"]);
                        oGenmBandejaArchivo.XFEC_REG = oGenmBandejaArchivo.FEC_REG.ToString("dd/MM/yyyy HH:mm");
                        if (oGenmBandejaArchivo.FEC_ACT != null) oGenmBandejaArchivo.XFEC_ACT = oGenmBandejaArchivo.FEC_ACT.Value.ToString("dd/MM/yyyy HH:mm");
                        
                        lGenmBandejaArchivo.Add(oGenmBandejaArchivo);
                    }

                    cn.Close();

                    return lGenmBandejaArchivo;
                }
            }
        }

        public T_GENM_TRABAJADOR prd_obtener_trabajador(int Id_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_obtener_trabajador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Usuario;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TRABAJADOR o_Trabajador = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Trabajador = new T_GENM_TRABAJADOR();
                        o_Trabajador.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        o_Trabajador.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                    }

                    cn.Close();

                    return o_Trabajador;
                }
            }
        }

        public List<T_MAE_MOTIVO_ENVIO_ARCHIVO> prd_sel_motivos_envio_archivo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_sel_motivos_envio_archivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Motivos_Envio_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MOTIVO_ENVIO_ARCHIVO> lMaeMotivoEnvioArchivo = new List<T_MAE_MOTIVO_ENVIO_ARCHIVO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MOTIVO_ENVIO_ARCHIVO oMaeMotivoEnvioArchivo = new T_MAE_MOTIVO_ENVIO_ARCHIVO();
                        oMaeMotivoEnvioArchivo.ID_MOTIVO_ENVIO_ARCHIVO = Convert.ToInt32(dr["ID_MOTIVO_ENVIO_ARCHIVO"]);
                        oMaeMotivoEnvioArchivo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        oMaeMotivoEnvioArchivo.COLOR = DataUtil.ObjectToString(dr["COLOR"]);
                        
                        lMaeMotivoEnvioArchivo.Add(oMaeMotivoEnvioArchivo);
                    }

                    cn.Close();

                    return lMaeMotivoEnvioArchivo;
                }
            }
        }

        public List<T_GENM_BANDEJA_ARCHIVO> prd_pagina_historial_archivo(T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo, int page, int pageSize)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_pagina_historial_archivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Guid_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmBandejaArchivo.GUID_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Motivo_Envio_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmBandejaArchivo.ID_MOTIVO_ENVIO_ARCHIVO;
                    cmd.Parameters.Add("In_Page", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_PageSize", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Bandeja_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA_ARCHIVO> lGenmBandejaArchivo = new List<T_GENM_BANDEJA_ARCHIVO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA_ARCHIVO _GenmBandejaArchivo = new T_GENM_BANDEJA_ARCHIVO();
                        _GenmBandejaArchivo.ID_BANDEJA_ARCHIVO = Convert.ToInt32(dr["ID_BANDEJA_ARCHIVO"]);
                        _GenmBandejaArchivo.ID_ARCHIVO = Convert.ToInt32(dr["ID_ARCHIVO"]);
                        _GenmBandejaArchivo.ID_MOTIVO_ENVIO_ARCHIVO = Convert.ToInt32(dr["ID_MOTIVO_ENVIO_ARCHIVO"]);
                        _GenmBandejaArchivo.MOTIVO_ENVIO_ARCHIVO = dr["MOTIVO_ENVIO_ARCHIVO"].ToString();
                        _GenmBandejaArchivo.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString();
                        _GenmBandejaArchivo.MENSAJE = DataUtil.ObjectToString(dr["MENSAJE"]);
                        _GenmBandejaArchivo.REMITENTE = dr["REMITENTE"].ToString();
                        _GenmBandejaArchivo.DESTINATARIO = DataUtil.ObjectToString(dr["DESTINATARIO"]);
                        _GenmBandejaArchivo.ID_USUARIO_REG = Convert.ToInt32(dr["ID_USUARIO_REG"]);
                        _GenmBandejaArchivo.FEC_REG = Convert.ToDateTime(dr["FEC_REG"]);
                        _GenmBandejaArchivo.FEC_ACT = DataUtil.ObjectToDateTimeNull(dr["FEC_ACT"]);
                        _GenmBandejaArchivo.XFEC_REG = _GenmBandejaArchivo.FEC_REG.ToString("dd/MM/yyyy HH:mm");
                        if (_GenmBandejaArchivo.FEC_ACT != null) _GenmBandejaArchivo.XFEC_ACT = _GenmBandejaArchivo.FEC_ACT.Value.ToString("dd/MM/yyyy HH:mm");
                        _GenmBandejaArchivo.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString());

                        lGenmBandejaArchivo.Add(_GenmBandejaArchivo);
                    }

                    cn.Close();

                    return lGenmBandejaArchivo;
                }
            }
        }

        public List<T_GENM_TRABAJADOR> prd_sel_trabajadores()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_AERONAUTICO.prd_sel_trabajadores", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> lGenmTrabajador = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR oGenmTrabajador = new T_GENM_TRABAJADOR();
                        oGenmTrabajador.ID_TRABAJADOR = Convert.ToInt32(dr["ID_TRABAJADOR"]);
                        oGenmTrabajador.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();

                        lGenmTrabajador.Add(oGenmTrabajador);
                    }

                    cn.Close();

                    return lGenmTrabajador;
                }
            }
        }
    }
}
