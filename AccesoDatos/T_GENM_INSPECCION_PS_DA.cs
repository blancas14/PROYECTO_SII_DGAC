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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_INSPECCION_PS_DA : BaseConexion
    {
        public T_GENM_INSPECCION_PS prd_get_data_inspeccion_ps(T_GENM_INSPECCION_PS o_InspeccionPS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_get_data_inspeccion_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Anual_PS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_InspeccionPS.XID_PLAN_ANUAL_PS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_InspeccionPS.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("Out_Flg_Inspeccion_PS", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_Anual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ejecutor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_PS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_PS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ejecutor_PS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_PS o_Inspeccion_PS = new T_GENM_INSPECCION_PS();
                    o_Inspeccion_PS.o_T_GENM_EJECUTOR_PS = new T_GENM_EJECUTOR_PS();

                    o_Inspeccion_PS.FLG_INSPECCION_PS = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_ANUAL_PS o_Plan_Anual_PS = new T_GENM_PLAN_ANUAL_PS();
                        o_Plan_Anual_PS.ID_PLAN_ANUAL_PS = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_ANUAL_PS"]);
                        o_Plan_Anual_PS.ID_PLAN_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(dr["ID_PLAN_PRUEBA_SEGURIDAD"]);
                        o_Plan_Anual_PS.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Plan_Anual_PS.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Plan_Anual_PS.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Plan_Anual_PS.ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]);
                        o_Plan_Anual_PS.ID_TIPO_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_PRUEBA_SEGURIDAD"]);
                        o_Plan_Anual_PS.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Plan_Anual_PS.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Plan_Anual_PS.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Plan_Anual_PS.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["DESC_EMPRESA"]);
                        o_Plan_Anual_PS.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        o_Plan_Anual_PS.DESC_HABILITACION = DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]);
                        o_Plan_Anual_PS.DESC_TIPO_PRUEBA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_PRUEBA"]);
                        o_Plan_Anual_PS.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Plan_Anual_PS.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_Plan_Anual_PS.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESC_ANO"]);
                        o_Inspeccion_PS.o_T_GENM_PLAN_ANUAL_PS = o_Plan_Anual_PS;
                    }

                    List<T_GENM_INSPECTOR> Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_TGENM_INSPECTOR.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        Inspector.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_PS.l_T_GENM_INSPECTOR = Inspector;

                    o_Inspeccion_PS.ID_EJECUTOR = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL);

                    List<T_GENM_CONTENIDO_LISTA_PS> l_GENM_CONTENIDO_LISTA_PS = new List<T_GENM_CONTENIDO_LISTA_PS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_CONTENIDO_LISTA_PS o_GENM_CONTENIDO_LISTA_PS = new T_GENM_CONTENIDO_LISTA_PS();
                        o_GENM_CONTENIDO_LISTA_PS.XID_CONTENIDO_LISTA_PS = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_LISTA_PS"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_PS.ID_CONTENIDO_LISTA_PS = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_PS"]);
                        o_GENM_CONTENIDO_LISTA_PS.REFERENCIA = DataUtil.ObjectToStringTryParse(dr["REFERENCIA"]);
                        o_GENM_CONTENIDO_LISTA_PS.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_GENM_CONTENIDO_LISTA_PS.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        o_GENM_CONTENIDO_LISTA_PS.ID_CONTENIDO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_ORIGEN"]);
                        o_GENM_CONTENIDO_LISTA_PS.XID_INSP_CONT_LISTA_PS = DataUtil.ObjectToStringTryParse(dr["ID_INSP_CONT_LISTA_PS"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_INSP_CONT_LISTA_PS"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_PS.ID_LISTA_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_PRUEBA_SEGURIDAD"]);
                        o_GENM_CONTENIDO_LISTA_PS.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_PS.ID_TIPO_CONTENIDO_PS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CONTENIDO_PS"]);
                        o_GENM_CONTENIDO_LISTA_PS.FLG_RESULTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESULTADO"].ToString()));
                        o_GENM_CONTENIDO_LISTA_PS.DESC_FACTOR = DataUtil.ObjectToStringTryParse(dr["DESC_FACTOR"]);
                        o_GENM_CONTENIDO_LISTA_PS.ID_FACTOR_PS = DataUtil.ObjectToIntTryParse(dr["ID_FACTOR_PS"]);
                        l_GENM_CONTENIDO_LISTA_PS.Add(o_GENM_CONTENIDO_LISTA_PS);
                    }
                    o_Inspeccion_PS.l_T_GENM_CONTENIDO_LISTA_PS = l_GENM_CONTENIDO_LISTA_PS;

                    List<T_GENM_LISTA_PRUEBA_SEGURIDAD> l_GENM_LISTA_PRUEBA_SEGURIDAD = new List<T_GENM_LISTA_PRUEBA_SEGURIDAD>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_LISTA_PRUEBA_SEGURIDAD o_GENM_LISTA_PRUEBA_SEGURIDAD = new T_GENM_LISTA_PRUEBA_SEGURIDAD();
                        o_GENM_LISTA_PRUEBA_SEGURIDAD.XID_LISTA_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_LISTA_PRUEBA_SEGURIDAD"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_LISTA_PRUEBA_SEGURIDAD.ID_LISTA_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_PRUEBA_SEGURIDAD"]);                        
                        o_GENM_LISTA_PRUEBA_SEGURIDAD.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_GENM_LISTA_PRUEBA_SEGURIDAD.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        l_GENM_LISTA_PRUEBA_SEGURIDAD.Add(o_GENM_LISTA_PRUEBA_SEGURIDAD);
                    }
                    o_Inspeccion_PS.l_T_GENM_LISTA_PRUEBA_SEGURIDAD = l_GENM_LISTA_PRUEBA_SEGURIDAD;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Inspeccion_PS.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    o_Inspeccion_PS.o_T_GENM_EJECUTOR_PS.FLG_EJECUTOR = true;

                    if(o_Inspeccion_PS.FLG_INSPECCION_PS)
                    {
                        foreach(DataRow dr in ds.Tables[4].Rows)
                        {
                            o_Inspeccion_PS.XID_INSPECCION_PS = CShrapEncryption.EncryptString(dr["ID_INSPECCION_PS"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_PS.FECHA_PRUEBA = DataUtil.ObjectToDateTimeNull(dr["FECHA_PRUEBA"]);
                            //o_Inspeccion_PS.ID_EJECUTOR = DataUtil.ObjectToIntTryParse(dr["ID_EJECUTOR"]);
                            o_Inspeccion_PS.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                            o_Inspeccion_PS.FLG_SUCEESS = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIO"].ToString().Trim()));
                            o_Inspeccion_PS.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                            o_Inspeccion_PS.HORA_FIN = DataUtil.ObjectToStringTryParse(dr["HORA_FIN"]);
                            o_Inspeccion_PS.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Inspeccion_PS.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Inspeccion_PS.DESC_TIPO_PRUEBA_ADI = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_PRUEBA_ADI"]);
                            

                        }

                        //Ejecutor
                        foreach (DataRow dr in ds.Tables[6].Rows)
                        {
                            o_Inspeccion_PS.o_T_GENM_EJECUTOR_PS.FLG_EJECUTOR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EJECUTOR"].ToString()));
                            if (o_Inspeccion_PS.o_T_GENM_EJECUTOR_PS.FLG_EJECUTOR)
                            {
                                o_Inspeccion_PS.ID_EJECUTOR = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                            }
                            else
                            {
                                o_Inspeccion_PS.o_T_GENM_EJECUTOR_PS.XID_EJECUTOR_PS = CShrapEncryption.EncryptString(dr["ID_EJECUTOR_PS"].ToString().Trim(), VariablesWeb.AuthKey);
                                o_Inspeccion_PS.o_T_GENM_EJECUTOR_PS.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                                o_Inspeccion_PS.o_T_GENM_EJECUTOR_PS.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                                o_Inspeccion_PS.o_T_GENM_EJECUTOR_PS.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                                o_Inspeccion_PS.o_T_GENM_EJECUTOR_PS.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                o_Inspeccion_PS.o_T_GENM_EJECUTOR_PS.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                            }
                        }

                    }

                    cn.Close();

                    return o_Inspeccion_PS;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_inspeccion_ps(T_GENM_INSPECCION_PS o_Inspeccion_PS, XElement xEleContenido, T_GENM_EJECUTOR_PS objEjecutor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_inspeccion_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_PS", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Prueba*/
                    cmd.Parameters.Add("In_Id_Plan_Anual_PS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_PLAN_ANUAL_PS);
                    cmd.Parameters.Add("In_Id_Plan_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_PLAN_PRUEBA_SEGURIDAD);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_ANO);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_MES);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_CIUDAD);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Tipo_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_TIPO_PRUEBA_SEGURIDAD);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Inspeccion_PS.OBSERVACION);
                    cmd.Parameters.Add("In_Desc_Tipo_Prueba_Adi", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Inspeccion_PS.DESC_TIPO_PRUEBA_ADI);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_INSPECTOR);                    
                    cmd.Parameters.Add("In_Fecha_Prueba", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Inspeccion_PS.FECHA_PRUEBA).Date;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Inspeccion_PS.HORA_INICIO);
                    cmd.Parameters.Add("In_Hora_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Inspeccion_PS.HORA_FIN);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspeccion_PS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Inspeccion_PS.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Satisfactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Inspeccion_PS.FLG_SUCEESS).ToString();
                    cmd.Parameters.Add("In_Id_Lista_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Inspeccion_PS.ID_LISTA_PRUEBA_SEGURIDAD);

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Ejecutor*/
                    cmd.Parameters.Add("In_Flg_Ejecutor", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objEjecutor.FLG_EJECUTOR).ToString();
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objEjecutor.NOMBRES);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objEjecutor.APELLIDO_PATERNO);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objEjecutor.APELLIDO_MATERNO);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objEjecutor.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(objEjecutor.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Id_Ejecutor", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(objEjecutor.ID_PERSONA_NATURAL);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Prueba", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }
        public Dictionary<string, object> prd_update_inspeccion_ps(T_GENM_INSPECCION_PS o_Inspeccion_PS, XElement xEleContenido, T_GENM_EJECUTOR_PS objEjecutor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_update_inspeccion_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    /*Datos de la Prueba*/
                    cmd.Parameters.Add("In_Id_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Inspeccion_PS.XID_INSPECCION_PS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Inspeccion_PS.OBSERVACION);
                    cmd.Parameters.Add("In_Desc_Tipo_Prueba_Adi", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Inspeccion_PS.DESC_TIPO_PRUEBA_ADI);                    
                    cmd.Parameters.Add("In_Fecha_Prueba", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Inspeccion_PS.FECHA_PRUEBA).Date;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Inspeccion_PS.HORA_INICIO);
                    cmd.Parameters.Add("In_Hora_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Inspeccion_PS.HORA_FIN);
                    cmd.Parameters.Add("In_Flg_Satisfactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Inspeccion_PS.FLG_SUCEESS).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Inspeccion_PS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Inspeccion_PS.FEC_REG;
                    

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Ejecutor*/
                    cmd.Parameters.Add("In_Flg_Ejecutor", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objEjecutor.FLG_EJECUTOR).ToString();
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objEjecutor.NOMBRES);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objEjecutor.APELLIDO_PATERNO);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objEjecutor.APELLIDO_MATERNO);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(objEjecutor.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(objEjecutor.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Id_Ejecutor", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(objEjecutor.ID_PERSONA_NATURAL);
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

        public T_GENM_INSPECCION_PS prd_sel_inspeccion_ps(string Id_Inspeccion_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_sel_inspeccion_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Inspeccion_PS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_PS o_Inspeccion_PS = new T_GENM_INSPECCION_PS();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Inspeccion_PS.XID_INSPECCION_PS = CShrapEncryption.EncryptString(dr["ID_INSPECCION_PS"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_PS.XID_PLAN_ANUAL_PS = CShrapEncryption.EncryptString(dr["ID_PLAN_ANUAL_PS"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_PS.ID_INSPECCION_PS = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_PS"]);
                        o_Inspeccion_PS.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Inspeccion_PS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_PS.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Inspeccion_PS.HORA_PRUEBA = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                        o_Inspeccion_PS.DIA_FECHA = DataUtil.ObjectToStringTryParse(dr["DIA_FECHA"]);
                        o_Inspeccion_PS.DIRECCION = DataUtil.ObjectToStringTryParse(dr["DIRECCION"]);
                        o_Inspeccion_PS.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                        o_Inspeccion_PS.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                        o_Inspeccion_PS.DESC_TIPO_PRUEBA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_PRUEBA"]);
                    }


                    cn.Close();

                    return o_Inspeccion_PS;
                }
            }
        }

        public List<T_GENM_INSPECCION_PS> prd_rpt_inspeccion_cumpl_ps(string Id_Plan_Prueba_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_rpt_inspeccion_cumpl_ps", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Prueba_PS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Prueba_PS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_INSPECCION_PS> l_Genm_Inspeccion_PS = new List<T_GENM_INSPECCION_PS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION_PS o_Genm_Inspeccion_PS = new T_GENM_INSPECCION_PS();
                        o_Genm_Inspeccion_PS.XID_PLAN_ANUAL_PS = CShrapEncryption.EncryptString(dr["ID_PLAN_ANUAL_PS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Inspeccion_PS.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Genm_Inspeccion_PS.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Genm_Inspeccion_PS.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Genm_Inspeccion_PS.ORDEN = DataUtil.ObjectToIntTryParse(dr["NUMERO"]);
                        o_Genm_Inspeccion_PS.DESC_TIPO_PRUEBA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_PRUEBA"]);
                        o_Genm_Inspeccion_PS.XFECHA_PRUEBA = DataUtil.ObjectToStringTryParse(dr["FECHA_PRUEBA"]);
                        o_Genm_Inspeccion_PS.XFECHA_OFICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_OFICIO"]);
                        o_Genm_Inspeccion_PS.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_Genm_Inspeccion_PS.NOMBRE_EJECUTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_EJECUTOR"]);
                        o_Genm_Inspeccion_PS.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Genm_Inspeccion_PS.DESC_TIPO_PRUEBA_ADI = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_PRUEBA_ADI"]);
                        o_Genm_Inspeccion_PS.RESPUESTA = DataUtil.ObjectToStringTryParse(dr["RESPUESTA"]);
                        l_Genm_Inspeccion_PS.Add(o_Genm_Inspeccion_PS);
                    }

                   
                    cn.Close();
                    return l_Genm_Inspeccion_PS;
                }
            }
        }
        public T_GENM_INSPECCION_PS prd_rpt_inspeccion_ps(string Id_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_rpt_inspeccion_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Inspeccion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspeccion_PS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_PS o_Inspeccion_PS = new T_GENM_INSPECCION_PS();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Inspeccion_PS.ID_INSPECCION_PS = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_PS"]);
                        o_Inspeccion_PS.XFECHA_PRUEBA = DataUtil.ObjectToStringTryParse(dr["FECHA_PRUEBA"]);
                        o_Inspeccion_PS.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Inspeccion_PS.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESC_GIRO"]);
                        o_Inspeccion_PS.DESC_TIPO_PRUEBA = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_PRUEBA"]);
                        o_Inspeccion_PS.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        o_Inspeccion_PS.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Inspeccion_PS.NOMBRE_EJECUTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_EJECUTOR"]);
                        o_Inspeccion_PS.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                        o_Inspeccion_PS.HORA_FIN = DataUtil.ObjectToStringTryParse(dr["HORA_FIN"]);
                        o_Inspeccion_PS.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                        o_Inspeccion_PS.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                        o_Inspeccion_PS.DESC_TIPO_PRUEBA_ADI = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_PRUEBA_ADI"]);

                    }
                    
                    List<T_GENM_CONTENIDO_LISTA_PS> l_GENM_CONTENIDO_LISTA_PS = new List<T_GENM_CONTENIDO_LISTA_PS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_CONTENIDO_LISTA_PS o_GENM_CONTENIDO_LISTA_PS = new T_GENM_CONTENIDO_LISTA_PS();
                        o_GENM_CONTENIDO_LISTA_PS.XID_CONTENIDO_LISTA_PS = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_LISTA_PS"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_PS.ID_CONTENIDO_LISTA_PS = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_PS"]);
                        o_GENM_CONTENIDO_LISTA_PS.REFERENCIA = DataUtil.ObjectToStringTryParse(dr["REFERENCIA"]);
                        o_GENM_CONTENIDO_LISTA_PS.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_GENM_CONTENIDO_LISTA_PS.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        o_GENM_CONTENIDO_LISTA_PS.ORDEN_LISTA = DataUtil.ObjectToIntTryParse(dr["ORDEN_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_PS.ID_CONTENIDO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_ORIGEN"]);
                        o_GENM_CONTENIDO_LISTA_PS.XID_INSP_CONT_LISTA_PS = DataUtil.ObjectToStringTryParse(dr["ID_INSP_CONT_LISTA_PS"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_INSP_CONT_LISTA_PS"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_PS.ID_LISTA_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_PRUEBA_SEGURIDAD"]);
                        o_GENM_CONTENIDO_LISTA_PS.DESC_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_PS.ID_TIPO_CONTENIDO_PS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CONTENIDO_PS"]);
                        o_GENM_CONTENIDO_LISTA_PS.FLG_RESULTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESULTADO"].ToString()));
                        l_GENM_CONTENIDO_LISTA_PS.Add(o_GENM_CONTENIDO_LISTA_PS);
                    }
                    o_Inspeccion_PS.l_T_GENM_CONTENIDO_LISTA_PS = l_GENM_CONTENIDO_LISTA_PS;

                    cn.Close();

                    return o_Inspeccion_PS;
                }
            }
        }

    }
}
