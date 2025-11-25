using AccesoDatos.Base;
using Entidades;
using Entidades.Base;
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
    public class T_GENM_REPORTE_RAI_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_Reporte_Rai(T_GENM_REPORTE_RAI o_TGENM_REPORTE_RAI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_inserta_Reporte_Rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.NOMBRE_ARCHIVO.ToUpper();
                    cmd.Parameters.Add("In_Hora_Exportacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.HORA_EXPORTACION.ToUpper();
                    cmd.Parameters.Add("In_Hora_Registro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.HORA_REGISTRO.ToUpper();
                    cmd.Parameters.Add("In_Ubicacion_Registro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.UBICACION_REGISTRO.ToUpper();
                    cmd.Parameters.Add("In_Codigo_Error", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.CODIGO_ERROR;
                    cmd.Parameters.Add("In_Ipm", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.IPM.ToUpper();
                    cmd.Parameters.Add("In_Remitente", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.REMITENTE.ToUpper();
                    cmd.Parameters.Add("In_Pri", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.PRI.ToUpper();
                    cmd.Parameters.Add("In_Ft", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.FT.ToUpper();
                    cmd.Parameters.Add("In_Operador_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.OPERADOR_AERONAVE.ToUpper();
                    cmd.Parameters.Add("In_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.TIPO_AERONAVE.ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Numero_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.NUMERO_VUELO.ToUpper();
                    cmd.Parameters.Add("In_Piloto_Mando", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.PILOTO_MANDO.ToUpper();
                    cmd.Parameters.Add("In_Personas_Bordo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.PERSONAS_BORDO.ToUpper();
                    cmd.Parameters.Add("In_Ruta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.RUTA.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_Evento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.DESCRIPCION_EVENTO.ToUpper();
                    cmd.Parameters.Add("In_Informacion_Adional", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.INFORMACION_ADICIONAL.ToUpper();
                    cmd.Parameters.Add("In_Hora_Fecha_Evento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.HORA_FECHA_EVENTO.ToUpper();
                    cmd.Parameters.Add("In_Nombre_Apellio_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.NOMBRE_APELLIDO_MENSAJE.ToUpper();
                    cmd.Parameters.Add("In_Nombre_Apellio_Evento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.NOMBRE_APELLIDO_EVENTO.ToUpper();
                    cmd.Parameters.Add("In_Tipo_Supervisor", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_REPORTE_RAI.TIPO_SUPERVISOR).ToUpper();
                    cmd.Parameters.Add("In_Nombre_Supervisor", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.NOMBRE_SUPERVISOR.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_REPORTE_RAI.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Reporte_Rai", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[26].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[27].Value.ToString().Trim());
                    result.Add("Id_Reporte_Rai", CShrapEncryption.EncryptString(cmd.Parameters[28].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public List<T_GENM_REPORTE_RAI> prd_pagina_reporte_rai(int page, int pageSize)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.sp_pagina_reportes_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_REPORTE_RAI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPORTE_RAI> l_GENM_REPORTE_RAI = new List<T_GENM_REPORTE_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPORTE_RAI obj_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();
                        //obj_GENM_REPORTE_RAI.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_REPORTE_RAI.XID_REPORTE_RAI = CShrapEncryption.EncryptString(dr["ID_REPORTE_RAI"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_REPORTE_RAI.ID_REPORTE_RAI = Convert.ToInt32(dr["ID_REPORTE_RAI"]);
                        obj_GENM_REPORTE_RAI.NOMBRE_ARCHIVO = DataUtil.ObjectToString(dr["NOMBRE_ARCHIVO"]);
                        obj_GENM_REPORTE_RAI.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj_GENM_REPORTE_RAI.FLG_SITUACION = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_SITUACION"]));
                        obj_GENM_REPORTE_RAI.STR_FECHA_CARGA = dr["STR_FEC_REG"].ToString();
                        obj_GENM_REPORTE_RAI.HORA_FECHA_EVENTO = dr["HORA_FECHA_EVENTO"].ToString();
                        obj_GENM_REPORTE_RAI.FECHA_HORA_RAI = dr["FECHA_HORA_RAI"].ToString();
                        obj_GENM_REPORTE_RAI.ID_SITUACION_RAI = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_RAI"]);
                        obj_GENM_REPORTE_RAI.DESC_SITUACION_RAI = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION_RAI"]);
                        obj_GENM_REPORTE_RAI.ID_ESTADO_RAI = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RAI"]);
                        obj_GENM_REPORTE_RAI.DESC_ESTADO_RAI = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_RAI"]);
                        obj_GENM_REPORTE_RAI.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString());

                        l_GENM_REPORTE_RAI.Add(obj_GENM_REPORTE_RAI);
                    }

                    cn.Close();

                    return l_GENM_REPORTE_RAI;
                }
            }
        }

        public T_GENM_REPORTE_RAI prd_det_Reporte_Rai(T_GENM_REPORTE_RAI o_TGENM_REPORTE_RAI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_det_ReporteRai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_REPORTE_RAI.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Reporte_Rai", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_REPORTE_RAI obj_TGENM_REPORTE_RAI = null;

                    //string hora_Fecha = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();
                        obj_TGENM_REPORTE_RAI.ID_REPORTE_RAI = Convert.ToInt32(dr["ID_REPORTE_RAI"].ToString().Trim());
                        obj_TGENM_REPORTE_RAI.XID_REPORTE_RAI = CShrapEncryption.EncryptString(dr["ID_REPORTE_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_REPORTE_RAI.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.HORA_EXPORTACION = dr["HORA_EXPORTACION"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.HORA_REGISTRO = dr["HORA_REGISTRO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.UBICACION_REGISTRO = dr["UBICACION_REGISTRO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.CODIGO_ERROR = Convert.ToInt32(dr["CODIGO_ERROR"].ToString().Trim());
                        obj_TGENM_REPORTE_RAI.IPM = dr["IPM"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.REMITENTE = dr["REMITENTE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.PRI = dr["PRI"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.FT = dr["FT"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.OPERADOR_AERONAVE = dr["OPERADOR_AERONAVE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.TIPO_AERONAVE = dr["TIPO_AERONAVE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.NUMERO_VUELO = dr["NUMERO_VUELO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.PILOTO_MANDO = dr["PILOTO_MANDO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.PERSONAS_BORDO = dr["PERSONAS_BORDO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.RUTA = dr["RUTA"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.DESCRIPCION_EVENTO = dr["DESCRIPCION_EVENTO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.INFORMACION_ADICIONAL = dr["INFORMACION_ADICIONAL"].ToString().Trim();
                        /*
                        hora_Fecha = dr["HORA_FECHA_EVENTO"].ToString().Trim();
                        string[] array = hora_Fecha.Split('/');

                        obj_TGENM_REPORTE_RAI.HORA_EVENTO = array[0].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.FECHA_EVENTO = array[1].ToString().Trim();
                        */
                        obj_TGENM_REPORTE_RAI.HORA_FECHA_EVENTO = dr["HORA_FECHA_EVENTO"].ToString().Trim();

                        obj_TGENM_REPORTE_RAI.NOMBRE_APELLIDO_MENSAJE = dr["NOMBRE_APELLIDO_MENSAJE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.NOMBRE_APELLIDO_EVENTO = dr["NOMBRE_APELLIDO_EVENTO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.TIPO_SUPERVISOR = dr["TIPO_SUPERVISOR"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.NOMBRE_SUPERVISOR = dr["NOMBRE_SUPERVISOR"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_REPORTE_RAI;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_Reporte_Rai_Destinatario(T_GEND_REPORTE_RAI_DESTI o_TGENM_REPORTE_RAI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_inserta_Reporte_Rai_Desti", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.ID_REPORTE_RAI;
                    cmd.Parameters.Add("In_Destinatario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.DESTINATARIO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_REPORTE_RAI.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_REPORTE_RAI.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    //cmd.Parameters.Add("Out_Id_Habilitacion", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;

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

        public List<T_GEND_REPORTE_RAI_DESTI> prd_pagina_reporte_rai_Destinatario(int page, int pageSize, int ID_REPORTE_RAI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.sp_pagina_destinatarios", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = ID_REPORTE_RAI;
                    cmd.Parameters.Add("OUT_CUR_REPORTE_RAI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_REPORTE_RAI_DESTI> l_GENM_REPORTE_RAI = new List<T_GEND_REPORTE_RAI_DESTI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_REPORTE_RAI_DESTI obj_GENM_REPORTE_RAI = new T_GEND_REPORTE_RAI_DESTI();
                        obj_GENM_REPORTE_RAI.ID_REPORTE_RAI_DESTI = Convert.ToInt32(dr["ID_REPORTE_RAI_DESTI"]);
                        obj_GENM_REPORTE_RAI.ID_REPORTE_RAI = Convert.ToInt32(dr["ID_REPORTE_RAI"]);
                        obj_GENM_REPORTE_RAI.DESTINATARIO = DataUtil.ObjectToString(dr["DESTINARARIO"]);
                        obj_GENM_REPORTE_RAI.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj_GENM_REPORTE_RAI.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());

                        l_GENM_REPORTE_RAI.Add(obj_GENM_REPORTE_RAI);
                    }

                    cn.Close();

                    return l_GENM_REPORTE_RAI;
                }
            }
        }

        /*

        public List<T_GEND_REPORTE_RAI_AERONAVE_PA> prd_pagina_Matriculas_Asignadas(int page, int pageSize, string XId_Reporte_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.sp_pagina_Matri_asig", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value =  Convert.ToInt32(CShrapEncryption.DecryptString( XId_Reporte_Rai.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("OUT_CUR_REPORTE_RAI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_REPORTE_RAI_AERONAVE_PA> l_GEND_REPORTE_RAI_AERONAVE_PA = new List<T_GEND_REPORTE_RAI_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_REPORTE_RAI_AERONAVE_PA obj_GEND_REPORTE_RAI_AERONAVE_PA = new T_GEND_REPORTE_RAI_AERONAVE_PA();
                        obj_GEND_REPORTE_RAI_AERONAVE_PA.RNUM = Convert.ToInt32(dr["RNUM"].ToString().Trim());
                        obj_GEND_REPORTE_RAI_AERONAVE_PA.XID_REPORTE_RAI = CShrapEncryption.EncryptString(dr["ID_REPORTE_RAI"].ToString().Trim(),VariablesWeb.AuthKey);
                        obj_GEND_REPORTE_RAI_AERONAVE_PA.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GEND_REPORTE_RAI_AERONAVE_PA.XID_RAI_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_RAI_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GEND_REPORTE_RAI_AERONAVE_PA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GEND_REPORTE_RAI_AERONAVE_PA.MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]);
                        obj_GEND_REPORTE_RAI_AERONAVE_PA.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        obj_GEND_REPORTE_RAI_AERONAVE_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[2].Value.ToString());

                        l_GEND_REPORTE_RAI_AERONAVE_PA.Add(obj_GEND_REPORTE_RAI_AERONAVE_PA);
                    }

                    cn.Close();

                    return l_GEND_REPORTE_RAI_AERONAVE_PA;
                }
            }
        }

        public Dictionary<string, object> prd_Asigna_Matricula(T_GEND_REPORTE_RAI_AERONAVE_PA obj_GEND_REPORTE_RAI_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_Asigna_Matricula", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GEND_REPORTE_RAI_AERONAVE_PA.XID_REPORTE_RAI,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = obj_GEND_REPORTE_RAI_AERONAVE_PA.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GEND_REPORTE_RAI_AERONAVE_PA.XID_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GEND_REPORTE_RAI_AERONAVE_PA.XCONTREGISTRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GEND_REPORTE_RAI_AERONAVE_PA.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_GEND_REPORTE_RAI_AERONAVE_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = obj_GEND_REPORTE_RAI_AERONAVE_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj_GEND_REPORTE_RAI_AERONAVE_PA.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public Dictionary<string, object> prd_Remove_Matricula(T_GEND_REPORTE_RAI_AERONAVE_PA obj_GEND_REPORTE_RAI_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_Remove_Matricula", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GEND_REPORTE_RAI_AERONAVE_PA.XID_REPORTE_RAI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Rai_Aeronave_Pa", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GEND_REPORTE_RAI_AERONAVE_PA.XID_RAI_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_GEND_REPORTE_RAI_AERONAVE_PA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = obj_GEND_REPORTE_RAI_AERONAVE_PA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = obj_GEND_REPORTE_RAI_AERONAVE_PA.FEC_REG;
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

        */

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_pagina_Inspectores(string objPersonaJuridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_PaginaInspectores", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objPersonaJuridica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_INSPECTOR_EMP_DS obj_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_TIPO_INSPECTOR_EMP_DS();

                        obj_GENM_TIPO_INSPECTOR_EMP_DS.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"].ToString());
                        obj_GENM_TIPO_INSPECTOR_EMP_DS.XID_GIRO = dr["DESC_GIRO"].ToString().Trim();
                        obj_GENM_TIPO_INSPECTOR_EMP_DS.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"].ToString());
                        obj_GENM_TIPO_INSPECTOR_EMP_DS.XID_HABILITACION = dr["DESC_HABILITACION"].ToString().Trim();
                        obj_GENM_TIPO_INSPECTOR_EMP_DS.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString());
                        obj_GENM_TIPO_INSPECTOR_EMP_DS.XINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_TIPO_INSPECTOR_EMP_DS.XNOMBREINSPECTOR = dr["NOMBRES"].ToString().Trim();
                        obj_GENM_TIPO_INSPECTOR_EMP_DS.XID_TIPO_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_TIPO_INSPECTOR_EMP_DS.XTIPOINSPECTOR = dr["DESC_CORTA"].ToString().Trim();

                        l_GENM_TIPO_INSPECTOR_EMP_DS.Add(obj_GENM_TIPO_INSPECTOR_EMP_DS);
                    }

                    cn.Close();

                    return l_GENM_TIPO_INSPECTOR_EMP_DS;
                }
            }
        }


        public List<BEAutocomplete> prd_BuscaMatricula(string Filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_BuscaMatricula", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_PERSONA_JURIDICA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_PERSONA_JURIDICA = new BEAutocomplete();
                        o_TGENM_PERSONA_JURIDICA.value = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.label = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_TGENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_TGENM_PERSONA_JURIDICA;
                }
            }
        }


        public List<BEAutocomplete> prd_BuscaMatriculaRAI(string Filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_BuscaMatriculaRAI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_AERONAVE_PA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_AERONAVE_PA = new BEAutocomplete();
                        o_TGENM_AERONAVE_PA.value = CShrapEncryption.EncryptString(dr["MATRICULA_ID"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_AERONAVE_PA.label = dr["MATRICULA"].ToString().Trim();
                        l_TGENM_AERONAVE_PA.Add(o_TGENM_AERONAVE_PA);
                    }

                    cn.Close();
                    return l_TGENM_AERONAVE_PA;
                }
            }
        }


        public T_GENM_REPORTE_RAI prd_detail_Reporte_Rai(T_GENM_REPORTE_RAI o_TGENM_REPORTE_RAI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_det_ReportesRai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_REPORTE_RAI.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Reporte_Rai", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_REPORTE_RAI obj_TGENM_REPORTE_RAI = null;

                    T_GEND_REPORTE_INSPECTOR_RAI obj_TGEND_REPORTE_INSPECTOR_RAI = null;

                    List<T_GEND_REPORTE_INSPECTOR_RAI> l_TGEND_REPORTE_INSPECTOR_RAI = new List<T_GEND_REPORTE_INSPECTOR_RAI>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();
                        obj_TGENM_REPORTE_RAI.ID_REPORTE_RAI = Convert.ToInt32(dr["ID_REPORTE_RAI"].ToString().Trim());
                        obj_TGENM_REPORTE_RAI.XID_REPORTE_RAI = CShrapEncryption.EncryptString(dr["ID_REPORTE_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_REPORTE_RAI.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.HORA_EXPORTACION = dr["HORA_EXPORTACION"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.HORA_REGISTRO = dr["HORA_REGISTRO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.UBICACION_REGISTRO = dr["UBICACION_REGISTRO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.CODIGO_ERROR = Convert.ToInt32(dr["CODIGO_ERROR"].ToString().Trim());
                        obj_TGENM_REPORTE_RAI.IPM = dr["IPM"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.REMITENTE = dr["REMITENTE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.PRI = dr["PRI"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.FT = dr["FT"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.OPERADOR_AERONAVE = dr["OPERADOR_AERONAVE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.TIPO_AERONAVE = dr["TIPO_AERONAVE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.NUMERO_VUELO = dr["NUMERO_VUELO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.PILOTO_MANDO = dr["PILOTO_MANDO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.PERSONAS_BORDO = dr["PERSONAS_BORDO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.RUTA = dr["RUTA"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.DESCRIPCION_EVENTO = dr["DESCRIPCION_EVENTO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.INFORMACION_ADICIONAL = dr["INFORMACION_ADICIONAL"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.HORA_FECHA_EVENTO = dr["HORA_FECHA_EVENTO"].ToString().Trim();

                        obj_TGENM_REPORTE_RAI.NOMBRE_APELLIDO_MENSAJE = dr["NOMBRE_APELLIDO_MENSAJE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.NOMBRE_APELLIDO_EVENTO = dr["NOMBRE_APELLIDO_EVENTO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.TIPO_SUPERVISOR = dr["TIPO_SUPERVISOR"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.NOMBRE_SUPERVISOR = dr["NOMBRE_SUPERVISOR"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));

                        obj_TGENM_REPORTE_RAI.XID_AREA_RESTRICTIVA_RAI = dr["DES_AREA_RESTRICTIVA"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.XID_FASE_VUELO_RAI = dr["DESC_FASE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.XID_PRECATEGORIZACION_RAI = dr["DESC_PRECATEGORIZACION"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.XID_TIPO_OCURRENCIA_RAI = dr["DESC_TIPOCURRENCIA"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.OBSERVACION = dr["OBSERVACION"].ToString().Trim();

                        obj_TGENM_REPORTE_RAI.FLG_OPCION_MATRICULA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_OPCION_MATRICULA"].ToString()));
                        obj_TGENM_REPORTE_RAI.RAI_MATRICULA = dr["RAI_MATRICULA"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.RAI_RAZON_SOCIAL = dr["RAI_RAZON_SOCIAL"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_REPORTE_RAI.XID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"].ToString().Trim()) < 1 ? "" : CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                    }


                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        obj_TGEND_REPORTE_INSPECTOR_RAI = new T_GEND_REPORTE_INSPECTOR_RAI();
                        obj_TGEND_REPORTE_INSPECTOR_RAI.DESC_GIRO = dr["DESC_GIRO"].ToString().Trim();
                        obj_TGEND_REPORTE_INSPECTOR_RAI.DESC_HABILITACION = dr["DESC_HABILITACION"].ToString().Trim();
                        obj_TGEND_REPORTE_INSPECTOR_RAI.NOM_iNSPECTOR = dr["NOM_INSPECTOR"].ToString().Trim();
                        obj_TGEND_REPORTE_INSPECTOR_RAI.DESC_TIPO_INSPECTOR = dr["DESC_CORTA"].ToString().Trim();
                        obj_TGEND_REPORTE_INSPECTOR_RAI.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();

                        l_TGEND_REPORTE_INSPECTOR_RAI.Add(obj_TGEND_REPORTE_INSPECTOR_RAI);
                    }

                    obj_TGENM_REPORTE_RAI.l_GEND_REPORTE_INSPECTOR_RAI = l_TGEND_REPORTE_INSPECTOR_RAI;


                    cn.Close();
                    return obj_TGENM_REPORTE_RAI;

                }
            }
        }


        public List<BENotificacion> prd_pagina_Notificacion(string In_Id_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_NotificacionUsuario", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_Usuario, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Notificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Varchar2, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BENotificacion> l_BENotificacion = new List<BENotificacion>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BENotificacion obj_BENotificacion = new BENotificacion();
                        obj_BENotificacion.XID_NOTIFICACION = CShrapEncryption.EncryptString(dr["ID_TIPO_NOTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_BENotificacion.STR_NOMBRE = DataUtil.ObjectToString(dr["DESCRIPCION"].ToString().Trim());
                        obj_BENotificacion.RUTA = DataUtil.ObjectToString(dr["RUTA"].ToString().Trim());
                        obj_BENotificacion.XID_USER = CShrapEncryption.EncryptString(dr["ID_USUARIO_NOTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_BENotificacion.CANTIDAD = dr["COUNT_NOTIF"].ToString().Trim();
                        obj_BENotificacion.TOTAL_VIRTUAL = cmd.Parameters[2].Value.ToString().Trim();
                        l_BENotificacion.Add(obj_BENotificacion);
                    }

                    cn.Close();

                    return l_BENotificacion;
                }
            }
        }

        public Dictionary<string, object> prd_Recepciona_Rai(T_GENM_NOTIFICACION_SIIDGAC obj_Notificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_Recep_Notificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Notificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_Notificacion.XID_NOTIFICACION_SII_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = obj_Notificacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Id_FecAct", OracleDbType.Date, ParameterDirection.Input).Value = obj_Notificacion.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Recepcion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(obj_Notificacion.FLG_RECEPCION).ToString();
                    cmd.Parameters.Add("In_Fec_Recepcion", OracleDbType.Date, ParameterDirection.Input).Value = obj_Notificacion.FEC_RECEPCION;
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

        public List<T_GENM_REPORTE_RAI> sp_pagina_traslado_rai(int Id_CT, int page, int pageSize)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.sp_pagina_traslado_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_REPORTE_RAI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("IN_ID_COORDINACION_TECNICA", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPORTE_RAI> l_GENM_REPORTE_RAI = new List<T_GENM_REPORTE_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPORTE_RAI obj_GENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();
                        //obj_GENM_REPORTE_RAI.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_REPORTE_RAI.XID_REPORTE_RAI = CShrapEncryption.EncryptString(dr["ID_REPORTE_RAI"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_REPORTE_RAI.ID_REPORTE_RAI = Convert.ToInt32(dr["ID_REPORTE_RAI"]);
                        obj_GENM_REPORTE_RAI.NOMBRE_ARCHIVO = DataUtil.ObjectToString(dr["NOMBRE_ARCHIVO"]);
                        obj_GENM_REPORTE_RAI.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj_GENM_REPORTE_RAI.FLG_SITUACION = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_SITUACION"]));
                        obj_GENM_REPORTE_RAI.STR_FECHA_CARGA = dr["STR_FEC_REG"].ToString();
                        obj_GENM_REPORTE_RAI.HORA_FECHA_EVENTO = dr["HORA_FECHA_EVENTO"].ToString();
                        obj_GENM_REPORTE_RAI.FECHA_HORA_RAI = dr["FECHA_HORA_RAI"].ToString();
                        obj_GENM_REPORTE_RAI.ID_SITUACION_RAI = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_RAI"]);
                        obj_GENM_REPORTE_RAI.DESC_SITUACION_RAI = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION_RAI"]);
                        obj_GENM_REPORTE_RAI.ID_ESTADO_RAI = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RAI"]);
                        obj_GENM_REPORTE_RAI.DESC_ESTADO_RAI = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_RAI"]);
                        obj_GENM_REPORTE_RAI.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString());

                        l_GENM_REPORTE_RAI.Add(obj_GENM_REPORTE_RAI);
                    }

                    cn.Close();

                    return l_GENM_REPORTE_RAI;
                }
            }
        }

        public T_GENM_REPORTE_RAI prd_get_reporte_rai(int Id_Reporte_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_det_ReporteRai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Reporte_Rai;
                    cmd.Parameters.Add("Out_Cur_Reporte_Rai", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_REPORTE_RAI obj_TGENM_REPORTE_RAI = null;

                    //string hora_Fecha = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_REPORTE_RAI = new T_GENM_REPORTE_RAI();
                        obj_TGENM_REPORTE_RAI.ID_REPORTE_RAI = Convert.ToInt32(dr["ID_REPORTE_RAI"].ToString().Trim());
                        obj_TGENM_REPORTE_RAI.XID_REPORTE_RAI = CShrapEncryption.EncryptString(dr["ID_REPORTE_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_REPORTE_RAI.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.HORA_EXPORTACION = dr["HORA_EXPORTACION"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.HORA_REGISTRO = dr["HORA_REGISTRO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.UBICACION_REGISTRO = dr["UBICACION_REGISTRO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.CODIGO_ERROR = Convert.ToInt32(dr["CODIGO_ERROR"].ToString().Trim());
                        obj_TGENM_REPORTE_RAI.IPM = dr["IPM"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.REMITENTE = dr["REMITENTE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.PRI = dr["PRI"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.FT = dr["FT"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.OPERADOR_AERONAVE = dr["OPERADOR_AERONAVE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.TIPO_AERONAVE = dr["TIPO_AERONAVE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.NUMERO_VUELO = dr["NUMERO_VUELO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.PILOTO_MANDO = dr["PILOTO_MANDO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.PERSONAS_BORDO = dr["PERSONAS_BORDO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.RUTA = dr["RUTA"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.DESCRIPCION_EVENTO = dr["DESCRIPCION_EVENTO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.INFORMACION_ADICIONAL = dr["INFORMACION_ADICIONAL"].ToString().Trim();

                        obj_TGENM_REPORTE_RAI.HORA_FECHA_EVENTO = dr["HORA_FECHA_EVENTO"].ToString().Trim();

                        obj_TGENM_REPORTE_RAI.NOMBRE_APELLIDO_MENSAJE = dr["NOMBRE_APELLIDO_MENSAJE"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.NOMBRE_APELLIDO_EVENTO = dr["NOMBRE_APELLIDO_EVENTO"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.TIPO_SUPERVISOR = dr["TIPO_SUPERVISOR"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.NOMBRE_SUPERVISOR = dr["NOMBRE_SUPERVISOR"].ToString().Trim();
                        obj_TGENM_REPORTE_RAI.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_REPORTE_RAI;

                }
            }
        }

    }
}
