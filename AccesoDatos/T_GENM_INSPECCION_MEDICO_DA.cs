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
    public class T_GENM_INSPECCION_MEDICO_DA : BaseConexion
    {
        public T_GENM_INSPECCION_MEDICO prd_get_datos_medico(T_GENM_INSPECCION_MEDICO o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_datos_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Programacion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_InspeccionLista.XID_PROGRAMACION_MEDICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Disabled", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Programacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Asociadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma_Inspec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_MEDICO o_Inspeccion_Lista = new T_GENM_INSPECCION_MEDICO();
                                        
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO = new T_GEND_FIRMA_INSP_MEDICO();


                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_HAB_DISCREPANCIA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PROGRAMACION_MEDICO o_Actividad = new T_GENM_PROGRAMACION_MEDICO();
                        o_Actividad.ID_PROGRAMACION_MEDICO = Convert.ToInt32(dr["ID_PROGRAMACION_MEDICO"]);
                        o_Actividad.XID_PROGRAMACION_MEDICO = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PLAN_MEDICO = Convert.ToInt32(dr["ID_PLAN_MEDICO"]);
                        o_Actividad.XID_PLAN_MEDICO = CShrapEncryption.EncryptString(dr["ID_PLAN_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.DESC_TIPO_INSPECCION_MEDICO = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Actividad.NOMBRE_MEDICO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_Actividad.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);                        
                        o_Actividad.ID_TIPO_INSPECCION_MEDICO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION_MEDICO"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);                        
                        o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO = o_Actividad;
                    }


                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_LISTA_VERIFICACION_DSA o_Lista_Verificacion = new T_GENM_LISTA_VERIFICACION_DSA();
                        o_Lista_Verificacion.XID_LISTA_VERIFICACION_DSA = CShrapEncryption.EncryptString(dr["ID_LISTA_VERIFICACION_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_Lista_Verificacion.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Lista_Verificacion.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Lista_Verificacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).ToUpper();
                        o_Lista_Verificacion.FLG_CREADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CREADO"].ToString()));
                        o_Lista_Verificacion.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]).ToUpper();
                        o_Lista_Verificacion.FLG_BASE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_BASE"].ToString()));
                        o_Lista_Verificacion.FLG_LUGAR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_LUGAR"].ToString()));
                        o_Inspeccion_Lista.o_T_GENM_LISTA_VERIFICACION_DSA = o_Lista_Verificacion;
                    }

                    List<T_GENM_CONTENIDO_LISTA_DSA> l_GENM_CONTENIDO_LISTA_DSA = new List<T_GENM_CONTENIDO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_CONTENIDO_LISTA_DSA o_GENM_CONTENIDO_LISTA_DSA = new T_GENM_CONTENIDO_LISTA_DSA();
                        o_GENM_CONTENIDO_LISTA_DSA.XID_CONTENIDO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.REFERENCIA = DataUtil.ObjectToStringTryParse(dr["REFERENCIA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_CONTENIDO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_ORIGEN"]);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_TITULO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_TITULO"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.XID_ITEM_INSP_LISTA_DSA = DataUtil.ObjectToStringTryParse(dr["ID_ITEM_INSP_LISTA_MED"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_ITEM_INSP_LISTA_MED"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RAP_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_GENM_CONTENIDO_LISTA_DSA.XID_TIPO_SUSTENTO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SUSTENTO"]), VariablesWeb.AuthKey);
                        l_GENM_CONTENIDO_LISTA_DSA.Add(o_GENM_CONTENIDO_LISTA_DSA);
                    }

                    o_Inspeccion_Lista.l_T_GENM_CONTENIDO_LISTA_DSA = l_GENM_CONTENIDO_LISTA_DSA;

                    List<T_GEND_LISTA_ASOCIADA_DSA> ListaAsociada = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GEND_LISTA_ASOCIADA_DSA o_Lista_Verificacion = new T_GEND_LISTA_ASOCIADA_DSA();
                        o_Lista_Verificacion.XID_LISTA_ASOCIADA_DSA = CShrapEncryption.EncryptString(dr["ID_LISTA_VERIFICACION_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_Lista_Verificacion.ID_LISTA_ASOCIADA_DSA = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_Lista_Verificacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).ToUpper();
                        o_Lista_Verificacion.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]).ToUpper();
                        ListaAsociada.Add(o_Lista_Verificacion);
                    }
                    o_Inspeccion_Lista.l_T_GEND_LISTA_ASOCIADA_DSA = ListaAsociada;

                    List<T_GENM_DATOS_LISTA_DSA> ListaDatos = new List<T_GENM_DATOS_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Lista_Datos = new T_GENM_DATOS_LISTA_DSA();
                        o_Lista_Datos.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Lista_Datos.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_Datos.DIVNOMBRE = dr["DIVNOMBRE"].ToString();
                        o_Lista_Datos.CODNOMBRE = dr["CODNOMBRE"].ToString();
                        ListaDatos.Add(o_Lista_Datos);
                    }
                    o_Inspeccion_Lista.l_T_GENM_DATOS_LISTA_DSA = ListaDatos;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Lista.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Inspeccion_Lista.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Lista.T_GENM_DEPARTAMENTO = Departamentos;

                    
                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    
                    List<T_MAE_RESULTADO_LISTA_DSA> Resultado = new List<T_MAE_RESULTADO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_MAE_RESULTADO_LISTA_DSA o_TMAE_RESULTADO_LISTA_DSA = new T_MAE_RESULTADO_LISTA_DSA();
                        o_TMAE_RESULTADO_LISTA_DSA.XID_RESULTADO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_RESULTADO_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_RESULTADO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = Convert.ToInt32(dr["ID_RESULTADO_LISTA_DSA"].ToString());
                        o_TMAE_RESULTADO_LISTA_DSA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_RESULTADO_LISTA_DSA.ABREVIATURA = dr["ABREVIATURA"].ToString().Trim();
                        Resultado.Add(o_TMAE_RESULTADO_LISTA_DSA);
                    }
                    o_Inspeccion_Lista.l_MAE_RESULTADO_LISTA_DSA = Resultado;

                    List<T_GENM_PROVINCIA> Provincia = new List<T_GENM_PROVINCIA>();
                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;
                    

                    List<T_GEND_FIRMA_INSP_LISTA_MED> l_Firma_Lista = new List<T_GEND_FIRMA_INSP_LISTA_MED>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
                    {
                        T_GEND_FIRMA_INSP_LISTA_MED o_firma_Lista = new T_GEND_FIRMA_INSP_LISTA_MED();
                        o_firma_Lista.ID_FIRMA_INSP_LISTA_MED = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSP_LISTA_MED"]);
                        o_firma_Lista.FIRMA = (byte[])dr["FIRMA"];
                        l_Firma_Lista.Add(o_firma_Lista);
                    }
                    o_Inspeccion_Lista.l_GEND_FIRMA_INSP_LISTA_DSA = l_Firma_Lista;

                    List<T_GEND_FIRMA_INSP_MEDICO> l_Firma_Inspeccionado = new List<T_GEND_FIRMA_INSP_MEDICO>();
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GEND_FIRMA_INSP_MEDICO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSP_MEDICO();
                        o_Firma_Inspeccionado.ID_FIRMA_INSP_MEDICO = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSP_MEDICO"]);
                        o_Firma_Inspeccionado.FIRMA = (byte[])(dr["FIRMA"]); //(byte[])dr["FIRMA"];
                        o_Firma_Inspeccionado.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        o_Firma_Inspeccionado.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Firma_Inspeccionado.NOMBRE_INSP = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSP"]);
                        o_Firma_Inspeccionado.APELLIDO_PATERNO_INSP = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO_INSP"]);
                        o_Firma_Inspeccionado.APELLIDO_MATERNO_INSP = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO_INSP"]);
                        o_Firma_Inspeccionado.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Firma_Inspeccionado.DESC_CARGO = DataUtil.ObjectToStringTryParse(dr["DESC_CARGO"]);
                        o_Firma_Inspeccionado.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        o_Firma_Inspeccionado.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(dr["NUMERO_TELEFONO"]);
                        o_Firma_Inspeccionado.OBSERVACION_INSP = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_INSP"]);
                        o_Firma_Inspeccionado.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        o_Firma_Inspeccionado.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Firma_Inspeccionado.FLG_FIRMO_INSPECCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_FIRMO_INSPECCION"].ToString()));
                        o_Firma_Inspeccionado.l_Inspeccionado_Id = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);

                        l_Firma_Inspeccionado.Add(o_Firma_Inspeccionado);
                    }
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO = l_Firma_Inspeccionado;
                    
                    List<T_GEND_FIRMA_INSP_MEDICO> l_Email_Inspeccionado = new List<T_GEND_FIRMA_INSP_MEDICO>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var obj in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSP_MEDICO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSP_MEDICO();
                            o_Firma_Inspeccionado.CORREO = obj;
                            l_Email_Inspeccionado.Add(o_Firma_Inspeccionado);
                        }
                    }
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_CORREO_INSPECCIONADO = l_Email_Inspeccionado;

                    List<string> l_Correo_Envio = new List<string>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var item in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSP_MEDICO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSP_MEDICO();
                            o_Firma_Inspeccionado.CORREO = item;
                            l_Correo_Envio.Add(o_Firma_Inspeccionado.CORREO);
                        }
                    }
                    
                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA)
                    {

                        foreach (DataRow dr in ds.Tables[10].Rows)
                        {

                            o_Inspeccion_Lista.XID_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_INSPECCION_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                            o_Inspeccion_Lista.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                            o_Inspeccion_Lista.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                            o_Inspeccion_Lista.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));
                            o_Inspeccion_Lista.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Inspeccion_Lista.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Inspeccion_Lista.NUMERO_OI = DataUtil.ObjectToIntTryParse(dr["NUMERO_OI"]);
                            
                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR_DS)
                            {
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);                                    
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);                                    
                                    break;
                                /*case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;*/
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }
                        

                        //INSPECCIONADO
                        if (o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO.Count > 0)
                        {
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.XID_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].XID_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.NOMBRE_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].NOMBRE_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.APELLIDO_PATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].APELLIDO_PATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.APELLIDO_MATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].APELLIDO_MATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.DESC_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].DESC_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.DESC_CARGO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].DESC_CARGO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.NUMERO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].NUMERO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.NUMERO_TELEFONO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].NUMERO_TELEFONO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.OBSERVACION_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].OBSERVACION_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.FLG_FIRMO_INSPECCION = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].FLG_FIRMO_INSPECCION;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_Inspeccionado_Id = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].l_Inspeccionado_Id;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSP_MEDICO.l_Correo_Idx = l_Correo_Envio;
                        }

                    }

                    cn.Close();

                    return o_Inspeccion_Lista;
                }
            }
        }

        public T_GENM_INSPECCION_MEDICO prd_get_datos_inspeccion(T_GENM_INSPECCION_MEDICO o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_datos_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Programacion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_InspeccionLista.XID_PROGRAMACION_MEDICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Valida_Oficio", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Cant_Discrepancia", OracleDbType.Int32, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Programacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_MEDICO o_Inspeccion_Lista = new T_GENM_INSPECCION_MEDICO();

                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_OFICIO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_HAB_DISCREPANCIA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PROGRAMACION_MEDICO o_Actividad = new T_GENM_PROGRAMACION_MEDICO();
                        o_Actividad.ID_PROGRAMACION_MEDICO = Convert.ToInt32(dr["ID_PROGRAMACION_MEDICO"]);
                        o_Actividad.XID_PROGRAMACION_MEDICO = CShrapEncryption.EncryptString(dr["ID_PROGRAMACION_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PLAN_MEDICO = Convert.ToInt32(dr["ID_PLAN_MEDICO"]);
                        o_Actividad.XID_PLAN_MEDICO = CShrapEncryption.EncryptString(dr["ID_PLAN_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.DESC_TIPO_INSPECCION_MEDICO = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Actividad.NOMBRE_MEDICO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_Actividad.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_TIPO_INSPECCION_MEDICO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION_MEDICO"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR"]);
                        o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DISTRITO = DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]);
                        o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO = o_Actividad;
                    }
                    
                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Lista.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Inspeccion_Lista.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Lista.T_GENM_DEPARTAMENTO = Departamentos;
                                        
                    List<T_GENM_PROVINCIA> Provincia = new List<T_GENM_PROVINCIA>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;

                    o_Inspeccion_Lista.FLG_SATISFACTORIA = true;

                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA)
                    {

                        foreach (DataRow dr in ds.Tables[7].Rows)
                        {

                            o_Inspeccion_Lista.XID_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_INSPECCION_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                            o_Inspeccion_Lista.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                            o_Inspeccion_Lista.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));
                            
                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR_DS)
                            {
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    break;
                                /*case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;*/
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }


                    }else
                    {
                        o_Inspeccion_Lista.ID_TIPO_LUGAR_DS = o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO.ID_TIPO_LUGAR_DS;
                        

                        switch (o_Inspeccion_Lista.ID_TIPO_LUGAR_DS)
                        {
                            case 883: //Aerodromo
                                o_Inspeccion_Lista.ID_AERODROMO_INICIO = o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO.ID_LUGAR;
                                break;                            
                            case 902:
                                
                                o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO.XID_DISTRITO.Substring(0, 2), VariablesWeb.AuthKey);
                                o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO.XID_DISTRITO.Substring(0, 4), VariablesWeb.AuthKey);
                                o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO.XID_DISTRITO, VariablesWeb.AuthKey);
                                break;
                        }

                    }

                    cn.Close();

                    return o_Inspeccion_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_inspeccion(T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_inserta_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Medico", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Programacion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_PROGRAMACION_MEDICO;
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_PLAN_MEDICO;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Tipo_Lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_T_GENM_INSPECCION_MEDICO.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_MEDICO.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Flg_Satisfactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_INSPECCION_MEDICO.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.FEC_REG;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_actualiza_inspeccion(T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_actualiza_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_INSPECCION_MEDICO;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Tipo_Lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_T_GENM_INSPECCION_MEDICO.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_MEDICO.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Flg_Satisfactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_INSPECCION_MEDICO.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public T_GENM_INSPECCION_MEDICO prd_detalle_inspeccion(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_detalle_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_MEDICO obj_Genm_Inspeccion = null;
                    


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Inspeccion = new T_GENM_INSPECCION_MEDICO();
                        
                        
                        obj_Genm_Inspeccion.XID_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_INSPECCION_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.FECHA_INSP = DateTime.Parse(dr["FECHA_INSPECCION"].ToString().Trim());
                        obj_Genm_Inspeccion.XID_OFICIO_MEDICO = DataUtil.ObjectToStringTryParse(dr["ID_OFICIO_MEDICO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_OFICIO_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    cn.Close();
                    return obj_Genm_Inspeccion;
                }
            }
        }

        public T_GENM_INSPECCION_MEDICO prd_get_datos_inspeccion_np(T_GENM_INSPECCION_MEDICO o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_datos_inspeccion_np", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.XID_INSPECCION_MEDICO.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_InspeccionLista.XID_INSPECCION_MEDICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Valida_Oficio", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Cant_Discrepancia", OracleDbType.Int32, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_MEDICO o_Inspeccion_Lista = new T_GENM_INSPECCION_MEDICO();

                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_OFICIO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_HAB_DISCREPANCIA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim()));

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }
                    o_Inspeccion_Lista.l_T_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Lista.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Lista.T_GENM_DEPARTAMENTO = Departamentos;

                    List<T_GENM_PROVINCIA> Provincia = new List<T_GENM_PROVINCIA>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;

                    List<T_GENM_PERSONA_NATURAL> l_Persona = new List<T_GENM_PERSONA_NATURAL>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Persona.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Persona.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_MEDICO"]);
                        l_Persona.Add(o_Persona);
                    }
                    o_Inspeccion_Lista.l_T_GENM_PERSONA_NATURAL = l_Persona;

                    o_Inspeccion_Lista.FLG_SATISFACTORIA = true;

                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA)
                    {

                        foreach (DataRow dr in ds.Tables[7].Rows)
                        {

                            o_Inspeccion_Lista.XID_INSPECCION_MEDICO = CShrapEncryption.EncryptString(dr["ID_INSPECCION_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                            o_Inspeccion_Lista.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                            o_Inspeccion_Lista.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));

                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR_DS)
                            {
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    break;
                                /*case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;*/
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }


                    }
                    /*else
                    {
                        o_Inspeccion_Lista.ID_TIPO_LUGAR_DS = o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO.ID_TIPO_LUGAR_DS;


                        switch (o_Inspeccion_Lista.ID_TIPO_LUGAR_DS)
                        {
                            case 883: //Aerodromo
                                o_Inspeccion_Lista.ID_AERODROMO_INICIO = o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO.ID_LUGAR;
                                break;
                            case 902:
                                o_Inspeccion_Lista.XDEPARTAMENTO = o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO.XID_DISTRITO.Substring(0, 2);
                                o_Inspeccion_Lista.XPROVINCIA = o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO.XID_DISTRITO.Substring(0, 4);
                                o_Inspeccion_Lista.XDISTRITO = o_Inspeccion_Lista.o_T_GENM_PROGRAMACION_MEDICO.XID_DISTRITO;
                                break;
                        }

                    }*/

                    cn.Close();

                    return o_Inspeccion_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_insp_no_prog(T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_inserta_insp_no_prog", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Medico", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_MES;
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.DESC_ANO;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_TIPO_INSPECCION_MEDICO;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Tipo_Lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_T_GENM_INSPECCION_MEDICO.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_MEDICO.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Flg_Satisfactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_INSPECCION_MEDICO.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_update_insp_no_prog(T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_update_insp_no_prog", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XID_INSPECCION_MEDICO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_TIPO_INSPECCION_MEDICO;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Tipo_Lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_T_GENM_INSPECCION_MEDICO.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_MEDICO.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Flg_Satisfactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_INSPECCION_MEDICO.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_INSPECCION_MEDICO.FEC_REG;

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
        public bool prd_get_inspeccion_levantada(string In_Id_Programacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_inspeccion_levantada", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Programacion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Id_Programacion.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Var_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    bool aleatorio = Convert.ToBoolean(DataUtil.ObjectToInt32(cmd.Parameters[1].Value.ToString().Trim()));

                    cn.Close();
                    return aleatorio;

                }
            }
        }

    }
}
