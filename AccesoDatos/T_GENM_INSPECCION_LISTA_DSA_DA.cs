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
    public class T_GENM_INSPECCION_LISTA_DSA_DA : BaseConexion
    {
        public T_GENM_INSPECCION_LISTA_DSA prd_get_datos_lista_verifica(T_GENM_INSPECCION_LISTA_DSA o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_datos_lista_verifica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_InspeccionLista.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Disabled", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave_Insp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Unidad_Medida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Aprobacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Calificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Asociadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido_List", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma_Inspec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Busqueda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Orientacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Cumplimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_LISTA_DSA o_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();

                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();
                    

                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_HAB_DISCREPANCIA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"].ToString());
                        o_Actividad.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ABREVIATURA_GIRO = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA_GIRO"]);
                        o_Actividad.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        o_Actividad.ID_INSPECCION_BASE = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_BASE"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR"]);
                        o_Actividad.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_Lista.o_T_GEND_ACTIVIDAD_DS = o_Actividad;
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
                        o_GENM_CONTENIDO_LISTA_DSA.XID_ITEM_INSP_LISTA_DSA = DataUtil.ObjectToStringTryParse(dr["ID_ITEM_INSP_LISTA_DSA"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_ITEM_INSP_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RAP_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_GENM_CONTENIDO_LISTA_DSA.XID_TIPO_SUSTENTO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SUSTENTO"]), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_AYUDA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AYUDA"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.OBS_LOGRO = DataUtil.ObjectToStringTryParse(dr["OBS_LOGRO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_PRESENTE = DataUtil.ObjectToStringTryParse(dr["P_PRESENTE"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_ADECUADO = DataUtil.ObjectToStringTryParse(dr["P_ADECUADO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_OPERATIVO = DataUtil.ObjectToStringTryParse(dr["P_OPERATIVO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_EFICAZ = DataUtil.ObjectToStringTryParse(dr["P_EFICAZ"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_NINGUNO = DataUtil.ObjectToStringTryParse(dr["P_NINGUNO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PESO = DataUtil.ObjectToStringTryParse(dr["PESO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PUNTOS = DataUtil.ObjectToStringTryParse(dr["PUNTOS"]);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_ORIENTACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ORIENTACION"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.ID_TIPO_CUMPLIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CUMPLIMIENTO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.CANTIDAD_ARCHIVOS = DataUtil.ObjectToIntTryParse(dr["CANTIDAD_ARCHIVOS"]);
                        l_GENM_CONTENIDO_LISTA_DSA.Add(o_GENM_CONTENIDO_LISTA_DSA);
                    }

                    o_Inspeccion_Lista.l_T_GENM_CONTENIDO_LISTA_DSA = l_GENM_CONTENIDO_LISTA_DSA;


                    List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        o_Aeronave.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Inspeccion_Lista.T_GENM_AERONAVE_PA = Aeronave;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Lista.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Inspeccion_Lista.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Lista.T_GENM_DEPARTAMENTO = Departamentos;

                    List<T_GENM_PAIS> Pais = new List<T_GENM_PAIS>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PAIS o_Pais = new T_GENM_PAIS();
                        o_Pais.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Pais.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Pais.Add(o_Pais);
                    }
                    o_Inspeccion_Lista.T_GENM_PAIS = Pais;

                    List<T_MAE_TIPO_LICENCIA> Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LICENCIA = Tipo_Licencia;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();                        
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);                    
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    List<T_GENM_CARGO> Cargo = new List<T_GENM_CARGO>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_GENM_CARGO o_Cargo = new T_GENM_CARGO();
                        o_Cargo.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Cargo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Cargo.Add(o_Cargo);
                    }
                    o_Inspeccion_Lista.T_GENM_CARGO = Cargo;

                    List<T_MAE_RESULTADO_LISTA_DSA> Resultado = new List<T_MAE_RESULTADO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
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
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;

                    List<T_GENM_CIUDAD> Ciudad = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Ciudad.Add(o_TGENM_CIUDAD);
                    }
                    o_Inspeccion_Lista.T_GENM_CIUDAD = Ciudad;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaComb = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaComb.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = UnidadMedidaComb;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaPeso = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaPeso.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = UnidadMedidaPeso;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaTemp = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaTemp.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = UnidadMedidaTemp;

                    List<T_MAE_TIPO_APROBACION> TipoAprobacion = new List<T_MAE_TIPO_APROBACION>();
                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_MAE_TIPO_APROBACION o_TMAE_TIPO_APROBACION = new T_MAE_TIPO_APROBACION();
                        o_TMAE_TIPO_APROBACION.ID_TIPO_APROBACION = Convert.ToInt32(dr["ID_TIPO_APROBACION"]);
                        o_TMAE_TIPO_APROBACION.XID_TIPO_APROBACION = CShrapEncryption.EncryptString(dr["ID_TIPO_APROBACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_APROBACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoAprobacion.Add(o_TMAE_TIPO_APROBACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_APROBACION = TipoAprobacion;

                    List<T_MAE_TIPO_CALIFICACION> TipoCalificacion = new List<T_MAE_TIPO_CALIFICACION>();
                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_MAE_TIPO_CALIFICACION o_TMAE_TIPO_CALIFICACION = new T_MAE_TIPO_CALIFICACION();
                        o_TMAE_TIPO_CALIFICACION.ID_TIPO_CALIFICACION = Convert.ToInt32(dr["ID_TIPO_CALIFICACION"]);
                        o_TMAE_TIPO_CALIFICACION.XID_TIPO_CALIFICACION = CShrapEncryption.EncryptString(dr["ID_TIPO_CALIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_CALIFICACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoCalificacion.Add(o_TMAE_TIPO_CALIFICACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_CALIFICACION = TipoCalificacion;

                    List<T_GENM_INSPECTOR> Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[21].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR_USUARIO = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        Inspector.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR = Inspector;

                    List<T_GENM_INSPECTOR> Inspector_Base = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[22].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO_INSPECTOR= dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_TGENM_INSPECTOR.COORDINACION_TECNICA = dr["DESC_CT"].ToString().Trim();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        Inspector_Base.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR_BASE = Inspector_Base;

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> Modelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[23].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_PA"]);
                        o_TGENM_MODELO.DESCRIPCION = dr["DESC_MODELO"].ToString().Trim();
                        Modelo.Add(o_TGENM_MODELO);
                    }
                    o_Inspeccion_Lista.T_MAE_MODELO_TIPO_AERONAVE_PA = Modelo;

                    List<int> l_Modelo_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[24].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_TIPO_AERONAVE"]);
                        l_Modelo_Lista.Add(o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA);
                    }

                    List<T_GEND_LISTA_ASOCIADA_DSA> ListaAsociada = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                    foreach (DataRow dr in ds.Tables[25].Rows)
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
                    foreach (DataRow dr in ds.Tables[26].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Lista_Datos = new T_GENM_DATOS_LISTA_DSA();
                        o_Lista_Datos.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Lista_Datos.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_Datos.DIVNOMBRE = dr["DIVNOMBRE"].ToString();
                        o_Lista_Datos.CODNOMBRE = dr["CODNOMBRE"].ToString();
                        ListaDatos.Add(o_Lista_Datos);
                    }
                    o_Inspeccion_Lista.l_T_GENM_DATOS_LISTA_DSA = ListaDatos;

                    List<T_GEND_DET_CONTENEDOR_DSA> Detalle_Contenedor = new List<T_GEND_DET_CONTENEDOR_DSA>();
                    foreach (DataRow dr in ds.Tables[27].Rows)
                    {
                        T_GEND_DET_CONTENEDOR_DSA o_Det_Contenedor = new T_GEND_DET_CONTENEDOR_DSA();
                        o_Det_Contenedor.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Det_Contenedor.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Det_Contenedor.ID_DETALLE_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DETALLE_CONTENEDOR_DSA"]);
                        Detalle_Contenedor.Add(o_Det_Contenedor);
                    }
                    o_Inspeccion_Lista.l_T_GEND_DET_CONTENEDOR_DSA = Detalle_Contenedor;
                                        
                    List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_Contenido_Lista = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                    foreach(DataRow dr in ds.Tables[28].Rows)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_Lista = new T_GEND_ITEM_LIST_CONTENEDOR();
                        o_Item_Lista.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Item_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        l_Item_Contenido_Lista.Add(o_Item_Lista);
                    }
                    o_Inspeccion_Lista.l_T_GEND_ITEM_LIST_CONTENEDOR = l_Item_Contenido_Lista;

                    List<T_GEND_FIRMA_INSP_LISTA_DSA> l_Firma_Lista = new List<T_GEND_FIRMA_INSP_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[29].Rows)
                    {
                        T_GEND_FIRMA_INSP_LISTA_DSA o_firma_Lista = new T_GEND_FIRMA_INSP_LISTA_DSA();
                        o_firma_Lista.ID_FIRMA_INSP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSP_LISTA_DSA"]);
                        o_firma_Lista.FIRMA = (byte[])dr["FIRMA"];
                        l_Firma_Lista.Add(o_firma_Lista);
                    }
                    o_Inspeccion_Lista.l_GEND_FIRMA_INSP_LISTA_DSA = l_Firma_Lista;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Firma_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    foreach (DataRow dr in ds.Tables[30].Rows)
                    {
                        T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                        o_Firma_Inspeccionado.ID_FIRMA_INSPECCIONADO = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSPECCIONADO"]);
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
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_Firma_Inspeccionado;

                    List<T_MAE_BUSQUEDA_LV> l_Busqueda = new List<T_MAE_BUSQUEDA_LV>();
                    foreach (DataRow dr in ds.Tables[31].Rows)
                    {
                        T_MAE_BUSQUEDA_LV o_Busqueda = new T_MAE_BUSQUEDA_LV();
                        o_Busqueda.ID_BUSQUEDA_LV = Convert.ToInt32(dr["ID_BUSQUEDA_LV"]);
                        o_Busqueda.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Busqueda.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Busqueda.Add(o_Busqueda);
                    }
                    o_Inspeccion_Lista.l_T_MAE_BUSQUEDA_LV = l_Busqueda;

                    List<T_GENM_ORIENTACION_LV> l_Orientacion = new List<T_GENM_ORIENTACION_LV>();
                    foreach (DataRow dr in ds.Tables[32].Rows)
                    {
                        T_GENM_ORIENTACION_LV o_Orientacion = new T_GENM_ORIENTACION_LV();
                        o_Orientacion.ID_ORIENTACION_LV = Convert.ToInt32(dr["ID_ORIENTACION_LV"]);
                        o_Orientacion.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Orientacion.ID_RESULTADO_LISTA_DSA = Convert.ToInt32(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_Orientacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Orientacion.Add(o_Orientacion);
                    }
                    o_Inspeccion_Lista.l_T_GENM_ORIENTACION_LV = l_Orientacion;

                    List<T_MAE_TIPO_CUMPLIMIENTO> l_Tipo_Cumplimiento = new List<T_MAE_TIPO_CUMPLIMIENTO>();
                    foreach (DataRow dr in ds.Tables[33].Rows)
                    {
                        T_MAE_TIPO_CUMPLIMIENTO o_Tipo_Cumplimiento = new T_MAE_TIPO_CUMPLIMIENTO();
                        o_Tipo_Cumplimiento.ID_TIPO_CUMPLIMIENTO = Convert.ToInt32(dr["ID_TIPO_CUMPLIMIENTO"]);
                        o_Tipo_Cumplimiento.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Cumplimiento.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Tipo_Cumplimiento.Add(o_Tipo_Cumplimiento);
                    }
                    o_Inspeccion_Lista.l_T_MAE_TIPO_CUMPLIMIENTO = l_Tipo_Cumplimiento;
                                      

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Email_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var obj in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = obj;
                            l_Email_Inspeccionado.Add(o_Firma_Inspeccionado);
                        }
                    }                    
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_CORREO_INSPECCIONADO = l_Email_Inspeccionado;

                    List<string> l_Correo_Envio = new List<string>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var item in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = item;
                            l_Correo_Envio.Add(o_Firma_Inspeccionado.CORREO);
                        }
                    }
                    
                    //List<T_GEND_FIRMA_INSPECCIONADO> l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_T_GEND_FIRMA_INSPECCIONADO;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = o_Firma_Inspeccionado;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();

                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA) {

                        foreach (DataRow dr in ds.Tables[12].Rows)
                        {
                            
                            o_Inspeccion_Lista.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR"]);
                            o_Inspeccion_Lista.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                            o_Inspeccion_Lista.ID_TIPO_APROBACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_APROBACION"]);
                            o_Inspeccion_Lista.ID_TIPO_CALIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CALIFICACION"]);
                            o_Inspeccion_Lista.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR_REGISTRA"]);
                            o_Inspeccion_Lista.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_INSPECCION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));
                            o_Inspeccion_Lista.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Inspeccion_Lista.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Inspeccion_Lista.NUMERO_OI = DataUtil.ObjectToIntTryParse(dr["NUMERO_OI"]);
                            o_Inspeccion_Lista.ID_MODELOS = l_Modelo_Lista;                            

                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR)
                            { 
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_AERODROMO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_HELIPUERTO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }

                        
                        foreach(DataRow dr in ds.Tables[13].Rows)
                        {
                            //T_GENM_INSPECCION_AERONAVE o_Inspeccion_Aeronave = new T_GENM_INSPECCION_AERONAVE();
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_INSPECCION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);             
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(dr["HORA_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(dr["MINUTO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(dr["HORA_SALIDA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(dr["HORA_LLEGADA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.DateToStrDMY(dr["FECHA_CERTIFICADO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = DataUtil.ObjectToDecimal(dr["COMBUSTIBLE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_COMBUSTIBLE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = DataUtil.ObjectToDecimal(dr["PESO_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_PESO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = DataUtil.ObjectToDecimal(dr["TEMPERATURA_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_DESPEGUE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_AERONAVE"]);
                            //o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = o_Inspeccion_Aeronave;
                        }

                        //INSPECCIONADO
                        if (o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count > 0)
                        {
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].XID_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NOMBRE_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_PATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_MATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_CARGO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_TELEFONO;
                            //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].CORREO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].OBSERVACION_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FLG_FIRMO_INSPECCION;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Inspeccionado_Id = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].l_Inspeccionado_Id;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Correo_Idx = l_Correo_Envio;
                        }
                    
                    }

                    cn.Close();

                    return o_Inspeccion_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_list_verifica(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_insertar_list_verifica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Id_Inspeccion_Lista", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Aeronave", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();                    
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);                    
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();
                    
                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);
                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Latitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                    cmd.Parameters.Add("In_Longitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                    cmd.Parameters.Add("In_Latitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                    cmd.Parameters.Add("In_Longitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;

                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Lista", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Aeronave", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_actualiza_list_verifica(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_actualiza_list_verifica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;                    
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Inspeccion_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();                    
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);                    
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();

                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);

                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;
                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    //result.Add("XID_INSPECCION_LISTA", CShrapEncryption.EncryptString(cmd.Parameters[2].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;


                }
            }

        }

        public List<T_GENM_INSPECCION_LISTA_DSA> prd_get_lista_dsa_x_rpt(string In_Inspeccion_Lista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_lista_dsa_x_rpt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Inspeccion_Lista.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECCION_LISTA_DSA> l_Genm_Inspeccion_Lista = new List<T_GENM_INSPECCION_LISTA_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION_LISTA_DSA o_Genm_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();
                        o_Genm_Inspeccion_Lista.XID_LISTA_VERIFICACION_DSA = CShrapEncryption.EncryptString(dr["ID_LISTA_VERIFICACION_DSA"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_Genm_Inspeccion_Lista.Add(o_Genm_Inspeccion_Lista);
                    }

                    cn.Close();
                    return l_Genm_Inspeccion_Lista;
                }
            }
        }

        public T_GENM_INSPECCION_LISTA_DSA prd_get_list_ver_no_prog(T_GENM_INSPECCION_LISTA_DSA o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_list_ver_no_prog", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Disabled", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_INSPECCION_LISTA_DSA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_MES;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.DESC_ANIO_PV;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_CIUDAD;
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_DIRECCION_COORDINACION;                    
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave_Insp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Unidad_Medida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Aprobacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Calificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Asociadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido_List", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma_Inspec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_LISTA_DSA o_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();

                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();


                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_HAB_DISCREPANCIA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        //o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        //o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"].ToString());
                        o_Actividad.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString());
                        o_Actividad.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ABREVIATURA_GIRO = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA_GIRO"]);
                        o_Actividad.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        o_Actividad.ID_INSPECCION_BASE = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_BASE"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                        //o_Actividad.ID_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR"]);
                        o_Actividad.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Actividad.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Actividad.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]);
                        o_Actividad.ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]);
                        o_Actividad.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_Lista.o_T_GEND_ACTIVIDAD_DS = o_Actividad;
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
                        o_GENM_CONTENIDO_LISTA_DSA.XID_ITEM_INSP_LISTA_DSA = DataUtil.ObjectToStringTryParse(dr["ID_ITEM_INSP_LISTA_DSA"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_ITEM_INSP_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RAP_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_GENM_CONTENIDO_LISTA_DSA.XID_TIPO_SUSTENTO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SUSTENTO"]), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_AYUDA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AYUDA"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.OBS_LOGRO = DataUtil.ObjectToStringTryParse(dr["OBS_LOGRO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_PRESENTE = DataUtil.ObjectToStringTryParse(dr["P_PRESENTE"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_ADECUADO = DataUtil.ObjectToStringTryParse(dr["P_ADECUADO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_OPERATIVO = DataUtil.ObjectToStringTryParse(dr["P_OPERATIVO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_EFICAZ = DataUtil.ObjectToStringTryParse(dr["P_EFICAZ"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_NINGUNO = DataUtil.ObjectToStringTryParse(dr["P_NINGUNO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PESO = DataUtil.ObjectToStringTryParse(dr["PESO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PUNTOS = DataUtil.ObjectToStringTryParse(dr["PUNTOS"]);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_ORIENTACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ORIENTACION"].ToString()));

                        l_GENM_CONTENIDO_LISTA_DSA.Add(o_GENM_CONTENIDO_LISTA_DSA);
                    }

                    o_Inspeccion_Lista.l_T_GENM_CONTENIDO_LISTA_DSA = l_GENM_CONTENIDO_LISTA_DSA;


                    List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        o_Aeronave.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Inspeccion_Lista.T_GENM_AERONAVE_PA = Aeronave;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Lista.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Inspeccion_Lista.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Lista.T_GENM_DEPARTAMENTO = Departamentos;

                    List<T_GENM_PAIS> Pais = new List<T_GENM_PAIS>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PAIS o_Pais = new T_GENM_PAIS();
                        o_Pais.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Pais.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Pais.Add(o_Pais);
                    }
                    o_Inspeccion_Lista.T_GENM_PAIS = Pais;

                    List<T_MAE_TIPO_LICENCIA> Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LICENCIA = Tipo_Licencia;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    List<T_GENM_CARGO> Cargo = new List<T_GENM_CARGO>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_GENM_CARGO o_Cargo = new T_GENM_CARGO();
                        o_Cargo.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Cargo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Cargo.Add(o_Cargo);
                    }
                    o_Inspeccion_Lista.T_GENM_CARGO = Cargo;

                    List<T_MAE_RESULTADO_LISTA_DSA> Resultado = new List<T_MAE_RESULTADO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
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
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;

                    List<T_GENM_CIUDAD> Ciudad = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Ciudad.Add(o_TGENM_CIUDAD);
                    }
                    o_Inspeccion_Lista.T_GENM_CIUDAD = Ciudad;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaComb = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaComb.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = UnidadMedidaComb;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaPeso = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaPeso.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = UnidadMedidaPeso;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaTemp = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaTemp.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = UnidadMedidaTemp;

                    List<T_MAE_TIPO_APROBACION> TipoAprobacion = new List<T_MAE_TIPO_APROBACION>();
                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_MAE_TIPO_APROBACION o_TMAE_TIPO_APROBACION = new T_MAE_TIPO_APROBACION();
                        o_TMAE_TIPO_APROBACION.ID_TIPO_APROBACION = Convert.ToInt32(dr["ID_TIPO_APROBACION"]);
                        o_TMAE_TIPO_APROBACION.XID_TIPO_APROBACION = CShrapEncryption.EncryptString(dr["ID_TIPO_APROBACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_APROBACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoAprobacion.Add(o_TMAE_TIPO_APROBACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_APROBACION = TipoAprobacion;

                    List<T_MAE_TIPO_CALIFICACION> TipoCalificacion = new List<T_MAE_TIPO_CALIFICACION>();
                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_MAE_TIPO_CALIFICACION o_TMAE_TIPO_CALIFICACION = new T_MAE_TIPO_CALIFICACION();
                        o_TMAE_TIPO_CALIFICACION.ID_TIPO_CALIFICACION = Convert.ToInt32(dr["ID_TIPO_CALIFICACION"]);
                        o_TMAE_TIPO_CALIFICACION.XID_TIPO_CALIFICACION = CShrapEncryption.EncryptString(dr["ID_TIPO_CALIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_CALIFICACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoCalificacion.Add(o_TMAE_TIPO_CALIFICACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_CALIFICACION = TipoCalificacion;

                    List<T_GENM_INSPECTOR> Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[21].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR_USUARIO = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        Inspector.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR = Inspector;

                    List<T_GENM_INSPECTOR> Inspector_Base = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[22].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_TGENM_INSPECTOR.COORDINACION_TECNICA = dr["DESC_CT"].ToString().Trim();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        Inspector_Base.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR_BASE = Inspector_Base;

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> Modelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[23].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_PA"]);
                        o_TGENM_MODELO.DESCRIPCION = dr["DESC_MODELO"].ToString().Trim();
                        Modelo.Add(o_TGENM_MODELO);
                    }
                    o_Inspeccion_Lista.T_MAE_MODELO_TIPO_AERONAVE_PA = Modelo;

                    List<int> l_Modelo_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[24].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_TIPO_AERONAVE"]);
                        l_Modelo_Lista.Add(o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA);
                    }

                    List<T_GEND_LISTA_ASOCIADA_DSA> ListaAsociada = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                    foreach (DataRow dr in ds.Tables[25].Rows)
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
                    foreach (DataRow dr in ds.Tables[26].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Lista_Datos = new T_GENM_DATOS_LISTA_DSA();
                        o_Lista_Datos.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Lista_Datos.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_Datos.DIVNOMBRE = dr["DIVNOMBRE"].ToString();
                        o_Lista_Datos.CODNOMBRE = dr["CODNOMBRE"].ToString();
                        ListaDatos.Add(o_Lista_Datos);
                    }
                    o_Inspeccion_Lista.l_T_GENM_DATOS_LISTA_DSA = ListaDatos;

                    List<T_GEND_DET_CONTENEDOR_DSA> Detalle_Contenedor = new List<T_GEND_DET_CONTENEDOR_DSA>();
                    foreach (DataRow dr in ds.Tables[27].Rows)
                    {
                        T_GEND_DET_CONTENEDOR_DSA o_Det_Contenedor = new T_GEND_DET_CONTENEDOR_DSA();
                        o_Det_Contenedor.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Det_Contenedor.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Det_Contenedor.ID_DETALLE_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DETALLE_CONTENEDOR_DSA"]);
                        Detalle_Contenedor.Add(o_Det_Contenedor);
                    }
                    o_Inspeccion_Lista.l_T_GEND_DET_CONTENEDOR_DSA = Detalle_Contenedor;

                    List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_Contenido_Lista = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                    foreach (DataRow dr in ds.Tables[28].Rows)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_Lista = new T_GEND_ITEM_LIST_CONTENEDOR();
                        o_Item_Lista.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Item_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        l_Item_Contenido_Lista.Add(o_Item_Lista);
                    }
                    o_Inspeccion_Lista.l_T_GEND_ITEM_LIST_CONTENEDOR = l_Item_Contenido_Lista;

                    List<T_GEND_FIRMA_INSP_LISTA_DSA> l_Firma_Lista = new List<T_GEND_FIRMA_INSP_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[29].Rows)
                    {
                        T_GEND_FIRMA_INSP_LISTA_DSA o_firma_Lista = new T_GEND_FIRMA_INSP_LISTA_DSA();
                        o_firma_Lista.ID_FIRMA_INSP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSP_LISTA_DSA"]);
                        o_firma_Lista.FIRMA = (byte[])dr["FIRMA"];
                        l_Firma_Lista.Add(o_firma_Lista);
                    }
                    o_Inspeccion_Lista.l_GEND_FIRMA_INSP_LISTA_DSA = l_Firma_Lista;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Firma_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    foreach (DataRow dr in ds.Tables[30].Rows)
                    {
                        T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                        o_Firma_Inspeccionado.ID_FIRMA_INSPECCIONADO = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSPECCIONADO"]);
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
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_Firma_Inspeccionado;


                    List<T_GEND_FIRMA_INSPECCIONADO> l_Email_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var obj in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = obj;
                            l_Email_Inspeccionado.Add(o_Firma_Inspeccionado);
                        }
                    }
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_CORREO_INSPECCIONADO = l_Email_Inspeccionado;

                    List<string> l_Correo_Envio = new List<string>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var item in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = item;
                            l_Correo_Envio.Add(o_Firma_Inspeccionado.CORREO);
                        }
                    }

                    //List<T_GEND_FIRMA_INSPECCIONADO> l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_T_GEND_FIRMA_INSPECCIONADO;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = o_Firma_Inspeccionado;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();

                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA)
                    {

                        foreach (DataRow dr in ds.Tables[12].Rows)
                        {

                            o_Inspeccion_Lista.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR"]);
                            o_Inspeccion_Lista.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                            o_Inspeccion_Lista.ID_TIPO_APROBACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_APROBACION"]);
                            o_Inspeccion_Lista.ID_TIPO_CALIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CALIFICACION"]);
                            o_Inspeccion_Lista.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR_REGISTRA"]);
                            o_Inspeccion_Lista.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_INSPECCION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));
                            o_Inspeccion_Lista.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Inspeccion_Lista.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Inspeccion_Lista.NUMERO_OI = DataUtil.ObjectToIntTryParse(dr["NUMERO_OI"]);
                            o_Inspeccion_Lista.ID_MODELOS = l_Modelo_Lista;

                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR)
                            {
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_AERODROMO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_HELIPUERTO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }


                        foreach (DataRow dr in ds.Tables[13].Rows)
                        {
                            //T_GENM_INSPECCION_AERONAVE o_Inspeccion_Aeronave = new T_GENM_INSPECCION_AERONAVE();
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_INSPECCION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(dr["HORA_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(dr["MINUTO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(dr["HORA_SALIDA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(dr["HORA_LLEGADA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.DateToStrDMY(dr["FECHA_CERTIFICADO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = DataUtil.ObjectToDecimal(dr["COMBUSTIBLE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_COMBUSTIBLE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = DataUtil.ObjectToDecimal(dr["PESO_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_PESO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = DataUtil.ObjectToDecimal(dr["TEMPERATURA_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_DESPEGUE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_AERONAVE"]);
                            //o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = o_Inspeccion_Aeronave;
                        }

                        //INSPECCIONADO
                        if (o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count > 0)
                        {
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].XID_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NOMBRE_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_PATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_MATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_CARGO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_TELEFONO;
                            //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].CORREO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].OBSERVACION_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FLG_FIRMO_INSPECCION;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Inspeccionado_Id = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].l_Inspeccionado_Id;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Correo_Idx = l_Correo_Envio;
                        }

                    }

                    cn.Close();

                    return o_Inspeccion_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_list_veri_no_prog(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_list_veri_no_prog", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Lista", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Aeronave", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA;
                    /*nuevo*/
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_CIUDAD;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_ANIO_PV;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Direc_Coordi", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_MES;                    
                    //
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    //cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();

                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);
                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Latitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                    cmd.Parameters.Add("In_Longitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                    cmd.Parameters.Add("In_Latitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                    cmd.Parameters.Add("In_Longitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;

                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Lista", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Aeronave", cmd.Parameters[4].Value.ToString().Trim());
                    result.Add("Id_Actividad", cmd.Parameters[5].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public T_GENM_INSPECCION_LISTA_DSA prd_rpt_inspeccion_lista_dsa(int In_Anio, string In_CT, string In_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_rpt_inspeccion_lista_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = In_Anio;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_CT.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Inspector);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor_Programada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes_Programada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_LISTA_DSA o_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_GENM_PLAN_VIGI_ANUAL_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS o_Plan_Vigi = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        o_Plan_Vigi.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Plan_Vigi.ID_ACTIVIDAD_PLANIFICADO = DataUtil.ObjectToIntTryParse(dr["ID_ACTIVIDAD_DS"]);
                        o_Plan_Vigi.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Plan_Vigi.DESCRIPCION_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Plan_Vigi.DESCRIPCION_GIRO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_GIRO"]);                        
                        o_Plan_Vigi.DESCRIPCION_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]);
                        o_Plan_Vigi.DESCRIPCION_HELIPUERTO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]);
                        o_Plan_Vigi.DESCRIPCION_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DES_CIUDAD"]);
                        o_Plan_Vigi.DESCRIPCION_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        o_Plan_Vigi.DESCRIPCION_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Plan_Vigi.DESC_FECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        o_Plan_Vigi.NUMERO_OI = DataUtil.ObjectToIntTryParse(dr["NUMERO_OI"]);
                        o_Plan_Vigi.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Plan_Vigi.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Plan_Vigi.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Plan_Vigi.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]);
                        o_Plan_Vigi.OACI_AERODROMO = DataUtil.ObjectToStringTryParse(dr["OACI_AERODROMO"]);
                        o_Plan_Vigi.OACI_HELIPUERTO = DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]);
                        o_Plan_Vigi.URL_VALIDACION = DataUtil.ObjectToIntTryParse(dr["URLS"]);
                        l_GENM_PLAN_VIGI_ANUAL_DS.Add(o_Plan_Vigi);
                    }
                    o_Inspeccion_Lista.l_T_GENM_PLAN_VIGI_ANUAL_DS = l_GENM_PLAN_VIGI_ANUAL_DS;

                    List<T_MAE_MES> l_Mes = new List<T_MAE_MES>();
                    foreach(DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Mes.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        l_Mes.Add(o_Mes);
                    }
                    o_Inspeccion_Lista.l_T_MAE_MES = l_Mes;

                    List<T_GEND_ACTIVIDAD_DS> l_GEND_ACTIVIDAD_DS = new List<T_GEND_ACTIVIDAD_DS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.ID_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_ACTIVIDAD_DS"]);                        
                        o_Actividad.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Actividad.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Actividad.DESC_GIRO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_GIRO"]);
                        o_Actividad.DESC_AERODROMO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]);
                        o_Actividad.DESC_HELIPUERTO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]);
                        o_Actividad.DESC_CIUDAD = DataUtil.ObjectToStringTryParse(dr["DES_CIUDAD"]);
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Actividad.XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        o_Actividad.XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Actividad.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]);
                        o_Actividad.OACI_AERODROMO = DataUtil.ObjectToStringTryParse(dr["OACI_AERODROMO"]);
                        o_Actividad.OACI_HELIPUERTO = DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]);
                        o_Actividad.DESC_ANO = DataUtil.ObjectToStringTryParse(dr["DESC_ANIO"]);
                        o_Actividad.FLG_HABILITADO = DataUtil.ObjectToStringTryParse(dr["FLG_HABILITADO"]);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.URL_VALIDACION = DataUtil.ObjectToIntTryParse(dr["URLS"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        l_GEND_ACTIVIDAD_DS.Add(o_Actividad);
                    }
                    o_Inspeccion_Lista.l_T_GEND_ACTIVIDAD_DS = l_GEND_ACTIVIDAD_DS;

                    List<T_MAE_MES> l_Mes_Programada = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_MES o_Mes = new T_MAE_MES();
                        o_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Mes.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        l_Mes_Programada.Add(o_Mes);
                    }
                    o_Inspeccion_Lista.l_T_MAE_MES_PROGRAMADA = l_Mes_Programada;

                    cn.Close();
                    return o_Inspeccion_Lista;
                }
            }
        }

        public List<T_GENM_INSPECCION_LISTA_DSA> prd_select_prueba()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA.prd_select_prueba", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECCION_LISTA_DSA> l_GENM_INSPECCION_LISTA_DSA = new List<T_GENM_INSPECCION_LISTA_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION_LISTA_DSA o_T_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();
                        o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_LISTA_DSA"]);
                        o_T_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_T_GENM_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_T_GENM_INSPECCION_LISTA_DSA.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_T_GENM_INSPECCION_LISTA_DSA.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                        o_T_GENM_INSPECCION_LISTA_DSA.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                        l_GENM_INSPECCION_LISTA_DSA.Add(o_T_GENM_INSPECCION_LISTA_DSA);
                    }

                    cn.Close();
                    return l_GENM_INSPECCION_LISTA_DSA;
                }
            }
        }

        public T_GENM_INSPECCION_LISTA_DSA prd_get_datos_lista_sms(T_GENM_INSPECCION_LISTA_DSA o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SMS.prd_get_datos_lista_sms", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_InspeccionLista.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Busqueda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Orientacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Asociadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido_List", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma_Inspec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_LISTA_DSA o_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();

                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();

                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"].ToString());
                        o_Actividad.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ABREVIATURA_GIRO = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA_GIRO"]);
                        o_Actividad.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        o_Actividad.ID_INSPECCION_BASE = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_BASE"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR"]);
                        o_Actividad.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_Lista.o_T_GEND_ACTIVIDAD_DS = o_Actividad;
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

                    List<T_GENM_PAIS> Pais = new List<T_GENM_PAIS>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_PAIS o_Pais = new T_GENM_PAIS();
                        o_Pais.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Pais.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Pais.Add(o_Pais);
                    }
                    o_Inspeccion_Lista.T_GENM_PAIS = Pais;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    List<T_GENM_CARGO> Cargo = new List<T_GENM_CARGO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_CARGO o_Cargo = new T_GENM_CARGO();
                        o_Cargo.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Cargo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Cargo.Add(o_Cargo);
                    }
                    o_Inspeccion_Lista.T_GENM_CARGO = Cargo;

                    List<T_MAE_TIPO_ORIENTACION_LV> Resultado = new List<T_MAE_TIPO_ORIENTACION_LV>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_MAE_TIPO_ORIENTACION_LV o_TMAE_NIVEL_SMS = new T_MAE_TIPO_ORIENTACION_LV();
                        o_TMAE_NIVEL_SMS.XID_TIPO_ORIENTACION_LV = CShrapEncryption.EncryptString(dr["ID_TIPO_ORIENTACION_LV"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_NIVEL_SMS.ID_TIPO_ORIENTACION_LV = Convert.ToInt32(dr["ID_TIPO_ORIENTACION_LV"].ToString());
                        o_TMAE_NIVEL_SMS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_NIVEL_SMS.PUNTAJE = DataUtil.ObjectToStringTryParse(dr["PUNTAJE"]);
                        o_TMAE_NIVEL_SMS.ABREVIATURA = dr["ABREVIATURA"].ToString().Trim();
                        o_TMAE_NIVEL_SMS.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        Resultado.Add(o_TMAE_NIVEL_SMS);
                    }
                    o_Inspeccion_Lista.l_T_MAE_TIPO_ORIENTACION_LV = Resultado;

                    List<T_GENM_INSPECTOR> Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR_USUARIO = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        Inspector.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR = Inspector;

                    List<T_GENM_INSPECTOR> Inspector_Base = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR_USUARIO = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        Inspector_Base.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR_BASE = Inspector_Base;

                    List<T_GENM_PROVINCIA> Provincia = new List<T_GENM_PROVINCIA>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[12].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;

                    List<T_GENM_CIUDAD> Ciudad = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[13].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Ciudad.Add(o_TGENM_CIUDAD);
                    }
                    o_Inspeccion_Lista.T_GENM_CIUDAD = Ciudad;

                    List<T_MAE_BUSQUEDA_LV> l_Busqueda = new List<T_MAE_BUSQUEDA_LV>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
                    {
                        T_MAE_BUSQUEDA_LV o_Busqueda = new T_MAE_BUSQUEDA_LV();
                        o_Busqueda.ID_BUSQUEDA_LV = Convert.ToInt32(dr["ID_BUSQUEDA_LV"]);
                        o_Busqueda.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Busqueda.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Busqueda.Add(o_Busqueda);
                    }
                    o_Inspeccion_Lista.l_T_MAE_BUSQUEDA_LV = l_Busqueda;

                    List<T_GENM_ORIENTACION_LV> l_Orientacion = new List<T_GENM_ORIENTACION_LV>();
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GENM_ORIENTACION_LV o_Orientacion = new T_GENM_ORIENTACION_LV();
                        o_Orientacion.ID_ORIENTACION_LV = Convert.ToInt32(dr["ID_ORIENTACION_LV"]);
                        o_Orientacion.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Orientacion.ID_TIPO_ORIENTACION_LV = Convert.ToInt32(dr["ID_TIPO_ORIENTACION_LV"]);
                        o_Orientacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Orientacion.Add(o_Orientacion);
                    }
                    o_Inspeccion_Lista.l_T_GENM_ORIENTACION_LV = l_Orientacion;

                    foreach (DataRow dr in ds.Tables[16].Rows)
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
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_GENM_CONTENIDO_LISTA_DSA o_GENM_CONTENIDO_LISTA_DSA = new T_GENM_CONTENIDO_LISTA_DSA();
                        o_GENM_CONTENIDO_LISTA_DSA.XID_CONTENIDO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_CONTENIDO_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.REFERENCIA = DataUtil.ObjectToStringTryParse(dr["REFERENCIA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_CONTENIDO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_ORIGEN"]);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_TITULO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_TITULO"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.XID_ITEM_INSP_LISTA_DSA = DataUtil.ObjectToStringTryParse(dr["ID_ITEM_INSP_LISTA_DSA"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_ITEM_INSP_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RAP_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_GENM_CONTENIDO_LISTA_DSA.XID_TIPO_SUSTENTO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SUSTENTO"]), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_AYUDA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AYUDA"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.OBS_LOGRO = DataUtil.ObjectToStringTryParse(dr["OBS_LOGRO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_PRESENTE = DataUtil.ObjectToStringTryParse(dr["P_PRESENTE"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_ADECUADO = DataUtil.ObjectToStringTryParse(dr["P_ADECUADO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_OPERATIVO = DataUtil.ObjectToStringTryParse(dr["P_OPERATIVO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_EFICAZ = DataUtil.ObjectToStringTryParse(dr["P_EFICAZ"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_NINGUNO = DataUtil.ObjectToStringTryParse(dr["P_NINGUNO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PESO = DataUtil.ObjectToStringTryParse(dr["PESO"]).Equals(string.Empty) ? DataUtil.ObjectToStringTryParse(dr["PESO_SMS"]) : DataUtil.ObjectToStringTryParse(dr["PESO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PUNTOS = DataUtil.ObjectToStringTryParse(dr["PUNTOS"]);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_ORIENTACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ORIENTACION"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.ID_TIPO_ORIENTACION_LV = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ORIENTACION_LV"]);
                        o_GENM_CONTENIDO_LISTA_DSA.INDICE = DataUtil.ObjectToStringTryParse(dr["INDICE"]);
                        l_GENM_CONTENIDO_LISTA_DSA.Add(o_GENM_CONTENIDO_LISTA_DSA);
                    }

                    o_Inspeccion_Lista.l_T_GENM_CONTENIDO_LISTA_DSA = l_GENM_CONTENIDO_LISTA_DSA;

                    List<T_GEND_LISTA_ASOCIADA_DSA> ListaAsociada = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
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
                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Lista_Datos = new T_GENM_DATOS_LISTA_DSA();
                        o_Lista_Datos.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Lista_Datos.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_Datos.DIVNOMBRE = dr["DIVNOMBRE"].ToString();
                        o_Lista_Datos.CODNOMBRE = dr["CODNOMBRE"].ToString();
                        ListaDatos.Add(o_Lista_Datos);
                    }
                    o_Inspeccion_Lista.l_T_GENM_DATOS_LISTA_DSA = ListaDatos;

                    List<T_GEND_DET_CONTENEDOR_DSA> Detalle_Contenedor = new List<T_GEND_DET_CONTENEDOR_DSA>();
                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_GEND_DET_CONTENEDOR_DSA o_Det_Contenedor = new T_GEND_DET_CONTENEDOR_DSA();
                        o_Det_Contenedor.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Det_Contenedor.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Det_Contenedor.ID_DETALLE_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DETALLE_CONTENEDOR_DSA"]);
                        Detalle_Contenedor.Add(o_Det_Contenedor);
                    }
                    o_Inspeccion_Lista.l_T_GEND_DET_CONTENEDOR_DSA = Detalle_Contenedor;

                    List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_Contenido_Lista = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                    foreach (DataRow dr in ds.Tables[21].Rows)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_Lista = new T_GEND_ITEM_LIST_CONTENEDOR();
                        o_Item_Lista.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Item_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        l_Item_Contenido_Lista.Add(o_Item_Lista);
                    }
                    o_Inspeccion_Lista.l_T_GEND_ITEM_LIST_CONTENEDOR = l_Item_Contenido_Lista;

                    List<T_GEND_FIRMA_INSP_LISTA_DSA> l_Firma_Lista = new List<T_GEND_FIRMA_INSP_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[22].Rows)
                    {
                        T_GEND_FIRMA_INSP_LISTA_DSA o_firma_Lista = new T_GEND_FIRMA_INSP_LISTA_DSA();
                        o_firma_Lista.ID_FIRMA_INSP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSP_LISTA_DSA"]);
                        o_firma_Lista.FIRMA = (byte[])dr["FIRMA"];
                        l_Firma_Lista.Add(o_firma_Lista);
                    }
                    o_Inspeccion_Lista.l_GEND_FIRMA_INSP_LISTA_DSA = l_Firma_Lista;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Firma_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    foreach (DataRow dr in ds.Tables[23].Rows)
                    {
                        T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                        o_Firma_Inspeccionado.ID_FIRMA_INSPECCIONADO = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSPECCIONADO"]);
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
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_Firma_Inspeccionado;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Email_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var obj in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = obj;
                            l_Email_Inspeccionado.Add(o_Firma_Inspeccionado);
                        }
                    }
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_CORREO_INSPECCIONADO = l_Email_Inspeccionado;

                    List<string> l_Correo_Envio = new List<string>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var item in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = item;
                            l_Correo_Envio.Add(o_Firma_Inspeccionado.CORREO);
                        }
                    }

                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA)
                    {
                        foreach (DataRow dr in ds.Tables[24].Rows)
                        {

                            o_Inspeccion_Lista.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR"]);
                            o_Inspeccion_Lista.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                            o_Inspeccion_Lista.ID_TIPO_APROBACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_APROBACION"]);
                            o_Inspeccion_Lista.ID_TIPO_CALIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CALIFICACION"]);
                            o_Inspeccion_Lista.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR_REGISTRA"]);
                            o_Inspeccion_Lista.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_INSPECCION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));
                            o_Inspeccion_Lista.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Inspeccion_Lista.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Inspeccion_Lista.NUMERO_OI = DataUtil.ObjectToIntTryParse(dr["NUMERO_OI"]);

                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR)
                            {
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_AERODROMO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_HELIPUERTO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }

                        o_Inspeccion_Lista.ID_INSPECTOR_COLABORADOR = o_Inspeccion_Lista.T_GENM_INSPECTOR_BASE.Select(inspector => inspector.ID_INSPECTOR_USUARIO).ToList();

                        if (o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count > 0)
                        {
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].XID_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NOMBRE_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_PATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_MATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_CARGO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_TELEFONO;
                            //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].CORREO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].OBSERVACION_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FLG_FIRMO_INSPECCION;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Inspeccionado_Id = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].l_Inspeccionado_Id;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Correo_Idx = l_Correo_Envio;
                        }
                    }


                    cn.Close();
                    return o_Inspeccion_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_lista_sms(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleRepresentante, XElement xEleContenido, XElement xEleItemContenedor, XElement xEleTipoOrientacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SMS.prd_insertar_lista_sms", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Lista", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Latitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                    cmd.Parameters.Add("In_Longitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                    cmd.Parameters.Add("In_Latitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                    cmd.Parameters.Add("In_Longitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Id_Colaborador", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XID_INSPECTOR_COLABORADOR;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();
                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    
                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();
                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();                                       
                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cmd.Parameters.Add("In_Xml_Tipo_Orientacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTipoOrientacion.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Lista", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_actualiza_lista_sms(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleRepresentante, XElement xEleContenido, XElement xEleItemContenedor, XElement xEleTipoOrientacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SMS.prd_actualiza_lista_sms", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Latitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                    cmd.Parameters.Add("In_Longitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                    cmd.Parameters.Add("In_Latitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                    cmd.Parameters.Add("In_Longitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Id_Colaborador", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XID_INSPECTOR_COLABORADOR;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();
                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();
                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();
                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cmd.Parameters.Add("In_Xml_Tipo_Orientacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTipoOrientacion.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    //result.Add("XID_INSPECCION_LISTA", CShrapEncryption.EncryptString(cmd.Parameters[2].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;


                }
            }

        }

        public T_GENM_INSPECCION_LISTA_DSA prd_get_datos_lv_nav(T_GENM_INSPECCION_LISTA_DSA o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_datos_lv_nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_InspeccionLista.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Disabled", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave_Insp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Unidad_Medida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Aprobacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Calificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Asociadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido_List", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma_Inspec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Busqueda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Orientacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Cumplimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Modalidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Entrevista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_LISTA_DSA o_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();

                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();


                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_HAB_DISCREPANCIA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"].ToString());
                        o_Actividad.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ABREVIATURA_GIRO = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA_GIRO"]);
                        o_Actividad.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        o_Actividad.ID_INSPECCION_BASE = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_BASE"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR"]);
                        o_Actividad.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_Lista.o_T_GEND_ACTIVIDAD_DS = o_Actividad;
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
                        o_GENM_CONTENIDO_LISTA_DSA.XID_ITEM_INSP_LISTA_DSA = DataUtil.ObjectToStringTryParse(dr["ID_ITEM_INSP_LISTA_DSA"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_ITEM_INSP_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RAP_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_GENM_CONTENIDO_LISTA_DSA.XID_TIPO_SUSTENTO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SUSTENTO"]), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_AYUDA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AYUDA"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.OBS_LOGRO = DataUtil.ObjectToStringTryParse(dr["OBS_LOGRO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_PRESENTE = DataUtil.ObjectToStringTryParse(dr["P_PRESENTE"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_ADECUADO = DataUtil.ObjectToStringTryParse(dr["P_ADECUADO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_OPERATIVO = DataUtil.ObjectToStringTryParse(dr["P_OPERATIVO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_EFICAZ = DataUtil.ObjectToStringTryParse(dr["P_EFICAZ"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_NINGUNO = DataUtil.ObjectToStringTryParse(dr["P_NINGUNO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PESO = DataUtil.ObjectToStringTryParse(dr["PESO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PUNTOS = DataUtil.ObjectToStringTryParse(dr["PUNTOS"]);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_ORIENTACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ORIENTACION"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.ID_TIPO_CUMPLIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CUMPLIMIENTO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.CANTIDAD_ARCHIVOS = DataUtil.ObjectToIntTryParse(dr["CANTIDAD_ARCHIVOS"]);
                        l_GENM_CONTENIDO_LISTA_DSA.Add(o_GENM_CONTENIDO_LISTA_DSA);
                    }

                    o_Inspeccion_Lista.l_T_GENM_CONTENIDO_LISTA_DSA = l_GENM_CONTENIDO_LISTA_DSA;


                    List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        o_Aeronave.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Inspeccion_Lista.T_GENM_AERONAVE_PA = Aeronave;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Lista.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Inspeccion_Lista.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Lista.T_GENM_DEPARTAMENTO = Departamentos;

                    List<T_GENM_PAIS> Pais = new List<T_GENM_PAIS>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PAIS o_Pais = new T_GENM_PAIS();
                        o_Pais.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Pais.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Pais.Add(o_Pais);
                    }
                    o_Inspeccion_Lista.T_GENM_PAIS = Pais;

                    List<T_MAE_TIPO_LICENCIA> Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LICENCIA = Tipo_Licencia;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    List<T_GENM_CARGO> Cargo = new List<T_GENM_CARGO>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_GENM_CARGO o_Cargo = new T_GENM_CARGO();
                        o_Cargo.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Cargo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Cargo.Add(o_Cargo);
                    }
                    o_Inspeccion_Lista.T_GENM_CARGO = Cargo;

                    List<T_MAE_RESULTADO_LISTA_DSA> Resultado = new List<T_MAE_RESULTADO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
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
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;

                    List<T_GENM_CIUDAD> Ciudad = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Ciudad.Add(o_TGENM_CIUDAD);
                    }
                    o_Inspeccion_Lista.T_GENM_CIUDAD = Ciudad;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaComb = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaComb.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = UnidadMedidaComb;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaPeso = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaPeso.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = UnidadMedidaPeso;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaTemp = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaTemp.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = UnidadMedidaTemp;

                    List<T_MAE_TIPO_APROBACION> TipoAprobacion = new List<T_MAE_TIPO_APROBACION>();
                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_MAE_TIPO_APROBACION o_TMAE_TIPO_APROBACION = new T_MAE_TIPO_APROBACION();
                        o_TMAE_TIPO_APROBACION.ID_TIPO_APROBACION = Convert.ToInt32(dr["ID_TIPO_APROBACION"]);
                        o_TMAE_TIPO_APROBACION.XID_TIPO_APROBACION = CShrapEncryption.EncryptString(dr["ID_TIPO_APROBACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_APROBACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoAprobacion.Add(o_TMAE_TIPO_APROBACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_APROBACION = TipoAprobacion;

                    List<T_MAE_TIPO_CALIFICACION> TipoCalificacion = new List<T_MAE_TIPO_CALIFICACION>();
                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_MAE_TIPO_CALIFICACION o_TMAE_TIPO_CALIFICACION = new T_MAE_TIPO_CALIFICACION();
                        o_TMAE_TIPO_CALIFICACION.ID_TIPO_CALIFICACION = Convert.ToInt32(dr["ID_TIPO_CALIFICACION"]);
                        o_TMAE_TIPO_CALIFICACION.XID_TIPO_CALIFICACION = CShrapEncryption.EncryptString(dr["ID_TIPO_CALIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_CALIFICACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoCalificacion.Add(o_TMAE_TIPO_CALIFICACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_CALIFICACION = TipoCalificacion;

                    List<T_GENM_INSPECTOR> Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[21].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR_USUARIO = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        Inspector.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR = Inspector;

                    List<T_GENM_INSPECTOR> Inspector_Base = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[22].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_TGENM_INSPECTOR.COORDINACION_TECNICA = dr["DESC_CT"].ToString().Trim();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        Inspector_Base.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR_BASE = Inspector_Base;

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> Modelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[23].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_PA"]);
                        o_TGENM_MODELO.DESCRIPCION = dr["DESC_MODELO"].ToString().Trim();
                        Modelo.Add(o_TGENM_MODELO);
                    }
                    o_Inspeccion_Lista.T_MAE_MODELO_TIPO_AERONAVE_PA = Modelo;

                    List<int> l_Modelo_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[24].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_TIPO_AERONAVE"]);
                        l_Modelo_Lista.Add(o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA);
                    }

                    List<T_GEND_LISTA_ASOCIADA_DSA> ListaAsociada = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                    foreach (DataRow dr in ds.Tables[25].Rows)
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
                    foreach (DataRow dr in ds.Tables[26].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Lista_Datos = new T_GENM_DATOS_LISTA_DSA();
                        o_Lista_Datos.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Lista_Datos.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_Datos.DIVNOMBRE = dr["DIVNOMBRE"].ToString();
                        o_Lista_Datos.CODNOMBRE = dr["CODNOMBRE"].ToString();
                        ListaDatos.Add(o_Lista_Datos);
                    }
                    o_Inspeccion_Lista.l_T_GENM_DATOS_LISTA_DSA = ListaDatos;

                    List<T_GEND_DET_CONTENEDOR_DSA> Detalle_Contenedor = new List<T_GEND_DET_CONTENEDOR_DSA>();
                    foreach (DataRow dr in ds.Tables[27].Rows)
                    {
                        T_GEND_DET_CONTENEDOR_DSA o_Det_Contenedor = new T_GEND_DET_CONTENEDOR_DSA();
                        o_Det_Contenedor.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Det_Contenedor.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Det_Contenedor.ID_DETALLE_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DETALLE_CONTENEDOR_DSA"]);
                        Detalle_Contenedor.Add(o_Det_Contenedor);
                    }
                    o_Inspeccion_Lista.l_T_GEND_DET_CONTENEDOR_DSA = Detalle_Contenedor;

                    List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_Contenido_Lista = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                    foreach (DataRow dr in ds.Tables[28].Rows)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_Lista = new T_GEND_ITEM_LIST_CONTENEDOR();
                        o_Item_Lista.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Item_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        l_Item_Contenido_Lista.Add(o_Item_Lista);
                    }
                    o_Inspeccion_Lista.l_T_GEND_ITEM_LIST_CONTENEDOR = l_Item_Contenido_Lista;

                    List<T_GEND_FIRMA_INSP_LISTA_DSA> l_Firma_Lista = new List<T_GEND_FIRMA_INSP_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[29].Rows)
                    {
                        T_GEND_FIRMA_INSP_LISTA_DSA o_firma_Lista = new T_GEND_FIRMA_INSP_LISTA_DSA();
                        o_firma_Lista.ID_FIRMA_INSP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSP_LISTA_DSA"]);
                        o_firma_Lista.FIRMA = (byte[])dr["FIRMA"];
                        l_Firma_Lista.Add(o_firma_Lista);
                    }
                    o_Inspeccion_Lista.l_GEND_FIRMA_INSP_LISTA_DSA = l_Firma_Lista;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Firma_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    foreach (DataRow dr in ds.Tables[30].Rows)
                    {
                        T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                        o_Firma_Inspeccionado.ID_FIRMA_INSPECCIONADO = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSPECCIONADO"]);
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
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_Firma_Inspeccionado;

                    List<T_MAE_BUSQUEDA_LV> l_Busqueda = new List<T_MAE_BUSQUEDA_LV>();
                    foreach (DataRow dr in ds.Tables[31].Rows)
                    {
                        T_MAE_BUSQUEDA_LV o_Busqueda = new T_MAE_BUSQUEDA_LV();
                        o_Busqueda.ID_BUSQUEDA_LV = Convert.ToInt32(dr["ID_BUSQUEDA_LV"]);
                        o_Busqueda.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Busqueda.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Busqueda.Add(o_Busqueda);
                    }
                    o_Inspeccion_Lista.l_T_MAE_BUSQUEDA_LV = l_Busqueda;

                    List<T_GENM_ORIENTACION_LV> l_Orientacion = new List<T_GENM_ORIENTACION_LV>();
                    foreach (DataRow dr in ds.Tables[32].Rows)
                    {
                        T_GENM_ORIENTACION_LV o_Orientacion = new T_GENM_ORIENTACION_LV();
                        o_Orientacion.ID_ORIENTACION_LV = Convert.ToInt32(dr["ID_ORIENTACION_LV"]);
                        o_Orientacion.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Orientacion.ID_RESULTADO_LISTA_DSA = Convert.ToInt32(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_Orientacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Orientacion.Add(o_Orientacion);
                    }
                    o_Inspeccion_Lista.l_T_GENM_ORIENTACION_LV = l_Orientacion;

                    List<T_MAE_TIPO_CUMPLIMIENTO> l_Tipo_Cumplimiento = new List<T_MAE_TIPO_CUMPLIMIENTO>();
                    foreach (DataRow dr in ds.Tables[33].Rows)
                    {
                        T_MAE_TIPO_CUMPLIMIENTO o_Tipo_Cumplimiento = new T_MAE_TIPO_CUMPLIMIENTO();
                        o_Tipo_Cumplimiento.ID_TIPO_CUMPLIMIENTO = Convert.ToInt32(dr["ID_TIPO_CUMPLIMIENTO"]);
                        o_Tipo_Cumplimiento.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Cumplimiento.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Tipo_Cumplimiento.Add(o_Tipo_Cumplimiento);
                    }
                    o_Inspeccion_Lista.l_T_MAE_TIPO_CUMPLIMIENTO = l_Tipo_Cumplimiento;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Email_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var obj in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = obj;
                            l_Email_Inspeccionado.Add(o_Firma_Inspeccionado);
                        }
                    }
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_CORREO_INSPECCIONADO = l_Email_Inspeccionado;

                    List<string> l_Correo_Envio = new List<string>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var item in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = item;
                            l_Correo_Envio.Add(o_Firma_Inspeccionado.CORREO);
                        }
                    }

                    List<T_GENM_TIPO_MODALIDAD> l_Tipo_Modalidad = new List<T_GENM_TIPO_MODALIDAD>();
                    foreach (DataRow dr in ds.Tables[34].Rows)
                    {
                        T_GENM_TIPO_MODALIDAD o_Tipo_Modalidad = new T_GENM_TIPO_MODALIDAD();
                        o_Tipo_Modalidad.ID_TIPO_MODALIDAD = Convert.ToInt32(dr["ID_TIPO_MODALIDAD"]);
                        o_Tipo_Modalidad.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Modalidad.Add(o_Tipo_Modalidad);
                    }
                    o_Inspeccion_Lista.l_T_GENM_TIPO_MODALIDAD = l_Tipo_Modalidad;

                    List<T_MAE_TIPO_ENTREVISTA> l_Tipo_Entrevista = new List<T_MAE_TIPO_ENTREVISTA>();
                    foreach (DataRow dr in ds.Tables[35].Rows)
                    {
                        T_MAE_TIPO_ENTREVISTA o_Tipo_Entrevista = new T_MAE_TIPO_ENTREVISTA();
                        o_Tipo_Entrevista.ID_TIPO_ENTREVISTA = Convert.ToInt32(dr["ID_TIPO_ENTREVISTA"]);
                        o_Tipo_Entrevista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Entrevista.Add(o_Tipo_Entrevista);
                    }
                    o_Inspeccion_Lista.l_T_MAE_TIPO_ENTREVISTA = l_Tipo_Entrevista;

                    //List<T_GEND_FIRMA_INSPECCIONADO> l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_T_GEND_FIRMA_INSPECCIONADO;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = o_Firma_Inspeccionado;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();

                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA)
                    {

                        foreach (DataRow dr in ds.Tables[12].Rows)
                        {

                            o_Inspeccion_Lista.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR"]);
                            o_Inspeccion_Lista.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                            o_Inspeccion_Lista.ID_TIPO_APROBACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_APROBACION"]);
                            o_Inspeccion_Lista.ID_TIPO_CALIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CALIFICACION"]);
                            o_Inspeccion_Lista.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR_REGISTRA"]);
                            o_Inspeccion_Lista.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_INSPECCION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));
                            o_Inspeccion_Lista.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Inspeccion_Lista.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Inspeccion_Lista.NUMERO_OI = DataUtil.ObjectToIntTryParse(dr["NUMERO_OI"]);
                            o_Inspeccion_Lista.ID_MODELOS = l_Modelo_Lista;
                            o_Inspeccion_Lista.ID_TIPO_MODALIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_MODALIDAD"]);
                            o_Inspeccion_Lista.ID_TIPO_ENTREVISTA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ENTREVISTA"]);
                            o_Inspeccion_Lista.NRO_PERSONAL = DataUtil.ObjectToIntTryParse(dr["NRO_PERSONAL"]);                            

                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR)
                            {
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_AERODROMO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_HELIPUERTO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }


                        foreach (DataRow dr in ds.Tables[13].Rows)
                        {
                            //T_GENM_INSPECCION_AERONAVE o_Inspeccion_Aeronave = new T_GENM_INSPECCION_AERONAVE();
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_INSPECCION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(dr["HORA_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(dr["MINUTO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(dr["HORA_SALIDA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(dr["HORA_LLEGADA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.DateToStrDMY(dr["FECHA_CERTIFICADO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = DataUtil.ObjectToDecimal(dr["COMBUSTIBLE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_COMBUSTIBLE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = DataUtil.ObjectToDecimal(dr["PESO_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_PESO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = DataUtil.ObjectToDecimal(dr["TEMPERATURA_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_DESPEGUE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_AERONAVE"]);
                            //o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = o_Inspeccion_Aeronave;
                        }

                        //INSPECCIONADO
                        if (o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count > 0)
                        {
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].XID_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NOMBRE_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_PATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_MATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_CARGO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_TELEFONO;
                            //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].CORREO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].OBSERVACION_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FLG_FIRMO_INSPECCION;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Inspeccionado_Id = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].l_Inspeccionado_Id;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Correo_Idx = l_Correo_Envio;
                        }

                    }

                    cn.Close();

                    return o_Inspeccion_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_list_verifica_nav(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xElePersonal, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_insertar_list_verifica_nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Lista", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Aeronave", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();

                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);
                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Latitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                    cmd.Parameters.Add("In_Longitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                    cmd.Parameters.Add("In_Latitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                    cmd.Parameters.Add("In_Longitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;

                    cmd.Parameters.Add("In_Id_Tipo_Modalidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_MODALIDAD;
                    cmd.Parameters.Add("In_Id_Tipo_Entrevista", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ENTREVISTA;
                    cmd.Parameters.Add("In_Nro_Personal", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.NRO_PERSONAL;
                    

                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Personal*/
                    cmd.Parameters.Add("In_Xml_Personal", OracleDbType.XmlType, ParameterDirection.Input).Value = xElePersonal.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Lista", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Aeronave", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_update_list_verifica_nav(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xElePersonal, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_update_list_verifica_nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Inspeccion_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();

                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);

                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;

                    cmd.Parameters.Add("In_Id_Tipo_Modalidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_MODALIDAD;
                    cmd.Parameters.Add("In_Id_Tipo_Entrevista", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ENTREVISTA;
                    cmd.Parameters.Add("In_Nro_Personal", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.NRO_PERSONAL;
                    

                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Personal*/
                    cmd.Parameters.Add("In_Xml_Personal", OracleDbType.XmlType, ParameterDirection.Input).Value = xElePersonal.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    //result.Add("XID_INSPECCION_LISTA", CShrapEncryption.EncryptString(cmd.Parameters[2].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;


                }
            }

        }

        public T_GENM_INSPECCION_LISTA_DSA prd_get_lv_no_prog_nav(T_GENM_INSPECCION_LISTA_DSA o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_lv_no_prog_nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Disabled", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_INSPECCION_LISTA_DSA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_MES;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.DESC_ANIO_PV;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_CIUDAD;
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_DIRECCION_COORDINACION;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave_Insp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Unidad_Medida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Aprobacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Calificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Asociadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido_List", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma_Inspec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Modalidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Entrevista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_LISTA_DSA o_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();

                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();


                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_HAB_DISCREPANCIA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        //o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        //o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"].ToString());
                        o_Actividad.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString());
                        o_Actividad.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ABREVIATURA_GIRO = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA_GIRO"]);
                        o_Actividad.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        o_Actividad.ID_INSPECCION_BASE = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_BASE"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                        //o_Actividad.ID_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR"]);
                        o_Actividad.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Actividad.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Actividad.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]);
                        o_Actividad.ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]);
                        o_Actividad.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_Lista.o_T_GEND_ACTIVIDAD_DS = o_Actividad;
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
                        o_GENM_CONTENIDO_LISTA_DSA.XID_ITEM_INSP_LISTA_DSA = DataUtil.ObjectToStringTryParse(dr["ID_ITEM_INSP_LISTA_DSA"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_ITEM_INSP_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RAP_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_GENM_CONTENIDO_LISTA_DSA.XID_TIPO_SUSTENTO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SUSTENTO"]), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_AYUDA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AYUDA"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.OBS_LOGRO = DataUtil.ObjectToStringTryParse(dr["OBS_LOGRO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_PRESENTE = DataUtil.ObjectToStringTryParse(dr["P_PRESENTE"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_ADECUADO = DataUtil.ObjectToStringTryParse(dr["P_ADECUADO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_OPERATIVO = DataUtil.ObjectToStringTryParse(dr["P_OPERATIVO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_EFICAZ = DataUtil.ObjectToStringTryParse(dr["P_EFICAZ"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_NINGUNO = DataUtil.ObjectToStringTryParse(dr["P_NINGUNO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PESO = DataUtil.ObjectToStringTryParse(dr["PESO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PUNTOS = DataUtil.ObjectToStringTryParse(dr["PUNTOS"]);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_ORIENTACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ORIENTACION"].ToString()));

                        l_GENM_CONTENIDO_LISTA_DSA.Add(o_GENM_CONTENIDO_LISTA_DSA);
                    }

                    o_Inspeccion_Lista.l_T_GENM_CONTENIDO_LISTA_DSA = l_GENM_CONTENIDO_LISTA_DSA;


                    List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        o_Aeronave.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Inspeccion_Lista.T_GENM_AERONAVE_PA = Aeronave;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Lista.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Inspeccion_Lista.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Lista.T_GENM_DEPARTAMENTO = Departamentos;

                    List<T_GENM_PAIS> Pais = new List<T_GENM_PAIS>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PAIS o_Pais = new T_GENM_PAIS();
                        o_Pais.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Pais.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Pais.Add(o_Pais);
                    }
                    o_Inspeccion_Lista.T_GENM_PAIS = Pais;

                    List<T_MAE_TIPO_LICENCIA> Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LICENCIA = Tipo_Licencia;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    List<T_GENM_CARGO> Cargo = new List<T_GENM_CARGO>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_GENM_CARGO o_Cargo = new T_GENM_CARGO();
                        o_Cargo.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Cargo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Cargo.Add(o_Cargo);
                    }
                    o_Inspeccion_Lista.T_GENM_CARGO = Cargo;

                    List<T_MAE_RESULTADO_LISTA_DSA> Resultado = new List<T_MAE_RESULTADO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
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
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;

                    List<T_GENM_CIUDAD> Ciudad = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Ciudad.Add(o_TGENM_CIUDAD);
                    }
                    o_Inspeccion_Lista.T_GENM_CIUDAD = Ciudad;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaComb = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaComb.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = UnidadMedidaComb;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaPeso = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaPeso.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = UnidadMedidaPeso;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaTemp = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaTemp.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = UnidadMedidaTemp;

                    List<T_MAE_TIPO_APROBACION> TipoAprobacion = new List<T_MAE_TIPO_APROBACION>();
                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_MAE_TIPO_APROBACION o_TMAE_TIPO_APROBACION = new T_MAE_TIPO_APROBACION();
                        o_TMAE_TIPO_APROBACION.ID_TIPO_APROBACION = Convert.ToInt32(dr["ID_TIPO_APROBACION"]);
                        o_TMAE_TIPO_APROBACION.XID_TIPO_APROBACION = CShrapEncryption.EncryptString(dr["ID_TIPO_APROBACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_APROBACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoAprobacion.Add(o_TMAE_TIPO_APROBACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_APROBACION = TipoAprobacion;

                    List<T_MAE_TIPO_CALIFICACION> TipoCalificacion = new List<T_MAE_TIPO_CALIFICACION>();
                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_MAE_TIPO_CALIFICACION o_TMAE_TIPO_CALIFICACION = new T_MAE_TIPO_CALIFICACION();
                        o_TMAE_TIPO_CALIFICACION.ID_TIPO_CALIFICACION = Convert.ToInt32(dr["ID_TIPO_CALIFICACION"]);
                        o_TMAE_TIPO_CALIFICACION.XID_TIPO_CALIFICACION = CShrapEncryption.EncryptString(dr["ID_TIPO_CALIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_CALIFICACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoCalificacion.Add(o_TMAE_TIPO_CALIFICACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_CALIFICACION = TipoCalificacion;

                    List<T_GENM_INSPECTOR> Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[21].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR_USUARIO = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        Inspector.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR = Inspector;

                    List<T_GENM_INSPECTOR> Inspector_Base = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[22].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_TGENM_INSPECTOR.COORDINACION_TECNICA = dr["DESC_CT"].ToString().Trim();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        Inspector_Base.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR_BASE = Inspector_Base;

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> Modelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[23].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_PA"]);
                        o_TGENM_MODELO.DESCRIPCION = dr["DESC_MODELO"].ToString().Trim();
                        Modelo.Add(o_TGENM_MODELO);
                    }
                    o_Inspeccion_Lista.T_MAE_MODELO_TIPO_AERONAVE_PA = Modelo;

                    List<int> l_Modelo_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[24].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_TIPO_AERONAVE"]);
                        l_Modelo_Lista.Add(o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA);
                    }

                    List<T_GEND_LISTA_ASOCIADA_DSA> ListaAsociada = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                    foreach (DataRow dr in ds.Tables[25].Rows)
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
                    foreach (DataRow dr in ds.Tables[26].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Lista_Datos = new T_GENM_DATOS_LISTA_DSA();
                        o_Lista_Datos.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Lista_Datos.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_Datos.DIVNOMBRE = dr["DIVNOMBRE"].ToString();
                        o_Lista_Datos.CODNOMBRE = dr["CODNOMBRE"].ToString();
                        ListaDatos.Add(o_Lista_Datos);
                    }
                    o_Inspeccion_Lista.l_T_GENM_DATOS_LISTA_DSA = ListaDatos;

                    List<T_GEND_DET_CONTENEDOR_DSA> Detalle_Contenedor = new List<T_GEND_DET_CONTENEDOR_DSA>();
                    foreach (DataRow dr in ds.Tables[27].Rows)
                    {
                        T_GEND_DET_CONTENEDOR_DSA o_Det_Contenedor = new T_GEND_DET_CONTENEDOR_DSA();
                        o_Det_Contenedor.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Det_Contenedor.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Det_Contenedor.ID_DETALLE_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DETALLE_CONTENEDOR_DSA"]);
                        Detalle_Contenedor.Add(o_Det_Contenedor);
                    }
                    o_Inspeccion_Lista.l_T_GEND_DET_CONTENEDOR_DSA = Detalle_Contenedor;

                    List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_Contenido_Lista = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                    foreach (DataRow dr in ds.Tables[28].Rows)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_Lista = new T_GEND_ITEM_LIST_CONTENEDOR();
                        o_Item_Lista.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Item_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        l_Item_Contenido_Lista.Add(o_Item_Lista);
                    }
                    o_Inspeccion_Lista.l_T_GEND_ITEM_LIST_CONTENEDOR = l_Item_Contenido_Lista;

                    List<T_GEND_FIRMA_INSP_LISTA_DSA> l_Firma_Lista = new List<T_GEND_FIRMA_INSP_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[29].Rows)
                    {
                        T_GEND_FIRMA_INSP_LISTA_DSA o_firma_Lista = new T_GEND_FIRMA_INSP_LISTA_DSA();
                        o_firma_Lista.ID_FIRMA_INSP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSP_LISTA_DSA"]);
                        o_firma_Lista.FIRMA = (byte[])dr["FIRMA"];
                        l_Firma_Lista.Add(o_firma_Lista);
                    }
                    o_Inspeccion_Lista.l_GEND_FIRMA_INSP_LISTA_DSA = l_Firma_Lista;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Firma_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    foreach (DataRow dr in ds.Tables[30].Rows)
                    {
                        T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                        o_Firma_Inspeccionado.ID_FIRMA_INSPECCIONADO = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSPECCIONADO"]);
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
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_Firma_Inspeccionado;


                    List<T_GEND_FIRMA_INSPECCIONADO> l_Email_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var obj in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = obj;
                            l_Email_Inspeccionado.Add(o_Firma_Inspeccionado);
                        }
                    }
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_CORREO_INSPECCIONADO = l_Email_Inspeccionado;

                    List<string> l_Correo_Envio = new List<string>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var item in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = item;
                            l_Correo_Envio.Add(o_Firma_Inspeccionado.CORREO);
                        }
                    }

                    List<T_GENM_TIPO_MODALIDAD> l_Tipo_Modalidad = new List<T_GENM_TIPO_MODALIDAD>();
                    foreach (DataRow dr in ds.Tables[31].Rows)
                    {
                        T_GENM_TIPO_MODALIDAD o_Tipo_Modalidad = new T_GENM_TIPO_MODALIDAD();
                        o_Tipo_Modalidad.ID_TIPO_MODALIDAD = Convert.ToInt32(dr["ID_TIPO_MODALIDAD"]);
                        o_Tipo_Modalidad.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Modalidad.Add(o_Tipo_Modalidad);
                    }
                    o_Inspeccion_Lista.l_T_GENM_TIPO_MODALIDAD = l_Tipo_Modalidad;

                    List<T_MAE_TIPO_ENTREVISTA> l_Tipo_Entrevista = new List<T_MAE_TIPO_ENTREVISTA>();
                    foreach (DataRow dr in ds.Tables[32].Rows)
                    {
                        T_MAE_TIPO_ENTREVISTA o_Tipo_Entrevista = new T_MAE_TIPO_ENTREVISTA();
                        o_Tipo_Entrevista.ID_TIPO_ENTREVISTA = Convert.ToInt32(dr["ID_TIPO_ENTREVISTA"]);
                        o_Tipo_Entrevista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Entrevista.Add(o_Tipo_Entrevista);
                    }
                    o_Inspeccion_Lista.l_T_MAE_TIPO_ENTREVISTA = l_Tipo_Entrevista;

                    //List<T_GEND_FIRMA_INSPECCIONADO> l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_T_GEND_FIRMA_INSPECCIONADO;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = o_Firma_Inspeccionado;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();

                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA)
                    {

                        foreach (DataRow dr in ds.Tables[12].Rows)
                        {

                            o_Inspeccion_Lista.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR"]);
                            o_Inspeccion_Lista.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                            o_Inspeccion_Lista.ID_TIPO_APROBACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_APROBACION"]);
                            o_Inspeccion_Lista.ID_TIPO_CALIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CALIFICACION"]);
                            o_Inspeccion_Lista.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR_REGISTRA"]);
                            o_Inspeccion_Lista.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_INSPECCION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));
                            o_Inspeccion_Lista.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Inspeccion_Lista.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Inspeccion_Lista.NUMERO_OI = DataUtil.ObjectToIntTryParse(dr["NUMERO_OI"]);
                            o_Inspeccion_Lista.ID_MODELOS = l_Modelo_Lista;
                            o_Inspeccion_Lista.ID_TIPO_MODALIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_MODALIDAD"]);
                            o_Inspeccion_Lista.ID_TIPO_ENTREVISTA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_ENTREVISTA"]);
                            o_Inspeccion_Lista.NRO_PERSONAL = DataUtil.ObjectToIntTryParse(dr["NRO_PERSONAL"]);


                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR)
                            {
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_AERODROMO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_HELIPUERTO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }


                        foreach (DataRow dr in ds.Tables[13].Rows)
                        {
                            //T_GENM_INSPECCION_AERONAVE o_Inspeccion_Aeronave = new T_GENM_INSPECCION_AERONAVE();
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_INSPECCION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(dr["HORA_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(dr["MINUTO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(dr["HORA_SALIDA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(dr["HORA_LLEGADA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.DateToStrDMY(dr["FECHA_CERTIFICADO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = DataUtil.ObjectToDecimal(dr["COMBUSTIBLE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_COMBUSTIBLE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = DataUtil.ObjectToDecimal(dr["PESO_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_PESO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = DataUtil.ObjectToDecimal(dr["TEMPERATURA_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_DESPEGUE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_AERONAVE"]);
                            //o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = o_Inspeccion_Aeronave;
                        }

                        //INSPECCIONADO
                        if (o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count > 0)
                        {
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].XID_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NOMBRE_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_PATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_MATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_CARGO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_TELEFONO;
                            //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].CORREO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].OBSERVACION_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FLG_FIRMO_INSPECCION;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Inspeccionado_Id = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].l_Inspeccionado_Id;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Correo_Idx = l_Correo_Envio;
                        }

                    }

                    cn.Close();

                    return o_Inspeccion_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_lv_no_prog_nav(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xElePersonal, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_lv_no_prog_nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Lista", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Aeronave", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA;
                    /*nuevo*/
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_CIUDAD;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_ANIO_PV;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Direc_Coordi", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_MES;
                    //
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    //cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();

                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);
                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Latitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                    cmd.Parameters.Add("In_Longitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                    cmd.Parameters.Add("In_Latitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                    cmd.Parameters.Add("In_Longitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;

                    cmd.Parameters.Add("In_Id_Tipo_Modalidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_MODALIDAD;
                    cmd.Parameters.Add("In_Id_Tipo_Entrevista", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ENTREVISTA;
                    cmd.Parameters.Add("In_Nro_Personal", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.NRO_PERSONAL;


                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Personal*/
                    cmd.Parameters.Add("In_Xml_Personal", OracleDbType.XmlType, ParameterDirection.Input).Value = xElePersonal.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Lista", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Aeronave", cmd.Parameters[4].Value.ToString().Trim());
                    result.Add("Id_Actividad", cmd.Parameters[5].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public T_GENM_INSPECCION_LISTA_DSA prd_get_datos_lv_aga(T_GENM_INSPECCION_LISTA_DSA o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_datos_lv_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_InspeccionLista.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Disabled", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave_Insp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Unidad_Medida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Aprobacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Calificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Asociadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido_List", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma_Inspec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Busqueda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Orientacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Cumplimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Umbral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_LISTA_DSA o_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();

                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();


                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_HAB_DISCREPANCIA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"].ToString());
                        o_Actividad.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ABREVIATURA_GIRO = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA_GIRO"]);
                        o_Actividad.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        o_Actividad.ID_INSPECCION_BASE = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_BASE"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR"]);
                        o_Actividad.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_Lista.o_T_GEND_ACTIVIDAD_DS = o_Actividad;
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
                        o_GENM_CONTENIDO_LISTA_DSA.XID_ITEM_INSP_LISTA_DSA = DataUtil.ObjectToStringTryParse(dr["ID_ITEM_INSP_LISTA_DSA"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_ITEM_INSP_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RAP_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_GENM_CONTENIDO_LISTA_DSA.XID_TIPO_SUSTENTO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SUSTENTO"]), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_AYUDA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AYUDA"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.OBS_LOGRO = DataUtil.ObjectToStringTryParse(dr["OBS_LOGRO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_PRESENTE = DataUtil.ObjectToStringTryParse(dr["P_PRESENTE"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_ADECUADO = DataUtil.ObjectToStringTryParse(dr["P_ADECUADO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_OPERATIVO = DataUtil.ObjectToStringTryParse(dr["P_OPERATIVO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_EFICAZ = DataUtil.ObjectToStringTryParse(dr["P_EFICAZ"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_NINGUNO = DataUtil.ObjectToStringTryParse(dr["P_NINGUNO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PESO = DataUtil.ObjectToStringTryParse(dr["PESO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PUNTOS = DataUtil.ObjectToStringTryParse(dr["PUNTOS"]);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_ORIENTACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ORIENTACION"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.ID_TIPO_CUMPLIMIENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CUMPLIMIENTO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_TIPO_CUMPLIMIENTO_02 = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CUMPLIMIENTO_02"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_TIPO_CUMPLIMIENTO_03 = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CUMPLIMIENTO_03"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_TIPO_CUMPLIMIENTO_04 = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CUMPLIMIENTO_04"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_UMBRAL_01 = DataUtil.ObjectToStringTryParse(dr["DESC_UMBRAL_01"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_UMBRAL_02 = DataUtil.ObjectToStringTryParse(dr["DESC_UMBRAL_02"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_UMBRAL_03 = DataUtil.ObjectToStringTryParse(dr["DESC_UMBRAL_03"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_UMBRAL_04 = DataUtil.ObjectToStringTryParse(dr["DESC_UMBRAL_04"]);
                        o_GENM_CONTENIDO_LISTA_DSA.CANTIDAD_ARCHIVOS = DataUtil.ObjectToIntTryParse(dr["CANTIDAD_ARCHIVOS"]);
                        l_GENM_CONTENIDO_LISTA_DSA.Add(o_GENM_CONTENIDO_LISTA_DSA);
                    }

                    o_Inspeccion_Lista.l_T_GENM_CONTENIDO_LISTA_DSA = l_GENM_CONTENIDO_LISTA_DSA;


                    List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        o_Aeronave.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Inspeccion_Lista.T_GENM_AERONAVE_PA = Aeronave;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Lista.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Inspeccion_Lista.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Lista.T_GENM_DEPARTAMENTO = Departamentos;

                    List<T_GENM_PAIS> Pais = new List<T_GENM_PAIS>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PAIS o_Pais = new T_GENM_PAIS();
                        o_Pais.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Pais.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Pais.Add(o_Pais);
                    }
                    o_Inspeccion_Lista.T_GENM_PAIS = Pais;

                    List<T_MAE_TIPO_LICENCIA> Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LICENCIA = Tipo_Licencia;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    List<T_GENM_CARGO> Cargo = new List<T_GENM_CARGO>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_GENM_CARGO o_Cargo = new T_GENM_CARGO();
                        o_Cargo.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Cargo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Cargo.Add(o_Cargo);
                    }
                    o_Inspeccion_Lista.T_GENM_CARGO = Cargo;

                    List<T_MAE_RESULTADO_LISTA_DSA> Resultado = new List<T_MAE_RESULTADO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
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
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;

                    List<T_GENM_CIUDAD> Ciudad = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Ciudad.Add(o_TGENM_CIUDAD);
                    }
                    o_Inspeccion_Lista.T_GENM_CIUDAD = Ciudad;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaComb = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaComb.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = UnidadMedidaComb;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaPeso = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaPeso.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = UnidadMedidaPeso;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaTemp = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaTemp.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = UnidadMedidaTemp;

                    List<T_MAE_TIPO_APROBACION> TipoAprobacion = new List<T_MAE_TIPO_APROBACION>();
                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_MAE_TIPO_APROBACION o_TMAE_TIPO_APROBACION = new T_MAE_TIPO_APROBACION();
                        o_TMAE_TIPO_APROBACION.ID_TIPO_APROBACION = Convert.ToInt32(dr["ID_TIPO_APROBACION"]);
                        o_TMAE_TIPO_APROBACION.XID_TIPO_APROBACION = CShrapEncryption.EncryptString(dr["ID_TIPO_APROBACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_APROBACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoAprobacion.Add(o_TMAE_TIPO_APROBACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_APROBACION = TipoAprobacion;

                    List<T_MAE_TIPO_CALIFICACION> TipoCalificacion = new List<T_MAE_TIPO_CALIFICACION>();
                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_MAE_TIPO_CALIFICACION o_TMAE_TIPO_CALIFICACION = new T_MAE_TIPO_CALIFICACION();
                        o_TMAE_TIPO_CALIFICACION.ID_TIPO_CALIFICACION = Convert.ToInt32(dr["ID_TIPO_CALIFICACION"]);
                        o_TMAE_TIPO_CALIFICACION.XID_TIPO_CALIFICACION = CShrapEncryption.EncryptString(dr["ID_TIPO_CALIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_CALIFICACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoCalificacion.Add(o_TMAE_TIPO_CALIFICACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_CALIFICACION = TipoCalificacion;

                    List<T_GENM_INSPECTOR> Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[21].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR_USUARIO = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        Inspector.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR = Inspector;

                    List<T_GENM_INSPECTOR> Inspector_Base = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[22].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_TGENM_INSPECTOR.COORDINACION_TECNICA = dr["DESC_CT"].ToString().Trim();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        Inspector_Base.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR_BASE = Inspector_Base;

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> Modelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[23].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_PA"]);
                        o_TGENM_MODELO.DESCRIPCION = dr["DESC_MODELO"].ToString().Trim();
                        Modelo.Add(o_TGENM_MODELO);
                    }
                    o_Inspeccion_Lista.T_MAE_MODELO_TIPO_AERONAVE_PA = Modelo;

                    List<int> l_Modelo_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[24].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_TIPO_AERONAVE"]);
                        l_Modelo_Lista.Add(o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA);
                    }

                    List<T_GEND_LISTA_ASOCIADA_DSA> ListaAsociada = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                    foreach (DataRow dr in ds.Tables[25].Rows)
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
                    foreach (DataRow dr in ds.Tables[26].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Lista_Datos = new T_GENM_DATOS_LISTA_DSA();
                        o_Lista_Datos.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Lista_Datos.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_Datos.DIVNOMBRE = dr["DIVNOMBRE"].ToString();
                        o_Lista_Datos.CODNOMBRE = dr["CODNOMBRE"].ToString();
                        ListaDatos.Add(o_Lista_Datos);
                    }
                    o_Inspeccion_Lista.l_T_GENM_DATOS_LISTA_DSA = ListaDatos;

                    List<T_GEND_DET_CONTENEDOR_DSA> Detalle_Contenedor = new List<T_GEND_DET_CONTENEDOR_DSA>();
                    foreach (DataRow dr in ds.Tables[27].Rows)
                    {
                        T_GEND_DET_CONTENEDOR_DSA o_Det_Contenedor = new T_GEND_DET_CONTENEDOR_DSA();
                        o_Det_Contenedor.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Det_Contenedor.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Det_Contenedor.ID_DETALLE_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DETALLE_CONTENEDOR_DSA"]);
                        Detalle_Contenedor.Add(o_Det_Contenedor);
                    }
                    o_Inspeccion_Lista.l_T_GEND_DET_CONTENEDOR_DSA = Detalle_Contenedor;

                    List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_Contenido_Lista = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                    foreach (DataRow dr in ds.Tables[28].Rows)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_Lista = new T_GEND_ITEM_LIST_CONTENEDOR();
                        o_Item_Lista.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Item_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        l_Item_Contenido_Lista.Add(o_Item_Lista);
                    }
                    o_Inspeccion_Lista.l_T_GEND_ITEM_LIST_CONTENEDOR = l_Item_Contenido_Lista;

                    List<T_GEND_FIRMA_INSP_LISTA_DSA> l_Firma_Lista = new List<T_GEND_FIRMA_INSP_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[29].Rows)
                    {
                        T_GEND_FIRMA_INSP_LISTA_DSA o_firma_Lista = new T_GEND_FIRMA_INSP_LISTA_DSA();
                        o_firma_Lista.ID_FIRMA_INSP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSP_LISTA_DSA"]);
                        o_firma_Lista.FIRMA = (byte[])dr["FIRMA"];
                        l_Firma_Lista.Add(o_firma_Lista);
                    }
                    o_Inspeccion_Lista.l_GEND_FIRMA_INSP_LISTA_DSA = l_Firma_Lista;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Firma_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    foreach (DataRow dr in ds.Tables[30].Rows)
                    {
                        T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                        o_Firma_Inspeccionado.ID_FIRMA_INSPECCIONADO = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSPECCIONADO"]);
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
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_Firma_Inspeccionado;

                    List<T_MAE_BUSQUEDA_LV> l_Busqueda = new List<T_MAE_BUSQUEDA_LV>();
                    foreach (DataRow dr in ds.Tables[31].Rows)
                    {
                        T_MAE_BUSQUEDA_LV o_Busqueda = new T_MAE_BUSQUEDA_LV();
                        o_Busqueda.ID_BUSQUEDA_LV = Convert.ToInt32(dr["ID_BUSQUEDA_LV"]);
                        o_Busqueda.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Busqueda.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Busqueda.Add(o_Busqueda);
                    }
                    o_Inspeccion_Lista.l_T_MAE_BUSQUEDA_LV = l_Busqueda;

                    List<T_GENM_ORIENTACION_LV> l_Orientacion = new List<T_GENM_ORIENTACION_LV>();
                    foreach (DataRow dr in ds.Tables[32].Rows)
                    {
                        T_GENM_ORIENTACION_LV o_Orientacion = new T_GENM_ORIENTACION_LV();
                        o_Orientacion.ID_ORIENTACION_LV = Convert.ToInt32(dr["ID_ORIENTACION_LV"]);
                        o_Orientacion.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Orientacion.ID_RESULTADO_LISTA_DSA = Convert.ToInt32(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_Orientacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Orientacion.Add(o_Orientacion);
                    }
                    o_Inspeccion_Lista.l_T_GENM_ORIENTACION_LV = l_Orientacion;

                    List<T_MAE_TIPO_CUMPLIMIENTO> l_Tipo_Cumplimiento = new List<T_MAE_TIPO_CUMPLIMIENTO>();
                    foreach (DataRow dr in ds.Tables[33].Rows)
                    {
                        T_MAE_TIPO_CUMPLIMIENTO o_Tipo_Cumplimiento = new T_MAE_TIPO_CUMPLIMIENTO();
                        o_Tipo_Cumplimiento.ID_TIPO_CUMPLIMIENTO = Convert.ToInt32(dr["ID_TIPO_CUMPLIMIENTO"]);
                        o_Tipo_Cumplimiento.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Cumplimiento.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Tipo_Cumplimiento.Add(o_Tipo_Cumplimiento);
                    }
                    o_Inspeccion_Lista.l_T_MAE_TIPO_CUMPLIMIENTO = l_Tipo_Cumplimiento;
                             
                    List<T_GEND_FIRMA_INSPECCIONADO> l_Email_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var obj in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = obj;
                            l_Email_Inspeccionado.Add(o_Firma_Inspeccionado);
                        }
                    }
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_CORREO_INSPECCIONADO = l_Email_Inspeccionado;

                    List<string> l_Correo_Envio = new List<string>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var item in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = item;
                            l_Correo_Envio.Add(o_Firma_Inspeccionado.CORREO);
                        }
                    }

                    //List<T_GEND_FIRMA_INSPECCIONADO> l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_T_GEND_FIRMA_INSPECCIONADO;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = o_Firma_Inspeccionado;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();

                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA)
                    {

                        foreach (DataRow dr in ds.Tables[12].Rows)
                        {

                            o_Inspeccion_Lista.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR"]);
                            o_Inspeccion_Lista.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                            o_Inspeccion_Lista.ID_TIPO_APROBACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_APROBACION"]);
                            o_Inspeccion_Lista.ID_TIPO_CALIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CALIFICACION"]);
                            o_Inspeccion_Lista.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR_REGISTRA"]);
                            o_Inspeccion_Lista.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_INSPECCION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));
                            o_Inspeccion_Lista.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Inspeccion_Lista.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Inspeccion_Lista.NUMERO_OI = DataUtil.ObjectToIntTryParse(dr["NUMERO_OI"]);
                            o_Inspeccion_Lista.ID_MODELOS = l_Modelo_Lista;

                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR)
                            {
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_AERODROMO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_HELIPUERTO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }


                        foreach (DataRow dr in ds.Tables[13].Rows)
                        {
                            //T_GENM_INSPECCION_AERONAVE o_Inspeccion_Aeronave = new T_GENM_INSPECCION_AERONAVE();
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_INSPECCION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(dr["HORA_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(dr["MINUTO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(dr["HORA_SALIDA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(dr["HORA_LLEGADA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.DateToStrDMY(dr["FECHA_CERTIFICADO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = DataUtil.ObjectToDecimal(dr["COMBUSTIBLE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_COMBUSTIBLE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = DataUtil.ObjectToDecimal(dr["PESO_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_PESO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = DataUtil.ObjectToDecimal(dr["TEMPERATURA_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_DESPEGUE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_AERONAVE"]);
                            //o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = o_Inspeccion_Aeronave;
                        }

                        //INSPECCIONADO
                        if (o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count > 0)
                        {
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].XID_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NOMBRE_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_PATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_MATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_CARGO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_TELEFONO;
                            //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].CORREO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].OBSERVACION_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FLG_FIRMO_INSPECCION;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Inspeccionado_Id = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].l_Inspeccionado_Id;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Correo_Idx = l_Correo_Envio;
                        }

                        foreach (DataRow dr in ds.Tables[34].Rows)
                        {

                            o_Inspeccion_Lista.UMBRAL_01 = DataUtil.ObjectToStringTryParse(dr["UMBRAL_01"]);
                            o_Inspeccion_Lista.UMBRAL_02 = DataUtil.ObjectToStringTryParse(dr["UMBRAL_02"]);
                            o_Inspeccion_Lista.UMBRAL_03 = DataUtil.ObjectToStringTryParse(dr["UMBRAL_03"]);
                            o_Inspeccion_Lista.UMBRAL_04 = DataUtil.ObjectToStringTryParse(dr["UMBRAL_04"]);
                        }

                    }

                    cn.Close();

                    return o_Inspeccion_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_list_verifica_aga(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_insertar_list_verifica_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Lista", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Aeronave", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();

                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);
                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Latitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                    cmd.Parameters.Add("In_Longitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                    cmd.Parameters.Add("In_Latitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                    cmd.Parameters.Add("In_Longitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;

                    cmd.Parameters.Add("In_Umbral_01", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_01;
                    cmd.Parameters.Add("In_Umbral_02", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_02;
                    cmd.Parameters.Add("In_Umbral_03", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_03;
                    cmd.Parameters.Add("In_Umbral_04", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_04;


                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Lista", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Aeronave", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }
        }

        public Dictionary<string, object> prd_update_list_verifica_aga(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_update_list_verifica_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Inspeccion_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();

                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);

                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;

                    cmd.Parameters.Add("In_Umbral_01", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_01;
                    cmd.Parameters.Add("In_Umbral_02", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_02;
                    cmd.Parameters.Add("In_Umbral_03", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_03;
                    cmd.Parameters.Add("In_Umbral_04", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_04;


                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    //result.Add("XID_INSPECCION_LISTA", CShrapEncryption.EncryptString(cmd.Parameters[2].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;


                }
            }
        }

        public T_GENM_INSPECCION_LISTA_DSA prd_get_lv_ver_no_prog_aga(T_GENM_INSPECCION_LISTA_DSA o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_lv_ver_no_prog_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Disabled", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_INSPECCION_LISTA_DSA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_MES;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.DESC_ANIO_PV;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_CIUDAD;
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_InspeccionLista.ID_DIRECCION_COORDINACION;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave_Insp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Unidad_Medida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Aprobacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Calificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Asociadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido_List", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma_Inspec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Cumplimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Umbral", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_LISTA_DSA o_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();

                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();


                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_HAB_DISCREPANCIA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        //o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        //o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"].ToString());
                        o_Actividad.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString());
                        o_Actividad.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ABREVIATURA_GIRO = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA_GIRO"]);
                        o_Actividad.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        o_Actividad.ID_INSPECCION_BASE = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_BASE"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                        //o_Actividad.ID_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR"]);
                        o_Actividad.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_Actividad.ID_HABILITACION = DataUtil.ObjectToIntTryParse(dr["ID_HABILITACION"]);
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Actividad.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]);
                        o_Actividad.ID_CIUDAD = DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]);
                        o_Actividad.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_Lista.o_T_GEND_ACTIVIDAD_DS = o_Actividad;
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
                        o_GENM_CONTENIDO_LISTA_DSA.XID_ITEM_INSP_LISTA_DSA = DataUtil.ObjectToStringTryParse(dr["ID_ITEM_INSP_LISTA_DSA"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_ITEM_INSP_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RAP_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_GENM_CONTENIDO_LISTA_DSA.XID_TIPO_SUSTENTO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SUSTENTO"]), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_AYUDA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AYUDA"].ToString()));
                        o_GENM_CONTENIDO_LISTA_DSA.OBS_LOGRO = DataUtil.ObjectToStringTryParse(dr["OBS_LOGRO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_PRESENTE = DataUtil.ObjectToStringTryParse(dr["P_PRESENTE"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_ADECUADO = DataUtil.ObjectToStringTryParse(dr["P_ADECUADO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_OPERATIVO = DataUtil.ObjectToStringTryParse(dr["P_OPERATIVO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_EFICAZ = DataUtil.ObjectToStringTryParse(dr["P_EFICAZ"]);
                        o_GENM_CONTENIDO_LISTA_DSA.P_NINGUNO = DataUtil.ObjectToStringTryParse(dr["P_NINGUNO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PESO = DataUtil.ObjectToStringTryParse(dr["PESO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.PUNTOS = DataUtil.ObjectToStringTryParse(dr["PUNTOS"]);
                        o_GENM_CONTENIDO_LISTA_DSA.FLG_ORIENTACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ORIENTACION"].ToString()));

                        l_GENM_CONTENIDO_LISTA_DSA.Add(o_GENM_CONTENIDO_LISTA_DSA);
                    }

                    o_Inspeccion_Lista.l_T_GENM_CONTENIDO_LISTA_DSA = l_GENM_CONTENIDO_LISTA_DSA;


                    List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        o_Aeronave.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Inspeccion_Lista.T_GENM_AERONAVE_PA = Aeronave;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Lista.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Inspeccion_Lista.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Lista.T_GENM_DEPARTAMENTO = Departamentos;

                    List<T_GENM_PAIS> Pais = new List<T_GENM_PAIS>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PAIS o_Pais = new T_GENM_PAIS();
                        o_Pais.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Pais.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Pais.Add(o_Pais);
                    }
                    o_Inspeccion_Lista.T_GENM_PAIS = Pais;

                    List<T_MAE_TIPO_LICENCIA> Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LICENCIA = Tipo_Licencia;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    List<T_GENM_CARGO> Cargo = new List<T_GENM_CARGO>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_GENM_CARGO o_Cargo = new T_GENM_CARGO();
                        o_Cargo.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Cargo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Cargo.Add(o_Cargo);
                    }
                    o_Inspeccion_Lista.T_GENM_CARGO = Cargo;

                    List<T_MAE_RESULTADO_LISTA_DSA> Resultado = new List<T_MAE_RESULTADO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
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
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;

                    List<T_GENM_CIUDAD> Ciudad = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Ciudad.Add(o_TGENM_CIUDAD);
                    }
                    o_Inspeccion_Lista.T_GENM_CIUDAD = Ciudad;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaComb = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaComb.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = UnidadMedidaComb;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaPeso = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaPeso.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = UnidadMedidaPeso;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaTemp = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaTemp.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = UnidadMedidaTemp;

                    List<T_MAE_TIPO_APROBACION> TipoAprobacion = new List<T_MAE_TIPO_APROBACION>();
                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_MAE_TIPO_APROBACION o_TMAE_TIPO_APROBACION = new T_MAE_TIPO_APROBACION();
                        o_TMAE_TIPO_APROBACION.ID_TIPO_APROBACION = Convert.ToInt32(dr["ID_TIPO_APROBACION"]);
                        o_TMAE_TIPO_APROBACION.XID_TIPO_APROBACION = CShrapEncryption.EncryptString(dr["ID_TIPO_APROBACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_APROBACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoAprobacion.Add(o_TMAE_TIPO_APROBACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_APROBACION = TipoAprobacion;

                    List<T_MAE_TIPO_CALIFICACION> TipoCalificacion = new List<T_MAE_TIPO_CALIFICACION>();
                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_MAE_TIPO_CALIFICACION o_TMAE_TIPO_CALIFICACION = new T_MAE_TIPO_CALIFICACION();
                        o_TMAE_TIPO_CALIFICACION.ID_TIPO_CALIFICACION = Convert.ToInt32(dr["ID_TIPO_CALIFICACION"]);
                        o_TMAE_TIPO_CALIFICACION.XID_TIPO_CALIFICACION = CShrapEncryption.EncryptString(dr["ID_TIPO_CALIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_CALIFICACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoCalificacion.Add(o_TMAE_TIPO_CALIFICACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_CALIFICACION = TipoCalificacion;

                    List<T_GENM_INSPECTOR> Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[21].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR_USUARIO = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        Inspector.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR = Inspector;

                    List<T_GENM_INSPECTOR> Inspector_Base = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[22].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_TGENM_INSPECTOR.COORDINACION_TECNICA = dr["DESC_CT"].ToString().Trim();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        Inspector_Base.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR_BASE = Inspector_Base;

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> Modelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[23].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_PA"]);
                        o_TGENM_MODELO.DESCRIPCION = dr["DESC_MODELO"].ToString().Trim();
                        Modelo.Add(o_TGENM_MODELO);
                    }
                    o_Inspeccion_Lista.T_MAE_MODELO_TIPO_AERONAVE_PA = Modelo;

                    List<int> l_Modelo_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[24].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_TIPO_AERONAVE"]);
                        l_Modelo_Lista.Add(o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA);
                    }

                    List<T_GEND_LISTA_ASOCIADA_DSA> ListaAsociada = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                    foreach (DataRow dr in ds.Tables[25].Rows)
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
                    foreach (DataRow dr in ds.Tables[26].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Lista_Datos = new T_GENM_DATOS_LISTA_DSA();
                        o_Lista_Datos.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Lista_Datos.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_Datos.DIVNOMBRE = dr["DIVNOMBRE"].ToString();
                        o_Lista_Datos.CODNOMBRE = dr["CODNOMBRE"].ToString();
                        ListaDatos.Add(o_Lista_Datos);
                    }
                    o_Inspeccion_Lista.l_T_GENM_DATOS_LISTA_DSA = ListaDatos;

                    List<T_GEND_DET_CONTENEDOR_DSA> Detalle_Contenedor = new List<T_GEND_DET_CONTENEDOR_DSA>();
                    foreach (DataRow dr in ds.Tables[27].Rows)
                    {
                        T_GEND_DET_CONTENEDOR_DSA o_Det_Contenedor = new T_GEND_DET_CONTENEDOR_DSA();
                        o_Det_Contenedor.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Det_Contenedor.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Det_Contenedor.ID_DETALLE_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DETALLE_CONTENEDOR_DSA"]);
                        Detalle_Contenedor.Add(o_Det_Contenedor);
                    }
                    o_Inspeccion_Lista.l_T_GEND_DET_CONTENEDOR_DSA = Detalle_Contenedor;

                    List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_Contenido_Lista = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                    foreach (DataRow dr in ds.Tables[28].Rows)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_Lista = new T_GEND_ITEM_LIST_CONTENEDOR();
                        o_Item_Lista.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Item_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        l_Item_Contenido_Lista.Add(o_Item_Lista);
                    }
                    o_Inspeccion_Lista.l_T_GEND_ITEM_LIST_CONTENEDOR = l_Item_Contenido_Lista;

                    List<T_GEND_FIRMA_INSP_LISTA_DSA> l_Firma_Lista = new List<T_GEND_FIRMA_INSP_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[29].Rows)
                    {
                        T_GEND_FIRMA_INSP_LISTA_DSA o_firma_Lista = new T_GEND_FIRMA_INSP_LISTA_DSA();
                        o_firma_Lista.ID_FIRMA_INSP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSP_LISTA_DSA"]);
                        o_firma_Lista.FIRMA = (byte[])dr["FIRMA"];
                        l_Firma_Lista.Add(o_firma_Lista);
                    }
                    o_Inspeccion_Lista.l_GEND_FIRMA_INSP_LISTA_DSA = l_Firma_Lista;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Firma_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    foreach (DataRow dr in ds.Tables[30].Rows)
                    {
                        T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                        o_Firma_Inspeccionado.ID_FIRMA_INSPECCIONADO = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSPECCIONADO"]);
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
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_Firma_Inspeccionado;

                    List<T_MAE_TIPO_CUMPLIMIENTO> l_Tipo_Cumplimiento = new List<T_MAE_TIPO_CUMPLIMIENTO>();
                    foreach (DataRow dr in ds.Tables[31].Rows)
                    {
                        T_MAE_TIPO_CUMPLIMIENTO o_Tipo_Cumplimiento = new T_MAE_TIPO_CUMPLIMIENTO();
                        o_Tipo_Cumplimiento.ID_TIPO_CUMPLIMIENTO = Convert.ToInt32(dr["ID_TIPO_CUMPLIMIENTO"]);
                        o_Tipo_Cumplimiento.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Cumplimiento.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Tipo_Cumplimiento.Add(o_Tipo_Cumplimiento);
                    }
                    o_Inspeccion_Lista.l_T_MAE_TIPO_CUMPLIMIENTO = l_Tipo_Cumplimiento;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Email_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var obj in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = obj;
                            l_Email_Inspeccionado.Add(o_Firma_Inspeccionado);
                        }
                    }
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_CORREO_INSPECCIONADO = l_Email_Inspeccionado;

                    List<string> l_Correo_Envio = new List<string>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var item in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = item;
                            l_Correo_Envio.Add(o_Firma_Inspeccionado.CORREO);
                        }
                    }

                    //List<T_GEND_FIRMA_INSPECCIONADO> l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_T_GEND_FIRMA_INSPECCIONADO;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = o_Firma_Inspeccionado;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();

                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA)
                    {

                        foreach (DataRow dr in ds.Tables[12].Rows)
                        {

                            o_Inspeccion_Lista.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR"]);
                            o_Inspeccion_Lista.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                            o_Inspeccion_Lista.ID_TIPO_APROBACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_APROBACION"]);
                            o_Inspeccion_Lista.ID_TIPO_CALIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CALIFICACION"]);
                            o_Inspeccion_Lista.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR_REGISTRA"]);
                            o_Inspeccion_Lista.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_INSPECCION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));
                            o_Inspeccion_Lista.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Inspeccion_Lista.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Inspeccion_Lista.NUMERO_OI = DataUtil.ObjectToIntTryParse(dr["NUMERO_OI"]);
                            o_Inspeccion_Lista.ID_MODELOS = l_Modelo_Lista;

                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR)
                            {
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_AERODROMO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_HELIPUERTO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }


                        foreach (DataRow dr in ds.Tables[13].Rows)
                        {
                            //T_GENM_INSPECCION_AERONAVE o_Inspeccion_Aeronave = new T_GENM_INSPECCION_AERONAVE();
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_INSPECCION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(dr["HORA_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(dr["MINUTO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(dr["HORA_SALIDA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(dr["HORA_LLEGADA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.DateToStrDMY(dr["FECHA_CERTIFICADO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = DataUtil.ObjectToDecimal(dr["COMBUSTIBLE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_COMBUSTIBLE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = DataUtil.ObjectToDecimal(dr["PESO_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_PESO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = DataUtil.ObjectToDecimal(dr["TEMPERATURA_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_DESPEGUE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_AERONAVE"]);
                            //o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = o_Inspeccion_Aeronave;
                        }

                        //INSPECCIONADO
                        if (o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count > 0)
                        {
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].XID_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NOMBRE_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_PATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_MATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_CARGO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_TELEFONO;
                            //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].CORREO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].OBSERVACION_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FLG_FIRMO_INSPECCION;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Inspeccionado_Id = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].l_Inspeccionado_Id;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Correo_Idx = l_Correo_Envio;
                        }

                        foreach (DataRow dr in ds.Tables[32].Rows)
                        {

                            o_Inspeccion_Lista.UMBRAL_01 = DataUtil.ObjectToStringTryParse(dr["UMBRAL_01"]);
                            o_Inspeccion_Lista.UMBRAL_02 = DataUtil.ObjectToStringTryParse(dr["UMBRAL_02"]);
                            o_Inspeccion_Lista.UMBRAL_03 = DataUtil.ObjectToStringTryParse(dr["UMBRAL_03"]);
                            o_Inspeccion_Lista.UMBRAL_04 = DataUtil.ObjectToStringTryParse(dr["UMBRAL_04"]);
                        }

                    }

                    cn.Close();

                    return o_Inspeccion_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_lv_no_prog_aga(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_lv_no_prog_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Lista", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Aeronave", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA;
                    /*nuevo*/
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_CIUDAD;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_ANIO_PV;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Direc_Coordi", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_MES;
                    //
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    //cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();

                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);
                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Latitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                    cmd.Parameters.Add("In_Longitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                    cmd.Parameters.Add("In_Latitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                    cmd.Parameters.Add("In_Longitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;

                    cmd.Parameters.Add("In_Umbral_01", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_01;
                    cmd.Parameters.Add("In_Umbral_02", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_02;
                    cmd.Parameters.Add("In_Umbral_03", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_03;
                    cmd.Parameters.Add("In_Umbral_04", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_04;


                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Lista", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Aeronave", cmd.Parameters[4].Value.ToString().Trim());
                    result.Add("Id_Actividad", cmd.Parameters[5].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public T_GENM_INSPECCION_LISTA_DSA prd_get_datos_lista_rbs(T_GENM_INSPECCION_LISTA_DSA o_InspeccionLista)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VIGILANCIA_RBS.prd_get_datos_lista_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_InspeccionLista.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Inspeccion_Lista", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Disabled", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Verificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspeccion_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave_Insp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Unidad_Medida", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Aprobacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Calificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Modelo_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Asociadas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Datos_Lista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Contenido_List", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Firma_Inspec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Busqueda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Orientacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Cumplimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_RBS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION_LISTA_DSA o_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();

                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();
                    o_Inspeccion_Lista.l_T_GENM_CONTENIDO_LISTA_DSA_OTRO = new List<T_GENM_CONTENIDO_LISTA_DSA>();

                    o_Inspeccion_Lista.FLG_INSPECCION_LISTA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_Inspeccion_Lista.FLG_HAB_DISCREPANCIA = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        o_Actividad.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString());
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"].ToString());
                        o_Actividad.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ABREVIATURA_GIRO = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA_GIRO"]);
                        o_Actividad.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(dr["NRO_CERTIFICADO"]);
                        o_Actividad.ID_INSPECCION_BASE = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_BASE"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR"]);
                        o_Actividad.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Inspeccion_Lista.o_T_GEND_ACTIVIDAD_DS = o_Actividad;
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
                        o_GENM_CONTENIDO_LISTA_DSA.XID_ITEM_INSP_LISTA_DSA = DataUtil.ObjectToStringTryParse(dr["ID_ITEM_INSP_LISTA_DSA"]) == "" ? "" : CShrapEncryption.EncryptString(dr["ID_ITEM_INSP_LISTA_DSA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(dr["ID_LISTA_VERIFICACION_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.NOMBRE_LISTA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_LISTA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RAP_LISTA_DSA"]);
                        o_GENM_CONTENIDO_LISTA_DSA.DESC_RAP_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_RAP"]);
                        o_GENM_CONTENIDO_LISTA_DSA.XID_TIPO_SUSTENTO_RAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_SUSTENTO"]), VariablesWeb.AuthKey);
                        o_GENM_CONTENIDO_LISTA_DSA.ID_ORI_PEL_IDR = DataUtil.ObjectToIntTryParse(dr["ID_ORI_PEL_IDR"]);
                        o_GENM_CONTENIDO_LISTA_DSA.CODIFICACION_PELIGRO = DataUtil.ObjectToStringTryParse(dr["CODIFICACION_PELIGRO"]);
                        o_GENM_CONTENIDO_LISTA_DSA.CANTIDAD_ARCHIVOS = DataUtil.ObjectToIntTryParse(dr["CANTIDAD_ARCHIVOS"]);
                        o_GENM_CONTENIDO_LISTA_DSA.INDICE = DataUtil.ObjectToStringTryParse(dr["INDICE"]);
                        l_GENM_CONTENIDO_LISTA_DSA.Add(o_GENM_CONTENIDO_LISTA_DSA);
                    }

                    o_Inspeccion_Lista.l_T_GENM_CONTENIDO_LISTA_DSA = l_GENM_CONTENIDO_LISTA_DSA;


                    List<T_GENM_AERONAVE_PA> Aeronave = new List<T_GENM_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
                        o_Aeronave.ID_AERONAVE_PA = Convert.ToInt32(dr["ID_AERONAVE_PA"]);
                        o_Aeronave.MATRICULA = dr["MATRICULA"].ToString();
                        o_Aeronave.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        Aeronave.Add(o_Aeronave);
                    }
                    o_Inspeccion_Lista.T_GENM_AERONAVE_PA = Aeronave;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Inspeccion_Lista.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Inspeccion_Lista.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Inspeccion_Lista.T_GENM_DEPARTAMENTO = Departamentos;

                    List<T_GENM_PAIS> Pais = new List<T_GENM_PAIS>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PAIS o_Pais = new T_GENM_PAIS();
                        o_Pais.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Pais.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Pais.Add(o_Pais);
                    }
                    o_Inspeccion_Lista.T_GENM_PAIS = Pais;

                    List<T_MAE_TIPO_LICENCIA> Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Tipo_Licencia.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_Tipo_Licencia.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        Tipo_Licencia.Add(o_Tipo_Licencia);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_LICENCIA = Tipo_Licencia;

                    List<T_MAE_TIPO_DOCUMENTO> Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[10].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Tipo_Documento = new T_MAE_TIPO_DOCUMENTO();
                        o_Tipo_Documento.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Tipo_Documento.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Tipo_Documento.Add(o_Tipo_Documento);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_DOCUMENTO = Tipo_Documento;

                    List<T_GENM_CARGO> Cargo = new List<T_GENM_CARGO>();
                    foreach (DataRow dr in ds.Tables[11].Rows)
                    {
                        T_GENM_CARGO o_Cargo = new T_GENM_CARGO();
                        o_Cargo.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Cargo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Cargo.Add(o_Cargo);
                    }
                    o_Inspeccion_Lista.T_GENM_CARGO = Cargo;

                    List<T_MAE_RESULTADO_LISTA_DSA> Resultado = new List<T_MAE_RESULTADO_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[14].Rows)
                    {
                        T_MAE_RESULTADO_LISTA_DSA o_TMAE_RESULTADO_LISTA_DSA = new T_MAE_RESULTADO_LISTA_DSA();
                        o_TMAE_RESULTADO_LISTA_DSA.XID_RESULTADO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_RESULTADO_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_RESULTADO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = Convert.ToInt32(dr["ID_RESULTADO_LISTA_DSA"].ToString());
                        o_TMAE_RESULTADO_LISTA_DSA.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_TMAE_RESULTADO_LISTA_DSA.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        o_TMAE_RESULTADO_LISTA_DSA.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        Resultado.Add(o_TMAE_RESULTADO_LISTA_DSA);
                    }
                    o_Inspeccion_Lista.l_MAE_RESULTADO_LISTA_DSA = Resultado;

                    List<T_GENM_PROVINCIA> Provincia = new List<T_GENM_PROVINCIA>();
                    foreach (DataRow dr in ds.Tables[15].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        Provincia.Add(o_TGENM_PROVINCIA);
                    }
                    o_Inspeccion_Lista.T_GENM_PROVINCIA = Provincia;

                    List<T_GENM_DISTRITO> Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[16].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Distrito.Add(o_TGENM_DISTRITO);
                    }
                    o_Inspeccion_Lista.T_GENM_DISTRITO = Distrito;

                    List<T_GENM_CIUDAD> Ciudad = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[17].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        Ciudad.Add(o_TGENM_CIUDAD);
                    }
                    o_Inspeccion_Lista.T_GENM_CIUDAD = Ciudad;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaComb = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaComb.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = UnidadMedidaComb;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaPeso = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaPeso.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = UnidadMedidaPeso;

                    List<T_MAE_UNIDAD_MEDIDA> UnidadMedidaTemp = new List<T_MAE_UNIDAD_MEDIDA>();
                    foreach (DataRow dr in ds.Tables[18].Rows)
                    {
                        T_MAE_UNIDAD_MEDIDA o_TMAE_UNIDAD_MEDIDA = new T_MAE_UNIDAD_MEDIDA();
                        o_TMAE_UNIDAD_MEDIDA.ID_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.ID_TIPO_UNIDAD_MEDIDA = Convert.ToInt32(dr["ID_TIPO_UNIDAD_MEDIDA"]);
                        o_TMAE_UNIDAD_MEDIDA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_UNIDAD_MEDIDA.UNI_MEDIDA = dr["UNI_MEDIDA"].ToString().Trim();
                        UnidadMedidaTemp.Add(o_TMAE_UNIDAD_MEDIDA);
                    }
                    o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = UnidadMedidaTemp;

                    List<T_MAE_TIPO_APROBACION> TipoAprobacion = new List<T_MAE_TIPO_APROBACION>();
                    foreach (DataRow dr in ds.Tables[19].Rows)
                    {
                        T_MAE_TIPO_APROBACION o_TMAE_TIPO_APROBACION = new T_MAE_TIPO_APROBACION();
                        o_TMAE_TIPO_APROBACION.ID_TIPO_APROBACION = Convert.ToInt32(dr["ID_TIPO_APROBACION"]);
                        o_TMAE_TIPO_APROBACION.XID_TIPO_APROBACION = CShrapEncryption.EncryptString(dr["ID_TIPO_APROBACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_APROBACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoAprobacion.Add(o_TMAE_TIPO_APROBACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_APROBACION = TipoAprobacion;

                    List<T_MAE_TIPO_CALIFICACION> TipoCalificacion = new List<T_MAE_TIPO_CALIFICACION>();
                    foreach (DataRow dr in ds.Tables[20].Rows)
                    {
                        T_MAE_TIPO_CALIFICACION o_TMAE_TIPO_CALIFICACION = new T_MAE_TIPO_CALIFICACION();
                        o_TMAE_TIPO_CALIFICACION.ID_TIPO_CALIFICACION = Convert.ToInt32(dr["ID_TIPO_CALIFICACION"]);
                        o_TMAE_TIPO_CALIFICACION.XID_TIPO_CALIFICACION = CShrapEncryption.EncryptString(dr["ID_TIPO_CALIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_CALIFICACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        TipoCalificacion.Add(o_TMAE_TIPO_CALIFICACION);
                    }
                    o_Inspeccion_Lista.T_MAE_TIPO_CALIFICACION = TipoCalificacion;

                    List<T_GENM_INSPECTOR> Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[21].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR_USUARIO = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        Inspector.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR = Inspector;

                    List<T_GENM_INSPECTOR> Inspector_Base = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[22].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_TGENM_INSPECTOR.COORDINACION_TECNICA = dr["DESC_CT"].ToString().Trim();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        Inspector_Base.Add(o_TGENM_INSPECTOR);
                    }
                    o_Inspeccion_Lista.T_GENM_INSPECTOR_BASE = Inspector_Base;

                    List<T_MAE_MODELO_TIPO_AERONAVE_PA> Modelo = new List<T_MAE_MODELO_TIPO_AERONAVE_PA>();
                    foreach (DataRow dr in ds.Tables[23].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_PA"]);
                        o_TGENM_MODELO.DESCRIPCION = dr["DESC_MODELO"].ToString().Trim();
                        Modelo.Add(o_TGENM_MODELO);
                    }
                    o_Inspeccion_Lista.T_MAE_MODELO_TIPO_AERONAVE_PA = Modelo;

                    List<int> l_Modelo_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[24].Rows)
                    {
                        T_MAE_MODELO_TIPO_AERONAVE_PA o_TGENM_MODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                        o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA = Convert.ToInt32(dr["ID_MODELO_TIPO_AERONAVE"]);
                        l_Modelo_Lista.Add(o_TGENM_MODELO.ID_MODELO_TIPO_AERONAVE_PA);
                    }

                    List<T_GEND_LISTA_ASOCIADA_DSA> ListaAsociada = new List<T_GEND_LISTA_ASOCIADA_DSA>();
                    foreach (DataRow dr in ds.Tables[25].Rows)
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
                    foreach (DataRow dr in ds.Tables[26].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Lista_Datos = new T_GENM_DATOS_LISTA_DSA();
                        o_Lista_Datos.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Lista_Datos.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Lista_Datos.DIVNOMBRE = dr["DIVNOMBRE"].ToString();
                        o_Lista_Datos.CODNOMBRE = dr["CODNOMBRE"].ToString();
                        ListaDatos.Add(o_Lista_Datos);
                    }
                    o_Inspeccion_Lista.l_T_GENM_DATOS_LISTA_DSA = ListaDatos;

                    List<T_GEND_DET_CONTENEDOR_DSA> Detalle_Contenedor = new List<T_GEND_DET_CONTENEDOR_DSA>();
                    foreach (DataRow dr in ds.Tables[27].Rows)
                    {
                        T_GEND_DET_CONTENEDOR_DSA o_Det_Contenedor = new T_GEND_DET_CONTENEDOR_DSA();
                        o_Det_Contenedor.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENEDOR_DSA"]);
                        o_Det_Contenedor.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Det_Contenedor.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Det_Contenedor.ID_DETALLE_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DETALLE_CONTENEDOR_DSA"]);
                        Detalle_Contenedor.Add(o_Det_Contenedor);
                    }
                    o_Inspeccion_Lista.l_T_GEND_DET_CONTENEDOR_DSA = Detalle_Contenedor;

                    List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_Contenido_Lista = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                    foreach (DataRow dr in ds.Tables[28].Rows)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_Lista = new T_GEND_ITEM_LIST_CONTENEDOR();
                        o_Item_Lista.ID_DET_CONTENEDOR_DSA = DataUtil.ObjectToIntTryParse(dr["ID_DET_CONTENEDOR_DSA"]);
                        o_Item_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        l_Item_Contenido_Lista.Add(o_Item_Lista);
                    }
                    o_Inspeccion_Lista.l_T_GEND_ITEM_LIST_CONTENEDOR = l_Item_Contenido_Lista;

                    List<T_GEND_FIRMA_INSP_LISTA_DSA> l_Firma_Lista = new List<T_GEND_FIRMA_INSP_LISTA_DSA>();
                    foreach (DataRow dr in ds.Tables[29].Rows)
                    {
                        T_GEND_FIRMA_INSP_LISTA_DSA o_firma_Lista = new T_GEND_FIRMA_INSP_LISTA_DSA();
                        o_firma_Lista.ID_FIRMA_INSP_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSP_LISTA_DSA"]);
                        o_firma_Lista.FIRMA = (byte[])dr["FIRMA"];
                        l_Firma_Lista.Add(o_firma_Lista);
                    }
                    o_Inspeccion_Lista.l_GEND_FIRMA_INSP_LISTA_DSA = l_Firma_Lista;

                    List<T_GEND_FIRMA_INSPECCIONADO> l_Firma_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    foreach (DataRow dr in ds.Tables[30].Rows)
                    {
                        T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                        o_Firma_Inspeccionado.ID_FIRMA_INSPECCIONADO = DataUtil.ObjectToIntTryParse(dr["ID_FIRMA_INSPECCIONADO"]);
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
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_Firma_Inspeccionado;

                    List<T_MAE_BUSQUEDA_LV> l_Busqueda = new List<T_MAE_BUSQUEDA_LV>();
                    foreach (DataRow dr in ds.Tables[31].Rows)
                    {
                        T_MAE_BUSQUEDA_LV o_Busqueda = new T_MAE_BUSQUEDA_LV();
                        o_Busqueda.ID_BUSQUEDA_LV = Convert.ToInt32(dr["ID_BUSQUEDA_LV"]);
                        o_Busqueda.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Busqueda.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Busqueda.Add(o_Busqueda);
                    }
                    o_Inspeccion_Lista.l_T_MAE_BUSQUEDA_LV = l_Busqueda;

                    List<T_GENM_ORIENTACION_LV> l_Orientacion = new List<T_GENM_ORIENTACION_LV>();
                    foreach (DataRow dr in ds.Tables[32].Rows)
                    {
                        T_GENM_ORIENTACION_LV o_Orientacion = new T_GENM_ORIENTACION_LV();
                        o_Orientacion.ID_ORIENTACION_LV = Convert.ToInt32(dr["ID_ORIENTACION_LV"]);
                        o_Orientacion.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Orientacion.ID_RESULTADO_LISTA_DSA = Convert.ToInt32(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_Orientacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Orientacion.Add(o_Orientacion);
                    }
                    o_Inspeccion_Lista.l_T_GENM_ORIENTACION_LV = l_Orientacion;

                    List<T_MAE_TIPO_CUMPLIMIENTO> l_Tipo_Cumplimiento = new List<T_MAE_TIPO_CUMPLIMIENTO>();
                    foreach (DataRow dr in ds.Tables[33].Rows)
                    {
                        T_MAE_TIPO_CUMPLIMIENTO o_Tipo_Cumplimiento = new T_MAE_TIPO_CUMPLIMIENTO();
                        o_Tipo_Cumplimiento.ID_TIPO_CUMPLIMIENTO = Convert.ToInt32(dr["ID_TIPO_CUMPLIMIENTO"]);
                        o_Tipo_Cumplimiento.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Cumplimiento.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Tipo_Cumplimiento.Add(o_Tipo_Cumplimiento);
                    }
                    o_Inspeccion_Lista.l_T_MAE_TIPO_CUMPLIMIENTO = l_Tipo_Cumplimiento;

                    List<T_GEND_ORI_PEL_IDR> l_Estado_RBS = new List<T_GEND_ORI_PEL_IDR>();
                    foreach (DataRow dr in ds.Tables[34].Rows)
                    {
                        T_GEND_ORI_PEL_IDR o_Estado_RBS = new T_GEND_ORI_PEL_IDR();
                        o_Estado_RBS.ID_ORI_PEL_IDR = DataUtil.ObjectToIntTryParse(dr["ID_ORI_PEL_IDR"]);
                        o_Estado_RBS.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        o_Estado_RBS.ID_CODIGO_PELIGRO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_CODIGO_PELIGRO_RBS"]);
                        o_Estado_RBS.ID_ESTADO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_RBS"]);
                        o_Estado_RBS.DESC_ESTADO_RBS = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO_RBS"]);
                        o_Estado_RBS.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_RESULTADO_LISTA_DSA"]);
                        o_Estado_RBS.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        l_Estado_RBS.Add(o_Estado_RBS);
                    }
                    o_Inspeccion_Lista.l_T_GEND_ORI_PEL_IDR = l_Estado_RBS;


                    List<T_GEND_FIRMA_INSPECCIONADO> l_Email_Inspeccionado = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var obj in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = obj;
                            l_Email_Inspeccionado.Add(o_Firma_Inspeccionado);
                        }
                    }
                    o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_CORREO_INSPECCIONADO = l_Email_Inspeccionado;

                    List<string> l_Correo_Envio = new List<string>();
                    if (l_Firma_Inspeccionado.Count() > 0)
                    {
                        foreach (var item in l_Firma_Inspeccionado[0].CORREO.Split(','))
                        {
                            T_GEND_FIRMA_INSPECCIONADO o_Firma_Inspeccionado = new T_GEND_FIRMA_INSPECCIONADO();
                            o_Firma_Inspeccionado.CORREO = item;
                            l_Correo_Envio.Add(o_Firma_Inspeccionado.CORREO);
                        }
                    }

                    //List<T_GEND_FIRMA_INSPECCIONADO> l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = l_T_GEND_FIRMA_INSPECCIONADO;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO = o_Firma_Inspeccionado;
                    //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO = new List<T_GEND_FIRMA_INSPECCIONADO>();

                    if (o_Inspeccion_Lista.FLG_INSPECCION_LISTA)
                    {

                        foreach (DataRow dr in ds.Tables[12].Rows)
                        {

                            o_Inspeccion_Lista.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.FECHA_INSPECCION = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSPECCION"]);
                            o_Inspeccion_Lista.ID_TIPO_LUGAR = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LUGAR"]);
                            o_Inspeccion_Lista.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                            o_Inspeccion_Lista.ID_TIPO_APROBACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_APROBACION"]);
                            o_Inspeccion_Lista.ID_TIPO_CALIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CALIFICACION"]);
                            o_Inspeccion_Lista.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR_REGISTRA"]);
                            o_Inspeccion_Lista.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_INSPECCION"]);
                            o_Inspeccion_Lista.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString()));
                            o_Inspeccion_Lista.NUMERO_GEN = DataUtil.ObjectToStringTryParse(dr["NUMERO_GEN"]);
                            o_Inspeccion_Lista.ANIO_GEN = DataUtil.ObjectToStringTryParse(dr["ANIO_GEN"]);
                            o_Inspeccion_Lista.NUMERO_OI = DataUtil.ObjectToIntTryParse(dr["NUMERO_OI"]);
                            o_Inspeccion_Lista.ID_MODELOS = l_Modelo_Lista;

                            switch (o_Inspeccion_Lista.ID_TIPO_LUGAR)
                            {
                                case 883: //Aerodromo
                                    o_Inspeccion_Lista.ID_AERODROMO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_AERODROMO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 901: //Helipuerto
                                    o_Inspeccion_Lista.ID_HELIPUERTO_INICIO = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_INICIO"]);
                                    o_Inspeccion_Lista.ID_HELIPUERTO_FIN = DataUtil.ObjectToIntTryParse(dr["ID_LUGAR_FIN"]);
                                    break;
                                case 941: //Helipuerto
                                    o_Inspeccion_Lista.XID_PAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XID_LUGAR_CIUDAD = CShrapEncryption.EncryptString(dr["ID_LUGAR_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                                case 902:
                                    o_Inspeccion_Lista.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                                    o_Inspeccion_Lista.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                                    break;
                            }
                        }


                        foreach (DataRow dr in ds.Tables[13].Rows)
                        {
                            //T_GENM_INSPECCION_AERONAVE o_Inspeccion_Aeronave = new T_GENM_INSPECCION_AERONAVE();
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_INSPECCION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_INSPECCION_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(dr["NRO_SERIE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(dr["DESC_FABRICANTE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(dr["DESC_MODELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_AERONAVE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(dr["NRO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(dr["HORA_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(dr["MINUTO_VUELO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(dr["HORA_SALIDA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(dr["HORA_LLEGADA"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.DateToStrDMY(dr["FECHA_CERTIFICADO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = DataUtil.ObjectToDecimal(dr["COMBUSTIBLE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_COMBUSTIBLE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = DataUtil.ObjectToDecimal(dr["PESO_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_PESO"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = DataUtil.ObjectToDecimal(dr["TEMPERATURA_DESPEGUE"].ToString());
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(dr["ID_UNIDAD_DESPEGUE"]);
                            o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(dr["FLG_VENCIDO_AERONAVE"]);
                            //o_Inspeccion_Lista.o_GENM_INSPECCION_AERONAVE = o_Inspeccion_Aeronave;
                        }

                        //INSPECCIONADO
                        if (o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count > 0)
                        {
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].XID_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NOMBRE_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_PATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].APELLIDO_MATERNO_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_TIPO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].DESC_CARGO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_DOCUMENTO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].NUMERO_TELEFONO;
                            //o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].CORREO;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].OBSERVACION_INSP;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FLG_FIRMO_INSPECCION;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Inspeccionado_Id = o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].l_Inspeccionado_Id;
                            o_Inspeccion_Lista.o_T_GEND_FIRMA_INSPECCIONADO.l_Correo_Idx = l_Correo_Envio;
                        }

                    }

                    cn.Close();

                    return o_Inspeccion_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_list_rbs(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor, XElement xEleEstadoReq, XElement xEleImpleIdr)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VIGILANCIA_RBS.prd_insertar_list_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Lista", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Aeronave", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();

                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);
                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Latitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                    cmd.Parameters.Add("In_Longitud_GD", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                    cmd.Parameters.Add("In_Latitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                    cmd.Parameters.Add("In_Longitud_GMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;

                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cmd.Parameters.Add("In_Xml_Estado_Req", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleEstadoReq.ToString();
                    cmd.Parameters.Add("In_Xml_Imple_Idr", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleImpleIdr.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Lista", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Id_Inspeccion_Aeronave", cmd.Parameters[4].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public Dictionary<string, object> prd_actualiza_list_rbs(T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA, XElement xEleTripulante, XElement xEleRepresentante, XElement xEleContenido, XElement xEleModeloAeronave, XElement xEleItemContenedor, XElement xEleEstadoReq, XElement xEleImpleIdr)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VIGILANCIA_RBS.prd_actualiza_list_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos de la Inspeccion*/
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Lugar_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD;
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO;
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN;
                    cmd.Parameters.Add("In_Id_Inspeccion_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                    cmd.Parameters.Add("In_Id_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA;
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).ToUpper();
                    cmd.Parameters.Add("In_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Id_Fabricante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA;
                    cmd.Parameters.Add("In_Id_Modelo", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA;
                    cmd.Parameters.Add("In_Id_Tipo_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA;
                    cmd.Parameters.Add("In_Nro_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO).ToUpper();
                    cmd.Parameters.Add("In_Hora_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                    cmd.Parameters.Add("In_Minuto_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                    cmd.Parameters.Add("In_Hora_Salida", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                    cmd.Parameters.Add("In_Hora_Llegada", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                    cmd.Parameters.Add("In_Desc_Fabricante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE).ToUpper();
                    cmd.Parameters.Add("In_Desc_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO).ToUpper();
                    cmd.Parameters.Add("In_Desc_Tipo_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE).ToUpper();
                    cmd.Parameters.Add("In_Fech_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO).Date;
                    cmd.Parameters.Add("In_Flg_Vence_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                    cmd.Parameters.Add("In_Combustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Unidad_Combustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Peso_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Peso", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO;
                    cmd.Parameters.Add("In_Temperatura_Despegue", OracleDbType.Decimal, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Unidad_Temperatura", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE;
                    cmd.Parameters.Add("In_Id_Tipo_Calificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION;
                    cmd.Parameters.Add("In_Id_Tipo_Aprobacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA;
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    cmd.Parameters.Add("In_Obs_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                    cmd.Parameters.Add("In_Flg_Satisfactorio", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA).ToString();

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Insp", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Nombre_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Pat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Apellido_Mat_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP).ToUpper();
                    cmd.Parameters.Add("In_Desc_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                    cmd.Parameters.Add("In_Desc_Cargo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                    cmd.Parameters.Add("In_Numero_Docu_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Tele_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                    cmd.Parameters.Add("In_Observacion_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                    cmd.Parameters.Add("In_Correo_Insp", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO).ToLower();
                    cmd.Parameters.Add("In_Firma_Insp", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA;
                    cmd.Parameters.Add("In_Flg_Firma_Insp", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO).ToString();
                    cmd.Parameters.Add("In_Flg_Firmo_Audi", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION).ToString();

                    cmd.Parameters.Add("In_Flg_Insertar", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR);

                    cmd.Parameters.Add("In_Numero_OI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                    cmd.Parameters.Add("In_Codigo_QR", OracleDbType.Blob, ParameterDirection.Input).Value = o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR;
                    /*Datos del Tripulante*/
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleTripulante.ToString();

                    /*Datos del Representante*/
                    cmd.Parameters.Add("In_Xml_Representante", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRepresentante.ToString();

                    /*Datos del Contenido*/
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();

                    /*Datos del Modelo Aeronave*/
                    cmd.Parameters.Add("In_Xml_Modelo_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleModeloAeronave.ToString();

                    /*Datos del Detalle Contenido*/
                    cmd.Parameters.Add("In_Xml_Item_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleItemContenedor.ToString();

                    cmd.Parameters.Add("In_Xml_Estado_Req", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleEstadoReq.ToString();
                    cmd.Parameters.Add("In_Xml_Imple_Idr", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleImpleIdr.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    //result.Add("XID_INSPECCION_LISTA", CShrapEncryption.EncryptString(cmd.Parameters[2].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;


                }
            }

        }


    }
}
